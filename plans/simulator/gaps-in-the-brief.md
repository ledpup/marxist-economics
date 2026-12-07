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
  - **A recipe is a list of steps**, done in order, in place of machineMinutes, handMinutes and one crew. Each step has a kind (`hand` or `machine`), its minutes at standard pace, its crew (role, people, minimum skill level) and, for a machine step, its machines (type, count). For example, cutting: *lay out and mark*, hand, 5 minutes, 3 cutters; then *press-cut*, machine, 10 minutes, 1 cutter on 1 press.
  - **Pace by kind** ([gap 10](gaps-decided.md#the-economics)): a hand step runs at its crew's pace, a machine step at the machine's pace, whoever is on it.
  - **Standard labour per batch** = Σ over the steps of the step's people × its minutes. In the example, 3 × 5 + 1 × 10 = 25 person-minutes.
  - **Only a step's crew works it.** Whoever isn't on the current step is free for other work, such as a step of the next batch. The work log records each person's minutes on the steps they work, so the books match the plan at standard pace.
  - **Waiting goes to pooled time.** Time a freed person can only wait is worked time, credited like any other, and goes to the unit's pooled time with setting-up and support work ([Accounting](accounting.md#the-production-time-of-a-batch)). So do breaks: the whole working day is worked time, lunch included ([gap 44](gaps-decided.md#the-economics)). The standard therefore carries no allowances, as work study's would ([Work study](work-study.md#allowances)).
  - **Cases this covers without extra fields:** a machine left running unattended (a drum left turning, a kiln overnight) is a machine step with no crew; a fitter who only sets up is a short hand step of their own; a step can run several machines.
  - **Machine wear** = the minutes of the machine steps × their machines, ÷ each machine type's lifeHours.
  - **Not covered: work that overlaps**, such as hand work while the machine runs. That would need parallel steps; it can come later if a function needs it. Not needed for the shoe chain.
  - **Direct labour *l*** = standard labour per batch ÷ main output per batch. The pooled overheads are added separately ([data model](data-model.md#function)).

  → [Data model](data-model.md#function), [Simulation engine](simulation-engine.md#production), [Planning](planning.md), [Work study](work-study.md)

---

[↑ Plans](README.md)
