[↑ Plans](README.md)

---

# Technology

The engine and the console app come first ([Phases](README.md#phases), revised 2026-12-10), and a graphical view later, if at all. **The engine and the console app are in C#** (decided 2026-12-10). The web stack below was chosen when the map came first; it is kept for phase 6, to be chosen again then.

## The language for the engine and console app

**Decision** (2026-12-10): **C#**, on .NET 10 (LTS). The engine has to keep integer books exactly, run about 10,000 people through a year of one-minute ticks in reasonable time, be read and checked by ledpup, and drive a console app with a coloured log and Markdown reports. Whether it can later run in a browser matters less now that the graphics may never come.

| Language | For | Against |
| --- | --- | --- |
| **C# (.NET 10, LTS)** | ledpup's main language. Real integer types (`long` seconds, `checked` arithmetic that fails on overflow) suit books that must balance exactly. Fast: structs and arrays for 10,000 people. Spectre.Console gives a coloured log and tables, and honours `NO_COLOR`. xUnit for tests. The same engine library can later run in the browser through Blazor WebAssembly (option B below) | A web view later means two languages (C# engine, JavaScript map) and a few MB of runtime to download |
| **TypeScript (Node)** | One language with a later web map. Node runs TypeScript directly by stripping types; `util.styleText` colours the log with nothing to install | Every number is a float: integer seconds are exact up to 2<sup>53</sup>, but a stray division silently gives a fraction, so every one needs `Math.trunc` and a test. Slower than C# for the engine |
| **Rust** | Fastest, deterministic, compiles to WebAssembly well | A new language for ledpup; slow to write and to change while the model is still moving |
| **Python** | Quick to write and read | Too slow for 10,000 people at one-minute ticks without rewriting the core in something else |

*Why:* with the graphics last, TypeScript's main advantage, one language for engine and map, counts for little, and C#'s integers and ledpup's knowledge of it count for a lot. If a web view comes, option B below keeps the C# engine.

## The console app

- A .NET solution in a `simulator/` folder at the root of this repository, with three projects:
  - **Engine**: a class library with no input or output of its own: no console, files, clock or network. Everything it needs comes in through the scenario and commands, and everything it gives goes out as state, books and events. This is what keeps it testable, repeatable and able to run in a browser later.
  - **Console**: the command-line app. It reads the scenario, runs the engine, writes the coloured log with Spectre.Console and the Markdown reports.
  - **Tests**: xUnit, for the checks in [Testing](testing.md).
- **Scenario files** are JSON, read into C# records with `System.Text.Json`. The records are the scenario schema ([gap 73](gaps-decided.md#the-simulation)), and grow with the [build steps](build-steps.md).
- **Integers:** hours as `long` seconds, with overflow checking turned on for the engine (`CheckForOverflowUnderflow`), so an overflow stops the run instead of wrapping ([Accounting](accounting.md#numbers)).
- Pin versions in the app's `AGENTS.md` (.NET 10, Spectre.Console, xUnit), so that code written for it matches what is installed.
- Options, the coloured log and the Markdown reports are in [User interface](user-interface.md#the-console).
- Text comes from the same translation files as any later view ([Internationalisation](internationalisation.md)), so the log and reports can be in Spanish.

## A later web view

The rest of this plan is for phase 6, written when the web map came first. It is kept for when a graphical view is decided on.

### What any choice must allow

- The [simulation engine](simulation-engine.md) runs **apart from the drawing**: the C# engine compiled to WebAssembly in the browser, and on its own for the console app, tests and batch runs.
- The map draws thousands of sprites at 60 frames a second with zoom, pan and picking (knowing what was clicked).
- Panels, forms and tables (books, selection, settings) are ordinary web UI, where an SPA framework is better than a game engine.
- Text comes from translation files ([Internationalisation](internationalisation.md)).
- It can be hosted as a static site.

### Options

| Option | Simulation | Map | Panels | For | Against |
| --- | --- | --- | --- | --- | --- |
| **A. TypeScript + PixiJS** | TypeScript in a Web Worker | PixiJS (WebGL/WebGPU 2D), with a viewport plug-in for zoom and pan | Vue or React | Fastest 2D drawing on the web for the effort; one language throughout; small download; huge ecosystem | Sim speed limited by JavaScript, though fine to tens of thousands of agents with typed arrays |
| **B. C# core + PixiJS** | C# library, compiled to WebAssembly (Blazor WebAssembly) | PixiJS via JavaScript interop | Blazor | ledpup's main language; the core also runs in .NET for tests and server batch runs | Two languages; each frame's positions must cross the interop boundary (batch them into one array); several MB of .NET runtime to download |
| **C. Blazor + canvas only** | C# | HTML canvas via interop, or SkiaSharp for Blazor | Blazor | All C# | Drawing through interop is slow past a few thousand objects; zoom and picking written by hand |
| **D. Godot** | GDScript or C# | Godot 2D | Godot UI | A real engine: camera, input, tile maps, animation | Panels and tables are clumsier than web UI. For much of Godot 4's life, C# projects could not be exported to the web; check the current state before choosing C# here |
| **E. Bevy (Rust)** | Rust, ECS | Bevy 2D, WebGL2/WebGPU | Bevy UI or an HTML overlay | ECS suits many agents; Rust in WebAssembly is fast and deterministic | A new language; UI panels are hard; long compile times |
| **F. Unity WebGL** | C# | Unity 2D | Unity UI | C#; mature engine | Large download and slow start in the browser; poor on mobile; licensing; overkill for 2D |
| **G. deck.gl** | Any, in a worker | deck.gl layers (WebGL) | Vue or React | Built for drawing and picking millions of points and lines on a zoomable map; strong if the town becomes a region | A data-visualisation library, not a game one: animation and sprites take more work |

### Decision

*Superseded* (2026-12-10): the engine is now C#, so a web view would start from **option B**, the C# engine compiled to WebAssembly with a PixiJS map. Check then how far .NET's WebAssembly threading has come, to run the engine off the page's main thread. The decision taken when the map came first follows, for its reasoning on PixiJS, React and translations.

**Option A**: TypeScript, Vite, PixiJS for the map, the engine in a Web Worker, React for panels, FormatJS (`react-intl`) for translations, Vitest for tests.

- It gets a clickable, zoomable map with moving crates on screen soonest, which is what tests the idea.
- It handles the target scale, about 10,000 people, every one an agent ([gap 36](gaps-decided.md#the-simulation)): TypeScript holds that many in typed arrays, and PixiJS draws that many sprites at 60 frames a second.
- The engine is plain TypeScript with no browser dependencies, behind a message interface. If it later needs more speed, it can be ported to Rust or C# compiled to WebAssembly without touching the map or the panels. The fixed random algorithm and integer books ([Simulation engine](simulation-engine.md#random-numbers-and-determinism)) make two ports checkable against each other: same seed, same books.
- **React** rather than Vue because LLMs write it most reliably: the most training data, and hooks have been stable since 2019. The map stays in plain PixiJS, not `@pixi/react`; React draws only the panels.
- **FormatJS** rather than i18next because ICU MessageFormat is its native syntax ([Internationalisation](internationalisation.md#rules)). i18next needs a plug-in for ICU, and its own `{{count}}` and `_one`/`_other` syntax would creep in. FormatJS formats numbers and dates with the browser's `Intl`, and its core (`@formatjs/intl`) also works outside React, for any text the PixiJS map needs.
- Pin versions in the app's `AGENTS.md` (React 19, PixiJS 8, and so on). PixiJS 8 changed its API (async `Application.init()`, a new Graphics API), and LLMs often write version 7 code.
- **Option B** would be the choice if a C# core mattered more than a single language. It would keep the same split: core in C#, map in PixiJS.
- **Option G** is worth revisiting if the map grows to a region with hundreds of thousands of people.

### Notes

- **Code:** the app lives in this repository, in a `simulator/` folder at the root.
- **Hosting:** GitHub Pages, at `ledpup.github.io/marxist-economics/`. A GitHub Actions workflow builds the app with Vite and publishes it on each push to `main`. Vite's `base` is set to `/marxist-economics/`, and the Pages source to "GitHub Actions".
- Sharing memory between the worker and the map (SharedArrayBuffer) needs the page to be served with cross-origin isolation headers. GitHub Pages does not let you set headers. Until it is needed, the worker posts a snapshot each frame. When it is needed, either a service worker adds the headers (`coi-serviceworker`), or the site moves to a host that sets them (Cloudflare Pages, Netlify).

---

[↑ Plans](README.md)
