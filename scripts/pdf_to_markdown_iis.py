"""Convert Cornelius Castoriadis's "The Imaginary Institution of Society"
(translated by Kathleen Blamey, Polity Press 1987, reprinted 2005) from PDF
to Markdown. Shared code is in pdf_markdown_common.py. The YAML front matter
is written by markdown_header.py, which keeps the output file's own if it has
some.

The PDF is a scan with an OCR text layer (Acrobat 9 Paper Capture, ClearScan).
Layout facts:
  pages        375 x 598pt; book page p is PDF page p + 6. Body PDF 7-379,
               notes 380-410, index 411-424 (left out: it lists page numbers)
  fonts        ClearScan makes its own fonts, and their nominal sizes don't
               match the print: the roman body is Fd1012367, Fd666690,
               Fd36598 or Fd402415 depending on the page. Italic is Fd1067938
               (Fd1373601 in the notes). The italic font also sets some roman
               digits ("80 years"), so a run of it without letters is roman
  text block   the left edge drifts from page to page with the scan, so
               indents are measured from each page's most common left edge
               and right edge. Running heads end above y 40. Lines of notes
               are set close enough to overlap in height, so two OCR lines
               are one row only if they also sit side by side
  paragraphs   first line indented ~10pt; no extra space between paragraphs,
               except at a break within a section (more than 5pt)
  quotes       smaller type, indented ~11pt on both sides
  lists        "•" at +12, with a hanging indent at +26; or "•" flush left,
               running on unindented to the next item
  OCR          misreads letters ("Ie" for "le", "COllSciollSness"), drops
               accents ("Lukacs"), and reads specks as "·" or "." and some
               line-end hyphens as "·". Corrected in TEXT_FIXES, WORD_FIXES
               and (for italics and line breaks) MD_FIXES; see
               notes/The_Imaginary_Institution_of_Society.md
  headings     a part has a page of its own; a chapter opening has the number
               and title above y 130; a section is a roman numeral and a
               title in capitals, centred; a subsection is a centred italic
               line. All are matched against STRUCTURE (from the Contents)
  notes        endnotes, numbered from 1 in every chapter, under the chapter's
               title in capitals; a note starts with its number outdented
               ~8pt. Notes the author added when Part I was reprinted have
               an asterisk after the number ("47*"). Markers in the text are
               small raised figures, mostly read as
               ordinary digits after the word ("reality2"), so they are found
               by looking for each chapter's notes 1, 2, 3 ... in turn; misread
               ones ("years!" for "years1") are corrected in TEXT_FIXES.
               Labels are "<chapter>-<n>" ("1-12", "preface-1")

Usage: python scripts/pdf_to_markdown_iis.py PDFs/Castoriadis-The_Imaginary_Institution_of_Society.pdf Documents/The_Imaginary_Institution_of_Society.md [paragraphs.txt]

The optional third file gets every paragraph's text as the OCR fixes leave
it, numbered, with its chapter and PDF page: for writing new TEXT_FIXES.
Then split it into chapters with scripts/split_chapters_iis.py.
"""
import re
import sys
from collections import Counter
from difflib import SequenceMatcher

import pymupdf

from markdown_header import relative_source, write_markdown
from pdf_markdown_common import ENGLISH, block_escape, dehyphenate, render

BODY_PAGES = range(7, 380)            # 1-based PDF pages
NOTE_PAGES = range(380, 411)
BLANK_PAGES = {12, 14, 172}
ROMAN_FONTS = {"Fd1012367", "Fd666690", "Fd36598", "Fd402415", "Fd1455689"}
ITALIC_FONTS = {"Fd1067938", "Fd1373601"}
RUNNING_HEAD = 40                     # lines ending above this y are running heads
BOTTOM = 566                          # lines starting below this y are scan noise
QUOTE_MIN = 6                         # indent (pt) of a quote or a paragraph's first line
HANGING_MIN = 18                      # indent of a list item's continuation lines
CENTRED_MIN = 14                      # a heading is indented at least this much on both sides
PARA_GAP = 5                          # extra space (pt) above an unindented paragraph

TITLE_PAGE = """# The Imaginary Institution of Society

**Cornelius Castoriadis**

Translated by Kathleen Blamey

Polity Press"""

# Headings, in order. ("part", numeral, title) is on a page of its own;
# ("chapter", n, title) has its title on an opening page (PDF page given);
# ("section", numeral, title) and ("sub", None, title) are matched in the
# text. Titles are as the Contents gives them (sections are in capitals in
# the text), subsections as the text gives them.
STRUCTURE = [
    ("preface", 7, "Preface"),
    ("part", 13, "I", "Marxism and Revolutionary Theory"),
    ("chapter", 15, 1, "Marxism: A Provisional Assessment"),
    ("section", "i", "The Historical Situation of Marxism and the Notion of Orthodoxy"),
    ("section", "ii", "Marxist Theory of History"),
    ("sub", None, "Economic Determinism and Class Struggle"),
    ("sub", None, "Subject and Object of Historical Knowledge"),
    ("sub", None, "Additional Remarks on the Marxist Theory of History"),
    ("minor", None, "Concerning the evolution of technology and its rhythm"),
    ("minor", None, "Concerning 'progress', Marx and the Greeks"),
    ("minor", None, "Concerning the 'unity of history', socio-centrism and relativism"),
    ("section", "iii", "Marxist Philosophy of History"),
    ("sub", None, "Objectivist Rationalism"),
    ("sub", None, "Determinism"),
    ("sub", None, "The Concatenation of Significations and the 'Cunning of Reason'"),
    ("sub", None, "Dialectic and 'Materialism'"),
    ("section", "iv", "The Two Elements of Marxism and their Historical Fate"),
    ("sub", None, "The Philosophical Foundation of the Decay"),
    ("chapter", 77, 2, "Theory and Revolutionary Project"),
    ("section", "i", "Praxis and Project"),
    ("sub", None, "Knowing and Doing"),
    ("sub", None, "Praxis and Project"),
    ("section", "ii", "Roots of the Revolutionary Project"),
    ("sub", None, "Social Roots of the Revolutionary Project"),
    ("sub", None, "Revolution and Rationalization"),
    ("sub", None, "Revolution and Social Totality"),
    ("sub", None, "The Subjective Roots of the Revolutionary Project"),
    ("sub", None, "The Logic of the Revolutionary Project"),
    ("section", "iii", "Autonomy and Alienation"),
    ("sub", None, "The Sense of Autonomy – The Individual"),
    ("sub", None, "The Social Dimension of Autonomy"),
    ("sub", None, "Instituted Heteronomy: Alienation as a Social Phenomenon"),
    ("sub", None, "'Communism' in its Mythical Sense"),
    ("chapter", 121, 3, "The Institution and the Imaginary: A First Approach"),
    ("section", "i", "The Institution from the Functional-Economic Point of View"),
    ("section", "ii", "The Institution and the Symbolic"),
    ("section", "iii", "The Symbolic and the Imaginary"),
    ("section", "iv", "Alienation and the Imaginary"),
    ("section", "v", "Social Imaginary Significations"),
    ("section", "vi", "The Role of Imaginary Significations"),
    ("section", "vii", "The Imaginary in the Modern World"),
    ("section", "viii", "The Imaginary and the Rational"),
    ("part", 171, "II", "The Social Imaginary and the Institution"),
    ("chapter", 173, 4, "The Social-Historical"),
    ("section", "i", "Possible Types of Traditional Responses"),
    ("section", "ii", "Society and the Schemata of Coexistence"),
    ("section", "iii", "History and the Schemata of Succession"),
    ("section", "iv", "The Philosophical Institution of Time"),
    ("section", "v", "Time and Creation"),
    ("section", "vi", "The Social Institution of Time"),
    ("section", "vii", "Identitary Time and Imaginary Time"),
    ("section", "viii", "Lack of Distinction between the Social and the Historical"),
    ("chapter", 227, 5, "The Social-Historical Institution: Legein and Teukhein"),
    ("section", "i", "Identitary Logic and Sets"),
    ("section", "ii", "The Social Institution of Ensembles"),
    ("section", "iii", "The Leaning of Society on Nature"),
    ("section", "iv", "'Legein' and Language as Code"),
    ("section", "v", "Aspects of 'Legein'"),
    ("section", "vi", "'Legein', Determinacy, Understanding"),
    ("section", "vii", "Aspects of 'Teukhein'"),
    ("section", "viii", "Historicity of Legein and Teukhein"),
    ("chapter", 279, 6, "The Social-Historical Institution: Individuals and Things"),
    ("section", "i", "The Mode of Being of the Unconscious"),
    ("section", "ii", "The Question of the Origin of Representation"),
    ("section", "iii", "Psychical Reality"),
    ("section", "iv", "The Monadic Core of the Primal Subject"),
    ("section", "v", "The Break-Up of the Monad and the Triadic Phase"),
    ("section", "vi", "The Constitution of Reality"),
    ("section", "vii", "Sublimation and the Socialization of the Psyche"),
    ("section", "viii", "The Social-Historical Content of Sublimation"),
    ("section", "ix", "The Individual and Representation in General"),
    ("section", "x", "The Prejudice of Perception and the Privilege of 'Things'"),
    ("section", "xi", "Representation and Thought"),
    ("chapter", 346, 7, "Social Imaginary Significations"),
    ("section", "i", "The Magmas"),
    ("section", "ii", "Significations in Language"),
    ("section", "iii", "Social Imaginary Significations and 'Reality'"),
    ("section", "iv", "Social Imaginary Significations and the Institution of the World"),
    ("section", "v", "The Mode of Being of Social Imaginary Significations"),
    ("section", "vi", "Radical Imaginary, Instituting Society, Instituted Society"),
]

# Corrections to the OCR, as (old, new) pairs applied to each paragraph's
# text (and each note's) before note markers are found. Each must match.
# S(x) is raised ink in the scan where the OCR read x (see mark_raised).
def S(x):
    return f"\ue000{x}\ue001"


TEXT_FIXES = [
    # preface
    ("June 1965." + S("J"), "June 1965.1"),
    # chapter 1
    ("among others. to", "among others.10"),                # "10" read as "to"
    ("view of the past.'" + S("45"), "view of the past.'46"),  # the book prints 45 twice
    ("brought Āp to date", "brought up to date"),
    ("workers' inovement", "workers' movement"),
    ("in Petro grad", "in Petrograd"),
    ("always'granted", "always granted"),
    ("Karl . Liebknecht", "Karl Liebknecht"),
    ("\u038bn other words", "In other words"),
    ("raison d' etre", "raison d'être"),
    ("Socialisme au Barbarie", "Socialisme ou Barbarie"),
    ("Le Movement revolutionaire sous Ie capitaIisme modeme',",
     "Le Movement révolutionaire sous le capitalisme moderne',"),
    ("Le Movement revolutionnaire sous Ie capitalisme moderne. in",
     "Le Movement révolutionnaire sous le capitalisme moderne', in"),
    (re.compile(r"(?<=Socialisme )011(?= Barbarie)"), "ou"),
    ("System/ragment, IS00", "Systemfragment, 1800"),
    ("Phenomenology 0/ Mind ( IS06-7", "Phenomenology of Mind (1806-7"),
    ("nall/ral history . . ..", "natural history . . .'"),
    ("1996!j '[", "1996!]'["),
    ("Les Conseils ouvriers de la revolution", "Les Conseils ouvriers de la révolution"),
    ("Recommencer la revolution", "Recommencer la révolution"),
    ("L' Experience dll mOllvement", "L'Expérience du mouvement"),
    ("Le Role de \\'ideologie bolchevique", "Le Rôle de l'idéologie bolchévique"),
    ("Proletariat et organisation", "Prolétariat et organisation"),
    ("a une theorie de I'iime que I'on a pu presenter",
     "à une théorie de l'âme que l'on a pu présenter"),
    # chapter 2
    ("sed imen ted", "sedimented"),
    ("subject of . _ .,", "subject of . . .,"),
    ("soil Ich werden", "soll Ich werden"),
    ("soli lch werden", "soll Ich werden"),
    ("'La au fut ̩ a, il me faut advenir'", "'Là où fut ça, il me faut advenir'"),
    # chapter 2
    ("cause to effectY", "cause to effect.11"),
    ("two examples. is", "two examples.15"),
    # chapter 3
    ("mere decoration." + S("s"), "mere decoration.8"),
    ("except un serious people", "except unserious people"),
    ("its cultie (in", "its cultic (in"),
    ("once again faceto-face", "once again face-to-face"),
    ("effect on the lafter", "effect on the latter"),
    ("the K wakiutl", "the Kwakiutl"),
    ("and even selec- . ted", "and even selected"),
    ("which it is itself a parCo", "which it is itself a part'."),
    ("Z. Grilickes", "Z. Griliches"),
    ("'fetishism of commodities'.J", "'fetishism of commodities'.]"),
    ("'tamed and dominated'.J", "'tamed and dominated'.]"),
    ("pp. 15&-60", "pp. 158-60"),
    ("Semillaire 195&-7", "Séminaire 1956-7"),
    ("from 165Q to", "from 1650 to"),
    ("Lévi-Strauss's phrase (Ed.]", "Lévi-Strauss's phrase [Ed.]"),
    ("Levi-Strauss's phrase (Ed.]", "Levi-Strauss's phrase [Ed.]"),
    ("as far ' as this is possible", "as far as this is possible"),
    ("Bedminster, 1968) pp. &-7", "Bedminster, 1968) pp. 6-7"),
    # chapter 5
    ("cyc-Iical.l", "cyclical.1"),
    ("also be a code. II", "also be a code.11"),
    # chapter 6
    ("this term." + S("I") + ">", "this term.6"),
    ("Pontalis note," + S("J(J"), "Pontalis note,10"),
    ("when Freud spoke" + S("D"), "when Freud spoke13"),
    ("Urphantasien" + S("lf,"), "Urphantasien,16"),
    ("cathexis. '2" + S("()"), "cathexis.'20"),
    ("with an affect.'16", "with an affect.'26"),
    ("has to exist. 2X", "has to exist.28"),
    ("very same problem.2" + S("l") + "J", "very same problem.29"),
    ("particular place'," + S(")O"), "particular place',30"),
    ("in Freud" + S(":") + "!" + S("I"), "in Freud31"),
    ("a sick animal." + S("JJ"), "a sick animal.33"),
    ("individual will be'" + S(":'!5"), "individual will be.35"),
    ("outside\".'" + S("3f") + ">", "outside\".'36"),
    ("attempted here." + S(":n"), "attempted here.37"),
    ("as desiring." + S("3!") + "!", "as desiring.38"),
    ("by the other." + S(":1") + "9", "by the other.39"),
    ("community of man." + S("41") + ">", "community of man.46"),
    ("satisfaction.4H", "satisfaction.48"),
    ("more than this. nO", "more than this.60"),
    # chapter 7
    ("perspective." + S("(") + ",", "perspective.6"),
    ("tatum pro parteF", "totum pro parte]7"),
    ("emphatically states." + S("1") + "I", "emphatically states.8"),
    ("other is same." + S("\\") + "!", "other is same.9"),
    ("gos),1(J", "gos)'10"),
    ("tautology Y Sophistic", "tautology.12 Sophistic"),
]

# Corrections to single lines, by PDF page, applied before paragraphs are
# formed: for misreadings that change the layout.
LINE_FIXES = {
    86: [("CD during", "• during")],
}

# Whole words the OCR misreads, wherever they occur. Accents the scan prints
# but the OCR dropped are restored here too ("Lukacs", "Societe").
WORD_FIXES = {
    # letters misread
    "actuaIly": "actually", "alI": "all", "Aiso": "Also", "ans'iVer": "answer",
    "becomΐ": "become", "bΌth": "both", "imΚginary": "imaginary",
    "theoreticΏl": "theoretical", "thΎ": "the", "btlt": "but", "c1ear": "clear",
    "c1ouds": "clouds", "caIling": "calling", "co1\\ective": "collective",
    "a1\\": "all", "determin:ng": "determining", "determipations": "determinations",
    'developme"nt': "development", "diVinity": "divinity", "eacn": "each",
    "eyery": "every", "factq,r": "factor", "fun<;:tionality": "functionality",
    "giye": "give", "grouP": "group", "gUilty": "guilty", "histo'rical": "historical",
    "historkal": "historical", "i,e": "i.e", "Ijfe": "life",
    "industrializaāion": "industrialization", "Jd": "Id", "KorniIov": "Kornilov",
    "lelling": "telling", "nbt": "not", "o,pens": "opens", "ohhe": "of the",
    "oniy": "only", "oppose.d": "opposed", "prindple": "principle",
    "proletar;an": "proletarian", "Qf": "of", "qn": "on", "Qrganization": "organization",
    "{)rganized": "organized", "qut": "but", "recaIJed": "recalled",
    "reSUlting": "resulting", "s'ignified": "signified", "saPle": "same",
    "simpie": "simple", "sllch": "such", "sOlT!eone": "someone", "stilI": "still",
    "thf4": "the", "tHis": "this", "tne": "the", "toO": "too", "tQtemism": "totemism",
    "trllth": "truth", "Tt": "It", "v.iew": "view", "wiII": "will", "wili": "will",
    "aI.": "al.", "lOO": "100", "allpowerfuJ": "all-powerful", "an.d": "and",
    "autonofnization": "autonomization", "ifby": "if by", "Humanity'S": "Humanity's",
    "¥ariations": "variations", "consciousnes\u0328": "consciousness",
    # titles and names in references
    "COllSciollSness": "Consciousness", "Consciollsness": "Consciousness",
    "Contriblllion": "Contribution", "Cornelills": "Cornelius", "Critiqlle": "Critique",
    "CTitique": "Critique", "Labyrintlz": "Labyrinth", "Capiralisme": "Capitalisme", "modeme": "moderne",
    "mouvemenl": "mouvement", "struclUralisme": "structuralisme",
    "10118": "10/18", "TI!volutian": "révolution", "revollllion": "révolution", "evollllion": "évolution",
    "rhistoire": "l'histoire", "I'histoire": "l'histoire", "I'automation": "l'automation",
    "I'inconscien!": "l'inconscient", "I'Inconscient": "l'Inconscient",
    "I'indicible": "l'indicible", "Ie": "le", "so us": "sous",
    "EcrilS": "Écrits", "Ecrits": "Écrits", "Fran<;ois": "François", "Franc;ois": "François",
    "Geschiclztsauffassung": "Geschichtsauffassung",
    "materialistisclzen": "materialistischen", "naclz": "nach", "lch": "Ich",
    "filr": "für", "ienaer": "Jenaer", "Auft": "Aufl",
    "Allgemeingiiltigkeit": "Allgemeingültigkeit", "Aufsiitze": "Aufsätze",
    "Versohnung": "Versöhnung", "Romische": "Römische", "Giischenverlag": "Göschenverlag",
    "Tiibingen": "Tübingen", "Dahring": "Dühring", "Godel": "Gödel",
    "Lukacs": "Lukács", "Dumezil": "Dumézil", "Levi-Strauss": "Lévi-Strauss",
    "Societe": "Société", "revolutionnaire": "révolutionnaire",
    "revolutionaire": "révolutionaire", "L'Experience": "L'Expérience",
    "L'experience": "L'expérience", "Greves": "Grèves", "ouvriere": "ouvrière",
    "americaine": "américaine", "generale": "générale",
    "Pleiade": "Pléiade", "d'etre": "d'être", "Epilegomenes": "Épilégomènes",
    "agrege": "agrégé", "morcele": "morcelé",
}

# Corrections to the finished Markdown, for what the fixes above can't do:
# italics the OCR set on the wrong letters, and line breaks.
MD_FIXES = [
    ("A*nt*i-*Dühring*", "*Anti-Dühring*"),
    ("(*Wo Es war, soll Ich werden).[^2-29] Ego* is", "(*Wo Es war, soll Ich werden*).[^2-29] *Ego* is"),
    ("(*Systemfragment, 1800*)", "(*Systemfragment*, 1800)"),
    ("II', S. *ou* 8., no. 17", "II', *S. ou B.*, no. 17"),
    ("*The Phenomenology of Mind (1806–7*)", "*The Phenomenology of Mind* (1806–7)"),
    ("> *Wenn Adam grub und Eva spann Wo war denn da der Edelmann*? (When Adam toiled and Eve spun"
     " Who was then the gentleman?) sang the German peasants in the sixteenth century, as they"
     " burned the\n\nnobles' castles.",
     "> *Wenn Adam grub und Eva spann*<br>\n> *Wo war denn da der Edelmann*?<br>\n"
     "> (When Adam toiled and Eve spun<br>\n> Who was then the gentleman?)\n\n"
     "sang the German peasants in the sixteenth century, as they burned the nobles' castles."),
]

# Misprints in the printed book, corrected at ledpup's request (the fixes above
# correct the OCR; these correct the book). Applied after the OCR fixes, to
# each paragraph and note; each must match. The printed readings are listed in
# notes/The_Imaginary_Institution_of_Society.md.
MISPRINTS = [
    ("communtiy", "community"),                    # p. 151
    ("entitites", "entities"),                     # p. 55
    ("estabish", "establish"),                     # p. 44
    ("millenia", "millennia"),                     # p. 10
    ("narcisissism", "narcissism"),                # p. 106
    ("necesary", "necessary"),                     # p. 128
    ("queston", "question"),                       # p. 144
    ("itelf", "itself"),                           # p. 148
    ("onself", "oneself"),                         # p. 55
    ("arrrogant", "arrogant"),                     # p. 15
    ("posisble", "possible"),                      # note 6-52, p. 391
    ("indispensible", "indispensable"),            # pp. 128, 161
    ("insistance", "insistence"),                  # p. 136
    ("their activites as", "their activities as"),  # p. 58
    ("notably Reisman and", "notably Riesman and"),  # p. 158; "Riesman's" elsewhere
    ("Thus Malinowsky says", "Thus Malinowski says"),  # note 3-4; "Malinowski" elsewhere
    ("Vorsocratiker", "Vorsokratiker"),            # note 3-36: Diels and Kranz's title
    ("S. W. Ryzanskaya", "S. W. Ryazanskaya"),     # note 1-50: Marx's translator
    ("Le Movement", "Le Mouvement"),               # notes 1-13, 1-15
    ("révolutionaire", "révolutionnaire"),         # note 1-13
    ("(10/18, 1974;, p. 385ff.", "(10/18, 1974), p. 385ff."),  # note 1-56
    # p. 79: the sentence is printed twice in a row
    ("what remains? Once the guarantee of 'objective processes' has been eliminated, what remains?",
     "what remains?"),
]


# ---------------------------------------------------------------- extraction

class Line:
    def __init__(self, chars, page):
        self.chars = chars                      # [(char, italic, font, x0, x1)]
        self.page = page
        self.text = "".join(c[0] for c in chars)

    def place(self, x0, y0, x1, y1):
        self.x0, self.y0, self.x1, self.y1 = x0, y0, x1, y1
        return self


def page_lines(page, pno, superscripts=False):
    """Visual lines of a page, spans on the same baseline merged, in reading
    order. With superscripts, raised ink in the scan is marked in the text
    (see mark_raised)."""
    rows = []   # [x0, y0, x1, y1, [spans]]
    for b in page.get_text("rawdict")["blocks"]:
        for l in b.get("lines", []):
            spans = [s for s in l["spans"] if "".join(ch["c"] for ch in s["chars"]).strip()]
            if not spans:
                continue
            x0 = min(s["bbox"][0] for s in spans)
            x1 = max(s["bbox"][2] for s in spans)
            y0, y1 = l["bbox"][1], l["bbox"][3]
            for r in rows:
                # same row: overlapping in height, side by side in width
                # (two full lines set close can overlap in height too)
                if (min(r[3], y1) - max(r[1], y0) > 0.5 * min(r[3] - r[1], y1 - y0)
                        and min(r[2], x1) - max(r[0], x0) < 3):
                    r[0], r[1], r[2], r[3] = min(r[0], x0), min(r[1], y0), max(r[2], x1), max(r[3], y1)
                    r[4].extend(spans)
                    break
            else:
                rows.append([x0, y0, x1, y1, list(spans)])
    pix = page.get_pixmap(dpi=SCAN_DPI, colorspace=pymupdf.csGRAY) if superscripts else None
    out = []
    for x0, y0, x1, y1, spans in sorted(rows, key=lambda r: r[1]):
        chars = []   # (char, italic, font, x0, x1)
        for s in sorted(spans, key=lambda s: s["bbox"][0]):
            text = "".join(ch["c"] for ch in s["chars"])
            italic = s["font"] in ITALIC_FONTS and any(c.isalpha() for c in text)
            small = s["font"] not in ROMAN_FONTS | ITALIC_FONTS
            cs = [(ch["c"], italic, s["font"], ch["bbox"][0], ch["bbox"][2]) for ch in s["chars"]]
            if small and re.fullmatch(r"\s*[.,;:']?\d{1,2}\*?\s*", text):
                # a note marker in a font of its own: close it up to the word
                while chars and chars[-1][0] == " ":
                    chars.pop()
                cs = [c for c in cs if c[0].strip()] + [(" ",) + cs[-1][1:]]
            if chars and chars[-1][0] != " " and cs[0][0] != " " and s["bbox"][0] - chars[-1][4] > 1.5:
                chars.append((" ", False, s["font"], chars[-1][4], s["bbox"][0]))
            chars.extend(cs)
        for old, new in LINE_FIXES.get(pno, []):
            text = "".join(c[0] for c in chars)
            if old in text:
                k = text.index(old)
                chars[k:k + len(old)] = [(c,) + chars[k][1:] for c in new]
                FIXED[(pno, old)] += 1
        line = Line(chars, pno).place(x0, y0, x1, y1)
        if y1 < RUNNING_HEAD or y0 > BOTTOM or not re.search(r"[A-Za-z0-9]", line.text):
            continue
        if pix is not None:
            line = mark_raised(line, raised_ink(pix, line))
        out.append(line)
    # the page's text block: its most common left and right edges
    lefts = Counter(round(l.x0) for l in out if len(l.text) > 30)
    rights = Counter(round(l.x1) for l in out if len(l.text) > 30)
    left = max(lefts, key=lambda x: sum(n for k, n in lefts.items() if abs(k - x) <= 1)) if lefts else 0
    right = max(rights, key=lambda x: sum(n for k, n in rights.items() if abs(k - x) <= 1)) if rights else 0
    for l in out:
        l.off, l.roff = l.x0 - left, right - l.x1
    return out


# ------------------------------------------------------------- superscripts
# The OCR reads note markers as ordinary characters, often the wrong ones
# ("years!" for "years¹"), or drops them. But the scan is the page image, so
# a marker can be seen there: ink that stands above the baseline on its own.

SCAN_DPI = 200
SUP_OPEN, SUP_CLOSE = "", ""   # wrap what the OCR read for raised ink
# what the OCR reads for a raised digit, besides digits: "years!" (1), "2S" (25)
AS_DIGIT = str.maketrans("OoDlIJj!iZzSsBg", "000111111225589")
DIGIT_LOOKALIKES = "OoDlIJjiZzSsBg"
DARK = bytes(48 if i >= 140 else 49 for i in range(256))   # pixel -> "1" if dark


def raised_ink(pix, line):
    """x ranges (points) of the superscripts in a line: connected blobs of ink
    that stay in the upper half of the x-height, as tall as a digit."""
    zoom = SCAN_DPI / 72
    w, h, px = pix.width, pix.height, pix.samples
    y0, y1 = int(line.y0 * zoom), min(int(line.y1 * zoom) + 1, h)
    x0, x1 = max(int(line.x0 * zoom) - 4, 0), min(int(line.x1 * zoom) + 12, w)
    rows = [int(px[y * w + x0: y * w + x1].translate(DARK)[::-1] or b"0", 2) for y in range(y0, y1)]
    counts = [r.bit_count() for r in rows]
    if not counts or max(counts) == 0:
        return []
    zone = [i for i, n in enumerate(counts) if n >= 0.35 * max(counts)]
    top, base = zone[0], zone[-1]                  # the x-height
    xh = base - top
    if xh < 4:
        return []
    cut = top + xh // 2
    upper = lower = 0
    for r in rows[:cut]:
        upper |= r
    for r in rows[cut:]:
        lower |= r
    seeds, seen, found = upper & ~lower, set(), []
    for yy in range(cut):
        r = rows[yy] & seeds
        while r:
            bit = r & -r
            r ^= bit
            start = (x0 + bit.bit_length() - 1, y0 + yy)
            if start in seen:
                continue
            seen.add(start)
            stack, blob, ok = [start], [], True
            while stack and ok:
                x, y = stack.pop()
                blob.append((x, y))
                ok = y < y0 + cut and len(blob) < 1500
                for q in ((x + dx, y + dy) for dx in (-1, 0, 1) for dy in (-1, 0, 1)):
                    if q not in seen and 0 <= q[0] < w and y0 - 6 <= q[1] < y1 and px[q[1] * w + q[0]] < 140:
                        seen.add(q)
                        stack.append(q)
            if not ok:
                continue
            ys = [y for _, y in blob]
            height = (max(ys) - min(ys) + 1) / xh
            bottom = (max(ys) - y0 - top) / xh     # 0 = the top of the x-height
            if height >= 0.72 and bottom >= 0.1:
                xs = [x for x, _ in blob]
                found.append((min(xs) / zoom, (max(xs) + 1) / zoom))
    # digits of one number sit close together
    found.sort()
    merged = []
    for a, b in found:
        if merged and a - merged[-1][1] < 2:
            merged[-1][1] = max(merged[-1][1], b)
        else:
            merged.append([a, b])
    return merged


def mark_raised(line, ranges):
    """Wrap the characters the OCR read over each range in SUP_OPEN and
    SUP_CLOSE (an empty pair if it read nothing there), closed up to the
    word before."""
    chars = list(line.chars)
    for a, b in reversed(ranges):
        over = [i for i, c in enumerate(chars) if c[0].strip() and c[0] not in (SUP_OPEN, SUP_CLOSE)
                and min(b, c[4]) - max(a, c[3]) > 0.4 * min(b - a, c[4] - c[3])]
        if any(chars[i][0].isupper() and chars[i][0] not in DIGIT_LOOKALIKES for i in over):
            continue   # part of a letter (the upper strokes of an H, N or W can break off)
        idx = [i for i in over if a - 0.5 <= (chars[i][3] + chars[i][4]) / 2 <= b + 0.5]
        if idx:
            i, j = idx[0], idx[-1] + 1
        else:
            i = j = next((k for k, c in enumerate(chars) if c[3] >= a), len(chars))
        k = i
        while k > 0 and chars[k - 1][0] == " ":
            k -= 1
        style = chars[i - 1][1:] if i else (False, "", a, a)
        chars[k:j] = [(SUP_OPEN,) + style] + chars[i:j] + [(SUP_CLOSE,) + style]
    return Line(chars, line.page).place(line.x0, line.y0, line.x1, line.y1)


# ------------------------------------------------------------------ headings

def norm(s):
    s = s.lower().replace("betweeen", "between")
    s = re.sub(r"^\W*(?:[ivx]+|[0-9]+)\b", "", s.strip())       # a leading numeral
    return re.sub(r"[^a-z]", "", s)


def similarity(text, title):
    a, b = norm(text), norm(title)
    return SequenceMatcher(None, a, b).ratio() if a else 0


def matches(text, title):
    return similarity(text, title) >= 0.85


def capitals(text):
    letters = [c for c in text if c.isalpha()]
    return len(letters) > 3 and sum(c.isupper() for c in letters) > 0.75 * len(letters)


def heading_md(entry):
    kind = entry[0]
    if kind == "preface":
        return "# Preface"
    if kind == "part":
        return f"# Part {entry[2]}: {entry[3]}"
    if kind == "chapter":
        return f"## {entry[2]}. {entry[3]}"
    if kind == "section":
        return f"### {entry[1]}. {entry[2]}"
    if kind == "sub":
        return f"#### {entry[2]}"
    return f"##### {entry[2]}"


# ------------------------------------------------------------------- blocks
# A block is [kind, lines]: kind "h" (heading markdown in lines[0]),
# "p" paragraph, "q" quoted paragraph, "li" list item, plus "notes" (the
# chapter whose notes go here).

def body_blocks(doc):
    blocks, pending = [], list(STRUCTURE)
    chapter_pages = {e[1]: e for e in STRUCTURE if e[0] in ("preface", "part", "chapter")}
    key = None
    for pno in BODY_PAGES:
        if pno in BLANK_PAGES:
            continue
        lines = page_lines(doc[pno - 1], pno, superscripts=True)
        if pno in chapter_pages:
            entry = chapter_pages[pno]
            if entry is not pending[0]:
                sys.exit(f"page {pno}: expected {pending[0]}")
            pending.pop(0)
            if entry[0] != "part":   # notes of the previous chapter go before the next one
                if key is not None:
                    blocks.append(["notes", [key]])
                key = "preface" if entry[0] == "preface" else entry[2]
            else:
                blocks.append(["notes", [key]])
                key = None
            blocks.append(["h", [heading_md(entry)]])
            if entry[0] == "part":
                continue
            lines = [l for l in lines if l.y0 > 130]
        i = 0
        while i < len(lines):
            l = lines[i]
            # a heading: one to three centred lines matching the next expected one
            cur = blocks[-1][0] if blocks else None
            if pending and pending[0][0] in ("section", "sub", "minor") and \
                    (l.off >= CENTRED_MIN and l.roff >= CENTRED_MIN or capitals(l.text)
                     or pending[0][0] == "minor" and all(c[1] for c in l.chars if c[0].isalpha())):
                score, k = max((similarity(" ".join(x.text for x in lines[i:i + k]), pending[0][2]), k)
                               for k in (1, 2, 3))
                if score >= 0.85:
                    # a note marker after the title stays with the heading
                    text = "".join(x.text for x in lines[i:i + k]).rstrip()
                    m = re.search(f"(?:\\d+|{SUP_OPEN}[^{SUP_CLOSE}]*{SUP_CLOSE}\\d?)$", text)
                    blocks.append(["h", [heading_md(pending.pop(0)), m.group(0) if m else ""]])
                    i += k
                    continue
                if l.off >= CENTRED_MIN + 6 and l.roff >= CENTRED_MIN + 6 and cur != "li":
                    print(f"page {pno}: centred line not matched to {pending[0][2]!r}: {l.text!r}")
            nxt = lines[i + 1] if i + 1 < len(lines) else None
            indented = l.off >= QUOTE_MIN
            quote_like = lambda x: x is not None and x.off >= QUOTE_MIN and x.roff >= QUOTE_MIN \
                and not x.text.lstrip().startswith("•")
            if l.text.lstrip().startswith("•"):
                blocks.append(["li", [l]])
            elif cur == "li" and l.off >= HANGING_MIN:
                blocks[-1][1].append(l)
            elif (cur == "li" and blocks[-1][1][0].off < QUOTE_MIN and not indented
                  and not (i and l.y0 - lines[i - 1].y1 > PARA_GAP)):
                blocks[-1][1].append(l)   # a flush "•" item runs on, unindented, to the next one
            elif quote_like(l) and (cur == "q" or quote_like(nxt)):
                if cur == "q" and l.off < HANGING_MIN:
                    blocks[-1][1].append(l)
                else:
                    blocks.append(["q", [l]])
            elif indented:
                blocks.append(["p", [l]])
            elif i and l.y0 - lines[i - 1].y1 > PARA_GAP:   # space between paragraphs
                blocks.append(["p", [l]])
            elif cur == "p" or (cur == "q" and i == 0):
                blocks[-1][1].append(l)
            else:
                blocks.append(["p", [l]])
            i += 1
    blocks.append(["notes", [key]])
    for e in pending:
        print(f"warning: heading never found: {e}")
    return blocks


# --------------------------------------------------------------------- notes

# a note's number, as read: "12", "1 1", "I3", "JO", "S" (5), "n" (72); an
# asterisk after it is often read as a quotation mark
NOTE_NUMBER = re.compile(r"^\s*-?([0-9IlJOSn]{1,2}(?: [0-9Il](?=\s))?)([*\"'·]*)\s+")


def note_blocks(doc):
    """{chapter key: {n: (starred, [lines])}} from the notes pages."""
    keys = iter(["preface", 1, 2, 3, 4, 5, 6, 7])
    titles = {"preface": "Preface"} | {e[2]: e[3] for e in STRUCTURE if e[0] == "chapter"}
    notes, key, current, heading = {}, None, None, None
    for pno in NOTE_PAGES:
        lines = page_lines(doc[pno - 1], pno)
        if pno == NOTE_PAGES[0]:
            lines = [l for l in lines if l.y0 > 120]
        for l in lines:
            if l.off >= -2 and capitals(l.text) and re.search(r"[A-Z]{4}", l.text):
                # a chapter's title in capitals, on one line or two
                heading = l.text if heading is None else heading + " " + l.text
                continue
            if heading is not None:
                key = next(keys)
                if not matches(heading, titles[key]):
                    print(f"notes page {pno}: heading {heading!r} is not {titles[key]!r}")
                notes[key], current, heading = {}, None, None
            # only a note's first line is outdented; its number is often misread
            m = NOTE_NUMBER.match(l.text)
            outdented = m and l.off <= -5
            if current is None or outdented:
                n = len(notes[key]) + 1
                starred = False
                if outdented:
                    read = m.group(1).replace(" ", "")
                    if read.isdigit() and read != str(n):
                        print(f"notes page {pno}: note {key}-{n} is numbered {m.group(1)!r}: {l.text[:50]!r}")
                    starred = bool(m.group(2))
                    l = strip_chars(l, m.end())
                current = [starred, [l]]
                notes[key][n] = current
            else:
                current[1].append(l)
    return notes


def strip_chars(line, n):
    return Line(line.chars[n:], line.page).place(line.x0, line.y0, line.x1, line.y1)


# ---------------------------------------------------------------------- text

def join(lines):
    """[(char, italic)] of lines joined into one paragraph, with words broken
    across lines rejoined."""
    out = []
    for line in lines:
        chars = [(c[0], c[1]) for c in line.chars]
        while chars and chars[0][0].isspace():
            chars.pop(0)
        while chars and chars[-1][0].isspace():
            chars.pop()
        if not chars:
            continue
        if out:
            if out[-1][0] == "·":
                # a speck, or a hyphen the OCR read as one ("situ·|ations")
                out.pop()
                a = re.search(r"[A-Za-z]+$", "".join(c for c, _ in out[-30:]))
                b = re.match(r"[a-z]+", "".join(c for c, _ in chars[:30]))
                if a and b and (VOCAB[(a.group(0) + b.group(0)).lower()]
                                or ENGLISH.known([(a.group(0) + b.group(0)).lower()])):
                    out.append(("-", out[-1][1]))
            left = "".join(c for c, _ in out[-30:])
            right = "".join(c for c, _ in chars[:30])
            if left.endswith("\xad"):
                out.pop()
                if not dehyphenate(left[:-1] + "-", right, VOCAB):
                    out.append(("-", out[-1][1]))
            elif re.search(r"\w-$", left) and re.match(r"\w", right):
                if dehyphenate(left, right, VOCAB):
                    out.pop()
            else:
                out.append((" ", False))
        out.extend(chars)
    return [(c, it) for c, it in out if c != "\xad"]


def replace(chars, old, new, count=0):
    """Replace text in [(char, italic)], new characters taking the style of
    the old ones at the same place. Returns (chars, number replaced)."""
    text = "".join(c for c, _ in chars)
    n, pos, out = 0, 0, []
    for m in re.finditer(re.escape(old) if isinstance(old, str) else old, text):
        out.extend(chars[pos:m.start()])
        rep = m.expand(new) if not isinstance(old, str) else new
        styles = [it for _, it in chars[m.start():m.end()]] or [False]
        out.extend((c, styles[min(i, len(styles) - 1)]) for i, c in enumerate(rep))
        pos = m.end()
        n += 1
        if count and n == count:
            break
    out.extend(chars[pos:])
    return out, n


FIXED = Counter()


def clean(chars):
    chars, _ = replace(chars, re.compile(r"\s*·\s*(?=\w)"), " ")           # scan specks
    chars, _ = replace(chars, re.compile(r"(?<=\w)·"), "")
    chars, _ = replace(chars, re.compile(r"  +"), " ")
    for old, new in TEXT_FIXES:
        chars, n = replace(chars, old, new)
        FIXED[old] += n
    for old, new in WORD_FIXES.items():
        chars, n = replace(chars, re.compile(rf"(?<!\w){re.escape(old)}(?!\w)"), new)
        FIXED[("word", old)] += n
    for old, new in MISPRINTS:
        chars, n = replace(chars, old, new)
        FIXED[("misprint", old)] += n
    chars, _ = replace(chars, re.compile(r"(?<=\S) - (?=\S)"), " – ")     # spaced dash
    chars, _ = replace(chars, re.compile(r"(?<=\d)-(?=\d)"), "–")         # ranges: 158–60
    chars, _ = replace(chars, re.compile(r"(?<=\S) ,(?=[\s\d\ue000]|$)"), ",")  # "Marx' , bury"
    chars, _ = replace(chars, re.compile(r"(?<=\w) \. ?(?=[a-z])"), " ")      # speck: "of .a social"
    chars, _ = replace(chars, re.compile(r"(?<=[\w)]) \.(?= [A-Z]|$)"), ".")  # "nowhere . But"
    chars, _ = replace(chars, re.compile(r"  +"), " ")
    return chars


MARKER = re.compile(r"(?<=[A-Za-z.,;:'\")\]?!])(\d{1,2})\*?(?=[\s.,;:)\]'\"?!]|$)")
# raised ink in the scan, with what the OCR read there ("!", "s", "12")
# (the digits of one number may be seen apart, and a digit just before or
# after may not be raised enough to be seen)
RAISED = re.compile(f"(?<!\\d)(\\d?)((?:{SUP_OPEN}[^{SUP_CLOSE}]*{SUP_CLOSE})+)(\\d?)\\*?")
# a marker the OCR set apart from its word: "structure. 13 Briefly"
SPACED_MARKER = re.compile(r"(?<=[A-Za-z][.,;:'\")?!]) (\d{1,2})\*?(?= [A-Z(]|$)")


def find_markers(paras, notes):
    """{paragraph index: [(start, end, label)]}. paras is [(chapter key,
    text)]. In each chapter the markers are the longest run of candidates
    whose numbers rise, among the numbers of its notes."""
    cands, loose, unread = {}, {}, {}
    for i, (key, text) in enumerate(paras):
        if key not in notes:
            continue
        for pattern, found in ((MARKER, cands), (SPACED_MARKER, loose)):
            for m in pattern.finditer(text):
                if int(m.group(1)) in notes[key]:
                    found.setdefault(key, []).append((i, m.start(), m.end(), int(m.group(1))))
        for m in RAISED.finditer(text):
            read = "".join(m.groups()).translate(AS_DIGIT).replace(SUP_OPEN, "").replace(SUP_CLOSE, "")
            if read.isdigit() and int(read) in notes[key]:
                cands.setdefault(key, []).append((i, m.start(), m.end(), int(read)))
            else:
                unread.setdefault(key, []).append((i, m.start(), m.end(), None))
    for key in cands:
        cands[key].sort()
    cuts = {}
    for key, cs in cands.items():
        best = []   # best[j]: longest rising run ending with cs[j]
        for j, c in enumerate(cs):
            prev = [best[k] for k in range(j) if cs[k][3] < c[3]]
            best.append(max(prev, key=len, default=[]) + [j])
        run = max(best, key=len, default=[])
        chosen = [cs[j] for j in run]
        # a number after a space fills a gap if it is the one missing there
        for c in loose.get(key, []):
            before = [x for x in chosen if x[:2] < c[:2]]
            after = [x for x in chosen if x[:2] > c[:2]]
            if (before[-1][3] if before else 0) < c[3] < (after[0][3] if after else 10 ** 6):
                chosen = before + [c] + after
        # raised ink the OCR misread fills a gap if there are as many as notes missing
        edges = [(-1, -1, -1, 0)] + chosen + [(10 ** 9, 0, 0, max(notes[key]) + 1)]
        filled = []
        for a, b in zip(edges, edges[1:]):
            missing = list(range(a[3] + 1, b[3]))
            here = [u for u in unread.get(key, []) if a[:2] < u[:2] < b[:2]]
            if missing and len(here) == len(missing):
                filled += [u[:3] + (n,) for u, n in zip(here, missing)]
            elif missing and here:
                print(f"note {key}-{missing[0]}..{missing[-1]}: {len(here)} raised marks for "
                      f"{len(missing)} notes, in paragraphs {here[0][0]}-{here[-1][0]}")
        chosen = sorted(chosen + filled)
        for i, s, e, n in chosen:
            cuts.setdefault(i, []).append((s, e, f"{key}-{n}"))
        got = {c[3] for c in chosen}
        for n in notes[key]:
            if n not in got:
                before = max((c for c in chosen if c[3] < n), key=lambda c: c[3], default=None)
                after = min((c for c in chosen if c[3] > n), key=lambda c: c[3], default=None)
                where = f"after {key}-{before[3]} (paragraph {before[0]})" if before else "at the start"
                print(f"note {key}-{n}: no marker; look {where}, "
                      f"before {key}-{after[3] if after else 'end'}")
    for key in notes:
        if key not in cands:
            print(f"chapter {key}: no note markers found")
    return cuts


def style_runs(chars):
    toks = []
    for c, it in chars:
        if c in (SUP_OPEN, SUP_CLOSE):   # raised ink that is not a note marker
            continue
        if toks and toks[-1][1] == it:
            toks[-1][0] += c
        else:
            toks.append([c, it, False, "t", False])
    return toks


VOCAB = Counter()


def convert(doc, debug=None):
    blocks = body_blocks(doc)
    notes = note_blocks(doc)
    for b in blocks:
        if b[0] in ("p", "q", "li"):
            for l in b[1]:
                for w in re.findall(r"[\w'-]+", l.text)[:-1]:
                    VOCAB[w.lower().strip("-")] += 1

    items, paras, key = [], [], None   # paras: [(chapter key, chars, page)]
    for kind, lines in blocks:
        if kind == "h":
            if m := re.match(r"## (\d+)\.", lines[0]):
                key = int(m.group(1))
            elif lines[0] == "# Preface":
                key = "preface"
            if len(lines) > 1 and lines[1]:
                hashes, title = lines[0].split(" ", 1)
                paras.append((key, [(c, False) for c in title + lines[1]], None))
                items.append(("hp", (hashes, len(paras) - 1)))
            else:
                items.append((kind, lines[0]))
        elif kind == "notes":
            items.append((kind, lines[0]))
        else:
            paras.append((key, clean(join(lines)), lines[0].page))
            items.append((kind, len(paras) - 1))
    texts = ["".join(c for c, _ in chars) for _, chars, _ in paras]
    cuts = find_markers([(k, t) for (k, _, _), t in zip(paras, texts)], notes)
    if debug:
        with open(debug, "w", encoding="utf-8") as f:
            for i, ((k, _, page), t) in enumerate(zip(paras, texts)):
                f.write(f"[{i}] chapter {k}, PDF page {page}\n{t}\n\n")

    out, prev = [TITLE_PAGE], None
    for kind, x in items:
        if kind == "h":
            out.append(x)
            prev = kind
            continue
        hashes = None
        if kind == "hp":   # a heading with a note marker
            hashes, x = x
        if kind == "notes":
            for n, (starred, nlines) in notes.get(x, {}).items():
                md = render(style_runs(clean(join(nlines))))
                out.append(f"[^{x}-{n}]: " + ("\\* " if starred else "") + md)
            continue
        chars, toks, pos = paras[x][1], [], 0
        for s, e, label in cuts.get(x, []):
            toks.extend(style_runs(chars[pos:s]))
            toks.append([label, None, None, "fn", None])
            pos = e
        toks.extend(style_runs(chars[pos:]))
        md = f"{hashes} {render(toks)}" if hashes else block_escape(render(toks))
        if kind == "q":
            md = "> " + md
            if prev == "q":
                out[-1] += "\n>\n" + md
                continue
        elif kind == "li":
            md = "- " + re.sub(r"^•\s*", "", md)
            if prev == "li":
                out[-1] += "\n" + md
                continue
        out.append(md)
        prev = kind
    md = "\n\n".join(out) + "\n"
    md = md.replace("*Socialisme* ou *Barbarie*", "*Socialisme ou Barbarie*")
    for old, new in MD_FIXES:
        if md.count(old) != 1:
            print(f"warning: Markdown fix matches {md.count(old)} times: {old!r}")
        md = md.replace(old, new)
    for old, _ in TEXT_FIXES:
        if not FIXED[old]:
            print(f"warning: fix not used: {old!r}")
    for pno, fixes in LINE_FIXES.items():
        for old, _ in fixes:
            if not FIXED[(pno, old)]:
                print(f"warning: line fix not used: page {pno}, {old!r}")
    for old in WORD_FIXES:
        if not FIXED[("word", old)]:
            print(f"warning: word fix not used: {old!r}")
    for old, _ in MISPRINTS:
        if not FIXED[("misprint", old)]:
            print(f"warning: misprint not found: {old!r}")
    return md


def main():
    src, dst = sys.argv[1], sys.argv[2]
    debug = sys.argv[3] if len(sys.argv) > 3 else None   # paragraphs, for finding markers
    with pymupdf.open(src) as doc:
        body = convert(doc, debug)
    fields = [("title", "The Imaginary Institution of Society"), ("author", "Cornelius Castoriadis"),
              ("source", relative_source(src, dst))]
    write_markdown(dst, fields, body)
    print(f"wrote {dst}")


if __name__ == "__main__":
    main()
