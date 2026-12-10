[↑ Marxist Economics](../../README.md)

---

# Plans: a simulation of production in labour time

Plans for a simulation of production under the GIC's model in the *[Fundamental Principles](../../Documents/fundamental_principles/README.md)*. The economics is summarised in [The economic model of the *Fundamental Principles*](../../research-opus5_5/fundamental-principles-economic-model.md). The simulation starts with the shoe chain worked out in that note.

These are drafts. Most plans are stubs: they name the parts and the open questions, and get filled in as work starts.

## What the simulation is for

To show how the GIC's economic model, together with Castoriadis's political model of a society run by workers' councils ([*Workers' Councils and the Economics of a Self-Managed Society*](../../Documents/Workers_Councils_and_the_Economics_of_a_Self-Managed_Society.md); [Workers' democracy](workers-democracy.md)), would work.

Above all, to **see hours accumulate and move**. Workers' hours and the wear on machines enter a product. The product is passed on at its branch's social average and becomes part of the next unit's means of production. The finished shoe reaches the consumer cooperative's store. A worker buys it with labour certificates and comes back to work the next day.

The first builds are a console app that logs the run and writes its books as Markdown ([Phases](#phases)). A graphical view may come later: aerial and 2D, a bit like SimCity, but on no grid, with buildings where the town plan puts them ([gap 67](out-of-scope.md#the-data)). Goods would be animated as they move, but it would not be a transport simulation, and buildings and vehicles could be clicked to show who is there, what they are doing, and what the hours add up to.

## The plans

| Plan | What it covers | Status |
| --- | --- | --- |
| [Gaps in the brief](gaps-in-the-brief.md) | What the brief below leaves out or needs to settle, with a proposal for each. **Start here.** | Draft |
| [Decided gaps](gaps-decided.md) | The gaps already settled, with each decision and why | Draft |
| [Out of scope](out-of-scope.md) | What the simulation leaves out for now, with what was decided or proposed for when it comes in | Draft |
| [ledpup's answers on the gaps](gaps-answers.md) | The answers as ledpup gave them, by topic, with what each was replying to and what came of it | Record |
| [Glossary](glossary.md) | The terms the simulation uses, the GIC's term behind each, and the Spanish | Draft |
| [Data model](data-model.md) | The abstract model: definitions, the world, the books, policies | Draft |
| [The key number](key-number.md) | Day one: the GIC's one-off conversion of money to hours, a first estimate of the number, and the opening dollar figures for the shoe scenario | Draft |
| [Work study](work-study.md) | How the recipes compare with work study (time and motion study): steps, standard pace, waiting and allowances; what is covered, what is left out and why | Draft |
| [Shoe scenario](shoe-scenario.md) | The first scenario: units, buildings, functions, recipes and figures | Draft |
| [Bread scenario](bread-scenario.md) | The wider model, phase 2: a farm, a mill and a bakery, from the field to the loaf, and the questions their councils weigh | Stub |
| [Workers' democracy](workers-democracy.md) | Who runs a workplace and sets its rules: workers' councils, not trade unions; dismissal; a job for those who want one. Contrasts the GIC with *Towards a New Socialism* | Draft |
| [Accounting](accounting.md) | The books: direct transfers, social average, labour certificates, payout factor, by-product method, invariants | Draft |
| [Simulation engine](simulation-engine.md) | The clock, the daily cycle, the systems that run each tick, random numbers and determinism, dishonesty | Stub |
| [Planning](planning.md) | A plan for final outputs (Leontief, Jacobi) as a later alternative to the pull system, and how to compare the two | Stub |
| [User interface](user-interface.md) | The console app's log and Markdown reports; later the map, zoom, selection panels, time controls and views of the hours | Stub |
| [Technology](technology.md) | C# for the engine and console app, and options for a later web view | Draft |
| [Internationalisation](internationalisation.md) | English and Spanish from the start; translatable data | Stub |
| [Testing](testing.md) | Checks against the book's figures, invariants, determinism | Stub |

## Decisions taken from the brief

- **Terms:** "labour certificate", not "consumption money". "Direct transfer", not "giro settlement". "Shoemaker", not "cordwainer" (2026-12-02). See the [glossary](glossary.md).
- **Joint production:** the by-product method. The main product carries all the hours up to the split-off point; the by-product carries only its own hours after it. See [Accounting](accounting.md#joint-products-the-by-product-method).
- **Scope:** simple reproduction of the shoe chain. Luxury goods, which leave the cycle, are out of scope. Everything left out for now is listed in [Out of scope](out-of-scope.md).
- **Random numbers** come from a seeded generator, so a run can be repeated.
- **Languages:** English and Spanish, switchable at run time.

ledpup's answers on the gaps (2026-11-09) settled more. The details are in [Decided gaps](gaps-decided.md), and the answers in [ledpup's answers on the gaps](gaps-answers.md):

- **Unit types** are the GIC's: productive, public, mixed.
- **The shoe's hours end at the store** as individual consumption; the loop back to the worker is shown but not booked as an input.
- **The rest of the economy** sits at the map's edge as one aggregate unit, the explicit outside. The simulation starts from money books converted to hours once, on day one, by the GIC's key number (2026-11-19, revising the 2026-11-18 decision).
- **Branches** exist from the start, for the social average.
- **Child carers are paid** as public work, through a child care unit with a budget, at its centre or at home (renamed from home carers 2026-11-10). A child's primary carer is a full-time child carer for the child's first year; school starts at 6. Care is paid following the [assessment of the 2026 debate](../../research-opus5_5/general-social-work.md#assessment-my-reading). **Students are paid from age 12.** Both lower the payout factor.
- **Pay never depends on skill or speed**, but each person has their own pace, and a slow crew raises the unit's production time. Machines set the pace of machine work.
- **Machines and buildings** both carry hours and wear, and exist at the start. Machine-building is a later chain (2026-11-10). New technology is out of scope.
- **No gender** in the model (2026-11-10). In Spanish, roles are named by trade or activity.
- **Housing is out of scope** (2026-11-10): existing homes, outside the books.
- **People who do not work** (2026-11-10): retirement is a choice from 65, credited 20 hours a week on top of any work, up to a full week; part-time work is open at any age; the ill and injured are credited their usual hours until fit. Children consume out of the adults' certificates, with nothing extra per child. Their credited hours lower the payout factor.
- **A 32-hour week** (2026-11-10): four days of 8 hours. Units run at capacity Monday to Friday; each full-timer's day off can fall on any weekday, and some may choose five days. Part-time is a 4-hour morning or afternoon shift.
- **Repeatable runs** (2026-11-11): one seeded generator; the same build, scenario and seed give the same run. Runs from different builds need not match.
- **Internationalisation** (2026-11-11): names in the data are translation keys; Spanish roles are named by trade or activity; numbers and dates are formatted for the current language; the Spanish terms stay provisional until checked against Spanish editions of the GIC and Marx.
- **The designer and boutique lines** (2026-11-14): the designer works in the shoe factory; the mainline design is fixed means of production, worn per pair. Boutique lines (a later version) are made on 0, 1 or 2 of a shoemaker's days a week, with trainees on 2, at their own higher production time.
- **Workers' democracy** (2026-11-14): each unit is run by its workers' council, which sets its own working week, shifts and part-time patterns and can dismiss as a last resort. Councils, not trade unions. A job for those who want one, not full employment. See [Workers' democracy](workers-democracy.md).
- **Leaving a unit** (2026-12-06; out of scope for now, 2026-12-09, with the vacancies and council decisions of gap 58): a dismissal is voted by the unit's assembly, with the reason in its books, and can be appealed to a body set up by the congress of councils. Someone dismissed, or whose unit shrinks or closes, is credited their usual hours for 8 weeks while they look; units post vacancies and their assemblies accept or decline applicants (gap 48).
- **Population** (2026-12-09): fixed in phase 1, with no births, deaths or moves, and runs kept to a year or two; replacement comes later (gap 59).
- **Certificates are kept** (2026-12-09): unspent certificates don't lapse, so households can save (gap 62).
- **Apprenticeships** (2026-12-09): later, a trainee serves an apprenticeship of one to three years, set by the role, credited as anyone; phase 1 starts everyone qualified (gap 60).
- **No map for now** (2026-12-09): the map and the graphical layer, 2D or 3D, are out of scope; there is no grid, and a building has x and y only, in metres, and gets a width and length later (gap 67).
- **C#** (2026-12-10): the engine and the console app are written in C#, on .NET 10. See [Technology](technology.md#the-language-for-the-engine-and-console-app).
- **Phases** (2026-12-10): each phase adds a significant change of technology or a round of research into the real world. The engine is finished before any graphics, as a console app that logs the run in colour and writes Markdown. The shoe chain, with the book's three factories, comes first; then bread, the political model, reports on the hours, and last, if at all, the graphics. See [Phases](#phases).
- **Each fact stored once** (2026-12-10): no lists that repeat a link held on the other side, no stored values that can be computed, and running totals are caches rebuilt from the books. Every field in the world comes from the scenario unless marked *Run*, set by the engine only (gaps 70 and 71).
- **Buildings wear out** (2026-12-09): a building that reaches the end of its life without being renewed or refitted falls down; phase 1 runs are far shorter than that, and renewal comes with construction (gap 61).
- **Recipe steps** (2026-12-07): a recipe is a set of steps, hand or machine, each with its minutes at standard pace, its crew and machines, and the steps it waits for. Steps run in parallel unless one waits for another, and batches overlap as on a line. Labour per batch is the sum of each step's people × minutes; elapsed time is the longest chain of steps. Waiting and breaks go to pooled time, so the standard carries no allowances (gap 57; see [Work study](work-study.md)).
- **Assets** (2026-12-08): one Asset for every fixed means of production: equipment (tools and machines together, since the step says who sets the pace), vehicles, buildings, tooling, containers, networks and designs; land, living assets and natural resources later. A design has no place and doesn't break. Machine and vehicle types are products. One rule passes an asset's hours on as f, recorded as AssetUse; what lasts less than an accounting period is circulating (gap 68).
- **The simulation** (2026-11-11): a tick is one simulated minute, and play starts at real time; certificates weekly, books closed monthly and yearly. Hours are integer seconds, with remainders carried so the books balance exactly. Goods move in batches. Runs can be saved and loaded, and the books exported as CSV. Dishonesty (theft, cooking the books, shirking) comes soon after the first builds, but from phase 1 the engine keeps what happened apart from what was reported, and the books are written only from reports.

- **Support work** (2026-12-02): every unit has the support roles a workplace needs (clerk, storeperson, maintenance fitter, cleaner), its own or shared with other units. Their hours are the unit's l; the shoe factory's are inside the book's 62,500. A public accounting office records the town's direct transfers and issues certificates (gap 56, decided 2026-12-06).

- **The data** (2026-11-23): Product (the kind) and Batch (a quantity, with its hours); functions carry recipes; every quantity is metric, with any US customary units a display layer only; the unit keeps the books and runs buildings, which hold functions and a location; a person can work for several units; a household is a family, a sharehouse or a commune, and only some pool their certificates. The shoe town gains a medical centre in phase 1.

## Phases

Revised 2026-12-10. Each phase adds a significant change to the technology, or needs more research into how the real world works. The engine is finished before any graphics. Until then the simulation is a **console app**: it logs what happens as it runs, in colour, and writes its books as Markdown files ([User interface](user-interface.md#the-console)).

1. **The shoe chain.** The data model, the books and the daily cycle, run from the console, which logs the day in colour and writes each period's books as Markdown. The book's three shoe factories are in it from the start, since three are no harder to build than one, and only three give a real social average: 205,000 pairs in 652,500 hours, 3.18 a pair, with each factory over or under and the overs and unders summing to zero ([E3](../../research-opus5_5/fundamental-principles-economic-model.md#e3-the-social-average-production-time); [Shoe scenario](shoe-scenario.md#three-shoe-factories)). Factory 1's yearly totals are checked against the book's 125,000 hours for 40,000 pairs. It starts with [gap 73](gaps-in-the-brief.md#the-simulation)'s thin slice.
2. **Views of the hours, in Markdown.** Reports written for each run: a product's hours broken down into f, c and l; the flow of hours along each chain; each unit's books; the branch table; the payout factor with its numbers; the loop from shoe or loaf to worker.
3. Internationalisation: English and Spanish.
4. **Wider model: bread.** A second chain of a different kind, from the field to the loaf: land, wheat, sowing and harvest, fertiliser and pesticides, a mill and a bakery ([Bread scenario](bread-scenario.md)). It brings in land as an asset, the seasons, and research into how wheat is grown, milled and baked today. Its councils have questions to weigh: the farm how to use less nitrogen (and so emit less nitrous oxide) and grow less as a monoculture; the mill whether to go over to wind power; the bakery where its other ingredients come from. Then scale, to about 10,000 people ([gap 36](gaps-decided.md#the-simulation)).
5. **The political model.** Castoriadis's workers' councils fleshed out ([*Workers' Councils and the Economics of a Self-Managed Society*](../../Documents/Workers_Councils_and_the_Economics_of_a_Self-Managed_Society.md); [Workers' democracy](workers-democracy.md)): assemblies and their votes, delegates and the congress of councils, hiring, dismissal and appeals ([gaps 48 and 58](out-of-scope.md)). Until then a council's decisions are inputs to a run.
6. **A graphical view.** *Later, if the console builds show it is worth it.* The map (buildings, zoom and pan, a selection panel); then people and goods in motion; then the views of the hours on screen. Out of scope for now, with the rest of the graphical layer ([gap 67](out-of-scope.md#the-data)).

## ledpup's brief

> Create a plan(s) for a software simulation of the model. The software will be the simulation of production. As we have shoes already worked out, start with that. We'll want multiple plans for each of the different areas. An abstract model of the data, the simulation module (that operates over the model), the user interface, etc. Stub most of it out for now. A plan for a sub-component can just have a few lines if need be. Find gaps I have with the below.
>
> **Model components**
>
> The components we will need to model are in dot points, with some of their properties.
>
> - Person: id, name, gender (m/f/not disclosed), age, roles (id, skill level, hours worked), employer(s), residence
> - Role: id, name (home carer, electrician, chemical worker, cordwainer, designer, student)
> - Consumable: id, name, production hours
> - Machine: id, name, production hours, depreciation (wear and tear)
> - Building: id, name, location, type (residential, productive, consumer store), capacity, functions, machines, consumables
> - Function: id, name, role id. Functions are things like "braiding works", "thread works". A building can have multiple functions.
> - Location: lat, long
> - Transport: id, name, speed, operator, location
> - Operational unit: id, name, type (public, private, mixed), location, employees (list of person)
>
> **Simulation**
>
> The software will appear as an aerial viewpoint to the user of the operational units, the links between them, and residencies. It will work a bit like [SimCity](https://en.wikipedia.org/wiki/SimCity). A grid is fine. 2 dimensional is fine. This is not a transport simulation, although we want to animate goods moving around. The buildings can be clicked on. When clicked, we'll be able to see a list of the people who are there and what they are doing. Each day, consumables will need to be delivered to the buildings, people need to arrive at work, machines are used, components are made and transported to the next part of the production process (may be moved within the building or transported). We'll use random numbers for some things so have a seed.
>
> The main point is to see the hours accumulate, transfer into the products, and how they then go into the next product as a consumable. In many ways, the end product (the shoe) becomes a consumable for the worker to be able to come back the next day. I.e., it re-enters the production process again. Only luxury items don't do that and we don't need to consider these here.
>
> **Technology choices**
>
> I want it to run on a website. Can be JavaScript, Web Assembly, or anything that can animate a number of simple objects around our map. We'll want to zoom in/out. We'll need to be able to click on the visible elements - transport, buildings most. The languages I'm used to are C#, Blazor or other SPA (Vue, React), JavaScript. I'm not tied to anything in particular. A game engine that can run on Web Assembly might be good. Provide options. Ultimately, I may want to simulate a large amount of data, so we want something efficient.
>
> **Other changes**
>
> - Use "by-product method" for joint production
> - Use "labour certificate" instead of "consumption money"
> - Use "direct transfer" instead of "giro settlement"
>
> **Important**
>
> - Design this with internationalisation in mind. We want to be able to switch languages easily. Can support English and Spanish to begin with.
>
> **Shoe example**
>
> - Buildings
>   - Tannery
>   - Sole moulding works
>   - Power station
>   - Homes (where workers live)
>
> We don't necessarily need all of those buildings as separate buildings. Buildings can have multiple functions.
>
> Create a new "plans" folder.

---

[↑ Marxist Economics](../../README.md)
