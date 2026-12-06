"""Convert a book on the Bureau of Public Secrets (bopsecrets.org) to one Markdown file.

Written for Ken Knabb's annotated translation of Guy Debord's "The Society
of the Spectacle" (www.bopsecrets.org/SI/debord/index.htm).  The site splits
the book into a contents page (which also holds the preface), one page per
chapter, a page of translator's notes and a page of index.  Uses only the
standard library.

What it relies on in the site's markup:
  page         only what is inside <div class="mainContent"> is read; the
               site's header and footer are outside it.  Within it, <hr>
               divides the page into parts: on the contents page, contents |
               preface | site trailer; on a chapter page, text | that
               chapter's translator's notes | trailer; on the notes and index
               pages, text | trailer
  contents     the links in the first part, in order, are the pages of the
               book: chapters ("1.htm" ... "9.htm"), then the notes and the
               index page.  The <h1> is the title, the <h3> the credit line,
               <meta name="author"> the author
  chapters     the first <h1> is the book's title, repeated on every page,
               and is dropped; the <h2>s after it ("Chapter 1:" and
               "Separation Perfected") together are the chapter title -> "#".
               A block that holds nothing but a number (<p><b>1</b></p> or
               <h3><strong>73</strong></h3>) is a thesis number -> "##"
  notes        each chapter page ends with that chapter's translator's notes
               (under an <h3> and an <h4>, which are dropped).  The notes
               page holds them all too, but in an older revision (it calls
               Korsch's "Karl Marx" out of print, which Haymarket reissued in
               2017), with five notes the chapter pages no longer have.  So
               the book's "Translator's Notes" section is the notes page's
               introduction, up to its paragraph "References are to the
               numbered theses", followed by the notes of each chapter page.
               --notes-page writes the notes page as it stands, and
               --compare-notes lists how the two revisions differ
  index        the index page's <h1> ("Index to Guy Debord's The Society of
               the Spectacle") becomes "# Index", as the contents name it
  text         <i>/<em> -> *..*, <b>/<strong> -> **..**, <u> -> <ins>,
               <blockquote> -> "> " (the epigraphs' two nested ones -> one
               level), <br> -> hard line break.  Emphasis
               nested inside the same emphasis, an <em style="font-style:
               normal">, and closing tags with nothing open (the pages have
               several) are dropped.  Numbers that open a paragraph ("1. ...")
               are escaped so they don't become Markdown lists
  links        links to the book's own pages and <a name> anchors are
               dropped, keeping their text; other links are kept as absolute
               URLs

The contents page has to be given as a URL: the other pages are found from it.

Usage: python scripts/bopsecrets_to_markdown.py <contents-url> output.md
       [--notes-page old-notes.md] [--compare-notes differences.md]
"""
import argparse
import difflib
import re
import urllib.request
from html.parser import HTMLParser
from urllib.parse import urljoin

from markdown_header import write_markdown

HR = "\x00HR\x00"
BR = "\x00BR\x00"
# Emphasis marks while a block is built, so that a close followed by an open
# of the same kind ("<b>85.</b> <b>German") can be joined.
OPEN = {"*": "\x02i", "**": "\x02b"}
CLOSE = {"*": "\x03i", "**": "\x03b"}


def escape(text):
    """Escape what Markdown would read as syntax in running text."""
    return re.sub(r"([*_\\`<>])", r"\\\1", text)


def escape_start(text):
    """Escape a list or quote marker at the start of a paragraph."""
    text = re.sub(r"^([#>+-])(\s)", r"\\\1\2", text)
    return re.sub(r"^(\d+)([.)])(\s)", r"\1\\\2\3", text)


class Page(HTMLParser):
    """One page: its blocks as (kind, Markdown text), with HR between parts."""

    def __init__(self, base):
        super().__init__(convert_charrefs=True)
        self.base = base
        self.inside = False       # within <div class="mainContent">
        self.author = None        # <meta name="author">
        self.blocks = []
        self.links = []           # hrefs, in order, with the part they are in
        self.buf = None
        self.kind = None
        self.quote = 0
        self.link = None          # (href, start index in buf) or None
        self.depth = {"*": 0, "**": 0}
        self.stack = []           # open emphasis tags: the mark, or None
        self.opened = None

    # blocks

    def start_block(self, kind):
        self.end_block()
        self.buf, self.kind = [], kind
        for mark in ("**", "*"):  # emphasis left open across a block
            if self.depth[mark]:
                self.buf.append(OPEN[mark])

    def end_block(self):
        if self.buf is None:
            return
        for mark in ("*", "**"):
            if self.depth[mark]:
                self.close_emphasis(mark)
        text = re.sub(r"[ \t\r\n]+", " ", "".join(self.buf))
        for mark in ("*", "**"):
            text = re.sub(f"{CLOSE[mark]}( ?){OPEN[mark]}", r"\1", text)
        # line breaks at the very start or end, inside emphasis or not
        text = re.sub(r"^((?:\x02.| )*)(?:\x00BR\x00[ \xa0]*)+", r"\1", text)
        text = re.sub(r"(?:[ \xa0]*\x00BR\x00)+((?:\x03.|[ \xa0])*)$", r"\1", text)
        text = re.sub(r" *\x00BR\x00 *", "\n", text)
        for mark in ("*", "**"):
            text = text.replace(OPEN[mark], mark).replace(CLOSE[mark], mark)
        text = text.strip(" \n\xa0")
        kind, self.buf, self.kind = self.kind, None, None
        if not text.replace("\xa0", "").replace("*", "").strip():
            return
        self.blocks.append((kind, text, self.quote))

    def emit(self, s):
        if self.buf is None:
            if not s.strip() or s == BR:
                return
            self.start_block("p")
        self.buf.append(s)

    # tags

    def handle_starttag(self, tag, attrs):
        a = dict(attrs)
        if tag == "meta" and a.get("name") == "author":
            self.author = a.get("content")
        if tag == "div" and a.get("class") == "mainContent":
            self.inside = True
            return
        if tag == "div" and a.get("class") == "footer":
            self.end_block()
            self.inside = False
            return
        if not self.inside:
            return
        if tag in ("h1", "h2", "h3", "h4", "h5", "h6", "p"):
            self.start_block(tag)
        elif tag == "hr":
            self.end_block()
            self.blocks.append(("hr", HR, 0))
        elif tag == "blockquote":
            self.end_block()
            self.quote += 1
        elif tag == "br":
            if self.buf and self.buf[-1] in OPEN.values():
                self.buf.insert(-1, BR)     # "<em><br>text": break outside
                self.opened = len(self.buf) - 1
            else:
                self.emit(BR)
        elif tag in ("i", "em", "b", "strong"):
            mark = "*" if tag in ("i", "em") else "**"
            if "font-style: normal" in (a.get("style") or ""):
                self.stack.append((mark, False))
                return
            self.stack.append((mark, True))
            self.depth[mark] += 1
            if self.depth[mark] == 1:       # not nested in the same emphasis
                self.emit(OPEN[mark])
                self.opened = len(self.buf) - 1
        elif tag == "u":
            self.emit("<ins>")
        elif tag == "a" and a.get("href"):
            if self.buf is None:
                self.start_block("p")
            self.link = (a["href"], len(self.buf))
            self.links.append(a["href"])

    def handle_endtag(self, tag):
        if not self.inside:
            return
        if tag in ("h1", "h2", "h3", "h4", "h5", "h6", "p"):
            self.end_block()
        elif tag == "blockquote":
            self.end_block()
            self.quote = max(0, self.quote - 1)
        elif tag in ("i", "em", "b", "strong"):
            mark = "*" if tag in ("i", "em") else "**"
            # the innermost open tag of the same kind (i and em alike)
            for k in range(len(self.stack) - 1, -1, -1):
                if self.stack[k][0] == mark:
                    break
            else:
                return                      # nothing open: a stray close
            _, counted = self.stack.pop(k)
            if not counted:
                return                      # font-style: normal
            self.depth[mark] -= 1
            if self.depth[mark] == 0:
                self.close_emphasis(mark)
        elif tag == "u":
            self.emit("</ins>")
        elif tag == "a" and self.link and self.buf is not None:
            href, start = self.link
            self.link = None
            text = "".join(self.buf[start:]).strip()
            del self.buf[start:]
            url = urljoin(self.base, href)
            own = urljoin(self.base, ".")
            if href.startswith("#") or (url.startswith(own) and "/" not in url[len(own):]):
                self.buf.append(text)       # the book's own pages
            else:
                self.buf.append(f"[{text}]({url})")

    def close_emphasis(self, mark):
        """Close *..* or **..**: drop it if empty, keep spaces outside it."""
        if self.buf is None:
            return
        space = ""
        while (self.buf and self.buf[-1] != OPEN[mark]
               and (not self.buf[-1].strip() or self.buf[-1] == BR)):
            space = self.buf.pop() + space
        if self.buf and self.buf[-1] == OPEN[mark]:
            self.buf.pop()
        else:
            if self.buf and self.buf[-1] != self.buf[-1].rstrip():
                space = " " + space
                self.buf[-1] = self.buf[-1].rstrip()
            self.buf.append(CLOSE[mark])
        if space:
            self.buf.append(space)

    def handle_data(self, data):
        if not self.inside or (self.buf is None and not data.strip()):
            return
        if self.buf and self.opened == len(self.buf) - 1 and data[:1].isspace():
            self.buf.insert(-1, " ")        # "<i> and</i>": space outside
            data = data.lstrip()
        self.emit(escape(data))

    def parts(self):
        """The blocks between <hr>s."""
        out = [[]]
        for block in self.blocks:
            if block[0] == "hr":
                out.append([])
            else:
                out[-1].append(block)
        return out


def fetch(src):
    if re.match(r"https?://", src):
        req = urllib.request.Request(src, headers={"User-Agent": "Mozilla/5.0 (bopsecrets_to_markdown.py)"})
        with urllib.request.urlopen(req) as r:
            raw = r.read()
    else:
        with open(src, "rb") as f:
            raw = f.read()
    return raw.decode("utf-8", errors="replace")


def parse(src, base):
    page = Page(base)
    page.feed(fetch(src))
    page.end_block()
    return page


def plain(text):
    """A heading's text: one line, without emphasis marks."""
    return re.sub(r"\s+", " ", text.replace("*", "")).strip()


def render(blocks, level=1):
    """Markdown for a list of blocks.  Headings start at `level`."""
    out, title = [], []
    quoted = False                # the last block written was in a quote
    for kind, text, quote in blocks:
        if kind == "h2" and quote == 0:
            title.append(plain(text))
            continue
        if title:
            out.append("#" * level + " " + " ".join(title))
            title = []
        number = re.fullmatch(r"\**\s*(\d+)\s*\**", text.replace("\n", ""))
        if number and quote == 0:
            out.append("#" * (level + 1) + " " + number.group(1))
            quoted = False
            continue
        if kind in ("h3", "h4") and quote == 0:
            out.append("#" * (level + 1) + " " + plain(text))
            quoted = False
            continue
        text = escape_start(text).replace("\n", "  \n")
        if quote:
            # The epigraphs sit in two <blockquote>s, for indentation only;
            # paragraphs of one quotation stay in one Markdown quote.
            text = "\n".join("> " + line if line.strip() else ">" for line in text.split("\n"))
            if quoted:
                out[-1] += "\n>\n" + text
                continue
        out.append(text)
        quoted = bool(quote)
    if title:
        out.append("#" * level + " " + " ".join(title))
    return out


def body(page):
    """The page's first part without its <h1> (the book's title)."""
    blocks = page.parts()[0]
    while blocks and blocks[0][0] == "h1":
        blocks = blocks[1:]
    # the notes page's "(Guy Debord)" under the title
    while blocks and blocks[0][0] == "h2" and plain(blocks[0][1]).startswith("("):
        blocks = blocks[1:]
    return blocks


def main():
    ap = argparse.ArgumentParser(description=__doc__.split("\n")[0])
    ap.add_argument("src", help="URL or local file of the book's contents page")
    ap.add_argument("out", help="Markdown file to write")
    ap.add_argument("--compare-notes", metavar="FILE",
                    help="write how each chapter page's notes differ from the notes page to FILE")
    ap.add_argument("--notes-page", metavar="FILE",
                    help="write the notes page as it stands to FILE")
    args = ap.parse_args()

    index = parse(args.src, args.src)
    parts = index.parts()
    head = parts[0]
    title = plain(next(t for k, t, _ in head if k == "h1"))
    credit = next((t for k, t, _ in head if k == "h3"), None)
    author = index.author
    out = [f"# {title}", f"**{author}**"]
    if credit:
        out.append(plain(credit))
    preface = [b for b in parts[1]]
    out += render(preface)

    pages = [h for h in dict.fromkeys(index.links)
             if re.fullmatch(r"[\w-]+\.html?", h)]
    chapters = [h for h in pages if re.fullmatch(r"\d+\.html?", h)]
    others = [h for h in pages if h not in chapters]
    chapter_notes = []
    for href in chapters:
        url = urljoin(args.src, href)
        page = parse(url, url)
        out += render(body(page))
        # the notes without their heading and "(References are to ...)"
        notes = [b for b in page.parts()[1] if b[0] not in ("h3", "h4")]
        chapter_notes.append((href, render(notes)))
    notes_text = None
    for href in others:
        url = urljoin(args.src, href)
        page = parse(url, url)
        blocks = body(page)
        if href.startswith("notes"):
            notes_text = render(blocks)
            # The notes page's introduction, up to "References are to the
            # numbered theses"; then the notes as the chapter pages give them.
            first = next(i for i, b in enumerate(blocks)
                         if plain(b[1]).startswith("Chapter 1 epigraph"))
            out += render(blocks[:first])
            for _, notes in chapter_notes:
                out += notes
            if args.notes_page:
                write_markdown(args.notes_page, [("title", plain(blocks[0][1])), ("source", url)],
                               "\n\n".join(notes_text).strip() + "\n")
        else:
            # The index page's <h1> is "Index to Guy Debord's <i>The Society
            # of the Spectacle</i>"; the book's contents call it "Index".
            out.append("# Index")
            out += render(blocks)

    fields = [("title", title), ("author", author),
              ("source", args.src if re.match(r"https?://", args.src) else None)]
    write_markdown(args.out, fields, "\n\n".join(out).strip() + "\n")

    if args.compare_notes and notes_text:
        compare_notes(notes_text, chapter_notes, args.compare_notes)


def label(note):
    """A note's opening words, up to the first colon or 60 characters."""
    words = plain(note).split(":")[0]
    return words if len(words) <= 60 else words[:60].rsplit(" ", 1)[0] + " …"


def compare_notes(full, chapters, path):
    """Write, for each note on a chapter page, how it differs from the notes page."""
    first = next(i for i, p in enumerate(full) if plain(p).startswith("Chapter 1 epigraph"))
    full = full[first:]                 # the notes, without the introduction
    used = set()
    lines = []
    for href, notes in chapters:
        lines += ["", f"## {href}", ""]
        for note in notes:
            if note.startswith("#"):
                continue
            same = [i for i, p in enumerate(full) if label(p) == label(note)]
            if len(same) == 1:
                best = same[0]
            else:
                best = max((difflib.SequenceMatcher(None, note, p, autojunk=False).ratio(), i)
                           for i, p in enumerate(full))[1]
            other = full[best]
            if not same and difflib.SequenceMatcher(None, note, other, autojunk=False).ratio() < 0.5:
                lines.append(f"- **{label(note)}**: only on {href}")
                continue
            used.add(best)
            if other == note:
                continue
            a, b = other.split(" "), note.split(" ")
            changes = []
            for op, i1, i2, j1, j2 in difflib.SequenceMatcher(None, a, b, autojunk=False).get_opcodes():
                if op == "equal":
                    continue
                before = " ".join(a[max(0, i1 - 3):i1])
                after = " ".join(a[i2:i2 + 3])
                changes.append(f"  - …{before} ⟦{' '.join(a[i1:i2])}⟧ → ⟦{' '.join(b[j1:j2])}⟧ {after}…")
            lines.append(f"- **{label(note)}**")
            lines += changes
    lines = ["Each change reads ⟦notes page⟧ → ⟦chapter page⟧, with a few words of the notes page on either side."] + lines
    missing = [label(p) for i, p in enumerate(full) if i not in used]
    lines += ["", "## Only on notes.htm", ""] + [f"- **{m}**" for m in missing]
    with open(path, "w", encoding="utf-8") as f:
        f.write("\n".join(lines).strip() + "\n")


if __name__ == "__main__":
    main()
