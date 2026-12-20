"""Compare a Markdown text, word by word, with the text layer of a PDF of the book.

For a text converted from a web transcription (marxists.org), to find where
it differs from the printed book without reading every page image.  The
PDF's text layer is usually OCR, so most differences are the scan's
misreadings; the report sorts them so that the likely real ones come first,
and gives each its printed page, so only those pages need looking at.

How it works:
  text         the Markdown is read from --from (a heading, such as
               "# Introduction") on.  Footnote definitions are taken out as a
               second stream; markers, emphasis, links, images and table
               rules are dropped.  The PDF's pages --pages are read line by
               line; running heads (lines within --head points of the top)
               and superscripts (note markers) are dropped, words broken at
               a line end are joined, and letter-spaced words ("m a r k e t")
               are closed up
  words        both sides are cut into words, compared in lower case without
               accents, hyphens or apostrophes, so "socially-necessary",
               "socially-\\nnecessary" and "Marx's"/"Marxs" all match
  chapters     each `#` or `##` heading starts a chapter; its place in the
               PDF is found from its first words, and chapters are compared
               one at a time
  two passes   the body of a chapter is aligned with its pages; the PDF text
               left over (the footnotes, set at the foot of each page) is
               then aligned with the chapter's notes.  What is left after
               both is PDF text the Markdown lacks
  page numbers the printed page is read from the running head, in arabic
               or (front matter) roman numerals; each page takes the
               numbering most pages around it agree on, so a misread head
               is outvoted, and a page without one (a chapter opening) is
               numbered from its neighbours
  sorting      a difference is "likely real" when the PDF's word is a word
               (in the spelling dictionary, or found elsewhere in the
               Markdown) and differs from the Markdown's, or when the
               Markdown has words the PDF lacks; it is "likely OCR" when the
               PDF's word is no word and looks like the Markdown's, or the
               two are the same after undoing common OCR confusions (l/1/I,
               rn/m, 0/o).  Which of two readings the book's own usage
               favours decides between them: "at the same tune" loses to
               "at the same time", found elsewhere in the Markdown.  A third
               group, "word for word", is the OCR group's real words put
               for other real words where the pair occurs only once
               ("clothes" for "clothiers"; "die" for "the" recurs): read
               these too.  "Accents" lists words that match except that
               the PDF has an accented letter the Markdown lacks
               ("Böhm"/"Bohm"); OCR often drops accents, but seldom adds one

Needs PyMuPDF; uses pyspellchecker if installed.  Only words are compared,
not punctuation.

Usage: python scripts/compare_with_pdf.py text.md book.pdf report.md
           [--pages 38-301] [--from "# Introduction"] [--head 20]
"""
import argparse
import difflib
import re
import unicodedata
from collections import Counter

import pymupdf

try:
    from spellchecker import SpellChecker
    SPELL = SpellChecker()
except ImportError:
    SPELL = None


# ------------------------------------------------------------------ words
JOINERS = r"[-‐‑–'’‘`]"


def words(text):
    """The words of a text, with hyphens and apostrophes inside a word
    removed: [(word as written, start offset)]."""
    text = re.sub(rf"(?<=\w){JOINERS}(?=\w)", "\x01", text)
    return [(m.group(0).replace("\x01", ""), m.start())
            for m in re.finditer(r"[\w\x01]+", text)]


def norm(word):
    word = unicodedata.normalize("NFKD", word)
    return "".join(c for c in word if not unicodedata.combining(c)).lower()


OCR_PAIRS = [("rn", "m"), ("vv", "w"), ("cl", "d"), ("li", "h"), ("1", "l"),
             ("!", "l"), ("i", "l"), ("|", "l"), ("0", "o"), ("5", "s"),
             ("8", "s"), ("é", "e")]


def ocr_form(word):
    for a, b in OCR_PAIRS:
        word = word.replace(a, b)
    return word


# --------------------------------------------------------------- markdown
def read_markdown(path, start):
    """Body words and note words of the Markdown, each word with its line
    number; and the chapters: (heading, index of its first body word,
    index of its first note word)."""
    text = open(path, encoding="utf-8").read()
    text = re.sub(r"\A---\n.*?\n---\n", "", text, flags=re.S)
    if start:
        i = text.find("\n" + start)
        text = text[i + 1:] if i >= 0 else text
    body, notes, chapters = [], [], []
    line_no = 0
    in_note = False
    for line in text.split("\n"):
        line_no += 1
        m = re.match(r"(#{1,6}) (.*)", line)
        if m and len(m.group(1)) <= 2:
            chapters.append((m.group(2), len(body), len(notes)))
        if re.match(r"\[\^[^\]]+\]:", line):
            in_note = True
        elif line and not line.startswith("    "):
            in_note = False
        if line.startswith("![") or re.fullmatch(r"\|( ?-+ ?\|)+", line.strip()):
            continue
        clean = re.sub(r"\[\^[^\]]+\]:?", " ", line)
        clean = re.sub(r"!\[[^\]]*\]\([^)]*\)", " ", clean)
        clean = re.sub(r"\[([^\]]*)\]\([^)]*\)", r"\1", clean)
        clean = re.sub(r"<[^>]+>", " ", clean)
        clean = re.sub(r"[*#|\\]", " ", clean)
        target = notes if in_note else body
        target += [(w, line_no) for w, _ in words(clean)]
    return body, notes, chapters


# -------------------------------------------------------------------- pdf
def page_lines(page, head):
    """The page's lines, top to bottom, without its running head and
    superscripts: fragments the OCR split at one height are joined."""
    frags = []
    sizes = Counter()
    for b in page.get_text("dict")["blocks"]:
        for l in b.get("lines", []):
            for s in l["spans"]:
                sizes[round(s["size"], 1)] += len(s["text"])
    size = sizes.most_common(1)[0][0] if sizes else 0
    for b in page.get_text("dict")["blocks"]:
        for l in b.get("lines", []):
            y = l["bbox"][1]
            if y < head:
                continue
            text = "".join(s["text"] if s["size"] >= 0.8 * size else " "
                           for s in l["spans"])
            frags.append((y, l["bbox"][0], text))
    frags.sort()
    lines, cur, cur_y = [], [], None
    for y, x, t in frags:
        if cur_y is None or y - cur_y > 2.5:
            if cur:
                lines.append(" ".join(t for _, t in sorted(cur)))
            cur, cur_y = [], y
        cur.append((x, t))
    if cur:
        lines.append(" ".join(t for _, t in sorted(cur)))
    return lines


ROMAN = {"i": 1, "v": 5, "x": 10, "l": 50, "c": 100}


def from_roman(s):
    values = [ROMAN[c] for c in s.lower()]
    return sum(-v if k + 1 < len(values) and v < values[k + 1] else v
               for k, v in enumerate(values))


def to_roman(n):
    out = ""
    for value, letters in ((100, "c"), (90, "xc"), (50, "l"), (40, "xl"), (10, "x"),
                           (9, "ix"), (5, "v"), (4, "iv"), (1, "i")):
        while n >= value:
            out, n = out + letters, n - value
    return out


def page_number(page):
    """The printed page number in the running head, as (number, roman), or
    None.  Front matter is numbered in roman numerals (xii)."""
    lines = [re.sub(r"(?<=\d) (?=\d)", "", l) for l in page.get_text().split("\n")
             if l.strip()][:3]
    for l in lines:
        if len(l.strip()) > 40:
            continue                           # a line of text, not a head
        for n in re.findall(r"\b\d{1,3}\b", l):
            return int(n), False
        for n in re.findall(r"\b[ivxlc]{2,}\b", l, flags=re.I):
            if to_roman(from_roman(n)) == n.lower():
                return from_roman(n), True
    for l in lines:
        for n in re.findall(r"\b\d{1,3}\b", l):
            return int(n), False
    return None


def read_pdf(path, first, last, head):
    """The PDF's words, each with its printed page number (an int, or a
    string of roman numerals)."""
    doc = pymupdf.open(path)
    numbers = {}
    for i in range(first - 1, last):
        numbers[i] = page_number(doc[i])
    # trust a number only if it agrees with its neighbours' offset
    offsets = {i: (n - i, roman) for i, (n, roman) in
               ((i, v) for i, v in numbers.items() if v is not None)}
    printed = {}
    for i in range(first - 1, last):
        # the offset most pages around it agree on; a tie goes to the page's
        # own reading, then to the later pages' (a chapter opening has none)
        near = Counter(offsets[j] for j in range(max(first - 1, i - 3), min(i + 4, last))
                       if j in offsets)
        later = [offsets[j] for j in range(i, min(i + 4, last)) if j in offsets]
        best = max(near.values()) if near else 0
        tied = [o for o in later if near[o] == best] or [o for o in near if near[o] == best]
        off = tied[0] if tied else None
        if off is None:
            printed[i] = None
        else:
            printed[i] = to_roman(i + off[0]) if off[1] else i + off[0]
    out = []
    for i in range(first - 1, last):
        text = ""
        for line in page_lines(doc[i], head):
            line = re.sub(r"\b(?:[A-Za-z] ){2,}[A-Za-z]\b",
                          lambda m: m.group(0).replace(" ", ""), line.strip())
            line = re.sub(r"(?<=\d) (?=\d)", "", line)
            if text.endswith("-") and line[:1].islower():
                text = text[:-1] + line           # a word broken at the line end
            else:
                text += "\n" + line
        out += [(w, printed[i]) for w, _ in words(text)]
    return out


# ------------------------------------------------------------- comparing
def find_start(pdf_norm, words_norm, after):
    """Where a chapter's first words are in the PDF, from `after` on."""
    for k in range(0, min(40, len(words_norm))):
        shingle = words_norm[k:k + 6]
        if len(shingle) < 6:
            break
        n = len(shingle)
        for i in range(after, len(pdf_norm) - n):
            if pdf_norm[i:i + n] == shingle:
                return max(after, i - k)
    return None


class Language:
    """How often words and pairs of words occur in the Markdown: which of
    two readings the rest of the book supports."""

    def __init__(self, streams):
        self.uni, self.bi = Counter(), Counter()
        for s in streams:
            ws = [norm(w) for w, _ in s]
            self.uni.update(ws)
            self.bi.update(zip(ws, ws[1:]))

    def support(self, left, reading, right, own):
        """Occurrences elsewhere of the pairs the reading makes with its
        neighbours (own: the reading is the Markdown's, so it occurs once
        here; don't count that)."""
        seq = [w for w in [left] + reading + [right] if w is not None]
        pairs = list(zip(seq, seq[1:]))
        return sum(max(0, self.bi[p] - (1 if own else 0)) for p in pairs) / max(1, len(pairs))


def classify(md_words, pdf_words, left, right, known, lang):
    """'real' or 'ocr' for a difference: 'real' when the Markdown may be
    wrong, or the PDF has words the Markdown lacks."""
    a, b = " ".join(md_words), " ".join(pdf_words)
    if ocr_form(a.replace(" ", "")) == ocr_form(b.replace(" ", "")):
        return "ocr"
    if not md_words:                           # words only the PDF has
        if all(len(w) <= 2 or w.isdigit() for w in pdf_words):
            return "ocr"                       # note numbers, specks
        with_pdf = lang.support(left, pdf_words, right, False)
        without = lang.support(left, [], right, True)
        return "real" if with_pdf > without and all(w in known for w in pdf_words) else "ocr"
    if not pdf_words:                          # words only the Markdown has
        return "real"
    md_score = lang.support(left, md_words, right, True)
    pdf_score = lang.support(left, pdf_words, right, False)
    if pdf_score > md_score and all(w in known for w in pdf_words):
        return "real"                          # the book's own usage favours the PDF
    if md_score > pdf_score:
        return "ocr"
    if not all(w in known for w in pdf_words):
        return "ocr"
    if any(lang.uni[w] == 1 for w in md_words) and all(lang.uni[w] > 1 for w in pdf_words):
        return "real"                          # the Markdown's word is found only here
    return "real" if difflib.SequenceMatcher(None, a, b).ratio() < 0.5 else "ocr"


def compare(md, pdf, known, lang, chapter, pass_name, report):
    """Align md and pdf words; record differences; return the pdf words
    no MD word matched."""
    a = [norm(w) for w, _ in md]
    b = [norm(w) for w, _ in pdf]
    sm = difflib.SequenceMatcher(None, a, b, autojunk=False)
    left = []
    for op, i1, i2, j1, j2 in sm.get_opcodes():
        if op == "equal":
            for (mw, line), (pw, page) in zip(md[i1:i2], pdf[j1:j2]):
                if pw != mw and not pw.isascii() and mw.isascii():
                    report.append((chapter, pass_name, "accent", [(mw, line)], [(pw, page)],
                                   [], [], page, line))
            continue
        if pass_name == "body" and op == "insert":
            left += pdf[j1:j2]                 # perhaps footnotes: next pass
            continue
        if pass_name == "body" and op == "replace" and (j2 - j1) > 2 * (i2 - i1) + 4:
            if i2 - i1 == 1 and a[i1] == b[j1] + b[j2 - 1]:
                left += pdf[j1 + 1:j2 - 1]     # "econ-" [footnotes] "omy" across a page
                continue
            left += pdf[j1:j2]                 # a footnote around a change
            md_only = md[i1:i2]
            kind = classify([norm(w) for w, _ in md_only], [], a[i1 - 1] if i1 else None,
                            a[i2] if i2 < len(a) else None, known, lang)
            report.append((chapter, pass_name, kind, md_only, [],
                           md[max(0, i1 - 6):i1], md[i2:i2 + 6], pdf[j1][1], md_only[0][1]))
            continue
        md_part, pdf_part = md[i1:i2], pdf[j1:j2]
        kind = classify([norm(w) for w, _ in md_part], [norm(w) for w, _ in pdf_part],
                        a[i1 - 1] if i1 else None, a[i2] if i2 < len(a) else None, known, lang)
        page = pdf_part[0][1] if pdf_part else (pdf[j1][1] if j1 < len(pdf) else None)
        line = md_part[0][1] if md_part else (md[i1][1] if i1 < len(md) else md[-1][1])
        report.append((chapter, pass_name, kind, md_part, pdf_part,
                       md[max(0, i1 - 6):i1], md[i2:i2 + 6], page, line))
    return left


def main():
    ap = argparse.ArgumentParser(description=__doc__.split("\n")[0])
    ap.add_argument("markdown")
    ap.add_argument("pdf")
    ap.add_argument("report", help="Markdown report to write")
    ap.add_argument("--pages", help="PDF pages of the text, such as 38-301")
    ap.add_argument("--from", dest="start", help='first heading to compare, e.g. "# Introduction"')
    ap.add_argument("--head", type=float, default=20, help="running heads lie above this y")
    args = ap.parse_args()

    body, notes, chapters = read_markdown(args.markdown, args.start)
    doc_len = pymupdf.open(args.pdf).page_count
    first, last = (map(int, args.pages.split("-")) if args.pages else (1, doc_len))
    pdf = read_pdf(args.pdf, first, last, args.head)
    pdf_norm = [norm(w) for w, _ in pdf]
    known = set(norm(w) for w, _ in body + notes)
    if SPELL:
        known |= set(SPELL.known(set(pdf_norm)))
    lang = Language([body, notes])

    starts, after = [], 0
    for heading, bi, ni in chapters:
        nxt = [norm(w) for w, _ in body[bi:bi + 60]]
        s = find_start(pdf_norm, nxt, after)
        if s is None:
            print(f"! could not place: {heading}")
        starts.append(s)
        if s is not None:
            after = s
    report, leftovers = [], []
    for k, (heading, bi, ni) in enumerate(chapters):
        if starts[k] is None:
            continue
        nb = chapters[k + 1][1] if k + 1 < len(chapters) else len(body)
        nn = chapters[k + 1][2] if k + 1 < len(chapters) else len(notes)
        end = next((s for s in starts[k + 1:] if s is not None), len(pdf))
        left = compare(body[bi:nb], pdf[starts[k]:end], known, lang, heading, "body", report)
        rest = compare(notes[ni:nn], left, known, lang, heading, "notes", report)
        if rest:
            leftovers.append((heading, rest))
        print(f"{heading[:60]}: pp. {pdf[starts[k]][1]}-{pdf[end - 1][1]}, "
              f"{nb - bi} body words, {nn - ni} note words")

    def show(ws):
        return " ".join(w for w, _ in ws)

    real = [r for r in report if r[2] == "real"]
    pairs = Counter((norm(show(r[3])), norm(show(r[4]))) for r in report)

    def word_for_word(r):
        """One word put for another, not a misreading the OCR repeats
        ("the"/"die"): 'clothes' for 'clothiers'."""
        md_w, pdf_w = [norm(w) for w, _ in r[3]], [norm(w) for w, _ in r[4]]
        return (md_w and pdf_w and pairs[(" ".join(md_w), " ".join(pdf_w))] == 1
                and all(w in known for w in md_w + pdf_w)
                and ocr_form("".join(md_w)) != ocr_form("".join(pdf_w)))
    maybe = [r for r in report if r[2] == "ocr" and word_for_word(r)]
    ocr = [r for r in report if r[2] == "ocr" and not word_for_word(r)]
    accents = [r for r in report if r[2] == "accent"]
    out = [f"# Comparison of {args.markdown} with {args.pdf}", "",
           f"{len(real)} likely real differences, {len(maybe)} words put for "
           f"other words, {len(accents)} accents the Markdown lacks, "
           f"{len(ocr)} likely OCR misreadings.", ""]
    for title, rows in (("Likely real differences", real),
                        ("Word for word: OCR or a real difference", maybe),
                        ("Accents: the PDF has one, the Markdown not", accents),
                        ("Likely OCR misreadings", ocr)):
        out += [f"## {title}", "", "| Page | Line | Markdown | PDF |", "| --- | --- | --- | --- |"]
        for ch, pas, kind, mdp, pdfp, before, after_, page, line in rows:
            md_cell = f"{show(before)} **[{show(mdp)}]** {show(after_)}".replace("|", "\\|")
            out.append(f"| {page} | {line} | {md_cell} | {show(pdfp) or '(none)'} |".replace("\n", " "))
        out.append("")
    out += ["## PDF text left unmatched", ""]
    for heading, rest in leftovers:
        runs, run = [], []
        for w in rest:
            if run and w[1] != run[-1][1]:
                runs.append(run)
                run = []
            run.append(w)
        runs.append(run)
        for run in runs:
            if len(run) > 0:
                out.append(f"- {heading[:40]} · p. {run[0][1]}: {show(run)[:300]}")
    with open(args.report, "w", encoding="utf-8", newline="\n") as f:
        f.write("\n".join(out) + "\n")
    print(f"{len(real)} likely real, {len(maybe)} word for word, {len(ocr)} likely OCR; "
          f"report in {args.report}")


if __name__ == "__main__":
    main()
