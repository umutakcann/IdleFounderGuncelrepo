"""Sentetik NUnit 3 kayıtlarıyla XML denetimi. Unity gerektirmez."""

import contextlib
import io
import tempfile
import unittest
from pathlib import Path

from verify_editmode import ASSEMBLY, main

SUMMARY = 'result="Passed" total="2" passed="2" failed="0" skipped="0" inconclusive="0"'
REPORT = f"""<test-run {SUMMARY} testcasecount="90">
  <test-suite type="TestSuite" result="Passed">
    <test-suite type="Assembly" name="{ASSEMBLY}.dll" {SUMMARY}>
      <test-case fullname="IndieFounder.UI01.Tests.Example.A" result="Passed" />
      <test-case fullname="IndieFounder.UI01.Tests.Example.B" result="Passed" />
    </test-suite>
  </test-suite>
</test-run>"""


class EditModeReportTests(unittest.TestCase):
    def check_report(self, data, expected=1, minimum=1):
        with tempfile.TemporaryDirectory() as directory:
            path = Path(directory) / "UI çıktısı.xml"
            if data is not None:
                path.write_bytes(data if isinstance(data, bytes) else data.encode())
            output = io.StringIO()
            with contextlib.redirect_stderr(output), contextlib.redirect_stdout(output):
                result = main([str(path), "--min-count", str(minimum)])
            self.assertEqual(result, expected, output.getvalue())

    def test_filtered_run(self):
        self.check_report(REPORT, expected=0, minimum=2)
        self.check_report(REPORT.replace(".dll", ""), expected=0)

    def test_too_few_or_invalid_minimum(self):
        self.check_report(REPORT, minimum=3)
        self.check_report(REPORT, minimum=0)

    def test_assembly_mismatch_or_external_case(self):
        self.check_report(REPORT.replace(ASSEMBLY, "Other"))
        self.check_report(REPORT.replace("</test-run>", "<test-case /></test-run>"))

    def test_missing_or_duplicate_case(self):
        self.check_report(REPORT.replace("Example.B", "Example.A"))
        self.check_report(REPORT.replace("test-case", "other"))
        self.check_report(REPORT.replace('total="2"', 'total="3"'))

    def test_failure_or_inconsistent_counts(self):
        for result in ("Failed", "Skipped", "Inconclusive"):
            with self.subTest(result=result):
                self.check_report(REPORT.replace('A" result="Passed"', f'A" result="{result}"'))
                self.check_report(REPORT.replace(result.lower() + '="0"', result.lower() + '="1"'))
        self.check_report(REPORT.replace('result="Passed"', 'result="Failed"', 1))
        self.check_report(REPORT.replace('type="TestSuite" result="Passed"', 'result="Failed"'))

    def test_wrong_format_or_unreadable(self):
        for data in (None, "", "<test-run>", "<test-results/>", "<testsuite/>"):
            self.check_report(data)

    def test_dtd_rejected_including_utf16(self):
        xml = '<!DOCTYPE test-run [<!ENTITY x "value">]>' + REPORT
        self.check_report(xml)
        self.check_report(xml.encode("utf-16"))


if __name__ == "__main__":
    unittest.main()
