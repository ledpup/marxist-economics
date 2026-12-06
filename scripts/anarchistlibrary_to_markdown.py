"""Convert a text on The Anarchist Library to one Markdown file.

Written for Castoriadis's "On the Content of Socialism"
(theanarchistlibrary.org/library/cornelius-castoriadis-on-the-content-of-
socialism).  Uses only the standard library.

It reads the text's Muse source, which the library publishes beside every
text: the page URL with ".muse" added.  Muse is Amusewiki's markup, and is
cleaner to convert than the HTML page.  What it relies on:
  directives   "#title", "#subtitle", "#author", "#date", "#source" and
               "#notes" at the top, one per line, up to the first blank line.
               They make the YAML front matter ("#date" -> first_published,
               "#source" -> retrieved; kept if the output file has some) and
               the title block: "# Title", the subtitle in italics,
               "**Author**", the date, then the notes (the library's
               publication details), with each <br> a line break
  headings     "* " to "***** " at the start of a line -> "#" to "#####"
  comments     a line starting "; " is dropped
  inline       <em>/<i> and *..* -> *..*; <strong>/<b> and **..** -> **..**;
               ***..*** -> ***..***; <sup>/<sub> kept; <br> -> a line break;
               [[url][text]] -> [text](url); [[url]] -> <url>
  footnotes    "[n]" in the text -> "[^n]", and a line starting "[n] " -> the
               definition "[^n]: ..."; secondary notes "{n}" -> "[^rn]".  As in
               Amusewiki, "[n]" is a note only if the text defines note n, so
               a bracketed year such as "[1957]" stays as it is
  quotations   <quote> ... </quote>, and a paragraph indented by spaces that is
               not a list item, -> "> " block quote
  lists        an indented line starting "1. ", "a. " or "- " -> a list item
  numbers      a number that opens an unindented paragraph ("1. ...") is
               escaped so that it doesn't become a Markdown list

Tables, <verse>, <example> and images are not handled: the script warns
about any other tag it meets, so check the output where it does.

Usage: python scripts/anarchistlibrary_to_markdown.py <url-or-file> output.md
"""
import argparse
import re
import sys
import urllib.request

from markdown_header import write_markdown

INLINE_TAGS = {"em": "\x01", "/em": "\x02", "i": "\x01", "/i": "\x02",
               "strong": "\x03", "/strong": "\x04", "b": "\x03", "/b": "\x04"}
KEPT_TAGS = {"sup", "/sup", "sub", "/sub"}
DEFINED = set()   # numbers of the footnotes the text defines, as in "[n] ..."

TOKEN = re.compile(
    r"<(/?[a-z]+)>"                                  # 1 tag
    r"|\[\[([^\]]+)\](?:\[([^\]]+)\])?\]"            # 2 url, 3 text
    r"|\[(\d+)\]"                                    # 4 footnote
    r"|\{(\d+)\}"                                    # 5 secondary footnote
    r"|(?<![\w*\\])(\*{1,3})(?=[^\s*])(.+?)(?<=[^\s*])\6(?![\w*])")  # 6 stars, 7 text


def fetch(source):
    if re.match(r"https?://", source):
        url = source if source.endswith(".muse") else source.rstrip("/") + ".muse"
        req = urllib.request.Request(url, headers={"User-Agent": "Mozilla/5.0"})
        with urllib.request.urlopen(req) as r:
            return r.read().decode("utf-8")
    with open(source, encoding="utf-8") as f:
        return f.read()


def escape(text):
    """Escape what Markdown would read as syntax in running text."""
    text = re.sub(r"([*_\\`])", r"\\\1", text)
    return re.sub(r"<(?=[A-Za-z/!])", r"\\<", text)


def inline(text):
    """Convert one paragraph's Muse inline markup to Markdown."""
    out, pos = [], 0
    for m in TOKEN.finditer(text):
        out.append(escape(text[pos:m.start()]))
        pos = m.end()
        tag, url, label, note, note2, stars, starred = m.groups()
        if tag:
            if tag in INLINE_TAGS:
                out.append(INLINE_TAGS[tag])
            elif tag in KEPT_TAGS:
                out.append(f"<{tag}>")
            elif tag == "br":
                out.append("  \n")
            else:
                print(f"warning: tag <{tag}> not handled", file=sys.stderr)
                out.append(escape(m.group(0)))
        elif url:
            out.append(f"[{inline(label)}]({url})" if label else f"<{url}>")
        elif note and note in DEFINED:
            out.append(f"[^{note}]")
        elif note:   # a bracketed number that is no note, such as "[1957]"
            out.append(m.group(0))
        elif note2:
            out.append(f"[^r{note2}]")
        else:
            out.append(stars + inline(starred) + stars)
    out.append(escape(text[pos:]))
    md = "".join(out)
    # Keep spaces outside emphasis markers ("<em>word </em>" -> "*word* ").
    for open_, close in (("\x01", "\x02"), ("\x03", "\x04")):
        md = re.sub(rf"{open_}(\s+)", rf"\1{open_}", md)
        md = re.sub(rf"(\s+){close}", rf"{close}\1", md)
        md = md.replace(open_ + close, "")
    md = md.replace("\x01", "*").replace("\x02", "*").replace("\x03", "**").replace("\x04", "**")
    return md


def block_escape(md):
    """Escape a paragraph start that Markdown would read as a block."""
    md = re.sub(r"^(\d+)\.(?=\s)", r"\1\\.", md)
    return re.sub(r"^([-+#>])(?=\s|$)", r"\\\1", md)


def directives(muse):
    head, _, body = muse.partition("\n\n")
    meta = {}
    for line in head.splitlines():
        m = re.match(r"#(\w+)\s*(.*)", line)
        if m:
            meta[m.group(1)] = m.group(2).strip()
    return meta, body


def fields(meta, cited):
    """Front matter fields from the directives.  "#date" is usually the year
    of first publication; "#source" says where the library took the text."""
    return [("title", meta.get("title")), ("subtitle", meta.get("subtitle")),
            ("author", meta.get("author")), ("first_published", meta.get("date")),
            ("source", re.sub(r"[.]muse$", "", cited)), ("retrieved", meta.get("source"))]


def title_block(meta):
    parts = [f"# {inline(meta.get('title', ''))}"]
    if meta.get("subtitle"):
        parts.append(f"*{inline(meta['subtitle'])}*")
    if meta.get("author"):
        parts.append(f"**{inline(meta['author'])}**")
    if meta.get("date"):
        parts.append(escape(meta["date"]))
    if meta.get("notes"):
        notes = inline(meta["notes"])
        parts.append("\n".join(l.strip() + "  " for l in notes.split("  \n")).rstrip())
    return parts


def body_blocks(body):
    """Muse paragraphs (split at blank lines) -> Markdown blocks."""
    blocks, quote = [], None
    for para in re.split(r"\n\s*\n", body):
        lines = [l for l in para.split("\n") if not re.match(r";( |$)", l)]
        if not lines:
            continue
        text = "\n".join(lines)
        # <quote> may open and close in this paragraph or in later ones.
        if text.strip().startswith("<quote>"):
            quote = []
            text = text.strip()[len("<quote>"):].strip()
        closing = text.rstrip().endswith("</quote>")
        if closing:
            text = text.rstrip()[:-len("</quote>")].strip()
        if quote is not None:
            if text:
                quote.append(inline(" ".join(l.strip() for l in text.split("\n"))))
            if closing:
                blocks.append("\n>\n".join("> " + q for q in quote))
                quote = None
            continue
        first = lines[0]
        h = re.match(r"(\*{1,5}) (.+)", first)
        if h and len(lines) == 1:
            blocks.append("#" * len(h.group(1)) + " " + inline(h.group(2).strip()))
            continue
        joined = " ".join(l.strip() for l in lines)
        d = re.match(r"\[(\d+)\] (.*)", joined)
        d2 = re.match(r"\{(\d+)\} (.*)", joined)
        li = re.match(r"\s+(\d+\.|[a-z]\.|-) (.*)", first)
        if d:
            blocks.append(f"[^{d.group(1)}]: {inline(d.group(2))}")
        elif d2:
            blocks.append(f"[^r{d2.group(1)}]: {inline(d2.group(2))}")
        elif li:
            marker = "-" if li.group(1) == "-" else li.group(1)
            if re.match(r"[a-z]\.", marker):   # Markdown has no lettered lists
                blocks.append(f"{marker[0]}\\. " + inline(" ".join(l.strip() for l in lines)[len(marker) + 1:]))
            else:
                blocks.append(f"{marker} " + inline(joined.strip()[len(marker) + 1:]))
        elif re.match(r"\s{2,}\S", first):
            blocks.append("> " + inline(joined.strip()))
        else:
            blocks.append(block_escape(inline(joined)))
    return blocks


def convert(muse, cited):
    """(front matter fields, Markdown body)."""
    meta, body = directives(muse.replace("\r\n", "\n"))
    DEFINED.update(re.findall(r"^\[(\d+)\] ", body, re.M))
    blocks = title_block(meta) + body_blocks(body)
    return fields(meta, cited), "\n\n".join(blocks) + "\n"


def main():
    ap = argparse.ArgumentParser(description=__doc__.split("\n")[0])
    ap.add_argument("source", help="Anarchist Library text URL, or a saved .muse file")
    ap.add_argument("output", help="Markdown file to write")
    ap.add_argument("--url", help="URL to cite when the source is a saved file")
    args = ap.parse_args()
    write_markdown(args.output, *convert(fetch(args.source), args.url or args.source))


if __name__ == "__main__":
    main()
