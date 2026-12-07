# Sources and checks: *The Imaginary Institution of Society*

Notes on the conversion of [The Imaginary Institution of Society](../Documents/The_Imaginary_Institution_of_Society.md), and on readings in the printed book that were kept as they are.

## The copy

| Copy | What it is | Used for |
| --- | --- | --- |
| [PDFs/Castoriadis-The_Imaginary_Institution_of_Society.pdf](../PDFs/Castoriadis-The_Imaginary_Institution_of_Society.pdf) | Kathleen Blamey's translation (Polity Press, 1987; paperback 1997, reprinted 2005), scanned, with an OCR text layer (Acrobat ClearScan). Book page *p* is PDF page *p* + 6. | The repository copy, converted with `scripts/pdf_to_markdown_iis.py` (since removed: the text is now corrected by hand; the converter and its lists of fixes are in the git history) |
| marxists.org: [The Fate of Marxism](https://www.marxists.org/archive/castoriadis/1966/marxism.htm) (Solidarity, 1966) and [History as Creation](https://www.marxists.org/archive/castoriadis/1964/history-creation.htm) (Solidarity pamphlet 54, 1978) | Solidarity's earlier translations of parts of chapter 1 (from *Socialisme ou Barbarie* 36–40). A different translation, not Blamey's. Solidarity's "History and Revolution" (1971) translated section ii. | Not used: no copy of Blamey's text was found online |

## How the text was recovered

The OCR text layer has the words in order, but misses three things:

- **Note markers.** The book sets them as small raised figures, and the OCR reads most of them as ordinary characters, often the wrong ones: "years!" for "years¹", "satisfaction.4H" for "satisfaction.⁴⁸", "(logos),1(J" for "(logos)'¹⁰". The converter looks in the page image for ink raised above the line, and places each chapter's notes 1, 2, 3 … in turn. The markers it could not read were placed by hand from the page images.
- **Accents.** The scan prints them (Lukács, *La Société bureaucratique*, 'Le Mouvement révolutionnaire', Dühring, Gödel); the OCR drops most of them. They were restored word by word.
- **Scan specks.** The OCR reads specks as "·" or ".", and sometimes a line-end hyphen as "·" ("situ·" / "ations"). Specks are removed, and a speck at a line end joins the word only when the joined word is a known one.

Part I (the preface and chapters 1–3 with their notes) was then checked word by word with a spelling checker and searched for the traces OCR damage leaves (capitals inside words, digits in words, stray characters, space before punctuation). Every doubtful reading was compared with the scan. Part II has had only the corrections that apply throughout the book, and is likely to keep OCR errors, mostly in its notes.

## Word-for-word proofreading

The spelling check above misses whatever the OCR turned into another real word or into punctuation. So the text is being read word for word against the page images, chapter by chapter, body and notes. **Done: Part I, chapters 1 to 3** (December 2026). Chapter 1 had about 55 such errors that the spelling check had passed, chapter 2 about 60 and chapter 3 about 90, of these kinds:

- **Quotation marks misread** as `?`, `;`, `,` or `"`, or lost: "change the world?" for "change the world',", "'distinctive sign; allowing", "'for itself, of".
- **Specks read as punctuation**: "the. Army", "it has. been", "technological • stagnation'", "onto the past' schemata", "a fabric – of".
- **Real words and digits misread**: "the past too years" (100), "century Be" (BC), "01'" (or), "p. *IS*" (p. 15), "1965" (1968, note 1-75), "*in temporal*" (*intemporal*), "millennium Be" (BC, again in chapter 3), "II fragmentary" (a), "ii: is" (it is), "selling off" (setting off), "WOUld", "The Book of the /t", "riot entirely" (not), "a tom and conflictual" (torn), "group!; of lords", "telling them slip" (letting), "what 1 am".
- **Words split or joined**: "discern able", "horizon less", "in dissociable", "pre constitution", "moth eaten" (the book has "discernable", "horizonless", "indissociable", "preconstitution", "motheaten").
- **Paragraphs and list items joined** where an indent was lost, and dashes dropped. Chapter 3's indented passage (a)–(c) (pp. 136–9) had its three items run together.
- **Letters spaced apart**: "t o speculative reason a s", "i s a mode of non-being. O n the register o f", "a n irreducible".
- **Italics lost in the notes.** ClearScan sets some italic words in a font of their own (Fd1520170) that the converter took for roman: *A Contribution to the Critique of Political Economy*, *Le Contenu du Socialisme* (notes 1-19, 1-20); "*de*-reality" and "*as subject*" in chapter 2.
- **Commas read as full stops** in the notes: "the radical imaginary. that is", "It would. obviously", "If one can. up to".
- **Accents lost in French names and titles**: "Mothe" and "Mathe" (Mothé), "Hierarchie", "revolution", "Editions" (notes 2-16 to 2-47).

The words the OCR was least sure of are set in a few rare ClearScan fonts (Fd1520170, Fd1523662, Fd1530461, Fd1485441, Fd1523663); they are worth checking first in the chapters not yet proofread.

**En dashes.** The book prints an en dash between two terms of equal weight ("technical–economic", "social–historical", "Hegelian–Marxist"), and the OCR reads it as a hyphen. These are kept as hyphens, by ledpup's decision: the dash is the publisher's house style, not the wording, and "social-historical" is how the term is usually written and searched for (Castoriadis's French has "social-historique"). Page ranges keep their en dashes. Should they ever be wanted, the scan's glyph widths tell the two apart (an en dash is about 5.9pt wide, a hyphen about 3.2pt).

## Misprints in the book, corrected

At ledpup's request, the book's own misprints are corrected in the text. The printed readings were:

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
| révolutionaire | révolutionnaire | notes 2-21 and 2-47 |
| (10/18, 1974;, p. 385ff. | (10/18, 1974), p. 385ff. | note 1-56 |
| the product or enemy class action | the product of enemy class action | p. 31 (sense) |
| the lightening rod | the lightning rod | p. 38, in Marx's *Introduction* of 1857 |
| He is at time struck | He is at times struck | p. 49 (sense) |
| 'asymptotic' progress.⁶⁵ but | 'asymptotic' progress,⁶⁵ but | p. 57 (sense: the sentence runs on) |
| Thus integument is burst asunder | This integument is burst asunder | note 1-12, quoting *Capital* I, ch. 32 (Moore and Aveling's translation has "This") |
| just as naivè | just as naive | p. 96 (an accent on the wrong letter; the same page has "naive") |
| Marleau-Ponty | Merleau-Ponty | note 2-11 (Maurice Merleau-Ponty, author of *Adventures of the Dialectic*) |
| Alone, the myth or origin | Alone, the myth of origin | p. 145 (sense: "the mythical postulation about origins" follows) |
| its explanation or its understand might consist | its explanation or its understanding might consist | p. 154 (sense) |
| has some task to accomplish. represents an | has some task to accomplish, represents an | note 3-1, quoting Malinowski (the sentence runs on; Malinowski has a comma) |
| in each case. and in particular | in each case, and in particular | note 3-2 (sense: the sentence runs on) |

On p. 79, "Once the guarantee of 'objective processes' has been eliminated, what remains?" is printed twice in a row. The repetition is removed.

## Readings in the book kept as printed

- **p. 35**: "(as a 'superseded' moment and for this reason the present can better understand …". The bracket is never closed; where it was meant to close is not certain, so none is added.
- **p. 44**: "themselves being caught up in networks of no deterministic relations". Perhaps "non-deterministic", but kept as printed.
- **p. 80**: "a fragmentary 'counter-management of labour to the official management". The quotation is never closed.
- **p. 112**: "This is evident on the theoretical plan in the exorbitant requirement". Probably "plane" (the next sentence has "On the practical plane"), but "plan" may be a Gallicism, so it is kept.
- **Note 2-16**: "my text 'Sur le contenu du socialisme, III, *Socialisme ou Barbarie*". The title's quotation is never closed.
- **Note 2-29**: "'This is one [an end] of reintegration and harmony, I could even say of reconciliation [Versöhnung]. (*Écrits, A Selection*". The quotation is never closed.
- **Note 2-45**: "Freud's basic contribution (*Totem and Taboo* or *Group Psychology and the Analysis of the Ego*, that of W. Reich". The bracket is never closed.
- **p. 141**: "it cannot be accounted for by reality, by rationality, or by the laws of symbolism (it is something else again to say that this creation cannot 'violate' the laws". The bracket is never closed.
- **p. 145**: "from the point of view of *history* (where what is important is certainly not that humans have always eaten". The bracket is never closed.
- **p. 151**: "of the 'minimum' for the collectivity in question." A question ending in a full stop.
- **Note 3-28**: "The most probable etymology (others have been suggested as well; cf. H. G. Liddell and Robert Scott, *Greek-English lexicon* (Oxford: Clarendon Press, 1940) is Ge-Meter". The outer bracket is never closed.
- **Note 3-33** is printed in two paragraphs (the second begins "The 'imaginary' which compensates"); it is one paragraph here, as the notes are one paragraph each.
- **Spellings of the book kept**: "Stoïcs" (p. 102), "Epilégomènes" (note 2-6) and "Levi-Strauss" without its accent (note 3-39), as printed.

- **Note numbers in chapter 1.** The notes section prints the number 21 twice, for two different notes (p. 375: "Letter to Joseph Bloch …" is the second). The text has a marker for each, so the second is numbered 22 here, and the rest of the chapter's notes follow the book's printed numbers from 23. In the text, the marker after "view of the past.'" is printed 45 a second time; it belongs to note 46 and is numbered so.
- **Chapter 3, note 41** ("Lévi-Strauss, *Le Totemisme aujourd'hui*, p. 128.") has no marker in the text. Note 40, "Lévi-Strauss's phrase [Ed.]", is marked after "'good for thinking about'" (p. 136), and note 41 gives the phrase's source, but nothing shows where its marker was meant to go, so none is added. Its definition is kept, so the footnote is unused.

## Conventions

- Notes are endnotes in the book, numbered from 1 in each chapter. Here they are footnotes labelled `<chapter>-<n>` (`1-12`, `preface-1`), each chapter's notes placed after it. In the chapter folder the prefix is dropped.
- The notes Castoriadis added when Part I was reprinted are marked in the book with an asterisk after the number ("47*"). Here they begin with `\*`.
- The book sets some paragraphs apart with extra space (section breaks without a heading). These are plain paragraph breaks here.
- The book's en dash between two terms of equal weight ("social–historical") is a hyphen here; see "En dashes" above.
- Page numbers, running heads and the index are left out.
