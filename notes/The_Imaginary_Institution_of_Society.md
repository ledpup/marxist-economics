# Sources and checks: *The Imaginary Institution of Society*

Notes on the conversion of [The Imaginary Institution of Society](../Documents/The_Imaginary_Institution_of_Society.md), and on readings in the printed book that were kept as they are.

## The copy

| Copy | What it is | Used for |
| --- | --- | --- |
| [PDFs/Castoriadis-The_Imaginary_Institution_of_Society.pdf](../PDFs/Castoriadis-The_Imaginary_Institution_of_Society.pdf) | Kathleen Blamey's translation (Polity Press, 1987; paperback 1997, reprinted 2005), scanned, with an OCR text layer (Acrobat ClearScan). Book page *p* is PDF page *p* + 6. | The repository copy, converted with [scripts/pdf_to_markdown_iis.py](../scripts/pdf_to_markdown_iis.py) |
| marxists.org: [The Fate of Marxism](https://www.marxists.org/archive/castoriadis/1966/marxism.htm) (Solidarity, 1966) and [History as Creation](https://www.marxists.org/archive/castoriadis/1964/history-creation.htm) (Solidarity pamphlet 54, 1978) | Solidarity's earlier translations of parts of chapter 1 (from *Socialisme ou Barbarie* 36–40). A different translation, not Blamey's. Solidarity's "History and Revolution" (1971) translated section ii. | Not used: no copy of Blamey's text was found online |

## How the text was recovered

The OCR text layer has the words in order, but misses three things:

- **Note markers.** The book sets them as small raised figures, and the OCR reads most of them as ordinary characters, often the wrong ones: "years!" for "years¹", "satisfaction.4H" for "satisfaction.⁴⁸", "(logos),1(J" for "(logos)'¹⁰". The converter looks in the page image for ink raised above the line, and places each chapter's notes 1, 2, 3 … in turn. The markers it could not read were placed by hand from the page images (`TEXT_FIXES` in the converter).
- **Accents.** The scan prints them (Lukács, *La Société bureaucratique*, 'Le Mouvement révolutionnaire', Dühring, Gödel); the OCR drops most of them. They are restored word by word (`WORD_FIXES`).
- **Scan specks.** The OCR reads specks as "·" or ".", and sometimes a line-end hyphen as "·" ("situ·" / "ations"). Specks are removed, and a speck at a line end joins the word only when the joined word is a known one.

Part I (the preface and chapters 1–3 with their notes) was then checked word by word with a spelling checker and searched for the traces OCR damage leaves (capitals inside words, digits in words, stray characters, space before punctuation). Every doubtful reading was compared with the scan. Part II has had only the corrections that apply throughout the book, and is likely to keep OCR errors, mostly in its notes.

## Misprints in the book, corrected

At ledpup's request, the book's own misprints are corrected (in `MISPRINTS` in the converter, applied after the OCR corrections). The printed readings were:

| Printed | Corrected | Where |
| --- | --- | --- |
| communtiy | community | p. 151 |
| entitites | entities | p. 55 |
| estabish | establish | p. 44 |
| millenia | millennia | p. 10 |
| narcisissism | narcissism | p. 106 |
| necesary | necessary | p. 128 |
| queston | question | p. 144 |
| itelf | itself | p. 148 |
| onself | oneself | p. 55 |
| arrrogant | arrogant | p. 15 |
| activites | activities | p. 58 |
| indispensible | indispensable | pp. 128, 161 |
| insistance | insistence | p. 136 |
| Reisman | Riesman | p. 158 (David Riesman; the book has "Riesman's" elsewhere) |
| Malinowsky | Malinowski | note 3-4 (the book has "Malinowski" elsewhere) |
| posisble | possible | note 3-52, p. 391 |
| Ryzanskaya | Ryazanskaya | note 1-16 (S. W. Ryazanskaya, the translator of Marx's *Contribution*) |
| Vorsocratiker | Vorsokratiker | notes 3-55 and 5-19 (Diels and Kranz, *Die Fragmente der Vorsokratiker*) |
| Le Movement révolutionaire | Le Mouvement révolutionnaire | notes 1-13 and 1-15 ("révolutionaire" in 1-13 only) |
| (10/18, 1974;, p. 385ff. | (10/18, 1974), p. 385ff. | note 1-56 |

On p. 79, "Once the guarantee of 'objective processes' has been eliminated, what remains?" is printed twice in a row. The repetition is removed.

## Readings in the book kept as printed

- **Note numbers in chapter 1.** The notes section prints the number 21 twice, for two different notes (p. 375: "Letter to Joseph Bloch …" is the second). The text has a marker for each, so the second is numbered 22 here, and the rest of the chapter's notes follow the book's printed numbers from 23. In the text, the marker after "view of the past.'" is printed 45 a second time; it belongs to note 46 and is numbered so.
- **Chapter 3, note 41** ("Lévi-Strauss, *Le Totemisme aujourd'hui*, p. 128.") has no marker in the text. Note 40, "Lévi-Strauss's phrase [Ed.]", is marked after "'good for thinking about'" (p. 136), and note 41 gives the phrase's source, but nothing shows where its marker was meant to go, so none is added. Its definition is kept, so the footnote is unused.

## Conventions

- Notes are endnotes in the book, numbered from 1 in each chapter. Here they are footnotes labelled `<chapter>-<n>` (`1-12`, `preface-1`), each chapter's notes placed after it. In the chapter folder the prefix is dropped.
- The notes Castoriadis added when Part I was reprinted are marked in the book with an asterisk after the number ("47*"). Here they begin with `\*`.
- The book sets some paragraphs apart with extra space (section breaks without a heading). These are plain paragraph breaks here.
- Page numbers, running heads and the index are left out.
