"""Split the single-file Markdown of Castoriadis's "The Imaginary Institution
of Society" into one file per chapter, following Documents/workers_councils/
as the model for a book in parts (see AGENTS.md, "Books split into chapters").

Input facts it relies on (as written by the converter since removed,
pdf_to_markdown_iis.py, which is in the git history):
  YAML front matter              skipped; the chapter files get their own
  "# The Imaginary Institution   the title, then "**author**" and the
  of Society"                    translator and publisher; these go in the
                                 folder's README.md
  "# Preface"                    the preface: file 00a
  "# Part I: Title"              a part: no file of its own, but its name goes
                                 in its chapters' front matter and the contents
  "## N. Title"                  a chapter: files 01-07 (the book numbers its
                                 chapters straight through the parts). In its
                                 file every heading moves up a level, so the
                                 chapter title is "#" and its sections "##"
  footnotes                      labelled "<chapter>-<n>" ("3-2", "preface-1"),
                                 defined at the end of their chapter. In a
                                 chapter file the prefix is dropped ("[^2]")

The chapter folder is generated: make corrections in the single file and
re-run this script. Old numbered .md files in the folder that
this run did not write are deleted.

Usage: python scripts/split_chapters_iis.py [Documents/The_Imaginary_Institution_of_Society.md [Documents/The_Imaginary_Institution_of_Society]]
"""
import os
import re
import sys

from markdown_header import read_front_matter, split_front_matter
from split_chapters_tns import (Anchors, anchor, headings, nav, relabel_footnotes,
                                rewrite_links, strip_blank, words)

BOOK = "The Imaginary Institution of Society"
AUTHOR = "Cornelius Castoriadis"


def split(text):
    """(title page lines, [(kind, heading, [lines])]) with kind "front",
    "part" or "chapter"."""
    title_page, sections, fenced = None, [], False
    for line in text.split("\n"):
        if line.startswith(("```", "~~~")):
            fenced = not fenced
        if not fenced and line.startswith("# "):
            heading = line[2:].strip()
            if title_page is None:
                if heading != BOOK:
                    sys.exit(f"expected '# {BOOK}' first, found '# {heading}'")
                title_page = []
                continue
            kind = "part" if heading.startswith("Part ") else "front"
            sections.append((kind, heading, []))
        elif not fenced and line.startswith("## ") and re.match(r"## \d+\. ", line):
            sections.append(("chapter", line[3:].strip(), []))
        elif title_page is None:
            if line.strip():
                sys.exit(f"text before the first heading: {line[:60]!r}")
        elif sections:
            sections[-1][2].append(line)
        else:
            title_page.append(line)
    for kind, heading, lines in sections:
        if kind == "part" and any(l.strip() for l in lines):
            sys.exit(f"text between '{heading}' and its first chapter")
    return title_page, sections


def promote(lines):
    """Move every heading up one level ("### i. ..." -> "## i. ...")."""
    out, fenced = [], False
    for line in lines:
        if line.startswith(("```", "~~~")):
            fenced = not fenced
        if not fenced and re.match(r"#{2,6} ", line):
            line = line[1:]
        out.append(line)
    return out


def front_matter(title, part, prev, nxt):
    q = lambda s: '"' + s.replace("\\", "\\\\").replace('"', '\\"') + '"'
    lines = ["---", f"title: {q(title)}", f"book: {q(BOOK)}", f"author: {AUTHOR}"]
    if part:
        lines.append(f"part: {q(part)}")
    lines.append("up: README.md")
    if prev:
        lines.append(f"prev: {prev[0]}")
    if nxt:
        lines.append(f"next: {nxt[0]}")
    return "\n".join(lines + ["---"])


def build(text, slug, fields):
    """{file name: content} for the chapter folder, README.md included."""
    title_page, sections = split(text)

    files, part, front_count = [], None, 0  # [(name, nav title, heading, part, lines)]
    for kind, heading, lines in sections:
        if kind == "part":
            part = heading
            continue
        if kind == "front":
            name = f"00{chr(ord('a') + front_count)}_{words(heading)}.md"
            front_count += 1
            files.append((name, heading, heading, None, strip_blank(lines)))
            continue
        n, title = re.match(r"(\d+)\.\s*(.*)", heading).groups()
        name = f"{int(n):02d}_{words(title)}.md"
        if any(name == f[0] for f in files):
            sys.exit(f"two sections map to {name}")
        files.append((name, heading, heading, part, promote(strip_blank(lines))))

    # Anchors in the single file -> (chapter file, anchor there).
    whole, anchor_map = Anchors(), {}
    whole(BOOK)
    for _, text_ in headings(title_page):
        anchor_map[whole(text_)] = ("README.md", anchor(text_))
    for kind, heading, _ in sections:
        if kind == "part":
            anchor_map[whole(heading)] = ("README.md", anchor(heading))
    contents, last_part = [], None
    for name, title, heading, part_, lines in files:
        if part_ != last_part:
            contents.append(f"- {part_}")
            last_part = part_
        indent = "  " if part_ else ""
        local = Anchors()
        anchor_map[whole(heading)] = (name, local(heading))
        contents.append(f"{indent}- [{title}]({name})")
        for level, text_ in headings(lines):
            a = local(text_)
            anchor_map[whole(text_)] = (name, a)
            if level == 2:
                label = re.sub(r"\[\^[^\]]*\]", "", text_)
                contents.append(f"{indent}  - [{label}]({name}#{a})")

    out = {}
    for i, (name, title, heading, part_, lines) in enumerate(files):
        prev = files[i - 1][:2] if i else None
        nxt = files[i + 1][:2] if i + 1 < len(files) else None
        body = "\n".join(lines)
        body = relabel_footnotes(body, name)
        body = rewrite_links(body, name, slug, anchor_map)
        bar = nav(prev, nxt)
        fm_title = f"Chapter {heading}" if part_ else heading
        fm_title = re.sub(r"^Chapter (\d+)\. ", r"Chapter \1: ", fm_title)
        out[name] = (f"{front_matter(fm_title, part_, prev, nxt)}\n\n{bar}\n\n---\n\n"
                     f"# {heading}\n\n{body}\n\n---\n\n{bar}\n")

    intro = "\n".join(strip_blank(title_page))
    details = []
    if fields.get("first_published"):
        details.append(f"First published: {fields['first_published']}.")
    if fields.get("edition"):
        details.append(f"This edition: {fields['edition']}.")
    pdf = fields.get("source", "")
    if pdf.endswith(".pdf"):
        details.append(f"Converted from [the scanned PDF](../{pdf}); see "
                       f"[the notes on the conversion](../../notes/{slug}.md).")
    out["README.md"] = (
        f"# {BOOK}\n\n{intro}\n\n" + "".join(f"{d}\n\n" for d in details)
        + f"The whole book is also available as a single file: "
        f"[{slug}.md](../{slug}.md).\n\n---\n\n## Contents\n\n"
        + "\n".join(contents)
        + f"\n\n---\n\n[Start reading: {files[0][1]} →]({files[0][0]})\n")
    return out


def main():
    src = sys.argv[1] if len(sys.argv) > 1 else "Documents/The_Imaginary_Institution_of_Society.md"
    dst = sys.argv[2] if len(sys.argv) > 2 else os.path.splitext(src)[0]
    slug = os.path.basename(os.path.normpath(dst))
    with open(src, encoding="utf-8") as f:
        text = f.read()
    files = build(split_front_matter(text)[1], slug, read_front_matter(text))

    os.makedirs(dst, exist_ok=True)
    for old in sorted(os.listdir(dst)):
        if re.fullmatch(r"\d\d[a-z]?_.*\.md", old) and old not in files:
            os.remove(os.path.join(dst, old))
            print(f"removed {old}")
    for name, content in files.items():
        with open(os.path.join(dst, name), "w", encoding="utf-8", newline="\n") as f:
            f.write(content)
    print(f"wrote {len(files)} files to {dst}")


if __name__ == "__main__":
    main()
