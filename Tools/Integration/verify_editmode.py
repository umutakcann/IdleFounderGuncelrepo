"""Unity Test Runner'ın UI01 EditMode için ürettiği NUnit 3 XML'ini denetler."""

import argparse
import sys
import xml.etree.ElementTree as ET

ASSEMBLY = "IndieFounder.UI01.Tests.EditMode"
MAX_BYTES = 16 * 1024 * 1024


class NoDTD(ET.TreeBuilder):
    def doctype(self, name, pubid, system):
        raise ValueError("DTD içeren XML kabul edilmiyor.")


def verify(path, min_count=1):
    if min_count < 1:
        raise ValueError("--min-count en az 1 olmalı.")
    with open(path, "rb") as stream:
        data = stream.read(MAX_BYTES + 1)
    if len(data) > MAX_BYTES:
        raise ValueError("XML boyutu 16 MiB sınırını aşıyor.")
    root = ET.fromstring(data, parser=ET.XMLParser(target=NoDTD()))
    if root.tag != "test-run":
        raise ValueError("NUnit 3 test-run kökü bulunamadı.")

    assemblies = root.findall(".//test-suite[@type='Assembly']")
    if len(assemblies) != 1 or assemblies[0].get("name") not in (ASSEMBLY, ASSEMBLY + ".dll"):
        raise ValueError(f"Yalnızca {ASSEMBLY} derlemesinin sonuçlarını dışa aktarın.")
    assembly = assemblies[0]
    cases = list(assembly.iter("test-case"))
    count = len(cases)
    if count != len(root.findall(".//test-case")):
        raise ValueError("Hedef derlemenin dışında test var.")
    if count < min_count:
        raise ValueError(f"{count} test bulundu. En az {min_count} test bekleniyor.")

    seen = set()
    for case in cases:
        name = case.get("fullname")
        if not name or name in seen:
            raise ValueError("Testin tam adı eksik veya tekrarlanmış.")
        seen.add(name)
        if case.get("result") != "Passed":
            raise ValueError(f"{name} için sonuç {case.get('result', 'eksik')}.")
    if root.get("result") != "Passed" or any(
        suite.get("result") != "Passed" for suite in root.iter("test-suite")
    ):
        raise ValueError("Test koşusu veya alt gruplardan biri başarıyla bitmemiş.")

    # testcasecount keşfedilenleri, total ise filtre sonrası koşulanları sayar.
    for node in (root, assembly):
        for key in ("total", "passed", "failed", "skipped", "inconclusive"):
            expected = count if key in ("total", "passed") else 0
            if node.get(key) != str(expected):
                raise ValueError(f"{node.tag} içinde {key} değeri eksik veya {expected} ile uyuşmuyor.")
    return count


def main(argv=None):
    parser = argparse.ArgumentParser(description=__doc__)
    parser.add_argument("xml", help="NUnit 3 XML sonuç dosyası")
    parser.add_argument("--min-count", type=int, default=1, help="Beklenen en az test sayısı")
    args = parser.parse_args(argv)
    try:
        count = verify(args.xml, args.min_count)
    except (OSError, ValueError, ET.ParseError, LookupError) as exc:
        print(f"Doğrulama başarısız. {exc}", file=sys.stderr)
        return 1
    print(f"{ASSEMBLY} için XML doğrulandı. {count}/{count} test geçti.")
    return 0


if __name__ == "__main__":
    sys.exit(main())
