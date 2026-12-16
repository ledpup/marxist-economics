# Simulator

A simulation of production in labour time, after the GIC's *[Fundamental Principles](../Documents/fundamental_principles/README.md)*. It is built in [small steps](../plans/simulator/build-steps.md). So far it does steps 1 and 2: the shoe factory's yearly books, converted from money to hours; and one crate of 20 pairs on paper, read from the recipes for cutting, closing, lasting and finishing (its materials, the minutes of work at each step, and the longest chain of steps).

Each run also writes its reports as Markdown, in a new folder under `runs/` in the folder it is run from: a `README.md` naming the scenario and the build, and `crate.md`. Run folders aren't committed.

It needs the [.NET 10 SDK](https://dotnet.microsoft.com/download) or later. From this folder:

| To | Type |
| --- | --- |
| Run it | `dotnet run --project Console` |
| Run another scenario | `dotnet run --project Console -- path/to/scenario.json` |
| Check it against the book's figures | `dotnet test` |

## What is here

| Folder | What it holds |
| --- | --- |
| [scenarios/](scenarios/) | The figures a run starts from. Change a number in [book-factory.json](scenarios/book-factory.json) and run it again. Products, roles, functions and steps are named by ids (`prod.upper-leather`, `fn.cutting`), which are also their keys in the language file; a step's name is its function's id and its number (`fn.cutting.1`) |
| [Engine/](Engine/) | The model itself: [hours](Engine/Hours.cs), the [key number](Engine/KeyNumber.cs), a [unit's books](Engine/UnitBooks.cs), and the [recipes](Engine/Function.cs) with the [catalogue](Engine/Definitions.cs) they draw on. It reads no files and prints nothing |
| [Console/](Console/) | The app: reads the scenario, runs the engine, prints the result and writes the reports. A [page](Console/Page.cs) is laid out once and written both to the screen and as Markdown. All its text is in [en.json](Console/lang/en.json) |
| [Tests/](Tests/) | The checks |

The plans are in [plans/simulator](../plans/simulator/README.md).
