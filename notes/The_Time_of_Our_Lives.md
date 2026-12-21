# Sources and checks: "The Time of Our Lives"

Notes on the conversion of Anthony Paul Hayes's [The Time of Our Lives: Gilles Dauvé, Marx, & the Critique of Labour](../Documents/The_Time_of_Our_Lives.md), the corrections made to it, and the readings kept as printed.

## The copy

| Copy | What it is | Used for |
| --- | --- | --- |
| [PDFs/The_time_of_our_lives_Gilles_Dauve_Marx.pdf](../PDFs/The_time_of_our_lives_Gilles_Dauve_Marx.pdf) | A typescript: a Word document (Aptos, A4, 48 pages) saved as PDF on 6 August 2026, with a clean text layer. It has a running head ("Hayes / Time of Our Lives") and page numbers, but no publisher, date or place of publication. The latest date it cites is 27 January 2026 (note 50). Its page numbers are the PDF's. | The repository copy, converted by `scripts/pdf_to_markdown_tol.py` (since removed; it is in the git history, commit 1b95039), then corrected by hand |

No published version of the essay was found (a web search in December 2026 for its title and author found nothing). It is the only copy, so there is nothing to compare it with: the corrections below rest on the sense, or on the typescript's own notes.

## Conversion

- **Title.** The title and subtitle are set in capitals on page 1 ("THE TIME OF OUR LIVES: / GILLES DAUVÉ, MARX, & THE CRITIQUE OF LABOUR"). They are written in title case, the subtitle on a line of its own. The byline "by Anthony Paul Hayes" becomes the bold author line.
- **Headings.** The section headings (16pt, "1. INTRODUCTION") keep their capitals; the subsections (14pt, "3.1. The two definitions of labour in Dauvé") are set in sentence case in the typescript and are kept so. Subsection 5.2 is numbered "5.2" without the full stop the others have; that is kept.
- **Block quotes.** The typescript indents block quotations and the two epigraphs (to sections 1 and 4). Both are written as `>` quotes.
- **Paragraphs across pages.** The typescript is justified, and has no first-line indents, so a page that ends with a full stop could end a paragraph or carry one over. The conversion read the spacing: Word widens the gaps between the words of a justified line, but sets the last line of a paragraph at natural spacing. Where the last line on a page is widened, the paragraph runs on (as from page 38 to 39). A last line can also be *squeezed* to fit its last word, and that happens to the last lines of paragraphs too (pages 45 and 47), so a squeezed line counts as a paragraph's end.
- **Line ends.** Word does not hyphenate the text: every hyphen at a line end is the author's own ("time-counting", a dash written "--", a broken URL), and is joined to the next line without a space.
- **Dashes.** The author writes dashes as two hyphens without spaces ("productive activity--i.e., the"). They are written as em dashes with a space either side ("productive activity — i.e., the"), in 261 places. The one em dash the typescript does print, closed up ("exists as an idea—as something a worker imagines"), is spaced to match. The readings quoted below keep the typescript's hyphens where they give what is printed.
- **Notes.** The typescript prints each note at the foot of its page, numbered 1–122 straight through the essay; note 31 runs on from page 10 to the foot of page 11. They keep the typescript's numbering and are collected at the end.
- **URLs.** The notes print URLs in angle brackets (`<https://www.troploin.fr/node/5>`). They are written as Markdown autolinks, which show the URL without the brackets.
- **Break.** The "***" before the acknowledgements is written `---`.
- **Ligatures.** The PDF's text layer gives the letters of a ligature (*fi*) positions out of order, which a converter that sorts by position reads as "fnially". The conversion kept the text layer's order.

## Misprints in the typescript, corrected

The typescript's misprints are corrected in the file itself, which is now corrected by hand. There is no other copy to confirm them, so each rests on the sense unless the table says otherwise.

| Printed | Corrected | Page | Confirmed by |
| --- | --- | --- | --- |
| the dialectical tension though which revolutionary transformation must necessarily pass | tension through which | 2 | sense |
| What it to be abolished then | What is to be abolished | 10 | sense |
| (1938; French trans.1951) | French trans. 1951 | 19 | sense (a space; the same note on Marcuse, page 20, has "French trans. 1963") |
| by the end of1964 | end of 1964 | 21 | sense (a space) |
| Vaneigem’s grounds this position | Vaneigem grounds | 21 | sense |
| the French far-and ultra-lefts | far- and ultra-lefts | 28 | sense (a space) |
| ‘Leninism and the Ultra-Left’ (1969) --he | (1969) — he | 35 | sense (a stray space on one side; the author's dashes have none) |
| labour-- purposeful, aim oriented activity | labour — purposeful | 36 | sense (a stray space on one side) |
| Borges short story, ‘Funes, His Memory. | ‘Funes, His Memory’. | 37 | note 101, which gives the title as ‘Funes, His Memory (1944)’ |
| Funes possess a perfect memory | Funes possesses | 37 | sense |
| Jorge Luis Borges short story | Borges’ short story | 37 | sense (the essay writes such possessives with an apostrophe alone: "Engels’ drive", "Castoriadis’ insistence") |
| because he treat time measurement as value | he treats | 47 | sense |
| Marx’s method in *Capital* is more adequate to task of criticising capitalism | adequate to the task | 48 | sense |
| this collection was moistly written by Dauvé (note 8) | mostly | 4 | sense |
| in the fifth chapter *Eclipse and Re-Emergence of the Communist Movement* (note 10) | fifth chapter of *Eclipse* | 4 | sense |
| (p. 220)., p. 220 (note 37) | (p. 220). | 12 | sense (the page reference is repeated after the full stop) |
| ‘Economic Manuscripts of 1857-58 \[Grundrisse\]’, p. 40.. (note 56) | p. 40. | 16 | sense |
| *Theory of the Derivé and Other Situationist Writings on the City* (note 63) | *Theory of the Dérive* | 18 | the book's title (Museu d'Art Contemporani de Barcelona and ACTAR, 1996), and "dérive" as the essay spells it elsewhere |
| *Situationist Interational Anthology* (note 72) | *Situationist International Anthology* | 21 | the book's title, as notes 82, 84 and 85 give it |
| trans. by Knabb Ken (note 85) | trans. by Ken Knabb | 25 | the translator's name, as the same note and notes 72, 82 and 84 give it |
| A Critique of Dauvé’s Eclipse and Re-Emergence’’, (note 89) | Re-Emergence’, | 28 | sense (a doubled quotation mark) |
| *Arguments*, no, 15, 1959 (note 90) | no. 15 | 28 | sense |
| ‘Ideologies, Classes, and the Domination of Nature (1963)’.In an interview (note 92) | (1963)’. In | 29 | sense (a space) |
| For Lukacs, it is this (note 97) | For Lukács | 34 | the spelling earlier in the same note |

## Readings kept as printed

These are doubtful, or are questions of wording or of the author's citation style rather than misprints, and are left as the typescript has them.

| Reading | Page | Comment |
| --- | --- | --- |
| they stood at the ‘crux’ of a contradiction’ | 2 | A closing quotation mark with no opening one. The conclusion (page 47) has "stood at the crux of a contradiction", with no quotation marks. Which words were meant to be quoted is not clear. |
| Johan Huizinga, *Homo Ludens* … (Beacon Press, 1944), p. 4.4 (note 64) | 19 | Probably "p. 4." with a stray "4"; which page is meant is not certain. |
| Dauvé, *Eclipse and Re-Emergence of the Communist Movement*, p. 111 fn. 1 p. 159. (note 96) | 34 | A garbled reference: perhaps p. 159, note 1, which note 10 cites as "(*Eclipse…,* p. 159, fn. 1)". |
| Dauvé, *Eclipse and Re-Emergence of the Communist Movement*, p. fn. 1, 159. (note 117) | 43 | The same reference, garbled differently. |
| (parts C & D, chapter III, 'Leninism and the Ultra Left’. (note 98) | 35 | A straight opening quotation mark and no closing parenthesis. Note 104 (page 39) has the same: "(chapter 8, 'The Working Day', Part 2 'The Bottomless Appetite for Surplus-Labour'." |
| Grundrisse, trans. Martin Nicolaus (Penguin Books, 1857) (note 60); *Capital*, vol. 3, trans. David Fernbach (Penguin Books, 1894) (note 69); Debord, *The Society of the Spectacle*, trans. Ken Knabb (Bureau of Public Secrets, 1967) (note 71); Lukács, *History and Class Consciousness*, trans. Rodney Livingstone (The Merlin Press, 1923) (note 97); *Eclipse and Re-Emergence* (PM Press, 1972) (note 8) and (Antagonism Press, 1972) (note 98) | 17, 20, 21, 34, 4, 35 | The year is the work's first publication, not the edition's (Nicolaus's translation is of 1973, PM Press's *Eclipse* of 2015). This looks like the reference manager's "original date" put in place of the edition's; it is the author's citation, not a misprint. |
| *Karl Marx & Frederich Engels Collected Works* | throughout | The *Collected Works* spell the name "Frederick"; the typescript spells it "Frederich" consistently, and "Frederick Engels" in the text of note 50. |
| the stakes of Dauvé’s objection to Marx’s method comes into sharper focus; The historical differentiation of modes of production drop away; the Situationists refusal | 30, 33, 24 and 29 | The author's grammar. |
