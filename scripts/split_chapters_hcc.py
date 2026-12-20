"""Split the single-file Markdown of Lukács's "History and Class
Consciousness" into one file per essay, on the model of
Documents/fundamental_principles/ (see AGENTS.md, "Books split into
chapters").

Input facts it relies on (joined from marxists.org by
scripts/mia_book_to_markdown.py, completed from the scan and corrected by
hand):
  YAML front matter              skipped; the chapter files get their own
  "# History and Class           the title, then "**author**", the subtitle,
  Consciousness"                 translator and dedication; these go in the
                                 folder's README.md
  "# Translator's Note",         front matter: files 00a-00c
  "# Preface to the New
  Edition (1967)", "# Preface"
  "# <essay title>"              the eight essays, files 01-08 in book order.
                                 The book does not number them, so their
                                 headings stay as printed
  "## I. ...", "## II. ...",     the three parts of the Reification essay,
  "## III. ..." in the           each with its own notes: files 04a-04c. 04a
  Reification essay              keeps the essay's heading and motto; in 04b
                                 and 04c every heading moves up a level, so
                                 the part title is "#" and its sections "##"
  "# Notes to the English        back matter: file 90
  Edition"
  footnotes                      labelled "<essay>-<n>" ("3-5", "1967-2",
                                 "4ii-7"), defined at the end of their essay
                                 (of their part, in Reification). In a chapter
                                 file the prefix is dropped ("[^5]"), except
                                 for the translator's note "1967-s1"

The chapter folder is generated: make corrections in the single file and
re-run this script. Old numbered .md files in the folder that this run did
not write are deleted.

Usage: python scripts/split_chapters_hcc.py [Documents/History_and_Class_Consciousness.md [Documents/History_and_Class_Consciousness]]
"""
import os
import re
import sys

from markdown_header import read_front_matter, split_front_matter
from split_chapters_iis import promote
from split_chapters_tns import (Anchors, anchor, headings, nav, relabel_footnotes,
                                rewrite_links, strip_blank, words)

BOOK = "History and Class Consciousness"
AUTHOR = "Georg Lukács"
REIFICATION = "Reification and the Consciousness of the Proletariat"
ORDER = [
    ("00a", "Translator’s Note"),
    ("00b", "Preface to the New Edition (1967)"),
    ("00c", "Preface"),
    ("01", "What is Orthodox Marxism?"),
    ("02", "The Marxism of Rosa Luxemburg"),
    ("03", "Class Consciousness"),
    ("04", REIFICATION),
    ("05", "The Changing Function of Historical Materialism"),
    ("06", "Legality and Illegality"),
    ("07", "Critical Observations on Rosa Luxemburg’s “Critique of the Russian Revolution”"),
    ("08", "Towards a Methodology of the Problem of Organisation"),
    ("90", "Notes to the English Edition"),
]
PARTS = {"I": "04a", "II": "04b", "III": "04c"}


def plain(heading):
    """A heading without its footnote markers."""
    return re.sub(r"\[\^[^\]]*\]", "", heading).strip()


def split(text):
    """(title page lines, [(heading, [lines])]), one entry per "#" heading."""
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
            sections.append((heading, []))
        elif title_page is None:
            if line.strip():
                sys.exit(f"text before the first heading: {line[:60]!r}")
        elif sections:
            sections[-1][1].append(line)
        else:
            title_page.append(line)
    return title_page, sections


def split_parts(lines):
    """The Reification essay's lines: (lines before part II, [(part heading,
    lines)] for parts II and III)."""
    first, parts, fenced = [], [], False
    for line in lines:
        if line.startswith(("```", "~~~")):
            fenced = not fenced
        m = None if fenced else re.match(r"## (II|III)\. (.*)", line)
        if m:
            parts.append((line[3:].strip(), []))
        elif parts:
            parts[-1][1].append(line)
        else:
            first.append(line)
    if [h.split(".")[0] for h, _ in parts] != ["II", "III"]:
        sys.exit("expected parts II and III in the Reification essay")
    return first, parts


def front_matter(title, prev, nxt):
    q = lambda s: '"' + s.replace("\\", "\\\\").replace('"', '\\"') + '"'
    lines = ["---", f"title: {q(title)}", f"book: {q(BOOK)}", f"author: {AUTHOR}",
             "up: README.md"]
    if prev:
        lines.append(f"prev: {prev[0]}")
    if nxt:
        lines.append(f"next: {nxt[0]}")
    return "\n".join(lines + ["---"])


def build(text, slug, fields):
    """{file name: content} for the chapter folder, README.md included."""
    title_page, sections = split(text)
    expected = [h for _, h in ORDER]
    found = [plain(h) for h, _ in sections]
    if found != expected:
        sys.exit(f"unexpected '#' headings: {found}")

    # [(file name, front-matter title, heading, nav label, lines)]
    files = []
    for (number, title), (heading, lines) in zip(ORDER, sections):
        if title != REIFICATION:
            files.append((f"{number}_{words(title)}.md", title, heading, title,
                          strip_blank(lines)))
            continue
        first, parts = split_parts(lines)
        m = re.search(r"^## I\. (.*)$", "\n".join(first), re.M)
        files.append((f"{PARTS['I']}_{words(REIFICATION)}_I_{words(m.group(1))}.md",
                      f"{REIFICATION}, I: {m.group(1)}", heading,
                      f"{REIFICATION}, I", strip_blank(first)))
        for part_heading, part_lines in parts:
            numeral, part_title = part_heading.split(". ", 1)
            files.append((f"{PARTS[numeral]}_{words(REIFICATION)}_{numeral}_{words(part_title)}.md",
                          f"{REIFICATION}, {numeral}: {part_title}", part_heading,
                          f"{REIFICATION}, {numeral}", promote(strip_blank(part_lines))))

    # Anchors in the single file -> (chapter file, anchor there).
    whole, anchor_map = Anchors(), {}
    whole(BOOK)
    for _, text_ in headings(title_page):
        anchor_map[whole(text_)] = ("README.md", anchor(text_))
    contents = []
    for name, title, heading, label, lines in files:
        local = Anchors()
        # Parts II and III are listed under the essay, beside part I. Bare
        # section numbers ("## 1") are not listed.
        part = heading.startswith(("II. ", "III. "))
        anchor_map[whole(heading)] = (name, local(heading))
        if not part:
            contents.append(f"- [{plain(heading)}]({name})")
        else:
            contents.append(f"  - [{plain(heading)}]({name})")
        for level, text_ in headings(lines):
            a = local(text_)
            anchor_map[whole(text_)] = (name, a)
            if level == 2 and not part and not re.fullmatch(r"\d+", plain(text_)):
                contents.append(f"  - [{plain(text_)}]({name}#{a})")

    out = {}
    for i, (name, title, heading, label, lines) in enumerate(files):
        prev = (files[i - 1][0], files[i - 1][3]) if i else None
        nxt = (files[i + 1][0], files[i + 1][3]) if i + 1 < len(files) else None
        body = f"# {heading}\n\n" + "\n".join(lines)  # a heading may hold a marker
        body = relabel_footnotes(body, name)
        body = rewrite_links(body, name, slug, anchor_map)
        bar = nav(prev, nxt)
        out[name] = (f"{front_matter(title, prev, nxt)}\n\n{bar}\n\n---\n\n"
                     f"{body}\n\n---\n\n{bar}\n")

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
        + f"\n\n---\n\n[Start reading: {files[0][3]} →]({files[0][0]})\n")
    return out


def main():
    src = sys.argv[1] if len(sys.argv) > 1 else "Documents/History_and_Class_Consciousness.md"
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
