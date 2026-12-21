# Simulator

A simulation of production in labour time, after the GIC's *[Fundamental Principles](../Documents/fundamental_principles/README.md)*. It is built in [small steps](../plans/simulator/build-steps.md). So far it does steps 1 to 5b: the shoe factory's yearly books, converted from money to hours; one crate of 20 pairs on paper, read from the recipes for cutting, closing, lasting and finishing (its materials, the minutes of work at each step, and the longest chain of steps); and a week at the factory, Monday 08:00 to Friday 16:00, minute by minute, with the 43 people who work there, its machines, and 8 crates started at cutting each morning. Each crate passes from function to function, and the log says who starts and finishes each step and the hours of work building up on the crate. A step waits for a free machine as well as for people, and goes to whoever free has spent the least of their time on crates, so the work is shared evenly. Everyone has a weekday off, and stops for breaks and to clean. The shift ends at 16:00, and work in progress waits for the morning, when someone else takes it up if it is a person's day off. Every minute at work is on a crate or pooled (waiting, breaks, cleaning, support work).

Each run also writes its reports as Markdown, in a new folder under `runs/` in the folder it is run from: a `README.md` naming the scenario and the build, `crate.md` (the crate on paper), `week.md` (the week, one line a day: the crates and what held them up, and the hours; then the hours by role, and the use of the machines) and `log.md` (every event of the week, and the work log summed by person). Run folders aren't committed.

It needs the [.NET 10 SDK](https://dotnet.microsoft.com/download) or later. From this folder:

| To | Type |
| --- | --- |
| Run it | `dotnet run --project Console` |
| Run another scenario | `dotnet run --project Console -- path/to/scenario.json` |
| Check it against the book's figures | `dotnet test` |

## What is here

| Folder | What it holds |
| --- | --- |
| [scenarios/](scenarios/) | The figures a run starts from. Change a number in [book-factory.json](scenarios/book-factory.json) and run it again. The scenario also gives the start date, the working day with its breaks and cleaning, the people, each with an id, a role, a day off (left out for someone who works all five days) and (for a part-timer) hours of their own, how many there are of each machine, and the production order: how many crates to start each day, and at which function. Products, roles, functions and steps are named by ids (`prod.upper-leather`, `fn.cutting`), which are also their keys in the language file; a step's name is its function's id and its number (`fn.cutting.1`) |
| [Engine/](Engine/) | The model itself: [hours](Engine/Hours.cs), the [key number](Engine/KeyNumber.cs), a [unit's books](Engine/UnitBooks.cs), the [recipes](Engine/Function.cs) with the [catalogue](Engine/Definitions.cs) they draw on, the [clock and people](Engine/World.cs), and the [simulation](Engine/Simulation.cs) that runs a crate's steps a minute at a time, in the shift, passes it from function to function, starts the production order's crates each morning, shares out the machines, and keeps the work log. It reads no files and prints nothing |
| [Console/](Console/) | The app: reads the scenario, runs the engine, prints the result and writes the reports. A [page](Console/Page.cs) is laid out once and written both to the screen and as Markdown. All its text is in [en.json](Console/lang/en.json) |
| [Tests/](Tests/) | The checks |

The plans are in [plans/simulator](../plans/simulator/README.md).
