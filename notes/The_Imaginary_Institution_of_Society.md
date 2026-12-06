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

## Readings in the book kept as printed

- **Spelling.** The book's own misprints are kept: "communtiy" (p. 151), "entitites" (p. 55), "estabish" (p. 44), "millenia" (p. 10), "narcisissism" (p. 106), "necesary" (p. 128), "queston" (p. 144), "itelf" (p. 148), "onself" (p. 55), "arrrogant" (p. 15), "posisble" (note, p. 391), "indispensible" (pp. 128, 161), "insistance" (p. 136), and "Le Movement" for *Le Mouvement* in the title 'Le Mouvement révolutionnaire sous le capitalisme moderne' (notes 1-13 and 1-15; 1-13 also has "révolutionaire"). Note 1-56 has "(10/18, 1974;, p. 385ff." as printed.
- **A repeated sentence.** On p. 79, "Once the guarantee of 'objective processes' has been eliminated, what remains?" is printed twice in a row. Both are kept.
- **Note numbers in chapter 1.** The notes section prints the number 21 twice, for two different notes (p. 375: "Letter to Joseph Bloch …" is the second). The text has a marker for each, so the second is numbered 22 here, and the rest of the chapter's notes follow the book's printed numbers from 23. In the text, the marker after "view of the past.'" is printed 45 a second time; it belongs to note 46 and is numbered so.
- **Chapter 3, note 41** ("Lévi-Strauss, *Le Totemisme aujourd'hui*, p. 128.") has no marker in the text. Its definition is kept, so the footnote is unused.

## Conventions

- Notes are endnotes in the book, numbered from 1 in each chapter. Here they are footnotes labelled `<chapter>-<n>` (`1-12`, `preface-1`), each chapter's notes placed after it. In the chapter folder the prefix is dropped.
- The notes Castoriadis added when Part I was reprinted are marked in the book with an asterisk after the number ("47*"). Here they begin with `\*`.
- The book sets some paragraphs apart with extra space (section breaks without a heading). These are plain paragraph breaks here.
- Page numbers, running heads and the index are left out.
