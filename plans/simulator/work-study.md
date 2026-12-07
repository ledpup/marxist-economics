[↑ Plans](README.md)

---

# Work study

How the simulation's recipes compare with work study, the standard method in industry for finding how long work should take. [Gap 57](gaps-in-the-brief.md#the-data) proposes recipes made of steps. Work study breaks a job down in much the same way, so this plan sets out what the simulation takes from it, what it leaves out, and why.

## What work study is

Work study is the older "time and motion study" under the name the International Labour Office uses in its handbook, *[Introduction to Work Study](https://www.ilo.org/media/342646/download)*. It has two parts:

- **Method study** looks for a better way to do a job.
- **Work measurement** finds how long a job should take done that way, as a **standard time**.

Work measurement sets a standard time in five stages:

1. **Break the job into elements.** The main division is between **manual** elements, which go at the worker's pace, and **machine-controlled** elements, which go at the machine's pace whoever is minding it.
2. **Time each element** over many cycles, by stopwatch, work sampling or tables of standard times for basic motions.
3. **Rate the worker** against a standard pace, and adjust the observed time by the rating. Otherwise a fast worker would set too short a standard. The result is the **normal time**.
4. **Add allowances** to the normal time: for personal needs, fatigue and delay, for contingencies, and in machine work for **unoccupied time**, when the worker can only wait while the machine runs. The result is the **standard time**.
5. **Chart workers against machines.** A worker–machine chart puts the worker and each machine side by side on one time scale. It shows the worker idle while the machine runs, the machine idle while the worker loads it, and **machine interference**, when a machine stands waiting because its worker is busy at another. The chart is used to rearrange the work so that the two overlap, and to decide how many machines one person can mind.

## What the simulation covers

| Work study | In the simulation | |
| --- | --- | --- |
| Elements | **Steps** of a recipe | Covered |
| Manual and machine-controlled elements | A step's kind: `hand` or `machine` | Covered |
| Normal time at standard pace | A step's minutes, at standard pace (1) | Covered |
| Rating | Each person's [pace](data-model.md#skill) | Covered, the other way round |
| Worker idle while the machine runs | The unit's pooled time | Covered |
| Allowances | None | Not needed |
| Work that overlaps the machine run | None | Left for later |
| One person minding several machines, machine interference | None | Left for later |
| Timing work | None | Not needed |
| Method study | None | Out of scope |

### Steps and their kind

A recipe is a list of steps, done in order. Each step has a kind, its minutes at standard pace, its crew (role, people, minimum skill level) and, for a machine step, its machines. Cutting, for example, could be *lay out and mark* (a hand step of 5 minutes for 3 cutters) followed by *press-cut* (a machine step of 10 minutes for 1 cutter on 1 press).

The kind decides whose pace counts, as [gap 10](gaps-decided.md#the-economics) has it: a fast crew shortens hand work but never the machine's run. This is work study's division between manual and machine-controlled elements.

The labour the recipe implies is the **standard labour per batch**: the sum over the steps of each step's people × its minutes. In the example that is 3 × 5 + 1 × 10 = 25 person-minutes. Divided by the main output of the batch, it gives the direct labour *l* the [plan](planning.md) needs before anything is made.

### Pace in place of rating

Work study and the simulation run the same relation in opposite directions. Work study watches a real worker and works back to the time an average worker would take. The simulation starts from the time an average worker takes, which is the recipe, and works forward to the time a given crew does take, by each person's pace.

The simulation never needs to measure anyone. Its recipes are given in the scenario data, and each person's pace is drawn from the seed ([gap 35](gaps-decided.md#the-simulation)). Stage 2, timing the work, therefore has nothing to do.

### Waiting goes to pooled time

When a machine step runs, only its crew works it, and the rest of the batch's crew is free. They take up a step of another batch if there is one, and otherwise wait. Work study covers this waiting with its allowance for unoccupied time, added to the job's standard. In the simulation the minutes are worked time like any other: each person is credited for them, and they go to the unit's **pooled time**, beside setting-up and the hours of the support workers ([Accounting](accounting.md#the-production-time-of-a-batch)). Pooled time is spread over the period's output.

So direct labour on a batch is exactly the labour of its steps, and the plan's standard agrees with the books at standard pace. Waiting shows up as a cost of the unit, where a better arrangement of the work could reduce it.

## What the simulation leaves out, and why

### Allowances

Work study adds allowances because the working day contains more than the work measured: breaks, a meal, fatigue, delays. Under capitalism a standard time sets a piece rate or a target, so the allowances decide what a worker must produce for their pay, and they are bargained over.

The simulation needs none. The whole working day is worked time, lunch and breaks included: a full-time week is four days of 8 hours ([gap 44](gaps-decided.md#the-economics)), and none of it is unpaid. Every minute a person is at work is in the work log. What isn't on a batch, waiting and breaks among it, goes to pooled time. The books therefore hold the real figure for what allowances estimate, so there is nothing to estimate.

Nor does a standard time set anyone's pay. Certificates are one for each hour worked, whatever the pace ([gap 10](gaps-decided.md#the-economics)). The standard time is used only by the plan, to say in advance how much labour a product will take. The GIC's production time is always the hours actually worked, from the books.

### Work that overlaps the machine run

Steps follow one another, so the simulation can't show a worker doing hand work while the machine runs, such as marking the next hide during the press cycle. This overlap is the main thing worker–machine charts are used to find. Modelling it needs steps that run at the same time, and a rule for which batch the overlapping work belongs to. The shoe chain can do without it, so it is left for later. Until then, time a crew could have spent on overlapping work appears as waiting in pooled time.

### Several machines for one person, and machine interference

A machine step has its own crew and machines, so one person can't mind two machines on different steps, and no machine waits because its minder is busy at another. Work study treats this as the question of how many machines to assign to one worker, a balance of worker idle time against machine idle time. The [planning](planning.md) comparison already records idle crew and machine hours, so the effect would be visible if it were modelled. It is left for later, with overlapping work, because it needs the same steps running at the same time.

### Method study

Method study changes how a job is done, so in the simulation it would mean changing a recipe during a run. New technology is out of scope ([decisions from the brief](README.md#decisions-taken-from-the-brief)), and recipes are fixed for a run. A workers' council improving its own methods is a natural later extension. When it comes, the plan's standards would change with the recipe, and the books would show the gain as fewer hours per unit.

## Sources

- International Labour Office, *[Introduction to Work Study](https://www.ilo.org/media/342646/download)*: method study and work measurement.
- [Work measurement](https://en.wikipedia.com/wiki/Work_measurement) (Wikipedia): standard time and the allowances, including unoccupied time and interference in machine work.
- [Worker–machine activity chart](https://en.wikipedia.org/wiki/Worker%E2%80%93machine_activity_chart) (Wikipedia), [lecture notes on activity charts](https://staff.emu.edu.tr/orhankorhan/Documents/courses/ieng301-mane301/Lecture-Notes/spring2019-2020/CH8.pdf) (Eastern Mediterranean University) and [worker–machine charts and synchronous servicing](https://open-exam-prep.com/study-guides/pe-industrial/methods-engineering-work-measurement/worker-machine-charts): worker and machine idle time, and machine interference.
- [Lecture notes on work measurement](https://faculty.ksu.edu.sa/sites/default/files/5-a_intro_to_work_measurement_-p2_ams_mar20_17.pdf) (King Saud University): separate allowances for the worker's and the machine's part of a job.

---

[↑ Plans](README.md)
