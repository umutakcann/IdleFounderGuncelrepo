"""Read-only Unity project locator. Does not open the editor, archives or user saves."""
import argparse, json, os, re, stat
from pathlib import Path

IGNORED = {"library", "logs", "temp", "obj", "build", "builds", "node_modules",
           "usersettings", "packages", "assets", "projectsettings", "cache", "bin"}

def linked(p):
    flags = p.lstat()
    return stat.S_ISLNK(flags.st_mode) or bool(getattr(flags, "st_file_attributes", 0) & stat.FILE_ATTRIBUTE_REPARSE_POINT)

def regular(root, key):
    path = root
    for part in Path(key).parts:
        path = path / part
        if not path.exists() or linked(path):
            return False
    return path.is_file()

def find(root, depth, errors):
    if not root.is_dir() or any(linked(n) for n in [root,*root.parents]):
        errors.append(f"Okunamadı veya bağlantı: {root}")
        return
    for folder, children, files in os.walk(root, onerror=lambda e: errors.append(str(e))):
        f = Path(folder)
        try:
            if (regular(f,"ProjectSettings/ProjectVersion.txt") and regular(f,"Packages/manifest.json")
                and (f/"Assets").is_dir() and not linked(f/"Assets")):
                raw=(f/"ProjectSettings/ProjectVersion.txt").read_text(encoding="utf-8-sig",errors="replace")
                ver=re.search(r"(?m)^m_EditorVersion:\s*(\S+)",raw)
                name=""
                if regular(f,"ProjectSettings/ProjectSettings.asset"):
                    match=re.search(r"(?m)^\s*productName:[ \t]*(.*)$",(f/"ProjectSettings/ProjectSettings.asset").read_text(encoding="utf-8-sig",errors="replace"))
                    if match: name=match[1].strip()
                hints=[i for i in ["Core/IFGame.cs","Runtime/OS/Apps.cs","Scenes/S05.unity","Core/Balance.cs","UI01/Core/HudModel.cs"] if regular(f,"Assets/IndieFounder/"+i)]
                yield dict(project=str(f),version=ver[1] if ver else None,product=name,hints=hints)
                children.clear()
            elif len(f.relative_to(root).parts)>=depth:
                children.clear()
            else:
                children[:]=[n for n in children if not n.startswith(".") and n.casefold() not in IGNORED and not linked(f/n)]
        except (OSError,ValueError) as e:
            errors.append(str(e))
            children.clear()

if __name__ == "__main__":
    parser=argparse.ArgumentParser(description="Yalnızca belirttiğiniz klasörlerde Unity proje köklerini listeler.")
    parser.add_argument("roots",nargs="+")
    parser.add_argument("--depth",type=int,default=5,choices=range(0,13))
    args=parser.parse_args()
    errors=[]
    hits={item["project"]:item for root in args.roots for item in find(Path(os.path.abspath(root)),args.depth,errors)}
    print(json.dumps({"projects":list(hits.values()),"warnings":errors},ensure_ascii=False,indent=2))
