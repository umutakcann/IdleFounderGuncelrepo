"""Indie Founder • UI-INT. Python 3.9+, standart kütüphane. Unity'yi başlatmaz."""
import argparse
import hashlib
import json
import os
from pathlib import Path
import re
import stat
import sys
import tempfile


UI = Path("Assets/IndieFounder/UI01")
INDEX = Path("Tools/Integration/ui_manifest.json")
ASSEMBLIES = {
    "Core": "IndieFounder.UI01.Core",
    "Runtime": "IndieFounder.UI01.Runtime",
    "Editor": "IndieFounder.UI01.Editor",
    "Tests/EditMode": "IndieFounder.UI01.Tests.EditMode",
}
TESTS = ASSEMBLIES["Tests/EditMode"]
TEST_PACKAGE = "com.unity.test-framework"
VERSION = r"6000\.3\.\d+f\d+"
REQUIRED = {
    "Resources/UI01/IFTheme.uss", "Resources/UI01/IFScreens.uss",
    "Fonts/Inter-Regular.ttf", "Fonts/IBMPlexMono-Regular.ttf",
    "Fonts/OFL_Inter.txt", "Fonts/OFL_IBMPlexMono.txt",
    "Runtime/Demo/DemoWorkshop.cs", "Runtime/Demo/DemoCareerLog.cs",
    "Runtime/Demo/IFOfficeView.cs", "Runtime/Demo/IFWorkshopWindow.cs",
    "Runtime/Demo/UI03MainMenuDemo.cs", "Runtime/Demo/UI02DemoScreen.cs",
    "Runtime/Screens/IFMainHud.cs", "Core/HudModel.cs", "Editor/UI01EditorTools.cs",
}


def require(ok, message):
    if not ok:
        raise ValueError(message)


def no_link(path):
    """Never traverse symlinks or Windows junctions, including in selected roots."""
    info = path.lstat()
    require(not stat.S_ISLNK(info.st_mode) and not (
        getattr(info, "st_file_attributes", 0) & stat.FILE_ATTRIBUTE_REPARSE_POINT
    ), f"Bağlantı veya reparse point taranmadı: {path}")
    return info.st_mode


def check_path(path):
    for part in [*reversed(path.parents), path]:
        no_link(part)


def walk(folder):
    for entry in folder.iterdir():
        mode = no_link(entry)
        if stat.S_ISDIR(mode):
            yield from walk(entry)
        else:
            require(stat.S_ISREG(mode), f"Normal dosya bekleniyor: {entry}")
            yield entry


def read_dict(path):
    data = json.loads(path.read_text(encoding="utf-8-sig"))
    require(isinstance(data, dict), f"JSON nesnesi bekleniyor: {path}")
    return data


def checksum(path):
    return hashlib.sha256(path.read_bytes()).hexdigest()


def inventory(folder):
    check_path(folder)
    files = {}
    seen = set()
    for path in walk(folder):
        key = path.relative_to(folder).as_posix()
        require(key.casefold() not in seen, f"Yinelenen dosya adı: {key}")
        seen.add(key.casefold())
        files[key] = checksum(path)
    return files


def differences(expected, actual):
    keys = set(expected) | set(actual)
    return sorted(k for k in keys if expected.get(k) != actual.get(k))


def check_package(package):
    source = package / UI
    check_path(package / INDEX)
    expected = read_dict(package / INDEX)
    files = inventory(source)
    diff = differences(expected, files)
    require(not diff, f"Paket özeti uyuşmuyor: {', '.join(diff)}")
    require(REQUIRED <= files.keys(), f"Paket eksik: {sorted(REQUIRED - files.keys())}")
    require(not any(f.lower().endswith(".meta") for f in files),
            "Bu dağıtım .meta içermemeli. Unity GUID'leri projede üretilir.")
    paths = {f"{d}/{name}.asmdef": name for d, name in ASSEMBLIES.items()}
    require({k for k in files if k.lower().endswith(".asmdef")} == paths.keys(),
            "Paketin dört assembly tanımı eksik veya fazla.")
    for key, name in paths.items():
        require(read_dict(source / key).get("name") == name, f"Assembly adı uyuşmuyor: {key}")
    return files


def marker(project, report):
    check_path(project)
    for path in ("Assets", "Packages/manifest.json", "ProjectSettings/ProjectVersion.txt"):
        check_path(project / path)
    require((project / "Assets").is_dir(), "Assets klasörü yok.")
    version_file = project / "ProjectSettings/ProjectVersion.txt"
    matches = re.findall(r"(?m)^m_EditorVersion:[ \t]*(\S+)[ \t]*$",
                         version_file.read_text(encoding="utf-8-sig"))
    require(len(matches) == 1, "ProjectVersion.txt içinde tek bir m_EditorVersion gerekli.")
    version = report["editor_version"] = matches[0]
    require(re.fullmatch(VERSION, version),
            f"Proje Unity {version}. Hedef 6000.3.x LTS. Sürümü değiştirmeden uyuşmazlığı inceleyin.")
    dependencies = read_dict(project / "Packages/manifest.json").get("dependencies")
    require(isinstance(dependencies, dict), "Packages/manifest.json dependencies geçersiz.")
    if TEST_PACKAGE not in dependencies:
        report["warnings"].append("Test Framework doğrudan bağımlılık değil. Package Manager'da çözümlemeyi doğrulayın.")
    if os.path.lexists(project / "Temp/UnityLockfile"):
        report["warnings"].append("Temp/UnityLockfile bulundu. Açık proje veya eski kilit olabilir.")


def validate_editor(path, version):
    check_path(path)
    require(path.is_file() and path.name.casefold() == "unity.exe", f"Unity.exe bulunamadı: {path}")
    require(path.parent.name.casefold() == "editor" and path.parent.parent.name == version,
            f"Unity Hub yolu bekleniyor: {version}/Editor/Unity.exe")


def target_state(project, expected):
    target = project / UI
    for folder in (target.parent, target):
        matches = [p for p in folder.parent.iterdir() if p.name.casefold() == folder.name.casefold()]
        if not matches:
            meta = (folder.name + ".meta").casefold()
            require(not any(p.name.casefold() == meta for p in folder.parent.iterdir()),
                    f"Hedef yok ama .meta var, mevcut GUID korundu: {folder}.meta")
            return "ready"
        require(len(matches) == 1 and matches[0].name == folder.name,
                f"Klasör adında harf farkı veya çakışma: {folder}")
        require(stat.S_ISDIR(no_link(folder)), f"Klasör olması gerekiyor: {folder}")
    # Compare only package files. Import-generated .meta, demo scenes, etc. are left alone.
    observed = {p.relative_to(target).as_posix(): checksum(p) for p in walk(target)
                if p.relative_to(target).as_posix() in expected}
    diff = differences(expected, observed)
    require(not diff, f"UI01 zaten var, eksik veya farklı dosyalar: {', '.join(diff)}")
    return "present"


def collisions(project, files):
    names = {n.casefold() for n in ASSEMBLIES.values()}
    resources = ("resources/ui01/iftheme", "resources/ui01/ifscreens")
    count = 0
    for folder in (project / "Assets", project / "Packages"):
        for path in walk(folder):
            if project / UI in path.parents and path.relative_to(project / UI).as_posix() in files:
                continue
            ext = path.suffix.casefold()
            if ext == ".asmdef":
                name = read_dict(path).get("name")
                require(isinstance(name, str) and name.strip(), f"Assembly adı eksik: {path}")
                require(name.casefold() not in names, f"Assembly çakışması: {name} ({path})")
                count += 1
            if ext == ".dll":
                require(path.stem.casefold() not in names, f"Assembly DLL çakışması: {path}")
            if ext != ".meta":
                key = "/".join(path.with_suffix("").parts[-3:]).casefold()
                require(key not in resources, f"Resources anahtarı çakışıyor: {path}")
    return count


def install(package, project, expected):
    # Keep all intermediate content outside Assets. Do not create/merge into an existing UI01.
    with tempfile.TemporaryDirectory(dir=project, prefix=".if-ui-") as tmp:
        stage = Path(tmp) / UI
        for key, digest in expected.items():
            src = package / UI / key
            check_path(src)
            data = src.read_bytes()
            require(hashlib.sha256(data).hexdigest() == digest, f"Kopyalama sırasında kaynak değişti: {key}")
            dest = stage / key
            dest.parent.mkdir(parents=True, exist_ok=True)
            with dest.open("xb") as file:
                file.write(data)
        require(inventory(stage) == expected, "Ara kopya SHA-256 denetimini geçemedi.")
        check_path(project / "Assets")
        require(target_state(project, expected) == "ready", "Kurulum sırasında hedef değişti.")
        require(not os.path.lexists(project / "Temp/UnityLockfile"),
                "Unity kilidi var. Editörü kapatın ve tekrar kontrol edin.")
        target = project / UI
        if not target.parent.exists():
            stage, target = stage.parent, target.parent
        require(not os.path.lexists(target), f"Hedef oluştu, işlem durduruldu: {target}")
        stage.rename(target)


def audit(package, project, apply=False, editor=None):
    report = {"status": "blocked", "project": str(project), "warnings": [], "test_assembly": TESTS}
    try:
        require(package != project and project not in package.parents and package not in project.parents,
                "Paket ve proje birbirinden ayrı klasörlerde olmalı.")
        files = check_package(package)
        report["files"] = len(files)
        marker(project, report)
        if editor:
            validate_editor(editor, report["editor_version"])
            report["editor_hub_path"] = str(editor)
        state = target_state(project, files)
        report["other_asmdefs"] = collisions(project, files)
        if apply:
            require(state == "ready", "UI01 zaten kurulu. Üzerine yazılmadı.")
            require(not os.path.lexists(project / "Temp/UnityLockfile"),
                    "Unity kilidi var. Editörü kapatın ve tekrar kontrol edin.")
            install(package, project, files)
            state = "copied"
        report["status"] = state
    except (OSError, ValueError, RecursionError) as exc:
        report["error"] = str(exc)
    return report


def absolute(arg):
    return Path(os.path.abspath(arg))


def main():
    parser = argparse.ArgumentParser(description=__doc__)
    parser.add_argument("--project", required=True, type=absolute, help="Unity projesi kökü")
    parser.add_argument("--editor", type=absolute, help="İsteğe bağlı Unity Hub Unity.exe yolu")
    parser.add_argument("--apply", action="store_true", help="Yalnız boş hedefe ilk kurulum")
    args = parser.parse_args()
    report = audit(absolute(__file__).parents[2], args.project, args.apply, args.editor)
    print(json.dumps(report, indent=2, ensure_ascii=False))
    return int(report["status"] == "blocked")


if __name__ == "__main__":
    sys.exit(main())
