# Sources and checks: "Eclipse and Re-emergence of the Communist Movement"

Notes on the conversion of [Eclipse and Re-emergence of the Communist Movement](../Documents/Eclipse_and_Re-emergence_of_the_Communist_Movement.md), the corrections made to it, and the readings kept as printed.

## The copies

| Copy | What it is | Used for |
| --- | --- | --- |
| [The e-book](https://files.libcom.org/files/Dauv%C3%A9,_Gilles;_Martin,_Fran%C3%A7ois_Eclipse_and_re-emergence_of_the_communist_movement.epub), from [libcom](https://libcom.org/library/eclipse-re-emergence-communist-movement) | PM Press's own EPUB of the 2015 edition (ISBN 9781629630557), with the publisher's XHTML. Not kept in the repository. | The repository copy, converted with [scripts/epub_to_markdown_eree.py](../scripts/epub_to_markdown_eree.py) |
| [PDFs/ECLIPSE AND RE-EMERGENCE OF THE COMMUNIST MOVEMENT.pdf](../PDFs/ECLIPSE%20AND%20RE-EMERGENCE%20OF%20THE%20COMMUNIST%20MOVEMENT.pdf), from [libcom](https://files.libcom.org/files/Dauv%C3%A9%20with%20Martin%20-%20Eclipse%20and%20Re-emergence.pdf) | The PDF of the printed book, PM Press, Oakland, 2015 (ISBN 978-1-62963-043-4), 169 pages with a text layer. The PDF's page numbers run one ahead of the book's: printed page *n* is PDF page *n* + 1. Page numbers below are the book's. | Checking the e-book: the converted text was compared with the PDF's text layer word by word |
| [libcom's chapter pages](https://libcom.org/library/3-leninism-ultra-left) | The same edition, one page per chapter, typed in from it. libcom's chapter 4 sets its first paragraphs in bold and runs note 1 into the text as a paragraph of its own; neither is in the book. libcom also has two appendices from earlier editions (the 1973 open letter to a conference in Britain and a letter on violence) that the 2015 book does not print. | Not used |

The book's own history, from its front matter: the texts of chapters 1 to 4 were written in France between 1969 and 1972, published in English by Black & Red (Detroit, 1974) as by Jean Barrot (Dauvé's pen name) and François Martin (the pen name of François Cerutti), and again by Antagonism Press (London, 1997). For the 2015 edition chapters 1 to 4 were much changed, and chapters 5 to 7 were added. Chapter 4, "Leninism and the Ultra-Left", was first drafted for a conference organised by ICO near Paris in June 1969; its earlier versions had sections on labour and value that this edition drops in favour of chapter 5.

## Comparison with the printed book

The converted text and the PDF's text layer were compared as lists of words, leaving out page numbers, running heads and note numbers. The e-book's text is the printed book's: the only differences are words the PDF hyphenates at a line end, and where the notes stand. Where a compound is hyphenated at a line end in print ("non-|workers"), the e-book's reading is kept.

## Conversion

- **Headings.** The e-book sets chapter and front-matter titles in capitals. They are written in the capitalisation of the book's contents page, with the chapter number in the `#` heading ("Chapter 4. Leninism and the Ultra-Left"). Section headings ("1) Party or Council?") are as printed.
- **Notes.** The book prints its notes at the end, numbered afresh in each chapter. They are put at the end of each chapter and labelled `[^<chapter>-<n>]` (`[^4-1]`, `[^preface-1]`); the chapter files drop the prefix. A note of several paragraphs keeps them. Chapter 2's one footnote, an asterisk on "By François Martin", is `[^2-author]`.
- **Alignment.** The dates set flush right under some introductions ("(1997–2013)", "(G.D., 2013)") and the centred lines in chapters 6 and 7 ("← freedom from here to here →", "Capitalism → Communism") are written as ordinary paragraphs.
- **Web addresses.** Written as the book prints them, as links.

## Errors of the e-book alone, corrected

Two addresses that the printed book breaks across a line are split in the e-book's link, so that the end of the address falls outside it. They are rejoined, as the printed book reads (in `EBOOK_FIXES` in the converter).

| E-book | Corrected | Page |
| --- | --- | --- |
| `<http://www.left-dis.nl/uk/lindsob>. htm.` | `<http://www.left-dis.nl/uk/lindsob.htm>.` | 157 (chap. 4, note 1) |
| `(<http://www.left-dis>. nl/uk/consoc.htm)` | `(<http://www.left-dis.nl/uk/consoc.htm>)` | 159 (chap. 5, note 8) |

## Misprints in the book, corrected

The same in the e-book and the printed book; corrected in `MISPRINTS` in the converter. The text was checked for misprints with a spelling checker and by reading the words it flagged, not proofread line by line.

| Printed | Corrected | Page | Confirmed by |
| --- | --- | --- | --- |
| In this topsyturvy world | In this topsy-turvy world | 11 | sense |
| correct understanding will comes | correct understanding will come | 131 | sense |
| (Regrettably, van den Linden | (Regrettably, van der Linden | 157 | the same note, a sentence before: "Marcel van der Linden" |
| François Cerruti (pen name | François Cerutti (pen name | 162 | chapter 2's footnote: "François Martin was the pen name of François Cerutti" |

## Readings kept as printed

- "acamedic pundits" (chap. 6): a play on the preface's "*Acamedia* would be a better word" (note 3 to the preface).
- "the influence Socialisme ou Barbarie exerted": libcom's "What SoB s a group" is libcom's error; the book reads "What SoB as a group".
