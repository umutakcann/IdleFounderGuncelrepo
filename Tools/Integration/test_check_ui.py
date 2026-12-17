"""Geçici dosyalarla ön denetim ve ilk kurulum testleri. Unity çalışmaz."""
import json
from pathlib import Path
import shutil
import subprocess
import sys
import tempfile
import unittest
from unittest import mock

import check_ui as ui


def put(path, content=""):
    path.parent.mkdir(parents=True, exist_ok=True)
    path.write_text(content, encoding="utf-8")
    return path


def footprint(folder):
    return [(str(p.relative_to(folder)), p.read_bytes() if p.is_file() else None)
            for p in sorted(folder.rglob("*")) if not p.is_symlink()]


class PreflightTests(unittest.TestCase):
    def setUp(self):
        temp = tempfile.TemporaryDirectory()
        self.addCleanup(temp.cleanup)
        self.root = Path(temp.name).resolve()
        self.project = self.root / "Şirketim 3D"
        self.source = self.root / "UI paketi"
        self.target = self.project / ui.UI
        self.version = put(self.project / "ProjectSettings/ProjectVersion.txt",
                           "m_EditorVersion: 6000.3.8f1\nm_EditorVersionWithRevision: x\n")
        self.manifest = put(self.project / "Packages/manifest.json",
                            '{"dependencies":{"com.unity.test-framework":"1.6.0"}}')
        put(self.project / "Assets/Game.cs", "class Game {}")
        put(self.project / "Assets/Game.cs.meta", "guid: 00")
        put(self.project / "Packages/com.game/Game.asmdef", '{"name":"Game"}')
        for key in ui.REQUIRED:
            put(self.source / ui.UI / key, key)
        for sub, name in ui.ASSEMBLIES.items():
            put(self.source / ui.UI / sub / (name + ".asmdef"), json.dumps({"name": name}))
        self.seal()

    def seal(self):
        put(self.source / ui.INDEX, json.dumps(ui.inventory(self.source / ui.UI)))

    def check(self, status="blocked", apply=True, **kwargs):
        before = footprint(self.project)
        result = ui.audit(self.source, self.project, apply=apply, **kwargs)
        if status != "copied":
            self.assertEqual(before, footprint(self.project))
        self.assertEqual(result["status"], status, result)
        return result

    def test_default_cli_read_only(self):
        script = self.source / ui.INDEX.parent / "check_ui.py"
        shutil.copyfile(ui.__file__, script)
        before = footprint(self.root)
        result = subprocess.run([sys.executable, "-B", str(script), "--project", str(self.project)],
                                capture_output=True, encoding="utf-8", check=True)
        self.assertEqual(json.loads(result.stdout)["status"], "ready")
        self.assertEqual(before, footprint(self.root))

    def test_new_install_then_read_only(self):
        self.check("copied")
        self.assertEqual(ui.inventory(self.target), ui.inventory(self.source / ui.UI))
        put(self.target / "Core/HudModel.cs.meta", "guid: 001")
        put(self.target / "Scenes/Demo.unity")
        self.check("present", apply=False)
        self.check()

    def test_existing_parent_keeps_guids(self):
        meta = put(self.project / "Assets/IndieFounder.meta", "guid: parent")
        original = put(self.target.parent / "Game.cs.meta", "guid: game")
        self.check("copied")
        self.assertEqual(meta.read_text(), "guid: parent")
        self.assertEqual(original.read_text(), "guid: game")

    def test_invalid_version_or_markers(self):
        self.version.write_text("m_EditorVersion: 6000.4.5f1")
        self.assertEqual(self.check()["editor_version"], "6000.4.5f1")
        self.version.write_text("m_EditorVersion: 6000.3.8f1\nm_EditorVersion: 6000.4.0f1")
        self.check()
        self.version.unlink()
        self.check()

    def test_invalid_manifest_and_missing_direct_framework(self):
        self.manifest.write_text('{"dependencies":[]}')
        self.check()
        self.manifest.write_text('{"dependencies":{}}')
        self.assertTrue(self.check("ready", apply=False)["warnings"])

    def test_hub_editor_path(self):
        path = put(self.root / "6000.3.8f1/Editor/Unity.exe")
        wrong = put(self.root / "6000.3.9f1/Editor/Unity.exe")
        self.check("ready", apply=False, editor=path)
        self.check(editor=wrong)

    def test_partial_install_and_orphan_meta(self):
        put(self.project / "Assets/IndieFounder.meta", "guid: aa")
        self.check()
        put(self.target.with_suffix(".meta"), "guid: bb")
        self.check()
        put(self.target / "Core/HudModel.cs", "local changes")
        self.check()

    def test_case_only_conflict(self):
        put(self.target.parent / "ui01/Game.cs")
        self.check()

    def test_open_unity_project(self):
        put(self.project / "Temp/UnityLockfile")
        self.assertTrue(self.check("ready", apply=False)["warnings"])
        self.check()

    def test_collision_in_embedded_package_and_assets(self):
        for relative, content in (
            ("Packages/mine/Name.asmdef", '{"name":"indiefounder.ui01.core"}'),
            ("Assets/Plugin/IndieFounder.UI01.Runtime.dll", ""),
            ("Assets/Custom/Resources/UI01/IFTheme.uss", ""),
            ("Assets/Resources/ui01/IFScreens.asset", ""),
            ("Assets/Malformed.asmdef", "{"),
        ):
            with self.subTest(relative=relative):
                path = put(self.project / relative, content)
                self.check()
                path.unlink()

    def test_malformed_assembly_even_with_new_manifest(self):
        put(self.source / ui.UI / "Core/IndieFounder.UI01.Core.asmdef", '{"name":"Shadow"}')
        self.seal()
        self.check()

    def test_tampered_package(self):
        put(self.source / ui.UI / "Core/HudModel.cs", "unexpected content")
        self.check()

    def test_symlinked_project_folder(self):
        outside = self.root / "outside"
        outside.mkdir()
        try:
            self.target.parent.symlink_to(outside, target_is_directory=True)
        except OSError as exc:
            self.skipTest(str(exc))
        self.check()
        self.assertFalse(any(outside.iterdir()))

    def test_symlinked_package_file(self):
        try:
            (self.source / ui.UI / "shortcut").symlink_to(self.manifest)
        except OSError as exc:
            self.skipTest(str(exc))
        self.assertIn("reparse", self.check()["error"])

    def test_hidden_extra_assembly_in_installed_tree(self):
        self.check("copied")
        put(self.target / "extra.asmdef", '{"name":"IndieFounder.UI01.Core"}')
        self.check(apply=False)

    def test_rename_failure_cleans_stage(self):
        with mock.patch.object(Path, "rename", side_effect=OSError("locked")):
            self.assertIn("locked", self.check()["error"])


if __name__ == "__main__":
    unittest.main()
