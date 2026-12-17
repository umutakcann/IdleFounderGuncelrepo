"""Paket üretimi içindir. Unity projesinde çalıştırılmaz."""
import argparse
import json
from pathlib import Path
from check_ui import INDEX, UI, check_path, inventory, require


def write_manifest(package):
    check_path((package / INDEX).parent)
    require(not (package / "ProjectSettings").exists(), "Unity projesi yerine dağıtım klasörü bekleniyor.")
    contents = inventory(package / UI)
    with (package / INDEX).open("x", encoding="utf-8") as output:
        json.dump(contents, output, sort_keys=True, indent=2)
        output.write("\n")
    print(f"SHA-256 • {len(contents)} dosya • {package / INDEX}")


if __name__ == "__main__":
    parser = argparse.ArgumentParser(description=__doc__)
    parser.add_argument("package", type=Path)
    write_manifest(parser.parse_args().package.absolute())
