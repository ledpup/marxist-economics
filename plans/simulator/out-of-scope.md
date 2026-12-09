[↑ Plans](README.md) · [Gaps in the brief](gaps-in-the-brief.md) · [Decided gaps](gaps-decided.md)

---

# Out of scope

What the simulation leaves out for now. Gaps keep the numbers they had while [open](gaps-in-the-brief.md#open) or [decided](gaps-decided.md). Each keeps what was decided or proposed for it, so the design is ready when it comes in, and says why it is left out. The answers that put them here are in [ledpup's answers on the gaps](gaps-answers.md).

**Out of scope: 6.** 19, 43, 48, 50, 58, 67.

## The economics

- **19. Expansion, large projects, the disaster fund are out of scope for now.** **Decision:** the scenario is simple reproduction. Expansion (a), special accumulation and the disaster fund keep their place in the payout factor ([E10](../../research-opus5_5/fundamental-principles-economic-model.md#e10-the-payout-factor-with-expansion)) but are zero until a later phase. *Why:* following the shoe through the chain doesn't need them. → [Accounting](accounting.md#the-payout-factor), [Shoe scenario](shoe-scenario.md#later-versions)
- **43. Housing is out of scope.** **Decision:** the simulation uses existing housing. Dwellings are there from the start; no unit runs them, and they carry no hours and no wear in the books. *Why:* the book does not say how housing is provided, and it isn't needed to follow the shoe. → [Shoe scenario](shoe-scenario.md#units-buildings-and-functions), [Data model](data-model.md#building)
- **48. Leaving a unit, and finding another.** Gap 47 lets a council dismiss, and leaves people free to refuse work. Neither book says what happens next ([unemployment note](../../research-opus5_5/unemployment-and-inability-to-work.md#what-the-book-leaves-open)). **Decision:**
  - **How a dismissal is decided.** By the unit's assembly (its delegates, in a large unit), by vote, with the reason recorded in the unit's books, which are open to all. Never by one person, and never by a body outside the unit.
  - **Appeal.** A dismissed worker can appeal to a body the congress of councils sets up. One option is TNS's: a jury drawn by lot from workers of other units.
  - **Between units.** Someone whose unit shrinks or closes, or who is dismissed, is credited their usual hours for a search period while they look for another place: hours credited without work (H), as for illness ([gap 9](gaps-decided.md#the-economics)). A starting figure of 8 weeks. Dismissal is not a sentence to hunger. After the period, or for someone who leaves by choice, nothing until they work again, unless they are unable to.
  - **Finding a place.** Each unit posts its vacancies, within its planned labour budget. A person applies; the unit's assembly accepts or declines, as TNS's project workers do ("has convinced those currently working on it of her suitability"). Nobody is assigned.
  - **Those who refuse to work** get no certificates and keep the free services: child care, school, electricity and water at home.

  *Why:* gap 47 gives the council the power to dismiss; this says how it is used and what follows, so that dismissal from one unit is not a sentence to hunger. Castoriadis has the same core, applied to the primary group rather than the whole unit: a group that can't work with someone can have them leave its shop, and "it would then be up to the individual in question to seek entry into one of many other primary groups of workers and to get himself/herself accepted by them" ([7 e](../../Documents/Workers_Councils_and_the_Economics_of_a_Self-Managed_Society.md#e-wage-equality)). He offers no appeal and no support while looking: in Curtis's translation the person is accepted "or else to remain jobless" ([Absolute Wage Equality](../../Documents/On_the_Content_of_Socialism.md#absolute-wage-equality)). → [Workers' democracy](workers-democracy.md#dismissal-where-we-break-with-tns), [Data model](data-model.md#employment)

  **Out of scope for now** (2026-12-09), with gap 58. The decision above stands as the design for when it comes in. *Why:* following the hours through the shoe chain doesn't need people changing jobs. In phase 1 nobody is hired or dismissed during a run: each person keeps the employments the scenario gives them, and a council's decisions are inputs, logged as commands ([Workers' democracy](workers-democracy.md#what-the-simulation-takes-from-this)).
- **50. Greenhouse gases are out of scope, and when they come in they are recorded, not costed.** **Decision:** carbon dioxide, methane, nitrous oxide and the other greenhouse gases are out of scope for now. When they are added, they are bookkeeping, as in the [carbon note](../../research-opus5_5/carbon-and-labour-time.md): each unit records the fuel it burns and the gases it releases, and each batch carries that record forward beside its production time. Neither is ever converted into the other. *Why:* production time counts labour performed. Sewage can be costed because treating it is labour; there is no process that treats the gases released, so there are no hours to charge. Work that takes carbon out of the air (forests, soils, capture) would be labour, and would be costed like any other.

## The data

- **58. Vacancies, applications and council decisions.** [Gap 48](#the-economics) decided that units post vacancies and their assemblies accept or decline applicants, and that a dismissal is voted, recorded and can be appealed. None of these is in the [data model](data-model.md), and the council's other decisions (its working rules, [gap 47](gaps-decided.md#the-economics)) have no record either. **Proposal:**
  - **Vacancy:** unit, role, hours a week, posted, filled or withdrawn.
  - **Application:** person, vacancy, date, accepted or declined.
  - **Decision:** unit, date, kind (`policies`, `admit`, `dismiss`, `appeal`), what was decided, the reason. Kept in the books, so a click on a unit shows its council's record. This makes [workers' democracy](workers-democracy.md) visible, as the hours are.

  → [Data model](data-model.md#employment), [Workers' democracy](workers-democracy.md#what-the-simulation-takes-from-this)

  **Out of scope for now** (2026-12-09), with gap 48, which it would record. The proposal is kept for when it comes in. Until then a council's decisions are inputs to a run, not records in its books.
- **67. The map, and the graphics.** The model had a Location (a grid cell) but no map: its size, what is in each cell, the roads people and lorries follow. Roads aren't costed ([gap 49](gaps-decided.md#the-economics)), but paths, placing buildings and drawing all need them. **Decision** (2026-12-09, 2026-12-10): the map and the graphical layer, 2D or 3D, are out of scope for now. **There is no grid.** A Location is x and y in metres: latitude and longitude are dropped. A building has a location; later it gets dimensions, a width and a length. The grid proposal (a map in cells, each with its ground and what occupies it) is dropped. When the map comes in, it follows the town's plan and the land: ground, water and roads as shapes and lines, not cells, and paths along the roads by a fixed rule so runs repeat. A grid appears only where a town plan lays one out. *Why:* ledpup's answers of 2026-12-09 and 2026-12-10. The headless core (phase 1) follows the hours without drawing them, and a building's x and y are enough for the distances freight and people travel. A grid would build in the gridded city, which socialism has no reason to want: its cities can work with the natural environment, to be beautiful as well as functional. → [Data model](data-model.md#location), [User interface](user-interface.md#the-map)

## Left out within other decisions

Parts of decided gaps are out of scope too. They stay with their gap in [Decided gaps](gaps-decided.md), and are listed here so that everything left out can be found in one place.

- **Luxury goods**, which leave the cycle: the scenario is simple reproduction of the shoe chain ([decisions taken from the brief](README.md#decisions-taken-from-the-brief)).
- **New technology** (moral wear and tear): [gap 11](gaps-decided.md#the-economics).
- **Roads**: public, there from the start, with no unit, no hours and no wear ([gap 49](gaps-decided.md#the-economics)).
- **Commuting and public transport**: people are shown moving, but the journey isn't costed or modelled ([gap 16](gaps-decided.md#the-economics), [gap 49](gaps-decided.md#the-economics)).
- **Repairs**, such as resoling a leather pair, and **which materials should be used**, a discussion for the operational units and beyond ([gap 51](gaps-decided.md#the-economics)).

---

[↑ Plans](README.md) · [Gaps in the brief](gaps-in-the-brief.md) · [Decided gaps](gaps-decided.md)
