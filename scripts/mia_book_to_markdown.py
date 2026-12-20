"""Join a book that marxists.org splits over several pages into one Markdown file.

Each page is converted by html_to_markdown.py's Converter; this script only
puts the pages together.  Written for Rubin's "Essays on Marx's Theory of
Value"; uses only the standard library.

What it relies on in the MIA markup:
  index        the book's index page holds the title (<h1>), the
               Published/Translated/Transcribed lines (<p class="information">)
               and the contents: links to the book's pages, in reading order.
               Every page linked without a fragment, in the same folder, is
               a page of the book; each is taken once, in the order of its
               first link
  headings     a page's own title block (the book's title and the chapter
               heading before the first <hr>) is dropped; the page's heading
               is the text of its link in the index ("Chapter One. Objective
               Basis of Commodity Fetishism"), which follows the printed
               contents.  --heading PAGE=TEXT replaces it
  levels       a page is a # heading, or a ## heading if it comes after a page
               named in --parts (the book's parts: "I. Marx's Theory of
               Commodity Fetishism").  --level PAGE=N overrides.  Headings
               inside a page go below it: <h2>/<h3> one level down, <h4> two
  notes        a page's notes come last on it.  From the first note on, the
               text is split at every note marker, so a note is found
               whether it is its own paragraph, follows a <br> (ch19.htm),
               or runs on in the note before; its further paragraphs are
               indented as continuations (ch10.htm, note 11).
               MIA numbers notes from 1 on every page, so each page's note
               labels get a prefix: [^1] in ch17.htm becomes [^17-1].  The
               prefix is the page name's number (ch08a.htm -> 8a) unless
               --label PAGE=LABEL gives another (ch00=introduction)

Usage: python scripts/mia_book_to_markdown.py <index-url> output.md
           [--author NAME] [--parts P1,P2] [--level PAGE=N ...]
           [--label PAGE=LABEL ...] [--heading PAGE=TEXT ...] [--figures DIR]
Page names are the file names without .htm ("ch08a", "1ind").
"""
import argparse
import os
import re
from html import unescape
from html.parser import HTMLParser
from urllib.parse import urldefrag, urljoin

from html_to_markdown import Converter, fetch, read
from markdown_header import write_markdown


class IndexLinks(HTMLParser):
    """The (href, text) of every link on a page, in order."""

    def __init__(self):
        super().__init__(convert_charrefs=True)
        self.links, self.href, self.text = [], None, []

    def handle_starttag(self, tag, attrs):
        if tag == "a":
            self.href, self.text = dict(attrs).get("href"), []

    def handle_data(self, data):
        if self.href is not None:
            self.text.append(data)

    def handle_endtag(self, tag):
        if tag == "a" and self.href is not None:
            text = re.sub(r"\s+", " ", unescape("".join(self.text))).strip()
            self.links.append((self.href, text))
            self.href = None


def book_pages(index_url, html):
    """(page name, URL, link text) for each page of the book, in order."""
    parser = IndexLinks()
    parser.feed(html)
    folder = index_url.rsplit("/", 1)[0] + "/"
    pages, seen = [], set()
    for href, text in parser.links:
        if not href or "#" in href:
            continue
        url = urljoin(index_url, href)
        if not url.startswith(folder) or "/" in url[len(folder):]:
            continue
        name = re.sub(r"\.html?$", "", url[len(folder):])
        if name in seen or name == "index" or not re.search(r"\.html?$", url):
            continue
        seen.add(name)
        pages.append((name, url, text))
    return pages


def pairs(values):
    """--opt PAGE=VALUE arguments as a dict."""
    return dict(v.split("=", 1) for v in values or [])


NOTE = re.compile(r"\[\^([^\]]+)\]:?[ \t]*")


def tidy_notes(blocks):
    """Rebuild a page's notes, which come last on it.  Everything from the
    first note definition on is split at each note marker, so a note is
    found whether the page sets it as its own paragraph, after a <br>, or
    run on into the note before; a further paragraph of a note (after a
    blank line or a <br>) is indented as its continuation.  A "Footnotes"
    heading is dropped."""
    blocks = [b for b in blocks if not re.fullmatch(r"#+ (foot)?notes:?", b, re.I)]
    first = next((i for i, b in enumerate(blocks) if re.match(r"\[\^[^\]]+\]:", b)), None)
    if first is None:
        return blocks
    notes_text = "\n\n".join(blocks[first:])
    pieces = NOTE.split(notes_text)            # "", label, text, label, text ...
    notes = []
    for label, text in zip(pieces[1::2], pieces[2::2]):
        paras = [re.sub(r"\s*\n\s*", " ", p).strip()
                 for p in re.split(r" *\n\s*\n|  \n", text)]
        paras = [p for p in paras if p]
        if paras:                              # "[^1]: 1 Hilferding": the page's own number
            paras[0] = re.sub(rf"^\[?{re.escape(label.lstrip('s'))}\]?\.? +", "", paras[0])
        note = f"[^{label}]: " + (paras[0] if paras else "")
        notes.append("\n\n".join([note] + ["    " + p for p in paras[1:]]))
    return blocks[:first] + notes


def format_info(text):
    """MIA's information lines, as html_to_markdown.py writes them."""
    return "  \n".join(re.sub(r"^([^:]{1,30}):", r"**\1:**", l.strip())
                       for l in text.split("\n"))


def main():
    ap = argparse.ArgumentParser(description=__doc__.split("\n")[0])
    ap.add_argument("index", help="URL of the book's index page")
    ap.add_argument("out", help="Markdown file to write")
    ap.add_argument("--author", help="author for the byline and front matter")
    ap.add_argument("--parts", default="", help="pages that open a part, comma-separated")
    ap.add_argument("--level", action="append", help="PAGE=N: heading level of a page")
    ap.add_argument("--label", action="append", help="PAGE=LABEL: prefix for a page's notes")
    ap.add_argument("--heading", action="append", help="PAGE=TEXT: a page's heading")
    ap.add_argument("--keep-caps", action="store_true", help="don't title-case ALL-CAPS headings")
    ap.add_argument("--figures", help="download images into this folder and link them relatively")
    args = ap.parse_args()
    parts = set(filter(None, args.parts.split(",")))
    levels, labels, headings = pairs(args.level), pairs(args.label), pairs(args.heading)
    out_dir = os.path.dirname(os.path.abspath(args.out))
    figures = os.path.abspath(args.figures) if args.figures else None

    index_html = read(args.index)
    index = Converter(args.index, {}, True)
    index.feed(index_html)
    index.end_block()
    title = next((t for k, t in index.head if k == "h1"), None)
    head = [f"# {title}"]
    if args.author:
        head.append(f"**{args.author}**")
    head += [format_info(t) for k, t in index.head if k == "info"]

    body, in_part, images = [], False, []
    for name, url, text in book_pages(args.index, index_html):
        if name in parts:
            in_part = True
        level = int(levels.get(name, 1 if name in parts or not in_part else 2))
        sub = {"h1": level, "h2": level + 1, "h3": level + 1, "h4": level + 2,
               "h5": level + 3, "h6": level + 4}
        conv = Converter(url, sub, args.keep_caps, figures, out_dir)
        conv.feed(read(url))
        conv.end_block()
        images += conv.images
        label = labels.get(name) or re.sub(r"^\D*0*(?=\d)", "", name)
        blocks = tidy_notes(conv.without_note_headings())
        text_md = "\n\n".join(blocks)
        text_md = re.sub(r"\[\^(s?\d+)\]", lambda m: f"[^{label}-{m.group(1)}]", text_md)
        body.append("#" * level + " " + headings.get(name, text))
        body.append(text_md)
        print(f"{name}: {'#' * level} {headings.get(name, text)}  (notes {label}-n, "
              f"title block: {' / '.join(t for k, t in conv.head if k != 'info')})")

    if images:
        os.makedirs(figures, exist_ok=True)
    for img_url, local in images:
        with open(local, "wb") as f:
            f.write(fetch(img_url))
    md = "\n\n".join(head + body).strip() + "\n"
    md = re.sub(r"\n{3,}", "\n\n", md)
    write_markdown(args.out, [("title", title), ("author", args.author),
                              ("source", args.index)], md)


if __name__ == "__main__":
    main()
