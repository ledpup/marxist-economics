[↑ Plans](README.md)

---

# Data model

The abstract model the simulation runs over. It is independent of language and storage: the [technology](technology.md) plan decides how it is held in memory. The brief's components are all here, reworked where the [gaps](gaps-in-the-brief.md) call for it. New entities are marked *new*.

## Principles

- **Four layers.**
  - *Definitions*: the catalogue, fixed for a scenario (roles, products, functions, branches). Machine and vehicle types are products ([gap 68](gaps-decided.md#the-data)).
  - *The world*: what exists and changes (people, units, buildings, workstations and the runs on them, assets, batches, vehicles), each with its status and why.
  - *The books*: an append-only record of what happened, as reported (reports, and the work, transfers, asset use, certificates, purchases and free supply entered from them). The world holds what is so; the books hold what units report ([gap 66](gaps-decided.md#the-data)).
  - *Rules*: the settings a run follows (payout factor timing, who is paid, joint-product method, the working week). The scenario gives the **SimulationRules**; each council's **CouncilPolicies** have the same shape and override them for its unit ([Scenario and rules](#scenario-and-rules)).
- **Ids** are stable strings in scenario files (`role.shoemaker`, `bld.tannery`) and small integers at run time.
- **Names are translation keys** for anything defined by the scenario (`role.shoemaker` → "Shoemaker" / "Zapatero"). People's names are plain text. See [Internationalisation](internationalisation.md).
- **Hours are integer seconds**, never floating point. See [Accounting](accounting.md#numbers).
- **Quantities are metric** ([gap 23](gaps-decided.md#the-data)): m, m², m³, kg, kWh, and counts (pairs, pieces, boxes). The engine, the books and scenario files hold nothing else. US customary units, if they come, are a display layer in the interface only.
- **Every quantity of hours keeps its split** into f, c and l, so the screen can always show where a product's hours came from.
- **Each fact is stored once** ([gap 70](gaps-decided.md#the-data)). A link is held on one side only, by the thing that belongs to the other: a building names its unit, and the unit's buildings are found from that, not kept as a list. A value that follows from other fields is computed when needed, not stored. Running totals the engine keeps for speed are marked *cache*: they can be rebuilt from the books at any time, and the books stay the one source of truth.
- **What a scenario gives, and what a run sets** ([gap 71](gaps-decided.md#the-data)). Definitions and rules come from the scenario. The books are written by the run. In the world, every field is given by the scenario, as its opening value where the run changes it (stock, a person's household), unless it is marked *Run*: set by the engine only, and never in a scenario file. A whole entity marked *Run* (a run on a workstation, an order) is created by the engine. The scenario file's schema is the fields not marked *Run*; a saved run holds both, with the books.

## Overview

```
DEFINITIONS                         THE WORLD                               THE BOOKS

Branch ◄──── Product ◄─────────────── Batch (qty, f/c/l hours, place)        Account (per unit, per household)
             (fixed: an asset type) ▲   ▲                                      ▲
               ▲  └── Recipe in/out ─┐  │ made / used by                       │ entries
               │                     │  │                                      │
               │     Function ◄──────┴── Building ──── OperationalUnit ────── Transfer (unit → unit)
               │     (steps: roles,        │  (x, y)          │ (productive/    WorkLog (person, hours)
               ├──── equipment)            │                  │  public/mixed)  AssetUse (asset → run or pool)
               │                           │                  │                 CertificateIssue
               └──── Asset ────────────────┴── held by ───────┘                 Purchase (household → store)
                     (equipment, vehicle, building, tooling, container, network, design;
                      productionHours, life, used)
Role ◄─────────────── Skill ◄── Person ──── Employment ──── OperationalUnit
                                 ├── RosteredShift ──► Duty (patrol, cleaning) ──► the units it serves
                                 └── Household ── lives in ── Building (dwelling)
Vehicle (an asset) ── owned by the freight unit, driven by a Person; carries Shipment (Batch, from → to)
Workstation (a function in a building) ── Run (a batch being made: inputs taken, steps, f/c/l so far) ──► Batch
```
## Definitions

### Role

From the brief. A kind of work.

| Field | Notes |
| --- | --- |
| id, nameKey | `role.shoemaker`. In Spanish, named by the trade or activity, not the person: see [Internationalisation](internationalisation.md#job-titles) |
| kind | `care` (child carer) or `study` (student), which the [rules](#scenario-and-rules) on who is paid need; empty for every other role. Whether work is productive or public follows from the unit of the [employment](#employment), so it isn't stored ([gap 70](gaps-decided.md#the-data)) |
| work | `direct` (crews a function, so its minutes go on batches) or `support` (clerk, storeperson, maintenance fitter, and the cleaner and security guard the town inherits: its hours go to the unit's pooled time, [gap 55](gaps-decided.md#the-economics)). Cleaning and patrols are also [duties](#duty), which cleaners and guards cover on their usual shifts and the roster fills for the rest; their hours are pooled too ([gap 75](gaps-in-the-brief.md#the-economics)) |
| apprenticeship | How long a trainee in the role trains before they are qualified, one to three years. Empty for a role learnt on the job ([gap 60](gaps-decided.md#the-economics)) |

### Branch

*New.* All units that make the same product. Needed for the social average.

| Field | Notes |
| --- | --- |
| id, nameKey | `branch.footwear` |

Its products are those whose [`branch`](#product) is this one ([gap 70](gaps-decided.md#the-data)).

### Product

The brief's "Consumable", widened. A *kind* of thing; quantities of it are [batches](#batch).

| Field | Notes |
| --- | --- |
| id, nameKey | `prod.upper-leather` |
| unit | `pair`, `piece`, `m2`, `kg`, `m`, `kWh`, `m3`, `box`, `basket`. `piece` counts single things: hides, eyelets, shanks, cones |
| category | `circulating` (raw material, consumable: c), `fixed` (an asset type: a sewing machine, a lorry, a last: f), `consumer` (for households), `service` (freight, electricity, water, which are used as they are made). Whether something is fixed or circulating is set by how long it lasts: see [simulationRules.fixedCutOff](#scenario-and-rules) |
| asset | Fixed products only: the [asset type](#asset-types) |
| delivery | `shipped` (in batches, by vehicle) or `metered` (by wire or pipe, measured as it flows, with no batches or vehicles: electricity, water, effluent) ([gap 69](gaps-decided.md#the-data)) |
| branch | Which branch's social average applies |
| initialHoursPerUnit | Production time on day one, before the books have any history. Split into f/c/l where known. Given as a money price (*estimate*) and converted by the key number, or in hours directly |
| volume | m³ per unit, packed. What it takes up in a building's storage or a vehicle ([gap 27](gaps-decided.md#the-data)) |
| wearDays | Consumer durables only: how long it lasts in use. Shoes: 365 days ([gap 18](gaps-decided.md#the-economics)); with three kinds of shoe, leather 730, synthetic 365, textile 274 ([gap 51](gaps-decided.md#the-economics)) |

### Function

From the brief ("braiding works", "thread works"), with the recipe it was missing. A production process that a building can host.

| Field | Notes |
| --- | --- |
| id, nameKey | `fn.cutting` |
| inputs | List of (product, quantity per batch). Electricity and water are inputs like any other, in kWh and m³ ([gap 69](gaps-decided.md#the-data)) |
| outputs | List of (product, quantity per batch, `main`, `byProduct` or `waste`). See [the by-product method](accounting.md#joint-products-the-by-product-method). Effluent is a `waste` output in m³, by product (tannery effluent is its own, [gap 49](gaps-decided.md#the-economics)): it carries no hours, goes by pipe to the waterworks, and its treatment is charged back to the unit as c |
| steps | List of [steps](#step): the work on one batch, which may run in parallel ([gap 57](gaps-decided.md#the-data)) |

**Technical coefficients are calculated, not stored.** A [technical coefficient](glossary.md#planning) is a recipe line divided by the quantity of the main output per batch: 2 m² of lining for a crate of 20 pairs is 0.1 m² a pair. Storing it would be a second copy of the recipe that could fall out of step with it. The [plan policy](planning.md) builds the matrix *A* and the labour vector *l* from the recipes when it needs them, once per run if speed matters.

| Recipe field | Coefficient, per unit of main output |
| --- | --- |
| inputs | Each input's quantity ÷ main output, electricity and water included: they are rows of *A* like any other input |
| waste outputs | Each ÷ main output: the coefficient of its treatment. Effluent treatment is a row of *A* |
| steps (machine) | Machine wear: each machine step's minutes × its equipment, ÷ the machine's life in hours of use ([asset type](#asset-types)). Tooling (lasts, moulds) per unit made, as for designs |
| steps | Direct labour *l*: standard labour per batch (Σ people × minutes over the steps) ÷ main output ([gap 57](gaps-decided.md#the-data)) |

- **Divide by the main output only.** By-products get no column of their own: Leontief allows one product per process, and the [by-product method](accounting.md#joint-products-the-by-product-method) leaves their hours with the main product.
- **Several recipes for one product** (three shoe factories, or two techniques) give several coefficients for one column. *A* takes their average weighted by output, as the social average does; each unit keeps its own.
- **Overheads are not in the recipe.** Support work and setting-up are pooled per period ([Accounting](accounting.md#the-production-time-of-a-batch)), so *l* from the recipes is lower than *l* in the books. A check of labour values against the books must add the overheads or expect the difference.
- **Reported coefficients would be stored.** If the plan takes its coefficients from what units report rather than from the recipes ([planning](planning.md), once [dishonesty](simulation-engine.md#dishonesty) is in), those are observations: what a unit used per unit of output in a period. They are kept as history beside the recipe, and the recipe's coefficient is the standard to compare them with.

### Step

*New* ([gap 57](gaps-decided.md#the-data)). One piece of the work on a batch. Steps that don't wait for each other run in parallel; a sequence is the case where each waits for the one before. See [Work study](work-study.md#steps-and-their-kind).

| Field | Notes |
| --- | --- |
| id | Unique within the function. Also breaks ties when steps compete for a person or machine |
| kind | `hand` or `machine`. A hand step runs at its crew's [pace](#skill), a machine step at the machine's pace, whoever is on it ([gap 10](gaps-decided.md#the-economics)) |
| minutes | At standard pace (1) |
| crew | List of (role, people, minimum skill level). Empty for a machine left running unattended |
| equipment | List of (asset type, count, until): the machines a step runs on and the tools and tooling it uses (a sewing machine, a hammer, a last), so their use is charged. `until` is the later step at whose end the equipment is freed: a drum loaded at step 1 and unloaded at step 5 is the batch's until 5. Empty, it is freed when this step ends. Each line has its own ([gap 79](gaps-decided.md#the-data)). The list is empty for hand work that uses nothing worth tracking |
| after | The steps it waits for. Empty: it can start as soon as the batch does |

Two figures follow from the steps, and neither is stored:

- **Standard labour per batch** = Σ over the steps of people × minutes. Parallel steps don't change it.
- **Elapsed time per batch** = the longest chain of steps through after. It sets the function's capacity in batches a day.

### Asset types

*New* ([gap 68](gaps-decided.md#the-data)), in place of the brief's Machine and of MachineType and VehicleType. An asset type is a [product](#product) with category `fixed`, so machines and lorries are made and passed on like anything else: when machine-building comes in, a function's output is a batch of sewing machines, and installing one makes it an [asset](#asset). Its fields:

| Field | Notes |
| --- | --- |
| kind | One of the kinds below |
| life | A quantity and its measure: `hoursUsed`, `hoursDriven`, `trips`, `unitsMade`, `days` or `years`. f per unit of use = productionHours ÷ life |
| tracking | `each` (a sewing machine, a lorry) or `count` (30 hammers, with their average use) |
| breakdownRate | Chance per unit of use, drawn from the seed. None for what doesn't break |
| speed, capacity, fuel | Vehicles only: metres per simulated minute; m³, loaded by the products' [volume](#product) ([gap 27](gaps-decided.md#the-data)); fuel as (product, quantity per km travelled), electricity or diesel, a consumable charged as c to the freight like any input ([gap 69](gaps-decided.md#the-data)) |

The kinds go by how an asset behaves, not by what it is called:

| Kind | Examples | Life measured in | Physical | Moves | Breaks down | Phase |
| --- | --- | --- | --- | --- | --- | --- |
| `equipment` | Sewing machine, press, hammer, workbench, table | Hours used, or years | Yes | No | Machines yes, hand tools no | 1 |
| `vehicle` | Lorry | Hours driven or km | Yes | Yes | Yes | 1 |
| `building` | Shoe factory, tannery | Years | Yes | No | No | 1 |
| `tooling` | Lasts, sole moulds, cutting dies, patterns | Units made (pairs) | Yes | No | Rarely | 1 |
| `container` | Reusable crates, pallets | Trips | Yes | Yes, with the batch | No | 1, if crates are reused |
| `network` | Power lines, water mains, sewers; roads later | Years | Yes, along its route | No | Yes | 1 (roads later, [gap 49](gaps-decided.md#the-economics)) |
| `design` | A mainline design; later software and drawings | Units made | No | No | No | 1 |
| `land` | Cleared, drained, fenced or terraced fields | Years | Yes, over an area | No | No | With agriculture |
| `living` | Draught and breeding animals, dairy herds, orchards, vines | Years | Yes | Animals yes | Illness | With agriculture |
| `resource` | Mine, quarry, forest, well | Years, with depletion recorded beside the hours | Yes | No | No | With mining or forestry |

- **Tools and machines are one kind**, `equipment`. Marx's test (*Capital* I, ch. 15, section 1) is whether the hand or a mechanism moves the working part; what the simulation needs from it is who sets the pace, and that is on the [step](#step): `hand` or `machine`.
- A building, a network, a design and land are one of a kind, with no product of their own: their asset carries the fields above itself.
- **Land** and natural resources carry no hours: only improvements (clearing, draining, fencing, terracing) and development (shafts, access roads) do. Improvements used up in a season (fertility, tillage) are c in the crop's recipe.

## The world

### Location

From the brief, changed from latitude and longitude to x and y ([gap 67](out-of-scope.md#the-data)). The map and the graphics are out of scope for now.

| Field | Notes |
| --- | --- |
| x, y | Position, in metres from a fixed point. There is no grid: buildings stand where the town plan puts them. Distances between buildings (freight, people going to work) are measured from it |

### OperationalUnit

From the brief. The body that keeps the books and holds the right of disposal.

| Field | Notes |
| --- | --- |
| id, name | Name is plain text (units have proper names), or a key for generic ones |
| type | `productive`, `public`, `mixed`. Not "private": see [gap 2](gaps-decided.md#the-economics) |
| publicBudget | Public units: hours a period, set by the scenario (GSW budget) |
| councilPolicies | The unit's CouncilPolicies: its own working rules, decided by its workers' council ([gap 47](gaps-decided.md#the-economics)): working day and week, the days it runs, shifts, full-time and part-time patterns, boutique days. The same shape as the scenario's [SimulationRules](#scenario-and-rules); what the council doesn't set comes from them |

Nothing on the unit lists what belongs to it ([gap 70](gaps-decided.md#the-data)):

- **Employees:** the [employments](#employment) that name it.
- **Buildings:** one or more, those that name it as their unit. The unit's location is that of its buildings.
- **Branches:** those of the main products of the functions in its buildings. A unit can make products of several branches (the components works makes soles, thread and laces); it keeps its books per product.
- **Account:** the [account](#the-books) whose owner it is.

### Building

From the brief.

| Field | Notes |
| --- | --- |
| id, name | |
| unit | The operational unit that runs it. Dwellings have none: they are existing housing, outside the books for now, with no hours and no wear ([gap 43](out-of-scope.md#the-economics)) |
| location | Its [x and y](#location). *Later*, with the map: its dimensions, a width and a length ([gap 67](out-of-scope.md#the-data)) |
| kind | For drawing only: `dwelling`, `works`, `store`, `warehouse`, `depot`, `public`, `power`, `gate` (the edge of the map). What a building does follows from its functions ([gap 28](gaps-decided.md#the-data)) |
| capacity | Only the limits that fit the building ([gap 27](gaps-decided.md#the-data)). Homes and workplaces are separate buildings. `residents` for a dwelling; `workersOnShift` for a workplace; `storage` in m³ for a workplace or a building that distributes goods (store, warehouse, depot). A delivery that won't fit waits; a function whose output won't fit stops |
| asset | Its [asset](#asset), of kind `building`, with its life in years: part of f |
| dailyUse | What the building itself uses, apart from any batch: list of ([metered](#product) product, quantity on an open day, quantity on a closed day). Lighting and cooling, in kWh; toilets, showers and kitchens, in m³. Charged to its unit as c, with the pooled time ([gap 80](gaps-decided.md#the-data)). Empty for a dwelling: homes' use is found by subtraction |

Its workstations, one for each function it hosts, are those that name it; its equipment and tooling are the [assets](#asset) placed in it; its stock is the [storage](#storage) it owns, up to `capacity.storage` ([gap 70](gaps-decided.md#the-data)).

### Workstation

*New* ([gap 63](gaps-decided.md#the-data)). A function in a building: where its batches are made.

| Field | Notes |
| --- | --- |
| id, building, function | |
| count | How many workstations of the function the building has (cutting tables, sewing places) |
| status | *Run.* Its [status](#status): `working`, or `idle` with the reason (no upper leather, no crew, output store full, machine broken, off shift) |

Its equipment and tooling are the assets whose [`workstation`](#asset) is this one; its runs in progress are the [runs](#run) that name it, oldest first ([gap 70](gaps-decided.md#the-data)).

### Run

*New* ([gap 63](gaps-decided.md#the-data)). *Run* ([gap 71](gaps-decided.md#the-data)). A batch being made: work in progress. The engine has batches overlapping on a line, each at a different step ([gap 57](gaps-decided.md#the-data)); a run is where each is held while it is made, and where its hours visibly build up. Not to be confused with a run of the simulation.

| Field | Notes |
| --- | --- |
| id, workstation | |
| started | Tick. Runs at a workstation are ordered by it, then by id: the oldest goes first when steps compete for a person or a machine ([gap 57](gaps-decided.md#the-data)). No separate number is stored ([gap 70](gaps-decided.md#the-data)) |
| inputs | The batches taken from stock when it started, with their hours: its c |
| steps | The state of each [step](#step): `waiting`, `running` (its crew, its equipment, the tick it started), or `done` |
| holds | The equipment it keeps between steps: each [asset](#asset) (for one tracked as a count, how many) and the step at whose end it is freed ([gap 79](gaps-decided.md#the-data)). No other run can take it, though it may stand idle while this one waits |
| hours | *Cache.* The f, c and l built up so far: c from the inputs, f from the [AssetUse](#the-books) charged to it, l from the [WorkLog](#the-books) minutes on its steps |
| status | Its [status](#status): `running`, or `waiting` with the reason (waiting for a crew, for a machine, for a step before it) |

When the last step is done, the run becomes a [batch](#batch) in the building's stock, with the hours it built up. A click on a workstation shows its runs, and the hours climbing on each.

### Asset

*New* ([gap 68](gaps-decided.md#the-data)), in place of the brief's Machine and of Design. One fixed means of production: a sewing machine, a lorry, a building, a set of lasts, a crate, a power line, a design. The fields that don't fit a kind are empty: a design has no place and doesn't break.

| Field | Notes |
| --- | --- |
| id, kind | The [kind](#asset-types): its type's, where it has one; set here only for one of a kind (a building, network, design or land) ([gap 70](gaps-decided.md#the-data)) |
| type | The fixed product it is one of (`prod.sewing-machine`). Empty for a building, network, design or land, which are one of a kind |
| unit | The unit that holds it. Containers: the freight unit's pool |
| productionHours | The hours embodied in it, split into f, c and l like any product's: from the batch it came from, or at the start from the scenario |
| life | A quantity and its measure, from its type or its own |
| used | *Cache.* Running total, in the life's measure: the sum of its [AssetUse](#the-books) records. The scenario gives the opening figure for an asset already part worn at the start, entered in the books at tick 0. f passed on so far = used × productionHours ÷ life |
| count | For an asset tracked as a count: how many (30 hammers); used is then their average |
| place | A building (equipment, tooling), a location (building, network, land), or with a vehicle or batch (vehicle, container). Empty for a design |
| workstation | For equipment and tooling: the [workstation](#workstation) it is assigned to |
| for | Tooling and designs: the product it is for |
| status | *Run.* Its [status](#status). States: `idle`, `working`, `broken`, `worn out`, `written off`; a vehicle also `loading`, `travelling`, `unloading`. A design: `in design`, `in use`, `written off` |

**A design** ([gap 14](gaps-decided.md#the-economics)) is the mainline's: made by the unit that uses it, with the designer's hours as its productionHours, and its life the run's planned number of pairs. If the line stops before then, what is left is written off against the unit. Boutique designs are not assets: their designer's hours are l on the run.

### Batch

*New.* A quantity of one product in one place. Replaces the brief's "consumables" list on buildings.

| Field | Notes |
| --- | --- |
| product, quantity | |
| hours | Production time per unit, split into f, c and l |
| hoursBasis | `own` (this unit's figure) or `social` (the branch average it was passed on at) |
| place | A [storage](#storage): a building's stock, a vehicle's cargo, or a household's holdings |
| madeBy, madeOn | Unit and date, for the panel |
| sources | Optional: hours by source branch, for showing a product's chain. Kept per batch, not per item |

### Storage

*New* ([gap 69](gaps-decided.md#the-data)). Batches in a place, up to a limit. One shape for a building's stock, a vehicle's cargo and a household's holdings.

| Field | Notes |
| --- | --- |
| owner | A building, a vehicle or a household |

Neither its limit nor its contents is stored ([gap 70](gaps-decided.md#the-data)). The limit is the owner's: a building's `capacity.storage`, a vehicle type's capacity, in m³ ([gap 27](gaps-decided.md#the-data)); none for a household. The batches in it are those whose [`place`](#batch) it is. Their total [volume](#product) can't exceed the limit: a delivery that won't fit waits, and a function whose output won't fit stops.

### Status

*New* ([gap 64](gaps-decided.md#the-data)). *Run* ([gap 71](gaps-decided.md#the-data)). What a thing is doing, and why. One shape for every workstation, run, asset (a vehicle's is its asset's) and person. City-building games make an economy readable this way: a click shows the cause, not only the numbers.

| Field | Notes |
| --- | --- |
| state | What it is doing, from its own list: a workstation's, a run's, an asset's, or a person's activity |
| reason | Why, as a code that is a translation key (`status.noInput`, `status.waitingForCrew`, `status.outputFull`, `status.waitingForFitter`, `status.waitingForDriver`). Empty when nothing holds it up |
| about | Optional: what the reason names, filled into its message: a product (upper leather), an asset (sewing machine 3), a role (a fitter) |
| since | The tick it started |

The engine sets a status where it decides, and the interface shows it ("idle: no upper leather", "broken, waiting for a fitter since 10:14", "loaded, waiting for a driver") and colours the map by it. A status is the world's present state: it is not in the books.

### Person

From the brief.

| Field | Notes |
| --- | --- |
| id, name | Plain text, not translated |
| birthDate | Age is derived from the simulation's date |
| household | Replaces "residence": the household lives in a dwelling |
| status | *Run.* What they are doing now, and why: a [status](#status) whose state is their activity, `home`, `travelling`, `working` (with its function or, on a rostered shift, its [duty](#duty)), `shopping`, `studying`, `atChildCare` (a child under 6 at the centre), `atMedicalCentre` (as a patient), `caring`, `absent`. For the selection panel ([gap 32](gaps-decided.md#the-data)) |
| position | *Run.* Building, or x and y while travelling. At tick 0, everyone is at home |
| opportunism | *Later* ([gap 45](gaps-decided.md#the-simulation)). How readily they take a dishonest chance; drawn from the seed |

Their [skills](#skill), [employments](#employment) and [absences](#absence) (retirement, illness and the rest) are those that name them ([gap 70](gaps-decided.md#the-data)). The employments replace "employer(s)": a person can work for several units at once ([gap 25](gaps-decided.md#the-data)).

**Nobody is in two places at once** ([gap 75](gaps-in-the-brief.md#the-economics)):

- **One activity.** A person has one status and one position, so they do one thing in one place at any tick. Going from sewing to cleaning changes their activity, never their role.
- **One timetable.** A person's timetable is all the shifts they are due to work. It is computed, not stored: the usual shifts of their employments, less their [absences](#absence), with their [rostered shifts](#rosteredshift) in place of the usual ones. No two shifts in it may overlap, across all their employments. The engine gives nobody a shift that would break this, and refuses a scenario whose employments overlap.
- **Crews come from the timetable.** A [step](#step) takes as crew only people whose timetable has them at their usual work in that building at that tick.

### Skill

*New.* Replaces the brief's "roles (id, skill level, …)".

| Field | Notes |
| --- | --- |
| person, role | |
| level | Which functions a person may do |
| pace | How fast they work by hand, as a multiple of the average (from about 0.6 to 1.6, held as an integer in thousandths: 600 to 1,600), drawn from the seed from phase 5, and until then 1,000 unless the scenario sets it; it can rise with experience. A slower crew raises the unit's production time. **Never** changes certificates: see [gap 10](gaps-decided.md#the-economics) |

### Employment

*New.* Replaces "employer(s)" and the hours on the role. A person can hold several employments at once, with different units ([gap 25](gaps-decided.md#the-data)). The hours from all of them go to the one work log, and are issued as certificates together.

| Field | Notes |
| --- | --- |
| person, unit, role | |
| place | The building where the work is done. Usually the unit's own; a child carer caring at home works in their own dwelling ([gap 8](gaps-decided.md#the-economics)) |
| hoursPerWeek, shift | Full time is 32 hours ([gap 44](gaps-decided.md#the-economics)). Anyone of working age may choose part-time ([gap 9](gaps-decided.md#the-economics)). Shift: start time and days. A child carer who also works part-time in a productive unit has two employments |
| from, to | Dates |
| trainee | *Later* ([gap 60](gaps-decided.md#the-economics)); from phase 1d if [gap 75](gaps-in-the-brief.md#the-economics)'s proposal is taken, for cleaners and guards moving into another trade. True for an apprentice, for the role's apprenticeship from `from`; then they are qualified. Their hours are credited as anyone's; their pace starts low and rises (from phase 5; until then the scenario sets it). False for everyone in phases 1a to 1c |
| endReason | `left`, `retired`, `unitShrank`, `dismissed`. A dismissal is decided by the unit's council ([gap 47](gaps-decided.md#the-economics)). How, and what follows, is [gap 48](out-of-scope.md#the-economics), out of scope for now |

### Absence

*New* ([gap 69](gaps-decided.md#the-data)). A time when a person is away from work, and what they are credited for it. It replaces Person's `retired` and `illness`.

| Field | Notes |
| --- | --- |
| person | |
| kind | `retired` (from 65, by choice; at the start, drawn from the seed), `ill`, `injured` (drawn from the seed), `unableToWork` (permanently), `lookingForWork` (after a dismissal or a unit shrinking; later, since [gap 48](out-of-scope.md#the-economics) is out of scope for now), `primaryCarer` (of a child under 1), `leave` (paid leave, [gap 74](gaps-decided.md#the-economics)) |
| from, to | Dates. `to` is the expected end for an illness or injury, the end of the search period for `lookingForWork`, and empty for a retirement |
| hoursCredited | Not stored: computed each week from the kind, the person's usual hours (their [employments](#employment)) and `simulationRules.nonWorkers` ([gap 70](gaps-decided.md#the-data)), and recorded in the [CertificateIssue](#the-books). Hours a week, without work (H) ([gap 9](gaps-decided.md#the-economics)): retired 20, as a top-up to any hours worked, up to 32 in all; ill and injured their usual hours; unable to work a full week; looking for work their usual hours; on leave their usual hours, up to `simulationRules.leave` weeks a year. A primary carer: none, since they are paid as a child carer, as public work ([gap 8](gaps-decided.md#the-economics)) |

### Duty

*New, phase 1d. Proposed* ([gap 75](gaps-in-the-brief.md#the-economics)). A piece of cleaning or patrol work. The units' cleaners (for cleaning) and security guards (for a patrol) cover its shifts as their usual work, where the units still have them; the roster fills the shifts they don't cover, in turn among everyone in the units. A unit that rosters everything from day one has nobody left in the role, and the roster fills every shift. Set by the councils of the units it serves, and until phase 4 by the scenario.

| Field | Notes |
| --- | --- |
| id, nameKey | `duty.works-patrol` |
| kind | `patrol`, `shopFloor` or `generalCleaning`. |
| units | List of (unit, share). Their workers take the turns that no cleaner or guard covers, and its hours are divided among their l by the shares, which add up to 1. A shop floor has one unit |
| buildings | Those it covers |
| shifts | List of (days, start, length, people needed). Days are `unitsOpen`, `unitsClosed` or `all` |

### RosteredShift

*New, phase 1d. Proposed* ([gap 75](gaps-in-the-brief.md#the-economics)). *Run.* One person's turn on a duty. The engine fills them from the duties' shifts that no cleaner or guard covers, by a fixed rule.

| Field | Notes |
| --- | --- |
| person, duty | |
| start, length | Ticks |
| block | The block it is part of: one working week of four shifts, with at most one night. Empty for a part-timer's half shift |

A block replaces all the person's usual shifts that week; a part-timer's half shift replaces the usual shift it falls on. So rostered work counts towards a person's usual hours a week, and isn't added to them.

### Household

*New* ([gap 26](gaps-decided.md#the-data)). The people who live together in a dwelling.

| Field | Notes |
| --- | --- |
| id, dwelling | |
| kind | `family` (a nuclear family), `sharehouse`, `commune` |
| pooled | Whether members' certificates go into one account. Default by kind: a family and a commune pool; a sharehouse doesn't |
| account | Labour certificates: the [account](#the-books) or accounts whose owner it is. Pooled: one account for the household. Not pooled: one per adult, and a child draws on their parent's |
| holdings | The [storage](#storage) it owns, with no limit. Consumer goods in use: one pair of shoes per member, each with its owner and the day it came into use ([gap 18](gaps-decided.md#the-economics)). At the start, each pair's age is random, from the seed |
| basket | Daily needs from the rest of the economy: food and the like, as a product in hours. Cooling, cooking and hot water are electric, so they come free with the power, not in the basket |

Its members are the people who name it; children depend on the adults they live with ([gap 70](gaps-decided.md#the-data)).

Homes have no meters. What they use of power and water is found in total, by subtraction ([FreeSupply](#the-books)).

### Vehicle

The brief's Transport. A vehicle is an [asset](#asset) that moves and carries; this adds what moving needs.

| Field | Notes |
| --- | --- |
| id, asset | Its [asset](#asset), of kind `vehicle`: type (speed, capacity), hours and life. The asset's unit is the freight unit that owns it ([gap 16](gaps-decided.md#the-economics)) |
| location, route | *Run.* Current x and y, and the route ahead. Routes are straight lines between buildings, not traffic. At tick 0, every vehicle is at the freight unit's depot |
| driver | A person, employed by the freight unit (the brief's "operator") |

Its cargo is the [shipments](#stock-targets-orders-and-shipments) loaded on it; their batches are in the [storage](#storage) it owns, up to its type's capacity ([gap 70](gaps-decided.md#the-data)).

### Stock targets, orders and shipments

*New.* What a unit aims to hold, what it is told to make, and what it asks other units for. A [plan policy](planning.md#the-shape-of-a-module) returns production orders and stock targets ([gap 65](gaps-decided.md#the-data)).

| Entity | Fields |
| --- | --- |
| StockTarget | Building, product, reorder point, order quantity, lead time. Given in the scenario, and changeable by a plan policy. Under `pull`, when the building's stock of the product, counting what is already on order, falls to the reorder point, it orders the order quantity from the unit that makes it ([gap 17](gaps-decided.md#the-economics)). The lead time is how long the order is expected to take |
| ProductionOrder | *Run.* Unit, function, batches, period. Issued by a plan policy: how many batches of the function the unit is to make in the period |
| Order | *Run.* Between units: from unit, to unit, product, quantity, date wanted, status |
| Shipment | *Run.* Order, batch, from building, to building, requested, vehicle, departed, arrived. Its status follows from these, and isn't stored ([gap 70](gaps-decided.md#the-data)): `queued` (no vehicle yet: waiting in the freight queue), `loaded` (departed, not arrived), `delivered` (arrived) |

## The books

Append-only, and written by the run ([gap 71](gaps-decided.md#the-data)): a scenario gives no records, and the opening figures it gives are entered at tick 0. See [Accounting](accounting.md) for what each one means.

**The books are written from reports only** ([gap 66](gaps-decided.md#the-data), [gap 45](gaps-decided.md#the-simulation)). The world holds what is so: the goods in each place, the minutes each person actually worked. The books hold what units report, and every other record below is entered from a Report and names it. With dishonesty off the two agree, and a test checks it ([Testing](testing.md#determinism)).

| Record | Fields |
| --- | --- |
| Report | What a unit states, written by its clerk: unit, by, tick, period or event, kind (`work` logged, `input` used, `output` made, `stockCount` at a stocktake), and what it states (person and minutes; product and quantity; batches counted). A meter reading is an `input` or `output` of a [metered](#product) product: a unit's electricity and water are inputs it used, its effluent a waste output, and a plant's supply in all its output ([FreeSupply](#the-books) is found from them) |
| Account | Owner (unit or household). Its balances (withdrawn from the community, transferred to the community, certificates held) are a *cache*: the sums of the records below that name it ([gap 70](gaps-decided.md#the-data)) |
| WorkLog | Person, unit, run and step (empty for pooled time: waiting, setting up, support work, cleaning and patrols), [duty](#duty) (for a rostered shift only; its hours go to the duty's units by their shares, rather than to the person's own unit), start, minutes worked. No two of a person's entries overlap |
| Transfer | Direct transfer between units: date, from, to, batch (none for a [metered](#product) product), quantity, hours (f/c/l) |
| AssetUse | An asset's past labour passing into a product as f: no new hours are worked ([gap 68](gaps-decided.md#the-data)). Asset, unit, tick, use (in the asset's own measure: 45 machine minutes, 12 km, 20 pairs, 1 day), hours (use × productionHours ÷ life, in seconds, the remainder carried), charged to (a [run](#run), or the unit's pooled time for the period, as a building's daily share). In the product all of it is f, whatever the asset's own split; it can carry the asset's source branch for the view of a product's chain |
| CertificateIssue | Person, household, period, hours worked, hours credited without work and why (from the person's [absences](#absence)), payout factor, certificates issued |
| Purchase | Household, store, product, quantity, hours |
| FreeSupply | What a mixed unit gives homes free in a period ([gap 69](gaps-decided.md#the-data)): unit, period, product (electricity, water, sewage treatment), supplied in all, used by units (their transfers), losses, to homes (the remainder), hours (f/c/l). Its f + c counts as public ([Accounting](accounting.md#mixed-units)). Nothing is recorded house by house |
| PeriodClose | Period, branch social averages, each unit's over or under, payout factor |

## Scenario and rules

A scenario is one file (JSON or YAML) holding the definitions, the starting world and the **SimulationRules**, which stand for decisions of the congress of councils. Each council has its own **CouncilPolicies**, in the same shape ([gap 69](gaps-decided.md#the-data)): a council sets only what it changes, such as its working week ([gap 47](gaps-decided.md#the-economics)), and the rest comes from the simulation rules. A unit's are its [`councilPolicies`](#operationalunit).

| Field | Notes |
| --- | --- |
| seed | For the engine's one random generator ([Simulation engine](simulation-engine.md#random-numbers-and-determinism)) |
| startDate, clock | Tick length, working day, week, accounting period |
| definitions, world | As above |
| simulationRules.payoutFactor | `fixed` (a value), or `previousPeriod` (computed and reconciled) |
| simulationRules.jointProducts | `byProduct` (the brief's choice); others possible later |
| simulationRules.roles | Per role kind: `paid` or `unpaid`, and from what age. Default ([gap 8](gaps-decided.md#the-economics)): child carers paid as public work for hours recorded by the child care unit, at the centre or at home, within its budget; students paid from age 12 |
| simulationRules.workingWeek | Full-time hours a week (default 32: four days of 8), the days units run (default Monday to Friday), the full-time pattern (default four days, with the day off spread evenly over the week, and a five-day option) and part-time shift lengths (default 4 hours, morning or afternoon) |
| simulationRules.nonWorkers | Default ([gap 9](gaps-decided.md#the-economics)): children through child care, school and their household; retirement a choice from age 65, credited 20 hours a week on top of any hours worked, up to a full week (32) in all; the ill and injured credited their usual hours; anyone permanently unable to work, a full week. Nothing extra per child. Each can be switched off |
| simulationRules.leave | Paid leave ([gap 74](gaps-decided.md#the-economics)): weeks a year (default 6), of which the days units close (default 10 weekdays); each worker credited their usual hours, as H. Can be switched off |
| simulationRules.childCare | Under 1: the primary carer is a full-time child carer, credited a full working week; the centre takes the child part-time only, up to the hours a week set here. From 1: the centre full-time, or a carer at home. From 6: school ([gap 8](gaps-decided.md#the-economics)) |
| simulationRules.fixedCutOff | What lasts less than this is circulating (c, a consumable in the recipe), not an asset: a needle, a blade. Default: one accounting period ([gap 68](gaps-decided.md#the-data)) |
| simulationRules.networkLosses | Per metered product: the share lost between the plant and its users (lines, leaks). It goes into the production time per kWh or m³, shared by every user, and is taken off before homes' use is found by subtraction. Default 0 in phase 1 ([gap 69](gaps-decided.md#the-data)) |
| simulationRules.population | `fixed` in phase 1: no births, deaths or moves, and runs kept to a year or two. Later, `replacement`: births, deaths and moves at rates from the seed, so the age structure stays steady ([gap 59](gaps-decided.md#the-economics)) |
| simulationRules.certificates | `keep`: unspent certificates don't lapse, so a household can save, and its balance is shown ([gap 62](gaps-decided.md#the-economics)). Later, perhaps `lapse` after a set number of periods, to compare |
| simulationRules.commuting | `notCosted` in phase 1 |
| simulationRules.dishonesty | *Phase 5* ([gap 45](gaps-decided.md#the-simulation)). Per kind (theft, false reports, feigned illness, shirking): on or off, and a rate. Off by default |
| keyNumber | Hours per unit of money, with the money unit (default 0.01667 a dollar, that is $60 an hour). Converts the scenario's opening money figures once, at tick 0; the conversion is entered in the books and the number is never used again ([gap 5](gaps-decided.md#the-economics), [The key number](key-number.md)). With no money figures, not needed |

The scenario file's schema is every field not marked *Run* ([gap 71](gaps-decided.md#the-data)). A saved run holds the scenario, the current state (both kinds of field) and the books; the books can be exported as CSV.

---

[↑ Plans](README.md)
