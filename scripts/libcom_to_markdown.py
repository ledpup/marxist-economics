"""Convert an article on libcom.org to one Markdown file.

Written for the French original of Ratgeb's book (libcom.org/article/
de-la-greve-sauvage-lautogestion-generalisee-raoul-vaneigem), Bill
Watson's "Counter-Planning on the Shop Floor" and David Adam's "Marx's
critique of socialist labor-money schemes and the myth of council
communism's Proudhonism".  Uses only the standard library.

What it relies on in libcom's markup (the Drupal site of 2021 on):
  title        <title> is "<Title> - <Author> | libcom.org".  Title, author
               and the article's URL go in the YAML front matter (kept if
               the output file has some)
  introduction libcom's own summary is the <div> with class
               "field--name-field-introduction" -> an italic paragraph,
               marked as libcom's
  text         the article is the <div> with class "field--name-field-body".
               Its <p>s are paragraphs.  A <br> inside a <p> also starts a new
               paragraph, because libcom's texts use <br> where the original
               has separate lines (lettered items, headings).  <em>/<i> ->
               *..*, <strong>/<b> -> **..**, <h2>-<h4> -> "##"-"####",
               <blockquote> -> "> ", links kept as absolute URLs.  Unbalanced
               <em>s (an <em> where </em> was meant, a stray </em>) are
               read as a browser shows them: nested ones count once, and
               emphasis left open closes at the end of the paragraph
  footnotes    a marker "[n]" in the text -> "[^n]"; a paragraph that starts
               "[n]" -> the definition "[^n]: ...".  Drupal's footnotes
               module instead marks a note <a class="see-footnote">n</a> and
               lists the notes in <ul class="footnotes">, each an
               <li class="footnote"> opening with <a class="footnote-label">n</a>;
               these become "[^n]" and "[^n]: ..." too
  numbers      a number that opens a paragraph ("1. ...") is escaped so that
               it doesn't become a Markdown list

libcom's texts carry no headings as such: section and chapter headings are
plain paragraphs, so mark them up by hand after converting.

Usage: python scripts/libcom_to_markdown.py <url-or-file> output.md
"""
import argparse
import re
import urllib.request
from html.parser import HTMLParser
from urllib.parse import urljoin

from markdown_header import write_markdown

BASE = "https://libcom.org/"


def escape(text):
    """Escape what Markdown would read as syntax in running text."""
    return re.sub(r"([*_\\`])", r"\\\1", text)


def escape_start(text):
    """Escape a list or quote marker at the start of a paragraph."""
    text = re.sub(r"^([#>+])(\s)", r"\\\1\2", text)
    return re.sub(r"^(\d+)([.)])(\s)", r"\1\\\2\3", text)


class Article(HTMLParser):
    """The title, introduction and body paragraphs of a libcom article."""

    def __init__(self):
        super().__init__(convert_charrefs=True)
        self.title = ""
        self.in_title = False
        self.field = None      # "intro" or "body" while inside that <div>
        self.depth = 0         # <div> nesting inside the field
        self.intro, self.body = [], []
        self.buf = None
        self.kind = "p"
        self.href = None
        self.quote = 0         # <blockquote> depth
        self.emph = {"*": 0, "**": 0}   # open <em>, <strong> per block
        self.skip = 0          # inside a footnote link: drop its text

    def start_block(self, kind="p"):
        self.end_block()
        self.buf, self.kind = [], kind
        self.emph = {"*": 0, "**": 0}

    def open_emph(self, mark):
        self.emph[mark] += 1
        if self.emph[mark] == 1:
            self.buf.append(mark)

    def close_emph(self, mark):
        if self.emph[mark]:
            self.emph[mark] -= 1
            if not self.emph[mark]:
                # "*text *" isn't emphasis: close it before the space
                text = "".join(self.buf)
                space = text[len(text.rstrip()):]
                self.buf[:] = [text.rstrip(), mark, space]

    def end_block(self):
        if self.buf is None:
            return
        for mark in ("**", "*"):
            if self.emph[mark]:
                self.emph[mark] = 1
                self.close_emph(mark)
        if self.quote and self.kind == "p":
            self.kind = "quote"
        text = re.sub(r"\s+", " ", "".join(self.buf)).strip()
        self.buf = None
        if self.kind == "note":
            text = f"[{self.note}] {text}"
        if text:
            (self.intro if self.field == "intro" else self.body).append((self.kind, text))

    def handle_starttag(self, tag, attrs):
        attrs = dict(attrs)
        if tag == "title":
            self.in_title = True
        if tag == "div":
            cls = attrs.get("class") or ""
            if self.field:
                self.depth += 1
            elif "field--name-field-introduction" in cls:
                self.field, self.depth = "intro", 0
            elif "field--name-field-body" in cls:
                self.field, self.depth = "body", 0
            return
        if not self.field:
            return
        cls = attrs.get("class") or ""
        if tag == "blockquote":
            self.end_block()
            self.quote += 1
            return
        if tag == "li" and "footnote" in cls.split():
            self.start_block("note")
            return
        if tag == "a" and ("see-footnote" in cls or "footnote-label" in cls):
            if self.buf is None:
                self.start_block()
            self.skip += 1
            label = re.sub(r"\D", "", attrs.get("href", "").split("_")[0])
            if "see-footnote" in cls:
                # the marker follows its word, as the superscript did
                text = "".join(self.buf).rstrip()
                self.buf[:] = [text, f"[^{label}]"]
            if "footnote-label" in cls:
                self.note = label
            return
        if tag == "p":
            self.start_block()
        elif tag in ("h2", "h3", "h4"):
            self.start_block(tag)
        elif tag == "br":
            kind = self.kind
            self.start_block(kind)
        elif self.buf is None:
            self.start_block()
        if self.buf is None:
            return
        if tag in ("em", "i"):
            self.open_emph("*")
        elif tag in ("strong", "b"):
            self.open_emph("**")
        elif tag == "a" and attrs.get("href"):
            self.href = urljoin(BASE, attrs["href"])
            self.buf.append("[")

    def handle_endtag(self, tag):
        if tag == "title":
            self.in_title = False
        if tag == "div" and self.field:
            if self.depth == 0:
                self.end_block()
                self.field = None
            else:
                self.depth -= 1
            return
        if not self.field:
            return
        if tag == "blockquote":
            self.end_block()
            self.quote -= 1
            return
        if self.buf is None:
            return
        if tag == "a" and self.skip:
            self.skip -= 1
        elif tag in ("p", "h2", "h3", "h4", "li"):
            self.end_block()
        elif tag in ("em", "i"):
            self.close_emph("*")
        elif tag in ("strong", "b"):
            self.close_emph("**")
        elif tag == "a" and self.href:
            self.buf.append(f"]({self.href})")
            self.href = None

    def handle_data(self, data):
        if self.in_title:
            self.title += data
        elif self.field and not self.skip:
            if self.buf is None:
                self.start_block()
            self.buf.append(escape(data))


def title_and_author(article):
    title, _, author = article.title.split(" | ")[0].rpartition(" - ")
    title, author = title.strip(), author.strip()
    return (title, author) if title else (author, "")


def render(article):
    title, author = title_and_author(article)
    out = [f"# {title}", ""]
    if author:
        out += [f"**{author}**", ""]
    for _, text in article.intro:
        out += [f"*libcom's introduction:* {text.strip('*')}", ""]
    for kind, text in article.body:
        note = re.match(r"\\?\[(\d+)\\?\]\s*(.*)", text)
        if note:
            out += [f"[^{note.group(1)}]: {note.group(2)}", ""]
            continue
        text = re.sub(r"\[(\d+)\](?!\()", r"[^\1]", text)
        if kind == "quote":
            out += ["> " + escape_start(text), ""]
        elif kind != "p":
            out += ["#" * int(kind[1]) + " " + text, ""]
        else:
            out += [escape_start(text), ""]
    return "\n".join(out)


def fetch(source):
    if re.match(r"https?://", source):
        req = urllib.request.Request(source, headers={"User-Agent": "Mozilla/5.0"})
        with urllib.request.urlopen(req) as resp:
            return resp.read().decode("utf-8")
    with open(source, encoding="utf-8") as f:
        return f.read()


def main():
    ap = argparse.ArgumentParser(description=__doc__.split("\n")[0])
    ap.add_argument("source", help="libcom article URL or saved HTML file")
    ap.add_argument("output", help="Markdown file to write")
    ap.add_argument("--url", help="URL to cite when the source is a saved file")
    args = ap.parse_args()
    article = Article()
    article.feed(fetch(args.source))
    title, author = title_and_author(article)
    fields = [("title", title), ("author", author), ("source", args.url or args.source)]
    write_markdown(args.output, fields, render(article))


if __name__ == "__main__":
    main()
