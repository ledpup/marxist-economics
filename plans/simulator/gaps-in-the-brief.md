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
  - **A recipe is a set of steps**, in place of machineMinutes, handMinutes and one crew. Each step has an id, a kind (`hand` or `machine`), its minutes at standard pace, its crew (role, people, minimum skill level), for a machine step its machines (type, count), and **after**: the steps it waits for. A step with nothing in after can start as soon as the batch does. Steps that don't wait for each other run **in parallel**, from the start: a sequence is the special case where each step waits for the one before.
  - **An example**, cutting a crate of 20 pairs (the steps and minutes are invented, to show the form):

    | Step | Kind | Minutes | Crew | Machines | After |
    | --- | --- | --- | --- | --- | --- |
    | 1. press-cut uppers | machine | 10 | 1 cutter | 1 press | |
    | 2. cut linings | hand | 8 | 1 cutter | | |
    | 3. skive edges | machine | 6 | 1 cutter | 1 skiving machine | 1 |
    | 4. mark and bundle | hand | 4 | 2 cutters | | 2, 3 |

    Steps 1 and 2 start together. Step 3 follows step 1, and step 4 waits for both lines.
  - **Pace by kind** ([gap 10](gaps-decided.md#the-economics)): a hand step runs at its crew's pace, a machine step at the machine's pace, whoever is on it.
  - **Standard labour per batch** = Σ over the steps of the step's people × its minutes. Running steps in parallel doesn't change it. In the example, 10 + 8 + 6 + 2 × 4 = 32 person-minutes.
  - **Elapsed time per batch** is the longest chain of steps through after: in the example, max(10 + 6, 8) + 4 = 20 minutes at standard pace. It sets how many batches a day the function can make, and so its capacity in the plan. Labour is not the sum of elapsed times, nor elapsed time the sum of labour.
  - **Only a step's crew works it.** A person works one step at a time. Whoever isn't on a step is free for other work: the cutter on step 2 is free from minute 8 to minute 16, and can start step 2 of the next batch. The work log records each person's minutes on the steps they work, so the books match the plan at standard pace.
  - **Batches overlap, as on a line.** A new batch starts when its inputs are in stock and the crew and machines of its starting steps are free, so a function can have several batches in progress, each at a different step. Inputs are taken from stock when the batch starts.
  - **A fixed rule decides who goes where**, so runs repeat ([gap 35](gaps-decided.md#the-simulation)): when steps compete for a person or a machine, the oldest batch goes first, then the lower step id; of the free people with the role and skill, the one with the lowest id is chosen.
  - **Waiting goes to pooled time.** Time a freed person can only wait is worked time, credited like any other, and goes to the unit's pooled time with setting-up and support work ([Accounting](accounting.md#the-production-time-of-a-batch)). So do breaks: the whole working day is worked time, lunch included ([gap 44](gaps-decided.md#the-economics)). The standard therefore carries no allowances, as work study's would ([Work study](work-study.md#allowances)).
  - **Cases this covers without extra fields:** a machine left running unattended (a drum left turning, a kiln overnight) is a machine step with no crew; a fitter who only sets up is a short hand step of their own; a step can run several machines.
  - **Machine wear** = the minutes of the machine steps × their machines, ÷ each machine type's lifeHours.
  - **Not covered yet: one person minding several machines at once.** A person works one step at a time, so a minder can't be on two machine steps together. That needs a share of a person's attention per step; it can come later ([Work study](work-study.md#several-machines-for-one-person-and-machine-interference)).
  - **Direct labour *l*** = standard labour per batch ÷ main output per batch. The pooled overheads are added separately ([data model](data-model.md#function)).

  → [Data model](data-model.md#function), [Simulation engine](simulation-engine.md#production), [Planning](planning.md), [Work study](work-study.md)

---

[↑ Plans](README.md)
