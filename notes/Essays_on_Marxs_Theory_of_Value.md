# Sources and checks: *Essays on Marx's Theory of Value*

Notes on the conversion of [Essays on Marx's Theory of Value](../Documents/Essays_on_Marxs_Theory_of_Value.md), the corrections made to it, and the readings kept as printed.

## The copies

| Copy | What it is | Used for |
| --- | --- | --- |
| [marxists.org](https://www.marxists.org/archive/rubin/value/index.htm) | The Samardžija and Perlman translation, transcribed from the Black and Red edition (Detroit, 1972) by Sally Ryan (1999) and J.L.W. (2008), proofed by Chris Clayton (chapters 1–16) and J.L.W. (chapters 17–19). 22 pages: the Introduction, the introductions to Parts I and II, and the nineteen chapters. It does not include Perlman's introduction. | The text, joined with [scripts/mia_book_to_markdown.py](../scripts/mia_book_to_markdown.py) |
| [PDFs/ESSAYS ON MARX'S THEORY OF VALUE.pdf](../PDFs/ESSAYS%20ON%20MARX'S%20THEORY%20OF%20VALUE.pdf), from [libcom](https://libcom.org/article/essays-marxs-theory-value-isaak-rubin) | A scan of the Black Rose Books printing (Montreal, D13; first printing 1973, this the fourth, 1990), with an OCR text layer. 301 pages: cover, front matter, Perlman's "Introduction: Commodity Fetishism" (pp. ix–xxxviii), a note "About the Author" (p. xxxix), the title page of the 1928 Russian edition (p. xl), and Rubin's text (pp. 1–275). Blank pages are left out of the scan. | The authority for the text: compared with the transcription word by word |
| [archive.org](https://archive.org/details/essaysonmarxsthe0000isaa) | A scan of the Black and Red edition, 1972. Lending only. | Not used |
| [libcom](https://libcom.org/article/commodity-fetishism-fredy-perlman) | Perlman's introduction, posted in 2006 as from the Black Rose edition: an OCR text with its italics, notes and signature ("Fredy Perlman, Kalamazoo, 1968"). libcom's PDF of it is a Word document made from the same text. | Perlman's introduction |
| [marxists.org, Fredy Perlman Archive](https://www.marxists.org/reference/archive/perlman-fredy/1968/commodity-fetishism.html) | Perlman's introduction, from RevoltLib (2021). Italics and the signature are lost; misreadings such as "Fconornics". | Compared, not used |
| [The Anarchist Library](https://theanarchistlibrary.org/library/fredy-perlman-commodity-fetishism-an-introduction-to-i-i-rubin-s-essay-on-marx-s-theory-of-valu) | Perlman's introduction, taken in 2010 from a page at San Diego State University (www-rohan.sdsu.edu/~rgibson). The same text as RevoltLib's, with editorial additions such as "Anarchy [sic]" and misreadings such as "Robin's italics". | Compared, not used |

All three copies of Perlman's introduction were made by OCR from the printed book, each with its own misreadings; libcom's is used because it alone keeps the italics. The Black Rose printing is taken to have the Black and Red text: the transcription, made from Black and Red, differs from it only in the transcription's own errors listed below.

## How it was checked

[scripts/compare_with_pdf.py](../scripts/compare_with_pdf.py) aligned the transcription's words with the scan's text layer, chapter by chapter, first the body and then the notes (which the book prints at the foot of each page). It compared words only, in lower case and without accents, hyphens or apostrophes. Of about 1,100 differences, most were the scan's misreadings ("die" or "tire" for "the", "011" for "on", "tilings" for "things"). The script sorted out those the rest of the book's usage favours, and those where one real word stands for another; every one of these was read, and those still in doubt (about 60) were checked against the page images. A second pass listed words where the scan has an accent the transcription lacks.

That comparison ignores italics, so they were checked separately, in Rubin's text and in Perlman's introduction. The scan's text layer names its fonts, which say which words are italic. Its words were aligned with ours, once for the body and again for what was left over (mostly the notes, which the book prints at the foot of each page), and every place where the two disagreed, about 345, was looked at on the page images. Where the text layer was wrong (mostly short words such as "of" and "the" beside an italic phrase) our text was kept. The changes are listed under "Italics" below.

Punctuation was checked last, in Rubin's text and in Perlman's introduction, notes included. The scan was read a second time by another OCR engine (the one built into Windows), so that there were two independent readings of the page. The corrected text was aligned with each, and at each of its 126,000 gaps between words the punctuation, hyphens and dashes were compared; all but about 850 gaps could be compared with at least one of the two readings. About 390 places where the scan's text layer disagreed with our text were looked at on the page images. So were 86 of the likeliest places where only the Windows reading disagreed: our text was right in all of them, so errors that our text shares with the scan's text layer should be rare. Capitals, paragraph breaks and the places of the footnote markers were compared too. The corrections are listed under "Punctuation" below. After them the comparison was run again, and what was left was the OCR's misreadings (mostly commas read as full stops), specks on the page, and the corrections of misprints.

Not checked: the punctuation of the 850 gaps that neither reading covered, mostly in formulas, tables and garbled words, beyond a look at those where the marks seemed to differ; the italics of words that could not be aligned, though the longer italic phrases among them were looked up one by one; and readings where the scan's text layer and the transcription happen to share an error. The book has not been read through for its own misprints; those below were found during the comparisons and by a spelling check.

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
| Duncker and Humbtot | Duncker and Humblot | 53, note |
| *Theorien uber den Mehwert* | *Theorien über den Mehrwert* | 55; 113, note |
| (Literatunoye nasledie, Literacy Legacy, Vol. II, Russian translation, 1908, pp. 163-4). | *(Literaturnoye nasledie, Literary Legacy, Vol. II; Russian translation, 1908, pp. 163-4).* | 56 |
| is erroneous. The equilibrium of labor [allocation] | is erroneous. The aim of this theory is to discover the laws of equilibrium of labor [allocation] | 67 |
| (Marx's italics.) 6 | (Marx's italics.) | 73, note (the next note's number) |
| (C., I, p. 801 italics by I.R.) | (C., I, p. 80; italics by I.R.) | 82 |
| Duncker Br Humblot | Duncker & Humblot | 85, note |
| *Teoriya tsennosli i Rikardo* | *Teoriya tsennosti i Rikardo* | 103, note |
| the quantitive, but above all the qualitive (social) | the quantitative, but above all the qualitative (social) | 105 |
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

Found later, during the italics check:

| marxists.org | Printed (restored) | Page |
| --- | --- | --- |
| [-Translators) | [-*Translators*] | 6, note |
| *stoimosli* | *stoimosti* | 27, note |
| *Werttheoreriker* | *Werttheoretiker* | 48, note |
| *Khozyaisrvo i Tsena* | *Khozyaistvo i Tsena* | 49, note |
| Hammacher, Emit, *Das philosophisch-okonomische System* | Hammacher, Emil, *Das philosophisch-ökonomische System* | 53, note |
| (Kapital, 1, 1867 (four times) | (Kapital, I, 1867 | 112, 115, 117, 148 |
| (C., I, P. 74) | (C., I, p. 74) | 139 |
| (C.,.I p. 440) | (C., I, p. 440) | 170 |
| the market-value itself' | the market-value itself" | 178 |
| (C., III, p. 1931) | (C., III, p. 193) | 185 |
| 2% hours (four times) | 2¾ hours | 188, 190, 198 |
| from 2% to 254 hours | from 2¾ to 2½ hours | 190 |

**Accents.** The transcription drops the umlauts and accents the book prints. Restored, each checked against the scan: Böhm-Bawerk (24 times), *Theorien über den Mehrwert* (24 times), *Archiv für Sozialwissenschaft* (pp. 102, 106), *Zeitschrift für* (p. 153), *Braun's Archiv für* (p. 181), *Über die Bedingungen wirtschaftlicher Thätigkeit* (p. 132), *Intensität* (p. 133), *Über das Verhältnis von Wert und Preis im ökonomischen System* (p. 177), corvée (p. 18), vis-à-vis (p. 80), *Grundsätze* (p. 92), *Sämtliche Werke* (p. 126), *Erläuterungen* (p. 131), Rätebund (p. 272).

**Tables.** marxists.org sets the tables' column heads in bold; the book doesn't, and a Markdown table's header row is bold anyway, so the `**` are dropped.

**Markup.** *Kritik der Politischen Oekonomi*e (p. 39, note): the italics are closed after the word.

## Italics

**Citations.** In the body the book sets a citation in brackets in italics throughout, "*(C., I, p. 102)*", "*(Ibid.)*", "*(p. 27)*"; the transcription mostly had them in roman, or only half in italics. About 130 are restored and not listed. In the notes the book italicises only the title or "*C.*", and Perlman's introduction sets its citations in roman; both are left so.

**Restored** (roman in the web copies, italic in the book):

| Page | Words |
| --- | --- |
| ix–xviii (Perlman) | choose (ix); Economics (xi); per se (xii); human sense activity (xiv); goal (xvi); "restoring human society" (xviii) |
| xxii–xxvi (Perlman) | Capital (xxii, note; xxiv); "The less you are" (xxvi) |
| 3–21 | A Contribution to the Critique of Political Economy (3, note); "by means of" (14); social (15, 16); people (16, 19); commodity owners (18); virtue (20); technical function, social function, people, things (twice) (21) |
| 26–39 | C. (26, note); Teorii pribavochnoi stoimosti (27, note); social, technical (twice each) (28); economic (twice), various (three times), commodity-capitalist (30, note); categories, types (31); A Contribution to the Critique of Political Economy, capitalist, different (31, notes); types (34); functions (35, 36, 38); categories (36); Kritik der (37, note); function, form (38); (tr.) (38, note); technical role, social form (39); Capital (39, note) |
| 43–53 | forms (43); Ricardo und Marx als Werttheoretiker; eine Kritische Studie (48, note); Khozyaistvo i Tsena (49, note); (tsennost) (three times, 51); Das philosophisch-ökonomische System des Marxismus (53, note) |
| 66–92 | "abstract and socially necessary" (66); social form (67); "social form" or "social function" which the product of labor fulfills as a connecting link between dissociated commodity producers (68); kind (71); private exchange, exchange value (73); value (twice), labor (74); a posteriori (79); sui generis, Philosophie des Geldes, Karl Marx and the Close of his System (84, notes); e.g. (twice, 85); qualitative (86); Capital (87); Op. Cit. (92, note) |
| 100–122 | "commodity society" (100); Kratkii kurs ekonomicheskoi nauki (103, note); Die Marxsche Mehrwerttheorie (104, note); Capital (105, note); is, (predstavlyat') (111); form, substance; "the form of value" (112); (Wertform) (112, note); Sbornike (113, note); obshchestvennykh znanii, Nauchnom Obozrenii (114, notes); "the 'value form' is" (114); "this system of" (120); substanzlosen Schein (121, note); substanzlosen (122, note); "the magnitude of value" (122) |
| 126–148 | causal (126); Op. Cit. (133, note); Grunberg's (134, note); "exchangeable values" (138); material (139); C. (139, note); Loc. Cit. (140, 145, notes); private (141); besondere (142, note); general, social (146) |
| 156–185 | intensity (156); qualified, simple, special development (159); average (160); Zur Geschichte der Werttheorie in England (162, note); This is why (163); equilibrium among different forms of labor (164); average (twice), individual, unreproducible (twice), productive, Op. Cit. (twice) (166, notes); Op. Cit. (168, note); cause, changes (170); one (175); socially-necessary labor (177); "in England" (177, note); productivity of labor, social needs (185) |

**Removed** (italic in the web copies, roman in the book): "human *being*" (xv), "structure of *human* society" and "human *title*" (xviii); "social *and* historical" (2); commodity owners (18); "social *or* functional *existence*" (31); "exceptionally (51); "exchange *value*" (112); "*The* social form *of commodities and the* form of value (Wertform), *or* form of exchangeability" (115); Wertgegenstandlichkeit (135); "abstract, *or* abstract-universal" (139); equilibrium among the different forms of labor (164, the first of the two places); "at *a* given level" (172); "higher *or* lower" (177); Under the Banner of Marxism (185, note); 2¾ (188, 190, 198); "want *to* find" (216); "p." (273, note).

**Not followed.** The book sets chapter numbers ("*Chapter One*") in italics; Markdown headings here are plain.

## Punctuation

Errors in the web copies, corrected to the printed reading.

**Text out of order** (p. 31). marxists.org has "separated particular forms and *types* of production [note 2] Marx analyzed these relations among people in a capitalist society types of production relations in the following sequence". The book has "separated particular forms and *types* of production relations among people in a capitalist society.[note 2] Marx analyzed these types of production relations in the following sequence."

**Words run together**, mostly where a page of the book ends: people.We (10); valueand (82); politicaleconomy (90); directlyenter (96); thestate (101); literaturedirected (111); variouspassages (113); Aworking (114); propertieswhich (116); theform (117; 121, note); productsof (127); labor,we (131); alwaysaccompanied (132); isnot (136); mentionedearlier (142, note); laborbut (146, note); valuedialectially (147); denMehrwert (156, note); labortime, for labor-time (157); characteristicof (158); isa (159); twopairs (160); ofqualification (164); profession,among (165); Smith,was (166, note); andthe (180); besmaller (181); theory,Campbell (xxxi, libcom).

**Wrong words and signs:**

| Web copy | Printed (restored) | Page |
| --- | --- | --- |
| Korac (three times) | Korać | xviii |
| etc. ^the horizontal coordinates) | etc. (the horizontal coordinates) | 214 |
| / means 100,000 units, // means 200,000 | *I* means 100,000 units, *II* means 200,000 | 214 |
| the rate of surplus value *~;* | the rate of surplus value m/v; | 238 |
| That\\ the latter | That the latter | 258 |
| in Volume II, part II | in Volume II, Part II | 39, note |
| they mUst take | they must take | 80 |
| Karl Liebkneckt | Karl Liebknecht | 162, note |
| production." it is known | production." It is known | 210 |
| 36.11 pounds - tr] | 36.11 pounds—*tr.*] | 201, note |
| i ne-proizvoditel'nom trade | i neproizvoditel'nom trude | 272, note |

**Dashes.** The web copies write the book's long dash as a spaced hyphen, " - ". It is an em dash here, in about 165 places, each found on the scan, and has a space either side throughout. The book spaces its dashes in Perlman's introduction and closes them up in Rubin's text ("connecting people—the role of", on the first page of chapter 4); Rubin's are spaced here by ledpup's decision, because they are easier to read. In four places the spaced hyphen stood for a plain hyphen, which is restored: self-understood (42), commodity-capitalist society (141), socially-equal and physiologically-equal (155). The minus signs in "m = C - c - v = C - (c + v) = C - k" (237) stay as they were.

marxists.org also often sets the long dash as a bare hyphen, so that it can't be told from a real one ("abstract labor-value-production price-distribution of capital" for four separate terms). These are em dashes now too, in about 45 places: pp. 6, 91, 175, 178, 189, 190, 203, 218, 224, 226, 231, 235, 237, 249, 250, 252, 258, 260, 262, 266 and 272. In the formulas C-M-C and M-C-M the hyphens are kept. A dash was missing altogether at "wage-labor — he calls it" (xv) and "the product of labor — the form which" (xxiv), and one was added at "the given *sphere of production* and to the individual products" (202).

**Marks changed or restored:**

| Page | Corrected text |
| --- | --- |
| xi | traditional economics?" (closing quotation mark); not merely Samuelson's: and it clearly (was ;); the merits ..." (was ') |
| xii–xiii, notes | Chicago Press, 1964; *Manuscripts of 1844*, New York (each had a full stop for the comma) |
| xiii | Hegel "confirms (had a stray ]); *apparent* criticism." (was ') |
| xx, xxv, notes | 1963, p. 191; Irwin, Inc. (each had a full stop for the comma) |
| xxvi | the exchange of things; the relation (was :); of capital"; the "personification; *Manuscripts of 1844* (note; had a stray ') |
| xxvii | per annum . . ." |
| xxix | the material environment; it takes (was :) |
| xxxiii, notes | *Ibid.*, p. 133; *Ibid.*, p. 37 |
| xxxiv | life of the epoch, by determining; carried out" |
| xxxv–xxxvi | *Das Kapital* (1867); does not exist'" (was "') |
| xxxviii | among producers; mutual (was :); of their labor; the connection (was ,); material production; 'reification' (was :) |
| 3, 50, 73 | commodity-capitalist |
| 3, 26, notes | Chicago, Charles Kerr (had ,.); Research)," (was ):") |
| 16 | Volume III, Part 2 |
| 31 | capitalist society. (full stop) |
| 36–41 | C., III, p. 269; *Ibid.*, p. 54; Vol. III, p. 383; C., III, p. 323; Cf., C., I; C., I, p. 129; *(Ibid.)* (commas and full stops) |
| 42 | p. 201; Theorien (was ,) |
| 48, 98, 102 | Marx's system. / probably indispensable. / commodity producers. (full stops) |
| 52 | (p. 25) |
| 79, 109, 130, 135, 143, 172 | *(C., I* (was *(C, I*) |
| 94, 103, notes | (Russian edition, 1918, p. 23). (had a full stop for the comma, and no bracket); Theory of Value and Capital], (was )) |
| 119 | "reified" form, i.e., value (was ?) |
| 128 | present the problem; these are (was ,) |
| 141, note; 144; 148 | (C., I, p. 197); (C., I, p. 67); 1875, p. 29 |
| 145, 153, notes | K. Marx, "Introduction; that "labor for Marx (was ') |
| 147, 183 | abstractly-general; the socially-necessary |
| 163, 168, notes | p. 210 (was P·); Böhm-Bawerk, *Op. Cit.* |
| 175–182 | market-value, with a hyphen, eight times where the book has it (it has "market value" elsewhere); socially-necessary (177, note) |
| 179, note; 181 | I.R.) (was I.R..)); *power of labor.* In (full stop) |
| 188, 213, notes | 451-452; N. Shaposhnikov |
| 189 | an *equilibrium amount*, which |
| 227, 230, 231 | rates and to establish (had a stray '); K and K<sub>1</sub>, then; p. 152), (was }) |
| 251, 263, 265 | The first theory; p. 389); from products created (each had a stray ', " or /) |

**Paragraphs.** Seven breaks that the book doesn't have are closed: at "And, since the prevailing mode" (xxxiv), "In another place", "Ganilh is quite right" (set as a block quotation), "Ganilh is right" and "The form of value is supplemented" (121–122), "4) The economic interpretation" (198), and "This price 'stabilizer'" (251).

**Spacing** is made regular and not listed: footnote markers stand against the word before them, with a space after; ". .." is "..."; page references have a space after "p.".

**Not settled.** Three semicolons in lists look like colons on the page: "a social product; 2)" (127), "other branches; on this, see below" (175) and "among the peasants; 3)" (186). Their neighbours in the same lists are semicolons and the type is worn, so the transcription's semicolons are kept.

## Perlman's introduction: errors in libcom's text, corrected

libcom's text was compared with the scan's pages ix–xxxviii in the same way, by `compare_with_pdf.py`; every word the two disagree on that was not plainly the scan's misreading was checked against the page images. A second pass listed the places where libcom and the scan's text layer differ in capitals or in the punctuation after a word; the plausible ones were checked against the images too. The printed reading is restored. "Note" marks a footnote on that page.

| libcom | Printed (restored) | Page |
| --- | --- | --- |
| economy ties precisely | economy lies precisely | xi |
| after a"disciplined study" | after a "disciplined study" | xi |
| a historically sperific mode | a historically specific mode | xii |
| state power, liege confirms … and lie explains | state power, Hegel confirms … and he explains | xiii |
| my *self loss* | my *self-loss* | xv |
| p. 28 1. (italics in original) | p. 281. (Italics in original) | xv, note 17 |
| *lbid.*, p. 3 | *Ibid.*, p. 3 | xvi, note 20 |
| his own mind ." | his own mind." | xx |
| to the philosophers ", | to the philosophers", | xxii |
| relations among people lake the form | relations among people take the form | xxiii |
| Thus When Marx | Thus when Marx | xxv |
| surplus labor: the capitalist | surplus labor; the capitalist | xxv |
| labor-lower; the labour-power | labor-power; the labor-power | xxv |
| KarI Marx | Karl Marx | xxvi, note 50 |
| Ihe means of production | the means of production | xxvii |
| into idiocy ", | into idiocy", | xxvii |
| Random Housc | Random House | xxviii, note 57 |
| the material rnvnonmcnt | the material environment | xxix |
| it is the fact that most critics | it is this fact that most critics | xxix |
| Scott. Foresman | Scott, Foresman | xxx, note 63 |
| *Traite d'Economie politique* … mathematiques de la theorie | *Traité d'Économie politique* … mathématiques de la théorie | xxx, note 64 |
| drawn front; i.e. fiat it assumes; a determine social-economic context | drawn from; i.e. that it assumes; a determined social-economic context | xxxi |
| whereas. of course | whereas, of course | xxxiv |
| the epochs | the epoch | xxxiv |
| labor-tune | labor-time | xxxiv |
| *Economics*. Vol: XX, Aug., 1906 , reprinted | *Economics*, Vol: XX, Aug., 1906; reprinted | xxxiv, note 80 |
| probably he compared; labor theory of valor'; I867; assumptions arc relaxed | probably be compared; labor theory of value'; 1867; assumptions are relaxed | xxxv |
| become scarce ... the labor theory | become scarce ... The labor theory | xxxv |
| the third Volume of *Capital* | the third volume of *Capital* | xxxvii, note 91 |
| capilals; Ruhin's conclusion | capitals; Rubin's conclusion | xxxviii |
| *Fredy Perlman* / Kalamazoo / 1968 | *Fredy Perlman* / *Kalamazoo* / *1968*, all in italics | xxxviii |

Also: libcom reads the ligature in "of" before some words as an apostrophe ("of' the producer"); the 15 are corrected. Three page references had a space before the closing bracket ("(Rubin, p. 3 )").

In libcom's copy the marker of note 29 (p. xviii, after "*human title* …") is plain text, "29"; it is restored as a footnote. The text's own enumerations, "(1) … (2)", stay as they are.

Found later, during the italics check: "in one particular (*i.e.*, (that it assumes" has a bracket too many; the book has "(*i.e.*, that it assumes" (p. xxxi).

The introduction's punctuation was later compared with the page again, with Rubin's; the corrections are under "Punctuation" above. libcom writes ellipses "..." where the book prints spaced points ". . .", as the Rubin text from marxists.org mostly does; they are kept.

## Misprints in the book, corrected

| Printed | Corrected | Page | Confirmed by |
| --- | --- | --- | --- |
| Capitalists use power "not political or theocratic rulers" | Capitalists use power "not as political or theocratic rulers" | 50 | Marx, *Capital*, III, p. 881, which the sentence quotes; Rubin quotes the same passage in Chapter Two with "as" ("and not as political or theocratic rulers as under earlier modes of production"). marxists.org has "as" |
| Grunberg's *Arhiv fur die Geschichte* | Grunberg's *Archiv fur die Geschichte* | 134, note | The journal's title |
| *Sozialwissenschaftliche erläuterungen* | *Sozialwissenschaftliche Erläuterungen* | 185, note | Diehl's title; a German noun |
| *Die Wertlehre bei Marx und Lasalle* | *Die Wertlehre bei Marx und Lassalle* | 185, note | Grigorovici's title |
| Bottomore and Rubell, *op. cit.* | Bottomore and Rubel, *op. cit.* | xxix, note 62 (Perlman) | Perlman's notes 14, 23 and 28, which name the same editor Rubel |
| rents and royalities | rents and royalties | xxxvi (Perlman) | The sense alone; the passage quotes Samuelson's *Economics*, which was not checked |
| "transcient and objective reflex" | "transient and objective reflex" | 11 | The spelling; the book quotes *Capital*, which was not checked |
| (constant and variable, fixed and circulating, examined | (constant and variable, fixed and circulating), examined | 38 | The bracket is never closed; the sense alone |
| C., III, pp 824-5 | C., III, pp. 824-5 | 39 | The book's other references |
| *seztende* | *setzende* | 69 | The German word |
| pp. 22-23. | pp. 22-23). | 87, note | The bracket is never closed |
| *dvernih grekov* | *drevnih grekov* | 88, note | The Russian word (древних, "of the ancient"), two letters transposed |
| der Marxchen Oekonomie | der Marxschen Oekonomie | 93, note | The spelling elsewhere in the notes |
| *(C, I, p. 36)* | *(C., I, p. 36)* | 106 | The book's other references |
| are, thus, one and the same *(Kapital* | are, thus, one and the same" *(Kapital* | 115 | The quotation is never closed |
| politicheskoi ekonimii | politicheskoi ekonomii | 114, note | The spelling elsewhere in the notes |
| No. 2, p. 337. | No. 2, p. 337). | 114, note | The bracket is never closed |
| *Volkswirtschaft und Besteurung* | *Volkswirtschaft und Besteuerung* | 131, note | The same title on p. 185, note |
| *ekonmisty na Zapade* | *ekonomisty na Zapade* | 134, note | The same title on p. 94 |
| in a given proportion. with all other | in a given proportion, with all other | 142 | The sense alone |
| to derive value dialectially | to derive value dialectically | 147 | "dialectically", in the same phrase on p. 136 |
| Wilhelm Liebkneckt | Wilhelm Liebknecht | 162, note | The spelling elsewhere in the same note |
| Leipzig; F. Meiner | Leipzig: F. Meiner | 185, note | The same reference on p. 131, note |
| equilibirum | equilibrium | 215 | The spelling |
| will, in the last analysis, determined the average value | will, in the last analysis, determine the average value | 179, note | The sense: "will" needs the infinitive |
| to VI—i.e.. to 600,000 | to VI — i.e., to 600,000 | 218 | The book's other uses of "i.e.," |
| Tugan-Baronovskii | Tugan-Baranovskii | 236 | The spelling elsewhere in the book |

The web copies had already corrected these misprints without saying so, and their readings are kept: ususally (18), divison (51), distrub (86), dispproved (201) and "diagram No: 3" (220) in Rubin's text; in Perlman's, a missing full stop after "the habit of everyday life" (xxiii), and commas missing after a title or the word before it in the notes on pp. xiv ("editors, *Karl Marx*"), xvii ("*Manuscripts of 1844*, New York") and xxii ("*The Marxists*, New York").

## Readings kept as printed

- **Missing umlauts in some notes.** The book prints "Uber den Subjektivismus" and *Archiv fur Sozialwissenschaft* (p. 87, note), *Uber die Elemente der politischen Oekonomie* (p. 133, note), and Grunberg's *Archiv fur* (p. 134, note) without umlauts, though it prints them elsewhere. These are kept.
- **The headings** follow the book's table of contents ("Chapter One. Objective Basis of Commodity Fetishism"); the book sets them in capitals over two lines. The tables keep the book's own headings, in capitals where it sets them so.
- **An odd quotation mark** (p. 97): "social only because it takes the form of abstract universal labor," i.e., the form of equalization with all other forms of labor" *(Critique, p. 30)*. One mark is missing or one is too many; which can't be told from the page.
- **"approximately *IV* i.e., at the price of 2 roubles"** (p. 214) has no comma after *IV*, though the next such sentence has.
- **marxists.org's header lines** (Published, Translated, Transcribed, Proofed, HTML Markup) are kept at the top of the text, as the source prints them, including its misspelling "Gosudasrstvennoe".
