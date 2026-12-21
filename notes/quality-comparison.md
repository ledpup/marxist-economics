# How well checked is each text?

A comparison of the texts in `Documents/`, ranked by how thoroughly each has been checked against the edition it reproduces. It is drawn from the `notes/` files and the front matter of each text (December 2026), so it records what was done, not a fresh proofreading. The aim is to show which texts may still have errors, and what would find them.

The ranks:

1. **Proofread against the printed page.** Every word compared with a scan of the edition, and every doubtful reading checked against the page images.
2. **Compared word for word, with gaps.** Compared with the printed text by machine, or the only copy there is, but some parts or kinds of error were not checked.
3. **Checked against other copies, not the print.** Corrected from other transcriptions, the original language or the sense, without the printed edition the text reproduces.
4. **No check recorded.** No `notes/` file on the text itself, and nothing in the front matter says it was compared with anything.

Within each table, the best-checked text comes first.

## Rank 1: proofread against the printed page

| Text | How it was checked | What may still be wrong |
| --- | --- | --- |
| [On the Content of Socialism](../Documents/On_the_Content_of_Socialism.md)<br>Castoriadis, trans. Curtis · [notes](On_the_Content_of_Socialism.md) | All three parts compared word by word with *Political and Social Writings* (the OCR text layer), every difference checked against the page image; italics, headings, section breaks and notes reset from the images. Hundreds of transcription errors corrected, including lost sentences. Part Two's disputed passages also checked against the French. | Compounds the book breaks at a line end keep the online copies' hyphen. Dashes are spaced en dashes, not the book's em dashes. Only some of the passages where Brinton differs have been checked against the French. |
| [The Imaginary Institution of Society](../Documents/The_Imaginary_Institution_of_Society.md)<br>Castoriadis, trans. Blamey · [notes](The_Imaginary_Institution_of_Society.md) | Converted from the scan's OCR, then the whole book read word for word against the page images, body and notes, chapter by chapter (about 900 errors found after the spelling check). The book's own misprints corrected and listed. | The en dash between paired terms ("social–historical") is a hyphen, by ledpup's decision. Five doubtful readings are listed and left. No second copy of Blamey's text exists to compare with. |
| [History and Class Consciousness](../Documents/History_and_Class_Consciousness.md)<br>Lukács, trans. Livingstone · [notes](History_and_Class_Consciousness.md) | The marxists.org text compared word by word with the MIT scan by `compare_with_pdf.py`, every real difference checked against the images. Italics checked through the scan's fonts; stray punctuation, unclosed quotations and dashes searched for and checked. Missing parts transcribed from the scan. | Errors the scan's text layer shares with the transcription. Italics on short words ("a", "the") that the font check can't separate. The hand-transcribed Notes to the English Edition were not compared. Not read through for the book's own misprints. |
| [Essays on Marx's Theory of Value](../Documents/Essays_on_Marxs_Theory_of_Value.md)<br>Rubin, trans. Samardžija and Perlman · [notes](Essays_on_Marxs_Theory_of_Value.md) | The marxists.org text (and libcom's copy of Perlman's introduction) compared word by word with the Black Rose scan by `compare_with_pdf.py`; about 60 doubtful words checked against the page images. About 50 transcription errors and the lost umlauts corrected. | **Punctuation and italics in Rubin's text were not checked** (the comparison ignores them; only Perlman's introduction had a punctuation pass). Errors shared by the scan's text layer and the transcription. Not read through for the book's own misprints. |

## Rank 2: compared word for word, with gaps

| Text | How it was checked | What may still be wrong |
| --- | --- | --- |
| [Eclipse and Re-emergence of the Communist Movement](../Documents/Eclipse_and_Re-emergence_of_the_Communist_Movement.md)<br>Dauvé and Martin · [notes](Eclipse_and_Re-emergence_of_the_Communist_Movement.md) | Converted from the publisher's own e-book, then compared word for word with the PDF of the printed book, which it matches. | Punctuation and italics not compared, though the e-book is the publisher's file, so the risk is low. The book's misprints were looked for with a spelling checker only, so a misprint that makes another real word would be missed. |
| [Women and the Subversion of the Community](../Documents/Women_and_the_Subversion_of_the_Community.md)<br>Dalla Costa and James · [notes](Women_and_the_Subversion_of_the_Community.md) | Converted from a reprint with a clean text layer; compared word for word with the 1975 Falling Wall edition, and the reprint's misprints corrected from it. | Pages 3, 16, 32–33 and 35 of the reprint could not be lined up with the 1975 scan's poor OCR, and were only read through. The 1972 first edition was not examined. |
| [The Time of Our Lives](../Documents/The_Time_of_Our_Lives.md)<br>Hayes · [notes](The_Time_of_Our_Lives.md) | Converted from the typescript's clean text layer and corrected by hand against the PDF. It is the only copy, so the conversion reads the original directly. | Nothing to compare it with: misprints are corrected from the sense alone, and some garbled references are left as printed. |
| [Marx's critique of socialist labor-money schemes](../Documents/Marxs_Critique_of_Socialist_Labor-Money_Schemes.md)<br>Adam · [notes](Marxs_Critique_of_Socialist_Labor-Money_Schemes.md) | The libcom text compared word for word with libcom's own PDF print of it; most of its quotations checked against their sources. | The PDF is not an independent witness (it was printed from the same web page). The original publication, on the Marxist-Humanist Initiative's site, was not examined. Quotations from the Penguin *Capital* and other editions not online were not checked. |

## Rank 3: checked against other copies, not the print

| Text | How it was checked | What may still be wrong |
| --- | --- | --- |
| [Critique of the Gotha Programme](../Documents/Critique_of_the_Gotha_Programme.md)<br>Marx · [notes](Critique_of_the_Gotha_Programme.md) | The marxists.org transcription read against Marx's and Engels's German; 15 transcription errors corrected. | **No printed copy of the Progress translation was seen.** Errors that still make sense in English, and wording the German can't settle, would not have been caught. The notes say a check against the print "would be worth doing". |
| [Marx on labour certificates](../Documents/Marx_on_labour_certificates.md)<br>Marx | Taken from the same transcription; "share" restored from *The Marx-Engels Reader*. None of the other corrections in the full text falls inside the extract. | As for the full text. |
| [The Society of the Spectacle](../Documents/The_Society_of_the_Spectacle.md)<br>Debord, trans. Knabb · [notes](The_Society_of_the_Spectacle.md) | Converted from Knabb's own website, the translator's master copy. The two revisions of the translator's notes on the site were compared in full, and the later one chosen. | **The printed PM Press edition (2024) was not consulted**, and the text of the theses was not compared with anything; the notes file is about the translator's notes, not the theses. The site is the translator's own, so the risk is low. |
| [From Wildcat Strike to Total Self Management](../Documents/From_Wildcat_Strike_to_Total_Self-Management.md)<br>Ratgeb (Vaneigem), trans. Sharkey and Knabb · [notes](From_Wildcat_Strike_to_Total_Self-Management.md) | The SI Online copy compared with a second transcription of chapters 1–2 (The Anarchist Library), chapter 3 with Knabb's own page, and odd readings with the French original. | **No printed edition (Bratach Dubh, 1981) was seen**, and the two copies of chapters 1–2 don't agree everywhere; where they differ, the repository keeps its own wording. The whole text was not compared word for word with either copy; corrections were made where errors were noticed. Some corrections are editorial (a reversed meaning, Watson's English for paragraph 2.64), and are listed in the notes. |

## Rank 4: no check recorded

These texts have no `notes/` file about the text, and their front matter records no comparison. They were also converted before the December 2026 rule on misprints, so the source's own misprints have not been looked for. Each may be accurate; nothing in the repository shows it.

| Text | What it was made from | What may be deficient |
| --- | --- | --- |
| [Fundamental Principles of Communist Production and Distribution](../Documents/fundamental_principles_of_communist_production_and_distribution.md)<br>GIC, trans. Lueer | Converted from Lueer's 2020 PDF, made in Word (a clean text layer, not a scan), by a converter since removed (`pdf_to_markdown_gic`, in the git history). | The collection's central text, and the least documented. A clean text layer makes misread words unlikely; the risks are conversion faults (formulas, underlining, letter-spaced emphasis, notes, tables) and the translation's own misprints. No record that the converted text was read against the PDF. The 1930 PDF in `PDFs/` is a different translation (Baker's), useful only for sense. |
| [Towards a New Socialism](../Documents/towards_a_new_socialism.md)<br>Cockshott and Cottrell | Converted from the 2020 pdfTeX print (a clean text layer) by a converter since removed (`pdf_to_markdown_tns.py`), with hand fixes for tables, maths and garbled formulas. Its `notes/` file is about the book's reception, not the text. | **The book's own misprints are uncorrected and unlisted.** A search for doubled words found eight, all in the PDF too: "where the the division", "seen as the the most important", "non-manual workers workers", "would would see", "put it to to one of us", "research and and product", "one could could go out", "between the the legislative". The hand-fixed tables and formulas are where conversion errors would be. |
| [Workers' Councils](../Documents/Pannekoek-Workers_Councils.md)<br>Pannekoek | marxists.org's transcription (proofread by the MIA in 2011). Two chapters were missing at first and added later (commit fc52939). | The AK Press scan in `PDFs/` (253 pages, ClearScan text layer) has never been compared with it. Every other marxists.org text checked against print here had errors: 15 in the *Critique of the Gotha Programme*, about 50 in Rubin, hundreds in *On the Content of Socialism* and *History and Class Consciousness*. The scan suits `compare_with_pdf.py`, as Rubin's and Lukács's did. |
| [The Anarchist Collectives (extract on money and exchange)](../Documents/The_Anarchist_Collectives-money.md)<br>Dolgoff (ed.) | The scanned Free Life edition in `PDFs/` (ABBYY OCR). | No record of how it was converted or checked. Short (about 3,000 words), so a read against the page images would be quick. |
| [Trotsky and Council Communism](../Documents/Trotsky_and_Council_Communism.md)<br>GIC, trans. Lueer | A blog post (leftdis.wordpress.com), the second version of the translation, revised in 2021. | No PDF and no other copy in the repository; the book it was published in (Lueer, 2021) was not compared, nor the Dutch original in *Radencommunisme* (1938). |
| [Workers' Councils and the Economics of a Self-Managed Society](../Documents/Workers_Councils_and_the_Economics_of_a_Self-Managed_Society.md)<br>Castoriadis, trans. Brinton · [comparison with Curtis](On_the_Content_of_Socialism-02_Part_Two.md) | marxists.org's transcription of the 1972 Solidarity pamphlet; one lost bracket restored from the PDF. | Its wording is compared with Curtis's translation at the points where they differ in meaning, but the text was never compared with the pamphlet (the scan is in `PDFs/`). Lower priority: the collection reads Castoriadis in Curtis's translation and keeps Brinton's only to compare. |
| [De la grève sauvage à l'autogestion généralisée](../Documents/De_la_greve_sauvage_a_l_autogestion_generalisee.md)<br>Ratgeb (Vaneigem) | libcom's copy of the French original. | Kept as evidence for the English translation, not as a text of the collection; no check recorded. The 10/18 edition (1974) was not seen. |

## The chapter folders

For the five books in ranks 1 and 2 that have chapter folders, a correction from each `notes/` file was looked for in both the single file and the folder, and was in both. Rank 4 books with folders (*Fundamental Principles*, *Towards a New Socialism*, Pannekoek's *Workers' Councils*) have no listed corrections to test this with.

## What to check next

In order of what it would gain:

1. ***Fundamental Principles*:** read the Markdown against Lueer's PDF, above all the formulas, tables and emphasis, and list the translation's misprints in a new `notes/` file. It is the text the collection is built around.
2. **Pannekoek's *Workers' Councils*:** run `compare_with_pdf.py` against the AK Press scan, as was done for Rubin and Lukács.
3. ***Towards a New Socialism*:** correct and list the eight doubled words, run a spelling check for other misprints, and check the hand-fixed tables and formulas against the PDF.
4. **The *Critique of the Gotha Programme*:** compare with a printed copy of the Progress translation, if one can be reached.
5. ***The Anarchist Collectives* extract:** read against the page images (short).
6. **Rubin's *Essays*:** a pass for punctuation and italics, which the word comparison skipped.
7. ***From Wildcat Strike*** and ***The Society of the Spectacle***: compare with the printed editions (Bratach Dubh 1981; PM Press 2024) if copies can be found.
