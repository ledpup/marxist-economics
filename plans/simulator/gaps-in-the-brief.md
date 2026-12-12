[↑ Plans](README.md)

---

# Gaps in the brief

What the [brief](README.md#ledpups-brief) leaves out, gets at odds with the GIC's model, or needs to settle before code is written. Gaps keep their numbers when they move from Open to Decided or to Out of scope.

**Open: 2** (73, from a review of the [data model](data-model.md), 2026-12-07; 75, 2026-12-11). Each has a proposal that stands as the default until overruled.
**Decided: 68.** In [Decided gaps](gaps-decided.md), each with the decision and why.
**Out of scope: 6.** In [Out of scope](out-of-scope.md): what the simulation leaves out for now, with what was decided or proposed, for when it comes in.
ledpup's answers, which settled them, are in [ledpup's answers on the gaps](gaps-answers.md).

## Open

Where to start building, and patrols of the workplaces.

### The economics

- **75. Patrols of the workplaces.** Not in the brief. Units run 08:00–16:00 on weekdays ([gap 44](gaps-decided.md#the-economics)), so the workplaces stand empty in the evenings, at night and at weekends, while the tannery's drums run overnight unattended ([recipes](research/shoe-chain-recipes.md#for-the-plans)). Nobody watches for fire, flooding or a failing machine, or for theft. Castoriadis has no police and no "specialized bands of armed men": "Workers in factories, offices, and rural communes will constitute the units of a nonpermanent, territorially based militia, each council being in charge of policing its own area" ([On the Content of Socialism](../../Documents/On_the_Content_of_Socialism.md#the-central-power-the-assembly-and-the-governmental-council)). **Proposal:** patrols worked in turn by the workers themselves, with no permanent guards: ledpup's idea of 2026-12-11, revised by ledpup on 2026-12-12 from a single town watch. It comes in at phase 1d ([Phases](README.md#phases)).
  - **The councils' patrols, not the town's.** Each patrol is organised by the workers' councils of the units whose buildings it covers, as Castoriadis has each council police its own area. No town or regional council runs it. These councils are not soviets: a soviet of 1905 or 1917 was a council of deputies for a whole city or district, elected from its workplaces, while a workers' council here is the assembly of one workplace ([Workers' democracy](workers-democracy.md#councils-not-trade-unions)).
  - **Workplaces only.** The patrols cover the workplaces, not the homes.
  - **Where the buildings stand.** Buildings that stand together share a patrol, so where they stand decides how many patrols there are:
    - *The works:* the shoe factory, the components works and the freight depot, close together, with one patrol.
    - *The tannery* stands apart, away from the homes and downwind of them. A tannery's air emissions "can be toxic and/or may contain odorous substances, e.g. sulphides, ammonia, organic solvents, particulates" ([BREF](../research-docs/BEST%20AVAILABLE%20TECHNIQUES%20REFERENCE%20DOCUMENT%20FOR%20THE%20TANNING%20OF%20HIDES%20AND%20SKINS.pdf), p. 11). Hydrogen sulphide forms when liquors that still hold sulphide are acidified (p. 17), and odours "frequently give rise to complaints from neighbours" (p. 82). It is on the works patrol's round. How far it must stand from homes is *to fill in*: Victoria's EPA publishes recommended separation distances by industry, not yet read. The works' solvents (adhesives in closing and lasting, and the sole moulding) may need a smaller distance, also *to fill in*.
    - *The public district:* the school, the child care centre and the medical centre (with the public accounting office in its building), together, with one patrol. The cooperative store is on its round.
    - *The power station and the waterworks* would stand outside the town, and are not patrolled: like real utilities, their plant raises an alarm with whichever of their own workers is on call. Rooftop solar and batteries in place of a power station would be a later version.
  - **Cover.** Only while the buildings stand empty: evenings (16:00–24:00) and nights (00:00–08:00) all year, and the day shift (08:00–16:00) on the 115 days the units are closed (weekends and the ten closing weekdays of [gap 74](gaps-decided.md#the-economics)). The works patrol has two on an evening or day shift, and one at night, who also takes the public district on the night round: nothing runs there overnight. The public patrol has one on an evening or day shift. Works: 1,325 shifts, 10,600 hours a year, about 7.2 full-time equivalents at 1,472 hours ([gap 74](gaps-decided.md#the-economics)). Public: 480 shifts, 3,840 hours, about 2.6. Together about 9.8, a ninth of the town's work, as the single town watch was.
  - **Blocks.** A turn on a patrol is one working week of four 8-hour shifts, 32 hours. Night work is harder, so a block has at most one night, and the night comes last, before the person's days off. The works patrol has 365 nights but only 960 day and evening shifts, too few to give every night three day shifts, so 230 blocks have three patrol days and a night, and 135 have two patrol days, a night and one day of the person's own job. The public patrol's blocks are four day or evening shifts, 120 a year.
  - **Who.** The workers of the units each patrol serves: about 60 for the works and the tannery, about 20 for the public district. Every full-time worker is on the roster; part-timers may take day shifts. Primary carers of a child under 1, and anyone the medical centre excuses, are left off. Each works about 6 blocks a year in either district. The units' councils fit the blocks around leave and days off, as they spread leave ([gap 74](gaps-decided.md#the-economics)).
  - **What a patrol does.** It is unarmed and isn't a police force. It patrols, checks the overnight steps, and raises the alarm; it arrests nobody. What it finds goes to the council of the unit concerned, which is also the lower court for offences in its area (Castoriadis, as above). Defence against armed attack, Castoriadis's militia proper, stays out of scope.
  - **In the books.** A patrol is support work shared by the units it serves ([gap 55](gaps-decided.md#the-economics)), not a public unit. Its hours are divided among those units' l by shares their councils agree (by floor area, say), as a cleaner's are who serves three units ([Support work](shoe-scenario.md#support-work)). The tannery's and the works' shares go into their products; the public units' shares are in their budgets. The shoe factory's l rises above the book's 62,500 hours by its share, so the [book check](shoe-scenario.md#two-versions) runs without patrols.
  - **The cost.** About 9.8 full-time equivalents. The units still need their own workers while some are on patrol, so the town needs about 10 more workers, *to fill in* in the scenario once the gap is decided. Two on the works' night shift, safer than one alone, would add about 2.
  - **In the simulation.** Phase 1d, after the town (1c). The roster runs by a fixed rule; fires, faults and theft are random, and come in phase 5 with the rest of the variation ([gap 45](gaps-decided.md#the-simulation)). The engine has to run people's shifts outside 08:00–16:00, as it already must for the overnight steps.

  → [Shoe scenario](shoe-scenario.md#where-the-buildings-stand), [Workers' democracy](workers-democracy.md#what-the-council-decides), [README](README.md#phases)

### The simulation

- **73. What to build first.** Phase 1 starts from the data model, but the shoe scenario's recipes are still *to fill in* ([Shoe scenario](shoe-scenario.md#recipes)), and without them nothing can run or be tested. **Proposal:** the first milestone is the recipes filled in, then a thin slice in code, run from the console app ([Phases](README.md#phases), step 1a): gate → tannery → shoe factory → store, with work logs, transfers, wear and the [invariants](accounting.md#invariants) checked. Households and weekly certificates follow in step 1c. Writing the scenario schema as types will settle much of the model faster than more prose. The data model then describes that schema.

  → [README](README.md#phases), [Testing](testing.md)

---

[↑ Plans](README.md)
