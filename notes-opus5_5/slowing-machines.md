[↑ Notes and research](../README.md#comparisons-and-extensions)

---

# Slowing the machines

The simulator plans say "Machines set the pace of machine work" ([README](../plans/simulator/README.md#decisions-taken-from-the-brief), from [gap 10](../plans/simulator/gaps-decided.md#the-economics)). ledpup asked how far the machines of the shoe chain, and others, can be slowed to a pace that suits the people working them, and whether that needs new machines or can be done to the old ones. This note works through it. It is a research note by Claude, written from a brief by ledpup. Points marked *my reading* or *my calculation* are interpretation or arithmetic, not something the sources say.

## Summary

- **The comment overstates it.** What the plans mean is narrower: a fast worker cannot make a machine's own cycle shorter. That is true. But it doesn't follow that machines set the pace of the *people*. In most of the shoe chain they don't.
- **Three kinds of pace.** (1) **Operator-paced** machines run when the worker triggers them: the clicking press, the sewing machine, most lasting machines. The worker sets the rhythm, and the pressure to hurry comes from a quota or a piece rate, not the machine. (2) **Process-paced** machines run for a time fixed by physics or chemistry: tanning drums, sole moulds, boilers. The worker tends them but isn't driven by them. (3) **Line-paced** work is where a conveyor or an indexing table brings the next piece whether the worker is ready or not. Only this kind sets a human pace, and its speed is a setting chosen by management, not a property of the machine.
- **Slowing is mostly a setting or a cheap retrofit.** A conveyor gets a variable-frequency drive; a sewing machine's clutch motor is swapped for a servo motor with a top-speed limit; a rotary moulding table's index time is lengthened; buffers go in between stations so no one waits on, or is chased by, the line. None of these needs a new machine. The limits are a drive's lowest stable speed and, in some processes, quality (an over-cured sole, a coating line that only works at one speed). Neither of those paces a person.
- **The bigger change is organisation, not machinery.** Volvo's Uddevalla plant (1989–93) built whole cars at stationary docks, with no line and so no machine pacing, at productivity about the European average and better than Volvo's own line plants. The line is a choice.
- **What slowing costs in hours.** In the book's shoe factory, wear on machines and building is 1,250 of 125,000 hours a year, 1%. Even doubling the machines to run each at half speed adds about 1% to a pair (*my calculation*). The real cost is labour: if tending hours rise with machine time, 20% slower work adds about 12,500 hours, and a pair goes from 3.125 to about 3.44 hours. That is a choice the books make visible. One unit can try it first, if it can show what the slower pace saves in injuries and illness; see [Casualties and labour time](casualties-and-labour-time.md).
- **Capital speeds machines up, and builds them to be sped up.** Marx describes intensification after the Factory Acts as "increasing the speed of the machinery, and … giving the workman more machinery to tent" (*Capital* I, ch. 15, 3 c). He adds that this needed improved machines. Running a machine slower doesn't: speed and the number of machines per worker are settings of the machine, and both can be turned back (*my reading*).

## Where the comment comes from

[Gap 10](../plans/simulator/gaps-decided.md#the-economics) settles that pay never depends on speed but production time does. Each person has a pace of their own; a recipe splits its time per batch into machine minutes, "which runs at the machine's pace whoever tends it", and hand minutes, which run at the crew's pace ([data model](../plans/simulator/data-model.md#function)). The README shortens that to "Machines set the pace of machine work".

As modelling, that is right: a recipe's machine minutes don't shrink for a fast crew. The phrase in ledpup's memory, "machines determine the rate of production", is a reading the plans invite but don't state. Machine minutes are fixed **within** a run of the simulation; this note asks whether they are fixed **between** societies, that is, whether a workers' council could change them. They can, and the plans treat them as a property of the machine type when they are closer to a setting chosen by the people running it.

## Three kinds of pace

| Kind | Who starts each cycle | What fixes its length | Does it pace the worker? | Examples in the chain |
| --- | --- | --- | --- | --- |
| Operator-paced | The worker (pedal, two-hand control, lever) | The worker's own rhythm, within the machine's top speed | No; a quota or piece rate does | Clicking press, closing (sewing) machines, lasting machines, flash grinder, splitting machine fed by hand |
| Process-paced | The worker loads it; it runs on its own | Chemistry or physics: cure, cooling, tanning, heating | Only at loading and unloading, and the times are long | Tanning drums, sole moulds, boilers and turbines, water treatment |
| Line-paced | The conveyor or table brings the next piece | A speed or index time set by management | Yes | A making-room conveyor, a rotary moulding table with a loading station, a finishing line |

The evidence on health follows the third row. Machine-paced work raises strain in most studies, and minimum strain is usually found with workers at their own pace ([Purdue 1981, via NIOSH](https://stacks.cdc.gov/view/cdc/198907/cdc_198907_DS1.pdf)). Work done 20% faster than a self-chosen speed raises the risk of injury in a laboratory study of object transfers ([NIOSH](https://stacks.cdc.gov/view/cdc/211680/cdc_211680_DS1.pdf)). Cycles shorter than 30 seconds count as "highly repetitive", and that matters more for carpal tunnel syndrome than force does (Silverstein, Fine and Armstrong 1987, [via NIOSH](https://stacks.cdc.gov/view/cdc/185178/cdc_185178_DS1.pdf)). The evidence isn't one-sided: piece-rate work, which is self-paced in name, also carries high risk, because workers paid by the piece cut their own rest between cycles ([*Ergonomics* 2010](https://informahealthcare.com/doi/abs/10.1080/00140139.2010.520745)). *My reading:* what hurts is pace driven from outside, by a line or by pay, and the GIC removes the second of these already, because an hour is credited as an hour whatever is made in it.

## Machine by machine

### Shoe factory

- **Clicking press (cutting).** The operator places the die and trips each stroke; on modern presses both hands must stay on the controls for the stroke to complete ([OSHA](https://www.osha.gov/etools/machine-guarding/presses/two-hand-controls); [United Shoe Machinery patent, 1941](https://patents.google.com/patent/US2237449)). The press doesn't set the pace at all. Nothing to change.
- **Closing (sewing) machines.** The machinist sets the speed with the pedal. Older industrial machines run a clutch motor that spins all day and is slipped in by the pedal; the standard retrofit is a servo motor, which runs only while the pedal is pressed and has an adjustable top speed and a slow start ([Sailrite](https://www.sailrite.com/How-to-Upgrade-Your-Clutch-Motor-to-a-Workhorse-Servo-Motor); [AllBrands](https://allbrands.com/products/11456)). It fits the existing machine, pedal linkage and table, sometimes with a longer belt. This is refurbishment, and it also saves power and noise.
- **Lasting machines.** Operator-cycled: the worker positions the upper on the last and starts each pull and tack. *My reading*; no source found on their controls.
- **The making-room conveyor.** The one machine in the factory that sets a human pace, where a factory has one. Conveyors are slowed by fitting a variable-frequency drive to the existing motor. The cautions are practical: the drive must be rated for constant torque, the motor must suit a drive (or be replaced, which is a part, not a new conveyor), and there is a lowest stable speed: in one case 6 Hz was still too fast and a motor designed for 1 Hz was fitted ([Industrial Monitor Direct](https://industrialmonitordirect.com/blogs/knowledgebase/retrofitting-a-standard-ac-motor-with-a-vfd-application-considerations-and-motor-suitability); [Nidec](https://acim.nidec.com/drives/control-techniques/-/media/controltechniques/documents/industry-solutions/conveyors.ashx?la=en-us); [Baldor](https://www.baldor.com/mvc/DownloadCenter/Files/9AKK108397)). Better than slowing the line is taking it out: racks on castors, with a few pairs of buffer between stations, so each worker takes the next pair when ready.

### Components works

- **Sole moulding.** The cycle is set by the material: cooling for thermoplastics, cure for rubber and polyurethane. One patent gives about 1.5 minutes of cooling and a cycle of about 2.5 minutes, and notes that the cycle lengthens when one operator tends several machines ([USPTO 4134955](https://image-ppubs.uspto.gov/dirsearch-public/print/downloadPdf/4134955)). Two-station machines can be "used generally as quickly as the operator desires" ([US3358333A](https://patents.google.com/patent/US3358333)). On a rotary table the operator loads at one station while the moulds index round; the time between soles is set by the number of stations and the index time ([USPTO 4671755](https://image-ppubs.uspto.gov/dirsearch-public/print/downloadPdf/4671755)). The number of stations is chosen to match the cure time, and a station can be skipped while the table keeps turning ([Macplas](https://macplas.it/en/node/10886)). So the loading station is line-paced, and the fix is to lengthen the index (a controller setting) or leave stations empty. The limit: a rubber sole left too long in a hot mould over-cures, so the extra time should go at the loading station, not in the mould (*my reading*).
- **Flash grinding.** Hand-fed. Operator-paced.
- **Thread and braiding works.** These machines run unattended for long stretches; the worker's load is the number of machines tended and the rate of breaks to mend. Braiders have long had variable-speed drives, even adjusted as the carriers empty ([US4716807](https://uspto.report/patent/grant/4716807)). The pressure here is Marx's second method, more machines per worker, and the remedy is fewer machines per worker, not slower machines.

### Tannery

Tanning is done in drums turning at about 5 to 12 revolutions a minute for hours: one chrome tannage takes about 16 hours with pickling, a conventional sequence 7 to 9 ([USPTO 4919680](https://image-ppubs.uspto.gov/dirsearch-public/print/downloadPdf/4919680); [USPTO 4348201](https://image-ppubs.uspto.gov/dirsearch-public/print/downloadPdf/4348201)). The drum sets no human pace. The work that wears tannery workers is loading and unloading heavy wet hides, feeding splitting and setting-out machines by hand, and the chemicals. Those are questions of lifting aids, ventilation and crew size, not of speed.

### Power station and waterworks

Continuous processes: operators watch, adjust and repair. The machines don't pace anyone; the strain is shift work and night work, which the plans already put in the workers' council's hands ([Workers' democracy](../plans/simulator/workers-democracy.md)).

### Beyond the chain

- **Meat and poultry.** The clearest case of line speed as a policy. In the United States the maximum line speed is set by regulation: 140 birds a minute for young chickens and 1,106 pigs an hour, with proposals in February 2026 to raise the first to 175 and remove the second ([Federal Register](https://www.federalregister.gov/documents/2026/02/19/2026-03228/maximum-line-speed-under-the-new-swine-slaughter-inspection-system-nsis); [Food Dive](https://www.fooddive.com/news/usda-poultry-pork-meat-processing-faster/742950/)). The same lines run at either speed: what changes is a number.
- **Cars.** Bill Watson's Detroit engine plant of 1968 shows workers taking the pace back by stopping the line ([Counter-Planning on the Shop Floor](../notes/From_Wildcat_Strike_to_Total_Self-Management/Counter-Planning_on_the_Shop_Floor.md)). Volvo's Kalmar plant (1974) replaced the line with carriers that moved between team areas, and Uddevalla had "no machines and therefore no machine pacing": a team took about two hours over a quarter of a car. Uddevalla's productivity and flexibility were better than Volvo's line plants, its quality higher on average but more variable, and its productivity about the European average when closure was announced in 1992 ([Belfer Center](https://www.belfercenter.org/publication/technological-change-and-its-institutional-constraints-politics-production-volvo); [Chalmers](https://research.chalmers.se/en/publication/?id=2035)).
- **Where speed really is fixed.** Some continuous processes only work in a narrow speed band: float glass, paper machines, extrusion and coating lines. Slowing them spoils the product or wastes energy. But nobody in them is paced by the line: the work is monitoring. *My reading:* the machines that cannot be slowed are mostly the ones that don't pace people.

## New machines or refurbished?

Mostly neither: a setting, a part, or a change of layout.

| Change | What it takes | New machine? |
| --- | --- | --- |
| Slow a conveyor or indexing table | Variable-frequency drive on the existing motor; sometimes a motor rated for low speed | No |
| Cap a sewing machine's top speed | Servo motor in place of the clutch motor | No |
| Lengthen a rotary table's index | Controller setting, or empty stations | No |
| Decouple stations | Buffers, racks, trolleys; remove the conveyor | No |
| Fewer machines per worker | More workers; the machines stay | No |
| Process with a fixed speed band (glass, paper, coating) | Not needed: no one is paced by it | No |
| A machine whose motion is itself harmful (forceful, awkward, very short cycle) | Redesign of the task or the machine | Sometimes |

New machines come in where the harm is in the design, not the speed: a task that needs a pinch grip thousands of times a day, or a cycle too short to vary. That is an ergonomic redesign, and in a society that counts in hours it would be done when the machine is replaced anyway, since its wear is already in the books (*my reading*).

The reason capitalist machines run fast is that the machine is an investment that must be paid off, and every hour it stands idle is lost interest. Marx's account of intensification is that once the Factory Acts shortened the working day, capital squeezed more labour into each hour:

> So soon as that shortening becomes compulsory, machinery becomes in the hands of capital the objective means, systematically employed for squeezing out more labour in a given time. This is effected in two ways: by increasing the speed of the machinery, and by giving the workman more machinery to tent. Improved construction of the machinery is necessary, partly because without it greater pressure cannot be put on the workman, and partly because the shortened hours of labour force the capitalist to exercise the strictest watch over the cost of production.

(*Capital* I, [ch. 15, 3 c, "Intensification of Labour"](https://www.marxists.org/archive/marx/works/1867-c1/ch15.htm#S3c), Moore and Aveling translation as on marxists.org; "tent" is an old form of "tend".) His examples are redesigns: faster pistons, lighter shafting, and "imperceptible alterations of detail, such as those which ten years ago increased the speed of the spindles in self-acting mules by one-fifth". So speeding up took new or rebuilt machines. *My reading:* slowing down is the easy direction. A machine built to run fast can run slower, and a worker can be given fewer machines, without rebuilding anything. Marx's own example of a speed change in the same section is small: when the Preston mill owner Robert Gardner cut the day to eleven hours in 1844, his spinning and carding rooms ran "an increase of 2% in the speed of the machines".

## What slowing costs in the books

*My calculation*, from the shoe factory's figures ([shoe scenario](../plans/simulator/shoe-scenario.md#shoe-factory-the-books-figures-a-year)):

| Change | f | l | Hours a pair |
| --- | --- | --- | --- |
| As in the book | 1,250 | 62,500 | 3.125 |
| Machines run 20% slower; more machines bought to keep 40,000 pairs, but no more labour | about 1,500 | 62,500 | about 3.13 |
| All work 20% slower (machines and the people tending them) | about 1,500 | about 75,000 | about 3.44 |

Wear on machines is a small share of a pair, so slower machines alone cost almost nothing. A machine run slower may also wear less per hour, which would lower f further; that depends on the machine and isn't counted here. What costs hours is people working more slowly. That cost is real, and the books show it, which is the point: the community can see what a gentler pace costs in hours and decide.

Marx's *Critique of the Gotha Programme* says labour, "to serve as a measure, must be defined by its duration or intensity" ([text](../Documents/Critique_of_the_Gotha_Programme-certificates.md)). The GIC counts duration only. Intensity never enters the books directly; it shows up as production time. *My reading:* that is what makes slowing possible without anyone losing pay, and also what makes it visible.

One constraint from the GIC's own rules: products pass on at the branch's social average, and a unit well above that average "cannot replace its inputs" and is asked to explain ([8 d](../Documents/fundamental_principles/08_Average_Working_Hour_as_Basis_of_Production.md#d-the-difference-in-company-productivity); [the model note](fundamental-principles-economic-model.md#control)). A factory that slows down with nothing to show for it looks unproductive.

This note first concluded that a slower pace must therefore be agreed across the whole branch. ledpup disagreed (2026-11-28): a unit can trial a faster or slower pace on its own, justify it by a record of the injuries, illnesses and deaths it avoids, and the method can then be adopted across the industry, which moves the average. That record is worked through in [Casualties and labour time](casualties-and-labour-time.md#who-decides-a-unit-can-go-first).

## For the plans

Suggestions only; nothing in the plans has been changed.

- **Reword the README line** to say what gap 10 says: "A crew's pace changes hand time, not machine time." It is the machine cycle that is fixed, not the pace of work.
- **Machine speed as a setting.** Give a machine a speed setting between a minimum and a maximum on its MachineType, chosen by the unit's workers' council. Machine minutes per batch scale with it. The shoe scenario's default stays the book's figures.
- **Line pacing as an option.** A function could be marked line-paced (a conveyor or rotary table) or not. Where it is, the slowest member of the crew sets the batch time; where it isn't, buffers let each person work at their own pace. That would let the simulation show the difference.
- **A unit's trial of a slower pace**, justified by a casualty record and then adopted by the branch, with the social average moving, as a later scenario ([Casualties and labour time](casualties-and-labour-time.md#for-the-plans)).

## ledpup's prompt

> There is a comment by Claude says something similar to "machines determine the rate of production". Research, for the shoe factory and precursors, perhaps beyond, the extent to which machines can be altered to slow down. Do new machines need to be produced to operate at a comfortable speed for humans (i.e., not for the interests of capital) or can they be refurbished?

## Sources

- Marx, *Capital* I, [ch. 15, section 3 c, "Intensification of Labour"](https://www.marxists.org/archive/marx/works/1867-c1/ch15.htm#S3c); *[Critique of the Gotha Programme](../Documents/Critique_of_the_Gotha_Programme-certificates.md)*
- GIC, *[Fundamental Principles](../Documents/fundamental_principles/README.md)*, [8 d](../Documents/fundamental_principles/08_Average_Working_Hour_as_Basis_of_Production.md#d-the-difference-in-company-productivity)
- Watson, [*Counter-Planning on the Shop Floor*](../notes/From_Wildcat_Strike_to_Total_Self-Management/Counter-Planning_on_the_Shop_Floor.md)
- Pace and health: [NIOSH (Purdue 1981, poultry inspection)](https://stacks.cdc.gov/view/cdc/198907/cdc_198907_DS1.pdf); [NIOSH (pace and object transfers)](https://stacks.cdc.gov/view/cdc/211680/cdc_211680_DS1.pdf); [*Ergonomics* 2010 (autonomy and piecework)](https://informahealthcare.com/doi/abs/10.1080/00140139.2010.520745); [Silverstein, Fine and Armstrong (via NIOSH)](https://stacks.cdc.gov/view/cdc/185178/cdc_185178_DS1.pdf)
- Machines: [OSHA two-hand controls](https://www.osha.gov/etools/machine-guarding/presses/two-hand-controls); [clicking machine patent](https://patents.google.com/patent/US2237449); [Sailrite servo retrofit](https://www.sailrite.com/How-to-Upgrade-Your-Clutch-Motor-to-a-Workhorse-Servo-Motor); [AllBrands servo](https://allbrands.com/products/11456); [VFD retrofit considerations](https://industrialmonitordirect.com/blogs/knowledgebase/retrofitting-a-standard-ac-motor-with-a-vfd-application-considerations-and-motor-suitability); [Nidec conveyors](https://acim.nidec.com/drives/control-techniques/-/media/controltechniques/documents/industry-solutions/conveyors.ashx?la=en-us); [Baldor low-speed case](https://www.baldor.com/mvc/DownloadCenter/Files/9AKK108397); sole moulding patents [4134955](https://image-ppubs.uspto.gov/dirsearch-public/print/downloadPdf/4134955), [US3358333A](https://patents.google.com/patent/US3358333), [4671755](https://image-ppubs.uspto.gov/dirsearch-public/print/downloadPdf/4671755); [Macplas on rotary tables](https://macplas.it/en/node/10886); [braider speed control](https://uspto.report/patent/grant/4716807); tanning patents [4919680](https://image-ppubs.uspto.gov/dirsearch-public/print/downloadPdf/4919680), [4348201](https://image-ppubs.uspto.gov/dirsearch-public/print/downloadPdf/4348201). Vendor and patent sources describe what is possible, not common practice.
- Line speed rules: [Federal Register, 19 February 2026](https://www.federalregister.gov/documents/2026/02/19/2026-03228/maximum-line-speed-under-the-new-swine-slaughter-inspection-system-nsis); [Food Dive](https://www.fooddive.com/news/usda-poultry-pork-meat-processing-faster/742950/)
- Volvo: [Belfer Center](https://www.belfercenter.org/publication/technological-change-and-its-institutional-constraints-politics-production-volvo); [Chalmers](https://research.chalmers.se/en/publication/?id=2035)
- Related notes: [The economic model of the *Fundamental Principles*](fundamental-principles-economic-model.md); [simulator gap 10](../plans/simulator/gaps-decided.md#the-economics)

---

[↑ Notes and research](../README.md#comparisons-and-extensions)
