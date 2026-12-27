[↑ Plans](README.md)

---

# Build steps

The code, in small steps ([gap 73](gaps-decided.md#the-simulation)). Each step adds one thing, ends with something to run and read, and has one answer known beforehand to check it by. The next step doesn't start until ledpup has looked at the last one. How to run the code is in [simulator/README.md](../../simulator/README.md).

These steps make up phase 1a of the [phases](README.md#phases). Phase 1b is broken down when 1a is finished.

**Done: 1 to 6. Next: 7.**

| Step | What you see when you run it | The answer it must give |
| --- | --- | --- |
| **1. The yearly books.** *Done 2026-12-14* | The book's shoe factory: its money books converted to hours by the [key number](key-number.md), then added up | 1,250 + 61,250 + 62,500 = 125,000 hours; 3.125 a pair |
| **2. One crate on paper.** *Done 2026-12-16* The [recipes](shoe-chain-recipes.md#shoe-factory) for cutting, closing, lasting and finishing go into the scenario file. Nothing moves yet | What a crate of 20 pairs takes: materials, minutes of work at each step, and the longest chain of steps. Also written as the first Markdown report | 180 + 600 + 300 + 120 = 1,200 minutes of work, 60 a pair. Longest chains: 120, 390, 275 and 120 minutes |
| **3. One crate through cutting.** *Done 2026-12-17* The clock starts, with two shoemakers | A log, line by line: who starts and finishes which step, and when. The crate's hours rise as they work | Starts Monday 08:00, finishes 10:00, with 3 hours of work in it |
| **4. One crate through the whole factory.** *Done 2026-12-17* The shift ends at 16:00 and work in progress waits for the morning | The same log, over two days | Finishes Tuesday 15:05, with 20 hours of work in it |
| **5a. Many crates at once.** *Done 2026-12-21* The factory's [36 shoemakers](shoe-chain.md#support-work), all at work every weekday, and 8 crates started each morning. Nobody has a day off yet, and machines are not yet a limit: a step waits only for people | One line a day over a week: people at work, crates started, finished and in progress, and the hours on crates. The log of step 4, now with many crates in it | 8 crates finish a day once the line is full, each with 20 hours of work in it: 160 hours on crates a day |
| **5b. A week at the factory.** *Done 2026-12-21* Everyone else who works there, each person's weekday off, and the [machines](shoe-chain.md#the-shoe-factorys-machines), so a step can wait for a free machine as well as for people | The same line a day, now saying what held up the crates that didn't finish. Hours on crates, and hours pooled (waiting, breaks, cleaning, support work) | Still 8 crates a day once the line is full. Hours on crates + hours pooled = hours worked |
| **6. A year at the factory.** *Done 2026-12-26* Materials, wear on machines, and paid leave. Everything the factory doesn't make comes in through the gate. The run starts on Monday 14 December 2026, so the line is full when the year's books open on 4 January 2027, after the Christmas closure, and is full again when they close ([figures](shoe-chain.md#the-shoe-factorys-wear-and-what-comes-through-the-gate), [leave](shoe-chain.md#people-and-the-day)) | The factory's books for the year, month by month, beside step 1's | 40,000 pairs. f and c as in step 1; l as near 62,500 as whole people allow |
| **7. The tannery.** Drums that run overnight, and the by-product method for the split | One batch of 20 hides, followed through the week | Loaded Monday 08:00, it is wet blue on Friday at 09:00. All its hours are in the upper leather, none in the split |
| **8. The components works.** Soles, thread and laces | One batch of each | Minutes of work: soles 120 + 40, thread 330, laces 455 |
| **9. Goods move between units.** Stock, orders, lorries and the store | A hide followed to a pair of shoes in the store, with a direct transfer at each handover | Every transfer has the same hours on both sides. No hours are lost or made on the way |
| **10. A year of the whole chain** | Every unit's books, and a pair's hours traced back through the chain | The [book check](shoe-chain.md#two-versions): 125,000 hours for 40,000 pairs. All the [invariants](accounting.md#invariants) hold, and two runs give the same books |

**What isn't built yet comes through the gate**, at the hours the [shoe chain](shoe-chain.md#figures) gives it. So the leather comes through the gate until step 7, and the soles until step 8. Electricity and water do until phase 1c.

A step that turns out too big to check by reading its output is split in two.

---

[↑ Plans](README.md)
