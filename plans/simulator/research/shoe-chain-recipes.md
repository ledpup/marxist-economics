[↑ Simulator plans](../README.md#research)

---

# Recipes for the shoe chain

The [shoe scenario](../shoe-scenario.md#recipes) leaves its recipes to fill in: for each function, the inputs and outputs of a batch, and the [steps](../data-model.md#step), each with its kind, minutes, crew, equipment and the steps it waits for. This note drafts recipes for the ten functions that make the shoe: cutting, closing, lasting and finishing in the shoe factory; tanning and leather finishing in the tannery; sole moulding, flash grinding, thread works and braiding works in the components works. It is a research note by Claude, written from a brief by ledpup.

The sources are the European Union's reference document on tanning, the ILO's technical memoranda on tanning and on footwear, UNIDO's survey of footwear costs, and a few patents and makers' figures. Each source is cited where it is used. Points marked *my estimate* are figures chosen to fit the sources where none gives the number. Points marked *my calculation* are arithmetic. Neither is something a source states.

## Summary

- **The scenario's own figures hold up for the shoe factory and the soles.** The recipes below give the shoe factory 60 minutes of direct work a pair. That leaves about a fifth of the shoemakers' hours for breaks, waiting and setting up, inside the book's 62,500 hours. The figure sits between UNIDO's 2000 survey (37 minutes in Italy, 90 in Hungary) and the ILO's 1982 design for a factory of 200 pairs a day (91 minutes). Soles come to 8 minutes a pair, against the scenario's 6,000 hours for 40,000 pairs.
- **The tannery is overstaffed for modern methods.** A tannery with drums, splitting, shaving and a spray line needs about 25 hours of work for a batch of 20 hides. At about 100 batches a year that is about 2,400 hours, or about two full-time chemical workers, not the scenario's five. Two workers would match German tanneries' output per employee in 2007. The scenario's 7,500 hours match the ILO's deliberately less mechanised tannery of 1981 instead, with hand padding and leather nailed out on boards to dry. Either is real; the council's choice between them is a question like [slowing the machines](../../../research-opus5_5/slowing-machines.md).
- **Thread and laces are tiny.** 40,000 pairs need about 1,000 km of thread a year (about 45 kg) and 80,000 laces. A twisting and bonding line makes a year's thread in about 9 short runs, about 50 hours of work. The scenario gives thread 1,250 hours, about twenty times too many. Laces come to about 400 hours a year, against the scenario's 1,500. The one textile worker would have work for about a quarter of the year.
- **Water, effluent and energy come from the EU's figures.** Raw hide to wet blue takes 13–18 m³ of water a tonne and the rest 6–10 m³, by the EU's best available techniques for salted hides. That is about 9 m³ and 5 m³ for a batch of 20 hides, nearly all of it returned as effluent. Energy is set by heating water and drying: about 300 kWh a batch if the tannery dries with heat pumps, about 500 kWh with resistance heating (*my calculation*). Both are well under the EU ceiling of 14 GJ a tonne, which also covers heating the building.
- **The recipes raise six questions for the data model.** Lasts stay in the shoe across eight steps. Moulds, lasts and dies come in sizes. Drums run overnight, outside the working day. A twister or braider needs a minder, not a full-time crew. Some inputs the gate doesn't yet list. And heating and lighting the building aren't a batch's. See [For the plans](#for-the-plans).

## The shoe

The scenario's shoe is "one mainline shoe, strong and durable, for everyday use". The recipes take it to be a man's leather derby, lace-up with five pairs of eyelets, made by the **cemented** construction. The upper is lasted with cement onto an insole, and a moulded rubber unit sole is cemented on. It is the ILO's "Type 1" footwear, "leather-upper cement lasted shoes with cemented-on unit soles" ([ILO 1982](#sources), table II.5), and close to UNIDO's reference Oxford ([UNIDO 2000](#sources), p. 9).

| Part | Material | From |
| --- | --- | --- |
| Upper (vamp, quarters, tongue) | Chrome-tanned upper leather, about 22 dm² a pair as cut | Tannery |
| Lining | Leather or textile, about 15 dm² a pair (*my estimate*) | Gate (or the tannery's splits: see [For the plans](#for-the-plans)) |
| Sock lining | Leather or textile, about 4 dm² a pair (*my estimate*) | Gate |
| Insole, toe puff, heel stiffener, shank | Board and thermoplastic sheet, cut to size | Gate |
| Eyelets | 10 a pair | Gate |
| Thread | Bonded polyester, Tex 45, about 25 m a pair | Components works |
| Laces | Braided polyester, 90 cm, 2 a pair | Components works |
| Sole | Vulcanised rubber unit sole, about 300 g each (*my calculation*: about 260 cm² × 1 cm average thickness × 1.15 g/cm³) | Components works |
| Adhesive | Lasting cement and polyurethane sole adhesive, about 30 g a pair (*my estimate*) | Gate |
| Box | 1 a pair, with tissue | Gate |

Sources for the quantities:

- **Upper leather.** UNIDO's survey of eleven countries found 20.3 to 27.4 dm² of upper leather a pair for an Oxford of size 42, with Italy lowest and Egypt highest ([UNIDO 2000](#sources), annex 2, p. 27). 22 dm² is near the middle.
- **Thread.** Coats recommends its Gral polyester thread, Tex 45, in lockstitch (301) for the back closing, vamp, top line and lining of a man's formal shoe ([Coats](#sources)). An Amann planning table, read only in a search summary, gives about 5 m a pair for the closing seams and 23–50 m a pair in all, most of it decorative; a plain derby is taken at 25 m (*my estimate*).
- **Laces.** Lace charts give about 90 cm for five pairs of eyelets with straight lacing, and 100 cm with criss-cross lacing ([lace length charts](#sources)).

A stitched-on sole (Blake or stitchdown) would be stronger still, at the cost of a sole-stitching machine, a second thread and about 3 more minutes a pair. The ILO's Type 3 footwear shows the operations ([ILO 1982](#sources), ch. III, II). The cemented shoe is kept because it is what both surveys cost.

## Batches

| Function | Building | Batch | Batches |
| --- | --- | --- | --- |
| Cutting, closing, lasting, finishing | Shoe factory | A crate of 20 pairs (the scenario's) | 8 a day |
| Tanning | Tannery | 20 wet-salted hides, about 600 kg | About 2 a week, 98 a year |
| Leather finishing | Tannery | The wet blue of one tanning batch: 40 sides | As tanning |
| Sole moulding, flash grinding | Components works | 20 pairs of soles, matching a crate | 8 a day |
| Thread works | Components works | 25 cones of 5,000 m | About 9 a year |
| Braiding works | Components works | 800 pairs of laces | About 50 a year |

**Hides.** The EU's reference document puts a bovine hide at 15–40 kg ([BREF](#sources), 3.1). A heavy European hide is taken at 30 kg salted, giving about 4.5 m² of grain leather and 1.5 m² of split (*my estimate*). The ILO's smaller hides give 2.6 m² and 1.12 m² from 14 kg ([ILO tanning](#sources), ch. IV, I), and scaling them by weight would overstate a heavy hide, whose extra weight is thickness as well as area. The shoe factory needs about 8,800 m² of upper leather a year (40,000 pairs × 22 dm²), so about 1,960 hides: about 8 a day, or 98 batches of 20 (*my calculation*).

## Shoe factory

The ILO's 1982 memorandum lists 31 operations for a cemented shoe, and the workers on each at four scales. At 200 pairs a day, its scale 3, it needs **38 direct workers**: cutting 7, upper preparation and stitching 18, insole preparation 1, and lasting, making and finishing 12 ([ILO 1982](#sources), table II.4, p. 61). At 480 minutes a day each, that is **91 minutes a pair** (*my calculation*: 38 × 480 ÷ 200), much of it hand work. UNIDO's survey of costing sheets gives the standard minutes a pair for the same kind of shoe in 2000:

| Country | Cutting | Closing | Components | Making and finishing | Total |
| --- | --- | --- | --- | --- | --- |
| Italy | 5.0 | 20.0 | | 12.0 | 37.0 |
| France | 5.7 | 25.1 | | 13.6 | 44.4 |
| Czech Republic | 12.2 | 31.7 | | 24.6 | 68.5 |
| Hungary | 7.2 | 51.8 | 5.3 | 25.5 | 89.9 |
| ILO design, 200 pairs a day (*my calculation*) | 16.8 | 43.2 | 2.4 | 28.8 | 91.2 |

(UNIDO 2000, annex 2, p. 27. The work-content table there is set in shifted columns. The columns above are the ones whose rows add up to each country's total.)

Bally International's appraisal of the Hungarian industry in 1993 found cemented-shoe factories making 150–200 pairs a day with 41 productive workers, and 450–500 pairs with 81 ([Bally 1993](#sources)): **4 to 6 pairs per productive worker a day**.

The scenario's factory makes 160 pairs a day. Its shoemakers' hours are the book's 62,500, less the designer's 1,600 and the 11,200 of support work, cleaning included: about 49,700 hours, or about **75 minutes a pair** on shift, breaks included (*my calculation*). The recipes below take **60 minutes a pair** of direct work: cutting 9, closing 30, lasting 15, finishing 6. That is 1,200 person-minutes a crate, 40,000 hours a year. The other 9,700 hours, about 20% of the shoemakers' time, go to [pooled time](../accounting.md#the-production-time-of-a-batch): breaks and lunch, which are worked time ([gap 44](../gaps-decided.md#the-economics)), waiting and setting up. That is about 6.4 pairs per shoemaker a day, at the top of the Hungarian range and below Italy's.

The kind of each step follows [Slowing the machines](../../../research-opus5_5/slowing-machines.md#three-kinds-of-pace). The clicking press, sewing machines, skiving machine and lasting machines are operator-paced: the worker sets the rhythm. They are therefore `hand` steps that list their machine as equipment, as the data model allows. The heat setter and the chiller are tunnels with a fixed dwell, so they are `machine` steps with no crew. The minutes are *my estimates*, fitted to the totals above. The crew is the scenario's **shoemaker** throughout. In a factory the trades are distinct, clicker, closer, laster and finisher, which a later version could give as skills.

### Cutting

Inputs: upper leather 4.4 m²; lining 3.0 m²; sock lining material 0.8 m²; electricity 2 kWh.
Outputs: cut upper sets, 20 pairs (`main`); leather offcuts, about 1 kg (`byProduct`, to the gate, as the scenario has it: about 30% of the leather's area, *my estimate*).

| Step | Kind | Minutes | Crew | Equipment | After |
| --- | --- | --- | --- | --- | --- |
| 1. click uppers (vamps, quarters, tongues) | hand | 100 | 1 shoemaker | 1 clicking press, cutting dies | |
| 2. cut linings | hand | 40 | 1 shoemaker | clicking board, knife | |
| 3. cut sock linings | hand | 20 | 1 shoemaker | clicking board, knife | |
| 4. mark sizes, count and bundle | hand | 20 | 1 shoemaker | | 1, 2, 3 |

Standard labour 180 person-minutes (9 a pair). The ILO's scale 3 has 6 cutters on knives and one swing-arm clicking press ([ILO 1982](#sources), table II.5); a press throughout, as here, is closer to UNIDO's European times.

### Closing

Inputs: cut upper sets, 20 pairs; thread 500 m; eyelets 200; edge-folding cement 0.1 kg; electricity 3 kWh.
Outputs: closed uppers, 20 pairs (`main`).

| Step | Kind | Minutes | Crew | Equipment | After |
| --- | --- | --- | --- | --- | --- |
| 1. skive edges | hand | 60 | 1 shoemaker | 1 skiving machine | |
| 2. mark stitch lines | hand | 30 | 1 shoemaker | marking bench | |
| 3. fold and cement edges | hand | 60 | 1 shoemaker | | 1 |
| 4. stitch quarters, back seam and lining | hand | 120 | 2 shoemakers | 2 sewing machines | 2, 3 |
| 5. close vamp to quarters | hand | 60 | 2 shoemakers | 2 sewing machines | 4 |
| 6. trim lining | hand | 30 | 1 shoemaker | | 5 |
| 7. punch and set eyelets | hand | 30 | 1 shoemaker | 1 eyeleting machine | 6 |
| 8. lace up for lasting and inspect | hand | 30 | 1 shoemaker | | 7 |

Standard labour 600 person-minutes (30 a pair). This is the most labour-intensive part of shoemaking everywhere, as UNIDO's survey notes ([UNIDO 2000](#sources), p. 13). At 8 crates a day it keeps about 10 shoemakers busy; steps 4 and 5 need two sets of crews and machines to keep up.

### Lasting

Inputs: closed uppers, 20 pairs; soles, 20 pairs; insoles, toe puffs and heel stiffeners, 20 pairs each; shanks 40; lasting cement 0.2 kg; sole adhesive 0.4 kg; electricity 15 kWh.
Outputs: soled shoes, 20 pairs (`main`); roughing dust, a little (`waste`).

| Step | Kind | Minutes | Crew | Equipment | After |
| --- | --- | --- | --- | --- | --- |
| 1. tack insoles to lasts | hand | 30 | 1 shoemaker | 20 pairs of lasts | |
| 2. insert toe puffs and stiffeners, mould back parts | hand | 30 | 1 shoemaker | 1 back-part moulding machine | |
| 3. last toes | hand | 40 | 1 shoemaker | 1 toe-lasting machine | 1, 2 |
| 4. last seats and sides | hand | 40 | 1 shoemaker | 1 seat and side lasting machine | 3 |
| 5. heat-set uppers | machine | 10 | | 1 heat setter | 4 |
| 6. remove tacks, rough lasting margins | hand | 40 | 1 shoemaker | 1 roughing machine with dust extraction | 5 |
| 7. cement soles | hand | 20 | 1 shoemaker | | |
| 8. cement bottoms | hand | 20 | 1 shoemaker | | 6 |
| 9. reactivate adhesive, lay and press soles | hand | 50 | 1 shoemaker | 1 activator, 1 sole press | 7, 8 |
| 10. chill | machine | 15 | | 1 chiller | 9 |
| 11. remove lasts | hand | 30 | 1 shoemaker | last-removing jack | 10 |

Standard labour 300 person-minutes (15 a pair). Elapsed time 275 minutes, the longest chain being 1 → 3 → 4 → 5 → 6 → 8 → 9 → 10 → 11. Machine cycles are short: a toe laster's final press is at least 4 seconds, and a sole press dwells at least 10 seconds ([lasting rejection study](#sources); [mechanised cement lasting](#sources)).

### Finishing

Inputs: soled shoes, 20 pairs; laces, 20 pairs; boxes 20; finishing cream and wax 0.1 kg; electricity 1 kWh.
Outputs: shoes, 20 pairs, boxed (`main`).

| Step | Kind | Minutes | Crew | Equipment | After |
| --- | --- | --- | --- | --- | --- |
| 1. cement in sock linings | hand | 20 | 1 shoemaker | | |
| 2. clean, cream and polish | hand | 40 | 1 shoemaker | 1 brushing and polishing machine | 1 |
| 3. lace | hand | 20 | 1 shoemaker | | 2 |
| 4. inspect and pair | hand | 20 | 1 shoemaker | | 3 |
| 5. box and label | hand | 20 | 1 shoemaker | | 4 |

Standard labour 120 person-minutes (6 a pair).

### Electricity

The recipes carry about **21 kWh a crate**, about 1 kWh a pair, for the machines alone (*my estimate*, from motor sizes and running times). Most of it goes to lasting: its heat setter, activator and chiller, and compressed air for its pneumatic machines. Heating and lighting the building are left out: they belong to no batch (see [For the plans](#for-the-plans)). For comparison, MIT's life-cycle study of an athletic shoe gives 52 MJ (about 14 kWh) of factory electricity a pair, with the sole taking about 85% of the manufacturing energy, for injection moulding and foaming ([MIT](#sources)). An Italian maker of 600 employees used 174,000 kWh a month ([Cambridge IFM](#sources)), but gives no output in pairs.

## Tannery

The tannery tans with chrome in drums. The process follows the ILO's 200-hides-a-day project, the one tannery in its memorandum that tans upper leather with chrome in drums ([ILO tanning](#sources), ch. IV), with drum soaking and liming in place of its pits. Its volumes of water, chemicals and energy follow the EU's figures for bovine hides. Machine steps such as the drum runs go on unattended, overnight included; each is preceded by a short hand step to load or dose.

### Tanning

Raw hide to wet blue: soaking, liming and unhairing, fleshing, deliming and bating, pickling, chrome tanning, and sammying.

Inputs: wet-salted hides 600 kg (20); beamhouse and tanning chemicals 185 kg, about 50 kg of it chrome tanning powder; water 9 m³; electricity 100 kWh.
Outputs: wet blue, sammed, 40 sides, about 420 kg (`main`); fleshings about 120 kg and untanned trimmings about 70 kg (`byProduct`, for rendering, glue or gelatine, or else `waste`); tannery effluent 9 m³ (`waste`).

| Step | Kind | Minutes | Crew | Equipment | After |
| --- | --- | --- | --- | --- | --- |
| 1. weigh, trim and load drum | hand | 30 | 2 chemical workers | scale, 1 drum | |
| 2. soak | machine | 720 | | 1 drum | 1 |
| 3. drain, dose lime and sulphide | hand | 15 | 1 chemical worker | 1 drum | 2 |
| 4. lime and unhair | machine | 1,080 | | 1 drum | 3 |
| 5. unload and flesh | hand | 60 | 2 chemical workers | 1 fleshing machine | 4 |
| 6. cut into sides | hand | 20 | 1 chemical worker | | 5 |
| 7. load drum, dose and check (delime, bate, pickle, tan) | hand | 30 | 1 chemical worker | 1 drum | 6 |
| 8. delime, bate, pickle and chrome-tan | machine | 1,080 | | 1 drum | 7 |
| 9. unload and pile on horses | hand | 20 | 2 chemical workers | | 8 |
| 10. drain on horses | machine | 1,440 | | horses | 9 |
| 11. sammy | hand | 40 | 2 chemical workers | 1 sammying machine | 10 |

Standard labour 410 person-minutes (about 6.8 hours). Elapsed time about 75 hours of steps, but the hand steps wait for the working day: a batch loaded on Monday morning is sammed as wet blue on Friday.

- **Times.** Wet-salted hides soak 8–20 hours, and cattle hides lime for about 18 hours ([tanning lecture](#sources); [Wikipedia](#sources), unverified). The ILO's drum sequence is a 30-minute wash, 30 minutes of deliming, 30 of bating at 37 °C, and another 30-minute wash. Pickling is 10 minutes with salt and calcium formate, then an hour with sulphuric acid. Tanning is 1–2 hours with 3% chrome powder, overnight, then about 6 hours after 4.7% more chrome and 0.7% of a basifying agent, ending at pH 3.8–3.9 and 30–35 °C. The pieces are then piled for 24 hours to drain ([ILO tanning](#sources), ch. IV, stages 4–8). The ILO's drums turn at about 5 revolutions a minute on 7.5 kW motors.
- **Chemicals.** A conventional tannery uses about 500 kg of chemicals a tonne of raw hide ([BREF](#sources), figure 3.1). By weight they are standard inorganic chemicals 40%, other organic 7%, tanning agents 23%, dyes 4%, fatliquors 8% and finishing chemicals 10% (table 3.2). For a 600 kg batch, the beamhouse and tanning share is about 185 kg (*my calculation*). The ILO's percentages of limed weight give about 50 kg of chrome powder for this batch (*my calculation*: 7.7% of 672 kg).
- **Water and effluent.** The EU's best available techniques allow 13–18 m³ a tonne of salted hide from raw to wet blue ([BAT conclusions](#sources), table 1); 15 m³ a tonne gives 9 m³. The EU's input–output figure for a conventional tannery has waste water equal to water in, at 15–50 m³ a tonne. Per tonne it carries COD 230–250 kg, chromium 5–6 kg and sulphide about 10 kg ([BREF](#sources), figure 3.1). The hair dissolves into the effluent in this hair-burning lime; a hair-saving lime would make it a by-product.
- **By-products and waste.** Per tonne: untanned trimmings about 120 kg and fleshings 70–350 kg (figure 3.1; the figure prints "g", evidently kg). Effluent treatment leaves about 500 kg of sludge at 40% dry matter a tonne. In the scenario that sludge arises at the waterworks, which treats the tannery's effluent ([gap 49](../gaps-decided.md#the-economics)).
- **Energy.** About 100 kWh a batch (*my calculation*): about 50 kWh for the drum motors (a smaller drum than the ILO's, turning intermittently for about 12 hours in all), about 20 kWh for fleshing and sammying, and about 30 kWh to heat the bating water to 37 °C. The EU's ceiling for raw to wet blue is 3 GJ a tonne (about 500 kWh for this batch), but that includes heating the building ([BAT conclusions](#sources), table 6).

### Leather finishing

Wet blue to finished upper leather: splitting, shaving, retanning, dyeing and fatliquoring, drying, staking, buffing, coating and plating. The finish is a corrected-grain upper, as in the ILO's project. The split goes with the grain through the drum and the dryer, but is shaved and buffed on its own and isn't coated: it is finished as a suede lining.

Inputs: wet blue, 40 sides (about 420 kg); post-tanning chemicals (retanning agents, dyes, fatliquors) 60 kg; finishing chemicals (fillers, pigments, binders, lacquers) 30 kg; water 5 m³; electricity 200 kWh.
Outputs: finished upper leather 90 m² (`main`); finished suede split 30 m² (`byProduct`, for linings); shavings and trimmings about 80 kg, buffing dust about 1 kg (`waste`); tannery effluent 5 m³ (`waste`).

| Step | Kind | Minutes | Crew | Equipment | After |
| --- | --- | --- | --- | --- | --- |
| 1. split | hand | 60 | 2 chemical workers | 1 band-knife splitting machine | |
| 2. shave | hand | 140 | 1 chemical worker | 1 shaving machine | 1 |
| 3. weigh, load drum, dose | hand | 45 | 1 chemical worker | 1 retanning drum | 2, 14 |
| 4. neutralise, retan, dye and fatliquor | machine | 300 | | 1 retanning drum | 3 |
| 5. unload and pile on horses | hand | 20 | 1 chemical worker | | 4 |
| 6. drain on horses | machine | 720 | | horses | 5 |
| 7. set out | hand | 60 | 2 chemical workers | 1 setting-out machine | 6 |
| 8. dry | machine | 240 | | 1 vacuum or toggle dryer | 7 |
| 9. condition and stake | hand | 80 | 1 chemical worker | 1 staking machine | 8 |
| 10. buff grain and dedust | hand | 60 | 1 chemical worker | 1 buffing machine with dust extraction | 9 |
| 11. coat (base, colour and top coats) | hand | 90 | 2 chemical workers | 1 roller coater or spray booth with drying tunnel | 10 |
| 12. plate or emboss | hand | 40 | 1 chemical worker | 1 hydraulic plating press | 11 |
| 13. measure, grade and sort | hand | 30 | 2 chemical workers | 1 measuring machine | 12, 15 |
| 14. shave splits to lining thickness | hand | 50 | 1 chemical worker | 1 shaving machine | 1 |
| 15. stake splits, buff to a nap and dedust | hand | 40 | 1 chemical worker | 1 staking machine, 1 buffing machine with dust extraction | 8 |

Standard labour 1,075 person-minutes (about 17.9 hours). Elapsed time about 32 hours. To dry wet leather the setting-out step comes first, and the ILO's toggling, nailing and hang-drying are here a dryer.

- **The split.** Splitting at wet blue leaves the grain at upper thickness and the flesh split below it. The split is shaved to a lining's 0.8–1.0 mm (step 14) and drummed with the grain, so it takes the upper's colour. A lining in another colour would need a drum run of its own. After drying it is buffed on the flesh side to a suede nap (step 15), and skips the grain's coating and plating. The ILO's project finishes its splits the same way, as "suede shoe linings" ([ILO tanning](#sources), ch. IV). A suede lining must be dyed fast, or it rubs off on the wearer's socks. The two split steps' minutes are *my estimates*, from the grain's shaving and buffing scaled by area.
- **Times and chemicals.** The ILO's retanning, dyeing and fatliquoring run in smaller drums, two batches a day. Its quantities are percentages of shaved weight: 8% retanning agent, 1% acid dye, fatliquors and formic acid, in floats at 40–60 °C ([ILO tanning](#sources), ch. IV, stage 12). Scaled to this batch, and checked against the EU's proportions above, that gives about 60 kg of post-tanning and 30 kg of finishing chemicals (*my calculation*).
- **Water and effluent.** 6–10 m³ a tonne of raw hide for post-tanning and finishing ([BAT conclusions](#sources), table 1); 8 m³ a tonne gives 5 m³.
- **Waste.** Per tonne: tanned solids, shavings and trimmings about 225 kg, finished trimmings about 30 kg, buffing dust about 2 kg ([BREF](#sources), figure 3.1). The lower figure here assumes the splits are finished and used, not thrown away.
- **Energy.** About 190 kWh a batch (*my calculation*). The ILO's machine loads, scaled by hide (about 1 kWh a hide for shaving, 0.5 for buffing, 0.3 each for splitting and plating), give about 50 kWh, and shaving and buffing the splits about 10 more. Hot water for the drum floats at 40–60 °C takes about 70 kWh. Drying about 120 kg of water takes about 45 kWh by vacuum drying with a heat pump, at 1.37 MJ a kilogram ([BREF](#sources), table 4.26). The finish's drying tunnel takes about 20 kWh. Without a heat pump the drying would take 7.2 MJ a kilogram, about 240 kWh, and the batch about 400 kWh. In a tannery heated by fuel, the EU's figures put drying and hot water at about a third of all energy each, space heating at 17–20%, and machinery and process vessels at only 9–12% ([BREF](#sources), table 3.22).

### How many workers

The two recipes come to about **25 hours a batch, 1.2 hours a hide** of direct work, or about 2,400 hours a year for 98 batches (*my calculation*). With a quarter more for waiting and setting up, that is about 2 full-time chemical workers.

| Tannery | Hours of work a hide | Upper and split leather a worker a year |
| --- | --- | --- |
| ILO project, 200 hides a day, 88 workers ([ILO tanning](#sources), ch. IV, labour table) | About 3.7 | About 2,500 m² |
| Scenario: 5 chemical workers, 7,500 hours, about 1,960 hides | About 3.8 | About 2,300 m² |
| These recipes, about 2 workers | About 1.5 with pooled time | About 5,900 m² |
| German tanneries, 2007: 2,125 employees, 12.5 million m² ([BREF](#sources), table 1.3) | | About 5,900 m² (all employees) |
| Italian tanneries, 2007: 17,175 employees, 167 million m² | | About 9,700 m² (all employees) |

(Leather a worker a year is *my calculation* in every row. The ILO's hides are smaller, so its figure counts its own 2.6 + 1.12 m² a hide.)

The scenario's 7,500 hours are almost exactly the ILO's 1981 design, a tannery for a country short of capital. Its labour goes to hand fleshing on beams (7 workers), nailing leather out on 300 boards to dry (6), and padding finish on by hand (10) ([ILO tanning](#sources), ch. IV). A modern small tannery needs about two workers for the same leather, which matches the German average.

## Components works

### Sole moulding

The scenario's gate supplies "synthetic rubber", so the components works mixes its own compound. It does so on a two-roll mill, batch by batch, as small sole makers do. The compound is cured in a heated compression mould.

Inputs: synthetic rubber (SBR) 7.2 kg; fillers (silica, clay) 4.3 kg; process oil 0.7 kg; curatives and other compounding chemicals (zinc oxide, stearic acid, sulphur, accelerators, antioxidant, pigment) 0.8 kg; electricity 20 kWh.
Outputs: moulded soles with flash, 20 pairs (`main`).

| Step | Kind | Minutes | Crew | Equipment | After |
| --- | --- | --- | --- | --- | --- |
| 1. weigh ingredients | hand | 15 | 1 chemical worker | scale | |
| 2. mix and sheet off compound | hand | 30 | 1 chemical worker | 1 two-roll mill | 1 |
| 3. cut blanks by weight | hand | 20 | 1 chemical worker | | 2 |
| 4. mould and cure, 5 cycles of 4 pairs | machine | 40 | 1 chemical worker | 1 compression press with 4 stations, 4 sole moulds | 3 |
| 5. inspect, count and rack to cool | hand | 15 | 1 chemical worker | | 4 |

Standard labour 120 person-minutes (6 a pair).

- **Compound.** The mix here is about 55% rubber by weight, with silica or clay filler, oil and curatives (*my estimate*). One example of a sole compound has about 1.5 parts of sulphur per hundred of rubber, with accelerators and a silica filler ([shoe sole slides](#sources)). The 13 kg here covers 20 pairs at about 600 g a pair, plus about 8% for flash (*my estimate*). Sulphur and accelerators go in last, on the mill, for 4–6 minutes, so the compound can't start to cure ([University of Moratuwa](#sources)).
- **Curing.** A patent gives 3–6 minutes at 160–170 °C, within a range of 2–7 minutes; a press maker gives 2–15 minutes generally ([US 4072461](#sources); [Dunkes](#sources)). The press is process-paced: the operator loads one station while the others cure ([Slowing the machines](../../../research-opus5_5/slowing-machines.md#components-works)). A six-station sole press is sold with 8.8 kW of electric heating a station ([made-in-china listing](#sources)).
- **Electricity.** About 20 kWh a batch (*my estimate*): the mill's motor, and the press's platens and hydraulics at part duty. A 2025 study found 5.76 kWh a pair for injection-moulded soles ([MDPI](#sources)), a different process. Heating the moulds from cold each morning is setting up, and goes to pooled time.

The labour fits the scenario. With flash grinding, soles take about 8 minutes a pair, or about 5,300 hours a year, against the scenario's 6,000 hours of l for soles.

### Flash grinding

Inputs: moulded soles with flash, 20 pairs; electricity 1 kWh.
Outputs: soles, 20 pairs (`main`); rubber flash and dust, about 1 kg (`waste`, or ground to crumb and fed back into the compound as filler).

| Step | Kind | Minutes | Crew | Equipment | After |
| --- | --- | --- | --- | --- | --- |
| 1. trim flash | hand | 15 | 1 chemical worker | knife, scissors | |
| 2. grind edges | hand | 20 | 1 chemical worker | 1 grinding wheel with dust extraction | 1 |
| 3. count and pack in crate | hand | 5 | 1 chemical worker | | 2 |

Standard labour 40 person-minutes (2 a pair). Grinding is hand-fed and operator-paced ([Slowing the machines](../../../research-opus5_5/slowing-machines.md#components-works)).

### Thread works

Twisting filament yarn into thread, bonding it with resin so it runs cleanly through a needle at speed, and winding it onto cones. The yarn comes through the gate.

Inputs: polyester filament yarn 5.75 kg; bonding agent 0.3 kg; lubricant 0.1 kg; cones 25; electricity 27 kWh.
Outputs: bonded polyester thread, Tex 45, 125 km on 25 cones (`main`); yarn waste about 0.15 kg (`waste`).

| Step | Kind | Minutes | Crew | Equipment | After |
| --- | --- | --- | --- | --- | --- |
| 1. creel yarn | hand | 20 | 1 textile worker | | |
| 2. twist | machine | 210 | 1 textile worker | 1 twister, 24 spindles | 1 |
| 3. bond, dry, lubricate and wind onto cones | machine | 80 | 1 textile worker | 1 bonding and winding line | 2 |
| 4. inspect, label and pack | hand | 20 | 1 textile worker | | 3 |

Standard labour 330 person-minutes. The figures are *my estimates*: about 25 m a minute a spindle for a two-for-one twister, and a bonding line of 8 ends at about 200 m a minute. Tex 45 weighs 45 g a kilometre. Patents describe the process, twisting plied filaments and bonding them with a polymer by immersion or a lick roll, but no speeds ([US 5203939](#sources)).

A year's thread is about 1,000 km, or 1,150 km with Coats's 10–15% allowance for waste ([Coats thread guide](#sources)): **about 9 batches, 50 hours of work and 53 kg of yarn**. The scenario gives thread 1,250 hours.

### Braiding works

Braiding polyester laces, tipping them with acetate film and cutting them to length.

Inputs: polyester yarn 4.2 kg; acetate tipping film 0.25 kg; acetone 0.2 kg; bags 40; electricity 13 kWh.
Outputs: laces, 800 pairs, 90 cm (`main`); yarn and braid waste about 0.2 kg (`waste`).

| Step | Kind | Minutes | Crew | Equipment | After |
| --- | --- | --- | --- | --- | --- |
| 1. wind carrier bobbins | hand | 60 | 1 textile worker | 1 bobbin winder | |
| 2. load carriers and set up | hand | 30 | 1 textile worker | 1 braiding machine | 1 |
| 3. braid, 1,550 m | machine | 260 | 1 textile worker | 1 braiding machine, 6 heads of 16 carriers | 2 |
| 4. tip and cut | machine | 65 | 1 textile worker | 1 tipping machine | 3 |
| 5. pair, bundle and bag | hand | 40 | 1 textile worker | | 4 |

Standard labour 455 person-minutes. The braiding speed is *my estimate*, 60 m an hour a head, from makers' claims of 120–200 m an hour for fast machines and a description of a machine making "a gross (144 shoelaces) every thirty minutes" ([madehow](#sources); [vendor listings](#sources)). The tipping machine is quoted at 3,000 pieces an hour and taken here at half that. Tipping wraps acetate film, softened with acetone, round the braid at each lace length, and a heated die sets it ([madehow](#sources)). A lace is taken at about 2.5 g (*my estimate*).

A year's laces, 40,000 pairs, are **about 50 batches, 380 hours of work and 210 kg of yarn**. The scenario gives laces 1,500 hours.

## Checked against the scenario

| Product | Scenario, a year | Direct labour from the recipes, a year (*my calculation*) | |
| --- | --- | --- | --- |
| Shoes | l 62,500, of which shoemakers about 49,700 | 40,000 | Fits: about 20% pooled time |
| Upper leather | l 7,500 | About 2,400 | Fits the ILO's 1981 tannery, not a modern one: about 2 workers, not 5 |
| Soles | l 6,000 | About 5,300 | Fits |
| Thread | 1,250 in all | About 50, and about 53 kg of yarn | About 20 times too high |
| Laces | 1,500 in all | About 380, and about 210 kg of yarn | About 3 times too high |

The textile worker would have about 430 hours of thread and laces a year, a quarter of a full-time year.

## For the plans

Suggestions only. Nothing in the plans has been changed except a link to this note.

- **Lasts travel with the batch.** A last goes into the shoe at the first lasting step and comes out at the last, eight steps later. A [step](../data-model.md#step) lists its machines and tooling for its own minutes only. Lasts behave like the [asset kind](../data-model.md#asset-types) `container`, "moves with the batch": taken when the run starts, returned when a named step ends. The number of sets then limits how many crates can be in lasting at once. With an elapsed time of about 275 minutes and a crate an hour, the factory needs about 6 sets of 20 pairs.
- **Sizes.** Lasts, cutting dies and sole moulds come one per size, and a crate holds a run of sizes. Phase 1 can ignore sizes: a set of tooling covers one crate's run, and changing moulds and dies between sizes is setting up, in pooled time.
- **Overnight steps.** The tannery's soaking, liming, tanning and draining run through the night, unattended. The data model already allows a machine step with no crew ([gap 57](../gaps-decided.md#the-data)). The engine must let such a step run outside 08:00–16:00, while hand steps wait for the morning. *Adopted 2026-12-11: see [Steps and shifts](../simulation-engine.md#production).*
- **Minders.** The twister and the braiding machine need a minder to mend breaks, not a full-time crew. In real mills one person minds several: Marx's "more machinery to tent". The recipes give them a crew of one, because the model has [no share of a person's attention](../work-study.md#several-machines-for-one-person-and-machine-interference). At the shoe chain's volumes the difference is a few hundred hours a year.
- **The gate's list.** The recipes need several inputs the scenario's gate doesn't list:
  - insoles, toe puffs, heel stiffeners and shanks (UNIDO's "structural components");
  - sock lining material;
  - polyester yarn for the thread and the laces;
  - fillers and compounding chemicals for the rubber;
  - acetate tipping film and cones;
  - tannery chemicals in three groups: beamhouse and tanning, post-tanning, and finishing.

  The data model's units also need a count, `piece`, for hides, eyelets and cones.

  *Adopted 2026-12-11: see the gate's table in [The rest of the economy](../shoe-scenario.md#the-rest-of-the-economy), and `piece` in the [data model](../data-model.md#product).*
- **Splits as lining.** The tannery's finished suede split is the lining the ILO's project makes from its splits ("suede shoe linings"). Cowhide split is a common real lining, between the better pig, goat and calf linings and the textile of mass-market shoes.
  - *Enough for about half.* The tannery makes about 2,940 m² of split a year (98 batches × 30 m²). The factory cuts about 6,000 m² of lining (2,000 crates × 3.0 m²), and splits cut with more waste than grain leather, being irregular and thin at the edges. So the splits cover roughly 40–45% of the lining (*my calculation*). A real arrangement that fits is a leather quarter lining at the heel, where the wear is, with a textile vamp lining from the gate. The cutting recipe would then take two lining inputs.
  - *Where else it would go.* The recipe already finishes the split, and the waste figures assume it is used. If the factory keeps all its lining from the gate, the split needs another destination, such as out through the gate like the offcuts.
  - *The hours.* The split leaves the grain at step 1 of leather finishing, but the drum, the dryer and the sorting are shared. By the by-product method the split carries only its own steps 14 and 15, about 1.5 hours a batch, and the shared hours stay with the upper leather. Both go into the same shoe, so the hours a pair are the same however they are divided. What the chain saves is the lining the gate no longer supplies, less the split's own work and the chemicals it takes up in the drum.
  - *For the model.* The existing by-products leave through the gate (offcuts) or loop inside one unit (flash). The split would be the first to pass from one unit to another inside the chain.
- **The building's own energy.** Heating and lighting a building aren't any batch's, and in a cold climate heating may be the largest use. They are a unit's overhead, like support work. They could go to pooled time, metered by the building rather than by the step. The kWh in the recipes above are the processes' only.
- **Thread and laces.** Three ways out: (a) bring thread and laces through the gate and drop the textile worker; (b) let the components works make them for the rest of the economy too, sending most of them out through the gate as the shoe factory does its shoes; or (c) keep the small runs and give the textile worker a second employment ([gap 25](../gaps-decided.md#the-data)). Whichever is chosen, the figures in the [components works table](../shoe-scenario.md#components-works-invented-a-year) should come down.
- **The tannery's crew.** Either revise the tannery to about 2 chemical workers, or keep 5 and give it the ILO's less mechanised recipe, with hand padding and drying on boards. The second is a real choice a council might make, and the books would show its cost.

  *Decided 2026-12-12: the five stay for the proof of concept, with the recipes above unchanged, and the tannery is modernised later. See [gap 76](../gaps-decided.md#the-economics).*

## ledpup's prompt

> Research the recipes required to complete a function. We could start with just the ones directly related to shoes to begin with. They are:
>
> cutting, closing, lasting, finishing, tanning, leather finishing, sole moulding, flash grinding, thread works, braiding works

## Sources

Copies of the reports are kept in [plans/research-docs](../../research-docs/).

- **ILO 1982.** International Labour Office and UNIDO, *Small-Scale Manufacture of Footwear*, Technology Series, Technical Memorandum No. 2 (Geneva, 1982; ISBN 92-2-103079-2): chapter II, tables II.4 and II.5. [Local copy](../../research-docs/SMALL-SCALE%20MANUFACTURE%20OF%20FOOTWEAR.pdf), from [UNIDO](https://downloads.unido.org/ot/47/92/4792953/10001-15000_12099.pdf).
- **ILO tanning.** International Labour Office and UNIDO, *Tanning of Hides and Skins*, Technical Memorandum No. 1 (Geneva, 1981; UNIDO edition 1982, UNIDO/IS.326): chapter IV, the 200-hides-a-day project. [Local copy](../../research-docs/TANNING%20OF%20HIDES%20AND%20SKINS.pdf), from [UNIDO](https://downloads.unido.org/ot/47/92/4792620/10001-15000_11749.pdf).
- **UNIDO 2000.** Ferenc Schmél, *Structure of Production Costs in Footwear Manufacture*, UNIDO Leather and Leather Products Industry Panel, 14th session, Zlín, December 2000. [Local copy](../../research-docs/STRUCTURE%20OF%20PRODUCTION%20COSTS%20IN%20FOOTWEAR%20MANUFACTURE.pdf), from [leatherpanel.org](https://leatherpanel.org/sites/default/files/publications-attachments/structure_of_production_costs_in_footwear_manufacture.pdf).
- **Bally 1993.** Bally International for UNIDO, *Transfer of Technology in Footwear Manufacture and Quality Control: Appraisal Mission of Hungarian Footwear Industry*, project UC/HUN/92/195, May 1993. [Local copy](../../research-docs/APPRAISAL%20MISSION%20OF%20HUNGARIAN%20FOOTWEAR%20INDUSTRY.pdf), from [UNIDO](https://downloads.unido.org/ot/48/04/4804994/20001-_20398.pdf).
- **BREF.** European Commission, Joint Research Centre, *Best Available Techniques (BAT) Reference Document for the Tanning of Hides and Skins* (2013): figure 3.1, tables 1.3, 3.2, 3.22 and 4.26. [Local copy](../../research-docs/BEST%20AVAILABLE%20TECHNIQUES%20REFERENCE%20DOCUMENT%20FOR%20THE%20TANNING%20OF%20HIDES%20AND%20SKINS.pdf), from [INERIS](https://aida.ineris.fr/sites/aida/files/documents-bref/TAN_BREF_022013.pdf).
- **BAT conclusions.** Commission Implementing Decision 2013/84/EU of 11 February 2013, *Official Journal* L 45, 16 February 2013: tables 1 (water) and 6 (energy). [Local copy](../../research-docs/BAT%20CONCLUSIONS%20FOR%20THE%20TANNING%20OF%20HIDES%20AND%20SKINS.pdf), from [EUR-Lex](https://eur-lex.europa.eu/eli/dec_impl/2013/84/oj/eng).
- **Footwear.**
  - [Coats, men's formal shoes](https://www.coats.com/en/industries/footwear/applications/dress-and-casual/mens-formal-shoes/): thread and ticket by seam.
  - [Coats thread consumption guide](https://www.scribd.com/doc/132579890/Thread-Consumption-Guide-doc): allowance for waste.
  - [Amann, stitch types and thread requirement](https://knowledgehub.amann.com/amann-wiki/stitch-types-sewing-thread-requirement/): not read directly; the figures are from a search summary.
  - [Rejection data in the lasting section](https://www.universepg.com/ajeit/analysis-of-rejection-data-in-the-lasting-section-of-the-footwear-industry); [mechanised cement lasting](https://www.researchgate.net/publication/404029951_Manufacturing_Processes_In_The_Footwear_Industry_A_Study_Of_Mechanized_Cement_Lasting_Process): machine cycles.
  - Lace length charts: [Elerevyo via Walmart](https://www.walmart.com/ip/Elerevyo-2-Pair-Round-Athletic-Shoelaces-for-Sneakers-Boots-Running-Shoes/2231182988), [New Balance](https://www.newbalance.com/id/sizechart-accessories.html).
  - [MIT footwear energy study](https://calischs.pages.cba.mit.edu/energy/studies/footwear.html); [Cambridge IFM, Sustain 8 case study](https://engage.ifm.eng.cam.ac.uk/sustain-8-case-study-shoe-manufacturer_final/).
- **Tanning times.** [Tanning lecture slides](https://www.slideshare.net/slideshow/tanning-134629653/134629653) (soaking 8–20 hours); [Wikipedia, Liming](https://en.wikipedia.org/wiki/Liming_(leather_processing)) (about 18 hours, marked "citation needed").
- **Rubber soles.**
  - [US 4072461](https://image-ppubs.uspto.gov/dirsearch-public/print/downloadPdf/4072461): cure time and temperature.
  - [Dunkes rubber-moulding presses](https://www.dunkes.de/en/hydraulic-presses/rubber-molding-presses/); [made-in-china sole press listing](https://geekungpress.en.made-in-china.com/product/EwXteFYlAKhf/China-Compression-Molding-Press-for-Rubber-Sole.html).
  - [Shoe sole slides](https://www.scribd.com/presentation/74604283/Shoe-Sole1); [University of Moratuwa thesis](https://dl.lib.uom.lk/bitstreams/6548aa88-e722-481f-96a1-6631ee46f82e/download): compounding.
  - [MDPI, *Processes* 13 (2025) 3936](https://www.mdpi.com/2227-9717/13/12/3936): energy of injection-moulded soles.
- **Thread and laces.**
  - [US 5203939](https://patents.google.com/patent/US5203939): bonded thread.
  - [madehow, Shoelace](https://www.madehow.com/Volume-6/Shoelace.html); [braider listing](https://www.alibaba.com/product-introduction/High-Speed-16-32-48-Spindle_1600633697491.html): braiding and tipping.

  Vendor and patent figures say what is possible, not common practice.
- **Related notes.** [Slowing the machines](../../../research-opus5_5/slowing-machines.md); [Work study](../work-study.md); [the economic model's shoe chain](../../../research-opus5_5/fundamental-principles-economic-model.md#following-a-shoe-through-the-chain).

---

[↑ Simulator plans](../README.md#research)
