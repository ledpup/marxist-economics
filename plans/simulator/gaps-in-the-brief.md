[↑ Plans](README.md)

---

# Gaps in the brief

What the [brief](README.md#ledpups-brief) leaves out, gets at odds with the GIC's model, or needs to settle before code is written. Gaps keep their numbers when they move from Open to Decided.

**Open: 1.** Each has a proposal that stands as the default until overruled.
**Decided: 56.** In [Decided gaps](gaps-decided.md), each with the decision and why.
ledpup's answers, which settled them, are in [ledpup's answers on the gaps](gaps-answers.md).

## Open

### The data

- **57. Which recipe minutes are labour.** A function's recipe gives machineMinutes and handMinutes per batch, and a crew of so many people ([data model](data-model.md#function)). It doesn't say whether the minutes are elapsed time or person-minutes. In the engine they are elapsed: a batch takes the machine time plus the hand time divided by the crew's pace, and the work log records the minutes each person actually works ([engine](simulation-engine.md#production)), so the books are not affected. But the [plan policy](planning.md) needs the *standard* labour per unit from the recipe, before anything is made, to build *l* and check it against the books. With a crew of 3 and a 10-minute batch, that is 10 minutes or 30. *Proposal:*
  - **Minutes are elapsed time** for the batch, at standard pace (1), as the engine already uses them.
  - **The whole crew works the whole batch**, machine time included: someone tends the machine while it runs. Standard labour per batch = Σ over the crew lines of people × (machineMinutes + handMinutes).
  - **A crew line can later carry its own minutes**, where one role works only part of a batch (a fitter who only sets up, a tender who watches several machines). Not needed for the shoe chain.
  - **Direct labour *l*** = standard labour per batch ÷ main output per batch. The pooled overheads are added separately ([data model](data-model.md#function)).

  → [Data model](data-model.md#function), [Planning](planning.md)

---

[↑ Plans](README.md)
