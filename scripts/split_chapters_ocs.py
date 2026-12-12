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

Part Two also has the title Maurice Brinton gave his translation of it
(ALTERNATIVE_TITLES).  Curtis's text doesn't print that title, so it goes in
the part's front matter and the contents list, not in the body.

The folder is generated: make corrections in the single file and re-run this
script.  Old numbered .md files in the folder that this run did not write are
deleted.

Usage: python scripts/split_chapters_ocs.py [Documents/On_the_Content_of_Socialism.md [Documents/On_the_Content_of_Socialism]]
"""
import re
import sys

import split_chapters_tns as tns

DEFAULT = "Documents/On_the_Content_of_Socialism.md"
PARTS = {"One": 1, "Two": 2, "Three": 3}
ALTERNATIVE_TITLES = {
    "02_Part_Two.md": "Workers' Councils and the Economics of a Self-Managed Society",
}


def describe(heading, front_count):
    m = re.fullmatch(r"Part (\w+)", heading)
    if not m or m.group(1) not in PARTS:
        sys.exit(f"unexpected '#' heading: {heading}")
    return f"{PARTS[m.group(1)]:02d}_{tns.words(heading)}.md", heading


def add_after(text, line, addition):
    """text with addition put after the first line that matches in full."""
    text, n = re.subn(rf"(?m)^{line}$", lambda m: m.group(0) + addition, text, count=1)
    if not n:
        sys.exit(f"no line matches {line}")
    return text


def build(text, slug):
    """tns.build, with the alternative titles added, and with the brackets of
    the translator's headings ("[Introduction]") escaped in the contents, so
    that "[[Introduction]](…)" is not read as a wikilink."""
    files = tns_build(text, slug)
    files["README.md"] = re.sub(r"(?m)^(\s*- )\[\[([^\]\n]*)\]\]\(",
                                r"\1[\\[\2\\]](", files["README.md"])
    for name, title in ALTERNATIVE_TITLES.items():
        files[name] = add_after(files[name], r"title: .*",
                                f'\nalternative_title: "{title}"')
        files["README.md"] = add_after(files["README.md"],
                                       rf"- \[.*\]\({re.escape(name)}\)",
                                       f" (*{title}*)")
    return files


tns_build = tns.build
tns.build = build
tns.BOOK = "On the Content of Socialism"
tns.AUTHOR = "Cornelius Castoriadis"
tns.describe = describe

if __name__ == "__main__":
    if len(sys.argv) == 1:
        sys.argv.append(DEFAULT)
    tns.main()
