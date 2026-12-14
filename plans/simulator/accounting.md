[↑ Plans](README.md)

---

# Accounting

The books are the point of the simulation: they are where the hours accumulate. This plan turns the book's equations ([The equations](../../research-opus5_5/fundamental-principles-economic-model.md#the-equations)) into rules the [simulation engine](simulation-engine.md) applies. Records are defined in the [data model](data-model.md#the-books).

## Numbers

- Hours are held as **integer seconds**. Work is logged by the minute (one tick) and machine time by the second, so recording never rounds. A decimal unit such as the micro-hour would not do this: a minute is 16,666⅔ micro-hours.
- Seconds are held as 64-bit integers (C#'s `long`), exact up to about 9 × 10<sup>18</sup>. The book's whole economy (1,408 million hours, [E2](../../research-opus5_5/fundamental-principles-economic-model.md#e2-the-whole-economy)) is about 5 × 10<sup>12</sup> seconds, so there is room to spare. A 32-bit `int` would not do: it holds about 2 × 10<sup>9</sup> seconds, less than the three shoe factories' year. Overflow checking is on in the engine, so an overflow stops the run instead of wrapping.
- Divisions (a social average, wear per hour, a payout factor) round to the nearest second. The remainder is carried to the next entry, so totals balance exactly.
- A rate per item is kept as a fraction, seconds over quantity (a crate of 20 pairs: 228,960 seconds), not as seconds per item. Cheap goods made in bulk take less than a second each: 10 million nails in 1,000 hours is 0.36 seconds a nail, which would round to nothing. Entries post whole batches or whole issues, so only their totals have to be whole seconds.
- The screen shows hours to two decimals: 3.18 hours.

## A unit's books

Every unit, productive or public, keeps (f + c) + l ([E1](../../research-opus5_5/fundamental-principles-economic-model.md#e1-the-production-equation-one-unit)), in the book's own words:

| Entry | What goes in |
| --- | --- |
| **Withdrawn from the community** | c: input batches received, at the production time they were passed on at, plus freight on them. f: wear on its machines and buildings |
| **Hours worked** | l: from the work log |
| **Transferred to the community** | Its output, at the branch's social average |
| **Over or under** | Transferred minus (f + c + l). Not a profit or loss: a signal that the unit is faster or slower than its branch ([11 d](../../Documents/fundamental_principles/11_Accounting_as_Summary_of_Production_and_Distribution.md#d-transformation-of-terms-no-gain-no-loss78)) |

## The production time of a batch

When a function finishes a batch, the new batch's hours are, from the point of view of the unit that made it:

- **c**: the hours of every input batch used, in full (whatever f/c/l split they had upstream becomes c here), plus electricity, water, effluent treatment and freight.
- **f**: wear on the machines used, for the minutes used, plus a share of the building's wear, plus the design's share for a mainline pair ([gap 14](gaps-decided.md#the-economics)).
- **l**: the crew's minutes on the batch, and on a boutique run the designer's minutes on it. A slower crew takes more minutes on the hand work, so its batches carry more hours, and the unit shows "under" against its branch. Each worker is still credited one hour for each hour worked.

The hours build up on the batch's [run](data-model.md#run) as it is made ([gap 63](gaps-decided.md#the-data)): c when its inputs are taken, f and l as each step is worked. The screen shows them climbing.

Time not spent on any one batch (setting up, idle time, and all the unit's support work: the office and its books, the stores, maintenance, [gap 55](gaps-decided.md#the-economics), and the cleaning and patrols its workers take in turn, [gap 75](gaps-in-the-brief.md#the-economics)) is pooled for the period and spread over the period's output in proportion to labour minutes. The power and water a building uses for itself (lighting, cooling, toilets, showers, kitchens) belong to no batch either. They are c, and are spread by the same rule ([gap 80](gaps-decided.md#the-data)). This is the "shared overheads" problem in the [shoe chain note](../../research-opus5_5/fundamental-principles-economic-model.md#what-the-fuller-chain-brings-out); the rule used should be shown in the unit's books.

Separately from f/c/l, a batch can keep its **sources**: its hours broken down by the branch they originated in (leather, rubber, electricity, water …). This is for display only. The GIC's point is that no unit *needs* this history ([8 c](../../Documents/fundamental_principles/08_Average_Working_Hour_as_Basis_of_Production.md#c-the-progress)).

## Direct transfers

When a batch moves from one unit to another, a **direct transfer** is recorded: the sender's "transferred to the community", the receiver's "withdrawn from the community", at the same number of hours. Nothing circulates and nothing can be spent; it is a record, not a payment. The town's **public accounting office** records every direct transfer, issues the weekly certificates, and sends the town's N and D up to the region ([gap 56](gaps-decided.md#the-economics)). It is bookkeeping only: it decides nothing about production or distribution.

A freight leg is a second transfer: the transport unit passes on its service (its f, c and l for the leg) to the receiving unit, which adds it to c. Freight is never free ([10 i](../../Documents/fundamental_principles/10_The_General_Social_Work.md#i-mixed-operational-units)).

Moving goods inside one building, between its functions, is not a transfer.

## The social average

For each branch and period: Σ (f + c + l) over its units ÷ Σ units of product ([E3](../../research-opus5_5/fundamental-principles-economic-model.md#e3-the-social-average-production-time)).

- During a period, goods pass on at a **provisional** average: the last period's, or the product's initial figure on day one, converted from its money price by the [key number](key-number.md).
- At the period's close, the actual average is computed, with each unit's over or under. Across the branch they sum to zero.
- The difference between provisional and actual, over the goods already passed on, is recorded as a branch adjustment and shown. *To decide:* whether it is carried into the next period's provisional figure or charged back to the receivers.

With one shoe factory, the average is that factory's figure. The phase 1 scenario has three, as in the book ([Shoe scenario](shoe-scenario.md#three-shoe-factories)).

## Labour certificates

- Each person's hours are totalled weekly from the work log. Certificates issued = hours worked × payout factor, credited to the household's account, or to the person's own in a household that doesn't pool, such as a sharehouse ([gap 26](gaps-decided.md#the-data)). A person with several employments has their hours from all of them added together ([gap 25](gaps-decided.md#the-data)).
- The skill level never changes this ([gap 10](gaps-decided.md#the-economics)).
- **Child carers and students** from age 12 are paid as public work ([gap 8](gaps-decided.md#the-economics)). Their hours are part of L<sub>p</sub>. Carers' hours, at the centre or at home, are recorded by the child care unit, within its budget; students' hours by the school. Child care uses few means of production (the centre's building and supplies; almost none at home), so it adds to the bottom line of the payout factor and hardly at all to the top. Both are [simulation rules](data-model.md#scenario-and-rules) and can be switched off to compare.
- **People who don't work** are credited hours without working ([gap 9](gaps-decided.md#the-economics)): a retired person 20 hours a week (retirement is a choice from 65), as a top-up to their hours worked of at most 32 in all, the ill and injured their usual hours until they are fit, and everyone who works their usual hours for 6 weeks of paid leave a year ([gap 74](gaps-decided.md#the-economics)). Certificates issued = hours credited × payout factor, as for hours worked. Credited hours (H) are not labour, so they are in neither L nor L<sub>p</sub>, but they claim a share of the product, so they go in the bottom line of the payout factor. Each group is a [simulation rule](data-model.md#scenario-and-rules) and can be switched off to compare. Children are provided for by child care and school, and consume out of their household's certificates, with nothing extra per child (the GIC's "great injustice", accepted).
- Certificates are spent at the consumer cooperative's store on goods at their production time, including the store's own share ([Downstream](../../research-opus5_5/fundamental-principles-economic-model.md#downstream-from-the-factory-to-the-worker)). Spent certificates are cancelled: they do not circulate (Marx's "theatre ticket").
- **Unspent certificates are kept** ([gap 62](gaps-decided.md#the-economics)): they stay in the account from one period to the next and don't lapse, so a household can save. The balance is shown ([simulationRules.certificates](data-model.md#scenario-and-rules)).
- A purchase takes the goods' hours out of the books as **individual consumption**. They are not added to the next product the worker makes: l is hours worked, not hours consumed ([gap 3](gaps-decided.md#the-economics)). The screen shows the loop from shoe to worker to work; the books show the shoe's hours ending at the store.

## The payout factor

The general form, combining [E7](../../research-opus5_5/fundamental-principles-economic-model.md#e7-the-payout-factor-fic), [E8](../../research-opus5_5/fundamental-principles-economic-model.md#e8-the-payout-factor-with-mixed-units) and [E10](../../research-opus5_5/fundamental-principles-economic-model.md#e10-the-payout-factor-with-expansion):

FIC = (L − {(F<sub>p</sub> + C<sub>p</sub>) − (F'<sub>p</sub> + C'<sub>p</sub>)} − a(F<sub>t</sub> + C<sub>t</sub>)) / (L + L<sub>p</sub> + H)

H is the hours credited to people who don't work ([gap 9](gaps-decided.md#the-economics)). It is not in the book's formula; it is Marx's "funds for those unable to work", which the GIC never mentions. With H = 0 the formula is the book's.

- Phase 1: the school, the child care unit and the medical centre are public units ([gap 29](gaps-decided.md#the-data)), and the retired and the ill are credited hours, so the factor is below 1 from the start. There is no expansion (a = 0).
- The factor in use during a period is the last period's (policy `previousPeriod`), or a fixed value. At the close, the actual factor is computed and the difference shown. The book does not say how this is done; its one-year warehouse is a thought experiment, so the period is our choice ([gap 7](gaps-decided.md#the-economics)).
- **N and D.** Compute the top line N = L − S and the bottom line D = L + L<sub>p</sub> + H as separate totals, with S the public units' net means of production and any expansion. FIC = N ÷ D. Any group of units reports N and D, and groups combine by adding both, exactly. Never average factors ([note](../../research-opus5_5/payout-factor-at-scale.md#combining-regions)).
- Expansion (a), special accumulation and the disaster fund keep their place in the formula but are zero until a later phase ([gap 19](out-of-scope.md#the-economics)).

## Mixed units

The power station and the waterworks are mixed units ([gap 15](gaps-decided.md#the-economics)). Each meters every unit it supplies, and splits its books between units and homes ([E8](../../research-opus5_5/fundamental-principles-economic-model.md#e8-the-payout-factor-with-mixed-units)):

- To units, productive and public: a direct transfer at production time per kWh or per m³.
- To households: free, and not metered house by house. Each period, homes' use is found by subtraction: what the plant supplied, less what the units' meters recorded, less losses ([gap 69](gaps-decided.md#the-data)). It is one record, a FreeSupply, per unit per period. The f + c of that share counts as public, in F<sub>p</sub> + C<sub>p</sub> less F'<sub>p</sub> + C'<sub>p</sub>, and lowers the payout factor.
- Losses in the lines and pipes (`simulationRules.networkLosses`, zero in phase 1) are a cost of supply: they go into the production time per kWh or m³, shared by every user. Left in the subtraction, they would be booked as free supply to homes and lower the payout factor. No bulk meter is added on the homes' feed, even with dishonesty ([gap 45](gaps-decided.md#the-simulation)): what a unit takes unmetered, or leaves off its meter reading, falls in the homes' share, as it would in a real town.
- The waterworks takes electricity from the power station as a unit, so it is charged for it, and passes it on in its production time per m³.
- The waterworks also treats sewage ([gap 49](gaps-decided.md#the-economics)): free from homes, charged to units per m³ treated. Tannery effluent is its own product, with its own production time, since it takes much more treatment; the tannery's c includes it, so the leather carries the cost of cleaning up after it.
- Cooling, hot water and what heating there is are electric: there is no gas supply ([gap 80](gaps-decided.md#the-data)).
- Greenhouse gases are not costed ([gap 50](out-of-scope.md#the-economics)). When they come in, they are a record beside the hours, not hours.

## Wear and tear (f)

One rule for every [asset](data-model.md#asset) ([gap 68](gaps-decided.md#the-data)): f per unit of use = productionHours ÷ life, in the asset's own measure. Each use is an **AssetUse** record in the books: the asset's past labour passing into a product. No new hours are worked.

- **Equipment:** per hour of use, charged to the run the machine or tool was used on. Equipment with a life in years (a workbench, a table) per day, to the unit's pooled time.
- **Tooling** (lasts, moulds, cutting dies): per unit made, charged to each run.
- **Buildings and networks:** productionHours ÷ (life in years × working days a year) per day, charged to the unit's pooled time for the period. A network's share goes into the production time of a kWh or a m³.
- **Vehicles:** per hour driven, charged to the freight leg. **Containers:** per trip, charged to the leg they travel on.
- **Designs:** a mainline design is made in the shoe factory before its run ([gap 14](gaps-decided.md#the-economics)). While it is being made, the designer's hours are posted to the design, not to the period's output; they are still hours worked, credited and in L. Once the run starts, productionHours ÷ life (the planned pairs) per pair, charged to each run. If the line stops early, what is left is written off against the unit. On a boutique run the designer's hours are l on the run instead.
- **Fixed or circulating:** what lasts less than one accounting period (a needle, a blade) is not an asset but c, a consumable in the recipe ([simulationRules.fixedCutOff](data-model.md#scenario-and-rules)).
- When an asset reaches its life, it is worn out and must be replaced. In phase 1 a replacement arrives from the rest of the economy.
- **A building** can't arrive through the gate. Phase 1 runs are far shorter than a building's life; if a run does reach it without the building being renewed or refitted, the building falls down and its functions stop ([gap 61](gaps-decided.md#the-economics)). Renewal comes with construction ([gap 19](out-of-scope.md#the-economics)).

## Joint products: the by-product method

The brief chooses the by-product method ([Joint products](../../research-opus5_5/fundamental-principles-economic-model.md#joint-products-meat-milk-and-hides)).

- A function's outputs are marked `main` or `byProduct`.
- **All** the function's hours (inputs, wear, labour) go to the main product.
- A by-product carries only the hours of the functions applied to it *after* the split-off point (collecting, salting, baling, carrying).
- A `waste` output, such as effluent, carries no hours. Its treatment is charged back to the function that made it, as c ([gap 69](gaps-decided.md#the-data)).
- In the shoe chain:
  - **Hides** come from the slaughterhouse, outside the chain at first, so the method is applied through the hides' arrival figure: post-split-off hours only. See [Shoe scenario](shoe-scenario.md#two-versions).
  - **Leather offcuts** from cutting are a by-product. They go to the rest of the economy (for leatherboard). So does the tannery's finished **split**. Both leave with no hours, a simplification for phase 1: their own work stays with the main product. It is a tiny fraction of the shoe's: the split's is about 0.4%, and the offcuts' isn't in any recipe ([gap 81](gaps-decided.md#the-economics)).
  - **Flash** from sole moulding is a by-product that is ground and fed back into moulding: a loop inside one unit, carrying only the grinding hours.
- Each unit's books state that the by-product method was used, so the record shows where production time is measured and where it is agreed.

## Invariants

Checked after every tick in tests, and on demand in the app ([Testing](testing.md)):

1. Every direct transfer has equal hours on both sides.
2. Hours are conserved: hours in all stocks + consumed + scrapped = hours entered (labour + wear + arrivals from the rest of the economy).
3. For each unit in each period: transferred to the community = (f + c + l) + over/under.
4. Over a closed period, a branch's overs and unders sum to zero.
5. Certificates spent in a period ≤ hours of consumer goods available to households in that period. Spent, not issued: certificates saved in one period can be spent in a later one ([gap 62](gaps-decided.md#the-economics)).
6. No certificate is ever transferred between units.
7. Over its life, an asset's AssetUse hours plus any write-off add up to its productionHours.

## Reports

- A unit's books for a period, laid out as in the book: `1,250 + 61,250 + 62,500 = 125,000 working hours`.
- A batch's hours: f, c, l and its sources.
- A branch table, as in [E3](../../research-opus5_5/fundamental-principles-economic-model.md#e3-the-social-average-production-time).
- The payout factor worked out with the period's figures, as in [E7](../../research-opus5_5/fundamental-principles-economic-model.md#e7-the-payout-factor-fic).
- The flow of hours along the chain, for the [user interface](user-interface.md#views-of-the-hours).

---

[↑ Plans](README.md)
