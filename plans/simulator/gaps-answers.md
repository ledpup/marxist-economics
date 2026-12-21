[↑ Plans](README.md) · [Gaps in the brief](gaps-in-the-brief.md)

---

# ledpup's answers on the gaps

The answers as ledpup gave them, grouped by topic. A short note before each says what ledpup was answering; one after says what came of it, so a change of mind can be followed. The gaps themselves are in [Gaps in the brief](gaps-in-the-brief.md) (open), [Decided gaps](gaps-decided.md) and [Out of scope](out-of-scope.md).

## 2026-11-09: the first list of gaps

*Context:* answers by gap number to the first list of gaps and proposals. "Debate" is which reading of the 2026 German debate on paying for care work to follow.

> 1. The proposal is correct
> 2. My mistake. Use GIC
> 3. My mistake.
> 4. Good idea, use proposal
> 6. Yes, use the proposal
> 8. Home carer is paid as per the debate. Students... I'm not sure. Let's just say paid from 12 years old for now.
> 10. Correct, never change the pay. "A slower worker raises the unit's production time": that's correct. We want to see that in operation. It's a fact of life that some people are significantly faster than others... but very few are faster than a machine.
> 11. Buildings need hours too. Yes, new tech is out of scope.
>
> Debate: as per your interpretation of what was correct.

## 2026-11-10: gender and housing (gaps 31 and 43)

> Gender options: remove gender. It plays no part in this. Everyone's gender can be "not disclosed".
>
> 43. Housing: out of scope for now. We'll use existing housing for now.

## 2026-11-10: child carers (gap 8)

*Context:* gap 8 had decided that home carers are paid through a home care unit, with the carers working in their own homes.

> 8. Home carers: rename to child carers. Some child care can occur solely at a child care centre while parents work. Some carers may work part-time in industry, and the child goes to a care centre during those times. Some carers, likely very few, will do private care only. School, a form of child care in some ways, starts at 6.
>
> None of this is gendered. A man can do child care work. A trans woman can do it. Teachers could be male or female. We simply do not care. All that is required is that it is addressed correctly.

*Outcome:* a child care unit runs a child care centre and records carers' hours, at the centre or at home. School starts at 6.

> What is a typical minimum age for starting at a child care centre? Considering a rule: no full-time care under the age of 1 or something. The primary carer will be on "paid" leave until then. They still have the option of some part-time care, paid by the community, so they don't go insane. But there will be other full-time infant carers on leave.

*Context for the next answer:* Claude read "paid leave" as a payment from the social fund to someone not working, like the provision for those unable to work (gap 9), and asked how much it should pay.

> I meant "leave" from their workplace. They are full-time workers for the child's welfare. Set it to 1 year. We can easily beat all the capitalist countries. Don't sweat Marx too much; he missed things. Besides, it's necessary labour.

*Outcome:* the primary carer is a full-time child carer for the child's first year, credited a full working week, as labour. The centre takes infants part-time only.

## 2026-11-10: who makes the machines (gap 12)

*Context:* the proposal was that machines and buildings exist at the start, with hours given by the scenario.

> 12. Who makes the machines? Machine-building is a later chain.

*Outcome:* the proposal is decided.

## 2026-11-10: the working week (gap 44)

*Context:* the working week was not among the gaps.

> The working week: not covered in the gaps, but it should be addressed. The typical week in a capitalist society (with a huge number of people doing bullshit jobs) is 40 hours. Let's drop to 32. People could do 4 days at 8 hours a day. Let's assume the shoe factory operates for 8 hours a day and most people work 8 hours. 2 carers may work 4 hours, a morning or afternoon shift.

*Outcome:* a 32-hour week, and about 39 people in the shoe factory instead of 31. Claude assumed units run Monday to Friday, with each person's day off on a rota, and asked whether the factory should close on Fridays instead.

> Let's have the factory run 5 days a week. Some people may choose to work 5 days. Part-timers may be able to work the 5th day. We could stagger full-timers: some Mon–Thu, some Tue–Fri.

*Outcome:* Claude wrote in the two patterns, Monday to Thursday and Tuesday to Friday, and pointed out what they do to the crew: about 39 at work from Tuesday to Thursday, about 20 on Monday and Friday, with the machines partly idle on those days.

> Don't have Mon–Thu and Tue–Fri. The factory needs to run at capacity. People will have to have their extra day off on any day of the week.

*Outcome:* each full-timer's day off can fall on any weekday, spread evenly, so about 31 are at work every day and the factory runs at capacity.

## 2026-11-10: scale (gap 36)

*Context:* the one gap left that needed an answer: how many people the simulation must handle (hundreds, ten thousand, a million?), which decides the technology. The proposal was every person an agent up to about 10,000, with aggregates above that.

> Scale: somewhere around ten thousand

*Outcome:* about 10,000 people, every one an agent. The technology choice (TypeScript and PixiJS) stands; aggregate mode isn't built for now.

## 2026-11-10: shoes last (gap 18)

*Context:* the proposal was that each household holds consumer goods that wear out, which drives demand, plus a daily basket for everything else. It didn't say how long a pair lasts or what people own at the start.

> 18. Shoes last. They last one year. Everyone has a pair at the start of simulation of random age

*Outcome:* one pair per person, lasting a year; each pair's age at the start is drawn from the seed. The daily basket stays as proposed.

## 2026-11-10: expansion, large projects, the disaster fund (gap 19)

*Context:* the proposal was to leave them out while the scenario is simple reproduction, keeping their place in the payout factor.

> 19: correct, out of scope for now

*Outcome:* the proposal is decided.

## 2026-11-10: transport (gap 16)

*Context:* the proposal was that freight is costed and commuting is not, and that the brief's "operator" on Transport should be an operational unit.

> 16: freight is costed; commuting is not costed. Operator was supposed to be the person using the transport. I'd rather transport be a service that can be used by multiple operating units, on demand, using a queuing system. It needs to be very simple though, so can be owned by an operating unit.

*Outcome:* the operator is the driver. The freight unit owns the vehicles and serves a single queue of shipments from all units, first come, first served. Claude wrote that people walk the grid to work.

> Commuting: they don't have to walk. I don't care how they get to work. Walk, ride, scooter, car, bus, train, motorbike. Doesn't matter.

*Outcome:* the way people get to work is not modelled; they are shown moving along the grid, and the journey is not costed.

## 2026-11-10: people who do not work (gap 9)

*Context:* the proposal was a policy for each group (children, the retired, the ill and the injured), funded through the payout factor, with children consuming through their household.

> 9. People who do not work: I believe children are already fully catered for as part of child care.
> Retirement is an option from 65. Workers may opt for parttime work if they want. To be honest, parttime work should be an option for any age. If they can get by on less, that's fine with us. Full retirement needs to be a lower income. 20 hours garanteed maybe?
> Ill and injured: fulltime allowance. Some people have permanent disabilities and require special equipment. Out of scope that aspect for now. In general, we expect ill and injured to return to work as soon as fit.

*Outcome:* retirement is optional from 65, credited 20 hours a week; part-time work is open at any age; the ill and injured are credited a full week until fit. Hours credited without work go in the bottom line of the payout factor. Claude assumed a retired person who works part-time is credited the larger of their hours worked and the 20, and asked about it. Claude also asked whether an ill part-timer gets a full week or their usual hours.

> 1. The way you've written that it seems like there would be no incentive to work in "retirement". You get to 20 hours minimum. If you work 1 hour, you get 21 hours "pay". However, if you work 40 hours, you have not retired and you get 40 hours "pay". It no longer "pays" to retire at 32 hours. So you can work 12 hours to get up to the standard fulltime work.

*Outcome:* a retired person who works is credited their hours worked plus the 20, up to 32 a week. From 32 hours worked, they are credited their hours like anyone else. Claude pointed out that between 12 and 32 hours worked the credit stays at 32. Two questions were still open: what an ill part-timer is credited, and whether households get anything for each child, given that the GIC calls paying a worker with children the same as a single worker "a great injustice".

> 2. paid their usual hours.
> 3. Yes, it comes out of an adult's income. It is "a great injustice" though not as much as neo-Nazi trillionaires.

*Outcome:* the ill and injured are credited their usual hours. Children consume from the adults' certificates, with nothing extra per child, as in the book.

## 2026-11-11: internationalisation (gaps 39 to 42)

*Context:* the four proposals were translation keys in the data, Spanish roles named by trade or activity, the browser's `Intl` for numbers and dates, and Spanish terms checked against Spanish editions before they are fixed.

> Internationalisation: accept the 4 proposals

*Outcome:* all four are decided as proposed. Which Spanish to use (Spain's or a Latin American one) is still open in [Internationalisation](internationalisation.md#rules).

## 2026-11-11: repeatable runs (gap 35) and dishonesty (gap 45)

*Context:* gap 35's proposal was "one random stream per system, ordered iteration, integer arithmetic in the books", with absence among the random events.

> 35. A seed alone does not make a run repeatable: what does "one random stream per system" mean? A seed may not be sufficient but it is necessary. I think we have everything else for this point, right?
>
> You mention "absence". We will want to build-in theft of consumer items from warehouses and distribution centres, people trying to cook the books, etc. It does not need to be in the first builds, but we'll want it sooner than later. Humans are inherently lazy and opportunistic. Capitalists and other socialists are idealistic about that, but we don't need to be.

*Outcome:* gap 35's proposal now keys each draw by system, person and day, which goes further than one stream per system, and adds two conditions the list was missing: no browser maths functions in the engine, and nothing read from outside the run (the real clock, or unlogged commands). Dishonesty is a new open gap, 45. Its first consequence comes in phase 1: what happened and what was reported are kept apart from the start.

*Context for the next answer:* Claude explained that one shared stream lets a new module shift every later draw, and proposed going further than one stream per system: each draw keyed by system, person and day, so old seeds keep their other draws when modules or policies are added.

> One stream per system: you may have gone too far there. If we add a new module to the simulation, I don't care if the simulation plays out differently with an old seed. I only care about replay within the same build - at least for now.

*Outcome:* gap 35 is decided: one seeded generator for the whole engine, repeatable within the same build. The other conditions stay: ordered iteration, integers, no browser maths functions, nothing from outside the run. Claude pointed out the cost: comparing two policies needs several seeds, since with one stream a policy also changes who falls ill.

## 2026-11-11: the simulation (gaps 33, 34, 37, 38 and 45)

*Context:* the proposals under "The simulation": a one-minute tick with play starting at real time; integer seconds in the books, with a rounding rule; goods moved in batches; saving, loading and CSV export; and for dishonesty, two records (what happened and what was reported) from phase 1, opportunism drawn from the seed, and detection by the GIC's own means.

> Accept all proposals in "The simulation". That is: 33, 34, 37, 38, 45

*Outcome:* all five are decided as proposed. Dishonesty itself still comes after the first builds, but the two records are built in phase 1. What happens to someone caught is still open.

## 2026-11-14: the designer (gap 14)

*Context:* the proposal was that the designer's hours are part of the shoe factory's l, like any other worker's, with a design as fixed means of production, spread over a run like a machine, as an option for later.

> "14. The designer's work is not used up in one pair." A designer is in some ways not part of the production process. In some factories, the designers may even be in another country. Having them as part of the factory is a good idea. They are likely to be involved in boutique lines of shoes. Most of the shoe production should involve creating a strong and duration shoe that most people will be happy with for everyday uses. Some consumers (and designers) have a particular interest in shoes. The designer will be involved in create these lines of shoes. They'll have a much higher labour time to produce, will be produced in lower numbers, may involve trainee cordwainers that come in on the weekends, and are producing for the love of shoes. Some consumers will be happy to sacrifice more of their vouchers in the interests of fashion.
>
> To have the designers labour as a fixed means of production is an interesting idea. That can work in the sense that the design work is done upfront, before production is done. That can apply for the mainline shoes. For boutique shoes, a designer may be making improvements and changes for their limited production runs.

*Outcome:* gap 14 is decided: the designer works in the factory; the mainline design is fixed means of production, worn per pair; on boutique runs the designer's hours go into the run's l. Boutique lines are a new open gap, 46, with proposals: trainees credited for their hours, the factory open at weekends for boutique runs, each boutique design its own product at its own production time, buyers chosen by an interest in shoes drawn from the seed, and the whole a later version of the scenario.

## 2026-11-14: trainees on the boutique lines (gap 46)

*Context:* gap 46 proposed that the factory opens at weekends for boutique runs, with trainees' weekend hours credited on top of their week elsewhere, like a fifth day.

> Trainees would not so much do a fifth day, but they could work on a different schedule. 2 days learning the mainline shoes production, 2 days doing botique to improve their skills, taking more time and care to do so. We would need some skilled people on that block as well. Those people would be those who aren't just doing it for the job. An optional route. Other people are just doing it as a job, to make ends meet.

*Outcome:* the weekend proposal is dropped. Trainees split their 32-hour week between the mainline and the boutique block; skilled shoemakers who choose the boutique route work alongside them; everyone else works the mainline. Two consequences are added to the proposal: trainees' skill and pace rise with their hours, and the mainline needs more people to cover the trainees' boutique days. Gap 46 stays open.

## 2026-11-14: joint products (gap 13)

*Context:* the proposal was that recipes mark each output as *main* or *by-product*.

> 13. Joint products inside the chain.
>
> The proposal is good. Is recipe the correct term to use here? I only think of it in terms of food, but I can see how it also could be used for shoe production. No more general suggestion?

*Outcome:* gap 13 is decided as proposed. Claude kept "recipe" for now and set out the alternatives, for ledpup to choose.

*Context for the next answer:* Claude said that "recipe" is the standard term in batch manufacturing (in tanning and rubber compounding too), that "bill of materials" covers only the inputs and "routing" only the steps and times, and offered "production method" as a plainer alternative.

> Keep recipe. You said it was a standard word. I accept that.

*Outcome:* "recipe" stays, and is added to the glossary.

## 2026-11-14: boutique lines (gap 46)

*Context:* Claude asked whether the designer also teaches on the boutique block, and whether skilled shoemakers split their week like the trainees or work the boutique block full-time.

> A designer would teach and design.
> Skilled corwainers' split like the trainees. A single cordwainer may do 0, 1 or two days of boutique.
> All of this is kind of provisional. Just trying to think about what cordwainers do and would like to do.
> I accept the proposal for 46.

*Outcome:* gap 46 is decided, marked provisional. The designer designs and teaches on the boutique block; any shoemaker works 0, 1 or 2 boutique days a week, trainees 2.

## 2026-11-14: mixed units (gap 15)

*Context:* the proposal was that the power station meters each consumer and splits its books: charged to units, free to homes.

> 15. mixed units. The proposal is correct. We need to include water too.

*Outcome:* gap 15 is decided as proposed, with a waterworks as a second mixed unit, run on the same rules. The waterworks' crew (3) and its figures are *invented*; its figures, like the power station's, are still to fill in.

## 2026-11-14: workers' democracy (gaps 47 and 48)

*Context:* not among the gaps. ledpup raised it, asking for a new page that contrasts the *Fundamental Principles* with *Towards a New Socialism*.

> Another gap, we probably need a new page for this, is on workers' democracy. We haev two economic models we could contrast, fundamental principles (our economic model) and TNS. Where I think we break with TNS is over "employment for all" and the lack of a sanction on firing. I can't see how a shop/factory controlled by a workers' council could function without the ability to fire someone. There are cases where that may be the only practical option. That doesn't prevent the worker from seeking work elsewhere.
>
> Many of the policies under the length of the working day, the length of the working week, artisan hours, shift work, fulltime/parttime policies, should be decisions made by the council.
>
> We need a section to compare trade unions with workers' councils and explain the reasons for selecting councils over trade unions.
>
> The reasons against "full employment" is that it seems a demand that is not necessary to accomplish the goals of a post-capitalist state. It is a totalitarian notion and one that obviously is not possible. Some people are born unable to work and there may be others that simply refuse to participate in social life. For the first group, they need to be supported regardless and for the later, if that is their choice, it should be respected, though they may soon realise how impractical such an existant actually is. The ideal of "a job for those that want one" is what we strive for.
>
> Much of this operates above the level of the economic structure, but it'll describe how people will organise social work.

*Outcome:* a new page, [Workers' democracy](workers-democracy.md). Gap 47 records ledpup's positions as decided. What happens after someone leaves a unit (how a dismissal is decided, appeal, credit while looking for work, finding a place) is a new open gap, 48, with proposals.

## 2026-11-14: other mixed units, and greenhouse gases (gaps 49 and 50)

> Are there other mixed units? The other main I can think of is gas. That would need to be put high on the list for fasttracked decommisoning. There is also roads, but they're probably public.

*Context for the next answer:* Claude proposed sewage with the waterworks, with the tannery charged for its effluent; waste collection as a later mixed unit; no gas in the town, with heat electric and gas decommissioning a later scenario; and roads public, existing and out of scope.

> I accept all those proposals. Good points on the sewage and waste treatment as costed as the price of production. I have a whole area for carbon emissions (and other GHG like N2O and ozone). Those are currently out of scope. I don't see how they could be added as production costs as there are currently no ways of treating those wastes. I had them down as more bookkeeping.

*Outcome:* gap 49 is decided as proposed. Gap 50 records greenhouse gases as out of scope and, when added, as a record beside the hours, as in the [carbon note](../../research-opus5_5/carbon-and-labour-time.md). Claude added that work which removes carbon from the air would be labour, and costed.

## 2026-11-18: where the chain starts, and leather or synthetic (gaps 5 and 51)

*Context:* gap 5's proposal was that the scenario gives each product from outside a production time on arrival, taken from the shoe illustration or converted from money with the key number. Its list of inputs (hides, tanning chemicals) assumed a leather upper.

> Where the chain starts. We cannot convert from money because by "outside" we're not assuming a capitalist economy. This is a socialist/communist economy. Outside is something we are not tracking in the model (as yet). We will estimate their labour time.
>
> Those ingredients are assuming a leather upper. What is the split between synthetic uppers and leather? This will introduce a significant discussion with the operational units and beyond as to what basic ingredients to use. To begin with, everything used is what is used from the capitalist production system. But they will need to look at the carbon cost of leather vs synthetic as well as the welfare of cows. Cattle production produces large quantities of methane. They are the single worst source of meat. Can other animals be used? And synthetic uppers are by-products of the fossil fuel industry. All of this is out of scope for this simulation. However, we could have two types of shoe: synthetic and leather.

*Outcome:* gap 5 is decided. Production times from outside are estimates and are never converted from money. Claude gave the split: of the pairs traded worldwide in 2023, about 15 % had leather uppers, about 50 % rubber or plastic, and 29 % textile. Gap 51 is new and open. Choosing materials is out of scope. The proposal is that a later version makes a leather and a synthetic shoe, one pair in four leather by default. Gap 20 (day one) still names the key number for a scenario that starts from money figures; Claude asked whether that should go too.

*Context for the next answer:* the proposal for gap 51 had only two shoes, leather and synthetic, with textile left for later.

> 51. will need to have a textile shoe. They're a major category

*Outcome:* the proposal for gap 51 now has three shoes: leather, synthetic and textile. The default split follows the export figures: about one pair in six leather, one in two synthetic and one in three textile. Each product can have its own life. Gap 51 stays open.

*Context for the next answer:* the proposal had the synthetic and textile uppers arriving through the gate, with no chain behind them, and had left each kind's life to the scenario.

> For 51, offer those 3 types of shoe in the model. Discover a process where their input can come from. Give each a default lifespan. From my experience, leather lasts the longest. I'm not sure of the other two. I think 51 can then be decided, with parts of it marked out of scope.

*Outcome:* gap 51 is decided. Each upper has a chain: leather through the town's tannery; synthetic (polyurethane-coated fabric) from a coating works, and textile from a weaving or knitting mill, both through the gate. Default lives are leather 2 years, synthetic 1 year and textile 9 months, from retail and footwear-guide sources, which agree that leather lasts longest but give no firm figure for synthetics. These replace gap 18's single year. Which materials should be used, and repairs, are out of scope. The shoes still come in a later version, with consumer choice.

## 2026-11-19: day one is a conversion from money (gap 5 revised, gap 52)

*Context:* on 2026-11-18 gap 5 was decided as "outside is communist, estimated in hours, never converted from money".

> We need to revise the decided point 5. In chapter 17 b of Fundamental Principles, GIC do an initial conversion of money to working hours. It's a one-off conversion. Investigate this as the start point for the simulation. We'll estimate some dollar values, do a best guess for the working hours equivalent, and then go from there. It was never my intention to deviate from their suggestion. We need to explore this avenue first. That means there is an "outside", explicitly acknowledged.

*Outcome:* gap 5 is revised: the simulation starts from money books converted once by the key number, and the gate is the explicit outside. The new page [The key number](key-number.md) sets out what 17 b and 17 c say, a first estimate (default $60 an hour, 0.01667 hours a dollar) from three routes, and dollar figures for the shoe chain plan, all marked as estimates. Gap 20 (day one) takes the key number as its method. Gap 52 is new and open: what the gate does after day one, and whether the outside keeps trading in money.

> After day one, we don't use money (your proposal). The $60 is just a variable default? It's fine. Can change that later if we want. I'm not concerned too much about variables. The equations and the logic need to be correct. We stick with the book as much as possible. If it's missing something or is incorrect, that's something important to investigate.

*Outcome:* gap 52 is decided as proposed: the gate keeps the day-one hours and money is not used again. The $60 an hour is a variable default. Where the book is silent or wrong, that is recorded as a finding to investigate.

> I accept the proposal on number 20.

*Outcome:* gap 20 is decided as proposed: opening books in money, converted once by the key number.

> Accept 17 as well. A pull system. Is this system to JIT?

*Outcome:* gap 17 is decided as proposed. Claude answered that it is a pull system, but not strictly just-in-time: the targets are buffers.

## 2026-11-19: the payout factor at scale (gap 7)

> Number 7: payout factor. Is it accurate to say this equation is the most involved? You said it is done every year. What made you decide that? The book shows two forms, one with productive units and then one with mixed units added. And there is the new variable H. How does this function work in a large economy? We need all the hours for all the operational units, productive, public, mixed? Does it get calculated for a region? Wouldn't that be fraught as some regions have more technology and resources? Does it then need to be done for the whole world? Can that work? There are 8 billion people on the planet. How many are working? 4 billion? Estimate how many operational units we'd have at that scale. Can the equation be calculated at the regional level and then be combined between regions? Does that work mathematically or have we made it nonsense by losing information?

*Outcome:* a new note, [The payout factor at the scale of a world](../../research-opus5_5/payout-factor-at-scale.md). Claude's answers: the equation is not the most involved, only the most far-reaching; the year was not the book's decision (it is the thought experiment's), so the period is ours; the book has three forms (with expansion), not two; regions combine exactly if they report N and D and not factors. About 3.5 billion work; operational units number tens of millions. Open in the book: how far the pool reaches (a single accounting system), and resources (out of scope). Gap 7 is still open, with its proposal reworded.

> Are these three new open questions? The dotpoints you have above? How wide is the social average? Does it not *have* to be calculated across the industry? Oh, if it's for the payout factor, maybe it's done geographically (district) not across the industry (the vertical). It seems like there should only be one correct answer for this.

*Outcome:* ledpup is right. The three points were findings in the note, not numbered gaps. The width of the social average is withdrawn as a question: it is per product across the whole industry (8 d), and the one "district" in that passage is a loose word. The payout factor is a different aggregation, across all hours in one accounting system, with geography entering only through the "local tax". What remains is the reach of the accounting system, which the simulation already fixes (the town, with the gate as boundary). Resources are a finding about the book, out of scope for the simulation.

> Accept 7 as proposed

*Outcome:* gap 7 is decided as proposed: the last closed period's factor, reconciled at the close; N and D reported at every level.

## 2026-11-20: housework and the care of disabled people (gaps 53 and 54)

*Context:* the note [The outside and the edges](../../research-opus5_5/the-outside-and-the-edges.md) said domestic labour stays off the books.

> TNS credit housework don't they? Not off the books? When I split home from child care, that was an attempt to class that as a distinct category of labour. But there is a lot of other housework, still predominantly done by women (70% I believe) and generally unpaid. Women caring for disabled children for one thing. And I made allowances for children, yes, but a profoundly disabled child is nothing like child care and school.

*Outcome:* Claude checked TNS: they credit housework only in a commune, where internal work is paid in work-units at par; in a family it stays unpaid, and their answer is to replace the domestic economy, voluntarily, not to pay it. They credit disabled people from the state budget but say nothing about carers. The ILO's figure is 76.2 % of unpaid care hours done by women (2018). The note is corrected. Two new open gaps: 53, the care of disabled people (carers paid as public work through a care unit, hours by assessed need, respite, the disabled person's needs as free public provision); 54, housework that isn't care (recorded beside the books, not credited).

> Accept 53 and 54 as proposed

*Outcome:* gaps 53 and 54 are decided as proposed.

## 2026-11-23: the data (gaps 21 to 30 and 32)

*Context:* the data gaps from the first list, each still open with its proposal: Product and Batch (21), recipes (22), units of measure (23), units and buildings (24), Skill and Employment (25), households that pool certificates (26), building capacity (27), building kinds for drawing only (28), the buildings missing from the shoe example (29), a grid location (30), and each person's current activity (32).

> Accept 21, 22, 23 (yes, all calculations in metric. We may introduce a US customary intermediary layer for the UI eventually), 24, 25 (we should support a person having multiple employers), 26 (a household could be a nuclear family, sharehouse, or commune), 28, 29 (also add a medical centre), 30, 32.

*Outcome:* the ten are decided as proposed, with ledpup's additions. 23: every quantity is metric; US customary units, if they come, are a display layer in the interface only. 25: a person can hold several employments at once, with different units. 26: a household has a kind (family, sharehouse or commune); Claude made pooling depend on it, since housemates don't share an income: a family or a commune pools its certificates, and in a sharehouse each adult keeps their own. 29: the shoe town gains a medical centre (a public unit: a doctor and a nurse), bringing into phase 1 the clinic planned for phase 5. 32 adds being at the medical centre to the activities. Gap 27 (building capacity) stays open, with gap 48.

## 2026-11-26: building capacity (gap 27)

*Context:* gap 27 was still open, with the proposal of separate limits on each building for residents, workers and storage.

> Residents will be homes/houses. Workers for workplaces. They'll be separate buildings. But yes, we'll need storage for workplaces and distribution centres. That can probably be a volume or maybe we need shelf space and each item will take up some space. We want to keep it simple to begin with.

*Outcome:* gap 27 is decided. A dwelling has a limit on residents, a workplace a limit on workers on shift, and workplaces and distribution buildings (store, warehouses, freight depot) a storage limit. Claude chose volume over shelf space, as the simpler of ledpup's two: a building holds so many m³, and each product has a volume per unit. A delivery that won't fit waits, and a function whose output won't fit stops; vehicles load by the same volume. Shelf space is left for later. Gap 48 is the only one still open.

## 2026-12-02: support work (gap 55)

*Context:* the shoe chain plan staffed each unit with its trade only: the shoe factory had shoemakers and a designer.

> Do we only have shoemakers and a designer? That's not enough. We need all the basic roles you need to run a workplace. Office staff (keep the books), cleaners, etc.

*Outcome:* gap 55 is decided. Claude added five support roles: bookkeeper, clerk, storeperson, maintenance fitter and cleaner. A large unit has its own; small units share them, with one employment for each unit served. Their hours are the unit's l, pooled over its output. The shoe factory's support workers fit inside the book's 62,500 hours (31 full-time equivalents on the shoes, 8 on support), and the town gains about 13 full-time equivalents of support work elsewhere. Managers are left out, since the council decides who does what. The tannery's and the components works' l are to revise. One new open gap: 56, the public accounting office, which records direct transfers and issues certificates. The GIC counts it as general social work, and the plans had no unit doing it.

## 2026-12-02: shoemaker, not cordwainer

> Change cordwainer to shoemaker. Who even uses that arcane word anymore?

*Outcome:* the role is now "shoemaker" (`role.shoemaker`) throughout the plans; the Spanish label stays *Zapatería*. Quotations of the brief and of earlier answers keep the word as ledpup wrote it.

## 2026-12-06: the public accounting office (gap 56)

*Context:* gap 56 was open, with the proposal of a small public unit in the town: two bookkeepers in the medical centre's building, recording the town's direct transfers, issuing certificates weekly, and sending the town's N and D up to the region.

> Accept gap 56

*Outcome:* gap 56 is decided as proposed. Gap 48 is the only one still open.

## 2026-12-06: leaving a unit, and finding another (gap 48)

*Context:* gap 48 was open, with proposals: a dismissal decided by the unit's assembly by vote, with the reason in the books; an appeal to a body set up by the congress of councils; 8 weeks of credited hours while looking for another place; vacancies posted, with the new unit's assembly accepting or declining; no certificates, but the free services, for those who refuse to work. ledpup asked what Castoriadis's *Workers' Councils and the Economics of a Self-Managed Society* says. Claude found one passage, in 7 e: a primary group that can't work with someone can have them leave its shop, and the person must find another group that will accept them. Curtis's translation adds "or else to remain jobless", and elsewhere keeps "those who do not work do not eat" as the one economic constraint left. Neither translation has an appeal or support while looking.

> Accept 48 as written.

*Outcome:* gap 48 is decided as proposed, and no gap is open. Its *Why* notes Castoriadis's passage. While checking it, Claude corrected a transcription error in Curtis's text ("will How" for "will flow", vol. 2, p. 126).

## 2026-12-06: technical coefficients

*Context:* the glossary had just gained a Planning section, with the technical coefficient defined as a recipe line divided by the batch size. Claude said the coefficient can be calculated from the recipe, listed four things to settle (whose minutes count as labour, dividing by the main output only, several recipes for one product, and overheads missing from the recipe), and noted that coefficients reported by units would be stored as history.

> So we can just calculate the technical coefficient for each line of the recipe? No need to store it as a new field?

> Yes do that

*Outcome:* the data model's Function entry says the coefficients are calculated, not stored, with how each recipe field converts and the three rules. One new open gap: 57, which recipe minutes are labour. The proposal is that minutes are elapsed time, the whole crew works the whole batch, and standard labour per batch is the crew's size times the batch's minutes.

## 2026-12-07: recipe steps (gap 57)

*Context:* gap 57's first proposal, the whole crew working the whole batch, was revised before it was accepted: nobody needs three people to watch a machine run. The revised proposal replaces machine minutes, hand minutes and one crew with a set of steps, each hand or machine, with its own minutes, crew and machines and the steps it waits for. Steps run in parallel unless one waits for another, batches overlap as on a line, a fixed rule decides who works where, and waiting and breaks go to pooled time, so the standard carries no allowances. A new plan, [Work study](work-study.md), compares this with industrial work study.

> Accept 57

*Outcome:* gap 57 is decided as proposed, and no gap is open. The data model gains a Step entity in place of the Function's crew, machines and minutes; the engine's production section, the glossary (Recipe, and a new Step), the shoe chain plan's recipe list and the planning plan follow it.

## 2026-12-07: a review of the data model (gaps 58 to 73)

*Context:* no gap was open. ledpup asked for a review of the data model.

> Marxist-economics, data-model: review. Can it be simplified or generalised anywhere? Is this the first thing to create for the simulation? This sim will be similar to world/city building games. Like SimCity, Foundation, Banished, etc. Are there obvious gaps we're missing? I'm not intending to build an actual game. The idea is a simulation only, where people and buildings can be clicked to see what's happening, for the economics to be visible and show how it works.

Claude found entity types that repeat one idea (machines, vehicles, buildings and designs; storage; absences; rules), fields that can be derived, and gaps a city-building simulation needs filled: work in progress, a status with its reason, stock targets, reports, the map, vacancies and council decisions, population, training. It suggested filling in the shoe recipes and building a thin slice in code before more work on the model.

> Add to the gaps document

*Outcome:* sixteen open gaps, 58 to 73, each with a proposal.

## 2026-12-08: assets (gap 68)

*Context:* gap 68 proposed one shape for machines, vehicles, buildings and designs, since all four pass their hours on as f by the same rule.

> 68: design seems the odd one out. It's a concept, not a physical thing. But that could just be my feeling about it. If it fits conceptually…

Claude agreed that a design shares the accounting but not the physical side, and proposed splitting the shape in two: Wear (the accounting) and Physical.

> I think Wear as a category is no good. Wear is a process. Something wears out. A design never does.
>
> Asset for all 4 is probably better. Design could have nulls in the places it doesn't fit.

> What would AssetCharge track? The labour time?

Claude answered that it tracks past labour, the asset's productionHours, passing into a product as f, with no new hours worked; and proposed AssetUse as the name, since "charge" sounds like money.

> AssetUse

> We're missing tools and land as types of assets. Land isn't strictly required until we have agriculture. When I think about it, it can operate much like a building. Most land has been "improved": cleared of trees, fertilised, tilled, etc. All that is fixed time.
>
> Marx distinguishes tools from machines in who controls the pace. Is that the only distinction? A hammer and a table are tools. A spinning mule is a machine. A sewing machine seems like a tool to me. So the name and distinction don't fit.
>
> Any other type of asset?

Claude answered that Marx's test is whether the hand or a mechanism moves the working part, however it is powered, so by his test a sewing machine is a machine; that what the simulation needs from the distinction, who sets the pace, is already on the step; and that the distinction the books need is fixed or circulating. It proposed kinds of asset by how they behave: equipment (tools and machines together), vehicle, building, tooling (lasts, moulds), container, network, design, and later land, living assets and natural resources.

> Yes

> Move gap 68 to decided and update the data model

*Outcome:* gap 68 is decided. The data model replaces MachineType, VehicleType, Machine and Design with asset types (fixed products) and Asset, gives Vehicle and Building an asset each, replaces WearEntry with AssetUse, and adds the fixed or circulating cut-off as a policy. Accounting's wear and tear section gives the one rule for each kind and a seventh invariant; the glossary gains Asset and Asset use. Gaps 58 to 67 and 69 to 73 are open.

## 2026-12-09: simulation rules and council policies (gap 69)

*Context:* gap 69 proposed one shape for each of five things the data model repeats: storage, absences, rules, recipe lines for energy, water and effluent, and distribution. For rules, the scenario's policies and a unit's council rules were the same settings at two levels: one shape, given by the scenario and overridden by a council (gap 47).

> 69. Rules: call them SimulationRules and CouncilPolicies. There will be more than one council eventually. Yes, one shape.

*Outcome:* the rules part of gap 69 is settled. The scenario gives the **SimulationRules** (`simulationRules.payoutFactor` and so on, in place of `policies.…`); each council has its own **CouncilPolicies**, in the same shape, setting only what it changes, with the rest taken from the simulation rules. The data model's OperationalUnit has `councilPolicies` in place of `councilRules`, and its section "Scenario and policies" is now "Scenario and rules"; the glossary, the accounting plan and the workers' democracy plan follow. Open proposals that named `policies.…` now name `simulationRules.…`, and a council decision about its rules has the kind `policies` (gap 58). The rest of gap 69 (storage, absences, recipe lines, distribution) is still open.

## 2026-12-09: power and water to homes (gap 69)

*Context:* gap 69 proposed a Distribution record in place of Purchase: household, product, quantity, hours, and how it was got, `certificates` (the store) or `free` (power and water to homes).

> 69. What do you mean by distribution? The shoes will be "purchased" from the distribution store. We don't need to record water and power to houses, only productive units (public too?) How can we bundle this?

Claude explained that the name came from the GIC's two forms of distribution (10 a), individual against certificates and social, free, and agreed that a record per home per day was wrong for something nobody pays for. Public units are charged like productive ones (gap 15), by direct transfer. But the books need the homes' total, since its f + c counts as public and lowers the payout factor. Claude proposed one record per mixed unit per period, and dropping Household.metered.

> Power and water to homes: if we know how much total water/energy has been produced (the water/power plant would know this), then how much the productive units have used, can you find how much homes use by subtraction?

Claude said yes, exactly in phase 1, with two cautions: losses in the lines and pipes (about 5–8 % of electricity, often 10–30 % of water) would be booked as free supply to homes, so they should be a rate taken off first and spread over every user; and once dishonesty is on, a unit's false meter report would hide in the subtraction, so a bulk meter on the homes' feed would show what is unaccounted for, as a water board's water balance does.

> Yes, that's done

*Outcome:* the distribution part of gap 69 is settled: Purchase stays for the store; supply to units is a direct transfer; free supply to homes is one FreeSupply record per mixed unit per period, found by subtraction; Household.metered goes. The data model gains FreeSupply and `simulationRules.networkLosses` (default 0); the accounting plan's mixed units, the shoe chain plan, the glossary and gap 15 (homes no longer metered one by one) follow. Storage, absences and recipe lines are still open in gap 69.

## 2026-12-09: energy, water and effluent in the recipe (gap 69)

*Context:* gap 69 proposed that electricity, water and effluent, which are products already (rows of *A*), stop being separate fields of a function and of a vehicle type, and be listed as inputs and outputs; and that Product gain `delivery`, `shipped` or `metered`.

> energy, water and effluent should be inputs and outputs, yes, like other consumables and products

*Outcome:* the recipe-lines part of gap 69 is settled. In the data model, Function loses `energy`, `water` and `effluent`: electricity and water are inputs, and effluent is an output marked `waste` (a third kind beside `main` and `byProduct`), which carries no hours and whose treatment is charged back to the unit as c. A vehicle's `energy` becomes `fuel`, a consumable product and a quantity per cell travelled. Product gains `delivery`, and a Transfer of a metered product has no batch. The accounting plan's joint-products section, the glossary and the shoe chain plan's recipe list follow. Storage and absences are still open in gap 69.

## 2026-12-09: storage and absences, and gap 69 decided

*Context:* the two parts of gap 69 still open proposed one Storage shape for a building's stock, a vehicle's cargo and a household's holdings, and one Absence record (person, kind, from, to, hours credited a week) in place of Person's `retired` and `illness`.

> The other parts of 69 look good as proposed.

*Outcome:* gap 69 is decided and moved to the decided gaps. The data model gains Storage and Absence. Absence has one kind the proposal's list left out, `unableToWork`, which gap 9 already credits a full week. A primary carer's absence credits nothing, since gap 8 pays them as a child carer. Gaps 58 to 67 and 70 to 73 are open.

## 2026-12-09: no bulk meter (gap 69)

*Context:* gap 69's distribution decision had a later step: with dishonesty on, a bulk meter on the homes' feed would show what the subtraction couldn't account for (leaks and false meter reports), as a water board's water balance does.

> I don't think we'll ever need the bulk meter with dishonesty. If there are natural water and energy losses, an OU stealing, or home use, I'm not sure that adding more meters would help. I'm sure businesses and homes steal power all over the place, it's difficult to police.

*Outcome:* the bulk meter is dropped from gap 69 and from the accounting plan. Whatever the subtraction can't see (losses beyond the rate, a unit taking power or water unmetered or under-reporting) falls in the homes' share of free supply. The engine still knows what really happened, as it does for any dishonesty; the books don't.

## 2026-12-09: work in progress, status, stock targets and reports (gaps 63 to 66)

*Context:* four data gaps from the review of the data model, each with a proposal: a Workstation and a Run, to hold batches in progress (63); a status with a reason on every workstation, run, machine, vehicle and person (64); a StockTarget and a ProductionOrder, which pull and the plan policies already assumed (65); and a Report record, from which the books are written (66).

> Accept and add 63, 64, 65, 66

*Outcome:* gaps 63 to 66 are decided as proposed and moved to the decided gaps. The data model gains Workstation, Run, Status, StockTarget, ProductionOrder and Report. A building lists its workstations; an asset names its workstation; an asset's `state` and a person's `activity` become the state of their status; the work log records minutes against a run and step. Report has a `meter` kind beside the proposal's three, since free supply to homes is found from meter readings (gap 69). The engine, planning, interface, accounting and glossary follow. Gaps 58 to 62, 67 and 70 to 73 are open.

## 2026-12-09: meter readings as inputs and outputs (gap 66)

*Context:* when gap 66 was added to the data model, Report was given a fourth kind, `meter`, beside work logged, output and stock counted, because free supply to homes is found from meter readings (gap 69).

> Can a `meter` reading be an output or input instead?

*Outcome:* yes. A meter reading is a quantity of a metered product: what a unit used of electricity and water is an input, its effluent is a waste output, and what a plant supplied in all is its output. Report's kinds are now `work`, `input`, `output` and `stockCount`; `input` also covers the batches a run takes from stock.

## 2026-12-09: out of scope, and population (gaps 48, 58 and 59)

*Context:* gap 58 proposed records for vacancies, applications and a council's decisions, to put gap 48's decisions (dismissal by vote, appeal, a search period, vacancies) in the data model. Gap 59 proposed a simulation rule for population: `fixed` in phase 1 (no births, deaths or moves, and runs kept to a year or two), `replacement` later.

> 58 is out of scope for now. I guess 48 is out of scope too then. We should have an out of scope page. Some already decided should be moved into that.

> 59 is out of scope for now too

> Sorry, 59 proposal of fixed is correct. That effectively makes it out of scope, but it's just an open we can develop later.

*Outcome:* a new page, [Out of scope](out-of-scope.md). Gaps 48 and 58 go there, with gap 48's decision and gap 58's proposal kept for when they come in, and so do the decided gaps that were already out of scope: 19 (expansion, large projects, the disaster fund), 43 (housing) and 50 (greenhouse gases). The page also lists what other decisions leave out: luxury goods, new technology, roads, commuting, repairs and the choice of materials. Gap 59 is decided as proposed: `simulationRules.population` is `fixed` in phase 1, and `replacement` is developed later. The data model gains the rule, and marks `lookingForWork` and dismissal as out of scope for now. Gaps 60 to 62, 67 and 70 to 73 are open.

## 2026-12-09: certificates are kept (gap 62)

*Context:* gap 62 asked what happens to certificates left unspent at the end of a period, which the GIC doesn't say. It proposed a simulation rule `simulationRules.certificates`: `keep` (they don't lapse, and the balance is shown) or `lapse` after a set number of periods, with invariant 5 checked against what is spent, not what is held.

> 62: yes, go with certificates = keep. This permits saving

*Outcome:* gap 62 is decided and moved to the decided gaps. The data model gains `simulationRules.certificates`, set to `keep`; `lapse` can be added later to compare. The accounting plan says that unspent certificates stay in the account, and its invariant 5 now compares certificates spent in a period, not issued, with the consumer goods available. Gaps 60, 61, 67 and 70 to 73 are open.

## 2026-12-09: trainees serve an apprenticeship (gap 60)

*Context:* gap 60 proposed that a trainee be an employment with `trainee: true`, whose pace starts low and rises.

> 60. Training: why not use a number for skill level and have it slowly up? Above threshold they're not a trainee anymore

Claude revised the proposal: a skill level from 0 to 1,000, rising with hours worked in the role, and a qualified level per role below which a person is a trainee.

> Actually, undo that. That makes this too computer game like. trainee is better. An aprenticeship for 1-3 years or something like that is how it works in the real world.

*Outcome:* the revision is undone, and the proposal keeps `trainee: true` on the employment, now for an apprenticeship of a set length by role, one to three years, after which the trainee is qualified. Gap 60 stays open.

## 2026-12-09: apprenticeships, and buildings that fall down (gaps 60 and 61)

*Context:* gap 60 proposed a trainee as an employment with `trainee: true`, for an apprenticeship of one to three years set by the role. Gap 61 proposed that, since phase 1 runs are far shorter than a building's life, nothing be done about a worn-out building until construction comes in (gap 19).

> yes, mark 60 decided. 61 also. If we run the simulation to the extent of the buildings life without it being renewed/refitted, then it can just stop working as a building - fall down or something.

*Outcome:* gaps 60 and 61 are decided and moved to the decided gaps. The data model's Role gains `apprenticeship` and Employment gains `trainee` (false for everyone in phase 1). For gap 61, a building that reaches the end of its life without being renewed or refitted falls down: its asset's status is `fallen down` and its functions stop. The accounting plan's wear and tear section says so. Gaps 67 and 70 to 73 are open.

## 2026-12-09: no map for now (gap 67)

*Context:* gap 67 proposed a Map: width and height in cells, each cell's ground and what occupies it, with paths along roads; and dropping Location's optional latitude and longitude.

> 67: map, and 2d/3d graphically layer out of scope for now. Drop latitude and longitude. Buildings can have a location in x and y, and later we'll give it dimensions (width and length).

*Outcome:* gap 67 moves to [Out of scope](out-of-scope.md), with the Map proposal kept for when it comes in. The data model's Location is x and y only; a building's footprint becomes a location, with a width and length later. Gap 30 is revised to match. The user interface's map section and phases 2 and 3 are marked out of scope for now. Gaps 70 to 73 are open.

## 2026-12-10: no grid (gap 67)

*Context:* gap 67's outcome left x and y counted in cells, since a vehicle's speed and fuel were set per cell.

> x and y: don't count in cells. We won't have a grid. Grids can form if there is grid town plan. Socialism will not want boring gridded cities ultimately, but work with the natural environment to create beautiful and functional cities.

*Outcome:* there is no grid. x and y are in metres; a vehicle's speed is in metres a minute and its fuel per km; networks and land run along a route or over an area, not over cells; people and vehicles move in straight lines between buildings. The grid proposal for the map is dropped: when the map comes in, it follows the town's plan and the land. Gap 30, the out-of-scope entry for gap 67, the data model, the engine, the interface, the shoe chain plan and the README follow. The brief's "A grid is fine" and earlier answers that mention the grid are left as they were recorded.

## 2026-12-10: fields that can be derived, and what a scenario gives (gaps 70 and 71)

*Context:* gap 70 proposed dropping `Branch.products` and the `productive` and `public` values of `Role.kind`, and marking running totals as caches. Gap 71 proposed marking each field `scenario` or `run`.

> Yes, do 70. Reread the current data-model to see if any more can be derived

> You may want to do 71 at the same time

*Outcome:* gaps 70 and 71 are decided. On a reread, Claude found more of gap 70's kind: lists that repeat a link held on the other side (a unit's buildings, a building's workstations, a person's employments, a household's members, a vehicle's cargo, a storage's batches), and values that follow from others (a unit's branches, a storage's limit, an absence's hours credited, a shipment's status, the order of runs). The data model gains a principle, "each fact is stored once", and drops or computes each of them. For gap 71, every world field is given by the scenario unless marked *Run*, and the few the engine alone sets are marked. Gaps 72 and 73 are open.

## 2026-12-10: the phases, and the language (gap 73)

*Context:* the README's phases ran: 1, a headless core; 2, the map; 3, people and goods in motion; 4, views of the hours; 5, the wider model, with three shoe factories for a real social average. Phases 2 and 3 had been marked out of scope with the map (gap 67). Gap 73 proposed what to build first: the recipes, then a thin slice in code.

> The Phases need work. The map can come last. Even wider model should come before it. The whole point of the software is to show how the economic model of GIC + Castoriadis' political model would function. The wider model is needed to calculate the social average for shoes.
>
> This can be achieved with a console app that generates markdown files and logs to the console (using a nice colour mode) as things are running.
>
> If that all looks good and interested, I may move on to a nicer way to visualise. But the whole engine should be working well before then.

While Claude was revising the plans:

> How will that work with typescript? Maybe it's not the best language?

*Outcome:* the phases are now: 1, the headless core with one shoe factory; 2, the wider model, with the book's three factories and then scale; 3, views of the hours as Markdown reports, in English and Spanish; 4, a graphical view, later and only if the console builds show it is worth it. Phases 1 to 3 are a console app that logs the run in colour and writes its books as Markdown. The README's statement of what the simulation is for now names Castoriadis's political model beside the GIC's economics. The shoe chain plan gains a section on the three factories, the user interface plan a section on the console, and the testing plan checks for both. On the language, the technology plan puts it under review and proposes C# over TypeScript: with the graphics last, one language for engine and map counts for little, and C#'s integer types and ledpup's knowledge of it count for a lot. It is ledpup's to decide. Gap 73's thin slice now runs from the console app, and stays open.

## 2026-12-10: the wider model is bread, and what a phase is

*Context:* the outcome above made the book's three shoe factories the whole of phase 2, the wider model, with Markdown reports as phase 3 and a graphical view as phase 4.

> Wider model: having 3 factories is technically no more difficult than having one. The wider should be a baker. That requires: land, wheat, planting/havesting, fertiliser/pesticides, a council that will be considering what can be done to reduce nitrogen use (N2O) use and monoculture, mill (with another council that is considering windmills if only to annoy the fascists), and the bakery (who may be wondering where the other ingredients will be coming from)...
>
> The phases are about adding significant technology changes or more research for how the current world operats. One phase could be a fleshed out polical model from castoriadis. So yeah, the grpahical view and maybe the markdown reports as new phases. Definitely not 3 factories of all the same type.

*Outcome:* a phase now adds a significant change of technology or a round of research into the real world. The phases are: 1, the shoe chain, with the book's three factories from the start; 2, the wider model, a bread chain (farm, mill, bakery) with its councils' questions on nitrogen and monoculture, wind power, and the other ingredients, then scale; 3, Castoriadis's political model fleshed out; 4, Markdown reports on the hours; 5, a graphical view, if at all. A new stub plan, [Bread chain](bread-chain.md), names what bread brings in (land, the seasons, seed kept back, straw and bran as by-products, nitrous oxide recorded under gap 50) and what is to research. The three-factory references in the shoe chain plan, accounting and testing plans now say phase 1. The language is still under review.

## 2026-12-10: the language is C#

*Context:* the technology plan proposed C# over TypeScript for the engine and the console app: with the graphics last, one language for engine and map counts for little, while C#'s integer types and ledpup's knowledge of it count for a lot.

> yes, use C#

*Outcome:* the engine and console app are C#, on .NET 10: a `simulator/` solution with an engine library that does no input or output, a console app (Spectre.Console for the coloured log) and xUnit tests. Scenario files are JSON read into C# records. Hours are `long` seconds with overflow checking on. The rules for repeatable runs now name C#'s pitfalls (`System.Random`, `Math.Log`, `Math.Exp`, `Math.Pow`, the order of a `Dictionary`). Numbers and dates are formatted by .NET's cultures in the console; the language files stay in ICU MessageFormat so a later web view can share them. The web stack chosen when the map came first (TypeScript and PixiJS) is marked superseded: a web view would start from option B, the C# engine compiled to WebAssembly with a PixiJS map. Gaps 35, 36 and 41 carry a note of the change.

## 2026-12-10: bookkeeper and clerk are one role (gap 55)

*Context:* gap 55 had given every unit five support roles, with the books kept by a bookkeeper and the rest of the office (orders, rosters, vacancies, the council's minutes, reception, dispatch) by a clerk.

> A bookkeeper is just an office worker, not very different to a clerk. Role could be "office staff" though you may have a better name.

*Outcome:* the two are merged into one role, **clerk**, which keeps the books and runs the office. "Clerk" was kept over "office staff" because it names one person, as the other roles do, and is already the plain word for an office worker. There are now four support roles. In the shoe chain plan's table of support work, the bookkeeping and office columns are added together into one "Office" column, with no change to any total (the town's is 7 full-time equivalents). The public accounting office has two clerks. The Spanish label stays *Administración*; *Contabilidad* goes.

## 2026-12-10: a history for the inspector (gap 72)

*Context:* gap 72 proposed that each building, vehicle and person keep a short log of its recent events (the last 50) from the engine's event stream, for the selection panel only: not saved with the run and not part of the books.

> Accept 72

*Outcome:* the proposal is decided as it stood. The selection panel in the user interface plan now shows a building's, vehicle's or person's recent history, and the engine plan says each event names what it concerns, so the interface can keep that history outside the run's state. Gap 73 is the only one left open.

## 2026-12-11: paid leave (gap 74)

*Context:* asked whether the GIC gives paid leave, Claude found that it doesn't: certificates are hours worked, and only Marx's fund for those unable to work covers anyone else. The scenario's full-time year of about 1,600 hours had assumed 50 weeks of work. Claude suggested crediting leave from the social fund, as sick pay is.

> Add 6 weeks of paid leave

> We'll need more shoemakers if we have leave

*Outcome:* gap 74. Every worker has 6 weeks of paid leave a year, credited at their usual hours as H, through the payout factor, not charged to the unit. Two weeks fall on the ten weekdays the units close; the other four are agreed with the council and spread over the year. A full-timer works 46 weeks, 1,472 hours, so the shoe factory needs about 42½ full-time equivalents instead of 39, and its shoemakers go from 32 to 35. The town has about 90 workers and 150 people instead of 85 and 145. Students' and teachers' leave in the school holidays is *to fill in*.

## 2026-12-11: a security roster (gap 75)

*Context:* ledpup asked why Castoriadis has the workers in a factory protect it, and suggested scheduled security staff instead. Claude found the passage in Curtis's translation ("each council being in charge of policing its own area"): Castoriadis's reason is that there are to be no "specialized bands of armed men", not that guarding is dull. Claude worked through the roster's numbers: with two on every shift, a third of the shifts are nights, so a block of four shifts can't have at most one night.

> Why could we not have security staff that are scheduled to patrol the grounds? 2 per shift perhaps and 3 shifts a day.
>
> If it's shoemakers and cleaners (etc.), we could have a security roster. Occasionally you're expected to work security. Night shifts are harder, so maybe only one in a block. For shift workers, I think it's fairly common to do 4 shifts. Each could be 8 hours long. So 3 day shifts and one night shift. Not sure of the maths on that though.

> Add the security roster too as another gap

*Outcome:* gap 75, open with a proposal. A town watch rostered from the town's workers, unarmed. Two on the morning and evening shifts and one at night, so that ledpup's block of three day shifts and one night fits: 365 such blocks and about 91 of four day shifts cover the year. A block is one 32-hour working week; each full-timer works about one week in eight on watch. The watch is a public unit, about 10 full-time equivalents, and needs about 10 more workers in the town.

## 2026-12-12: patrols of the workplaces, not a town watch (gap 75)

*Context:* gap 75 proposed a single town watch for the whole town, a public unit rostered from all its workers. Two would be on the morning and evening shifts and one at night, patrolling every building and watching the alarms of the power station and the waterworks.

> 75: it is not a town watch. It is organised by the workers' council, not a regional council. We need to make the distinction. These are not soviets. The waterworks and the power generator would likely not be in town anyway (unless rooftop solar and battery). The patrol is for the workers' buildings, not the residential houses. The shoe factory, component works and tannery may be housed close together. But tanneries have air pollutants, don't they? It may have to be isolated. The school, child care and medical centre can be housed in the same district with one patrol.

> This will be phase 1d

*Outcome:* gap 75 stays open, with a revised proposal. Patrols of the workplaces, organised by the workers' councils of the units whose buildings stand together, with no town or regional council, and the gap says how these councils differ from soviets. The homes aren't patrolled. Yes: the EU's reference document on tanning lists sulphides, ammonia, organic solvents and dust among a tannery's air emissions, and odours that bring complaints from neighbours. So the tannery stands apart, away from homes and downwind, but on the works patrol's round. One patrol covers the works (shoe factory, components works, depot) and one the public district (school, child care, medical centre, with the cooperative store). The power station and waterworks stand outside the town, and their alarms call their own workers on call. Patrols run only while the buildings stand empty. The works' night watcher also takes in the public district, where nothing runs overnight. That comes to about 9.8 full-time equivalents, as before. The patrols are support work shared by their units, booked in each unit's l, no longer a public unit. They come in at phase 1d, after the town. How far the tannery must stand from homes is *to fill in*.

## 2026-12-12: dismissal in Castoriadis (gap 47)

*Context:* gap 47 and the workers' democracy page gave "the council can dismiss" as ledpup's position, supported from the GIC and Pannekoek. Only gap 48 mentioned that Castoriadis says something similar.

> "The council can dismiss": it's true that it was my decision, taken before I had read Castoriadis, but it aligns with Castoriadis. It's in `02_Part_Two`.

*Outcome:* the decision stands, still marked as ledpup's. Gap 47 and [Workers' democracy](workers-democracy.md#the-council-can-dismiss) now quote the passage, from "Absolute Wage Equality" in Part Two of *On the Content of Socialism*, and the page says where the two differ: Castoriadis has the primary group act, not the whole unit, and offers no appeal or support while looking.

## 2026-12-12: the tannery's crew, and materials made from oil (gap 76)

*Context:* the [recipes note](shoe-chain-recipes.md#summary) found the tannery overstaffed for modern methods: about two chemical workers would do, not the scenario's five. It offered two ways out: cut the crew to two, or keep five and give them the ILO's less mechanised recipe.

> overstaffed: yes, the original data was from 1930 or 1935. Keep it overstaffed for the proof of concept. We can modernise it once I know the numbers add up. Admittedly, this causes a schism as we're using modern materials from petroleum but with staff numbers from the pre-petroleum age. Under socialism some of the oil-based products would have to be cut from the production process. Right now we're burning through the carboniferous and wrecking the planet in the process. Socialists would prefer a society that doesn't sacrifice the planet for profit.

*Outcome:* gap 76, decided. The five chemical workers and their 7,500 hours stay, with the recipes as drafted; the hours the recipes don't use are booked as waiting. Modernising the tannery and replacing materials made from oil are both listed under the shoe chain plan's later versions. On the dates, only the shoe factory's figures are the GIC's. The tannery's are Claude's illustration, and match an ILO design of 1981, so the crew is less mechanised than today's but not from before petroleum.

## 2026-12-12: cleaning is rostered work, not a role (gaps 55 and 75)

*Context:* gap 55 (2026-12-02) had given every unit a cleaner as one of its support roles, at ledpup's request for "cleaners, etc.". Gap 75 had since proposed patrols worked in turn by everyone, and made them all of phase 1d.

> Cleaner will not be a dedicated role. Phase 1d should be about rostered work. Blocks and shifts for patrols and also cleaning duty. Cleaning is to clean the shop floor (which requires at least some knowledge of the production process) but also general cleaning. Clerks, storepeople, and technical workers will be rostered on to cleaning and patrol duties.

> That includes cleaning toilets, showers, kitchen areas, etc.

*Context for the next answer:* Claude's first draft of gap 75 cited Castoriadis on rotation, and Ratgeb (Vaneigem) for "brief shifts", noting only in passing that he would leave unpleasant tasks to those who don't mind them.

> Castoriadis and Marx talk of varieties of work. But this decision also refers to Vaneigem. He admits some work will have to be done, but it will only be done by people who don't mind so much. I bet he had migrants and women in mind when he wrote that. But no, cleaning will need to be done by everyone.
>
> There will be specialists for cleaning. These work in sewage, water treatment, plumbing (to a certain extent). That's different.

*Outcome:* the cleaner's role is dropped, leaving three support roles (gap 55), and phase 1d becomes rostered work. The hours of cleaning stay as they were (5½ full-time equivalents in the town, one of them in the shoe factory), so no unit's l changes; the shoe factory has 36 shoemakers instead of 35, since everyone gives some time to cleaning. Gap 75 is now "Rostered work" and stays open for Claude's proposals: shop-floor cleaning by each unit's own workers, general cleaning in a daily round shared by units that stand together, and blocks that mix cleaning and patrols. Mixing them gives enough day shifts for ledpup's block of three days and a night, which the patrols alone didn't have. The gap gives the reasons, with Marx and Castoriadis for variety of work and Vaneigem argued against, and keeps sewage, water treatment and plumbing as trades (the water workers and the fitters). One problem is left *to decide*: the public district's few workers would be on the roster nearly one week in four.

*Context for the next answer:* Claude's summaries of the decision said "everyone", but then named only clerks, storepeople and technical workers.

> Rostered work: it's for everyone in the unit - you only listed support workers. Shoemakers too. Everyone.

*Outcome:* the summaries in the README, the shoe chain plan and gaps 55 and 75 now name the shoemakers too. No numbers change: gap 75 already counted everyone in the units on the roster.

*Context for the next answer:* ledpup asked how to prevent a person being in two places at once, and whether a shoemaker should have several roles (shoemaking, cleaning, security) or one role and an activity. Claude recommended one role, one activity at a time, and one timetable per person in which no shifts overlap.

> Data-model may help

*Context for the next answer:* gap 75 had the shop floor cleaned by "those who work there, the fitters, and anyone else once they have been shown", and the shoe chain plan had those who know the production process as the best to clean it.

> The shop floor cleaning: my intention is that everyone does it. Office workers should know how shoes are made. They can't just jump straight into it is all.

*Context for the next answer:* Claude had put being shown the shop floor into the data model, as a date on each employment, and into phase 1d's checks.

> It shouldn't affect the data model. It's more an observation rather than anything we want in code.

*Outcome:* everyone in the unit cleans its shop floor, once they have been shown how. That is an observation in gap 75, with no field and no check for it. For the double-booking, the data model gains Duty and RosteredShift, and a timetable for each person, computed from their employments, absences and rostered shifts. The 11 hours' rest between shifts is Claude's proposal in gap 75.

## 2026-12-13: equipment kept for several steps (gap 79)

*Context:* from the recipes for the shoe chain. A step freed its equipment when it ended, but lasts stay in the shoes for eleven steps, and hides stay in the drum through several. Gap 79 proposed that a step's equipment can be kept until a later step.

> 79: yes, equipment can stay for multiple steps. I guess this is another field? Do you put in the field on the recipe and say it's used for the whole recipe (each step)?

*Context for the next answer:* Claude answered that it is one new field, `until`, on the step and not the recipe, because a tanning batch is in the drum for only some of its steps.

> What if you had two pieces of equipment used on one step and they are used until different steps?

*Context for the next answer:* Claude answered that `until` belongs to each line of the step's equipment, so each piece has its own, and asked whether to record the gap as decided that way.

> Yes, record 79 as decided and update the docs.

*Outcome:* gap 79, decided. A step's equipment is a list of asset type, count and until, and a run records what it holds. In the recipes, the lasts, the drums and the tannery's horses now say until when they are kept. The horses had been listed only at the draining step, and are now taken when the hides are unloaded onto them.

## 2026-12-13: thread and laces (gap 82)

*Context:* the recipes for the shoe chain give the textile worker only about 430 hours of thread and laces a year for the shoe factory, a quarter of a full-time year. Gap 82 offered three ways out: (a) bring both in through the gate and drop the textile worker; (b) make them for the rest of the economy too, sending most out through the gate; (c) give the textile worker a second employment. Claude proposed (b).

> 82: b is good, out the gate.

*Outcome:* gap 82, decided as proposed. The textile worker keeps a full job, and nearly two-thirds of the thread and laces leave through the gate. The shoe factory takes in far fewer hours of them in the default version; the book check keeps its 2,750, so that it still gives 125,000. The amounts that leave are Claude's figures.

## 2026-12-13: the tannery's split and the lining (gap 81)

*Context:* gap 81 asked where the tannery's split should go, and what hours it should carry. Claude proposed that in phase 1 all the lining comes in through the gate and the split leaves through it, and that a step could name the by-product its hours go to.

> 81: can you find photos or a diagram of what we're talking about and save it? I don't know what lining, split, grain, flesh split, vamp are. I'm fine for things to come in from the gate to keep things simple, which is what I believe is suggested.

*Outcome:* the lining comes from the gate and the split leaves through it. The recipes note has [the words, in pictures](shoe-chain-recipes.md#the-words-in-pictures). ledpup hadn't answered on the split's hours, so that part stayed open.

*Context for the next answer:* Claude made its proposal simpler: in phase 1 the split and the leather offcuts leave through the gate with no hours, which overstates the shoe by at most about 0.01 hours a pair.

> Yes, no hours is fine if it's a tiny fraction.

*Outcome:* gap 81, decided. It is about 0.4% of the shoe's hours. The rule is kept to the split and the offcuts; a by-product with real work of its own is still costed.

## 2026-12-14: the climate, and a building's own energy (gap 80)

*Context:* recipes were the only things that used power and water, so lighting and heating a building had nowhere to go. Gap 80 proposed that each building has a daily use of its own, charged to its unit and spread with the pooled time. It said that in a cold climate heating might be a workplace's largest use.

> 80: don't use a cold climate. Use a temperate climate or even warmer. I'm guessing that most shoes are made in South-East Asia... they may prefer cooling more than heating.

> Otherwise, using the pooled time is accurate.

*Outcome:* gap 80, decided. The climate is warm temperate, with cooling and no heating at work. On where shoes are made: nearly nine pairs in ten are made in Asia, but more than half of the world's in China, then India, then Vietnam. Claude estimated the shoe factory's own use from surveys of Cambodian garment factories, where the building takes about as much power as the machines. That leaves the scenario's 2,500 hours for electricity looking too high; the book check keeps them.

## 2026-12-14: what to build first (gap 73)

*Context:* gap 73 had been open since 2026-12-07. It proposed filling in the recipes, then writing a thin slice in code: gate → tannery → shoe factory → store, with its books checked. The recipes were drafted on 2026-12-10, and what they left to settle had since been decided.

> 73: it has taken a long time to get this far, without a single line of code being written. I want to break it down into small chunks so I can see what is going on. Proposal seems okay

*Outcome:* gap 73, decided as proposed, but in small pieces. A new page, [Build steps](build-steps.md), breaks phase 1a into ten steps, each with something to run and one known answer to check it by; the next doesn't start until ledpup has looked at the last. Claude wrote step 1 the same day, the first code: the shoe factory's yearly books, converted from money to hours, which give the book's 125,000 hours for 40,000 pairs. Gaps 75 and 83 are open.

## 2026-12-14: chains, not scenarios

*Context:* the plans for shoes and for bread were called the shoe scenario and the bread scenario.

> Calling it shoe or bread scenario isn't quite right. They're more industries... got a better name?

*Context for the next answer:* Claude suggested "chain", which the plans already used, over "industry", which is too close to the GIC's "industrial branch": the shoe chain crosses several branches. "Scenario" would keep one meaning, the file a run starts from.

> yes, rename them to chain

*Outcome:* the plans are now [Shoe chain](shoe-chain.md) and [Bread chain](bread-chain.md), and the notes above use the new names too. The [glossary](glossary.md#the-simulation-only) defines chain, town and scenario. The shoe chain's page still describes the town as well; it can be split when bread comes in.

## 2026-12-18: cleaners at the start, and the councils' pace (gaps 55 and 75)

*Context:* on 2026-12-12 the cleaner's role was dropped, and gap 75 had no permanent cleaners or guards: all cleaning and patrols were rostered among everyone from the start of phase 1d.

> I was premature on cleaning, potentially security too. In capitalism, cleaning is a role someone has. This simulation is to start immediately after the revolution. We want to enable people to take on other roles. A cleaner can become a trainee shoemaker. But this is up to the OU to encourage and organise this.
>
> Maybe some cleaners who are close to retirement will just continue as a cleaner. Maybe a young person will take up a trainee role in a new field and do 50-50 for a while. Maybe some OUs will immediately take on all cleaning and security roles from day one and institute the roster.

*Outcome:* the cleaner's role is restored as one the town inherits (gap 55), and gap 75, still open, becomes "Cleaning and patrols: from inherited roles to a roster". Each unit's council decides, person by person, among three ways: a cleaner or guard carries on; splits their week with a trainee's place in another trade; or leaves the role at once, with the unit's cleaning or patrols all rostered. The roster is unchanged where it is used. Claude proposed the rest: a duty's shifts are covered first by the cleaners or guards on their usual shifts, and the roster fills what is left, so the data model needs no new field; trainees come forward to phase 1d, at a pace the scenario sets; whether the town inherits security guards is *to decide*, with the proposal that it inherits the 10 or so people the patrols need; and phase 1d's scenario uses all three ways, so that its check sees each. The shoe factory has 35 shoemakers and a cleaner until its cleaning is rostered, then 36 shoemakers.

## 2026-12-21: who works on which crate, and the five-day week (gaps 44 and 57)

*Context:* [build step](build-steps.md) 5b ran a week at the shoe factory. A free step always went to the free person with the lowest id (gap 57), so the first shoemaker spent 28 hours of the week on crates and the last full-timer 40 minutes. Claude asked whether to share the work more evenly, and whether one or two people should work all five days, since the factory's year came to 676 hours less than the book's 62,500.

> share the work more evenly between the shoemakers. some working a 5-day week is fine.

*Outcome:* a step now goes to the free person who has spent the least of their time on crates. It goes by share of their time, not by minutes, so part-timers aren't loaded with work to catch up. Each four-day shoemaker now spends 18 to 19 hours of the week on crates. Two shoemakers, chosen by Claude, work all five days, which brings the year to 62,560 hours.

---

[↑ Plans](README.md) · [Gaps in the brief](gaps-in-the-brief.md)
