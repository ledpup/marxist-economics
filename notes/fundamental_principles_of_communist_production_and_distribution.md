# Sources and checks: *Fundamental Principles of Communist Production and Distribution*

Notes on [Fundamental Principles of Communist Production and Distribution](../Documents/fundamental_principles_of_communist_production_and_distribution.md): how the Markdown was checked against Hermann Lueer's PDF, the misprints corrected, and the places where the translation differs from the Dutch.

**In short:** the Markdown reproduces the PDF; eleven slips of the conversion were found and mended. 82 misprints in the PDF are corrected. Six translation errors that changed the meaning are corrected too: see [below](#translation-errors-that-changed-the-meaning-corrected). The other translation errors are a question of wording, so they are left as printed and listed.

## The versions

The GIC wrote the first edition in German (1930) and the second in Dutch (1935). Lueer translated the second. The Dutch is therefore the original of this text.

| Copy | What it is | Used for |
| --- | --- | --- |
| [Lueer's English](<../PDFs/FUNDAMENTAL PRINCIPLES OF COMMUNIST PRODUCTION AND DISTRIBUTION.pdf>) (2020) | The edition the Markdown reproduces. Made in Word, 312 pages, with a clean text layer. The copy on [left-dis.nl](https://www.left-dis.nl/uk/GIC_FundamentalPrinciples2ndEd1935.pdf) is the same size to the byte; no later revision was found. | Every word, space, italic, bold, underline and heading |
| [Dutch, 1935](<../PDFs/GRONDBEGINSELEN DER COMMUNISTISCHE PRODUCTIE EN DISTRIBUTIE (1935).pdf>) | The second edition, transcribed by the [Antonie Pannekoek Archives](https://aaap.be/Pages/Transition-nl-Grondbeginselen-1935.html) in modernised spelling, with editors' notes. The site was down, so this is a printout of the [Wayback Machine's copy](https://web.archive.org/web/20171123001048/http://aaap.be/Pages/Transition-nl-Grondbeginselen-1935.html) of November 2017. | Read against the English throughout, section by section |
| [Dutch, 1950](<../PDFs/GRONDBEGINSELEN DER COMMUNISTISCHE PRODUCTIE EN DISTRIBUTIE (1950).pdf>) | The third printing (De Vlam, Amsterdam), a printout of [marxists.org's transcription](https://www.marxists.org/nederlands/documenten/1950/1950gic.htm). It differs from 1935 in wording. | A few doubtful places |
| [Lueer's German](<../PDFs/GRUNDPRINZIPIEN KOMMUNISTISCHER PRODUKTION UND VERTEILUNG (1935).pdf>) | His own translation of the 1935 Dutch, from [raetekommunismus.de](https://raetekommunismus.de/Texte%20Grundprinzipien/GIK%20%20Grundprinzipien%20kommunistischer%20Produktion%20und%20Verteilung%202.%20Aufl%201935.pdf). | The doubtful places |
| [Baker's English](<../PDFs/FUNDAMENTAL PRINCIPLES OF COMMUNIST PRODUCTION AND DISTRIBUTION (1930).pdf>) | A translation of the first edition of 1930, a different text. | Not used |

**The English was made from Lueer's German, or side by side with it.** It keeps the German's phrasing where the Dutch differs, prints "S." for "p." and "NÖP" for "NEP", and several of its errors only make sense as misread German words: *Papiermarken* (paper marks) became "paper stamps", and *Gesellschaft* (society) became "company".

**Not seen:** the 1935 Dutch as printed. The Archives also published page images of it, but the Wayback Machine's copies are all cut off at 1 MiB and don't open. If [aaap.be](https://aaap.be) comes back, they should be saved in `PDFs/`. Until then, a difference from the Dutch means a difference from the transcription.

## How it was checked

- **Words and punctuation:** the PDF's text layer and the Markdown were compared by machine, about 67,000 words and marks in the body and 2,600 in the notes. They match, except for the slips below.
- **Spacing, italics, bold, underlining and headings** were compared the same way, from the PDF's fonts and rules. Letter-spaced words in the PDF are bold in the Markdown, as [AGENTS.md](../AGENTS.md) prescribes.
- **Misprints and translation errors** were found by reading the English against the 1935 Dutch from the first foreword to the literature list, with a spelling check over the whole. Lueer's own foreword has no Dutch to read it against.
- **The chapter folder** was compared paragraph by paragraph with the single file. The two agree, before and after the corrections.

## Conversion slips, mended

| Was | Now | Page |
| --- | --- | --- |
| 6.8%,**7**.1% | 6.8%, 7.1% | 53 |
| serves as** a **measure (a gap in the bold) | serves as a measure (all bold) | 63 |
| va rious | various | 118 |
| "pricing policy",**i**.e., | "pricing policy", i.e., | 141 |
| "responsibility downwards",**i**.e., | "responsibility downwards", i.e., | 236 |
| "c. The agricultural proletariat …" run on to the end of a paragraph | A heading of its own, in chapter 15 and in the contents list | 266 |
| Bold ending inside the brackets of "(STO)" and "(NÖP)" | Bold to the end of the brackets | 290, 299 |
| Three formulas for the payout factor, in LaTeX | Plain text with `<sub>`; each fraction is written on one line with `/` | 176 (two), 183 |

## Dashes, made consistent

The PDF mixes its dashes with no pattern: about 30 spaced en dashes ("labor – and put new ones"), about 80 spaced hyphens ("worldwide attention - from those"; some of these are minus signs or stand in a range of years) and one double hyphen ("democracy-- There"). Two styles can stand in one paragraph. This looks like Word turning some typed hyphens into dashes and not others, not a choice of Lueer's. In December 2026 they were made consistent, by ledpup's decision, in the single file and the chapter folder:

- **Dashes** (93 places) are em dashes with a space either side. A comma, semicolon or full stop printed beside a dash is kept ("for others; — everyone").
- **Ranges** (17 places) have an en dash without spaces, as the PDF already has in "1917–1927": "1917–23", "pages 140–141", "October–December 1927".
- **Minus signs** (3 places) are "−", as in the book's other formulas.

Hyphens that belong to a word are kept, as in "both under- and over-productive" and the German "Geschichts-, Gesellschafts- und Staatstheorie". So is the hyphen for May in the table in chapter 14, where there is no figure. Three section headings changed (11 c, 14 e and 17 f), and with them their anchors; the links to them were updated. The tables below quote the PDF with the dashes it prints.

## Misprints in the PDF, corrected

Corrected in the single file and the chapter folder. "Dutch" is the 1935 edition and "German" is Lueer's. "Sense" means a spacing, a quotation mark or a spelling that the sentence settles.

| Printed | Corrected | Page | Confirmed by |
| --- | --- | --- | --- |
| Edition Soziale Revolution 1985) | Edition Soziale Revolution 1985 | 11 | sense |
| All thoughts based on this. | All thoughts are based on this. | 15 | German ("Davon gehen alle Gedanken aus") |
| A summary of the book published in German | A summary of the book was published in German | 16 | German, Dutch |
| in the German worker's movement | in the German workers' movement | 16 | sense |
| struggle for the worker's councils | struggle for the workers' councils | 16 | sense |
| worker's councils | workers' councils | 19 | sense |
| A, Parvus | A. Parvus | 29 | sense |
| Socialism ) | Socialism) | 29 | sense |
| irreconcilable opposites« | irreconcilable opposites"« | 32 | German |
| Chapter 11 - The abolition | Chapter 12 — The abolition | 38 | the book's own chapter 12, which has this title. The Dutch and German have the same slip (XI) |
| Wirtschaftsorgnisation | Wirtschaftsorganisation | 38 | German |
| Marixist | Marxist | 49 | sense |
| in 1922 – 98. | in 1922 – 198. | 50 | German, Dutch |
| March 27. March 1922 | March 27, 1922 | 54 | German |
| March 27. March 1922 | March 27, 1922 | 54 | German |
| many individual labor power as | many individual labor powers as | 62 | German |
| capitalist system. Guild socialism" is | capitalist system. "Guild socialism" is | 68 | German |
| «a negative system". | »a negative system«. | 71 | German |
| Karl Marx&#96; Ökonomische | Karl Marx' Ökonomische | 71 | sense |
| the Hilferdings "General Cartel" | Hilferding's "General Cartel" | 77 | Dutch |
| Finance Capital, S. 1 | Finance Capital, p. 1 | 77 | sense |
| Wirtschaftrechnung | Wirtschaftsrechnung | 80 | German |
| Bourquin | Bourguin | 80 | German, Dutch |
| Leichter&#96;s | Leichter's | 80 | sense |
| social-democratic worker's movement | social-democratic workers' movement | 84 | sense |
| (S. 334) | (p. 334) | 89 | sense |
| (S. 216) | (p. 216) | 91 | sense |
| (S. 218) | (p. 218) | 92 | sense |
| does anarchism syndicalism propose | does anarcho-syndicalism propose | 95 | Dutch |
| Muller Lehning | Müller Lehning | 97 | German |
| the Hilferding&#96;s "General | Hilferding's "General | 104 | sense |
| because of private owners | because private owners | 107 | German |
| Soviet Union 1917–1927. This work | Soviet Union 1917–1927.) This work | 111 | Dutch |
| like other "commodities. | like other "commodities". | 117 | sense |
| "commodity character of the labor power also | "commodity character of the labor power" also | 118 | German |
| "mine and yours.« | "mine and yours".« | 128 | German |
| socialist community), p. 52f | socialist community, p. 52f | 128 | sense |
| 3,3 hours | 3.3 hours | 132 | sense |
| 3,3 hours | 3.3 hours | 132 | sense |
| Hilferding&#96;s | Hilferding's | 133 | sense |
| program) , p. | program), p. | 137 | sense |
| for him ; he | for him; he | 144 | sense |
| non -working | non-working | 153 | sense |
| real accumulation . ( | real accumulation. ( | 153 | sense |
| "services".This | "services". This | 161 | sense |
| of Varga ". He | of Varga. He | 164 | German |
| Leichter’ solution | Leichter's solution | 166 | sense |
| Gesellschaft, S. 31 | Gesellschaft, p. 31 | 167 | sense |
| S. 65f. | p. 65f. | 168 | sense |
| (F + P) + L | (F + C) + L | 174 | German, Dutch; the book's own notation (C, raw materials) |
| (600 million in "productive" operational units) and 50 million in "public" ones. | (600 million in "productive" operational units and 50 million in "public" ones.) | 175 | German, Dutch |
| "social costs do not fully cover consumption by mixed operational units", but | "social costs" do not fully cover consumption by mixed operational units, but | 182 | German |
| no "loss | no "loss" | 190 | German, Dutch |
| Deutschland", S. 74 | Deutschland", p. 74 | 194 | sense |
| "Planwirtschaftliche Versuche in der Sowjetunion 1917 – 1927 ( | "Planwirtschaftliche Versuche in der Sowjetunion 1917 – 1927" ( | 194 | sense |
| L. Trotzki , | L. Trotzki, | 200 | sense |
| all it's negative | all its negative | 203 | sense |
| circumstances , no | circumstances, no | 206 | sense |
| consumption .« | consumption.« | 206 | sense |
| worker's counsels | workers' councils | 225 | German, Dutch (*Betriebsräte*, *Bedrijfsraden*) |
| V. I. Lenin, How the | V. I. Lenin, “How the | 229 | sense |
| 1917–1927) , p. | 1917–1927), p. | 230 | sense |
| in this first place, it | in the first place, it | 234 | German (*erstens*). The misprint is in marxists.org's copy of Engels, which the book quotes |
| workers..« | workers.« | 234 | sense |
| (June 13), 191, | (June 13), 1917, | 238 | German |
| abolish workers' control | abolish workers' control. | 240 | Dutch |
| und die wirtschaftlicher | und wirtschaftlicher | 240 | German, Dutch |
| passed the following resolution | passed the following resolution: | 243 | Dutch |
| in Hungary . ( | in Hungary. ( | 250 | sense |
| Wage Labor, and Capital | Wage Labor and Capital | 257 | sense |
| there have even been a sharp | there has even been a sharp | 258 | sense |
| De Niewe Weg | De Nieuwe Weg | 259 | German, Dutch |
| peasants choose the side | peasants chose the side | 269 | sense |
| agricule | agriculture | 275 | German, Dutch |
| 0.80 Dollar 1 working hour | 0.80 Dollar per 1 working hour | 282 | German ("0,80 Mark pro 1 Arbeitsstunde") |
| "workers participation" | "workers' participation" | 288 | sense |
| (NÖP) | (NEP) | 299 | the book has "NEP" elsewhere (NÖP is the German abbreviation) |
| Wirtschaftorganisation | Wirtschaftsorganisation | 301 | German, Dutch |
| Rohwoltverlag | Rowohlt Verlag | 301 | German |
| Die ökonomische Grenzen | Die ökonomischen Grenzen | 302 | the book's title |
| Anarcho-Syndikalisme | Anarcho-Syndicalisme | 303 | German, Dutch |
| proletarienne | prolétarienne | 303 | Dutch |

## Translation errors that changed the meaning, corrected

These gave a reader something the GIC did not write. They are questions of wording, which this repository normally leaves as printed; ledpup decided to correct them (December 2026), in the single file and the chapter folder. Italics are the PDF's; bold marks the changed words and is not in the text.

| Page | Printed | Corrected | Dutch, 1935 | How it happened |
| --- | --- | --- | --- | --- |
| 28 (2 a) | the form in which the social mode of production *organizes itself* | the form in which the **capitalist** mode of production *organizes itself* | *de kapitalistische productiewijze* | Already "gesellschaftliche" (social) in Lueer's German |
| 39 (2 d) | The proletarian economy is, in principle, a commodity economy, an economy in kind | … a **goods** economy, an economy in kind | *goederen-productie-systeem*, a system of producing goods | German *Güterwirtschaft*. The English said the opposite of what is meant. It is in a quotation from Varga |
| 44 (2 e) | in exchange for our work, we get as much as is necessary | in exchange for our **labor power**, we get as much as is necessary | *arbeidskracht* | German *Arbeitskraft*. The difference between labour and labour power is the point of the passage |
| 108 (7 b) | The products are not *transferred* by private owners but *transferred* within the community | The products are not ***exchanged*** by private owners but *transferred* within the community | *geruild* | German *ausgetauscht*. The contrast between exchange and transfer was lost |
| 188 (11 c) | the quantity of goods which it has taken *out* of the company | … which it has taken *out* of **society** | *uit de samenleving* | German *aus der Gesellschaft*; *Gesellschaft* is both "society" and "company" |
| 297 (appendix) | The fellow farmer becomes the "central figure" (Lenin) | The **middle peasant** becomes the "central figure" (Lenin) | *middelboer* | German *Mittelbauer*, read as *Mitbauer* |

## Other translation errors

Left as printed. Most are clumsy rather than misleading.

| Page | The English prints | The sense of the Dutch |
| --- | --- | --- |
| 14 | the ideal of state capitalism "rotates with the notions of class struggle" | is overturned along with the old idea of class struggle (German *kehrt sich um*) |
| 15 | "There, the class struggle itself is the actual driving force" | Therefore (*Daarom*) |
| 41 | "tons of steel" | tons of coal (steel in the German too) |
| 62 | "the various activities that it is engaged in its production" | the activities needed to produce them |
| 63 | average working time "remains the dormant pole" | the fixed point |
| 67 | the English labour movement "is an exception" | is apparently an exception |
| 78 | bourgeois economists advanced the science of communism, "unless unintentionally" | even if unintentionally |
| 87 | "the product is **not** available to the workers" | the workers have no right of disposal over the product (weakened in the German) |
| 94 | the Russian Revolution "asked the question" | put the question to anarchism |
| 95 | the lesson "cannot be sufficiently repeated by the tragic development" | the lesson that, as cannot be said often enough, is proved again by the tragic development |
| 105 | "the 'owners' of the products do not change in the flow of goods" | no owners come in between any more |
| 110 | socialist economists "go beyond their fantasies in this very area" | give their fantasies free rein |
| 118 | skilled workers need more "for the next day for the next year" | more than unskilled workers, for the next day, for the next year |
| 144 | a manager "bears personal responsibility for him" | for it, the unit |
| 152 | "wages and prices of money" | money wages and money prices |
| 153 | "privileging the working class, why he wants to tax …" | which is why he wants to tax |
| 156 | "no one can indeed eat with idleness" | no one can make a living by doing nothing |
| 158 | "As long as labor is not the measure of consumption, as long as there is a 'wage', it may be high or low." | As long as labour is not the measure of consumption, there is a "wage", high or low |
| 171 | draw on those with a "higher income" "than those who have been made happy by nutritional physiologists" | not on those made happy by the physiologists (German), or more heavily than on them (Dutch) |
| 176 | "indicating that there are hours available for everyone" | so that each person has available: (the formula follows) |
| 185 | "it is one of the 'lay idea' of capitalism as well as of communism" | it is a layman's idea of both |
| 197 | the political significance "is much more important" | speaks much more plainly |
| 243 | "For every independent movement, the very principle of the life of the councils had been abandoned" | because all independent movement, the councils' real principle of life, had ceased |
| 245 | "the working class was not (and still is!) to be allowed to organize" | was not allowed to organize, and still is not |
| 253 | production control "is guided by the public registration" | is carried out by the public registration |
| 260 | "a farmer of old grist and grain" | a farmer of the old stamp (the German idiom *von altem Schrot und Korn*) |
| 269 | "the Western conglomerate" | the large Western farm |
| 270 | "The agrarian relations of production" keep farm workers apart | the distances in the countryside (*afstandsverhoudingen*). The German has the error too |
| 279 | Russia's new currency, the "Chernovtsy" | the chervonets |
| 279 | "a trillion paper stamps" | a trillion paper marks (German *Papiermarken*) |
| 282 | "0.80 Dollar" per working hour, in a passage reckoned in marks | 80 cents of a guilder. The German has 0,80 Mark |
| 286 | "The *assertion* of the operational organizations" | their holding on to the units (German *Behaupten*) |
| 287 | the state "will have to do nothing with production" | will have nothing to do with production |
| 295 | socialising farming "through soviets and kolkhozes" (and again below) | through sovkhozes, state farms |
| 298 | "a tax of nature" | a tax in kind |
| 300 | "consumer cooperatives" formed by merging the two kinds of cooperative | consumer communes |

## Numbers and dates that differ

Left as printed, except where the misprints table says otherwise.

- **The English is right and the Dutch transcription wrong** in three sums: 227,500 hours for plant no. 2 (Dutch 125.000, chapter 8 d); the factor 1.166 (Dutch 0,166, chapter 10 d); 542 / 650 (Dutch 542 : 600, chapter 10 g).
- The capitalist turn to rationalisation is dated "around 1921", and the new literature on costing "around 1922" (p. 128, and in the German). The Dutch has 1921 and about 1920.
- The land constitution is dated 19 February 1918 (p. 296); the Dutch has 18 February.
- Industry is "almost completely nationalized" in December 1918 (and in the German); the Dutch has December 1919.
- The literature list has Hilferding in the second edition of 1920 (Dutch 1929), and Dobb in 1929 (Dutch 1928).
- A few page references in the notes differ from the Dutch.
- "GIK", the German abbreviation, stands beside "GIC" in some notes. Left as printed.

## What was not checked

- The 1935 Dutch print itself.
- Quotations against the books they are taken from. [fundamental_principles-sources/](../fundamental_principles-sources/README.md) links each one to its original.
- The table of contents printed at the front of the PDF, which the Markdown leaves out.
