from find_projects import find
from pathlib import Path
from tempfile import TemporaryDirectory
from unittest import TestCase

class DiscoveryTests(TestCase):
    def test_separate_projects(self):
        with TemporaryDirectory() as tmp:
            root=Path(tmp)
            for name in ["Cargo District","Indie Founder","Library/ignored"]:
                p=root/name
                for f in ["Assets","ProjectSettings","Packages"]: (p/f).mkdir(parents=True,exist_ok=True)
                (p/"ProjectSettings/ProjectVersion.txt").write_text("m_EditorVersion: 6000.4.5f1")
                (p/"Packages/manifest.json").write_text("{}")
                (p/"ProjectSettings/ProjectSettings.asset").write_text("  productName: "+name+"\n")
            folder=root/"Indie Founder/Assets/IndieFounder/Core"
            folder.mkdir(parents=True)
            (folder/"IFGame.cs").touch()
            hits=list(find(root,4,[]))
            self.assertEqual(2,len(hits))
            self.assertEqual(["Indie Founder"],[x["product"] for x in hits if x["hints"]])
            self.assertEqual({"6000.4.5f1"},{x["version"] for x in hits})
            self.assertEqual([],list(find(root,0,[])))

    def test_partial_package_is_not_a_project(self):
        with TemporaryDirectory() as tmp:
            root=Path(tmp)
            (root/"Assets/IndieFounder/UI01").mkdir(parents=True)
            self.assertEqual([],list(find(root,5,[])))
