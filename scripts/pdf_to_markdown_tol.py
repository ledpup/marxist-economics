"""Convert Anthony Paul Hayes's "The Time of Our Lives: Gilles Dauvé, Marx,
& the Critique of Labour" from PDF to Markdown.  Shared code is in
pdf_markdown_common.py.  The YAML front matter is written by
markdown_header.py, which keeps the output file's own if it has some.

The PDF is a typescript of the essay: a Word document saved as
PDF (Ghostscript, 6 August 2026), with a clean text layer.

Layout facts the converter relies on (found by inspecting the PDF):
  pages        A4, 595 x 842pt, 48 pages; the essay starts on page 1
  title        Aptos Display Bold 20 (title) and 16 (subtitle), then
               "by Anthony Paul Hayes" in Aptos Bold 12, on page 1
  body text    Aptos 12 at x = 72, lines ~17pt apart, paragraphs ~25pt
               apart, no first-line indent; justified, by widening the gap
               after each space (see stretch())
  block quotes Aptos 12 at x = 108 (the epigraphs too)  ->  ">"
  headings     Aptos 16, capitals ("1. INTRODUCTION") = section  ->  "##"
               Aptos 14 ("3.1. The two definitions ...") = subsection  ->  "###"
  emphasis     Aptos Italic; "Acknowledgements." in Aptos Bold
  break        "***" on a line of its own, before the acknowledgements
  footnotes    Aptos 10 at the foot of the page, each opening with a 6pt
               number; numbering runs 1-122 through the essay; a note can
               run on to the foot of the next page
  markers      ~7pt raised digits in the text; 6pt raised "th" in notes
  running head "Hayes / Time of Our Lives" in italic at the top (y ~35)
  page numbers Aptos 12 at the foot (y ~776)
  ligatures    the letters of a ligature ("fi") can have x positions out
               of order, so the text layer's order is kept
  line ends    Word does not hyphenate: a line ending in "-" ends in a real
               hyphen or dash ("time-|counting", "1)--|refers"), or breaks a
               URL, and joins the next line without a space

The title and subtitle, set in capitals, are written in title case; the
headings are kept in the capitals the PDF sets them in.  The "***" before
the acknowledgements is written ---, and URLs in angle brackets become
autolinks.  The PDF's own
misprints are corrected in MISPRINTS; the printed readings are listed in
notes/The_Time_of_Our_Lives.md.

Usage: python scripts/pdf_to_markdown_tol.py PDFs/The_time_of_our_lives_Gilles_Dauve_Marx.pdf Documents/The_Time_of_Our_Lives.md
"""
import re
import sys
from collections import Counter

import pymupdf

from markdown_header import fields_from_body, relative_source, write_markdown
from pdf_markdown_common import Char, Line, block_escape, render, smart_title, tokens_of

SMALL = 9          # smaller = note marker or superscript (6-7pt)
PARA_GAP = 21      # body: lines ~17 apart, paragraphs ~25
HEAD_Y, FOLIO_Y = 50, 770
QUOTE_X = 100      # body at 72, block quotes at 108
TERMINAL = ".!?:’”\""

# The PDF's own misprints, as (printed, corrected) in the Markdown of a
# paragraph or note; each must match.  The printed readings, and what
# confirms each correction, are listed in the notes file.
MISPRINTS = [
    # the text
    ("tension though which", "tension through which"),
    ("What it to be abolished", "What is to be abolished"),
    ("French trans.1951", "French trans. 1951"),
    ("the end of1964", "the end of 1964"),
    ("Vaneigem’s grounds this", "Vaneigem grounds this"),
    ("French far-and ultra-lefts", "French far- and ultra-lefts"),
    ("(1969) --he", "(1969)--he"),
    ("labour-- purposeful", "labour--purposeful"),
    ("‘Funes, His Memory.[^101]", "‘Funes, His Memory’.[^101]"),    # the title as note 101 gives it
    ("Funes possess a", "Funes possesses a"),
    ("because he treat time", "because he treats time"),
    # the notes
    ("was moistly written", "was mostly written"),                   # note 8
    ("(p. 220)., p. 220", "(p. 220)."),                              # note 37
    ("\\[Grundrisse\\]’, p. 40..", "\\[Grundrisse\\]’, p. 40."),     # note 56
    ("*Theory of the Derivé", "*Theory of the Dérive"),              # note 63
    ("Situationist Interational", "Situationist International"),     # note 72
    ("trans. by Knabb Ken", "trans. by Ken Knabb"),                  # note 85
    ("Re-Emergence’’,", "Re-Emergence’,"),                           # note 89
    ("*Arguments*, no, 15", "*Arguments*, no. 15"),                  # note 90
    ("(1963)’.In an", "(1963)’. In an"),                             # note 92
]
FIXED = Counter()


# ----------------------------------------------------------------- extraction

def ordered(chars):
    """The letters of a ligature ("fi", "ffi") share one glyph, and their x
    positions can run backwards ("fnially"); Line sorts by x, so make x
    follow the order of the text layer."""
    out, x = [], -1e9
    for c in chars:
        x = max(c.x0, x + 0.001)
        out.append(c._replace(x0=x))
    return out


def page_lines(page, pno):
    """Visual lines of a page, spans on the same baseline merged."""
    rows = []
    for b in page.get_text("rawdict")["blocks"]:
        for l in b.get("lines", []):
            chars = ordered([Char(ch["c"], *ch["bbox"], s["font"], s["size"], s["flags"], False, False)
                             for s in l["spans"] for ch in s["chars"]])
            if not any(c.c.strip() for c in chars):
                continue
            line = Line(chars, pno, SMALL)
            for i, row in enumerate(rows):
                overlap = min(row.y1, line.y1) - max(row.y0, line.y0)
                if overlap > 0.5 * min(row.y1 - row.y0, line.y1 - line.y0):
                    rows[i] = Line(row.chars + line.chars, pno, SMALL)
                    break
            else:
                rows.append(line)
    rows.sort(key=lambda r: r.y0)
    return rows


def line_kind(l):
    text = l.text.strip()
    if l.y0 < HEAD_Y:
        return "head"
    if l.y0 > FOLIO_Y and text.isdigit():
        return "folio"
    if l.size >= 19:
        return "title"
    if l.size >= 15:
        return "subtitle" if l.bold > 0.5 else "h2"
    if l.size >= 13:
        return "h3"
    if l.size < 11:
        return "note"
    if text == "***":
        return "break"
    if l.page == 0 and text.startswith("by ") and l.bold > 0.5:
        return "byline"
    return "quote" if l.x0 > QUOTE_X else "text"


def note_number(line):
    """The small number that opens a footnote, as (number, chars), or None."""
    digits = ""
    for i, c in enumerate(line.chars):
        if c.size < SMALL and c.c.isdigit():
            digits += c.c
        elif digits or c.c.strip():
            return (int(digits), i) if digits else None
    return None


# --------------------------------------------------------------- paragraphs

def extract(doc):
    """Return (front lines by kind, body paragraphs, {note number: lines});
    a body paragraph is a dict of kind and lines."""
    front, paras, notes = {}, [], {}
    last_note, prev = None, None
    for pno in range(doc.page_count):
        lines = page_lines(doc[pno], pno)
        for l in lines:
            kind = line_kind(l)
            if kind in ("head", "folio"):
                continue
            if kind in ("title", "subtitle", "byline"):
                front.setdefault(kind, []).append(l)
                continue
            if kind == "note":
                n = note_number(l)
                if n:
                    last_note = n[0]
                    l.chars = l.chars[n[1]:]
                    notes[last_note] = [l]
                else:  # continues the note, perhaps from the previous page
                    notes[last_note].append(l)
                continue
            cur = paras[-1] if paras else None
            if cur and cur["kind"] == kind and continues(prev, l, kind):
                cur["lines"].append(l)
            else:
                paras.append({"kind": kind, "lines": [l]})
            prev = l
    return front, paras, notes


def continues(a, b, kind):
    if kind == "break":
        return False
    if a.page == b.page:
        return b.y0 - a.y0 < PARA_GAP
    # page break: continue a paragraph that stops mid-sentence, or whose
    # last line is justified
    last, first = a.text.rstrip(), b.text.lstrip()[:1]
    if first.islower() or last[-1:] not in TERMINAL and not last[-1:].isdigit():
        return True
    return stretch(a) > 0.1


def stretch(line):
    """How far, on average, justification has widened the word spaces of a
    line.  Word sets each space at its natural width and moves the next
    word along; the last line of a paragraph is not widened (0.00-0.02).
    A line can also be squeezed (negative) to fit its last word, and that
    happens to the last line of a paragraph too, so only widening shows
    that a line is not a paragraph's last."""
    cs, gaps = line.chars, []
    for i in range(1, len(cs) - 1):
        if cs[i].c == " " and cs[i - 1].c.strip() and cs[i + 1].c.strip() and cs[i + 1].size >= SMALL:
            gaps.append(cs[i + 1].x0 - cs[i].x1)
    return sum(gaps) / len(gaps) if gaps else 0


def join(lines):
    """Concatenate line tokens.  A line that ends in a space joins the next
    with one; a line that doesn't (a hyphen, a dash, a broken URL) joins it
    directly."""
    toks = []
    for line in lines:
        new = tokens_of(line)
        while new and not new[0][0].strip():
            new.pop(0)
        if not new:
            continue
        if toks:
            spaced = not toks[-1][0][-1:].strip()
            while not toks[-1][0].strip():
                toks.pop()
            toks[-1][0] = toks[-1][0].rstrip()
            new[0][0] = new[0][0].lstrip()
            if spaced:
                toks.append([" ", None, None, "t", None])
        toks.extend(new)
    return toks


def fix(md):
    # the PDF prints URLs in angle brackets; write them as autolinks
    md = re.sub(r"&lt;(https?://[^\s>]+)>", r"<\1>", md)
    for old, new in MISPRINTS:
        if old in md:
            FIXED[old] += md.count(old)
            md = md.replace(old, new)
    return md


# --------------------------------------------------------------------- main

def front_matter(front):
    """Title and subtitle are set in capitals; the byline "by ..." becomes
    the bold author line."""
    def text(kind):
        return " ".join(l.text.strip() for l in front[kind]).strip(" :")
    author = re.sub(r"^by\s+", "", text("byline"))
    return [f"# {smart_title(text('title'))}",
            f"*{smart_title(text('subtitle'))}*",
            f"**{author}**"]


def convert(pdf_path):
    doc = pymupdf.open(pdf_path)
    front, paras, notes = extract(doc)

    blocks, used = front_matter(front), []
    for p in paras:
        kind = p["kind"]
        toks = join(p["lines"])
        used += [int(t[0]) for t in toks if t[3] == "fn"]
        if kind == "break":
            blocks.append("---")
        elif kind in ("h2", "h3"):
            level = "##" if kind == "h2" else "###"
            blocks.append(f"{level} {render(toks, headline=True)}")
        elif kind == "quote":
            blocks.append("> " + fix(render(toks)))
        else:
            blocks.append(block_escape(fix(render(toks))))

    for n in sorted(notes):
        blocks.append(f"[^{n}]: " + fix(render(join(notes[n]))))

    if used != sorted(set(used)) or set(used) != set(notes):
        print(f"warning: markers {used} against notes {sorted(notes)}", file=sys.stderr)
    for old, _ in MISPRINTS:
        if not FIXED[old]:
            print(f"warning: misprint not found: {old!r}", file=sys.stderr)
    return "\n\n".join(blocks) + "\n"


if __name__ == "__main__":
    src, dst = sys.argv[1:3]
    md = convert(src)
    write_markdown(dst, fields_from_body(md, relative_source(src, dst)), md)
    print(f"wrote {dst} ({len(md):,} chars)")
