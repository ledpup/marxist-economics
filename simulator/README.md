# Simulator

A simulation of production in labour time, after the GIC's *[Fundamental Principles](../Documents/fundamental_principles/README.md)*. It is built in [small steps](../plans/simulator/build-steps.md). So far it does step 1: the shoe factory's yearly books, converted from money to hours.

It needs the [.NET 10 SDK](https://dotnet.microsoft.com/download) or later. From this folder:

| To | Type |
| --- | --- |
| Run it | `dotnet run --project Console` |
| Run another scenario | `dotnet run --project Console -- path/to/scenario.json` |
| Check it against the book's figures | `dotnet test` |

## What is here

| Folder | What it holds |
| --- | --- |
| [scenarios/](scenarios/) | The figures a run starts from. Change a number in [book-factory.json](scenarios/book-factory.json) and run it again |
| [Engine/](Engine/) | The model itself: [hours](Engine/Hours.cs), the [key number](Engine/KeyNumber.cs) and a [unit's books](Engine/UnitBooks.cs). It reads no files and prints nothing |
| [Console/](Console/) | The app: reads the scenario, runs the engine, prints the result. All its text is in [en.json](Console/lang/en.json) |
| [Tests/](Tests/) | The checks |

The plans are in [plans/simulator](../plans/simulator/README.md).
