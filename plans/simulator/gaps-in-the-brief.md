[↑ Plans](README.md)

---

# Gaps in the brief

What the [brief](README.md#ledpups-brief) leaves out, gets at odds with the GIC's model, or needs to settle before code is written. Gaps keep their numbers when they move from Open to Decided or to Out of scope.

**Open: 4** (70–73, from a review of the [data model](data-model.md), 2026-12-07). Each has a proposal that stands as the default until overruled.
**Decided: 63.** In [Decided gaps](gaps-decided.md), each with the decision and why.
**Out of scope: 6.** In [Out of scope](out-of-scope.md): what the simulation leaves out for now, with what was decided or proposed, for when it comes in.
ledpup's answers, which settled them, are in [ledpup's answers on the gaps](gaps-answers.md).

## Open

What a city-building simulation needs in order to make the economy visible (a history for the inspector), and places where the data model repeats one idea under several names.

### The data

- **70. Fields that can be derived.** **Proposal:** drop `Branch.products` (it repeats `Product.branch`), and the `productive` and `public` values of `Role.kind` (they follow from the unit of the employment; keep `care` and `study`, which policies need). Mark running totals (`hoursUsed`, `unitsMade`, account balances) as caches that can be rebuilt from the books, so the books stay the one source of truth.

  → [Data model](data-model.md#principles)
- **71. What a scenario gives, and what a run derives.** The model mixes what a scenario author writes (recipes, units, people, policies) with state the engine sets as it runs (`status`, `position`, `hoursUsed`, a run's steps). **Proposal:** mark each field `scenario` or `run`. The scenario file's schema is the first set only; a saved run holds both, with the books.

  → [Data model](data-model.md#scenario-and-rules)

### The simulation

- **72. A history for the inspector.** The books answer "how many hours"; nothing answers "what just happened here". **Proposal:** each building, vehicle and person keeps a short log of its recent events (the last 50, say), from the engine's event stream: "10:02 took 2 m² of lining", "10:14 sewing machine 3 broke", "10:40 Ana Ruiz started closing". Not saved with the run and not part of the books; it is for the selection panel only.

  → [User interface](user-interface.md#selection), [Simulation engine](simulation-engine.md#shape)
- **73. What to build first.** Phase 1 starts from the data model, but the shoe scenario's recipes are still *to fill in* ([Shoe scenario](shoe-scenario.md#recipes)), and without them nothing can run or be tested. **Proposal:** the first milestone is the recipes filled in, then a thin slice in code: gate → tannery → shoe factory → store → one household, with work logs, transfers, wear, weekly certificates and the [invariants](accounting.md#invariants) checked. Writing the scenario schema as types will settle much of the model faster than more prose. The data model then describes that schema.

  → [README](README.md#phases), [Testing](testing.md)

---

[↑ Plans](README.md)
