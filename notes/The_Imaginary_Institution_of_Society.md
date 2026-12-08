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

Part I (the preface and chapters 1–3 with their notes) was then checked word by word with a spelling checker and searched for the traces OCR damage leaves (capitals inside words, digits in words, stray characters, space before punctuation). Every doubtful reading was compared with the scan. Part II had only the corrections that apply throughout the book; its chapters are now being proofread word for word (below).

## Word-for-word proofreading

The spelling check above misses whatever the OCR turned into another real word or into punctuation. So the text was read word for word against the page images, chapter by chapter, body and notes. **Done: the whole book, Part I (chapters 1 to 3) and Part II (chapters 4 to 7)** (December 2026). Chapter 1 had about 55 such errors that the spelling check had passed, chapter 2 about 60 and chapter 3 about 90, of these kinds:

- **Quotation marks misread** as `?`, `;`, `,` or `"`, or lost: "change the world?" for "change the world',", "'distinctive sign; allowing", "'for itself, of".
- **Specks read as punctuation**: "the. Army", "it has. been", "technological • stagnation'", "onto the past' schemata", "a fabric – of".
- **Real words and digits misread**: "the past too years" (100), "century Be" (BC), "01'" (or), "p. *IS*" (p. 15), "1965" (1968, note 1-75), "*in temporal*" (*intemporal*), "millennium Be" (BC, again in chapter 3), "II fragmentary" (a), "ii: is" (it is), "selling off" (setting off), "WOUld", "The Book of the /t", "riot entirely" (not), "a tom and conflictual" (torn), "group!; of lords", "telling them slip" (letting), "what 1 am".
- **Words split or joined**: "discern able", "horizon less", "in dissociable", "pre constitution", "moth eaten" (the book has "discernable", "horizonless", "indissociable", "preconstitution", "motheaten").
- **Paragraphs and list items joined** where an indent was lost, and dashes dropped. Chapter 3's indented passage (a)–(c) (pp. 136–9) had its three items run together.
- **Letters spaced apart**: "t o speculative reason a s", "i s a mode of non-being. O n the register o f", "a n irreducible".
- **Italics lost in the notes.** ClearScan sets some italic words in a font of their own (Fd1520170) that the converter took for roman: *A Contribution to the Critique of Political Economy*, *Le Contenu du Socialisme* (notes 1-19, 1-20); "*de*-reality" and "*as subject*" in chapter 2.
- **Commas read as full stops** in the notes: "the radical imaginary. that is", "It would. obviously", "If one can. up to".
- **Accents lost in French names and titles**: "Mothe" and "Mathe" (Mothé), "Hierarchie", "revolution", "Editions" (notes 2-16 to 2-47).

Chapter 4, which had had no spelling check, had about 190, of the same kinds and three more:

- **Italic Greek garbled**, the italic *o* read as *a*: "*tapas*" (*topos*), "*chara*" (*chora*), "*eidas*" (*eidos*), "*ta an apan*" (*to on apan*), "*hyperauranias tapas*", "*relatian ta*", "*Saphist*", "*ather eide*", "*atherness*", "*alteratian-alteri*" (*altération-altérité*), "*tetos*" (*telos*).
- **Macrons dropped**: the book prints *anankē*, *stēnai*, *sumbebēkos*, *technē*, *poiēsis*, *poiētēs*, *eidē*, *akinēton*, *grammē*, *archē*; the OCR has none. The few Greek words the book prints without one ("*eide*" on pp. 193 and 199, "*akineton*" on p. 199, "*poiesis*" on p. 198) are left so.
- **"/egein" for *legein***, 46 times through Part II (corrected in all of it), and "*Le Rouge et le lloir*", "1T" (π), "R4" (R<sup>4</sup>). Section viii's heading lost its second line ("Abstractions of Synchrony and of Diachrony"), half of which stood as a paragraph of its own.

Chapter 5 had about 150, most of them lost italics: the variables of its logic ("*x* designates *y*", "*p* (*x*)"), the operators it italicizes (*with respect to* . . ., *standing for* . . ., *serving for* . . ., *as* . . .), and *legein*, *teukhein* and *legein-teukhein* through the whole of section viii. Besides these:

- **Letters and words garbled**: "*iegein*" and "*lege in*" (*legein*), "allowfug" (allowing), "producLEvery" (product. Every), "eoHths" (eoliths), "ero-Magnon" (Cro-Magnon), "IOategories", "Husser!", "*Beitriige zur Begrundung*" (*Beiträge zur Begründung*), "( l 89S)" (1895), "E.II1.4S" (E.III.45), "*L'E/ement imaginaire*", "*L'Homme et fa Matiere*" (*la Matière*), "Max Miiller" (Müller); the letters O and I in the discussion of *legein* read as "0" and "1".
- **Signs and superscripts lost** in the notes: "a \* a + I" (a ≠ a + 1, note 5-13), "1 000 000100 = 10600•" (1 000 000<sup>100</sup> = 10<sup>600</sup>) and "to"" for the number of particles in the universe (note 5-23). That exponent is broken in the print; it is read as 10<sup>80</sup>, the usual estimate.
- **Greek**: macrons dropped again (*pros tēn chreian ikanōs*, *autotēs*, *technē*, *eidē*), and "r" for Γ (note 5-16).

Chapter 6 had about 235, of the same kinds, and above all:

- **Commas read as full stops**, often several in a sentence: "the other. all that it implies", "is. therefore. the projection", "a melody. or anything other thari a continuation of itself. that it contain".
- **Dashes dropped**, mostly the first of a pair: "This situation which has nothing to do … – is abundantly illustrated", "This language felt, understood, and soon reproduced by the child – is".
- **Words garbled**: "sYll1holization" (symbolization), "relatillJl" (relation), "tIl'" (of), "*in/aIlS*" (*infans*), "ca1\\s" (calls), "motner", "becallse", "reany", "Essentiany", "IiteralJy", the "l" read as "I" throughout ("generalIy", "socialIy", "alJ"), "*leanillg* 011" (*leaning on*, note 6-25) and German with its umlauts lost ("miissen", "Vorstellungsrepriisentanz", "hiiufig", "Triebschicksiile", "heiftt").
- **Freud's editions** cited in a dozen forms ("*G. W*.", "G. W*.", "*S*. E.", "S.£."); the book prints *G.W.* and *S.E.* in italics throughout, as here.

Chapter 7 had about 100:

- **"l" read as "I"** again ("continualIy", "alIows", "essentialIy", "welI-situated", "filIs").
- **Commas read as full stops** ("the *Parmenides*. the *Sophist*", "But. following Aristotle", "move oneself. transport things", "in a sense. the life") and **dashes dropped** ("signification is according to the mode of being", "even requires that part", "the destiny of being the bringing about").
- **Words garbled**, some into other alphabets: "iΗstituted" and "Θamely" (with a Greek capital eta and theta), "caB" (call), "*illforms*" (*informs*), "on air levels" (all), "a hand mm" (mill), ",fiutes," (flutes), "(*gtacklicher* ZuJall" (*glücklicher Zufall*), "*signijicantur*", "*ape iron*", "shOWing", "society'S", "lOll a" (1011a), and "r" for Γ in the *Metaphysics* references (notes 7-11 and 7-13).
- **Italics lost** within words and formulas: "organiz*able*", "organiz*ed*", "determin*able*", "determin*ed*", "*f*(*x*) = *a* by *f*(*x*,C) = *b*", "the *n*th Cartesian power".

The words the OCR was least sure of are set in a few rare ClearScan fonts (Fd1520170, Fd1523662, Fd1530461, Fd1485441, Fd1523663); they were the ones to check first.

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
| itelf | itself | pp. 148, 213 (twice), 257 |
| proferred | proffered | p. 273 |
| inseparably, representations/intentions/effects | inseparably, representations/intentions/affects | p. 280 (sense: the book's constant triad, "representative/affective/intentional flux" on p. 369; the French original was not available to confirm it) |
| characterisics | characteristics | p. 281 |
| distincton | distinction | p. 285 |
| unware | unaware | p. 298 |
| iteslf | itself | p. 207 |
| beween | between | p. 198 |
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
| networks of no deterministic relations | networks of non-deterministic relations | p. 44 (Solidarity's separate translation from the French, ["History as Creation"](https://www.marxists.org/archive/castoriadis/1964/history-creation.htm), 1978, has "a mass of non-determinist relations") |
| He is at time struck | He is at times struck | p. 49 (sense) |
| the past (as a 'superseded' moment and for this reason | the past (as a 'superseded' moment) and for this reason | p. 35 (the bracket is never closed; it closes where the aside ends) |
| 'asymptotic' progress.⁶⁵ but | 'asymptotic' progress,⁶⁵ but | p. 57 (sense: the sentence runs on) |
| Thus integument is burst asunder | This integument is burst asunder | note 1-12, quoting *Capital* I, ch. 32 (Moore and Aveling's translation has "This") |
| a fragmentary 'counter-management of labour to the official | a fragmentary 'counter-management of labour' to the official | p. 80 (the quotation is never closed) |
| just as naivè | just as naive | p. 96 (an accent on the wrong letter; the same page has "naive") |
| the theoretical plan | the theoretical plane | p. 112 (the next sentence has "On the practical plane") |
| Marleau-Ponty | Merleau-Ponty | note 2-11 (Maurice Merleau-Ponty, author of *Adventures of the Dialectic*) |
| Alone, the myth or origin | Alone, the myth of origin | p. 145 (sense: "the mythical postulation about origins" follows) |
| of the 'minimum' for the collectivity in question.⁵⁹ | of the 'minimum' for the collectivity in question?⁵⁹ | p. 151 (the sentence is a question: "Why did it not become an integral part …") |
| its explanation or its understand might consist | its explanation or its understanding might consist | p. 154 (sense) |
| has some task to accomplish. represents an | has some task to accomplish, represents an | note 3-1, quoting Malinowski (the sentence runs on; Malinowski has a comma) |
| in each case. and in particular | in each case, and in particular | note 3-2 (sense: the sentence runs on) |
| 'Sur le contenu du socialisme, III, *Socialisme ou Barbarie* | 'Sur le contenu du socialisme, III', *Socialisme ou Barbarie* | note 2-16 (the title's quotation is never closed) |
| of reconciliation [Versöhnung]. (*Écrits, A Selection* | of reconciliation [Versöhnung].' (*Écrits, A Selection* | note 2-29 (the quotation from Lacan is never closed) |
| *Analysis of the Ego*, that of W. Reich | *Analysis of the Ego*), that of W. Reich | note 2-45 (the bracket is never closed) |
| the rational and the symbolic; it has no need | the rational and the symbolic); it has no need | p. 141 (the bracket is never closed; it closes where the aside ends) |
| and what should and should not be done.⁵² | and what should and should not be done).⁵² | p. 146 (the bracket, opened on p. 145 after "*history*", is never closed) |
| (Oxford: Clarendon Press, 1940) is Ge-Meter | (Oxford: Clarendon Press, 1940)) is Ge-Meter | note 3-28 (the outer bracket is never closed) |
| Since for Levi-Strauss | Since for Lévi-Strauss | note 3-39 (the book has "Lévi-Strauss" elsewhere) |
| And by what are they 'determined? By | And by what are they 'determined'? By | p. 178 (the quotation is never closed) |
| (the same, *to auto*); 'In so far then | (the same, *to auto*)'; 'In so far then | p. 201 (the first of two quotations from Aristotle's *Physics* is never closed) |
| the Peloponesian War | the Peloponnesian War | p. 209 |
| the helioc risings of Venus | the heliacal risings of Venus | p. 209 (the astronomical term; in French *lever héliaque*) |
| *chrones estin en ô kairos* | *chronos estin en ô kairos* | p. 212 (the Hippocratic *Precepts*, 1: *chronos esti en hô kairos*; the same sentence has "*chronos*" again) |
| *L'Expérience ouvrier*, 1 | *L'Expérience du mouvement ouvrier*, 1 | note 4-1 (the book has the full title in notes 1-15, 1-24 and 3-60) |
| *Encyclopaedia Uni ersalis* | *Encyclopaedia Universalis* | note 4-44 |
| *Ka   ana the Problem of Metaphysics* | *Kant and the Problem of Metaphysics* | note 4-45 (the type is broken; note 4-39 has the title) |
| this predicate defines the act X | this predicate defines the set X | p. 225 (sense: the passage is about the sets X and the predicates that define them) |
| to see that that the ensemblist organization | to see that the ensemblist organization | pp. 235–6 (the word is repeated across the page break) |
| social representing/saying, just as *teukein* | social representing/saying, just as *teukhein* | p. 238 (the book has *teukhein* everywhere else) |
| as a sign and and *this* particular sign | as a sign and *this* particular sign | p. 247 |
| In 'x (sign) designates y (object')', x | In '*x* (sign) designates *y* (object)', *x* | p. 248 (the bracket and the quotation mark are transposed) |
| as if it had already existed fully) and as if it had, indefinitely, to go on existing) | as if it had already existed fully (and as if it had, indefinitely, to go on existing) | p. 249 (sense: no bracket is open before the first ")", so it stands for "("; the French original was not available to confirm it) |
| it is *not even* Nothing. it is obviously | it is *not even* Nothing. It is obviously | p. 252 |
| the object in in the particular combination | the object in the particular combination | p. 254 |
| the *legein is* a *teukein* | the *legein is* a *teukhein* | p. 254 |
| It is in than through the interweaving | It is in and through the interweaving | p. 262 (sense; "in and through" is the book's constant phrase) |
| classes in the strict sense of the term, etc.). The identitary | classes in the strict sense of the term, etc.)). The identitary | p. 265 (the outer bracket, opened at "(or of substitution", is never closed) |
| fixed in this way, and; finally, as the possibility | fixed in this way, and, finally, as the possibility | p. 268 |
| something *of* something (*ti kata tinos*).58 *Nous* can be | something *of* something (*ti kata tinos*).'58 *Nous* can be | p. 328 (the quotation from *De anima*, opened at "' . . . for the *nous*", is never closed) |
| under the title of 'pure intuition and the schemata of transcendental imagination (whose | under the title of 'pure intuition and the schemata of transcendental imagination' (whose | p. 337 (the quotation is never closed; it closes where Kant's title ends) |
| pp. 556–9. [There is no being] capable of appetite without possessing imagination' Aristotle | pp. 556–9. '[There is no being] capable of appetite without possessing imagination' Aristotle | note 6-28 (the quotation is never opened) |
| an indefinite number of terms, which may possible change | an indefinite number of terms, which may possibly change | p. 344 |
| incomplete and interminable, To say that it could be complete | incomplete and interminable. To say that it could be complete | p. 348 |
| not one of importing machines; or 'capital', nor the difficulty | not one of importing machines, or 'capital', nor the difficulty | p. 358 (sense) |
| with these decisive characterstics | with these decisive characteristics | p. 363 |
| Xenophone's *Economics* | Xenophon's *Economics* | p. 363 |
| an inexhaustable supply of otherness | an inexhaustible supply of otherness | p. 371 |
| The alienation of heteronomy of society is self-alienation | The alienation or heteronomy of society is self-alienation | p. 372 (the next page has "the self-alienation or heteronomy of society") |

On p. 79, "Once the guarantee of 'objective processes' has been eliminated, what remains?" is printed twice in a row. The repetition is removed.

**Note numbers in chapter 1.** The notes section prints the number 21 twice, for two different notes (p. 375: "Letter to Joseph Bloch …" is the second). The text has a marker for each, so the second is numbered 22 here, and the rest of the chapter's notes follow the book's printed numbers from 23. In the text, the marker after "view of the past.'" is printed 45 a second time; it belongs to note 46 and is numbered so.

## Readings in the book kept as printed

- **Spellings**: "Stoïcs" (p. 102), "Epilégomènes" (note 2-6), "*Orestia*" (p. 194), "condescendance" (p. 216, a Gallicism for "condescension"), "inexistant" (p. 270), "*besetz*" (p. 314, for German *besetzt*), "starlette" (p. 315) and "differenciable" (p. 346).
- **Doubtful wording**, where the sense suggests a misprint but not its correction:
  - "and grants to certain objects are given an important privilege" (p. 289), whose syntax is broken;
  - "a perfect symmetry and hence identical presuppositions – between this position – and that in which" (p. 339), where the first dash seems to belong after "symmetry";
  - "Do being-seating and standing partake" (p. 349), beside "Socrates seated and Socrates standing";
  - "the essential operative schemata of *legein* (separation/union identity, 'continuity', etc.)" (p. 365), where a comma may be missing after "separation/union";
  - "everything must in principle, be sayable" (p. 370), with a comma after "principle" and none before it.
- **Chapter 3, note 41** ("Lévi-Strauss, *Le Totemisme aujourd'hui*, p. 128.") has no marker in the text. Note 40, "Lévi-Strauss's phrase [Ed.]", is marked after "'good for thinking about'" (p. 136), and note 41 gives the phrase's source, but nothing shows where its marker was meant to go, so none is added. Its definition is kept, so the footnote is unused.

## Conventions

- Notes are endnotes in the book, numbered from 1 in each chapter. Here they are footnotes labelled `<chapter>-<n>` (`1-12`, `preface-1`), each chapter's notes placed after it. In the chapter folder the prefix is dropped.
- The notes Castoriadis added when Part I was reprinted are marked in the book with an asterisk after the number ("47*"). Here they begin with `\*`.
- The book sets some paragraphs apart with extra space (section breaks without a heading). These are plain paragraph breaks here.
- The book's en dash between two terms of equal weight ("social–historical") is a hyphen here; see "En dashes" above.
- Page numbers, running heads and the index are left out.
