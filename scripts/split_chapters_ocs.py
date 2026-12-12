"""Split the single-file Markdown of Castoriadis's "On the Content of
Socialism" into one file per part, following Documents/fundamental_principles/
as the model (see AGENTS.md, "Books split into chapters").

It is split_chapters_tns.py with this text's title and author, and with its
three parts as the chapters.  Input facts it relies on:
  YAML front matter               skipped; the part files get their own
  "# On the Content of Socialism" the title, then the subtitle, "**author**",
                                  the dates and the transcription credits of
                                  each part; these become the folder's README.md
  "# Part One" to "# Part Three"  one file per part (01-03); their "##" and
                                  "###" headings stay as they are
  footnotes                       numbered straight through the three parts
                                  ("[^1]" to "[^104]"), with each part's
                                  lettered note as "[^1-a]", "[^2-a]" and
                                  "[^3-a]"; defined at the end of their part,
                                  and kept as they are
  "## [Introduction]"             the translator's bracketed headings; their
                                  brackets are escaped in the contents list

It also writes Part Two on its own, as
Documents/On_the_Content_of_Socialism-Part_Two.md, under the title Maurice
Brinton gave his translation of it, "Workers' Councils and the Economics of a
Self-Managed Society" (Solidarity, 1972).  The extract holds Part Two's
heading lines from the title page ("**Part 2**" to "**Part 3**") and the part
itself with its notes; its front matter is EXTRACT_FRONT_MATTER below.

The folder and the extract are generated: make corrections in the single file
and re-run this script.  Old numbered .md files in the folder that this run
did not write are deleted.

Usage: python scripts/split_chapters_ocs.py [Documents/On_the_Content_of_Socialism.md [Documents/On_the_Content_of_Socialism]]
"""
import os
import re
import sys

import split_chapters_tns as tns
from markdown_header import front_matter, split_front_matter

DEFAULT = "Documents/On_the_Content_of_Socialism.md"
EXTRACT = "Documents/On_the_Content_of_Socialism-Part_Two.md"
EXTRACT_TITLE = "Workers’ Councils and the Economics of a Self-Managed Society"
EXTRACT_FRONT_MATTER = [
    ("title", EXTRACT_TITLE),
    ("author", "Cornelius Castoriadis"),
    ("translator", "David Ames Curtis"),
    ("first_published", "“Sur le contenu du socialisme, II”, Socialisme ou Barbarie, 22 (July 1957)"),
    ("book", "On the Content of Socialism (On_the_Content_of_Socialism.md), Part Two"),
    ("edition", "Political and Social Writings, vol. 2, trans. and ed. David Ames Curtis (Minneapolis: University of Minnesota Press, 1988), pp. 90-154"),
    ("source", "On_the_Content_of_Socialism.md"),
    ("pdf", "../PDFs/Castoriadis-political_and_social_writings-v2.pdf"),
    ("extract", "Part Two of On the Content of Socialism, whole, with its notes, generated from the single file by scripts/split_chapters_ocs.py. Curtis titles it \"On the Content of Socialism, II\"; the title here is the one Maurice Brinton gave his shortened translation of the same article (Solidarity, 1972), which is in this repository as Workers_Councils_and_the_Economics_of_a_Self-Managed_Society.md. The heading is ours, not Curtis's; everything below it is his"),
    ("corrections", "Part Two's note a), missing online, is restored from Political and Social Writings, vol. 2, p. 154, and the text is proofread against vol. 2, pp. 90-154; see notes/On_the_Content_of_Socialism.md. Brinton's and Curtis's translations are compared in notes/On_the_Content_of_Socialism-Part_Two.md"),
]
PARTS = {"One": 1, "Two": 2, "Three": 3}


def describe(heading, front_count):
    m = re.fullmatch(r"Part (\w+)", heading)
    if not m or m.group(1) not in PARTS:
        sys.exit(f"unexpected '#' heading: {heading}")
    return f"{PARTS[m.group(1)]:02d}_{tns.words(heading)}.md", heading


def build(text, slug):
    """tns.build, with the brackets of the translator's headings
    ("[Introduction]") escaped in the contents, so that "[[Introduction]](…)"
    is not read as a wikilink."""
    files = tns_build(text, slug)
    files["README.md"] = re.sub(r"(?m)^(\s*- )\[\[([^\]\n]*)\]\]\(",
                                r"\1[\\[\2\\]](", files["README.md"])
    return files


def extract(text):
    """The Part Two extract: front matter, Brinton's title, the author, Part
    Two's heading lines from the title page, then the part itself."""
    body = split_front_matter(text)[1]
    m = re.search(r"^\*\*Part 2\*\*  \n.*?(?=^\*\*Part 3\*\*)", body, re.S | re.M)
    p = re.search(r"^# Part Two\n(.*?)(?=^# Part Three\n)", body, re.S | re.M)
    if not m or not p:
        sys.exit("Part Two or its heading lines not found")
    credits = m.group(0).rstrip().rstrip(" ")
    return (front_matter(EXTRACT_FRONT_MATTER) + "\n"
            + f"# {EXTRACT_TITLE}\n\n**Cornelius Castoriadis**\n\n"
            + credits + "\n\n" + p.group(1).strip() + "\n")


tns_build = tns.build
tns.build = build
tns.BOOK = "On the Content of Socialism"
tns.AUTHOR = "Cornelius Castoriadis"
tns.describe = describe

if __name__ == "__main__":
    if len(sys.argv) == 1:
        sys.argv.append(DEFAULT)
    tns.main()
    with open(sys.argv[1], encoding="utf-8") as f:
        part_two = extract(f.read())
    dst = os.path.join(os.path.dirname(sys.argv[1]), os.path.basename(EXTRACT))
    with open(dst, "w", encoding="utf-8", newline="\n") as f:
        f.write(part_two)
    print(f"wrote {dst}")
