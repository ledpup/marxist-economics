"""Split the single-file Markdown of Rubin's "Essays on Marx's Theory of
Value" into one file per chapter, a book in parts on the model of
Documents/The_Imaginary_Institution_of_Society/ (see AGENTS.md, "Books split
into chapters").

Input facts it relies on (as joined by scripts/mia_book_to_markdown.py, then
corrected by hand):
  YAML front matter                skipped; the chapter files get their own
  "# Essays on Marx's Theory of    the title, then "**author**" and
  Value"                           marxists.org's "Published:" lines; these
                                   go in the folder's README.md
  "# Introduction: Commodity       Fredy Perlman's introduction: file 00a,
  Fetishism"                       with Perlman as its author
  "# Introduction"                 Rubin's introduction: file 00b
  "# I. Title", "# II. Title"      a part, with an introduction of its own
                                   before its first chapter: files 00c (Part I)
                                   and 07z (Part II, after chapter 7)
  "## Chapter One. Title"          a chapter: files 01-19 (the book numbers its
                                   chapters straight through the parts). In its
                                   file every heading moves up a level, so the
                                   chapter title is "#" and its sections "##"
  footnotes                        labelled "<chapter>-<n>" ("3-5",
                                   "perlman-1", "i-1"), defined at the end of
                                   their chapter. In a chapter file the prefix
                                   is dropped ("[^5]")
  links                            the figures, relative to Documents/
                                   ("Essays_on_Marxs_Theory_of_Value/figures/
                                   figure-17-1.jpg"); rewritten to be relative
                                   to the chapter folder

The chapter folder is generated: make corrections in the single file and
re-run this script. Old numbered .md files in the folder that this run did
not write are deleted; figures/ is left alone.

Usage: python scripts/split_chapters_emtv.py [Documents/Essays_on_Marxs_Theory_of_Value.md [Documents/Essays_on_Marxs_Theory_of_Value]]
"""
import os
import re
import sys

from markdown_header import read_front_matter, split_front_matter
from split_chapters_iis import promote
from split_chapters_tns import (Anchors, anchor, headings, nav, relabel_footnotes,
                                rewrite_links, strip_blank, words)

BOOK = "Essays on Marx's Theory of Value"
AUTHOR = "Isaak Illich Rubin"
PERLMAN = ("Introduction: Commodity Fetishism", "Fredy Perlman")
FRONT = {PERLMAN[0]: "00a", "Introduction": "00b"}
PARTS = {"I": "00c", "II": "07z"}
NUMBERS = ["One", "Two", "Three", "Four", "Five", "Six", "Seven", "Eight", "Nine",
           "Ten", "Eleven", "Twelve", "Thirteen", "Fourteen", "Fifteen", "Sixteen",
           "Seventeen", "Eighteen", "Nineteen"]


def split(text):
    """(title page lines, [(kind, heading, [lines])]) with kind "front",
    "part" or "chapter"; a part's lines are its introduction."""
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
            kind = "part" if re.match(r"[IVX]+\. ", heading) else "front"
            sections.append((kind, heading, []))
        elif not fenced and re.match(r"## Chapter \w+\. ", line):
            sections.append(("chapter", line[3:].strip(), []))
        elif title_page is None:
            if line.strip():
                sys.exit(f"text before the first heading: {line[:60]!r}")
        elif sections:
            sections[-1][2].append(line)
        else:
            title_page.append(line)
    return title_page, sections


def front_matter(title, author, part, prev, nxt):
    q = lambda s: '"' + s.replace("\\", "\\\\").replace('"', '\\"') + '"'
    lines = ["---", f"title: {q(title)}", f"book: {q(BOOK)}", f"author: {author}"]
    if part:
        lines.append(f"part: {q(part)}")
    lines.append("up: README.md")
    if prev:
        lines.append(f"prev: {prev[0]}")
    if nxt:
        lines.append(f"next: {nxt[0]}")
    return "\n".join(lines + ["---"])


def describe(kind, heading):
    """(file name, front-matter title) for one section."""
    if kind == "front":
        if heading not in FRONT:
            sys.exit(f"unexpected '#' heading: {heading}")
        return f"{FRONT[heading]}_{words(heading)}.md", heading
    if kind == "part":
        number, title = heading.split(". ", 1)
        if number not in PARTS:
            sys.exit(f"unexpected part: {heading}")
        return f"{PARTS[number]}_Part_{number}_{words(title)}.md", f"Part {number}: {title}"
    word, title = re.match(r"Chapter (\w+)\.\s*(.*)", heading).groups()
    if word not in NUMBERS:
        sys.exit(f"unexpected chapter number: {heading}")
    n = NUMBERS.index(word) + 1
    return f"{n:02d}_{words(title)}.md", f"Chapter {n}: {title}"


def build(text, slug, fields):
    """{file name: content} for the chapter folder, README.md included."""
    title_page, sections = split(text)

    files, part = [], None  # [(name, fm title, heading, kind, part, lines)]
    for kind, heading, lines in sections:
        if kind == "part":
            part = heading
        name, title = describe(kind, heading)
        if any(name == f[0] for f in files):
            sys.exit(f"two sections map to {name}")
        lines = promote(strip_blank(lines)) if kind == "chapter" else strip_blank(lines)
        files.append((name, title, heading, kind, part if kind != "front" else None, lines))
    files.sort(key=lambda f: f[0])

    # Anchors in the single file -> (chapter file, anchor there).
    whole, anchor_map = Anchors(), {}
    whole(BOOK)
    for _, text_ in headings(title_page):
        anchor_map[whole(text_)] = ("README.md", anchor(text_))
    contents = []
    for name, title, heading, kind, part_, lines in files:
        indent = "  " if kind == "chapter" else ""
        local = Anchors()
        anchor_map[whole(heading)] = (name, local(heading))
        by = f" ({PERLMAN[1]})" if heading == PERLMAN[0] else ""
        contents.append(f"{indent}- [{heading}]({name}){by}")
        for level, text_ in headings(lines):
            a = local(text_)
            anchor_map[whole(text_)] = (name, a)
            if level == 2:
                label = re.sub(r"\[\^[^\]]*\]", "", text_)
                contents.append(f"{indent}  - [{label}]({name}#{a})")

    out = {}
    for i, (name, title, heading, kind, part_, lines) in enumerate(files):
        prev = (files[i - 1][0], files[i - 1][2]) if i else None
        nxt = (files[i + 1][0], files[i + 1][2]) if i + 1 < len(files) else None
        body = "\n".join(lines)
        body = relabel_footnotes(body, name)
        body = rewrite_links(body, name, slug, anchor_map)
        bar = nav(prev, nxt)
        author = PERLMAN[1] if heading == PERLMAN[0] else AUTHOR
        out[name] = (f"{front_matter(title, author, part_, prev, nxt)}\n\n{bar}\n\n---\n\n"
                     f"# {heading}\n\n{body}\n\n---\n\n{bar}\n")

    intro = "\n".join(strip_blank(title_page))
    details = []
    if fields.get("first_published"):
        details.append(f"First published: {fields['first_published']}.")
    if fields.get("edition"):
        details.append(f"This edition: {fields['edition']}.")
    if fields.get("pdf"):
        details.append(f"A [scan of the printed book](<../{fields['pdf']}>) is in the "
                       f"collection; see [the notes on the conversion]"
                       f"(../../notes/{slug}.md).")
    out["README.md"] = (
        f"# {BOOK}\n\n{intro}\n\n" + "".join(f"{d}\n\n" for d in details)
        + f"The whole book is also available as a single file: "
        f"[{slug}.md](../{slug}.md).\n\n---\n\n## Contents\n\n"
        + "\n".join(contents)
        + f"\n\n---\n\n[Start reading: {files[0][2]} →]({files[0][0]})\n")
    return out


def main():
    src = sys.argv[1] if len(sys.argv) > 1 else "Documents/Essays_on_Marxs_Theory_of_Value.md"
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
