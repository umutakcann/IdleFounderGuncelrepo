"""Build or verify the public version of İlk Stüdyom using local resources."""
from argparse import ArgumentParser
from base64 import b64encode
import json
from pathlib import Path
import re
from xml.etree import ElementTree


ROOT = Path(__file__).resolve().parent


def read(name):
    return (ROOT / name).read_text(encoding="utf-8")


def art(name):
    data = (ROOT / (name + ".svg")).read_bytes()
    root = ElementTree.fromstring(data)
    if root.tag != "{http://www.w3.org/2000/svg}svg":
        raise ValueError(f"Expected SVG root in {name}.svg")
    for element in root.iter():
        if element.tag.endswith("}script") or any(
            key.endswith("href") and not value.startswith("#")
            for key, value in element.attrib.items()
        ):
            raise ValueError(f"Unexpected script or external link in {name}.svg")
    return "data:image/svg+xml;base64," + b64encode(data).decode("ascii")


def make():
    html = read("layout.html")
    parts = {
        "STYLE": read("ui.css"),
        "ENGINE": read("engine.js"),
        "ROOM": read("room3d.js"),
        "UI": read("ui.js"),
        "DECOR": json.dumps([art(name) for name in ("vinyl", "reef", "gallery")]),
        "LOFT": art("loft"),
        "GIFT": art("gift"),
        "ART": json.dumps([art(name) for name in ("arcade", "camera", "server")]),
        "COVERS": json.dumps([art(name) for name in ("garden", "race", "orbit", "lantern", "citadel", "pulse")]),
    }
    for key, content in parts.items():
        token = f"__{key}__"
        if html.count(token) != 1:
            raise ValueError(f"Expected one {token} in layout.html")
        html = html.replace(token, content)
    if re.search(r"__[A-Z]+__", html):
        raise ValueError("Unresolved template token in page")
    for filename in set(re.findall(r"""[("'](media/[\w.-]+)""", html)):
        if not (ROOT / filename).is_file():
            raise FileNotFoundError(filename)
    return html.encode("utf-8")


if __name__ == "__main__":
    parser = ArgumentParser(description=__doc__)
    parser.add_argument("--check", action="store_true", help="Compare without writing")
    args = parser.parse_args()
    output = ROOT / "index.html"
    expected = make()
    if args.check:
        if not output.exists() or output.read_bytes() != expected:
            raise SystemExit("Rebuild index.html with python3 StudioWeb/build.py")
        print("OK: index.html matches source and artwork")
    else:
        output.write_bytes(expected)
        print(output.name, len(expected), "bytes")
