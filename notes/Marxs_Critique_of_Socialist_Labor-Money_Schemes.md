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
| consumed through the processes of socialised distribution, ie., reproduction | … distribution, i.e., reproduction | 10 | the GIC's *Fundamental Principles*, ch. 9, [on marxists.org](http://www.marxists.org/subject/left-wing/gik/1930/09.htm), the page note 17 cites |
| by expressing value in units of labour-time itself | … in units of labour time itself | 20 | the *Grundrisse* [on marxists.org](https://www.marxists.org/archive/marx/works/1857/grundrisse/ch02.htm), Nicolaus's translation, the Penguin edition note 38 cites: "labour time", as later in the same sentence |

## Readings left uncorrected

| Reading | Page | Why it is kept |
| --- | --- | --- |
| "But this is by no means what Gray had—*goods are to be produced as commodities but not exchanged as commodities* . . .." | 28 | marxists.org reads "what Gray had in mind – goods". The article's quotation drops "in mind"; that is a question of wording, not a misprint |
| Jean Barrot and Francois Martin (note 3) | 37 | The name is François, but English citations often drop the cedilla, and the article spells it so its one time |
| Ibid., 140. (note 51) | 44 | Every other note writes "p." before the page; the omission is the author's style slip, not a wrong word |
| "Like the cells that constitute the living organism" | 14 | Pannekoek's *Workers' Councils* reads "a living organism", both in the AK Press edition note 28 cites ([PDFs/Pannekoek-WORKERS' COUNCILS.pdf](<../PDFs/Pannekoek-WORKERS' COUNCILS.pdf>)) and on marxists.org. A changed word is a question of wording |
| "the further developed shape of the simple value-form" | 29 | "The Value-Form" (Roth and Suchting's translation in *Capital & Class*, which note 50 cites, [on marxists.org](https://www.marxists.org/archive/marx/works/1867-c1/appendix.htm)) reads "the further developed shape (*Gestalt*) of the simple value-form". The article leaves out the German word without marking the omission |
| "All the characteristics of Robinson’s are repeated here" | 32 | Every translation available has "Robinson's labour" (Moore and Aveling on marxists.org; the GIC's quotation of the same passage on marxists.org, "Robinson's labour are represented"). The Penguin edition the article cites (note 55) was not available to check, so the dropped word is not certain |

## Quotations

Each quotation was compared with its source where a copy could be found: on marxists.org, on libcom.org, or in this repository. The only differences of spelling or punctuation found are the three corrected above (in notes 17, 38 and 48); the changes of wording are listed under "Readings left uncorrected".

**Found word for word** (apart from the article's single quotation marks inside its double ones, and its dashes):

- Marx, *Grundrisse* (Penguin, Nicolaus's translation, on marxists.org): notes 34, 38, 39, 42, 44, 46, 57, and the two quotations in note 11. In note 11 "[rather an exchange]" is the article's insertion.
- Marx, *A Contribution to the Critique of Political Economy* (marxists.org): notes 31, 43, 47, and 48 but for the two readings above ("labour", "in mind").
- Marx, *Theories of Surplus Value*, Book III (marxists.org): notes 26, 29.
- Marx, *The Poverty of Philosophy* (marxists.org): note 33.
- Marx, "Reflections" (marxists.org): note 35.
- Marx, "The Value-Form" (marxists.org): notes 50 (but for the omission above) and 51.
- Marx, *Capital*, Volume I, Robinson Crusoe (note 53): word for word with the GIC's quotation of the Penguin text on marxists.org.
- Group of International Communists, *Fundamental Principles* (marxists.org, the pages the notes cite): notes 17 (both quotations), 19, 20, 22, 23.
- Pannekoek, *Workers' Councils* (AK Press): note 28, but for the reading above. "[the worker]" is the article's insertion.
- Authier and Barrot, *La Gauche communiste en Allemagne*, appendix (marxists.org): note 25.

**Not checked**, because the edition or translation the article quotes could not be found:

- Marx, *Capital*, Volumes I to III, in the Penguin translations (notes 12, 13, 40, 41, 49, 52, 54, and 55 but for the reading above). marxists.org has the older translations, whose wording differs throughout.
- Marx, *Critique of the Gotha Programme*, in Terrell Carver's translation (*Later Political Writings*; notes 7 to 9 and 11). The translations on marxists.org and in this repository word it differently.
- Marx, notes on James Mill (Vintage, note 32) and on Adolph Wagner (Carver, note 37): marxists.org has other translations.
- Engels, *Anti-Dühring* (International Publishers, 1939; note 11). The translation on marxists.org words it differently.
- Proudhon, *What is Property?* (Cambridge, note 36). marxists.org has Tucker's translation.
- Dauvé (Jean Barrot) and François Martin, *Eclipse and Re-Emergence of the Communist Movement* (Black & Red, 1974; notes 4, 14, 24, 27). libcom has only the revised edition (PM Press, 2015), which rewrites these passages: the 1974 "were wrong to look for a rational accounting system in labor-time" becomes, in 2015, "a rational accounting system in labour-time would be equivalent to the rule of value without the medium of money".
- The GIC, "Anarchism and the Spanish Revolution" (*International Council Correspondence*, 1937; note 21). marxists.org has a newer translation.
- Pannekoek's 1952 words quoted by Bricianer (note 1), Gerber's book (note 16), Bourrinet's book (note 18), Gray as quoted by Saad-Filho (note 45), and Marx, *Capital*, Volume II, as quoted in note 56 (the GIC quotes the same passage on marxists.org with "money-capital").
