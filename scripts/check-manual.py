#!/usr/bin/env python3
"""Fails when a page of the user manual references a local image that does not exist.

Zensical checks links and anchors, but not image files.
"""
import re
import sys
from pathlib import Path
from urllib.parse import unquote

# Markdown images ![alt](target "title") and HTML <img src="target">.
IMAGE = re.compile(r'!\[[^\]]*\]\(\s*<?([^)\s>]+)|<img\b[^>]*?\bsrc="([^"]+)"')


def missing_images(root: Path):
    for page in sorted(root.rglob("*.md")):
        for number, line in enumerate(page.read_text(encoding="utf-8").splitlines(), 1):
            for match in IMAGE.finditer(line):
                target = match.group(1) or match.group(2)
                if "://" in target or target.startswith("data:"):
                    continue
                if not (page.parent / unquote(target.split("#")[0].split("?")[0])).is_file():
                    yield page, number, target


def main() -> int:
    root = Path(__file__).resolve().parent.parent / "docs" / "manual"
    found = list(missing_images(root))
    for page, number, target in found:
        print(f"{page}:{number}: missing image {target}", file=sys.stderr)
    return 1 if found else 0


if __name__ == "__main__":
    sys.exit(main())
