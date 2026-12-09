"""Tests for the workflow-wave lock handling in .claude/bin/super-board-status.py.

Run: python3 -m unittest discover -s tests/super-board
"""

import importlib.util
import tempfile
import unittest
from pathlib import Path

ROOT = Path(__file__).resolve().parents[2]
SPEC = importlib.util.spec_from_file_location(
    "sb_status", ROOT / ".claude" / "bin" / "super-board-status.py"
)
sb = importlib.util.module_from_spec(SPEC)
SPEC.loader.exec_module(sb)

LOCK = "SLUG=auth0management\nSTARTED=2026-12-09T22:39:42Z\n"
STARTED_EPOCH = 1796855982  # 2026-12-09T22:39:42Z
NOW = STARTED_EPOCH + 720


def head(wave, run_active=False, active=0, cards=()):
    return "\n".join(sb.render_workers_head(wave, run_active, active, 3, "bot", list(cards), NOW))


class WaveLockTests(unittest.TestCase):
    def read(self, text):
        with tempfile.TemporaryDirectory() as d:
            p = Path(d) / "workflow-wave.lock"
            if text is not None:
                p.write_text(text)
            return sb.read_wave_lock(p)

    def test_lock_present_workers_names_wave_and_start_time(self):
        wave = self.read(LOCK)
        out = head(wave, cards=[5, 11])
        self.assertEqual(wave["epoch"], STARTED_EPOCH)
        self.assertIn("workflow wave active: auth0management", out)
        self.assertIn("2026-12-09T22:39:42Z (12m ago)", out)
        self.assertIn("#5, #11", out)
        self.assertNotIn("no active run", out)

    def test_lock_present_health_is_not_idle(self):
        line = sb.render_wave_health(self.read(LOCK), NOW)
        self.assertIn("workflow wave running", line)
        self.assertNotIn("no run today", line)
        self.assertNotIn("idle", line)

    def test_no_lock_and_no_log_lines_is_unchanged(self):
        self.assertIsNone(self.read(None))
        self.assertEqual(
            head(None),
            "▎Workers  (claim: bot)\n   (no active run — `super-board run` to start)",
        )

    def test_legacy_run_without_lock_is_unchanged(self):
        self.assertEqual(
            head(None, run_active=True), "▎Workers  (claim: bot · 0/3 active)\n   (idle)"
        )


if __name__ == "__main__":
    unittest.main()
