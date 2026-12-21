# Sources and checks: *History and Class Consciousness*

Notes on the conversion of [History and Class Consciousness](../Documents/History_and_Class_Consciousness.md), the corrections made to it, and the readings kept as printed.

## The copies

| Copy | What it is | Used for |
| --- | --- | --- |
| [marxists.org](https://www.marxists.org/archive/lukacs/works/history/index.htm) | Rodney Livingstone's translation, its header giving the Merlin Press edition, 1967. The 1967 preface, the 1922 preface, and seven of the eight essays, each essay on its own page with its notes. It has no translator's note, no notes to the 1967 preface, no "Changing Function of Historical Materialism" and no Notes to the English Edition. | The base text of what it has |
| [PDFs/Lukács, Georg - History and Class Consciousness (MIT, 1971).pdf](<../PDFs/Lukács, Georg - History and Class Consciousness (MIT, 1971).pdf>) | A scan of the MIT Press edition (Cambridge, Massachusetts, 1971; translation © The Merlin Press), pp. i–xlvii and 1–356 with the index, with an OCR text layer (Adobe ClearScan). Printed page = PDF page − 47; roman page *n* = PDF page *n* + 1. | The parts marxists.org lacks, transcribed from the page images; the check of everything else |
| [archive.org, German](https://archive.org/details/GeorgLukacs-GeschichteUndKlassenbewusstsein) | *Geschichte und Klassenbewußtsein*, Werke Band 2 (Luchterhand, 1968), the edition the translation follows: a scan with an ABBYY text layer that marks italics. | The marker of note 53 of the Reification essay, Part II; a first search for lost italics |
| [HathiTrust](https://catalog.hathitrust.org/Record/001341961) | Two University of Michigan scans of the German, full view in the United States. | Not used |

**Transcribed from the scan:** the translator's note (p. vii), the 1967 preface's thirteen notes and its translator's note, "The Changing Function of Historical Materialism" (pp. 223–255, with its notes), and the Notes to the English Edition (pp. 343–353). The notes to "What is Orthodox Marxism?", "The Marxism of Rosa Luxemburg", "Class Consciousness" and "Towards a Methodology of the Problem of Organisation" were transcribed afresh as well, because marxists.org's versions drop parts of the citations (an edition, a volume and page, a translator). The notes to "Legality and Illegality" and "Critical Observations" were corrected against the scan, and the Reification notes proofread against it (pp. 209–222).

## How it was checked

[scripts/compare_with_pdf.py](../scripts/compare_with_pdf.py) aligned the text's words with the scan's text layer, essay by essay (for the Reification essay, its three parts), first the body and then the notes. It compares words only, in lower case and without accents, hyphens or apostrophes. Every difference that was not plainly the text layer's misreading was checked against the page images. The Notes to the English Edition, transcribed by hand, were not compared.

Punctuation and emphasis are not compared word by word. They were checked in these ways instead:

- **Stray punctuation.** A search for punctuation in odd places (a full stop before a word, doubled commas, a space before a comma, a closing quote set as an opening one) found the transcription's OCR leftovers. Each was checked against the scan.
- **Italics.** "Legality and Illegality", which had lost most of its italics, was proofread against the page images. For the whole book, the scan's text layer was then used: Adobe ClearScan draws italic letters from fonts of their own, so once the scan's words were aligned with the text, the fonts that carry the text's italic words could be told from the roman ones. Every word the fonts showed to be italic in print but roman in the text, or the other way round, was checked against the page images; the corrections are listed below. A first pass with the German edition, whose emphasis mostly matches, found the same kind of losses but could not place them as exactly. The check misses words the alignment did not match, and single short words ("a", "the") whose letters share fonts with roman text.
- **Quotation marks.** Places where a quotation was never closed were checked against the scan.
- **Dashes.** Every hyphen or spaced hyphen that stood for a dash was checked against the scan.

Not checked: readings where the text layer and the transcription happen to share an error. The book has not been read through for its own misprints; the ones below were found during the comparison.

## Errors in the marxists.org transcription, corrected

The printed reading is restored.

| marxists.org | Printed (restored) | Page |
| --- | --- | --- |
| the social- democratic opportunists | the social-democratic opportunists | xviii (Preface, 1967) |
| *History and Class Consciousness* began its | … should begin its | xix (Preface, 1967) |
| wished to dominate everything | wished to eliminate everything | xx |
| already mentioned the objectification | already mentioned that objectification | xxxv |
| *den Mehrvert* | *den Mehrwert* | xxxviii, note |
| the *Critique of* Political Economy | the *Critique of Political Economy* | xliii (Preface) |
| as when *thy exist outside that unity, so* that | as when *they exist outside that unity*, so that | xliii–xlvii (Preface) |
| have only *interpreted the* world … is to *change it*. | have only *interpreted* the world … is to *change* it. | 1 |
| came to now itself | came to know itself | 16 |
| *relation to the totality (to* the whole | *relation to the totality* (to the whole | 22 |
| action and the milieu of | action and the milieux of | 23 |
| impure contact with—capitalist- existence | impure contact with—capitalist—existence | 22 |
| can only he understood | can only be understood | 38–39 |
| evolution of *contents, of* men | evolution of *contents*, of men | 47 |
| subject to history in every -respect | subject to history in every respect | 47 |
| economy objectives itself | economy objectifies itself | 49 |
| is it *intact* possible | is it *in fact* possible | 52 |
| comparison with medieval feudalism | comparison with mediaeval feudalism | 54 |
| battle wit i feudalism | battle with feudalism | 61 |
| quite harrow strata | quite narrow strata | 67 |
| comes to it 1 s goal | comes to its goal | 70 |
| society is loc in | society is located in | 71 |
| made easier *subjective* by | made easier *subjectively* by | 71 |
| previous mode of appropriation, and* thereby | previous mode of appropriation*, and thereby | 72 |
| moment and it may only be ignored | moment which may only be omitted | 73 |
| as ail isolate phenomenon | as an isolated phenomenon | 85 |
| the reificiation produced | the reification produced | 86 |
| only as the culmination of capitalist | only as the apogee of capitalist | 100 |
| these ‘laws’ transforms economics | these ‘laws’ transform economics | 105 |
| inadequate the claws’ of | inadequate the ‘laws’ of | 106 |
| all the antinomics of | all the antinomies of | 147 |
| change *comprehensible to* oneself | change *comprehensible* to oneself | 162 |
| a “nodal line of measure relations.” Whereas | a “knotted line of proportional relations”. Whereas | 167 |
| it is only a becoming when compared with the rigid | it is just a becoming that confronts the rigid | 180 |
| As a theory of totality eternal becoming | As a theory of the whole eternal becoming | 180 |
| realisation in fantasy of | realisation in phantasy of | 190 |
| policy of adventurist illusions | policy of adventurous illusions | 196 |
| *Metaphysik der Sitien* | *Metaphysik der Sitten* | 210, note |
| *all the bourgeois form of the product | *all the bourgeois forms of the product | 219, note |
| *Wirkschaft und Gesellschaft* | *Wirtschaft und Gesellschaft* | 221, note |
| by pitting themselves against | by pitting itself against | 274 |
| (the “soldiers’ council?’ of the English | (the “soldiers’ councils” of the English | 279 |
| in the fact that *thy are drawing | in the fact that *they are drawing | 282 |
| brilliant *elan is* grounded | brilliant *élan* is grounded | "Critical Observations" |
| power *at that moment is* due … as the *object of* an economic | power *at that moment* is due … as the *object* of an economic | 306 |
| this *consciously, is* to | this *consciously*, is to | "Towards a Methodology" |
| Werke 11, S.W. 11, *Capital* 1, Nachlass 1, Werke 1 | Werke II, S.W. II, *Capital* I, Nachlass I, Werke I | Notes |
| *20* yards of linen = f.2 | *20 yards of linen = £2* | 218, note 30 to Part III of the Reification essay |
| the terms *of the dialectical contradiction* | the terms of *the dialectical contradiction* | "Critical Observations" |
| *Ibid.*, *et seq.* in the Reification notes | Ibid., et seq. (roman, as printed) | 209–222 |

**Bold italics.** marxists.org sets 67 phrases in bold italics where the book has plain italics; they are set in italics. The italic *of* in "the coming of the dictatorship of" is not in the book.

**Italics restored elsewhere** (64 places, each checked against the scan): in the 1967 preface, *Legality and Illegality*, *method*, *literary* and *political* (in Révai's words); in the 1922 preface, *finally*, *not* (twice), *Capital*, *Critique of Pure Reason*, *practical*, *as we find them*, *form a coherent unity that must be preserved*, *as a vital intellectual force for the present*; in the essays, among others, *in toto*, *in substance*, *real*, *This*, *economic*, *the* reality, *all*, *entire*, *classes*, *individual capitalist*, *totalities*, *in* theory and *for* practice, *in fact*, *it could become conscious*, *and*, *formal*, *content*, *mere contemplation*, *action*, *‘us’*, *our* history, *the* machine, *here*, *symptom*, *‘is’*, *or*, *wrested*, *its*, *beyond the limits*, *structure*, *revolutionary*, *first conscious step*, *practical*, *not*, *vis-à-vis*, *conscious*, *directly*, *consciously*, *the concrete mediation between man and history*, *global complexes*, *contemplative*, *observers*, *for*, *always*, *form*. Where marxists.org had part of a phrase in italics ("*history of problems*", "im*mediate*"), the italics are extended to the printed phrase.

**Italics removed** where the book prints roman (23 places): the foreign words in brackets (*zur Aufhebung gelangen*, *Stände*, *zugerechnet*, *Sollen*, *Erzeugung*, *Anschauung, Vorstellung, Begriff*, *Kadavergehorsam*), *projectio per hiatum irrationalem*, *hiatus irrationalis* in the Münzer passage, *op. cit.*, *Vorwärts*, *My Road to Marx*, *necessarily ‘premature’ seizure of power*, *understanding* (of reification), and words at the edge of an italic phrase (*decisive*, *creates*, *like*, *sphere*, *the*, *Critique of Hegel’s*). "*Neue Zeit*" is "“Neue Zeit”", as printed, and in "ought to be vis-à-vis the non-proletarian strata" the book sets *vis-à-vis* in roman inside the italic phrase.

**Other readings from the same check:** "Comrade Lukacs" is "Comrade Lukács"; "vis-á-vis" (12 times) is "vis-à-vis"; "*immediate, natural, principles*" has no comma after "natural".

**"Legality and Illegality"** had lost 33 italics, restored from the scan: *at any price*, *romanticism of illegality*, *freely*, *approve*, *essential precondition*, *tendency*, *during* and *after*, *life as such*, *immediate manifestations*, *conscious*, *individual actions*, *individual acts*, *the* state, *accepted in all essentials as an immutable*, *within*, *merely as a power factor against which*, *standing above the classes*, *in order to*, *isolated*, *directly*, *should be seen … exists*, *This strong point … people.*, *ideological*, *present*, *independence*, *the strength of every society … spiritual strength*, *qua law* and *because*, *inwardly*, *a mere question of tactics*, *immediate expediencies*, *inner subservience*, *a single* (twice), and *a deficient sense …*. Its three notes are given as the scan prints them.

**Stray punctuation**, left by marxists.org's OCR, removed or set right (59 places, each checked against the scan): "theory. into", "made. to remove", "Berkeley. and Hume", "*et. seq*", "the methodological. need", "in the mind ,of the author", "because of the .heterogeneous", "their own interests. . Without", "capitalism,, i.e.", "without ,,negating", "Thomas Aquinas) . If", "in Kant’s words *(note)* , spontaneous" (now "words," before the note marker), "the bourgeoisie,, and", and others like them. "‘obedience to laws , in the sense" is "‘obedience to laws’, in the sense".

**Dashes.** marxists.org sets most dashes as spaced en dashes ("A – B") and some as hyphens ("that-for quite different reasons-there"); the book prints closed-up em dashes ("A—B"). Here they are em dashes with a space either side ("A — B"), 567 in all, by ledpup's decision (December 2026), because they are easier to read. The one dash the book prints before a semicolon ("independent objects—; it is assumed") has a space before it only. The readings quoted in this file keep the dashes of the copy they come from. About 15 hyphens that stood for dashes were found in the comparison, and marxists.org sets 34 more as spaced hyphens ("A - B"); all were checked against the scan, which prints each as a dash. "This irrationality – this highly problematic – ‘systematisation’ ,of the whole which diverges, *qualitatively*" is, as printed, "This irrationality, this—highly problematic—‘systematisation’ of the whole which diverges *qualitatively*". Number ranges ("pp. 47–8") take an en dash, as printed.

**Quotation marks** restored where marxists.org closed a quotation with an opening mark or dropped the closing one: “…end in itself” lies; sacrificed.”; totality.”; given.”; increasingly. ...”; "“Here lies the chief difference,” she explains, “between"; ‘fixed magnitude’; ‘direct action’; and four places where an italic phrase ended with “ for ”. Fifteen full stops and commas are moved outside the closing quotation mark, where the book prints them (grips the masses”.; imaginary movement”.; in Marxism”.; and others). marxists.org's straight quotation marks in some passages are made curly like the rest.

**Words in "Towards a Methodology of the Problem of Organisation":** "3rd Congresses, the debates" (marxists.org drops the comma); "of Course , this", after note 32, is "Of course, this". In the 1922 preface, "methodological premisses".

**Notes to the Reification essay**, corrected against pp. 209–222 (about 70 places), among them: Cf. Gottl, *Grundriss*; *Dokumente* III; *Standort der Industrien*, especially; Section III; Jg. II, No. 25/26; 1st edition; *Rechtsphilosophie*; *Schmollers Jahrbuch*; *Gesammelte Aufsätze*; *Über die wissenschaftliche Behandlungsarten*; *Ästhetik*, Jahrgang IV; naïve; 1795; *Prosaische Jugendschriften*; § 345–7; *Begriffsbildung*; *Capital* III; *Thomas Münzer*; *Glauben und Wissen*; *Kommunismus* I; *Encyclopädie*, § 16.

**Notes to "Critical Observations"**: Wolfe; *Leitsätze über die Aufgaben der internationalen Sozialdemokratie.* These 5; p. 21; *Bericht über den Gründungsparteitag der K.P.D.*; *Soziale Reform oder Revolution?*; pp. 67–8; p. 409; *Gewerkschaften*.

**Structure.**
- marxists.org's headings that are not the book's are removed; the section numbers of each essay are headings, as the book sets them apart.
- Section 5 of "Class Consciousness" had lost its number in marxists.org; it is restored.
- The markers of notes 71 and 72 to Part III of the Reification essay are missing in marxists.org; they are restored where the book prints them.
- The epigraphs of the essays are set as block quotes, the attribution on a line of its own, as printed.
- marxists.org's links (to its glossary and to other works) are removed: the book has none.

## Misprints in the book, corrected

| Printed | Corrected | Page | Confirmed by |
| --- | --- | --- | --- |
| K. Axielos | K. Axelos | vii | The translator Kostas Axelos |
| that is should be expressed | that it should be expressed | 41 | The sense alone; marxists.org reads "it" |
| Rosa's note 15 ends "… on Rosa Luxemburg’s ‘Cr" (a line missing) | … ‘Critique of the Russian Revolution’” and “Towards a Methodology of the Question of Organisation”. In the present essay we are only concerned to present her point of view. | 45, note 15 | marxists.org, transcribed from the Merlin edition |
| mediated only be | mediated only by | 184 | The sense alone |
| *Juristiche Grundlehre* | *Juristische Grundlehre* | 210, note 41 | Somló's title |
| *Phenomenology of Hind* | *Phenomenology of Mind* | 213, note 24 | Hegel's title, as in the other notes |
| pp. 127 et. seq. | pp. 127 et seq. | 214, note 38 | The book's usage elsewhere in the note |
| *Wage, Labour and Capital* | *Wage Labour and Capital* | 220, note 42 | Marx's title |
| we inagurate this Institute | we inaugurate this Institute | 224 | The sense alone |
| an independent dicipline | an independent discipline | 231 | The sense alone |
| with lightening speed | with lightning speed | 250 | The sense alone |
| the bouregeois state | the bourgeois state | 260 | The sense alone |
| Rosa Luxembourg | Rosa Luxemburg | 277 | The spelling everywhere else in the book |
| *Massentreik, Partei und Gewerkschafte* | *Massenstreik, Partei und Gewerkschaften* | 294, note 12 | Luxemburg's title, as in note 8-2 |
| *Terrorsismus und Kommunismus* | *Terrorismus und Kommunismus* | 340, note 15 | Trotsky's title |
| the whole techique of organisation | the whole technique of organisation | 341, note 31 | The sense alone |
| the Kantian Critiques and and the irony | the Kantian Critiques and the irony | 346 | The sense alone |

## Supplied

- **The marker of note 53 to Part II of the Reification essay.** The book prints the note (p. 215) but no marker for it in the text: the markers of Part II run from 52 to 54. The marker is put after "but that would be to mythologise the discovery of intuitive understanding." (p. 140), where the note's subject, the problematics of Romanticism and its "irony", follows from the text, between the places of notes 52 and 54. The German edition confirms the place: "… dann aber muß das Auffinden des intuitiven Verstandes mythologisiert werden", followed by the note's marker (94 in its numbering, which runs through the whole essay).

## Readings kept as printed

- **Unclosed quotations.** The quotation in note 14 to "Critical Observations" and Marx's letter in note 30 to Part III of the Reification essay open a quotation mark that the book never closes. They are left so.
- **"Foreign Language Publishing House"** in the Notes to the English Edition stays as printed, though the publisher called itself "Foreign Languages".
- **The Reification notes** are printed after the essay under "Notes on Section I", "Notes on Section II" and "Notes on Section III"; here each part's notes follow it, as the other essays' notes do.
- **The "[See Explanatory Notes for this concept]"** in note 12 to "What is Orthodox Marxism?" is the book's own.
- **Ellipses** are mostly "...", as marxists.org writes them, where the book prints spaced points.
- **The index** (pp. 354 ff.) is left out: its page numbers would point nowhere.
