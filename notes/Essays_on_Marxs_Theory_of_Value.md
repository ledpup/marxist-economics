# Sources and checks: *Essays on Marx's Theory of Value*

Notes on the conversion of [Essays on Marx's Theory of Value](../Documents/Essays_on_Marxs_Theory_of_Value.md), the corrections made to it, and the readings kept as printed.

## The copies

| Copy | What it is | Used for |
| --- | --- | --- |
| [marxists.org](https://www.marxists.org/archive/rubin/value/index.htm) | The Samardžija and Perlman translation, transcribed from the Black and Red edition (Detroit, 1972) by Sally Ryan (1999) and J.L.W. (2008), proofed by Chris Clayton (chapters 1–16) and J.L.W. (chapters 17–19). 22 pages: the Introduction, the introductions to Parts I and II, and the nineteen chapters. It does not include Perlman's introduction. | The text, joined with [scripts/mia_book_to_markdown.py](../scripts/mia_book_to_markdown.py) |
| [PDFs/ESSAYS ON MARX'S THEORY OF VALUE.pdf](../PDFs/ESSAYS%20ON%20MARX'S%20THEORY%20OF%20VALUE.pdf), from [libcom](https://libcom.org/article/essays-marxs-theory-value-isaak-rubin) | A scan of the Black Rose Books printing (Montreal, D13; first printing 1973, this the fourth, 1990), with an OCR text layer. 301 pages: cover, front matter, Perlman's "Introduction: Commodity Fetishism" (pp. ix–xl), and Rubin's text (pp. 1–275). Blank pages are left out of the scan. | The authority for the text: compared with the transcription word by word |
| [archive.org](https://archive.org/details/essaysonmarxsthe0000isaa) | A scan of the Black and Red edition, 1972. Lending only. | Not used |

The Black Rose printing is taken to have the Black and Red text: the transcription, made from Black and Red, differs from it only in the transcription's own errors listed below.

## How it was checked

[scripts/compare_with_pdf.py](../scripts/compare_with_pdf.py) aligned the transcription's words with the scan's text layer, chapter by chapter, first the body and then the notes (which the book prints at the foot of each page). It compared words only, in lower case and without accents, hyphens or apostrophes. Of about 1,100 differences, most were the scan's misreadings ("die" or "tire" for "the", "011" for "on", "tilings" for "things"). The script sorted out those the rest of the book's usage favours, and those where one real word stands for another; every one of these was read, and those still in doubt (about 60) were checked against the page images. A second pass listed words where the scan has an accent the transcription lacks.

Not checked: punctuation and emphasis (italics), which the comparison ignores, and readings where the scan's text layer and the transcription happen to share an error. The book has not been read through for its own misprints; the four below were found during the comparison.

## Errors in the marxists.org transcription, corrected

The printed reading is restored. "Note" marks a footnote on that page.

| marxists.org | Printed (restored) | Page |
| --- | --- | --- |
| If other clothes introduced | If other clothiers introduced | 9 |
| at the same tune | at the same time | 22 |
| J Kunov, | Kunov, | 26, note |
| to the fuller partial restoration | to the full or partial restoration | 36 |
| *Formbestimmrheit* … *Bestimmrheit* | *Formbestimmtheit* … *Bestimmtheit* | 37, note |
| No at all. | Not at all. | 40 |
| Duncker and Humbtot | Duncker and Humblot | 54, note |
| *Theorien uber den Mehwert* | *Theorien über den Mehrwert* | 55; 113, note |
| (Literatunoye nasledie, Literacy Legacy, Vol. II, Russian translation, 1908, pp. 163-4). | *(Literaturnoye nasledie, Literary Legacy, Vol. II; Russian translation, 1908, pp. 163-4).* | 56 |
| is erroneous. The equilibrium of labor [allocation] | is erroneous. The aim of this theory is to discover the laws of equilibrium of labor [allocation] | 67 |
| (Marx's italics.) 6 | (Marx's italics.) | 73, note (the next note's number) |
| (C., I, p. 801 italics by I.R.) | (C., I, p. 80; italics by I.R.) | 82 |
| Duncker Br Humblot | Duncker & Humblot | 85, note |
| *Teoriya tsennosli i Rikardo* | *Teoriya tsennosti i Rikardo* | 103, note |
| the quantitive, but above all the qualitive (social) | the quantitative, but above all the qualitative (social) | 106 |
| obshcheslvennykh | obshchestvennykh | 114, note |
| the dearest definitions | the clearest definitions | 115 |
| nor ill the labor of the tailor | nor in the labor of the tailor | 127 |
| the sale of the flock | the sale of the frock | 129 |
| I, the absence of these conditions | In the absence of these conditions | 139 |
| the particular and nor the universal | the particular and not the universal | 142 |
| a certain similarly between | a certain similarity between | 150 |
| 'Saber for Marx | 'labor for Marx | 153 |
| l 1/2 hours | 1½ hours | 156 |
| 1 1/2 times | 1½ times | 157 |
| Jena: Ct. Fischer | Jena: G. Fischer | 161, note |
| 1/4 of a unit … 1 1/2 units … 1 1/4 units … 2 1/2 units | ¼ of a unit … 1½ units … 1¼ units … 2½ units | 162 |
| *Qualifizierle Arbeit* | *Qualifizierte Arbeit* | 165, note |
| (C., Ill, p. 300) | (C., III, p. 300) | 170 |
| CW. Liebknecht, | (W. Liebknecht, | 177, note |
| call be explained | can be explained | 179 |
| 40 percent … 30 percent | 40% … 30% | 179 |
| *Besteuerungen zu David Ricardos Grundgesetzen der Volkswirkschaft* | *Erläuterungen zu David Ricardos Grundgesetzen der Volkswirtschaft* | 185, note |
| The terras "equilibrium price" | The terms "equilibrium price" | 189, note |
| Table 2: PRICES, in roubles | Table 2: PRICE in roubles | 192 |
| from 2 r. to 1¼r. | from 2 r. to 1¼ r. | 202 |
| (C., HI, p. 363) | (C., III, p. 363) | 211 |
| *Istoryiya ekonomicheskikh uchenii* | *Istoriya ekonomicheskikh uchenii* | 213, note |
| 1 rouble, 2 *v.,* 3 r. | 1 rouble, 2 r., 3 r. | 214 |
| approximately *HI,* | approximately *III,* | 215 |
| close to 2/3, i.e., at 66 2/3kopeks. If a price is 66 2/3 | close to ⅔, i.e., at 66⅔ kopeks. If a price is 66⅔ | 215 |
| supply equals 777, | supply equals *III,* | 215 |
| 66 2/3 kopeks (twice) | 66⅔ kopeks | 215–216 |
| (C., Ill, p. 198) | (C., III, p. 198) | 225 |
| Distribution of Capital, Organic Composition of Capital, Distribution of Labor; 80c + 20v … | Distribution of capitals, Organic Composition of capital, Distribution of labor; 80 c + 20 v … | 234, table |
| Deviation of Production Price from Value | Deviations of Production Price from Value | 240, table |
| capitaUst (twice) | capitalist | 241, 262 |
| which makeup 610 units | which make up 610 units | 242 |
| (C., Ill, p. 173) | (C., III, p. 173) | 242 |
| p' = m/k | p' = m/K | 242 |

**Accents.** The transcription drops the umlauts and accents the book prints. Restored, each checked against the scan: Böhm-Bawerk (24 times), *Theorien über den Mehrwert* (24 times), *Archiv für Sozialwissenschaft* (pp. 102, 106), *Zeitschrift für* (p. 153), *Braun's Archiv für* (p. 181), *Über die Bedingungen wirtschaftlicher Thätigkeit* (p. 132), *Intensität* (p. 133), *Über das Verhältnis von Wert und Preis im ökonomischen System* (p. 177), corvée (p. 18), vis-à-vis (p. 80), *Grundsätze* (p. 92), *Sämtliche Werke* (p. 126), *Erläuterungen* (p. 131), Rätebund (p. 272).

**Tables.** marxists.org sets the tables' column heads in bold; the book doesn't, and a Markdown table's header row is bold anyway, so the `**` are dropped.

**Markup.** *Kritik der Politischen Oekonomi*e (p. 39, note): the italics are closed after the word.

## Misprints in the book, corrected

| Printed | Corrected | Page | Confirmed by |
| --- | --- | --- | --- |
| Capitalists use power "not political or theocratic rulers" | Capitalists use power "not as political or theocratic rulers" | 50 | Marx, *Capital*, III, p. 881, which the sentence quotes; Rubin quotes the same passage in Chapter Two with "as" ("and not as political or theocratic rulers as under earlier modes of production"). marxists.org has "as" |
| Grunberg's *Arhiv fur die Geschichte* | Grunberg's *Archiv fur die Geschichte* | 134, note | The journal's title |
| *Sozialwissenschaftliche erläuterungen* | *Sozialwissenschaftliche Erläuterungen* | 185, note | Diehl's title; a German noun |
| *Die Wertlehre bei Marx und Lasalle* | *Die Wertlehre bei Marx und Lassalle* | 185, note | Grigorovici's title |

## Readings kept as printed

- **Missing umlauts in some notes.** The book prints "Uber den Subjektivismus" and *Archiv fur Sozialwissenschaft* (p. 87, note), *Uber die Elemente der politischen Oekonomie* (p. 133, note), and Grunberg's *Archiv fur* (p. 134, note) without umlauts, though it prints them elsewhere. These are kept.
- **The headings** follow the book's table of contents ("Chapter One. Objective Basis of Commodity Fetishism"); the book sets them in capitals over two lines. The tables keep the book's own headings, in capitals where it sets them so.
- **marxists.org's header lines** (Published, Translated, Transcribed, Proofed, HTML Markup) are kept at the top of the text, as the source prints them, including its misspelling "Gosudasrstvennoe".
