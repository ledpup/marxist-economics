# Working on the simulator

- Build one step of [plans/simulator/build-steps.md](../plans/simulator/build-steps.md) at a time, then stop so ledpup can look at it. Don't add code for a later step.
- Versions: .NET 10 (`net10.0`), Spectre.Console 0.57, xUnit 2.9.
- The engine does no input or output: no console, files, clock or network. It follows the rules on [numbers](../plans/simulator/accounting.md#numbers) and [repeatable runs](../plans/simulator/simulation-engine.md#random-numbers-and-determinism).
- Text on screen comes from `Console/lang/en.json`, never from code or scenario files.
- When a step is done, run `dotnet test`, mark it done in the build steps, and update [README.md](README.md).
