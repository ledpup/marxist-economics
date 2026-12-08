[↑ Plans](README.md)

---

# Gaps in the brief

What the [brief](README.md#ledpups-brief) leaves out, gets at odds with the GIC's model, or needs to settle before code is written. Gaps keep their numbers when they move from Open to Decided.

**Open: 16** (58–73, from a review of the [data model](data-model.md), 2026-12-07). Each has a proposal that stands as the default until overruled.
**Decided: 57.** In [Decided gaps](gaps-decided.md), each with the decision and why.
ledpup's answers, which settled them, are in [ledpup's answers on the gaps](gaps-answers.md).

## Open

What a city-building simulation needs in order to make the economy visible (work in progress, the reasons things stop, the map), and places where the data model repeats one idea under several names.

### The economics

- **58. Vacancies, applications and council decisions.** Gap 48 decided that units post vacancies and their assemblies accept or decline applicants, and that a dismissal is voted, recorded and can be appealed. None of these is in the [data model](data-model.md), and the council's other decisions (its working rules, gap 47) have no record either. **Proposal:**
  - **Vacancy:** unit, role, hours a week, posted, filled or withdrawn.
  - **Application:** person, vacancy, date, accepted or declined.
  - **Decision:** unit, date, kind (`rules`, `admit`, `dismiss`, `appeal`), what was decided, the reason. Kept in the books, so a click on a unit shows its council's record. This makes [workers' democracy](workers-democracy.md) visible, as the hours are.

  → [Data model](data-model.md#employment), [Workers' democracy](workers-democracy.md#what-the-simulation-takes-from-this)
- **59. Population over time.** People age (children turn 12 and are paid to study; adults reach 65 and may retire), but nobody is born, dies, or moves in or out. A run of several years ages the town and leaves posts empty. **Proposal:** a policy `policies.population`: `fixed` (the default for phase 1: no births, deaths or moves, and runs kept to a year or two) or `replacement` (later: births, deaths and moves at rates from the seed, so the age structure stays steady, as simple reproduction needs).

  → [Data model](data-model.md#scenario-and-policies)
- **60. Training: how someone gets a role.** A Skill has a level and a pace that rises with experience, but nothing says how a person gets a skill in the first place. It will matter once people retire or are dismissed and a post has to be filled, and boutique lines (gap 46) have trainees. **Proposal:** phase 1 gives everyone their skills at the start. Later, a trainee is an employment in the role with `trainee: true`: their hours are worked and credited as anyone's, their pace starts low and rises, and the slower work raises the unit's production time, as gap 10 already allows for. Training at the school (students from 12) can come later still.

  → [Data model](data-model.md#skill)
- **61. The end of a building's life.** Worn-out machines are replaced through the gate (phase 1), but buildings wear too (`lifeYears`) and nothing says what happens when one is worn out. **Proposal:** in phase 1, runs are far shorter than a building's life, so say so and do nothing. When construction comes in (with expansion, gap 19), a building is replaced or renewed by a construction unit, like any fixed means of production.

  → [Accounting](accounting.md#wear-and-tear-f)
- **62. Certificates between periods.** The books have certificates issued and spent, but not what happens to those left unspent: whether they can be saved up without limit, or lapse after a time. The GIC doesn't say; Marx's "theatre ticket" suggests they are only a claim for the period. **Proposal:** a policy `policies.certificates`: `keep` (the default: they don't lapse, and the balance is shown) or `lapse` after a set number of periods, with the lapsed hours shown. Invariant 5 ([Accounting](accounting.md#invariants)) is checked against what is spent, not what is held.

  → [Accounting](accounting.md#labour-certificates)

### The data

- **63. Work in progress.** The model has finished batches only. The engine has batches overlapping on a line, each at a different step, with crews and machines assigned to them ([engine](simulation-engine.md#production)), but the model has nowhere to hold that. This is where hours visibly build up, which is the point of the simulation. **Proposal:** two entities.
  - **Workstation** (a function in a building): building, function, number of workstations, machines assigned. `Building.functions` and `Machine.function` point to it.
  - **Run** (a batch being made): workstation, batch number, inputs taken, the state of each step (waiting, running with its crew and machines, done), and the f, c and l built up so far. When the last step is done, the run becomes a batch in stock. A click on a workstation shows its runs, and the hours climbing on each.

  → [Data model](data-model.md#function), [Simulation engine](simulation-engine.md#production)
- **64. Status and why.** A click shows numbers but not causes. City-building games (Banished, Factorio) make an economy readable by saying why each thing is doing what it is doing. **Proposal:** every workstation, run, machine, vehicle and person has a `status` with a reason code and the tick it started: "idle: no upper leather", "waiting for a crew", "output store full", "broken, waiting for a fitter since 10:14", "loaded, waiting for a driver". The reason codes are translation keys. The engine sets them where it decides; the interface shows them, and colours the map by them.

  → [Data model](data-model.md#the-world), [User interface](user-interface.md#selection)
- **65. Stock targets and production orders.** Pull runs on a target stock of each product at each building, and the [plan policies](planning.md#the-shape-of-a-module) return production orders and stock targets, but neither is in the model. **Proposal:** a **StockTarget** (building, product, reorder point, order quantity, lead time), given in the scenario and changeable by a policy; and a **ProductionOrder** (unit, function, batches, period), issued by a plan policy. The Order entity stays for orders between units.

  → [Data model](data-model.md#shipment-and-order), [Planning](planning.md)
- **66. Reports beside what happened.** The engine keeps what happened apart from what is reported, from phase 1, and writes the books only from reports ([engine](simulation-engine.md#dishonesty)), but the model has no reports. **Proposal:** a **Report** record (unit, period or event, what it states: work logged, stock counted, output), written by the unit's bookkeeper. The world holds what is so; the books are built from reports only. With dishonesty off the two agree, and the test checks it.

  → [Data model](data-model.md#the-books), [Simulation engine](simulation-engine.md#dishonesty)
- **67. The map.** The model has a Location (a grid cell) but no grid: its size, what is in each cell, the roads people and lorries follow. Roads aren't costed (gap 49), but paths, placing buildings and drawing all need them. **Proposal:** a **Map**: width and height in cells; each cell's ground (`open`, `road`, `water`) and what occupies it (a building, or nothing). Paths run along roads, by a fixed rule so runs repeat. Drop Location's optional latitude and longitude until a real map is wanted.

  → [Data model](data-model.md#location), [User interface](user-interface.md#the-map)
- **68. One Asset for fixed means of production.** MachineType, VehicleType, a building's wear and a Design all charge f the same way: hours embodied, divided by a life measured in something (hours of use, hours driven, days, pairs made). WearEntry already treats them as one. A design is the odd one: it is not a thing, nothing about it wears out, and its "life" is a decision (the planned run), not use. But its hours are charged to f by the same rule. **Proposal:** one **Asset** for all four.
  - **For every asset:** `productionHours`, `life` (a quantity and its measure: `hoursUsed`, `hoursDriven`, `days`, `unitsMade`), `used`, `state`. f charged so far = used × productionHours ÷ life.
  - **For physical assets only:** `place`, `breakdownRate`, repair by a fitter. Null for a design. A design's states are `in design`, `in use` and `written off`; `broken` and `worn out` don't apply.
  - A machine type becomes a Product with category `fixed` and asset fields, so when machine-building comes in, a function's output is a batch of machines, and installing one makes it an asset. A vehicle is an asset that moves and carries.
  - **AssetUse** replaces WearEntry in the books. It records an asset's past labour passing into a product as f: no new hours are worked. Fields: asset, unit, tick, use (in the asset's own measure: 45 machine minutes, 12 km, 20 pairs, 1 day), hours (use × productionHours ÷ life, in seconds, the remainder carried), and what it is charged to (a run, or the unit's pooled time for the period, as a building's daily share). The asset's `used` is the sum of its uses, so it is a cache (gap 70). In the product all of it is f, whatever the asset's own f/c/l split; for the view of a product's chain it can carry the asset's source branch.
  - **A new invariant:** over its life, an asset's uses plus any write-off add up to its productionHours.
  - **Kinds of asset**, by how they behave, not by what they are called:

    | Kind | Examples | Life measured in | Physical | Moves | Breaks down | Phase |
    | --- | --- | --- | --- | --- | --- | --- |
    | `equipment` | Sewing machine, press, hammer, workbench, table | Hours used, or years | Yes | No | Machines yes, hand tools no | 1 |
    | `vehicle` | Lorry | Hours driven or km | Yes | Yes | Yes | 1 |
    | `building` | Shoe factory, tannery | Years | Yes | No | No | 1 |
    | `tooling` | Lasts, sole moulds, cutting dies, patterns | Units made (pairs) | Yes | No | Rarely | 1 |
    | `container` | Reusable crates, pallets | Trips | Yes | Yes, with the batch | No | 1, if crates are reused |
    | `network` | Power lines, water mains, sewers; roads later | Years | Yes, over many cells | No | Yes | 1 (roads later, gap 49) |
    | `design` | A mainline design; later software and drawings | Units made | No | No | No | 1 |
    | `land` | Cleared, drained, fenced or terraced fields | Years | Yes, over many cells | No | No | With agriculture |
    | `living` | Draught and breeding animals, dairy herds, orchards, vines | Years | Yes | Animals yes | Illness | With agriculture |
    | `resource` | Mine, quarry, forest, well | Years, with depletion recorded beside the hours | Yes | No | No | With mining or forestry |

  - **No tool and machine split.** Marx's test (*Capital* I, ch. 15, section 1) is what moves the working part: the hand (a tool) or a mechanism (a machine), however it is powered. By that test a sewing machine is a machine, yet its operator sets the pace by guiding the cloth. What the simulation needs from the distinction is who sets the pace, and that is on the [step](data-model.md#step) already: `hand` or `machine` (gaps 10 and 57). So tools and machines are both `equipment`. An asset is tracked one by one (a sewing machine) or as a count with an average age (30 hammers).
  - **Fixed or circulating** is the distinction that matters for the books (Marx, *Capital* II): whether something passes its hours on over many periods or within one. A needle or a blade used up within a period is c, a consumable in the recipe, not an asset. A policy sets the cut-off: by default, anything that lasts less than one accounting period is circulating.
  - **Land** works like a building, over a set of map cells. Unimproved land and natural resources carry no hours: they are not products of labour. Only improvements (clearing, draining, fencing, terracing) and development (shafts, access roads) do. Improvements used up in a season (fertility, tillage) are c in the crop's recipe, not part of the asset. A resource's depletion is a physical quantity recorded beside the hours, as greenhouse gases are (gap 50).
  - **Containers** go with the batch between units. Default: the freight unit owns them as a pool, and each trip is one use.
  - **Networks** carry the power station's and the waterworks' f into the production time of a kWh and a m³.
  - **Living assets** need c every day (feed) to stay in use, reproduce, and take years before they yield (an orchard).
  - *To decide later* (phase 5, three shoe factories): if one design is used by several factories, whether its hours are spread over all their pairs, or each factory makes or takes its own copy (gap 14 has the unit that made it use it).

  → [Data model](data-model.md#machinetype), [Data model](data-model.md#design), [Accounting](accounting.md#wear-and-tear-f)
- **69. Other shapes that repeat.** **Proposal:** one shape for each, used wherever it occurs.
  - **Storage:** batches in a place, up to a limit in m³. A building's stock, a vehicle's cargo and a household's holdings are all storage, and `Batch.place` already points to any of them.
  - **Absence:** person, kind (`retired`, `ill`, `injured`, `lookingForWork` after a dismissal (gap 48), `primaryCarer`), from, to, hours credited a week. It replaces `Person.retired` and `Person.illness`, and CertificateIssue's "credited without work and why" reads it.
  - **Rules:** the scenario's policies and a unit's council rules are the same settings at two levels. One shape, given by the scenario and overridden by a council (gap 47).
  - **Recipe lines for energy, water and effluent:** these are products already (rows of *A*), so drop Function's and VehicleType's `energy`, `water` and `effluent` fields and list them as inputs and outputs. Product gains `delivery`: `shipped` or `metered` (by wire or pipe).
  - **Distribution** in place of Purchase: household, product, quantity, hours, and how it was got: `certificates` (the store) or `free` (power and water to homes). Free supply to homes lowers the payout factor but has no record in the books at present.

  → [Data model](data-model.md)
- **70. Fields that can be derived.** **Proposal:** drop `Branch.products` (it repeats `Product.branch`), and the `productive` and `public` values of `Role.kind` (they follow from the unit of the employment; keep `care` and `study`, which policies need). Mark running totals (`hoursUsed`, `unitsMade`, account balances) as caches that can be rebuilt from the books, so the books stay the one source of truth.

  → [Data model](data-model.md#principles)
- **71. What a scenario gives, and what a run derives.** The model mixes what a scenario author writes (recipes, units, people, policies) with state the engine sets as it runs (`activity`, `position`, `hoursUsed`, status). **Proposal:** mark each field `scenario` or `run`. The scenario file's schema is the first set only; a saved run holds both, with the books.

  → [Data model](data-model.md#scenario-and-policies)

### The simulation

- **72. A history for the inspector.** The books answer "how many hours"; nothing answers "what just happened here". **Proposal:** each building, vehicle and person keeps a short log of its recent events (the last 50, say), from the engine's event stream: "10:02 took 2 m² of lining", "10:14 sewing machine 3 broke", "10:40 Ana Ruiz started closing". Not saved with the run and not part of the books; it is for the selection panel only.

  → [User interface](user-interface.md#selection), [Simulation engine](simulation-engine.md#shape)
- **73. What to build first.** Phase 1 starts from the data model, but the shoe scenario's recipes are still *to fill in* ([Shoe scenario](shoe-scenario.md#recipes)), and without them nothing can run or be tested. **Proposal:** the first milestone is the recipes filled in, then a thin slice in code: gate → tannery → shoe factory → store → one household, with work logs, transfers, wear, weekly certificates and the [invariants](accounting.md#invariants) checked. Writing the scenario schema as types will settle much of the model faster than more prose. The data model then describes that schema.

  → [README](README.md#phases), [Testing](testing.md)

---

[↑ Plans](README.md)
