[↑ Plans](README.md)

---

# Simulation engine

*Stub.* The module that advances the [data model](data-model.md) through time and writes the [books](accounting.md).

## Shape

- **Headless.** No drawing, no browser APIs. It runs on its own, for the console app of phases 1 to 5 ([User interface](user-interface.md#the-console)), tests and batch runs; later, if a graphical view comes, beside it in the browser.
- **One entry point:** `step(state, ticks) → events`. The user interface sends commands (pause, speed, select) and receives events and snapshots. It never changes the state directly.
- **Recent history.** Each event names the buildings, vehicles and people it concerns, so the interface can keep each one's last 50 events for the selection panel ([gap 72](gaps-decided.md#the-simulation)). The history is not part of the state: it is not saved and never feeds the books.
- **Systems** run in a fixed order each tick (see below). Each reads and writes its own part of the state.

## The clock

- One tick is one simulated minute.
- The day, week, and accounting period (month, year) are set in the scenario.
- The tick sets the resolution of simulated time, not the speed of play. The console app runs as fast as it can. In a graphical view, speed is a multiple of real time, set in the user interface ([Time](user-interface.md#time)): from paused and 1× (real time, the default) up to as fast as the engine can run. At 1× a tick passes every real minute, and the map interpolates movement between ticks so people and vehicles still move smoothly. At high speed nothing is animated; only totals update.
- Step controls: one hour, one day, to the end of the period.

## Systems, in order each tick

1. **Schedule.** Starts and ends shifts; decides absences at the start of a day. Illness and injury start at random and last a random time; the person is credited their usual hours while off and goes back to work when fit ([gap 9](gaps-decided.md#the-economics)).
2. **People.** Moves each person along their day: home → work, school or child care centre → store → home. A child under 1 stays with their primary carer, with some part-time hours at the centre. From 1 to 5, a child goes to the centre while the adults who care for them work, or stays at home with a child carer; from 6, children go to school. Child carers work their shifts at the centre or at home. Commuting is shown but not costed.
3. **Production.** Each workstation starts a run when it can, and advances the runs it has in progress.
4. **Demand and orders.** Units and the store reorder.
5. **Logistics.** Assigns shipments to vehicles; moves vehicles; unloads.
6. **Consumption.** Households wear their goods, draw their basket, shop.
7. **Accounting.** Records work, wear and transfers as they happen; issues certificates weekly; closes periods.
8. **Events.** Collects what changed for the user interface.

Each system sets the [status](data-model.md#status) of what it decides about, with the reason, at the moment it decides ([gap 64](gaps-decided.md#the-data)): production for workstations, runs and machines, logistics for vehicles, the schedule and people for people. A machine that breaks is `broken`, waiting for a fitter, from that tick; a workstation that can't start a run says what it lacks.

## Production

- A function works in **batches** (a crate of 20 pairs), not single items.
- A recipe is a set of [steps](data-model.md#step) ([gap 57](gaps-decided.md#the-data)). A batch starts when its inputs are in stock and the crew and machines (not broken) of its starting steps are free. Its inputs are taken from the building's stock when it starts.
- Each step starts when the steps in its after are done and its own crew and machines are free. Only a step's crew works it, and a person works one step at a time; whoever isn't on a step is free for other work.
- **Equipment kept between steps** ([gap 79](gaps-decided.md#the-data)): a step's equipment is freed when the step ends, unless its line says `until` a later step. Then the run holds it until that step ends, nights and weekends included, and no other batch can take it. A step that lists equipment its run already holds uses that, and takes no more. So the drums and the sets of lasts limit how many batches can be in progress at once.
- **Steps and shifts** ([gap 77](gaps-decided.md#the-data)):
  - A step with no crew, a machine left running unattended, ignores shifts. It starts when the steps in its after are done and its machines are free, and runs to the end of its minutes, overnight and at weekends included.
  - A step with a crew runs only in its crew's shift. One still unfinished when the shift ends pauses and resumes at the crew's next shift, and the run is `idle: off shift` meanwhile. It keeps its machines. If any of its crew isn't at work in the morning, because it is their day off, whoever is free takes their place, by the rule below; the same goes for a part-timer who goes home at midday (*added by Claude in [build step](build-steps.md) 5b*: otherwise a crate left on Thursday could stand until Monday). This covers a machine step with a crew as well: a twister stops when its minder goes home.
  - A run also waits off shift between steps: when a step with no crew ends at night, the next hand step waits for the morning. A tannery batch loaded on Monday morning is sammed as wet blue on Friday ([Recipes for the shoe chain](shoe-chain-recipes.md#tanning)).
  - The minutes a machine runs overnight count towards its wear, but nobody's hours are logged, so a run's f rises overnight while its l doesn't.
- **Batches overlap, as on a line:** a workstation can have several batches in progress, each at a different step. Each is a [run](data-model.md#run) ([gap 63](gaps-decided.md#the-data)), which holds the inputs it took and the hours built up on it, step by step. When its last step is done, the run becomes a batch in the building's stock.
- **Who goes where is a fixed rule**, so runs repeat ([gap 35](gaps-decided.md#the-simulation)): when steps compete for a person or a machine, the oldest batch goes first, then the lower step id; of the free people with the role and skill, the one who has spent the least of their working time on batches is chosen, so that the work is shared evenly, and between equals the one with the lowest id (*changed 2026-12-21*: it was always the lowest id).
- Time a freed person can only wait is worked time, credited like any other; it goes to the unit's pooled time, with breaks, setting-up and support work.
- **Support work** ([gap 55](gaps-decided.md#the-economics)): a broken machine waits for a maintenance fitter to repair it; deliveries wait for a storeperson (or, in a small unit, whoever does the stores) to unload them; clerks write the books from reports. Cleaning is shared among all the unit's workers, and from phase 1d it is rostered with the patrols ([gap 75](gaps-in-the-brief.md#the-economics)). All these hours go to the unit's pooled time ([Accounting](accounting.md#the-production-time-of-a-batch)).
- A hand step takes its minutes divided by its crew's pace; a machine step takes its minutes, whoever is on it. Each person's pace is set at the start from the seed, with a small daily variation, and can rise with experience. A fast crew shortens the hand work, but never the machine time ([gap 10](gaps-decided.md#the-economics)).
- The minutes each person actually works on each step go to the work log. A slower crew therefore raises the batch's l, while each worker is still credited hour for hour.
- Finished batches go to the building's stock, ready for the next function or for shipping. Moves inside a building are not transfers.
- Stock can't exceed the building's storage, in m³ by each product's volume ([gap 27](gaps-decided.md#the-data)). A function whose finished batch won't fit doesn't start it, and a delivery that won't fit waits on its vehicle or in the freight queue until there is room.
- Joint outputs are marked main or by-product ([Accounting](accounting.md#joint-products-the-by-product-method)).

## Demand and orders

- **Pull** ([gap 17](gaps-decided.md#the-economics)). The store keeps a [stock target](data-model.md#stock-targets-orders-and-shipments) for each product: a reorder point, an order quantity and a lead time ([gap 65](gaps-decided.md#the-data)). When its stock, counting what is on order, falls to the reorder point, it orders the order quantity from the unit that makes it. Each unit does the same for its inputs. The targets are buffers, a reorder-point rule, so this is not strict just-in-time: it holds stock at every stage, and the targets are scenario variables.
- Orders to the rest of the economy are always filled, after a lead time.
- When the store runs out, households queue, first come first served. The book does not say how shortages are handled ([What the book leaves open](../../research-opus5_5/fundamental-principles-economic-model.md#what-the-book-leaves-open)).
- *Later:* a production plan from the congress of workers' councils, as an alternative policy, which issues [production orders](data-model.md#stock-targets-orders-and-shipments) per unit and period. See [Planning](planning.md).

## Logistics

- Transport is a service any unit can call on, on demand ([gap 16](gaps-decided.md#the-economics)). When a batch is ready to go, the sending unit puts a shipment in a single queue shared by all units. The freight unit owns the vehicles and serves the queue first come, first served, as vehicles come free. The shipment waits at the sender until then.
- Kept very simple: no priorities, no grouping of loads, no route planning.
- Vehicles move in straight lines between buildings at their speed. No traffic, no road network in phase 1.
- On arrival, the goods and the freight leg are two direct transfers ([Accounting](accounting.md#direct-transfers)).

## Random numbers and determinism

The same build, scenario and seed give the same run. Runs from different builds need not match ([gap 35](gaps-decided.md#the-simulation)).

- One seed in the scenario, and **one seeded generator** for the whole engine, with a fixed algorithm (for example PCG32 or xoshiro128\*\*).
- **Nothing varies at random until phase 5** ([Phases](README.md#phases)): everyone works at standard pace unless the scenario sets a crew's pace, nobody falls ill, and machines don't break. Days off, the age of each pair of shoes at the start and when households shop are spread by a fixed rule. The rules above for illness, pace and breakdowns are for when variation comes in.
- People, units and buildings are always processed in id order. No iteration over a `Dictionary` or `HashSet`, whose order isn't guaranteed.
- Integers in the books ([Accounting](accounting.md#numbers)) and in everything that feeds them: pace in thousandths, durations in whole minutes. No `System.Random` (the engine's own generator is the only source of chance) and no `Math.Log`, `Math.Exp` or `Math.Pow` in the engine: they call the platform's maths library, whose last digits can differ between Windows, Linux and WebAssembly. Floating point is allowed only for positions on screen.
- The engine never reads the real clock. Play speed changes how often the interface calls `step`, not what a step does. Commands given during a run are logged with their tick.
- Test: the same scenario and seed give the same hash of the state after a year ([Testing](testing.md#determinism)).

## Dishonesty

*Phase 5, with random variation* ([Phases](README.md#phases); [gap 45](gaps-decided.md#the-simulation)). Theft, cooking the books and shirking, each a policy, off by default.

- **From phase 1**, the engine keeps what happened (goods in each place, minutes actually worked) apart from what is reported, and the books are written only from [reports](data-model.md#the-books) ([gap 66](gaps-decided.md#the-data)). With dishonesty off, the two always agree; a test checks it.
- A person's opportunism, drawn from the seed, and the chance of being seen decide whether they take an opportunity.
- Detection: a stocktake at the end of each period, each unit's production time against its branch's average, and each public unit against its budget ([14 b](../../Documents/fundamental_principles/14b_The_Control_of_Operational_Life_II.md#b-control-under-communism)).

## Performance

- State held as arrays of plain numbers per field (structure of arrays), not as objects per person, once numbers reach the thousands (phase 3, [Phases](README.md#phases)).
- People who are at home or at work do nothing between their events: schedule the next event rather than check every tick.
- The target is about 10,000 people, every one an agent ([gap 36](gaps-decided.md#the-simulation)). Past that, whole units could switch to aggregate mode: a crew is a count, not people. Not built for now.

## Saving

- Save: scenario, current state, books. Load restores the run exactly, including the generator's state and the log of commands given during the run.
- Export the books as CSV.

---

[↑ Plans](README.md)
