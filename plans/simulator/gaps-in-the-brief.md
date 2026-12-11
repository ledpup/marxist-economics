[↑ Plans](README.md)

---

# Gaps in the brief

What the [brief](README.md#ledpups-brief) leaves out, gets at odds with the GIC's model, or needs to settle before code is written. Gaps keep their numbers when they move from Open to Decided or to Out of scope.

**Open: 2** (73, from a review of the [data model](data-model.md), 2026-12-07; 75, 2026-12-11). Each has a proposal that stands as the default until overruled.
**Decided: 67.** In [Decided gaps](gaps-decided.md), each with the decision and why.
**Out of scope: 6.** In [Out of scope](out-of-scope.md): what the simulation leaves out for now, with what was decided or proposed, for when it comes in.
ledpup's answers, which settled them, are in [ledpup's answers on the gaps](gaps-answers.md).

## Open

Where to start building, and a town watch.

### The economics

- **75. A town watch.** Not in the brief. Units run 08:00–16:00 on weekdays ([gap 44](gaps-decided.md#the-economics)), so the buildings stand empty at night and at weekends, while the tannery's drums run overnight unattended ([recipes](research/shoe-chain-recipes.md#for-the-plans)) and the power station and waterworks must run around the clock. Nobody watches for fire, flooding or a failing plant, or for theft. Castoriadis has no police and no "specialized bands of armed men": the workers form a nonpermanent militia, "each council being in charge of policing its own area" ([On the Content of Socialism](../../Documents/On_the_Content_of_Socialism.md#the-central-power-the-assembly-and-the-governmental-council)). **Proposal:** a security roster, ledpup's idea of 2026-12-11, worked by the town's own workers in turn, with no permanent guards.
  - **Cover.** One watch for the whole town, not a guard per building (two per building would need more people than the town has). Three 8-hour shifts a day, every day of the year: two on the morning shift (08:00–16:00) and two on the evening (16:00–24:00), who patrol the buildings, and one on the night (00:00–08:00), who patrols and watches the plant alarms. The night watcher can call the fitter, electrician or water worker on call. That is 1,825 shifts and 14,600 hours a year, about 10 full-time equivalents at 1,472 hours ([gap 74](gaps-decided.md#the-economics)).
  - **Blocks.** A turn on the roster is a block of four 8-hour shifts, 32 hours: one working week, which it replaces. Night work is harder, so a block has at most one night: 365 blocks of three day shifts and one night, and about 91 of four day shifts, cover the year exactly. The night comes last in the block, before the person's days off.
  - **Who.** Every full-time worker is on the roster; part-timers may take day shifts. Primary carers of a child under 1, and anyone the medical centre excuses, are left off. With about 80 on the roster, each works about 6 blocks a year: one working week in eight. The units' councils fit the blocks around leave and days off, as they spread leave ([gap 74](gaps-decided.md#the-economics)).
  - **What the watch does.** It is unarmed and isn't a police force. It patrols, checks the overnight steps and the plant, and raises the alarm; it arrests nobody. What it finds goes to the council of the unit concerned, which is also the lower court for offences in its area (Castoriadis, as above). Defence against armed attack, Castoriadis's militia proper, stays out of scope.
  - **In the books.** The town watch is a public unit, like the public accounting office: it serves every unit and makes no product, so its hours are L<sub>p</sub>, and it lowers the payout factor. A worker on a block holds an employment with it for that week ([gap 25](gaps-decided.md#the-data)).
  - **The cost.** About 10 full-time equivalents, a ninth of the town's work. The units still need their own workers while some are on watch, so the town needs about 10 more workers, *to fill in* in the scenario once the gap is decided. A cheaper watch, one person on every shift, would need about 6. Without a night watch the cost falls further, but the tannery's drums and the plant go unwatched.
  - **In the simulation.** The roster runs by a fixed rule; fires, faults and theft are random, and come in phase 5 with the rest of the variation ([gap 45](gaps-decided.md#the-simulation)). The engine has to run people's shifts outside 08:00–16:00, as it already must for the overnight steps.

  → [Shoe scenario](shoe-scenario.md#units-buildings-and-functions), [Workers' democracy](workers-democracy.md#what-the-council-decides)

### The simulation

- **73. What to build first.** Phase 1 starts from the data model, but the shoe scenario's recipes are still *to fill in* ([Shoe scenario](shoe-scenario.md#recipes)), and without them nothing can run or be tested. **Proposal:** the first milestone is the recipes filled in, then a thin slice in code, run from the console app ([Phases](README.md#phases), step 1a): gate → tannery → shoe factory → store, with work logs, transfers, wear and the [invariants](accounting.md#invariants) checked. Households and weekly certificates follow in step 1c. Writing the scenario schema as types will settle much of the model faster than more prose. The data model then describes that schema.

  → [README](README.md#phases), [Testing](testing.md)

---

[↑ Plans](README.md)
