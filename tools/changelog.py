#!/usr/bin/env python3
"""Verify AnodE WhisperX bilingual changelogs (README.md & README.fa.md) and build release notes.

Usage:
  python3 tools/changelog.py check [--version 2.1.0]
  python3 tools/changelog.py release-notes [--version 2.1.0] [--out release-notes.md]
"""

from __future__ import annotations

import argparse
import pathlib
import re
import sys
import unicodedata

ROOT = pathlib.Path(__file__).resolve().parents[1]
PROPS = ROOT / "Directory.Build.props"
README_EN = ROOT / "README.md"
README_FA = ROOT / "README.fa.md"
RELEASE_TEMPLATE = ROOT / ".github" / "release-notes.md"


def read_props_version() -> str:
    text = PROPS.read_text(encoding="utf-8")
    m = re.search(r"<Version>\s*([0-9]+(?:\.[0-9]+)*)\s*</Version>", text)
    if not m:
        raise SystemExit(f"Could not find <Version> in {PROPS}")
    return m.group(1)


def extract_section(text: str, heading_pattern: str) -> str | None:
    lines = text.splitlines()
    start = None
    rx = re.compile(heading_pattern)
    for i, line in enumerate(lines):
        if rx.match(line.strip()):
            start = i + 1
            break
    if start is None:
        return None

    end = len(lines)
    for i in range(start, len(lines)):
        s = lines[i].strip()
        if s.startswith("## ") or s.startswith("### ") or s == "---":
            end = i
            break
    return "\n".join(lines[start:end]).strip()


def _has_persian(s: str) -> bool:
    return any(unicodedata.bidirectional(c) == "AL" for c in s)


def _first_strong_bidi(s: str) -> tuple[str | None, str]:
    s = re.sub(r"^[\s>#*\-0-9.]+", "", s)
    s = re.sub(r"\[([^\]]+)\]\([^\)]+\)", r"\1", s)
    s = s.replace("**", "").replace("*", "").replace("`", "")
    # Skip FSI..PDI isolated runs just as HTML dir="auto" does
    s = re.sub(r"\u2066[^\u2069]*\u2069", "", s)
    for ch in s:
        b = unicodedata.bidirectional(ch)
        if b in ("L", "R", "AL"):
            return b, ch
    return None, ""


def check_rtl_structure(fa_text: str) -> list[str]:
    errors: list[str] = []
    if '<a href="README.md">' not in fa_text:
        errors.append("README.fa.md is missing the top link to README.md")

    depth = 0
    in_fence = False
    prev_blank = True
    for lineno, raw in enumerate(fa_text.splitlines(), start=1):
        s = raw.strip()
        if s.startswith("```"):
            if not in_fence:
                if depth > 0:
                    errors.append(
                        f"README.fa.md:{lineno}: fenced code block starts inside an open <div dir=\"rtl\"> (close </div> before code blocks)"
                    )
                in_fence = True
            else:
                in_fence = False
            prev_blank = True
            continue
        if in_fence:
            continue

        opens = len(re.findall(r'<div\s+dir="rtl"\s*>', s))
        closes = len(re.findall(r"</div>", s))
        depth += opens - closes
        if depth < 0:
            errors.append(f"README.fa.md:{lineno}: unmatched </div>")
            depth = 0

        if not s or s.startswith("<") or s.startswith("![") or s == "---":
            prev_blank = True
            continue

        # GitHub injects dir="auto" on every <p>, <li>, <h*>, <td>.
        # Ensure every Persian block / list item / heading / table cell begins with an RTL strong character!
        if s.startswith("|"):
            cells = [c.strip() for c in s.strip("|").split("|")]
            for ci, cell in enumerate(cells):
                if _has_persian(cell):
                    b, ch = _first_strong_bidi(cell)
                    if b == "L":
                        errors.append(
                            f"README.fa.md:{lineno} (table cell {ci + 1}): Persian cell starts with LTR char {ch!r}; start with a Persian word so GitHub dir=\"auto\" renders RTL"
                        )
            prev_blank = False
        else:
            is_new_block = prev_blank or bool(re.match(r"^(#{1,6}\s|[-*+]\s|\d+\.\s|>\s)", s))
            if is_new_block and _has_persian(s):
                b, ch = _first_strong_bidi(s)
                if b == "L":
                    errors.append(
                        f"README.fa.md:{lineno}: Persian block starts with LTR char {ch!r}; start with a Persian word so GitHub dir=\"auto\" renders RTL"
                    )
            prev_blank = False

        # Ensure tricky inline LTR operators (.NET, C/C++, llama.cpp + Hy-MT3, اینتل/AMD) are isolated with FSI/PDI
        cleaned = re.sub(r"\u2066[^\u2069]*\u2069", "", raw)
        cleaned = re.sub(r"\]\([^\)]+\)", "]()", cleaned)
        for m in re.finditer(
            r"(?<!\w)(\.[A-Za-z][A-Za-z0-9_.-]*)|([A-Za-z0-9.]+\s*\+\s*[A-Za-z0-9.]+)|([A-Za-z0-9]+/[A-Za-z0-9+.-]+)|([\u0600-\u06FF]/[A-Za-z]+)|([A-Za-z]+/[\u0600-\u06FF])",
            cleaned,
        ):
            tok = m.group(0)
            if "http" in tok:
                continue
            errors.append(
                f"README.fa.md:{lineno}: un-isolated LTR token {tok!r}; wrap in Unicode FSI/PDI (⁦...⁩) to prevent bidi scrambling"
            )

    if in_fence:
        errors.append("README.fa.md: unclosed fenced code block")
    if depth != 0:
        errors.append(f"README.fa.md: unbalanced <div dir=\"rtl\"> tags (remaining open: {depth})")
    return errors


def load_changelogs(version: str) -> tuple[str, str]:
    en_text = README_EN.read_text(encoding="utf-8")
    fa_text = README_FA.read_text(encoding="utf-8")

    errors: list[str] = []
    if '<a href="README.fa.md">فارسی</a>' not in en_text:
        errors.append("README.md is missing the top link to README.fa.md")

    errors.extend(check_rtl_structure(fa_text))

    v_esc = re.escape(version)
    en_body = extract_section(en_text, rf"^###\s+v{v_esc}\b")
    if not en_body:
        errors.append(
            f"README.md is missing a non-empty changelog section '### v{version} (YYYY-MM-DD)'"
        )

    fa_body = extract_section(fa_text, rf"^###\s+(?:نسخه‌ی|نسخه|v)\s*{v_esc}\b")
    if not fa_body:
        errors.append(
            f"README.fa.md is missing a non-empty changelog section '### نسخه‌ی {version} (YYYY-MM-DD)'"
        )

    if errors:
        for err in errors:
            print(f"ERROR: {err}", file=sys.stderr)
        raise SystemExit(1)

    assert en_body is not None and fa_body is not None
    return en_body, fa_body


def cmd_check(version: str) -> None:
    en_body, fa_body = load_changelogs(version)
    print(
        f"OK: v{version} verified in README.md ({len(en_body)} chars) "
        f"and README.fa.md ({len(fa_body)} chars), RTL/LTR tags balanced."
    )


def cmd_release_notes(version: str, out_path: str | None) -> None:
    en_body, fa_body = load_changelogs(version)
    template = RELEASE_TEMPLATE.read_text(encoding="utf-8").strip()

    parts = [
        f"## AnodE WhisperX v{version}",
        "",
        en_body,
        "",
        "---",
        "",
        '<div dir="rtl">',
        "",
        f"## زیرنویس‌ساز AnodE WhisperX نسخه‌ی {version}",
        "",
        fa_body,
        "",
        "</div>",
        "",
        "---",
        "",
        template,
        "",
    ]
    output = "\n".join(parts)

    if out_path:
        pathlib.Path(out_path).write_text(output, encoding="utf-8")
        print(f"Wrote release notes for v{version} to {out_path}")
    else:
        sys.stdout.write(output)


def main() -> None:
    parser = argparse.ArgumentParser(description=__doc__)
    sub = parser.add_subparsers(dest="cmd", required=True)

    p_check = sub.add_parser("check", help="Verify README.md and README.fa.md changelogs")
    p_check.add_argument("--version", help="Version without leading v (default: Directory.Build.props)")

    p_notes = sub.add_parser("release-notes", help="Generate bilingual GitHub release notes")
    p_notes.add_argument("--version", help="Version without leading v (default: Directory.Build.props)")
    p_notes.add_argument("--out", help="Write output to this file instead of stdout")

    args = parser.parse_args()
    version = (args.version or read_props_version()).lstrip("v")

    if args.cmd == "check":
        cmd_check(version)
    elif args.cmd == "release-notes":
        cmd_release_notes(version, args.out)


if __name__ == "__main__":
    main()
