[↑ Plans](README.md)

---

# Gaps in the brief

What the [brief](README.md#ledpups-brief) leaves out, gets at odds with the GIC's model, or needs to settle before code is written. Gaps keep their numbers when they move from Open to Decided.

**Open: 1.** Each has a proposal that stands as the default until overruled.
**Decided: 56.** In [Decided gaps](gaps-decided.md), each with the decision and why.
ledpup's answers, which settled them, are in [ledpup's answers on the gaps](gaps-answers.md).

## Open

### The data

- **57. Which recipe minutes are labour.** A function's recipe gives machineMinutes and handMinutes per batch, and a crew of so many people ([data model](data-model.md#function)). It doesn't say whether the minutes are elapsed time or person-minutes, or who works while the machine runs. The [plan policy](planning.md) needs the *standard* labour per unit (the labour the recipe implies at standard pace, 1, before anything is made) to build *l* and check it against the books. With a crew of 3, 10 machine minutes and 5 hand minutes, that could be 45 person-minutes if the whole crew stays for the machine run, or 25 if one person tends it. Nobody needs three people to watch a machine run. *Proposal:*
  - **Minutes are elapsed time** for the batch, at standard pace, as the engine already uses them.
  - **Each crew line gets a `tenders` field**: how many of its people stay with the machine while it runs (0 up to its people). Only tenders work the machine time. A machine that runs unattended (a drum left turning, a kiln overnight) has none across the crew. If no line sets it, a function with machines gets 1 tender on its first crew line.
  - **Standard labour per batch** = Σ over the crew lines of (people × handMinutes + tenders × machineMinutes).
  - **The engine frees the rest of the crew during machine time**, so they can do other work, such as the hand work of the next batch. Otherwise the work log would credit them for the whole batch and the books would not match the plan. The work log records hand time at each person's pace and machine time in full for tenders.
  - **One person tending several machines**, and a role that works only part of the hand time (a fitter who only sets up), can come later. Not needed for the shoe chain.
  - **Direct labour *l*** = standard labour per batch ÷ main output per batch. The pooled overheads are added separately ([data model](data-model.md#function)).

  → [Data model](data-model.md#function), [Simulation engine](simulation-engine.md#production), [Planning](planning.md)

---

[↑ Plans](README.md)
