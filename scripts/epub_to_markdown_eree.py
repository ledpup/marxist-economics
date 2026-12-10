"""Convert PM Press's e-book of Dauvé and Martin's *Eclipse and Re-emergence
of the Communist Movement* (2015) to one Markdown file.  Uses only the
standard library.

The EPUB is the publisher's own (OEBPS/NNN_*.html, ISBN 9781629630557), as
libcom.org links it beside the PDF of the printed book.  It is converted
from the publisher's XHTML, which is cleaner than a PDF text layer, and the
result checked against the PDF.

What it relies on in the EPUB's markup:
  files        the spine's 005_FM02 (the editors' note), 007_Preface to
               016_Chapter07, 017_Endnotes and 018_About_the_Authors; the
               cover, title, copyright and contents pages and PM Press's
               advertisements are left out
  headings     <h1 class="fm-title|chapter-title*|bm-title"> -> "#", with the
               title in the contents' capitalisation (HEADINGS below; the
               e-book sets them in capitals); <h1 class="chapter-no"> is
               folded into the "#" heading; <h1 class="chapter-author"> -> a
               bold line; <h1 class="sec1"> -> "##"
  paragraphs   <p> of any other class is a paragraph; class "ext" -> a block
               quote, "epigraph" -> a block quote with its <br> line breaks
               kept; <ul><li> -> "-" items.  "para-right" and "paracenter"
               lose their alignment, which Markdown cannot express
  notes        a marker <a href="017_Endnotes.html#note_N"><sup>n</sup></a>
               -> "[^<chapter>-<n>]", n being the book's number, which
               restarts in each chapter; <p class="endnotes"> with
               <a id="note_N"> is the note, and the <p class="end-foot">s
               after it are its further paragraphs.  Each chapter's notes
               go at the end of that chapter.  Chapter 2's one footnote
               ("*", <a href="#fn-1">) -> "[^2-author]"
  corrections  MISPRINTS (the book's own, as printed) and EBOOK_FIXES (the
               e-book's alone) are replaced in the result; each must occur
               exactly once
  dropped      the page anchors <a id="page_N"/>, the decorative images
               (box.jpg before each title, the rule line.jpg above the
               footnote), <strong> inside headings

Usage: python scripts/epub_to_markdown_eree.py <book.epub> output.md
"""
import argparse
import html
import re
import zipfile
from html.parser import HTMLParser

from markdown_header import write_markdown

# The "#" headings, in order, in the capitalisation of the book's contents
# page, with the key each chapter's note labels use.
HEADINGS = {
    "007_Preface.html": ("preface", "Preface to the Japanese Edition of No. 1 and No. 2 of *Le Mouvement Communiste*"),
    "008_Foreword.html": ("foreword", "Foreword to the 1974 Black & Red Edition"),
    "009_Foreworld.html": ("foreworld", "Foreworld: Out of the Future (1997)"),
    "010_Chapter01.html": ("1", "Chapter 1. Capitalism and Communism"),
    "011_Chapter02.html": ("2", "Chapter 2. The Class Struggle and Its Most Characteristic Aspects in Recent Years"),
    "012_Chapter03.html": ("3", "Chapter 3. A Crash Course in Ultra-Leftology"),
    "013_Chapter04.html": ("4", "Chapter 4. Leninism and the Ultra-Left"),
    "014_Chapter05.html": ("5", "Chapter 5. Value, Time, and Communism: Re-reading Marx"),
    "015_Chapter06.html": ("6", "Chapter 6. The Bitter Victory of Councilism"),
    "016_Chapter07.html": ("7", "Chapter 7. Postlude"),
    "018_About_the_Authors.html": ("about", "About the Authors"),
}
NOTE_PREFIX = "OEBPS/"
FRONT = "005_FM02.html"
ENDNOTES = "017_Endnotes.html"

# The book's own misprints, the same in the e-book and the printed book:
# (printed reading, correction, page).  Listed with what confirms each in
# notes/Eclipse_and_Re-emergence_of_the_Communist_Movement.md.
MISPRINTS = [
    ("In this topsyturvy world", "In this topsy-turvy world", 11),
    ("correct understanding will comes", "correct understanding will come", 131),
    ("(Regrettably, van den Linden", "(Regrettably, van der Linden", 157),
    ("François Cerruti (pen name", "François Cerutti (pen name", 162),
]

# Errors of the e-book alone: two addresses that the printed book breaks
# across a line (pp. 157, 159) are split in the e-book's link.
EBOOK_FIXES = [
    ("<http://www.left-dis.nl/uk/lindsob>. htm.", "<http://www.left-dis.nl/uk/lindsob.htm>."),
    ("(<http://www.left-dis>. nl/uk/consoc.htm)", "(<http://www.left-dis.nl/uk/consoc.htm>)"),
]

TITLE = "Eclipse and Re-emergence of the Communist Movement"
AUTHOR = "Gilles Dauvé and François Martin"


def escape(text):
    """Escape what Markdown would read as syntax in running text."""
    return re.sub(r"([*_\\`<>])", r"\\\1", text)


def escape_start(text):
    """Escape a list, heading or quote marker at the start of a paragraph."""
    text = re.sub(r"^([#>+-])(\s)", r"\\\1\2", text)
    return re.sub(r"^(\d+)([.)])(\s)", r"\1\\\2\3", text)


class Page(HTMLParser):
    """The blocks of one XHTML file: (kind, class, markdown text, info).

    Note markers are written as "\\0NOTE:<target>:<n>\\0" and resolved by the
    caller, which knows the chapter's label."""

    def __init__(self):
        super().__init__(convert_charrefs=True)
        self.blocks = []
        self.buf = None
        self.kind = self.cls = None
        self.anchor = None      # id of an <a id="note_N"> opening an endnote
        self.link = None        # [href, text parts] of an open <a href>
        self.in_sup = False
        self.list_depth = 0

    def start(self, kind, cls):
        self.end()
        self.buf, self.kind, self.cls, self.anchor = [], kind, cls, None

    def end(self):
        if self.buf is None:
            return
        text = "".join(self.buf)
        text = re.sub(r"[ \t\r\n]+", " ", text).strip()
        text = re.sub(r" *\x01 *", "\n", text)   # a <br>
        self.blocks.append((self.kind, self.cls, text, self.anchor))
        self.buf = None

    def out(self, s):
        if self.buf is None:
            return
        if self.link is not None:
            self.link[1].append(s)
        else:
            self.buf.append(s)

    def handle_starttag(self, tag, attrs):
        a = dict(attrs)
        cls = a.get("class", "")
        if tag == "h1":
            self.start("h1", cls)
        elif tag == "p":
            self.start("p", cls)
        elif tag == "li":
            self.start("li", "li")
        elif tag in ("em", "i"):
            self.out("*")
        elif tag in ("strong", "b"):
            self.out("**")
        elif tag == "br":
            self.out("\x01")
        elif tag == "sup":
            self.in_sup = True
        elif tag == "a":
            href = a.get("href")
            ident = a.get("id", "")
            if ident.startswith("note_") and self.buf == []:
                self.anchor = ident
            if href is None:
                return
            self.link = [href, []]

    def handle_endtag(self, tag):
        if tag in ("h1", "p", "li"):
            self.end()
        elif tag in ("em", "i"):
            self.out("*")
        elif tag in ("strong", "b"):
            self.out("**")
        elif tag == "sup":
            self.in_sup = False
        elif tag == "a" and self.link is not None:
            href, parts = self.link
            self.link = None
            text = "".join(parts).strip()
            if "#note_" in href or href.startswith("#fn-"):
                self.out(f"\0NOTE:{href}:{re.sub(r'[*]', '', text)}\0")
            elif "#note-" in href or href.startswith("#fn_"):
                pass    # a note's own number, linking back to its marker
            elif href.startswith("http"):
                # the address as the book prints it
                bare = text.replace("\\", "")
                self.out(f"<{bare}>" if bare.startswith("http") else f"[{text}]({href})")
            else:
                self.out(text)  # a link to another file of the e-book

    def handle_data(self, data):
        if self.buf is None:
            return
        if self.link is not None and ("#note_" in self.link[0] or "Endnotes" in self.link[0]
                                      or "#fn" in self.link[0]):
            self.link[1].append(data)
            return
        self.out(escape(data))


def parse(z, name):
    p = Page()
    p.feed(z.read(NOTE_PREFIX + name).decode("utf-8"))
    p.close()
    return p.blocks


def clean(text):
    """Tidy emphasis markers around spaces and empty pairs."""
    text = text.replace("****", "")
    text = re.sub(r"\*\*( +)\*\*", r"\1", text)
    text = re.sub(r"(?<![*\\])\*( +)\*(?!\*)", r"\1", text)
    text = re.sub(r"(?<![*\\])\*\*(\S(?:.*?\S)?)( +)\*\*", r"**\1**\2", text)
    return text.strip()


def read_notes(z):
    """{note_N: [paragraphs]} from the endnotes file."""
    notes, current = {}, None
    for kind, cls, text, anchor in parse(z, ENDNOTES):
        if cls == "endnotes":
            text = re.sub(r"^\d*\\?\.\s*", "", text)
            current = notes.setdefault(anchor, [])
            current.append(clean(text))
        elif cls == "end-foot" and current is not None:
            current.append(clean(text))
    return notes


def convert(epub):
    z = zipfile.ZipFile(epub)
    notes = read_notes(z)
    out = [f"# {TITLE}", "", f"**{AUTHOR}**", ""]

    for kind, cls, text, _ in parse(z, FRONT):
        out += [clean(text), ""]

    for name, (key, heading) in HEADINGS.items():
        defs = []
        local = {}   # the chapter's own footnote ("*")

        def marker(m):
            href, n = m.group(1), m.group(2)
            if href.startswith("#fn-"):
                label = f"{key}-author"
                local[label] = True
            else:
                label = f"{key}-{n}"
                defs.append((label, notes[href.split("#")[1]]))
            return f"[^{label}]"

        body = []
        for kind, cls, text, _ in parse(z, name):
            text = clean(re.sub(r"\0NOTE:([^:\0]+):([^\0]*)\0", marker, text))
            if kind == "h1" and cls == "chapter-no":
                continue
            if kind == "h1" and cls in ("fm-title", "chapter-title", "chapter-title0",
                                        "chapter-title1", "bm-title"):
                body += [f"# {heading}", ""]
            elif kind == "h1" and cls == "chapter-author":
                body += [f"**{text.strip('*')}**" if not text.startswith("**") else text, ""]
            elif kind == "h1" and cls == "sec1":
                body += [f"## {text.replace('**', '').strip()}", ""]
            elif kind == "h1":
                raise SystemExit(f"{name}: unknown heading class {cls!r}: {text}")
            elif cls == "footnotes":
                text = re.sub(r"^\[\^[^\]]+\]\s*", "", text)
                defs.append((f"{key}-author", [text]))
            elif not text:
                continue
            elif cls in ("ext", "epigraph"):
                lines = text.split("\n")
                body += ["> " + "  \n> ".join(escape_start(l.strip()) for l in lines), ""]
            elif kind == "li":
                body += [f"- {text}"]
            else:
                if body and body[-1].startswith("- "):
                    body.append("")
                body += [escape_start(text), ""]
        if body and body[-1].startswith("- "):
            body.append("")
        out += body
        for label, paras in defs:
            first, *rest = paras
            out += [f"[^{label}]: {first}", ""]
            for p in rest:
                out += ["    " + p, ""]

    text = "\n".join(out)
    text = re.sub(r"\n{3,}", "\n\n", text)
    for old, new, *_ in EBOOK_FIXES + MISPRINTS:
        if text.count(old) != 1:
            raise SystemExit(f"expected {old!r} once, found it {text.count(old)} times")
        text = text.replace(old, new)
    return text.rstrip("\n") + "\n"


def main():
    ap = argparse.ArgumentParser(description=__doc__.split("\n\n")[0])
    ap.add_argument("epub")
    ap.add_argument("output")
    args = ap.parse_args()
    body = convert(args.epub)
    write_markdown(args.output, [("title", TITLE), ("author", AUTHOR),
                                 ("source", args.epub)], body)


if __name__ == "__main__":
    main()
