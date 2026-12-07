"""Convert Pétroleuse Press's reprint of "Women and the Subversion of the
Community" (Mariarosa Dalla Costa and Selma James) from PDF to Markdown.
Shared code is in pdf_markdown_common.py.  The YAML front matter is written
by markdown_header.py, which keeps the output file's own if it has some.

The PDF is part 2 of Pétroleuse's reprint of *The Power of Women and the
Subversion of the Community*: the essay only, without the book's foreword,
introduction and "A Woman's Place".  It is typeset (InDesign), with a clean
text layer.

Layout facts the converter relies on (found by inspecting the PDF):
  pages        396 x 612pt; page 1 is the cover, page 36 the back cover,
               the essay runs on pages 2-35
  ligatures    the letters of a ligature ("Th", "fi", "ft") can have x
               positions out of order, so the text layer's order is kept
  body text    Garamond 11, lines ~12.7pt apart, paragraphs ~22pt apart,
               no first-line indent; the typesetter's line-end hyphens are
               soft hyphens (U+00AD), so a line ending in one always joins
  drop caps    a single Garamond 30.5 letter beside the first two lines of a
               paragraph that opens the essay, a section, or a part the 1975
               Falling Wall edition separates with asterisks
  headings     Helvetica Neue 16, capitals = section  ->  "##"
               Helvetica Neue 12, capitals ("A. THE PRODUCTIVITY ...")
               = subsection  ->  "###"
               small capitals (Helvetica Neue 8.4 lower case, its spaces and
               punctuation 12pt) on a line of their own  ->  "####"
  emphasis     Garamond italic
  footnotes    Garamond 9 at the foot of the page, each opening with a bold
               number (6 and 7 in roman); numbering runs 1-20 through the
               essay; an indented line opens a new paragraph of a note
  markers      6.4pt raised digits in the text
  page numbers Garamond 10 at the foot (y ~564); no running heads

Headings set in capitals or small capitals are written in sentence case, as
the 1975 edition sets the section and run-in headings.  The reprint's own
misprints are corrected in MISPRINTS; the printed readings are listed in
notes/Women_and_the_Subversion_of_the_Community.md.

Usage: python scripts/pdf_to_markdown_wsc.py PDFs/Dalla_Costa_and_James-Women_and_the_Subversion_of_the_Community.pdf Documents/Women_and_the_Subversion_of_the_Community.md
"""
import re
import sys
from collections import Counter

import pymupdf

from markdown_header import fields_from_body, relative_source, write_markdown
from pdf_markdown_common import (Char, Line, block_escape, build_vocab, dehyphenate,
                                 render, smart_title, tokens_of)

FIRST_PAGE, LAST_PAGE = 1, 34  # 0-based: the essay; 0 is the cover, 35 the back cover
SMALL = 8          # smaller = note marker (6.4pt); the small capitals are 8.4
DROP_CAP = 25      # larger = drop cap
PARA_GAP = 17      # body: lines ~12.7 apart, paragraphs ~22
FOLIO_Y = 555
TERMINAL = ".!?:”\""
SOFT_HYPHEN = chr(0xAD)

# The reprint's own misprints, as (printed, corrected) in the Markdown of a
# paragraph or note; each must match.  The printed readings, and what
# confirms each correction, are listed in the notes file.
MISPRINTS = [
    # the text ("1975" = confirmed by the 1975 Falling Wall edition)
    ("believe the. Fundamental", "believe the fundamental"),         # 1975
    ("profundity, Is precisely", "profundity, is precisely"),        # 1975
    ("organized mid controlled", "organized and controlled"),        # 1975
    ("stand in tin’ way", "stand in the way"),                       # 1975
    ("which the Women’s movement", "which the women’s movement"),    # 1975
    ("increase Unless", "increase unless"),                          # 1975
    ("psychological lid emotional", "psychological and emotional"),  # 1975
    ("integrity woman", "integrity of woman"),                       # 1975
    ("a train, a mi or", "a train, a car or"),                       # 1975
    ("where s low percentage", "where a low percentage"),            # 1975
    ("reproduction (if labor", "reproduction of labor"),             # 1975
    ("of the Wage earner", "of the wage earner"),                    # sense
    ("the (liberation of the-working", "the liberation of the working"),  # 1975
    ("for fli.mge only", "for change only"),                         # 1975
    ("a Contradiction which", "a contradiction which"),              # 1975
    ("is in compatible", "is incompatible"),                         # 1975
    ("Hut we know", "But we know"),                                  # sense
    ("family winch", "family which"),                                # 1975
    ("F or too long", "For too long"),                               # 1975
    ("it is too present", "it is to present"),                       # sense
    ("out-skirts", "outskirts"),                                     # sense
    ("head- shaking", "head-shaking"),                               # 1975
    ("Cadillac’s", "Cadillacs"),                                     # 1975
    ("In my case, nothing", "In any case, nothing"),                 # 1975
    ("inflation””the woman", "inflation – the woman"),               # 1975 (a dash)
    ("ourselvs", "ourselves"),                                       # sense
    ("the struggle other husband", "the struggle of her husband"),   # 1975
    ("basis .To link", "basis. To link"),                            # sense
    ("tons Of cotton", "tons of cotton"),                            # 1975
    # the notes
    ("based on family which", "based on a family which"),            # 1975, note 2
    ("form of muni control", "form of social control"),              # 1975, note 2
    ("Lloyd D. Easton", "Loyd D. Easton"),                           # 1975, note 4
    ("science rtfid control", "science and control"),                # 1975, note 9
    ("less men””and", "less men – and"),                             # 1975 (a dash), note 10
    ("articulated by from", "articulated way from"),                 # 1975, note 12
    ("the line geographical", "the same geographical"),              # 1975, note 14
    ("relative-standardized", "relatively standardized"),            # 1975, note 14
    ("would have give a pension", "would have given a pension"),     # sense, note 15
    ("like capita) at", "like capital at"),                          # 1975, note 17
    ("the goal hikes", "the goal takes"),                            # 1975, note 17
    ("Dietz, Verlag", "Dietz Verlag"),                               # 1975, note 18
    ("p.5 12", "p.512"),                                             # 1975, note 18
    ("life mid death", "life and death"),                            # 1975, note 18
    ("capital, In replace", "capital, to replace"),                  # 1975, note 18
    ("misunderstanding of bow in", "misunderstanding of how in"),    # 1975, note 19
    ("(Karl Max, Economic *and Philosophic Manuscripts of 1844*",
     "(Karl Marx, *Economic and Philosophic Manuscripts of 1844*"),  # 1975, note 20
]
FIXED = Counter()


# ----------------------------------------------------------------- extraction

def ordered(chars):
    """The letters of a ligature ("Th", "fi", "ft") share one glyph, and
    their x positions can run backwards ("Taht"); Line sorts by x, so make
    x follow the order of the text layer."""
    out, x = [], -1e9
    for c in chars:
        x = max(c.x0, x + 0.001)
        out.append(c._replace(x0=x))
    return out


def page_lines(page, pno):
    """Visual lines of a page in reading order, drop caps joined to the line
    they stand beside."""
    rows, caps = [], []
    for b in page.get_text("rawdict")["blocks"]:
        for l in b.get("lines", []):
            chars = ordered([Char(ch["c"], *ch["bbox"], s["font"], s["size"], s["flags"], False, False)
                             for s in l["spans"] for ch in s["chars"]])
            if not any(c.c.strip() for c in chars):
                continue
            if max(c.size for c in chars if c.c.strip()) > DROP_CAP:
                caps.extend(c for c in chars if c.c.strip())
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
    for cap in caps:
        # the first line below the top of the drop cap
        i = min(range(len(rows)), key=lambda i: abs(rows[i].y0 - cap.y0) + (rows[i].y0 < cap.y0 - 2) * 999)
        first = rows[i].chars[0]
        letter = first._replace(c=cap.c, x0=first.x0 - 2, x1=first.x0 - 1)
        rows[i] = Line([letter] + rows[i].chars, pno, SMALL)
        rows[i].drop_cap = True
    return rows


def line_kind(l):
    text = l.text.strip()
    letters = [c for c in l.chars if c.c.isalnum()]
    if l.y0 > FOLIO_Y and text.isdigit():
        return "folio"
    if letters and all("Helvetica" in c.font for c in letters):
        size = max(c.size for c in letters)
        return "h2" if size >= 15 else "h3" if size >= 11.5 else "h4"
    return "note" if l.size < 10 else "text"


def note_number(line, expected):
    """The number that opens a footnote, or None: bold, or (notes 6 and 7,
    set in roman) the next number in sequence followed by a space."""
    m = re.match(r"\s*(\d+)\s", line.text)
    if not m:
        return None
    n = int(m.group(1))
    if n == expected or all("Bd" in c.font for c in line.chars[:len(m.group(0)) - 1] if c.c.strip()):
        return n
    return None



# --------------------------------------------------------------- paragraphs

def extract(doc):
    """Return (body paragraphs, {note number: [paragraphs]}); a body
    paragraph is a dict of kind and lines, a note paragraph a list of lines."""
    paras, notes = [], {}
    last_note, prev_text = None, None
    for pno in range(FIRST_PAGE, LAST_PAGE + 1):
        lines = page_lines(doc[pno], pno)
        right = max(l.x1 for l in lines if line_kind(l) == "text")
        for l in lines:
            kind = line_kind(l)
            if kind == "folio":
                continue
            if kind == "note":
                n = note_number(l, (last_note or 0) + 1)
                if n is not None:
                    digits = len(re.match(r"\s*\d+", l.text).group(0))
                    l.chars = l.chars[digits:]
                    notes[n] = [[l]]
                    last_note = n
                elif re.match(r"\s{3}", l.text):  # an indented line opens a paragraph
                    notes[last_note].append([l])
                else:  # continues the note, perhaps from the previous page
                    notes[last_note][-1].append(l)
                continue
            cur = paras[-1] if paras else None
            if cur and cur["kind"] == kind and continues(prev_text, l, kind):
                cur["lines"].append(l)
            else:
                paras.append({"kind": kind, "lines": [l]})
            prev_text = l
        if prev_text:
            prev_text.full = prev_text.x1 > right - 4
    return paras, notes


def continues(a, b, kind):
    if getattr(b, "drop_cap", False) or kind == "h4":
        return False
    if a.page == b.page:
        return b.y0 - a.y0 < (25 if kind in ("h2", "h3") else PARA_GAP)
    # page break: continue a paragraph whose last line runs to the margin
    last, first = a.text.rstrip(), b.text.lstrip()[:1]
    if last.endswith((SOFT_HYPHEN, "-")) or first.islower():
        return True
    return getattr(a, "full", False) and last[-1:] not in TERMINAL


def join(lines, vocab):
    """Concatenate line tokens; a soft hyphen at a line end always joins,
    a plain hyphen joins where the word list says it was a break."""
    toks = []
    for line in lines:
        new = tokens_of(line)
        while new and not new[0][0].strip():
            new.pop(0)
        if not new:
            continue
        if toks:
            while not toks[-1][0].strip():
                toks.pop()
            toks[-1][0] = toks[-1][0].rstrip()
            new[0][0] = new[0][0].lstrip()
            left, right = toks[-1][0], new[0][0]
            if left.endswith(SOFT_HYPHEN):
                toks[-1][0] = left[:-1]
            elif toks[-1][3] == "t" and re.search(r"\w-$", left) and re.match(r"\w", right):
                if dehyphenate(left, right, vocab):
                    toks[-1][0] = left[:-1]
            else:
                toks.append([" ", None, None, "t", None])
        toks.extend(new)
    for t in toks:
        t[0] = t[0].replace(SOFT_HYPHEN, "")
    return toks


def fix(md):
    # "ESN" (educationally subnormal) is set in small capitals, lower case
    # in the text layer
    md = re.sub(r"\besn\b", "ESN", md)
    for old, new in MISPRINTS:
        if old in md:
            FIXED[old] += md.count(old)
            md = md.replace(old, new)
    return md


def sentence_case(text, kind):
    """"THE ORIGINS OF ..." -> "The origins of ..."; "A. THE ..." -> "A. The
    ..."; small capitals are lower case in the text layer ("i. women as
    consumers" -> "i. Women as consumers")."""
    if kind != "h4":
        text = text.lower()
    m = re.match(r"(([a-z]+)\. )?(\W*)(\w)", text)
    label = m.group(1) or ""
    if kind == "h3":
        label = label.upper()
    return label + m.group(3) + m.group(4).upper() + text[m.end():]



# --------------------------------------------------------------------- main

def front_matter(doc):
    """The cover: the book's title (21pt), the essay's title and its authors
    (15pt), and the part number, a 100pt "| 2" in the corner."""
    spans = [s for b in doc[0].get_text("dict")["blocks"] for l in b.get("lines", [])
             for s in l["spans"]]
    series = " ".join(s["text"].strip() for s in spans if 20 < s["size"] < 22)
    title, author = [s["text"].strip() for s in spans if 14 < s["size"] < 16][:2]
    part = re.sub(r"\D", "", "".join(s["text"] for s in spans if s["size"] > 60))
    return [f"# {smart_title(title)}",
            "**" + author.replace(" & ", " and ") + "**",
            f"{smart_title(series)} | {part}"]


def convert(pdf_path):
    doc = pymupdf.open(pdf_path)
    paras, notes = extract(doc)
    vocab = build_vocab([l for p in paras for l in p["lines"]] +
                        [l for ps in notes.values() for p in ps for l in p])

    blocks, used = front_matter(doc), []
    after_heading = True
    for i, p in enumerate(paras):
        kind = p["kind"]
        toks = join(p["lines"], vocab)
        used += [int(t[0]) for t in toks if t[3] == "fn"]
        if kind != "text":
            level = {"h2": "##", "h3": "###", "h4": "####"}[kind]
            blocks.append(f"{level} {sentence_case(render(toks, headline=True), kind)}")
            after_heading = True
            continue
        if getattr(p["lines"][0], "drop_cap", False) and not after_heading:
            blocks.append("---")  # asterisks in the 1975 edition
        after_heading = False
        sign = next((j for j, l in enumerate(p["lines"]) if l.text.startswith("Mariarosa")), None)
        if i == len(paras) - 1 and sign is not None:
            # the signature and date that close the essay
            if sign:
                blocks.append(block_escape(fix(render(join(p["lines"][:sign], vocab)))))
            blocks.append("  \n".join(render(join([l], vocab)) for l in p["lines"][sign:]))
            continue
        blocks.append(block_escape(fix(render(toks))))

    for n in sorted(notes):
        body = [fix(render(join(p, vocab))) for p in notes[n]]
        blocks.append(f"[^{n}]: " + "\n\n    ".join(body))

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
