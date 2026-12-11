[↑ Plans](README.md)

---

# Gaps in the brief

What the [brief](README.md#ledpups-brief) leaves out, gets at odds with the GIC's model, or needs to settle before code is written. Gaps keep their numbers when they move from Open to Decided or to Out of scope.

**Open: 1** (73, from a review of the [data model](data-model.md), 2026-12-07). It has a proposal that stands as the default until overruled.
**Decided: 67.** In [Decided gaps](gaps-decided.md), each with the decision and why.
**Out of scope: 6.** In [Out of scope](out-of-scope.md): what the simulation leaves out for now, with what was decided or proposed, for when it comes in.
ledpup's answers, which settled them, are in [ledpup's answers on the gaps](gaps-answers.md).

## Open

Where to start building.

### The simulation

- **73. What to build first.** Phase 1 starts from the data model, but the shoe scenario's recipes are still *to fill in* ([Shoe scenario](shoe-scenario.md#recipes)), and without them nothing can run or be tested. **Proposal:** the first milestone is the recipes filled in, then a thin slice in code, run from the console app ([Phases](README.md#phases), step 1a): gate → tannery → shoe factory → store, with work logs, transfers, wear and the [invariants](accounting.md#invariants) checked. Households and weekly certificates follow in step 1c. Writing the scenario schema as types will settle much of the model faster than more prose. The data model then describes that schema.

  → [README](README.md#phases), [Testing](testing.md)

---

[↑ Plans](README.md)
