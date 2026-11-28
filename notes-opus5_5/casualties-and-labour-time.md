[↑ Notes and research](../README.md#comparisons-and-extensions)

---

# Casualties and labour time

ledpup's proposal: count the injuries, illnesses and deaths that go into making a product, and carry the count along the chain beside its production time, as the [carbon note](carbon-and-labour-time.md) proposes for fuels and gases. Units could then trial faster or slower ways of working and show what each costs in casualties as well as hours. This note checks what is already counted, how injuries are classified and weighted, whether anyone counts casualties per product, and sketches how the GIC's books could carry the record. It is a proposal only. It is a research note by Claude, written from a brief by ledpup. Points marked *my reading* or *my calculation* are interpretation or arithmetic, not something the sources say.

## ledpup's brief

> Who decides: no, it does not have to be the whole industry. We could track another metric: some sort of casualty value. I have no idea exactly how to calculate it, but the idea is we count injuries and deaths that go into the production of the shoe. It's as a proposal only right now, similar to how we're going to track carbon and N2O. I'd expect operational units to trial speeding up and slowing down various operations. If they reduce casualties, it can be justified. It may then be adopted across the industry.
>
> The WHO have some sort of illness or sickness free day value. That may be too coarse. A laceration that takes a week to recover to full health is not the same as losing a finger or being killed. We may need to collect the data at fine level at the operational unit and then reduce as it goes up into statistics. But I may be wrong about that. Maybe people are categorising already. What we know of certain is that they don't publish how many had to die to make the commodity.

It answers the "who decides" point in [Slowing the machines](slowing-machines.md#what-slowing-costs-in-the-books).

## Summary

- **The WHO measure is the DALY**, the disability-adjusted life year: years of life lost to early death plus years lived with a disability, each year weighted from 0 (full health) to 1 (death). It isn't coarse in itself. Worked per event, it already separates ledpup's three cases by orders of magnitude: a week's laceration is about 0.0003 of a healthy year, a lost finger at 35 about 1, a death at 35 about 45 (*my calculation*, with published weights). It becomes coarse when used as a national average.
- **People do categorise, finely.** Employers in the EU and US already record each injury by type, part of the body and days lost, with codes for permanent incapacity and death (ESAW, OSHA's log, the ILO's 1998 standard). The detail exists at the workplace. It isn't carried to the product.
- **No producer publishes deaths per commodity. Researchers estimate it.** Life-cycle studies put occupational harm in DALYs per product (an office chair: about 0.00001 DALY each) or per dollar of output, from industry averages. Deaths per terawatt-hour of electricity are the nearest thing to "how many had to die" that is published per product. None of it comes from the producer's own records.
- **Disease is most of it.** Of about 1.9 million work-related deaths in 2016, 81% were from disease, not injury, and long working hours alone were linked to about 750,000. The shoe chain has its own history: benzene glue and leukaemia in Istanbul, hexane glue and nerve damage in Italy and Japan, chromium and amputations in Bangladesh's tanneries. An injury count alone would miss most of the harm.
- **ledpup's instinct is right: record finely, combine later.** It is the same principle as the carbon proposal. There the record keeps each gas, and CO<sub>2</sub>e is worked out afterwards with whatever weights are chosen. Here the record keeps each event by kind and outcome, and a combined figure (DALYs or another) is worked out afterwards. The weights are contested: patient-derived weights would raise injury DALYs 2.6-fold. So they should stay a choice made in the open, revisable, never baked into the record.
- **What travels up the chain is numbers, not people.** The fine record, with names, stays with the unit and the medical centre. The unit passes on counts by category and the combined figure, divided over its output, exactly as production time is passed on.
- **A unit can run a trial.** Slower is not the same as safer, so the books need to show both what a pace costs in hours and what it saves in harm. A unit that runs slower and shows fewer casualties has its explanation for a production time above the average. Two cautions: a small unit has too few injuries to show a result for years, so trials need early signs (near misses, symptoms, exposure) or several units at once; and a figure that justifies a unit gives it a reason to under-report, so the record needs a second source.

## What is already counted

### At the workplace

| System | What is recorded per case | Severity |
| --- | --- | --- |
| ILO, 1998 resolution on occupational injury statistics | Fatal or non-fatal; days lost | Death within a year of the accident counts as fatal; days lost are calendar days unfit for work, up to a year; permanent incapacity is its own class ([ILO](https://www.ilo.org/resource/resolution-concerning-statistics-occupational-injuries-resulting); [ILOSTAT](https://ilostat.ilo.org/databases/osh/description/)) |
| EU, European Statistics on Accidents at Work (ESAW) | Type of injury, part of body, days lost, and more | Accidents with 4 or more days off are reported; codes for permanent incapacity and death ([Regulation 349/2011](https://eur-lex.europa.eu/eli/reg/2011/349/oj); [Eurostat](https://ec.europa.eu/eurostat/cache/metadata/en/hsw_acc_work_esms.htm)) |
| US, OSHA log (Form 300) and BLS surveys | Case description, days away, days on restricted duty, death | Recordable, days away or restricted, fatal |

So the fine-grained data ledpup asks for is already collected, at least in rich countries. Its weaknesses are known: under-reporting, a threshold that drops minor injuries, and almost nothing on disease, which shows up years later and usually somewhere else.

### For whole populations

The WHO and ILO's joint estimates count about **1.9 million work-related deaths in 2016**, 81% from disease and 19% from injury, and about 90 million healthy years lost. The biggest single cause was long working hours, linked to about 750,000 deaths, mostly from stroke and heart disease ([WHO](https://www.who.int/news/item/17-09-2021-who-ilo-almost-2-million-people-die-from-work-related-causes-each-year); [ILO](https://www.ilo.org/resource/technical-note-clarification-regarding-joint-whoilo-joint-estimates-work)). These are estimates from exposure and risk, not counts. They are made by country and cause, not by product.

### The DALY

A DALY adds two things ([WHO methods](https://cdn.who.int/media/docs/default-source/gho-documents/global-health-estimates/ghe2021_daly_methods.pdf)):

- **YLL**, years of life lost: for a death, the years between the age at death and a standard life expectancy.
- **YLD**, years lived with disability: duration × a **disability weight** between 0 and 1.

The weights come from surveys asking people to compare health states ([Salomon et al. 2015](https://pubmed.ncbi.nlm.nih.gov/26475018/)). Published values disagree. A face laceration is about 0.018 ([NIOSH-linked study](https://stacks.cdc.gov/view/cdc/261342)); the long-term loss of a finger other than the thumb is 0.030 in one table of GBD weights ([PLOS One table](https://pmc.ncbi.nlm.nih.gov/articles/PMC5085034/table/pone.0165480.t002)) and 0.005 in another paper. Weights taken from injured patients themselves would raise injury DALYs 2.6-fold over the GBD's ([UCL](https://discovery.ucl.ac.uk/id/eprint/1339323/1/journal.pmed.1001140.pdf)).

*My calculation*, for ledpup's three cases, for a worker aged 35, with about 45 years of life ahead:

| Case | Calculation | DALYs |
| --- | --- | --- |
| Laceration, a week to full health | 0.018 × 7 ÷ 365 | about 0.0003 |
| Finger lost | 0.030 × 45 years (or 0.005 × 45) | about 1.4 (or 0.2) |
| Killed | 45 years of life lost | about 45 |

So the DALY does tell them apart, by factors of thousands and tens. The problem isn't coarseness. It is that the weights are someone's judgement, and that population DALYs are estimated, not counted. Both point to ledpup's solution: count events, and apply weights afterwards.

### Per product

Researchers in life-cycle assessment do put occupational harm per product:

- Scanlon and others (2013) define a "work environment DALY", fatal and non-fatal, as a ratio to the physical amount an industry produces, for use along a product's life cycle ([*Environmental Health*](https://link.springer.com/doi/10.1186/1476-069X-12-21)).
- Huang and others (2023) work out non-fatal occupational DALYs for every US industry and carry them through an input–output model to the final product: from 6.1 to 298 DALYs per billion dollars, depending on the industry. An office chair comes to about 0.000011 DALY from injuries and illness, about the same as the harm from the chemicals released over its life ([*Environmental Science & Technology*](https://pubs.acs.org/esthag/article/57/32/11738/316110/System-Approach-for-Characterizing-and-Evaluating)).
- One lithium-ion battery study counts occupational accidents in DALYs alongside emissions ([*Int. J. LCA*](https://link.springer.com/article/10.1007/s11367-022-02084-3)).
- Deaths per terawatt-hour of electricity, mostly from air pollution but including accidents along the supply chain, are published for each energy source ([Our World in Data](https://ourworldindata.org/safest-sources-of-energy)).

All of these are estimates from industry averages, per dollar or per tonne, made by outsiders. ledpup's point stands for producers: no firm publishes, from its own records, how many were hurt or killed to make what it sells. *My reading:* in a market it would be a cost with no buyer. In the GIC's books, where every unit already publishes its production equation, it is a few more columns.

## The shoe chain's own record

- **Glue.** Benzene-based glues came into Turkey's shoe and slipper workshops around 1961. Muzaffer Aksoy's studies of about 28,500 shoe, slipper and handbag workers from 1967 to 1974 linked them to aplastic anaemia and leukaemia; cases fell when benzene was banned in Istanbul ([PubMed](https://pubmed.ncbi.nlm.nih.gov/15215669/); [PMC](https://pmc.ncbi.nlm.nih.gov/articles/PMC1469743)). In Italy and Japan in the 1960s and 1970s, n-hexane in shoe glues caused outbreaks of nerve damage, nearly 400 cases in the Italian literature by 1976; most recovered within six months to two years once removed from exposure ([NIOSH](https://stacks.cdc.gov/view/cdc/6579/cdc_6579_DS1.pdf); [PMC](https://pmc.ncbi.nlm.nih.gov/articles/PMC1008111)).
- **Tanning.** In Hazaribagh, Dhaka, Human Rights Watch found skin and respiratory disease from tanning chemicals, and limbs amputated by old, poorly maintained machinery ([HRW 2012](https://www.hrw.org/report/2012/10/08/toxic-tanneries/health-repercussions-bangladeshs-hazaribagh-leather)).
- **Repetition.** Footwear has a long record of musculoskeletal disorders ([Brazilian study](https://prg.ufpb.br/lat/contents/publicacoes/artigos/relationship-between-psychosocial-factors-and-musculoskeletal-disorders-in-footwear-industry-workers.pdf)), the harm most tied to pace ([Slowing the machines](slowing-machines.md#three-kinds-of-pace)).

The lesson for the record: the worst harms in the chain's history were diseases from exposure, with delays of months to years, not accidents. A casualty record limited to injuries would have shown benzene glue as safe.

## How the GIC's books could carry it

*This section is my reading*: a sketch, not a worked-out scheme. It follows the carbon note's [sketch](carbon-and-labour-time.md#how-the-gics-books-could-carry-it).

### What each operational unit records

Beside its production equation, each unit would keep, per period:

1. **Events**, each with the date, the function or machine, the kind of injury or illness, the part of the body, the days actually lost (counted, not estimated), and the outcome: full recovery, a lasting impairment (described), or death. A coding like ESAW's would do.
2. **Exposures**, for harms that come later: hours worked with each hazardous substance and its measured concentration, noise, vibration, night work, cycle time and force for repetitive work. Life-cycle research already turns measured concentration and labour hours into DALYs per hour worked ([*ES&T* 2015](https://pubs.acs.org/esthag/article-abstract/49/14/8741/779130/Impact-of-Occupational-Exposure-to-Chemicals-in-Life-Cycle-Assessment-A-Novel-Characterization-Model-Based-on-Measured-Concentrations-and-Labor-Hours)). This is to injuries what fuel burned is to gases released: the record of the cause, kept because the effect arrives late.
3. **Near misses**, which are many times more common than injuries and give a small unit something to measure.

The record with names stays with the unit's council and the medical centre. The town in the simulation already has one ([shoe scenario](../plans/simulator/shoe-scenario.md#units-buildings-and-functions)).

### How it travels

Each product carries forward its production time and, beside it, a casualty record: counts by category (deaths, lasting impairments by kind, days lost) and the exposure hours, made up of what its inputs arrived with plus the unit's own for the period, divided over its output. A pair of shoes would carry the tannery's, the components works' and the power station's share, as it carries their hours.

A combined figure, in DALYs or whatever measure the councils choose, is worked out from the counts at any point, with weights that are published and can be revised. The counts are never replaced by it, as gases are never replaced by CO<sub>2</sub>e.

ledpup's "reduce as it goes up" is how it works: the unit holds events; the transfer holds counts and the combined figure; the statistics hold sums. Nothing personal leaves the unit. In a unit of five, even counts by category can identify someone, so small units might report only the combined figure upward (*my reading*).

### What it decides

Like the carbon record, it pays no one and charges no one. It informs:

- **Trials of method.** A unit tries a slower (or faster) pace on one function. Its hours per pair rise (or fall); its casualty record shows what that bought.
- **Choices between methods.** Two methods meet the same need: the record shows hours and harm side by side, as the carbon note's ratio shows hours and carbon. *My calculation*, a sketch of a ratio: hours added per DALY avoided. In the [slowing note](slowing-machines.md#what-slowing-costs-in-the-books), all work 20% slower adds about 12,500 hours a year to the shoe factory; if that avoided one lost finger a year (1.4 DALYs with the weight above), it is about 9,000 hours per DALY. The councils, not the formula, say whether that is worth it.

## Who decides: a unit can go first

This changes the conclusion of [Slowing the machines](slowing-machines.md#what-slowing-costs-in-the-books), which said a slower pace must be agreed across the branch.

The GIC's rule is that a unit's product passes on at the branch's social average production time. A unit well above it "cannot replace its inputs", and the branch asks it to explain ([8 d](../Documents/fundamental_principles/08_Average_Working_Hour_as_Basis_of_Production.md#d-the-difference-in-company-productivity)). The book's own list of reasons a unit differs (location, machines, organisation) are explanations, not offences. The casualty record gives a unit a new and checkable explanation: we take 10% longer per pair, and here is what it saved. The branch can accept it, and if the trial holds up, other units adopt the method and the average itself moves. That is ledpup's sequence: trial in one unit, justification by the record, adoption by the industry.

*My reading* on the gap a trial opens: while it runs, the unit's books show a shortfall against the average. Two ways to cover it, both in the book's terms: the branch accepts the unit as above average and the difference is absorbed in the average (as with a unit with a poor location); or the trial is booked as public work, like research, under the general social work budget, which the council congress sets in advance ([10 g](../Documents/fundamental_principles/10_The_General_Social_Work.md#g-the-payout-factor)). The second makes the cost visible and limits it to the trial.

## Problems to solve

- **Small numbers.** *My calculation:* at 3 to 4 recordable injuries per 100 workers a year, about the rate in US manufacturing, a 40-person factory has one or two a year. Showing that a new pace halved them would take many years. Trials need early signs (near misses, symptom surveys, measured exposure and cycle time), or the same trial run in several units and pooled.
- **Honest reporting.** Once a casualty figure can justify a unit's methods, the unit has a reason to under-report. In US studies, reporting fell by half where workers were disciplined for injuries ([CDC](https://stacks.cdc.gov/view/cdc/194377/cdc_194377_DS1.pdf)); bonuses for low injury rates are the other known risk ([GAO-10-10](https://www.gao.gov/assets/a298515.html)). The GIC removes the worker's reason to hide an injury, since the ill and injured are credited their usual hours ([gap 9](../plans/simulator/gaps-decided.md#the-economics)). The council's reason remains. The fix is a second source: the medical centre's records, kept separately from the unit's report. In the simulation's terms, what happened and what was reported are already kept apart ([dishonesty](../plans/simulator/gaps-decided.md#the-simulation)).
- **Disease and delay.** A cancer from a solvent appears decades later, perhaps after the unit has closed. The exposure record is the only way to book it at the time. Weights for exposures come from epidemiology and will change; the exposure hours won't.
- **Who sets the weights.** A finger at 0.005 or 0.030 changes a combined figure sixfold. The carbon note's answer serves: keep the raw record, publish the weights, let the councils choose and revise them.
- **Harm outside the workplace.** Pollution from a tannery harms neighbours who don't work there; road deaths come from freight. These are casualties of production too. They could be a second column, as the carbon record is a column of harm to everyone.
- **Not a price.** It must not become a cost in hours, or a premium paid for danger. Paying more for dangerous work is how capital buys risk. The GIC's equal hour rules it out, and the record should stay bookkeeping, as gap 50 says of greenhouse gases.

## For the plans

Suggestions only; nothing in the plans has been changed.

- Treat the casualty record like greenhouse gases in [gap 50](../plans/simulator/gaps-decided.md#the-economics): out of scope for now; when it comes in, recorded beside production time, never converted into it.
- When it comes in: an Event (person, unit, function, tick, kind, body part, days lost, outcome) written by the medical centre, separate from the unit's report; exposure hours per function in the recipe; batches carry the counts forward. The engine already draws breakdowns and absence from the seed; injuries could be drawn the same way, with a rate that rises with pace and machine speed.

## Sources

- Standards: [ILO 1998 resolution](https://www.ilo.org/resource/resolution-concerning-statistics-occupational-injuries-resulting); [ILOSTAT definitions](https://ilostat.ilo.org/databases/osh/description/); [EU Regulation 349/2011](https://eur-lex.europa.eu/eli/reg/2011/349/oj); [Eurostat ESAW metadata](https://ec.europa.eu/eurostat/cache/metadata/en/hsw_acc_work_esms.htm)
- Burden: [WHO/ILO, 2021](https://www.who.int/news/item/17-09-2021-who-ilo-almost-2-million-people-die-from-work-related-causes-each-year); [ILO technical note](https://www.ilo.org/resource/technical-note-clarification-regarding-joint-whoilo-joint-estimates-work); [WHO DALY methods](https://cdn.who.int/media/docs/default-source/gho-documents/global-health-estimates/ghe2021_daly_methods.pdf)
- Weights: [Salomon et al. 2015](https://pubmed.ncbi.nlm.nih.gov/26475018/); [NIOSH-linked injury weights](https://stacks.cdc.gov/view/cdc/261342); [GBD weights table (PLOS One)](https://pmc.ncbi.nlm.nih.gov/articles/PMC5085034/table/pone.0165480.t002); [patient-derived weights](https://discovery.ucl.ac.uk/id/eprint/1339323/1/journal.pmed.1001140.pdf). The finger weights were not checked against the original GBD table.
- Per product: [Scanlon et al. 2013](https://link.springer.com/doi/10.1186/1476-069X-12-21); [Huang et al. 2023](https://pubs.acs.org/esthag/article/57/32/11738/316110/System-Approach-for-Characterizing-and-Evaluating); [exposure per labour hour, 2015](https://pubs.acs.org/esthag/article-abstract/49/14/8741/779130/Impact-of-Occupational-Exposure-to-Chemicals-in-Life-Cycle-Assessment-A-Novel-Characterization-Model-Based-on-Measured-Concentrations-and-Labor-Hours); [battery study](https://link.springer.com/article/10.1007/s11367-022-02084-3); [Our World in Data, energy](https://ourworldindata.org/safest-sources-of-energy)
- Shoe chain: [Aksoy (PubMed)](https://pubmed.ncbi.nlm.nih.gov/15215669/); [benzene and shoe workers (PMC)](https://pmc.ncbi.nlm.nih.gov/articles/PMC1469743); [n-hexane (NIOSH)](https://stacks.cdc.gov/view/cdc/6579/cdc_6579_DS1.pdf); [n-hexane in Italy (PMC)](https://pmc.ncbi.nlm.nih.gov/articles/PMC1008111); [HRW, *Toxic Tanneries*](https://www.hrw.org/report/2012/10/08/toxic-tanneries/health-repercussions-bangladeshs-hazaribagh-leather); [footwear musculoskeletal disorders](https://prg.ufpb.br/lat/contents/publicacoes/artigos/relationship-between-psychosocial-factors-and-musculoskeletal-disorders-in-footwear-industry-workers.pdf)
- Reporting: [CDC, carpenters](https://stacks.cdc.gov/view/cdc/194377/cdc_194377_DS1.pdf); [GAO-10-10](https://www.gao.gov/assets/a298515.html)
- GIC, *[Fundamental Principles](../Documents/fundamental_principles/README.md)*, [8 d](../Documents/fundamental_principles/08_Average_Working_Hour_as_Basis_of_Production.md#d-the-difference-in-company-productivity), [10 g](../Documents/fundamental_principles/10_The_General_Social_Work.md#g-the-payout-factor)
- Related notes: [Slowing the machines](slowing-machines.md); [Carbon and labour time](carbon-and-labour-time.md)

---

[↑ Notes and research](../README.md#comparisons-and-extensions)
