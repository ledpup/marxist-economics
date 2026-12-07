# Sources and checks: "Women and the Subversion of the Community"

Notes on the conversion of [Women and the Subversion of the Community](../Documents/Women_and_the_Subversion_of_the_Community.md), the corrections made to it, and the readings kept as printed.

## The copies

| Copy | What it is | Used for |
| --- | --- | --- |
| [PDFs/Dalla_Costa_and_James-Women_and_the_Subversion_of_the_Community.pdf](../PDFs/Dalla_Costa_and_James-Women_and_the_Subversion_of_the_Community.pdf), from [libcom](https://files.libcom.org/files/Dalla%20Costa%20and%20James%20-%20Women%20and%20the%20Subversion%20of%20the%20Community.pdf) | Pétroleuse Press's reprint, part 2 of a series reprinting the book (the cover reads "\| 2"; note 13 adds "[Part I of this series. –Pétroleuse.]"). The essay only, newly typeset (InDesign, March 2010) with a clean text layer. Its page numbers are the PDF's. The text appears to have been taken from a scan by OCR: the misprints below are OCR misreadings ("tin’ way" for "the way", "fli.mge" for "change"). | The repository copy, converted with [scripts/pdf_to_markdown_wsc.py](../scripts/pdf_to_markdown_wsc.py) |
| [The whole book, third edition](https://syllabus.pirate.care/library/Mariarosa%20Dalla%20Costa/The%20Power%20of%20Women%20and%20the%20Subversion%20of%20the%20Community%20%28314%29/The%20Power%20of%20Women%20and%20the%20Subversion%20of%20t%20-%20Mariarosa%20Dalla%20Costa.pdf) (pirate.care) | Falling Wall Press, Bristol, third edition, September 1975: Foreword (July 1975), Publishers' Note, Selma James's Introduction (p. 5), the essay (pp. 21–56, notes pp. 50–56), James's "A Woman's Place" (p. 57). Scanned two pages to a sheet, with a poor OCR text layer. | Checking the reprint: the essay was compared with it word by word |
| [The whole book, "1972 FWP"](https://files.libcom.org/files/2024-05/1972%20FWP%20The%20Power%20of%20Women%20Dalla%20Costa%20and%20James.pdf) (libcom, 2024) | By its name, the Falling Wall Press first edition of 1972. 84 page images with no text layer. | Not used; not examined |

The 1975 copyright page says the book had also been published in Italian, German, French and Spanish. The 1975 Foreword says the first edition was signed by Mariarosa Dalla Costa alone, though she and Selma James wrote the essay together, "as Mariarosa Dalla Costa herself has said publicly many times". The reprint, like the 1975 edition, signs it with both names.

## Conversion

- **Headings.** The reprint sets the four section headings in capitals, the subsections A–C in capitals, and the run-in headings in small capitals. They are written in sentence case, as the 1975 edition sets the section and run-in headings. The 1975 edition numbers the three run-in headings under "The 'political' attack against women" 1., 2., 3.; the reprint's i., ii., iii. are kept. "ESN" (educationally subnormal), set in small capitals, is written in capitals.
- **Breaks.** Where the 1975 edition sets a row of asterisks (before "In recent years…" and before "Here we have only attempted…"), the reprint starts a new page with a drop cap. These are written `---`.
- **Notes.** The reprint prints each note at the foot of its page. They keep its numbering, 1–20, and are collected at the end.
- **Ligatures.** The PDF's text layer gives the letters of a ligature (*Th*, *fi*, *ft*, *ff*) positions out of order, which a converter that sorts by position reads as "Taht", "frist", "cuts of f". The converter keeps the text layer's order.

## Misprints in the reprint, corrected

The reprint's misprints are corrected (in `MISPRINTS` in the converter). "1975" means the 1975 edition has the corrected reading; "sense" means the 1975 scan is unreadable at that point, or it is a spacing or capital the sense settles.

| Printed | Corrected | Page | Confirmed by |
| --- | --- | --- | --- |
| believe the. Fundamental | believe the fundamental | 4 | 1975 |
| profundity, Is precisely | profundity, is precisely | 6 | 1975 |
| organized mid controlled | organized and controlled | 7 | 1975 |
| stand in tin’ way | stand in the way | 10 | 1975 |
| which the Women’s movement | which the women’s movement | 10 | 1975 |
| increase Unless | increase unless | 11 | 1975 |
| psychological lid emotional | psychological and emotional | 13 | 1975 |
| integrity woman | integrity of woman | 13 | 1975 |
| a train, a mi or | a train, a car or | 13 | 1975 |
| where s low percentage | where a low percentage | 16 | 1975 |
| reproduction (if labor | reproduction of labor | 17 | 1975 |
| of the Wage earner | of the wage earner | 18 | sense |
| the (liberation of the-working | the liberation of the working | 18 | 1975 |
| for fli.mge only | for change only | 19 | 1975 |
| a Contradiction which | a contradiction which | 19 | 1975 |
| is in compatible | is incompatible | 21 | 1975 |
| Hut we know | But we know | 21 | sense |
| family winch | family which | 21 | 1975 |
| F or too long | For too long | 22 | 1975 |
| it is too present | it is to present | 23 | sense |
| out-skirts | outskirts | 23 | sense (the 1975 edition breaks the word at a line end) |
| the struggle other husband | the struggle of her husband | 27 | 1975 |
| ourselvs | ourselves | 27 | sense |
| head- shaking | head-shaking | 28 | 1975 |
| Cadillac’s | Cadillacs | 28 | 1975 |
| In my case, nothing | In any case, nothing | 29 | 1975 |
| inflation””the woman | inflation – the woman | 29 | 1975 (a dash; the reprint prints two closing quotation marks) |
| basis .To link | basis. To link | 33 | sense |
| tons Of cotton | tons of cotton | 34 | 1975 |
| based on family which (note 2) | based on a family which | 5 | 1975 |
| form of muni control (note 2) | form of social control | 5 | 1975 |
| Lloyd D. Easton (note 4) | Loyd D. Easton | 6 | 1975, and the editor's name |
| science rtfid control (note 9) | science and control | 12 | 1975 |
| less men””and (note 10) | less men – and | 12 | 1975 (a dash, as at p. 29) |
| articulated by from (note 12) | articulated way from | 16 | 1975 |
| the line geographical (note 14) | the same geographical | 17 | 1975 |
| relative-standardized (note 14) | relatively standardized | 17 | 1975 |
| would have give a pension (note 15) | would have given a pension | 18 | sense (the 1975 scan loses the word at the edge of the page) |
| like capita) at (note 17) | like capital at | 24 | 1975 |
| the goal hikes (note 17) | the goal takes | 24 | 1975 |
| Dietz, Verlag (note 18) | Dietz Verlag | 26 | 1975 |
| p.5 12 (note 18) | p.512 | 26 | 1975 |
| life mid death (note 18) | life and death | 26 | 1975 |
| capital, In replace (note 18) | capital, to replace | 26 | 1975 |
| misunderstanding of bow in (note 19) | misunderstanding of how in | 29 | 1975 |
| Karl Max, Economic *and Philosophic Manuscripts of 1844* (note 20) | Karl Marx, *Economic and Philosophic Manuscripts of 1844* | 29 | 1975 (the italics start at "and" in the reprint) |

## Readings kept as printed

- p. 14: "in which women want to conduct their struggle against men as such": the 1975 edition reads "conduct the struggle". A difference of wording, not a misprint.
- "emotionally-it undermines" (p. 15), "labor power-in the form of millions of men from underdeveloped areas-while" (p. 17): hyphens where dashes are meant. The 1975 edition sets the same, as far as its scan shows.
- "every ablebodied person" (p. 11): so in the 1975 edition.
- "Ivan Illyich" (note 7, p. 7): so in the 1975 edition.
- "Kritik der politischen Okonomie" (note 18, p. 26), without the umlaut: so in the 1975 edition.
- "*Compagna*, the Italian Communist Party organ for work among women" (note 20, p. 30): the 1975 OCR reads "Campagna". The PCd'I's paper for women was *La Compagna*, so the reprint's reading is kept.

## What the comparison could not check

The 1975 scan's OCR is poor, and a few stretches could not be lined up word by word: on pp. 3, 16, 32–33 and 35 of the reprint. Those were read through for misprints but not compared with the 1975 text word for word.
