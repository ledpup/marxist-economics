[↑ Plans](README.md)

---

# Data model

The abstract model the simulation runs over. It is independent of language and storage: the [technology](technology.md) plan decides how it is held in memory. The brief's components are all here, reworked where the [gaps](gaps-in-the-brief.md) call for it. New entities are marked *new*.

## Principles

- **Four layers.**
  - *Definitions*: the catalogue, fixed for a scenario (roles, products, functions, machine types, branches).
  - *The world*: what exists and changes (people, units, buildings, machines, batches, vehicles).
  - *The books*: an append-only record of what happened (work, transfers, certificates, purchases).
  - *Policies*: the rules a scenario chooses (payout factor timing, who is paid, joint-product method).
- **Ids** are stable strings in scenario files (`role.shoemaker`, `bld.tannery`) and small integers at run time.
- **Names are translation keys** for anything defined by the scenario (`role.shoemaker` → "Shoemaker" / "Zapatero"). People's names are plain text. See [Internationalisation](internationalisation.md).
- **Hours are integer seconds**, never floating point. See [Accounting](accounting.md#numbers).
- **Quantities are metric** ([gap 23](gaps-decided.md#the-data)): m, m², m³, kg, kWh, and counts (pairs, boxes). The engine, the books and scenario files hold nothing else. US customary units, if they come, are a display layer in the interface only.
- **Every quantity of hours keeps its split** into f, c and l, so the screen can always show where a product's hours came from.

## Overview

```
DEFINITIONS                         THE WORLD                               THE BOOKS
                                    
Branch ◄──── Product ◄─────────────── Batch (qty, f/c/l hours, place)        Account (per unit, per household)
               ▲  ▲                     ▲                                      ▲
               │  └── Recipe in/out ─┐  │ made / used by                       │ entries
MachineType    │                     │  │                                      │
   ▲           │     Function ◄──────┴── Building ──── OperationalUnit ────── Transfer (unit → unit)
   └── Machine ┼──── (steps: roles,        │  (grid cell,     │ (productive/    WorkLog (person, hours)
       (hours, │      machine types)       │   footprint)     │  public/mixed)  CertificateIssue
        life)  │                           │                  │                 Purchase (household → store)
Role ◄─────────┼──── Skill ◄── Person ─────┼── Employment ────┘
               │               │  └── Household ── lives in ── Building (dwelling)
VehicleType ◄──┴── Vehicle ── owned by the freight unit, driven by a Person; carries Shipment (Batch, from → to)
```

## Definitions

### Role

From the brief. A kind of work.

| Field | Notes |
| --- | --- |
| id, nameKey | `role.shoemaker`. In Spanish, named by the trade or activity, not the person: see [Internationalisation](internationalisation.md#job-titles) |
| kind | `productive`, `public`, `care` (child carer), `study` (student). Decides what policy applies to certificates |
| work | `direct` (crews a function, so its minutes go on batches) or `support` (bookkeeper, clerk, storeperson, maintenance fitter, cleaner: its hours go to the unit's pooled time, [gap 55](gaps-decided.md#the-economics)) |

### Branch

*New.* All units that make the same product. Needed for the social average.

| Field | Notes |
| --- | --- |
| id, nameKey | `branch.footwear` |
| products | The products whose social average this branch keeps |

### Product

The brief's "Consumable", widened. A *kind* of thing; quantities of it are [batches](#batch).

| Field | Notes |
| --- | --- |
| id, nameKey | `prod.upper-leather` |
| unit | `pair`, `m2`, `kg`, `m`, `kWh`, `m3`, `box`, `basket` |
| category | `circulating` (raw material, consumable: c), `fixed` (machine, building: f), `consumer` (for households), `service` (freight, electricity, water, which are used as they are made) |
| branch | Which branch's social average applies |
| initialHoursPerUnit | Production time on day one, before the books have any history. Split into f/c/l where known. Given as a money price (*estimate*) and converted by the key number, or in hours directly |
| volume | m³ per unit, packed. What it takes up in a building's storage or a vehicle ([gap 27](gaps-decided.md#the-data)) |
| wearDays | Consumer durables only: how long it lasts in use. Shoes: 365 days ([gap 18](gaps-decided.md#the-economics)); with three kinds of shoe, leather 730, synthetic 365, textile 274 ([gap 51](gaps-decided.md#the-economics)) |

### Function

From the brief ("braiding works", "thread works"), with the recipe it was missing. A production process that a building can host.

| Field | Notes |
| --- | --- |
| id, nameKey | `fn.cutting` |
| inputs | List of (product, quantity per batch) |
| outputs | List of (product, quantity per batch, `main` or `byProduct`). See [the by-product method](accounting.md#joint-products-the-by-product-method) |
| steps | List of [steps](#step): the work on one batch, which may run in parallel ([gap 57](gaps-decided.md#the-data)) |
| energy | kWh per batch |
| water | m³ per batch. Tanning uses the most |
| effluent | m³ per batch sent to the waterworks for treatment, by product (tannery effluent is its own) ([gap 49](gaps-decided.md#the-economics)) |

**Technical coefficients are calculated, not stored.** A [technical coefficient](glossary.md#planning) is a recipe line divided by the quantity of the main output per batch: 2 m² of lining for a crate of 20 pairs is 0.1 m² a pair. Storing it would be a second copy of the recipe that could fall out of step with it. The [plan policy](planning.md) builds the matrix *A* and the labour vector *l* from the recipes when it needs them, once per run if speed matters.

| Recipe field | Coefficient, per unit of main output |
| --- | --- |
| inputs | Each input's quantity ÷ main output |
| energy, water, effluent | Each ÷ main output. Electricity, water and effluent treatment are products, so they are rows of *A* like any other input |
| steps (machine) | Machine wear: each machine step's minutes × its machines, ÷ the machine type's lifeHours |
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
| machines | List of (machine type, count), for a machine step |
| after | The steps it waits for. Empty: it can start as soon as the batch does |

Two figures follow from the steps, and neither is stored:

- **Standard labour per batch** = Σ over the steps of people × minutes. Parallel steps don't change it.
- **Elapsed time per batch** = the longest chain of steps through after. It sets the function's capacity in batches a day.

### MachineType

*New*, split from the brief's Machine.

| Field | Notes |
| --- | --- |
| id, nameKey | `mt.sewing-machine` |
| productionHours | Hours embodied in one machine |
| lifeHours | Hours of use before it is worn out. f per hour of use = productionHours ÷ lifeHours |
| breakdownRate | Chance per hour of use, drawn from the seed |

### VehicleType

*New.* Like MachineType, plus speed and capacity.

| Field | Notes |
| --- | --- |
| id, nameKey, productionHours, lifeHours | As for MachineType (life in hours of driving) |
| speed | Cells per simulated minute |
| capacity | m³, loaded by the products' [volume](#product) ([gap 27](gaps-decided.md#the-data)) |
| energy | kWh or fuel per cell travelled |

## The world

### Location

From the brief, changed from latitude and longitude to the grid.

| Field | Notes |
| --- | --- |
| x, y | Grid cell |
| lat, long | Optional. For placing the grid on a real map later |

### OperationalUnit

From the brief. The body that keeps the books and holds the right of disposal.

| Field | Notes |
| --- | --- |
| id, name | Name is plain text (units have proper names), or a key for generic ones |
| type | `productive`, `public`, `mixed`. Not "private": see [gap 2](gaps-decided.md#the-economics) |
| branches | For productive units. A unit can make products of several branches (the components works makes soles, thread and laces); it keeps its books per product |
| buildings | One or more. The unit's location is that of its buildings |
| account | Its books |
| publicBudget | Public units: hours a period, set by the scenario (GSW budget) |
| councilRules | The unit's own working rules, decided by its workers' council ([gap 47](gaps-decided.md#the-economics)): working day and week, the days it runs, shifts, full-time and part-time patterns, boutique days. Each defaults to the scenario's [policies](#scenario-and-policies) |

Its employees come from [Employment](#employment), not a list on the unit.

### Building

From the brief.

| Field | Notes |
| --- | --- |
| id, name | |
| unit | The operational unit that runs it. Dwellings have none: they are existing housing, outside the books for now, with no hours and no wear ([gap 43](gaps-decided.md#the-economics)) |
| location, footprint | Grid cell of the top-left corner; width × height in cells |
| kind | For drawing only: `dwelling`, `works`, `store`, `warehouse`, `depot`, `public`, `power`, `gate` (the edge of the map). What a building does follows from its functions ([gap 28](gaps-decided.md#the-data)) |
| functions | Functions it hosts, each with a number of workstations |
| machines | Machine instances in it |
| stock | Batches held. Their total [volume](#product) can't exceed the storage limit |
| capacity | Only the limits that fit the building ([gap 27](gaps-decided.md#the-data)). Homes and workplaces are separate buildings. `residents` for a dwelling; `workersOnShift` for a workplace; `storage` in m³ for a workplace or a building that distributes goods (store, warehouse, depot). A delivery that won't fit waits; a function whose output won't fit stops |
| productionHours, lifeYears | Buildings wear too: part of f |

### Machine

From the brief.

| Field | Notes |
| --- | --- |
| id, type | |
| building, function | Where it stands and what it is used for |
| hoursUsed | Running total. Wear charged so far = hoursUsed × productionHours ÷ lifeHours |
| state | `idle`, `working`, `broken`, `worn out` |

### Design

*New* ([gap 14](gaps-decided.md#the-economics)). A mainline design: fixed means of production made by the unit that uses it, and worn by the pair, not by the hour. Boutique designs are not recorded this way: their designer's hours are l on the run.

| Field | Notes |
| --- | --- |
| id, product, unit | The mainline product it is for, and the unit that made it and uses it |
| productionHours | The designer's hours on it, split into f, c and l like any product's |
| lifeUnits | The run's planned number of pairs |
| unitsMade | Running total. Wear charged so far = unitsMade × productionHours ÷ lifeUnits |
| state | `in design`, `in use`, `worn out`, `written off` |

### Batch

*New.* A quantity of one product in one place. Replaces the brief's "consumables" list on buildings.

| Field | Notes |
| --- | --- |
| product, quantity | |
| hours | Production time per unit, split into f, c and l |
| hoursBasis | `own` (this unit's figure) or `social` (the branch average it was passed on at) |
| place | A building's stock, a vehicle, or a household |
| madeBy, madeOn | Unit and date, for the panel |
| sources | Optional: hours by source branch, for showing a product's chain. Kept per batch, not per item |

### Person

From the brief.

| Field | Notes |
| --- | --- |
| id, name | Plain text, not translated |
| birthDate | Age is derived from the simulation's date |
| retired | From 65, by choice ([gap 9](gaps-decided.md#the-economics)); at the start, drawn from the seed |
| illness | Current illness or injury, if any: start, expected end. Drawn from the seed |
| household | Replaces "residence": the household lives in a dwelling |
| skills | List of [Skill](#skill) |
| employments | List of [Employment](#employment). Replaces "employer(s)": a person can work for several units at once ([gap 25](gaps-decided.md#the-data)) |
| activity | What they are doing now: `home`, `travelling`, `working` (with function), `shopping`, `studying`, `atChildCare` (a child under 6 at the centre), `atMedicalCentre` (as a patient), `caring`, `absent`. For the selection panel ([gap 32](gaps-decided.md#the-data)) |
| position | Building, or a grid position while travelling |
| opportunism | *Later* ([gap 45](gaps-decided.md#the-simulation)). How readily they take a dishonest chance; drawn from the seed |

### Skill

*New.* Replaces the brief's "roles (id, skill level, …)".

| Field | Notes |
| --- | --- |
| person, role | |
| level | Which functions a person may do |
| pace | How fast they work by hand, as a multiple of the average (from about 0.6 to 1.6, held as an integer in thousandths: 600 to 1,600), drawn from the seed; it can rise with experience. A slower crew raises the unit's production time. **Never** changes certificates: see [gap 10](gaps-decided.md#the-economics) |

### Employment

*New.* Replaces "employer(s)" and the hours on the role. A person can hold several employments at once, with different units ([gap 25](gaps-decided.md#the-data)). The hours from all of them go to the one work log, and are issued as certificates together.

| Field | Notes |
| --- | --- |
| person, unit, role | |
| place | The building where the work is done. Usually the unit's own; a child carer caring at home works in their own dwelling ([gap 8](gaps-decided.md#the-economics)) |
| hoursPerWeek, shift | Full time is 32 hours ([gap 44](gaps-decided.md#the-economics)). Anyone of working age may choose part-time ([gap 9](gaps-decided.md#the-economics)). Shift: start time and days. A child carer who also works part-time in a productive unit has two employments |
| from, to | Dates |
| endReason | `left`, `retired`, `unitShrank`, `dismissed`. A dismissal is decided by the unit's council ([gap 47](gaps-decided.md#the-economics), [gap 48](gaps-decided.md#the-economics)) |

### Household

*New* ([gap 26](gaps-decided.md#the-data)). The people who live together in a dwelling.

| Field | Notes |
| --- | --- |
| id, dwelling | |
| kind | `family` (a nuclear family), `sharehouse`, `commune` |
| members | People. Children depend on the adults they live with |
| pooled | Whether members' certificates go into one account. Default by kind: a family and a commune pool; a sharehouse doesn't |
| account | Labour certificates. Pooled: one account for the household. Not pooled: one per adult, and a child draws on their parent's |
| holdings | Consumer goods in use: one pair of shoes per member, each with its owner and the day it came into use ([gap 18](gaps-decided.md#the-economics)). At the start, each pair's age is random, from the seed |
| basket | Daily needs from the rest of the economy: food and the like, as a product in hours. Heat is electric, so it is metered, not in the basket |
| metered | Electricity (kWh, heating included) and water (m³) used each day. Free to the household; the meter is how the power station and the waterworks split their books ([gap 15](gaps-decided.md#the-economics)) |

### Vehicle

The brief's Transport, split into type and instance.

| Field | Notes |
| --- | --- |
| id, type | |
| unit | The freight unit that owns it ([gap 16](gaps-decided.md#the-economics)) |
| location, route | Current cell, and the cells ahead. Routes are straight lines or simple grid paths, not traffic |
| cargo | Shipments |
| driver | A person, employed by the freight unit (the brief's "operator") |
| hoursUsed | For wear, as for machines |

### Shipment and Order

*New.*

| Entity | Fields |
| --- | --- |
| Order | From unit, to unit, product, quantity, date wanted, status |
| Shipment | Order, batch, from building, to building, requested, vehicle, departed, arrived. Status: `queued` (waiting in the freight queue), `loaded`, `delivered` |

## The books

Append-only. See [Accounting](accounting.md) for what each one means.

| Record | Fields |
| --- | --- |
| Account | Owner (unit or household), balances: withdrawn from the community, transferred to the community, certificates held |
| WorkLog | Person, unit, function, start, minutes worked |
| Transfer | Direct transfer between units: date, from, to, batch, quantity, hours (f/c/l) |
| WearEntry | Machine, building or design, unit, date, hours of f charged |
| CertificateIssue | Person, household, period, hours worked, hours credited without work and why (retired, ill), payout factor, certificates issued |
| Purchase | Household, store, product, quantity, hours |
| PeriodClose | Period, branch social averages, each unit's over or under, payout factor |

## Scenario and policies

A scenario is one file (JSON or YAML) holding the definitions, the starting world and the policies. The policies stand for decisions of the congress of councils. The working week is a default: each unit's council can set its own ([gap 47](gaps-decided.md#the-economics)).

| Field | Notes |
| --- | --- |
| seed | For the engine's one random generator ([Simulation engine](simulation-engine.md#random-numbers-and-determinism)) |
| startDate, clock | Tick length, working day, week, accounting period |
| definitions, world | As above |
| policies.payoutFactor | `fixed` (a value), or `previousPeriod` (computed and reconciled) |
| policies.jointProducts | `byProduct` (the brief's choice); others possible later |
| policies.roles | Per role kind: `paid` or `unpaid`, and from what age. Default ([gap 8](gaps-decided.md#the-economics)): child carers paid as public work for hours recorded by the child care unit, at the centre or at home, within its budget; students paid from age 12 |
| policies.workingWeek | Full-time hours a week (default 32: four days of 8), the days units run (default Monday to Friday), the full-time pattern (default four days, with the day off spread evenly over the week, and a five-day option) and part-time shift lengths (default 4 hours, morning or afternoon) |
| policies.nonWorkers | Default ([gap 9](gaps-decided.md#the-economics)): children through child care, school and their household; retirement a choice from age 65, credited 20 hours a week on top of any hours worked, up to a full week (32) in all; the ill and injured credited their usual hours; anyone permanently unable to work, a full week. Nothing extra per child. Each can be switched off |
| policies.childCare | Under 1: the primary carer is a full-time child carer, credited a full working week; the centre takes the child part-time only, up to the hours a week set here. From 1: the centre full-time, or a carer at home. From 6: school ([gap 8](gaps-decided.md#the-economics)) |
| policies.commuting | `notCosted` in phase 1 |
| policies.dishonesty | *Later* ([gap 45](gaps-decided.md#the-simulation)). Per kind (theft, false reports, feigned illness, shirking): on or off, and a rate. Off by default |
| keyNumber | Hours per unit of money, with the money unit (default 0.01667 a dollar, that is $60 an hour). Converts the scenario's opening money figures once, at tick 0; the conversion is entered in the books and the number is never used again ([gap 5](gaps-decided.md#the-economics), [The key number](key-number.md)). With no money figures, not needed |

Runs can be saved (scenario plus current state plus books) and the books exported as CSV.

---

[↑ Plans](README.md)
