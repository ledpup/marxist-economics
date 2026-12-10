# Sources and checks: "Marx’s critique of socialist labor-money schemes and the myth of council communism’s Proudhonism"

Notes on the conversion of [Marx’s critique of socialist labor-money schemes and the myth of council communism’s Proudhonism](../Documents/Marxs_Critique_of_Socialist_Labor-Money_Schemes.md), the corrections made to it, and the readings kept as printed.

## The copies

| Copy | What it is | Used for |
| --- | --- | --- |
| [libcom.org](https://libcom.org/article/marxs-critique-socialist-labor-money-schemes-and-myth-council-communisms-proudhonism-david) | The article as posted on libcom on 23 January 2013, with libcom's one-sentence introduction. It ends "Taken from:" the Marxist-Humanist Initiative's page, where the article first appeared. | The repository copy, converted with [scripts/libcom_to_markdown.py](../scripts/libcom_to_markdown.py) |
| [PDFs/MARX'S CRITIQUE OF SOCIALIST LABOR-MONEY SCHEMES AND THE MYTH OF COUNCIL COMMUNISM'S PROUDHONISM.pdf](<../PDFs/MARX'S CRITIQUE OF SOCIALIST LABOR-MONEY SCHEMES AND THE MYTH OF COUNCIL COMMUNISM'S PROUDHONISM.pdf>), libcom's attachment | A print of the libcom page made in Word on 14 August 2014 (44 pages; its links point to the page's older address, libcom.org/library/…). Page numbers below are the PDF's. | Checking the conversion: compared with it word by word |
| [Marxist-Humanist Initiative](http://www.marxisthumanistinitiative.org/alternatives-to-capital/marx%E2%80%99s-critique-of-socialist-labor-money-schemes-and-the-myth-of-council-communism%E2%80%99s-proudhonism.html) | The original publication | Not examined |

The PDF is not an independent witness: it was made from the same web page, so it repeats the page's misprints. The two agree word for word but for one word, at PDF page 21: the PDF has "it could not affect the social equalization", and the web page now has "effect", the sense the passage needs (to bring about the equalization). The web page was evidently corrected after 2014; the repository follows it.

## Conversion

- **Headings.** libcom sets the five section headings as bold paragraphs. They are written as `##` headings.
- **Notes.** libcom's footnotes (57) keep their numbering. The marker follows its word, without the space the page leaves before it.
- **"Taken from:".** libcom's closing line naming the original is moved into the front matter (`first_published`).

## Misprints, corrected

"Sense" means the text alone settles it.

| Printed | Corrected | Page | Confirmed by |
| --- | --- | --- | --- |
| Dauve asserted | Dauvé asserted | 3 | sense: the article spells the name Dauvé everywhere else |
| Dauve writes | Dauvé writes | 13 | as above |
| they are general social labor, in other words | they are general social labour, in other words | 28 | Marx, *A Contribution to the Critique of Political Economy*, ch. 2, [on marxists.org](https://www.marxists.org/archive/marx/works/1859/critique-pol-economy/ch02b.htm) (the Ryazanskaya translation, which the article cites in the International Publishers edition): "labour", as everywhere else in the quotation |
| *Endnotes 1. [Available online: http://endnotes.org.uk/articles/8]*, all in italic (note 2) | *Endnotes 1*. [Available online: …] | 37 | sense: the page's markup opens a second `<em>` where it should close the first, so the italic runs to the end of the note; the PDF prints it so |
| Phillipe Bourrinet (note 18) | Philippe Bourrinet | 41 | the same note spells it Philippe a line earlier |

## Readings left uncorrected

| Reading | Page | Why it is kept |
| --- | --- | --- |
| "But this is by no means what Gray had—*goods are to be produced as commodities but not exchanged as commodities* . . .." | 28 | marxists.org reads "what Gray had in mind – goods". The article's quotation drops "in mind"; that is a question of wording, not a misprint |
| Jean Barrot and Francois Martin (note 3) | 37 | The name is François, but English citations often drop the cedilla, and the article spells it so its one time |
| Ibid., 140. (note 51) | 44 | Every other note writes "p." before the page; the omission is the author's style slip, not a wrong word |
