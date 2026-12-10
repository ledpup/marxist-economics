"""Split the single-file Markdown of Dauvé and Martin's "Eclipse and
Re-emergence of the Communist Movement" into one file per chapter, following
Documents/fundamental_principles/ as the model (see AGENTS.md, "Books split
into chapters").

It is split_chapters_tns.py with this book's title and author, and with
"About the Authors" as back matter.  Input facts it relies on (as written by
scripts/epub_to_markdown_eree.py):
  YAML front matter            skipped; the chapter files get their own
  "# Eclipse and Re-emergence  the title, then "**authors**" and the editors'
  of the Communist Movement"   note; these become the folder's README.md
  other "#" headings           one per file: the preface, the two forewords
                               (00a-00c), "Chapter N. Title" (01-07) and
                               "About the Authors" (90)
  footnotes                    labelled "<chapter>-<n>" ("4-2", "preface-1"),
                               defined at the end of their chapter. In a
                               chapter file the prefix is dropped ("[^2]"),
                               giving the book's own numbering back

The chapter folder is generated: make corrections in the single file and
re-run this script.  Old numbered .md files in the folder that this run did
not write are deleted.

Usage: python scripts/split_chapters_eree.py [Documents/Eclipse_and_Re-emergence_of_the_Communist_Movement.md [Documents/Eclipse_and_Re-emergence_of_the_Communist_Movement]]
"""
import re
import sys

import split_chapters_tns as tns

DEFAULT = "Documents/Eclipse_and_Re-emergence_of_the_Communist_Movement.md"
tns_describe = tns.describe


def describe(heading, front_count):
    if heading == "About the Authors":
        return f"90_{tns.words(heading)}.md", heading
    return tns_describe(heading, front_count)


def build(text, slug):
    """tns.build, with the note marker of a heading (chapter 5, section 1)
    left out of its entry in the contents."""
    files = tns_build(text, slug)
    files["README.md"] = re.sub(r"(?m)^(\s*- \[[^\n]*?)\[\^[^\]]+\](\]\()", r"\1\2",
                                files["README.md"])
    return files


tns_build = tns.build
tns.build = build
tns.BOOK = "Eclipse and Re-emergence of the Communist Movement"
tns.AUTHOR = "Gilles Dauvé and François Martin"
tns.describe = describe

if __name__ == "__main__":
    if len(sys.argv) == 1:
        sys.argv.append(DEFAULT)
    tns.main()
