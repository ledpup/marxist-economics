[↑ Notes and research](../README.md#on-workers-councils-and-the-economics-of-a-self-managed-society)

---

# The political model of *Workers' Councils and the Economics of a Self-Managed Society*

A guide to Cornelius Castoriadis's design for a society run by workers' councils, drawn out of *[Workers' Councils and the Economics of a Self-Managed Society](../Documents/Workers_Councils_and_the_Economics_of_a_Self-Managed_Society.md)* (written 1957; Solidarity's English version 1972) without the polemic. It is the companion of the economic-model notes on the [*Fundamental Principles*](fundamental-principles-economic-model.md) and on [*Towards a New Socialism*](towards-a-new-socialism-economic-model.md) (TNS), but the text's strength is its institutions, not its economics, so the institutions come first. The note lists every assembly and council with the numbers Castoriadis gives, draws them in six new diagrams, asks whether his peasant councils still matter (in Australia and in the world), sets out the planning chapters, including the technical coefficients and intermediate targets, and compares his direct democracy with TNS's.

This is a research note by Claude (Opus 5.5), written from a brief by ledpup. Points marked *my reading*, *my calculation*, *my formalisation* or *my illustration* are interpretation, arithmetic or construction, not something the text says. Quotations keep the source's American spelling.

## Summary

- **The proposal in one paragraph.** Power belongs to the people who work, organised where they work. Every enterprise has a **General Assembly** of everyone who works there, which is sovereign over the enterprise, and a **Factory Council** of delegates from its shops and offices, who stay at their jobs and can be recalled at any time. Peasants form **Rural Communes** with the same pair of bodies; shopkeepers, artisans and professionals form **associations or cooperatives**. The general assemblies elect delegates to a **Central Assembly of Delegates** (1,000–2,000 for France), which elects a **Central Council** of a few dozen. That network is "all that is left of 'the State'". A **plan factory**, run by its own workers, computes what each proposed plan would mean for every sector and every person; the general assemblies choose between plans by simple majority. Wages are absolutely equal, prices of consumer goods are set at their labour value, and consumers decide what is made within the share of the product the vote gives to private consumption.
- **There are two levels of sovereignty and only two:** the workplace assembly and the Central Assembly. Every other body coordinates (branch and chain committees, regional federations, local councils) or carries out (the plan factory, the former government departments). See [The institutions](#the-institutions) and figures 1–4.
- **The economics is thin.** Castoriadis takes equal wages and labour-value prices as given and calls the means of payment "wages" and "money". He never says whether the tokens can be transferred, lent, or kept indefinitely, and his own design needs them to pass between the socialised sector, the Rural Communes and private shopkeepers, which is where a token starts working as money. ledpup calls this the text's biggest weakness; [Money, wages and value](#money-wages-and-value) sets out what is and isn't said.
- **The planning chapters are the economic model.** A plan has "initial conditions", "ultimate targets" and "intermediate targets"; a computer holding a Leontief matrix of "technical coefficients" turns any set of ultimate targets into intermediate targets by solving simultaneous equations. **A technical coefficient is not an intermediate target:** the coefficient is a fixed property of a technique (coal per ton of steel); the intermediate targets are the unknowns the equations solve for (how much coal and steel must be made, in all, to deliver the final goods). See [Technical coefficients and intermediate targets](#technical-coefficients-and-intermediate-targets).
- **Much of TNS is already here, 36 years earlier:** Leontief's input–output equations solved by computer, labour time as the unit of account, equal pay for an hour's work, labour-value prices corrected by adjusting output, a popular vote on the split between consumption and investment, and television to bring the whole population into a decision. The point of departure is who decides. In Castoriadis the plan starts in the workplace assemblies and the planning body decides nothing; in TNS a single public owner, Planning, holds and allocates the means of production under juries drawn by lot. See [Planning compared with TNS](#planning-compared-with-tns) and [Direct democracy](#direct-democracy).
- **Peasants:** there are still hundreds of millions of small farms (84 % of the world's 608 million farms are under 2 hectares), and agriculture is still a quarter of the world's employment, but in rich countries the peasantry has gone, and Australia never had one. Most of those still called peasants are, in Henry Bernstein's term, "classes of labour" who live partly by selling their labour power. For Australia, Castoriadis's other category, associations of small owners who work their own means of production, fits farmers better than the Rural Commune does. See [The peasant council today](#the-peasant-council-today).

## Which chapters to read

The single file has no chapter folder; links go to its sections.

### The model

| Chapter | What it adds |
| --- | --- |
| [3. Basic Principles of Socialist Society](../Documents/Workers_Councils_and_the_Economics_of_a_Self-Managed_Society.md#3-basic-principles-of-socialist-society) | Councils based on the workplace; democracy as deciding "in full knowledge of the relevant facts"; direct democracy; centralisation without a separate apparatus; the two-way flow of information. The political core. |
| [4. Socialism and the Transformation of Work](../Documents/Workers_Councils_and_the_Economics_of_a_Self-Managed_Society.md#4-socialism-and-the-transformation-of-work), the end | Solidarity's three summary boxes: [the Factory Council](../Documents/Workers_Councils_and_the_Economics_of_a_Self-Managed_Society.md#1-the-factory-council), [the General Assembly](../Documents/Workers_Councils_and_the_Economics_of_a_Self-Managed_Society.md#2-the-general-assembly), [the Central Assembly of Delegates](../Documents/Workers_Councils_and_the_Economics_of_a_Self-Managed_Society.md#3-the-central-assembly-of-delegates). The opening pages also abolish norms and institute "complete equality in wages". |
| [5. Workers' Management: The Factory](../Documents/Workers_Councils_and_the_Economics_of_a_Self-Managed_Society.md#5-workers-management-the-factory) | Which management functions disappear (coercive), shrink (administrative), are shared (technical) or change (managerial); the [Factory Council and General Assembly](../Documents/Workers_Councils_and_the_Economics_of_a_Self-Managed_Society.md#b-institutions) with their numbers. |
| [6. The Content of Workers' Management at Factory Level](../Documents/Workers_Councils_and_the_Economics_of_a_Self-Managed_Society.md#6-the-content-of-workers-management-at-factory-level) | What an enterprise decides for itself (how to meet its target) and what it can't (the target, the means); horizontal and vertical cooperation between councils. |
| [7. General Problems of Socialist Economy](../Documents/Workers_Councils_and_the_Economics_of_a_Self-Managed_Society.md#7-general-problems-of-socialist-economy) | The economic model: the plan factory, technical coefficients, consumer goods, money and value, wage equality, the fundamental decision and how a plan is voted. |
| [8. The Management of the Economy](../Documents/Workers_Councils_and_the_Economics_of_a_Self-Managed_Society.md#8-the-management-of-the-economy) | The plan as a starting point, revised daily. |
| [9. The Management of Society](../Documents/Workers_Councils_and_the_Economics_of_a_Self-Managed_Society.md#9-the-management-of-society) | The councils for everyone else (small enterprises, peasants, services, petty trades); local and regional councils; government departments as enterprises; the Central Assembly and its Council; the army, justice, parties and political freedom. The political model in full. |
| [10. Problems of the Transition](../Documents/Workers_Councils_and_the_Economics_of_a_Self-Managed_Society.md#10-problems-of-the-transition), the end | The nine measures the councils "could only" take in their first weeks. |

### Diagnosis and polemic (skip for the model)

| Chapter | What it is |
| --- | --- |
| [0. Our Preface](../Documents/Workers_Councils_and_the_Economics_of_a_Self-Managed_Society.md#0-our-preface-by-solidarity-group-london-march-1972) | Solidarity's 1972 introduction. Worth reading for two admissions: the diagrams are Solidarity's, not Castoriadis's, and women working at home "will be grossly under-represented in the various schemes the pamphlet envisages". |
| [1. Introduction](../Documents/Workers_Councils_and_the_Economics_of_a_Self-Managed_Society.md#1-introduction), [2. The Crisis of Capitalism](../Documents/Workers_Councils_and_the_Economics_of_a_Self-Managed_Society.md#2-the-crisis-of-capitalism) | Order-givers and order-takers; capitalism's crisis as a crisis in production. |
| 4, to the boxes | Capitalist technology; Castoriadis against Marx's "realm of necessity". |
| 10, to the measures | Against Trotskyist "transitional societies". |

## The text and its two translations

The pamphlet is Solidarity's (Maurice Brinton's) "close (but not always literal)" translation of the second part of "[Sur le contenu du socialisme](https://www.marxists.org/archive/castoriadis/1957/socialism-2.htm)", *Socialisme ou Barbarie* 22 (July 1957), signed P. Chaulieu. Solidarity shortened it, added headings, footnotes and the diagrams ([note s2](../Documents/Workers_Councils_and_the_Economics_of_a_Self-Managed_Society.md)). The repository also has David Ames Curtis's fuller translation of the same article, [*On the Content of Socialism*, Part Two](../Documents/On_the_Content_of_Socialism.md#part-two). For a political model the differences matter, because several of Solidarity's changes soften the text where it is hardest:

| Point | Solidarity (1972) | Curtis (1988) |
| --- | --- | --- |
| The Central Council | "a Central Council" | "a central council, called 'the government'" ([The Management of Society](../Documents/On_the_Content_of_Socialism.md#the-management-of-society)) |
| Who elects the Central Assembly | "elected directly by the local General Assemblies of various factories and offices" | "elected directly by the general assemblies of the grass-roots organs (or by larger geographical or federated groups of these organs, enterprises, rural communes, etc.)" ([The Central Power](../Documents/On_the_Content_of_Socialism.md#the-central-power-the-assembly-and-the-governmental-council)) |
| Local geographical councils | collaborate with the Workers' Councils, "which alone however would embody the new power *in production*" | collaborate with the councils of producers, "which alone represent the seat of power" ([Universal Form of Organization](../Documents/On_the_Content_of_Socialism.md#the-councils-universal-form-of-organization-for-social-activities)) |
| Local police | not mentioned | local councils take over "the direct application of 'policing' powers (by detachments of armed workers assigned in rotation)" |
| What peasants receive | "given credits" | "given amounts of money" ([Exclusive and Exhaustive Form](../Documents/On_the_Content_of_Socialism.md#the-councils-exclusive-and-exhaustive-form-of-organization-for-the-whole-population)) |
| A worker a group won't work with | must "seek entry into one of many other primary groups" | must get accepted by another group "or else to remain jobless" ([Absolute Wage Equality](../Documents/On_the_Content_of_Socialism.md#absolute-wage-equality)) |
| Labour value | "the only rational basis for any kind of social accountancy" | the same, and "the foundation for calculating profitability in the sphere of socialist production" ([Money, Prices, Wages, and Value](../Documents/On_the_Content_of_Socialism.md#money-prices-wages-and-value)) |
| Parties | not said | "the councils will have to decide whether they consider the general orientation of this or that party compatible with the make-up of the new society, and therefore whether such parties will be allowed to function on a legal basis" ([The "State," "Parties," and "Politics"](../Documents/On_the_Content_of_Socialism.md#the-state-parties-and-politics)) |
| The revolutionary organisation | "a libertarian socialist organization" | "a working-class socialist party" |
| Bureaucratic organisations | the revolutionary tendency "will struggle for all light to be shed on" them | "it will struggle to outlaw organizations propagating such aims" ([Freedom and the Dictatorship of the Proletariat](../Documents/On_the_Content_of_Socialism.md#freedom-and-the-dictatorship-of-the-proletariat)) |
| The heading of 9 f | "Freedom and Workers' Power"; "working class power" | "Freedom and the Dictatorship of the Proletariat" |

Where the two differ, this note says so. Quotations are from Solidarity's version unless marked as Curtis's. Adam Buick made the same point about the market passages in 1972–73, comparing Brinton with the French; the [reception note](castoriadis-workers-councils-reception.md#the-spgb-adam-buick-solidarity-the-market-and-marx-c-1973) checks his list against Curtis.

## Terms

| Term | Meaning in the text |
| --- | --- |
| Order-givers and order-takers (*dirigeants*, *exécutants*) | The division Castoriadis puts at the root of modern exploitation, East and West. Socialism is its "immediate abolition" ([3](../Documents/Workers_Councils_and_the_Economics_of_a_Self-Managed_Society.md#3-basic-principles-of-socialist-society)). |
| Bureaucratic capitalism | The USSR and its satellites: "the bureaucracy replaced the private owners of capital and 'the plan' took the place of the 'free market'" ([1](../Documents/Workers_Councils_and_the_Economics_of_a_Self-Managed_Society.md#1-introduction)). |
| Autonomy | "the conscious management by people of their own lives"; above all in work, since "A purely political autonomy would be meaningless" ([4](../Documents/Workers_Councils_and_the_Economics_of_a_Self-Managed_Society.md#4-socialism-and-the-transformation-of-work)). |
| Workers' management | Not supervision of managers by workers, but "the abolition of any separate managerial apparatus" ([4](../Documents/Workers_Councils_and_the_Economics_of_a_Self-Managed_Society.md#4-socialism-and-the-transformation-of-work)). |
| In full knowledge of the relevant facts | Engels's phrase, the test of real democracy: "In these few words … lies the whole problem of democracy" ([3 a](../Documents/Workers_Councils_and_the_Economics_of_a_Self-Managed_Society.md#a-institutions-that-people-can-understand-and-control)). |
| Direct democracy | Deciding for oneself, in "organic" units whose members share a milieu ([3 b](../Documents/Workers_Councils_and_the_Economics_of_a_Self-Managed_Society.md#b-direct-democracy-and-centralization)). |
| Primary group | A team of workers who work together; disciplines itself ([5](../Documents/Workers_Councils_and_the_Economics_of_a_Self-Managed_Society.md#a-functions)). Taken from industrial sociology. |
| Delegate | Elected, revocable at any time, stays at work, reports back. "No one makes a profession out of 'representing' others" ([4, box 3](../Documents/Workers_Councils_and_the_Economics_of_a_Self-Managed_Society.md#3-the-central-assembly-of-delegates)). |
| Horizontal and vertical cooperation | Between councils of one branch of industry, and between councils of successive stages of one process ([6 b](../Documents/Workers_Councils_and_the_Economics_of_a_Self-Managed_Society.md#b-subsequent-possibilities)). Solidarity's Factory Council box uses the words differently; see [Corrections and slips](#corrections-and-slips). |
| Plan factory | The enterprise that computes plans; it decides nothing but its own work ([7 b](../Documents/Workers_Councils_and_the_Economics_of_a_Self-Managed_Society.md#b-the-plan-factory)). |
| Initial conditions, ultimate targets, intermediate targets | What a plan starts with, what it aims at, and the intermediate products needed to get from one to the other ([7 b](../Documents/Workers_Councils_and_the_Economics_of_a_Self-Managed_Society.md#b-the-plan-factory)). |
| Current technical coefficient, technical coefficient of capital | Input per unit of output (coal per ton of steel); equipment per unit of capacity ([7 b](../Documents/Workers_Councils_and_the_Economics_of_a_Self-Managed_Society.md#b-the-plan-factory)). |
| Consumer sovereignty | Consumers, not the plan, decide what consumer goods are made ([7 c](../Documents/Workers_Councils_and_the_Economics_of_a_Self-Managed_Society.md#c-consumer-goods)). |
| Normal price | "the monetary expression of labor value" ([7 d](../Documents/Workers_Councils_and_the_Economics_of_a_Self-Managed_Society.md#d-money-wages-value)). |
| Token, wages, money | What people receive "in return for what they put into society" ([7 d](../Documents/Workers_Councils_and_the_Economics_of_a_Self-Managed_Society.md#d-money-wages-value)). |
| The fundamental decision | How much time to work, and how to split the product between private consumption, public consumption and investment ([7 f](../Documents/Workers_Councils_and_the_Economics_of_a_Self-Managed_Society.md#f-the-fundamental-decision)). |
| Industrial organisation | Turning government departments into enterprises run by their own workers' councils ([9 c](../Documents/Workers_Councils_and_the_Economics_of_a_Self-Managed_Society.md#c-industrial-organization-of-state-functions)). |
| Socialism, communism | Socialism is "the only transitional society between a regime of exploitation and communism"; communism supposes "total abundance – and human beings of a totally different kind" ([10](../Documents/Workers_Councils_and_the_Economics_of_a_Self-Managed_Society.md#10-problems-of-the-transition)). |

## The institutions

### Every body in the text

**At the workplace** ([4](../Documents/Workers_Councils_and_the_Economics_of_a_Self-Managed_Society.md#1-the-factory-council), [5 b](../Documents/Workers_Councils_and_the_Economics_of_a_Self-Managed_Society.md#b-institutions), [6 a](../Documents/Workers_Councils_and_the_Economics_of_a_Self-Managed_Society.md#a-immediate-content)):

| Body | Who sits in it, and how chosen | Size and sittings | Powers | Answers to |
| --- | --- | --- | --- | --- |
| Primary group | The workers of one team | Not given | Disciplines itself; grants "momentary authority" to one of its own for a job; can ask a member to leave | Its shop |
| Shop, department or office | Everyone in it. Offices become "workshops" like any other; technical departments decide methods jointly with the shop that will use them | Not given | Organises its own work; settles routine matters with other shops "through direct contacts"; bigger ones at "meetings of delegates (or by joint gatherings of workers) of two or more shops" | The General Assembly |
| **Factory Council** | Delegates of the shops, departments and offices, "elected and instantly revocable"; most stay at their jobs, "a rotating minority would ensure continuity" | 1 delegate per 100–200 workers; "30-50 people" for 5,000–10,000; meets "1 or 2 half-days each week" | Coordinates the shops; relations with other enterprises and "the outside world"; decides how to meet the target with the means the plan allocates; organises work; eventually changes the means of production. "Not a new managerial apparatus" but "a 'local headquarters'" | The General Assembly, which ratifies "all but routine decisions"; each delegate to the shop that elected them |
| **General Assembly** of the enterprise | "All those who work in a given enterprise (manual workers, office workers, technicians, etc.)" | Meets "say, 2 days a month" (box) or "one or two days each month" (text), or when a set number of workers, shops or delegates ask | "Highest decision-making body for all problems relating to the factory as a whole"; can "question, challenge, amend, reject or endorse any decision taken by the Council"; sets questions for the Council; elects Central Assembly delegates; votes on the plan; "ultimate sovereign authorities for all political decisions" (9 d) | Itself |

**For everyone not in a large enterprise** ([9 a](../Documents/Workers_Councils_and_the_Economics_of_a_Self-Managed_Society.md#a-the-councils-an-adequate-organization-for-the-whole-population)):

| Body | Who sits in it | Powers and duties |
| --- | --- | --- |
| Grouping of small enterprises | People in small workplaces, grouped "if only to ensure them their full democratic and representational rights", by "some compromise between considerations of geographical proximity and considerations of industrial integration" | Representation. Castoriadis thinks the problem "isn't very important", since few people work in small enterprises |
| Service workers | "from postmen to workers in entertainment" | Organise as industry does |
| **Rural Commune**: its General Assembly of peasants and its **Peasant Council** | Peasants of "geographical or cultural units", communes "comprising approximately equal populations". Each has "the status of an enterprise"; the assembly is its "sovereign organism", the council its "representational unit" | Local self-administration; decides "when or if" to form producers' cooperatives; deals with the central administration (Curtis: is "responsible to the government"), undertaking to deliver produce "in exchange for given credits or given amounts of the means of production", and shares these out among its members. No forced collectivisation |
| **Association or cooperative** of petty trades and professions | "shop-keepers, cobblers, hairdressers, doctors, tailors, etc." | "at one-and-the-same-time … their representative political organs and their responsible units in relation to the management of the economy"; industry supplies the cooperative, which distributes to its members. Castoriadis admits these are weaker than workplace councils, being "based on a rather narrow community of interests" |

**Coordinating bodies** ([6 b](../Documents/Workers_Councils_and_the_Economics_of_a_Self-Managed_Society.md#b-subsequent-possibilities), [9](../Documents/Workers_Councils_and_the_Economics_of_a_Self-Managed_Society.md#9-the-management-of-society), [9 b](../Documents/Workers_Councils_and_the_Economics_of_a_Self-Managed_Society.md#b-the-councils-and-social-life)):

| Body | Made up of | Job |
| --- | --- | --- |
| Branch committees (horizontal cooperation) | "Committees of Factory Council representatives (or wider conferences of producers)" of one branch: textiles, chemicals, building, engineering, electricity | "Choosing and popularizing the best methods, and rationalizing and extending their use" |
| Chain committees (vertical cooperation) | The same, for "the different stages of a productive process (steel industry, machine tool industry and engineering industry, for instance)" | Bringing together "those who make, and … those who utilize, equipment" so users shape the design of their tools |
| Industrial councils | "delegates from various places of work" | The general name for the above (9) |
| Local (geographical) councils, "Soviets" | "directly representing both the inhabitants of a given area and the enterprises in the area", where home and work are far apart | "collateral" institutions "in charge of local affairs"; no power in production |
| Regional federations, Regional Councils | "of Workers' Councils or of Rural Communes" | Coordinate them regionally; run "activities best tackled at such a level"; hear appeals; integrate the militia and its "heavier armament" |
| Federation of Workers' Councils, Council Administration | Named once ([3 b](../Documents/Workers_Councils_and_the_Economics_of_a_Self-Managed_Society.md#b-direct-democracy-and-centralization)) as "carefully defined and circumscribed authority" | Not described further. *My reading:* the Federation is the whole network, and the Administration the Central Council or the public enterprises below |

**The centre** ([9 d](../Documents/Workers_Councils_and_the_Economics_of_a_Self-Managed_Society.md#d-the-central-assembly-and-its-council)):

| Body | Who sits in it | Size and sittings | Powers | Answers to |
| --- | --- | --- | --- | --- |
| **Central Assembly of Delegates** | Delegates "elected directly by the local General Assemblies" of enterprises, Rural Communes and professional groupings (Curtis adds: or by "larger geographical or federated groups"); revocable at all times; "They would remain at work" | 1,000–2,000 for France, "one delegate per 10,000 or 20,000 workers" (note 30); meets "twice a week, or during one week of each month"; reports back "perhaps once a month" | Coordinates the economy where the plan doesn't settle things, and initiates amendments to it; coordinates non-economic activities; prepares and clarifies questions before "popular decision", since asking people to decide without that "would often be a mystification"; makes decisions that can't wait "(even if such a decision is subsequently reversed by the population)"; sets procedural rules guaranteeing individual rights; hears appeals; controls any central military units | The general assemblies, which can recall their delegates |
| **Central Council** ("the government" in Curtis) | Elected by the Central Assembly "from within their own ranks – or would appoint to act in rotation"; Solidarity's box: groups of members in rotation, "all members being involved at some state [stage] or other" | "perhaps composed of a few dozen members" | "restricted to preparing the work of the Central Assembly of Delegates, to deputizing for it when it was not in session, and to convening the Assembly urgently" | The Central Assembly, which can rescind its decisions and dissolve it |

**What remains of the state** ([9 c](../Documents/Workers_Councils_and_the_Economics_of_a_Self-Managed_Society.md#c-industrial-organization-of-state-functions), [9 d](../Documents/Workers_Councils_and_the_Economics_of_a_Self-Managed_Society.md#d-the-central-assembly-and-its-council)):

| Body | How it works |
| --- | --- |
| Public enterprises (the old government departments) | Turned into "'enterprises' having the same status as any other enterprise", managed by their own workers' councils, confined to "the tasks allotted to them by the representative institutions of society". Public servants are not elected: "they are specialized workers, whom one could no more 'elect' than one would elect electricians or doctors". Includes public works, transport, communications, finance, foreign trade, "probably" education, and the plan factory |
| Plan factory | An enterprise of this kind; see [The plan factory](#the-plan-factory) |
| Courts | "Each Council might act as a 'lower court'", with appeal to the Regional Councils or the Central Assembly. "There would be no question of a 'penal code' or of prisons" |
| Militia | "non-permanent, territorially-based", made up of the workers of each workplace and commune, "each Council being in charge of its own area"; regional groupings for heavier arms; if necessary, central units from each council's contingent "under the control of the Central Assembly" |
| A General Assembly of the whole population | Possible "if society felt it to be necessary": "Radio-television could easily link up a vast number of General Assemblies" |

### The numbers

| Level | Ratio | Castoriadis's example | *My calculation* |
| --- | --- | --- | --- |
| Shop to Factory Council | 1 delegate per 100–200 workers | 30–50 for 5,000–10,000 | 5,000 ÷ 100 = 50; 10,000 ÷ 200 = 50. His 30–50 lies within the range his ratio allows (25–100) |
| Assembly to Central Assembly | 1 per 10,000–20,000 workers | 1,000–2,000 for France | His figures imply a workforce of 20 million, about the size of France's then (*unverified*). For Australia today (about 14.5–15 million employed), 725–1,500 delegates |
| Central Assembly to Central Council | not given | "a few dozen" | |

Two consequences the text doesn't draw (*my reading*):

- **Most workplaces are too small to elect a delegate.** At one delegate per 10,000–20,000 workers, even an enterprise of 10,000 elects one at most, and a factory of 500 is a twentieth to a fortieth of a delegate. So for most people there is a step between their assembly and the centre: the "grouping" of small enterprises, or Curtis's "larger geographical or federated groups". Either the assemblies of a grouping vote jointly for one delegate, or they elect delegates to a grouping that elects in turn. The second puts back the tier of indirect election that TNS blames for the soviets' slide into one-party rule (see [What each answers the other](#what-each-answers-the-other)).
- **Democracy has a cost in labour time.** A General Assembly of one or two days a month takes about 5–10 % of everyone's working days (1–2 of about 21). Factory Council delegates give 10–20 % of their week; Central Assembly delegates 25–40 % (one week a month, or two days a week), while "remaining at work" for the rest. The text never says whether these hours are paid like other work; under equal hourly wages it would follow that they are. For a labour-time model this is a real line in the accounts.

### Who can overturn whom

| Body | Can be overruled or removed by |
| --- | --- |
| A delegate to the Factory Council | The shop or office that elected them, at any time |
| The Factory Council | The General Assembly, which must ratify all but routine decisions |
| A delegate to the Central Assembly | The general assembly that elected them, at any time |
| The Central Council | The Central Assembly: its decisions "could immediately be rescinded"; it can be dissolved |
| The Central Assembly | The local councils and assemblies, if it exceeds its jurisdiction, "up to and including the revocation of their delegates"; finally "the population would be armed" |
| Everyone | Nobody, if they let it happen: "if the Central Assembly allowed its Council to exceed its rights – or, if members of local Assemblies allowed their delegates … to exceed their authority – nothing could be done. The population *can* only exercise political power if it *wants* to." |

### Diagrams

Solidarity's two diagrams ([Basic units 1](../Documents/workers_councils_and_the_economics_of_a_self-managed_society/figures/001.png), [Basic units 2](../Documents/workers_councils_and_the_economics_of_a_self-managed_society/figures/002.png)) show the three kinds of base unit, each with a council and a general assembly, and arrows up to the Central Assembly and its Council. They leave out the branch and chain committees, the regional and local councils, the plan factory, the public enterprises, the courts and the militia, and they don't say what any arrow means. The figures below are new; the `.dot` file beside each SVG in [workers-councils-political-model/](workers-councils-political-model/) is its source, rendered with Graphviz (`dot -Tsvg <file>.dot -o <file>.svg`).

**Figure 1. Who elects whom.** Arrows run from those who choose to those chosen. The dashed arrows are links the text leaves vague: how a Peasant Council or an association's council is chosen, and how small enterprises vote.

![Who elects whom: base units, their general assemblies and councils, the Central Assembly and the Central Council](workers-councils-political-model/figure-1-who-elects-whom.svg)

**Figure 2. Inside one enterprise.** Every section sends delegates to the Factory Council; everyone sits in the General Assembly. The Assembly, not the Council, elects the enterprise's delegate to the centre.

![Inside an enterprise: primary groups in shops, office and technical department; the Factory Council; the General Assembly](workers-councils-political-model/figure-2-inside-an-enterprise.svg)

**Figure 3. Branches and chains.** Horizontal cooperation joins the councils of one branch; vertical cooperation joins the stages of one chain, so that the makers and users of equipment design it together. Both feed the plan factory with coefficients and stocks.

![Horizontal cooperation within the steel, machine-tool and engineering branches; vertical cooperation along the chain; the plan factory](workers-councils-political-model/figure-3-branches-and-chains.svg)

**Figure 4. What is left of the state,** at three levels: local, regional and central. Administration, justice and defence each rise through the same levels; the former government departments are enterprises that carry out the centre's tasks.

![Administration, justice and defence at local, regional and central level, with the public enterprises](workers-councils-political-model/figure-4-local-regional-central.svg)

Figure 5, the plan cycle, is in [How a plan is made](#how-a-plan-is-made); figure 6, Castoriadis set beside TNS, is in [Direct democracy](#direct-democracy).

### People without a workplace

*My reading.* A constituency built on the workplace leaves out everyone who has none: retired people, the unemployed, students, children, disabled people who can't work, and people caring for others at home. The text has no place for them except the local geographical councils, which are "collateral" and have no power in production, and the whole-population television assembly, which is offered only "if society felt it to be necessary". Solidarity saw part of this in 1972: "as long as millions of women have to stay at home they will be grossly under-represented", and it rejected both treating housework as an "industry" and vesting "all authority … in locality-based units" ([Preface](../Documents/Workers_Councils_and_the_Economics_of_a_Self-Managed_Society.md#0-our-preface-by-solidarity-group-london-march-1972)). Curtis's translation adds a sharper edge: a worker no primary group will accept may "remain jobless", and so, in this design, without a vote in the assembly of a workplace. TNS, whatever its other gaps, gives every citizen the same vote.

## The peasant council today

### What Castoriadis meant

He wrote for France in 1957, where "more than a quarter" of the working population was in agriculture in 1954 ([*Économie et statistique*, 1992](https://ideas.repec.org/a/prs/ecstat/estat_0336-1454_1992_num_254_1_5661.html)). His argument is against the Bolsheviks' experience, not for the peasant way of life: the "peasant nightmare" of the left comes from Russia in 1921 and forced collectivisation after 1929, and a modern peasant dependent on the towns for "petrol, electricity, fertilizers, threshing machines and spare parts" would have "no cause to quarrel" with an administration that supplied them ([9 a](../Documents/Workers_Councils_and_the_Economics_of_a_Self-Managed_Society.md#a-the-councils-an-adequate-organization-for-the-whole-population)). So peasants keep their land, organise in Rural Communes, and trade produce for credits and means of production. Note 25 admits that uniform prices would leave "differential incomes" between good and poor land, to be narrowed by taxing richer communes. And 9 f allows, if the revolution is in trouble, that "the proletariat might have to allow a smaller voice to the Peasants Councils than to other Councils". That is the rule of the Soviet constitution of 1918, which gave the towns one deputy per 25,000 voters and the provinces one per 125,000 inhabitants ([Article 25](https://www.marxists.org/history/ussr/government/constitution/1918/article3.htm)), though Castoriadis doesn't say so.

### Are there still peasants?

Yes, in large numbers, though not where ledpup lives.

- **Agriculture is a quarter of the world's employment.** FAOSTAT counts 916 million people working in agriculture, forestry and fishing in 2023, 26.1 % of all employment: 46 % in Africa, 5 % in Europe ([FAO, employment indicators 2000–2023](https://www.fao.org/statistics/highlights-archive/highlights-detail/employment-indicators-2000-2023-%28july-2025-update%29/en)).
- **Most farms are small family farms.** There are more than 608 million farms; over 90 % are family farms; 84 % are smaller than 2 hectares, and these work about 12 % of the farmland and produce about a third of the world's food ([Lowder, Sánchez and Bertini, 2021; FAO summary](https://www.fao.org/newsroom/detail/small-family-farmers-produce-a-third-of-the-world-s-food/en)).
- **Wage work is far from universal.** In sub-Saharan Africa, wage and salaried workers were 22.3 % of employment in 2025 ([World Bank, ILO modelled estimate](https://data.worldbank.org/indicator/SL.EMP.WORK.ZS)). Worldwide the share is roughly half (*unverified*: I didn't get the world aggregate itself).
- **Peasants organise as peasants.** La Vía Campesina claims to represent about 200 million farmers ([Wikipedia](https://en.wikipedia.org/wiki/Via_Campesina)). In 2018 the UN General Assembly adopted the Declaration on the Rights of Peasants and Other People Working in Rural Areas by 121 votes to 8, with 54 abstentions; Australia was one of the eight against ([Wikipedia](https://en.wikipedia.org/wiki/United_Nations_Declaration_on_the_Rights_of_Peasants)).

### Have they become workers?

Partly, and the scholarly debate is about exactly ledpup's question.

- **"The death of the peasantry."** Eric Hobsbawm called it the most dramatic social change of the twentieth century's second half: the end of the class that "had formed the majority of the human race throughout recorded history" (*The Age of Extremes*, 1994, as quoted by [Bernstein](https://d.lib.msu.edu/tran/488)). In Europe, North America and Australasia that is simply true.
- **"Classes of labour."** Henry Bernstein ("Farewells to the Peasantry", 2003; *Class Dynamics of Agrarian Change*, 2010) argues that most people still called peasants are not a separate class at all. Following Lenin's account of differentiation, they split three ways: a few become capitalist farmers who employ labour; some are stable petty commodity producers; and the poor farmers "whose reproduction is secured principally by selling their labour" belong to the "classes of labour", combining a plot with wage work, migration and petty trade ([summary in Bernstein's Yale paper](https://agrarianstudies.macmillan.yale.edu/sites/default/files/files/colloqpapers/20bernstein.pdf); [O'Laughlin's discussion](https://fenix.iseg.ulisboa.pt/downloadFile/1688983004255214/OLAUGHLIN%20Bernstein%20Puzzle.pdf)). I have relied on these summaries, not the books.

So, *my reading*: almost nobody can now live outside the market, which was ledpup's test; but hundreds of millions still hold land and work it with their families, and many of them also sell their labour. The line Castoriadis drew between workers and peasants now runs through households.

### What this means for the model

*My reading.*

- **The category that matters is not "peasant" but "people who work their own means of production".** That is what makes Castoriadis treat peasants and petty traders differently from workers: they own something, so they can't simply join a workplace assembly, and he won't expropriate them by force. The same category today includes family farmers, owner-drivers, tradespeople and independent contractors.
- **For much of the Global South, the Rural Commune fits better than in 1957 France:** a territorial assembly of the households of a village or district, with its own council, dealing with the rest of the economy as a body. Bernstein's point cuts against it, though: members of one commune would include employers, petty producers and part-time wage workers, and the commune's assembly would have to contain those divisions.
- **For Australia, the Rural Commune has nothing to attach to.** Australia never had a peasantry in the European sense: farming was commercial from the start, and the colonial "free selection" acts of the 1860s, meant to create a class of small farmers, were widely judged failures by the 1880s, with many selectors having to leave their blocks to work for wages ([Wikipedia, Selection](https://en.wikipedia.org/wiki/Selection_(Australian_history))). Today agriculture employs about 285,600 people, 1.7 % of employment ([ABARES](https://www.agriculture.gov.au/abares/research-topics/agricultural-workforce/at-a-glance)), in about 87,800 agricultural businesses, over 95 % of them family owned ([NFF farm facts](https://nff.org.au/initiatives/resources/farm-facts/)). In Castoriadis's scheme the wage workers on large farms would form workers' councils like any others, and the family farms would be his second category: an association or cooperative of owners, supplied as a body and represented as a body. Independent contractors, 1.1 million or 7.6 % of employed people in August 2025 ([ABS, Working arrangements](https://www.abs.gov.au/statistics/labour/earnings-and-working-conditions/working-arrangements/aug-2025)), outnumber farmers several times over, and the gig workers among them are formally owners but sell what is in practice their labour power. They are the modern case Castoriadis's "petty trades" anticipate.
- **What the text can't address:** Aboriginal and Torres Strait Islander land and communities, which are neither peasant communes nor enterprises, and whose claims rest on something other than work.

## Planning and the supply chain

These chapters ([7](../Documents/Workers_Councils_and_the_Economics_of_a_Self-Managed_Society.md#7-general-problems-of-socialist-economy) and [8](../Documents/Workers_Councils_and_the_Economics_of_a_Self-Managed_Society.md#8-the-management-of-the-economy)) are the counterpart of the economic-model chapters of the GIC and TNS.

### Why planning needs simplifying

The plan can't be "just political": workers' management of the economy "will only be possible if the fundamental decisions have been enormously simplified", boiled down to propositions that are "few in number", "easy to grasp", and that "summarize reality without distortion or mystification" ([7 a](../Documents/Workers_Councils_and_the_Economics_of_a_Self-Managed_Society.md#a-simplification-and-rationalization-of-data)). But no computer can make the decision for people: "A decision to invest 10 % of the social product is neither more nor less rational than a decision to invest 90 % of it." The device is to mechanise everything that "does not pertain to human decisions in the strict sense", so that what remains is the decision.

### The plan as a reasoning

"A plan of production … resembles a reasoning" ([7 b](../Documents/Workers_Councils_and_the_Economics_of_a_Self-Managed_Society.md#b-the-plan-factory)):

| Part | Castoriadis's name | What it is |
| --- | --- | --- |
| First premise | **Initial conditions** | "the material means one disposes of at the onset (equipment, stocks, labor, etc.)" |
| Second premise | **Ultimate targets** | "production of so many specified objects, to be brought about within this or that period of time"; chosen "consciously and democratically" |
| Conclusion | **Intermediate targets** | "a certain number of intermediate products to be made within a given period": "the path to be followed to pass from initial conditions to ultimate target" |

Once the first two are fixed, finding the third is "a purely technical task of execution, capable of being mechanized and automated to a very high degree".

### Technical coefficients and intermediate targets

ledpup asked whether a "technical coefficient" is the same as an "intermediate target". It isn't. **A coefficient is an input to the calculation; an intermediate target is its output.**

- A **current technical coefficient** is the ratio "coal used : steel produced": how much of one product a sector uses per unit of what it makes, "for a given level of technique". It describes how things are made and changes only when the technique does.
- A **technical coefficient of capital** is the ratio "given amount of specified equipment : steel-producing capacity per given period": how much equipment a unit of extra capacity needs. It matters when the plan grows a sector.
- **Intermediate targets** are the quantities of intermediate products (coal, steel, machine tools) that must actually be made in the period to deliver the ultimate targets. They are unknown until the equations are solved.

Castoriadis's chain: more steel needs more coal; more coal needs mining equipment and labour; mining equipment needs more steel; "This, in turn, leads to a demand for still more coal, etc., etc." The coefficients are the links of that chain; the intermediate targets are where the chain comes to rest.

**In symbols** (*my formalisation*; Castoriadis gives no equations). With *x* the gross output of each sector, *y* the ultimate targets (the final output for consumption, public use and investment), and *A* the matrix of current technical coefficients (*a*<sub>*ij*</sub> = amount of product *i* used per unit of product *j*):

*x* = *Ax* + *y*, so *x* = (*I* − *A*)<sup>−1</sup>*y*

- *Ax* is the vector of **intermediate targets**: the part of each sector's output used up by the other sectors.
- (*I* − *A*)<sup>−1</sup> is the Leontief inverse; solving the system is Castoriadis's "solution of a system of simultaneous equations".
- The labour required ("the amount of work to be provided … by the 'man-power' sector") is *l* · *x*, where *l* is the row of direct labour per unit of each product.
- For investment, with *B* the matrix of capital coefficients, an increase Δ*x* in capacity needs *B*Δ*x* of equipment, which becomes part of *y*. Note 23 says the net increase in the social product is "calculated automatically, at the same time" as the intermediate targets.
- This is TNS's equation E12, *g* = (*I* − *A*)<sup>−1</sup>*f*, in other letters: TNS's gross output *g* is Castoriadis's intermediate *plus* ultimate targets ([TNS model, E12](towards-a-new-socialism-economic-model.md#detailed-planning-ch-6)). TNS also calls *a*<sub>*ij*</sub> a "technical coefficient".

**A worked example** (*my illustration*). Two sectors. Making a ton of steel uses 0.5 t of coal and 10 hours of labour; mining a ton of coal uses 0.1 t of steel (tools, rails) and 2 hours. The ultimate targets are 100 t of steel and 50 t of coal for final use.

| | Steel | Coal |
| --- | --- | --- |
| Coefficients (inputs per ton) | 0.5 t coal, 10 h | 0.1 t steel, 2 h |
| Ultimate target | 100 t | 50 t |
| Gross output *x* | 110.5 t | 105.3 t |
| **Intermediate target** *Ax* | 10.5 t (used by coal mining) | 55.3 t (used by steelworks) |
| Labour required | 1,105 h | 211 h |

Solving: steel = 0.1 × coal + 100, coal = 0.5 × steel + 50, so steel = 105/0.95 = 110.5 t and coal = 105.3 t. The coefficients (0.5, 0.1) were fixed by technique; the intermediate targets (10.5 t and 55.3 t) came out of the equations, and change whenever the ultimate targets do. The total labour, 1,316 hours, is also the labour value of the final basket: a ton of steel embodies 11.58 hours and a ton of coal 3.16, and 100 × 11.58 + 50 × 3.16 = 1,316. That is the "matrix method" of labour values Castoriadis cites from his own earlier article (note 20).

Castoriadis says the coefficients are "expressed in terms of value", as in Leontief's tables, which were in dollars. The plan factory would refine them with "technical information provided by the Councils of particular industries", so the physical coefficients come from the people who use them.

### The plan factory

"A highly mechanized and automated specific enterprise, whose main work would consist in the mass production of various plans (targets) and of their various components (implications)" ([7 b](../Documents/Workers_Councils_and_the_Economics_of_a_Self-Managed_Society.md#b-the-plan-factory)).

| Department | Job |
| --- | --- |
| Central workshop | A computer whose "memory" holds the technical coefficients and each sector's initial capacity; "fed" hypothetical targets, it gives each sector's tasks, including the labour needed. About 100 sectors, the computer capacity of 1957; "halfway" between Marx's two departments and the "thousand" (Curtis: "few thousand") needed for an exact picture (note 19) |
| Regional and technical workshops | Regional production and investment; "possible technical optima" |
| Unit values | "the unit-values (equivalences) of different categories of product" |
| Stocktaking | A complete inventory, kept up to date with the local councils' own stocktaking: "one of the first tasks of a self-managed society" |
| Technical coefficients | Rough statistics at first, then precise figures from the industry councils, revised as technology changes |

Its staff could come from the banks and insurance companies, which "will be unnecessary under socialism". And: "the role of the 'plan factory' won't be to decide on the plan. It won't impose anything on others." Before a vote it presents "the implications and consequences (for various groups of the population)" of each plan; after it, it keeps the facts up to date and tells the Central Assembly and the sectors "of any alterations in intermediate targets … that might be worth considering". Its workers "decide or impose" nothing "except the organization of their own work".

### The fundamental decision

Society decides two things ([7 f](../Documents/Workers_Councils_and_the_Economics_of_a_Self-Managed_Society.md#f-the-fundamental-decision)): "how much time does society want to devote to production? And how much of the total product does it want to see respectively allocated to private consumption, to public consumption, and to investment?" The choice is informed by the capital coefficients: "such-and-such a rate of accumulation will allow such-and-such a rate of increase of the social product". In symbols (*my formalisation*, the Harrod–Domar relation), with *s* the share of the net product invested and *k* the capital coefficient of the whole economy, growth is about *s*/*k*: investing 20 % with *k* = 4 gives 5 % a year. Every plan put to the vote must state:

1. the productive implications for each sector, "and as far as possible for each enterprise";
2. "the amount of work for everyone that these implied";
3. the level of consumption in the first period;
4. the amounts for public consumption and investment;
5. the rate of increase of future consumption.

### How a plan is made

![The plan cycle: assemblies discuss, councils propose, the plan factory computes variants, assemblies vote, enterprises carry out, the plan factory updates, the Central Assembly proposes amendments; beside it, the consumer-goods loop](workers-councils-political-model/figure-5-the-plan-cycle.svg)

**Figure 5. The plan cycle.** "Starting from below, there would, at first, be discussions in the General Assemblies. Initial proposals would emanate from the Workers' Councils of various enterprises … The plan factory would then regroup these various proposals, pointing out which ones were mutually incompatible … There would then be a full discussion … possibly with counter-proposals and a repetition of the procedure described. A final discussion would then lead to a simple majority vote in the General Assemblies" ([7 f](../Documents/Workers_Councils_and_the_Economics_of_a_Self-Managed_Society.md#f-the-fundamental-decision)). Once adopted, the plan is "only a starting point", and the plan factory "would daily have to tackle some problem or another" ([8](../Documents/Workers_Councils_and_the_Economics_of_a_Self-Managed_Society.md#8-the-management-of-the-economy)).

What an enterprise decides is how to meet its target "given the general means available"; what it can't decide alone is the target, since "the production of most enterprises both conditions and is conditioned by that of others", or the means, which "are but the products of other enterprises" ([6 a](../Documents/Workers_Councils_and_the_Economics_of_a_Self-Managed_Society.md#a-immediate-content)). Over time that autonomy widens: "Three-quarters of modern production consists of intermediate products", so when producers shape the design of their equipment through vertical cooperation, "they are participating, in a very direct and immediate way, in decisions about the targets of production" ([6 b](../Documents/Workers_Councils_and_the_Economics_of_a_Self-Managed_Society.md#b-subsequent-possibilities)).

### Consumer goods

The plan sets only the total of private consumption, never its contents: a list of goods voted by majority "would be tantamount to a pointless tyranny of the majority over the minority. If 40 % of the population wish to consume a certain article, there is no reason why they should be deprived of it under pretext that the other 60 % prefer something else" ([7 c](../Documents/Workers_Councils_and_the_Economics_of_a_Self-Managed_Society.md#c-consumer-goods)). "There are no 'technical coefficients of the consumer'." So:

1. **Overall balance:** the total paid out "(as 'wages' and other benefits)" equals the value of consumer goods available (quantities × prices).
2. **A first guess** at the structure of demand from past statistics, with extra stocks.
3. **Three corrections:** stocks rise or fall; prices rise or fall for a while, the reason "fully explained to the people"; output is readjusted until "the sale price would again become equal to the 'normal price' (labor value) of the product".

"Any differences between the actual demand and production scheduled will have to be corrected by a modification in the structure of production and not by resorting to permanent differences between selling prices and value." This is TNS's marketing rule (E18) in all but name: a price above value means make more ([TNS model, E18](towards-a-new-socialism-economic-model.md#the-consumer-market-ch-89)). The difference is where the price sits in between: TNS lets it clear the market and treats the gap as the signal; Castoriadis treats any gap as a temporary error in the plan.

### Money, wages and value

What the text says ([7 d](../Documents/Workers_Councils_and_the_Economics_of_a_Self-Managed_Society.md#d-money-wages-value)):

- Money's role "is radically altered from the moment where it can no longer be a means of *accumulation* (the means of production being owned in common) or as a means of *exerting social pressure* (wages being equal)".
- "People will probably receive a *token* in return for what they put into society", in units that let them spread what they take out "(a) in time, and (b) between different objects and services, exactly as they wish".
- "We see no objection to calling these tokens 'wages' and these units 'money'."
- Labour value is "the only rational basis for any kind of social accountancy". The unit should be "the 'net product of an hour of labor'", and "the hourly wage, equal for all", should be "a given fraction of this unit, expressing the ratio 'private consumption : total net production'". Then every purchase shows the fundamental decision and "the social cost of every object".
- Wages are absolutely equal ([7 e](../Documents/Workers_Councils_and_the_Economics_of_a_Self-Managed_Society.md#e-wage-equality)): training is paid by society, and even if it weren't, recovering its cost "would at most 'justify' … a differential of 2:1 (between a sweeper and a neurosurgeon)". "Wage equality will give a real meaning to consumption, every individual at last being assured of an equal vote."

**The hourly wage as a deduction** (*my illustration*). If the vote gives 60 % of the net product to private consumption, an hour's work pays 0.6 units and a good with one hour of labour value costs 1 unit; 40 hours buy 24 hours' worth of goods. This is the GIC's payout factor, a proportional deduction from every hour ([GIC model](fundamental-principles-economic-model.md)), not TNS's flat tax, which takes the same number of tokens from every earner whatever their hours ([TNS model, E17](towards-a-new-socialism-economic-model.md#national-accounts-in-labour-time-ch-7)).

**What it leaves open** (*my reading*, following ledpup's objection). Marx's test, which the GIC and TNS both quote, is that labour certificates are "no more 'money' than a ticket for the theatre": they entitle the holder to a share of the consumption fund and do not circulate. Castoriadis's two reasons explain why his tokens can't become capital, but not whether they circulate, and he chooses the word "money" knowingly. He never says:

- whether tokens are personal or can be given, sold or lent;
- whether they are cancelled when spent or pass on;
- whether they expire ("spreading it out … in time" allows saving, without limit);
- how people who don't work are paid (the only hint is "other benefits").

And his own design needs them to circulate. Rural Communes deliver produce "in exchange for given credits" (Curtis: "given amounts of money") and share them out among their members; shopkeepers, artisans and doctors keep their businesses and sell to the public. Tokens spent in a private shop are income to its owner from a sale, not a record of hours worked; that owner spends them again. Between the socialised sector and the peasant and petty-trade sectors, the token works as money in the full sense, a means of circulation, and the private sectors' incomes are prices, not hours. The GIC closes this by recording transfers between units at a giro office, so that nothing circulates; TNS by making tokens non-transferable and cancelling them when spent. Castoriadis's text doesn't close it.

This was the first objection made to the pamphlet in English. Adam Buick of the Socialist Party of Great Britain read it as "a blue-print for 'workers self-management' of a market economy", with "everybody … paid in circulating money an equal wage", and quoted Marx's theatre ticket against it. He also showed that the French is plainer than Solidarity's English: "a real market for consumer goods", "profitability", an interest rate. See the [reception note](castoriadis-workers-councils-reception.md#the-spgb-adam-buick-solidarity-the-market-and-marx-c-1973).

### Planning compared with TNS

| | Castoriadis, 1957 | *Towards a New Socialism*, 1993 |
| --- | --- | --- |
| Who sets the final targets | The general assemblies, by simple majority between whole plans; consumers, for the mix of consumer goods | A popular vote on budget shares in hours a week; a planning jury chosen by lot between plans drafted by economists; consumers, for the mix |
| Who computes | The plan factory, an enterprise with its own council and "no political or decisional role whatsoever" | Planning, which also owns all the means of production, allocates them, and opens and closes projects |
| Where proposals start | The workers' councils, with their own enterprises' possibilities | Teams of professional economists |
| Mathematics | Leontief matrices, Koopmans's activity analysis, "simultaneous equations" | The same equations, solved by iteration on a sparse table; the harmony algorithm |
| Scale | About 100 sectors | 10 million products |
| Term for the unknown | Intermediate targets | Gross output |
| Investment | Capital coefficients relate accumulation to growth; the vote chooses | A vote on the rate of accumulation; a discount rate in the programs |
| Unit of account | Labour value, the "net product of an hour of labor" | The hour of simple labour |
| Pay | Absolutely equal per hour, a fraction of the hour's product | One token per hour (with grades A, B and C), less a flat tax |
| Prices of consumer goods | Labour value; temporary deviations corrected by output | Market-clearing; output follows the price/value ratio |
| Skilled labour | Society pays the training, so no extra pay | The same, with a multiplier for costing only |
| Methods of production | Decided by the workers who use them, with the makers of their equipment | Registered by projects; Planning judges their efficiency |
| Telecommunications | Television links assemblies and broadcasts the centre | A voting console on every television; email between projects |

So much is shared because both start from the same sources: Marx's reproduction schemes, Leontief's input–output tables (1941, 1953) and the linear programming of Kantorovich and Koopmans (Castoriadis cites Koopmans's 1951 volume). TNS doesn't cite Castoriadis. What Castoriadis lacked was the computing power: in 1957 a hundred sectors was the practical limit, and he expected to "tackle the problem in stages". What TNS lacks, by comparison, is any place in the plan for the workers' own organisations.

## Direct democracy

### What Castoriadis writes

- **Democracy is deciding, not voting.** "Real domination must not be confused with voting. A vote, even a 'free' vote, may only be – and often only is – a parody of democracy … *Real domination consists in being able to decide for oneself, on all essential questions, in full knowledge of the relevant facts*" ([3 a](../Documents/Workers_Councils_and_the_Economics_of_a_Self-Managed_Society.md#a-institutions-that-people-can-understand-and-control)).
- **Only direct democracy is total.** "To decide means to decide for oneself. To decide who is to decide is already not quite deciding for oneself. The only total form of democracy is therefore *direct democracy*" ([3 b](../Documents/Workers_Councils_and_the_Economics_of_a_Self-Managed_Society.md#b-direct-democracy-and-centralization)).
- **It needs organic units.** Not just physical presence but people who "form an organic community" and know the problems from daily experience. The workplace is that unit: it "has become the primary unit of social life for the vast majority of people", in place of "geographical units, which economic development has often rendered highly artificial". He compares it with "the ancient city" and the "democratic communities of free farmers in the United States in the 19th century".
- **Centralisation without a centre apart.** Bureaucracy comes not from centralisation but from "bodies separate from and 'above' the general population". "In a socialist society there will be no conflict between centralization and the autonomy of local organizations, for both functions will be exercised by the same institutions." He rejects "polycentrism" (several centres checking each other), which only hides "a real, but this time masked (and therefore, uncontrollable) 'center'", and he rejects refusing central power altogether, which leaves it "to some bureaucracy or other".
- **Information flows both ways.** Under capitalism information goes up and decisions come down. Under socialism "decisions will be taken at grassroots level and will be notified to the 'center'", whose job is to "collect, transmit and disseminate information". He admits this is political: "to collect and disseminate information is not a socially neutral function" ([3 c](../Documents/Workers_Councils_and_the_Economics_of_a_Self-Managed_Society.md#c-the-flow-of-information-and-decisions)).
- **Delegates, not representatives.** Parliament "is designed so as not to represent the people and never ceases to fulfill this function" ([3](../Documents/Workers_Councils_and_the_Economics_of_a_Self-Managed_Society.md#3-basic-principles-of-socialist-society)). Council delegates are elected, revocable at any time, stay at work, report back monthly and rotate, so that "No one makes a profession out of 'representing' others".
- **A central body is still needed,** because some decisions can't wait and because "preliminary checking, clarification, and elaboration of the facts is nearly always necessary". These functions "are *deeply political*" ([9 d](../Documents/Workers_Councils_and_the_Economics_of_a_Self-Managed_Society.md#d-the-central-assembly-and-its-council)).
- **Technique put to work for democracy.** Information should be "*compact*, *significant*, *sufficient* and *truthful*": "Everyone will know what s/he will have to contribute and the level of consumption s/he will enjoy if this or that variant of the plan is adopted." Communication abolishes the distances that made direct democracy impossible: "Material distances are smaller in the modern world than they were in Attica"; radio-television could link the general assemblies into one assembly of the whole population; the Central Assembly's sessions "could easily be televised". Curtis adds: "There is no 'cybernetic politics' that could tell us how to make a decision."
- **Numbers are not a problem.** "There would rarely be an Assembly of over 20 people where everyone wanted to speak", because "there aren't an infinite number of options"; "The two or three fundamental opinions having been voiced … a decision is soon reached" (note 33).
- **Parties should wither.** Councils and parties can't both flourish: if political life happens in parties, "People would then tend to act in the Councils according to decisions already taken outside of them". "The parties would not be organizations seeking power; and the Central Assembly of Delegates would not be a 'Workers' Parliament'" ([9 e](../Documents/Workers_Councils_and_the_Economics_of_a_Self-Managed_Society.md#e-the-state-parties-and-politics)). The councils may curtail any organisation trying "to abolish the power of the Councils", but "no limitation is conceivable in the domains of ideology or of culture" ([9 f](../Documents/Workers_Councils_and_the_Economics_of_a_Self-Managed_Society.md#f-freedom-and-workers-power)). Curtis's version is harder: councils decide which parties may operate legally, and the revolutionary party works "to outlaw" bureaucratic ones (see [The text and its two translations](#the-text-and-its-two-translations)).
- **No guarantee.** "The population *can* only exercise political power if it *wants* to. The organization proposed would ensure that the population *could* exercise such power, if it *wanted* to."

### What TNS writes

Chapter 13, "[On Democracy](../Documents/towards_a_new_socialism/13_On_Democracy.md)", in brief:

- **Election is aristocratic.** Following Aristotle, "elections … are aristocratic not democratic" ([Institutions of classical democracy](../Documents/towards_a_new_socialism/13_On_Democracy.md#institutions-of-classical-democracy)). Lenin's democratic centralism "seeks to build a democracy on an instrument of class rule: elections", and "The idea that a right of recall would be an effective constraint on this process is laughable" ([Democratic centralism](../Documents/towards_a_new_socialism/13_On_Democracy.md#democratic-centralisma-dead-end)).
- **Soviets don't last.** Attachment to them is "sentimental". They form only when a dictatorship falls, challenge the state only when armed, overthrow it only "if they are led by a cohesive group of determined revolutionists", and "provide the ideal medium for the establishment of a one-party state" because of "a restricted franchise and indirect elections from lower to higher soviets" ([Direct democracy or soviet democracy?](../Documents/towards_a_new_socialism/13_On_Democracy.md#direct-democracy-or-soviet-democracy)).
- **Sovereignty by television vote.** "There is no technical problem with fitting a voting console to each TV to allow us all to vote after seeing debates by a representative studio assembly" ([Is democracy possible today?](../Documents/towards_a_new_socialism/13_On_Democracy.md#is-democracy-possible-today)).
- **Everything else by juries chosen by lot,** from among users and workers of each public body, with no government: "Power flows neither up nor down, but is diffused." Citizens "could expect to have to serve on some school council, local health council or workplace council" ([The acephalous state](../Documents/towards_a_new_socialism/13_On_Democracy.md#the-acephalous-state)).
- **The plan:** "teams of professional economists draw up alternative plans to put before a planning jury which would then choose between them"; only the biggest choices go to a popular vote, as hours a week: "People can understand what it means to work 3 hours a week to support the Health Service" ([Democracy and planning](../Documents/towards_a_new_socialism/13_On_Democracy.md#democracy-and-planning)).

![Castoriadis and TNS side by side: who proposes, who computes, who decides](workers-councils-political-model/figure-6-castoriadis-and-tns.svg)

**Figure 6. Who decides the plan,** in Castoriadis and in TNS.

### Compared

| | Castoriadis | TNS |
| --- | --- | --- |
| Constituency | The workplace (and commune, association) | The citizen |
| Sovereign body | General assemblies of each workplace, and through delegates the Central Assembly | The whole electorate voting by television; no government |
| Choosing officers | Election, with instant recall, delegates staying at work, rotation, monthly report-backs | Lot, from those with an interest; short terms |
| What is voted directly | Whole plans (in the assemblies); everything concerning the enterprise | Budget shares in hours a week, the rate of accumulation, major environmental questions |
| Who drafts the options | Workers' councils propose; the plan factory works out implications | Professional economists |
| Who controls the planning body | It controls nothing; it is an enterprise under its own council | Planning is supervised by a jury chosen by lot |
| Workers' own organisation | The whole system is built on it | Workplace councils chosen by lot, mixed with users; no unions or elected councils |
| Central body | Central Assembly of Delegates and its Council | None ("acephalous") |
| Parties | Expected to wither; may be restricted if they seek to abolish the councils | Not discussed for the new society |
| Television | Links assemblies; broadcasts the Central Assembly | A voting console on every set |
| Information | "compact, significant, sufficient and truthful": each plan's consequences for each person | Labour-time budgets "that every citizen can understand" |
| Non-workers | No place except local councils | Same vote as everyone |

### What each answers the other

*My reading.*

- **They agree on more than they think.** Both reject parliaments, a party in power and a separate class of politicians; both make "full knowledge of the relevant facts" the test, and both reach it the same way, by translating the plan into hours of work and levels of consumption for each person; both use television to abolish the scale objection; both keep consumer choice out of the vote.
- **TNS's case against soviets mostly misses Castoriadis.** His councils are not the geographical soviets of 1905 or 1917, which he also dismisses as "purely political institutions" (note 26). His design has one step from workplace to centre, not a ladder of city, regional and national soviets, and nobody is elected "as members of a party". But at one delegate per 10,000–20,000 workers, most people's delegate would be chosen through a grouping, and that puts a tier back (see [The numbers](#the-numbers)). On TNS's other points Castoriadis agrees in advance: the Hungarian councils arose when a dictatorship fell; the militia is armed; and Curtis's text gives the revolutionary party a role "initially … quite important", though one that should then shrink.
- **TNS's case against elections hits him squarely.** Castoriadis relies on election plus recall, and TNS calls recall "laughable". His defences are delegates who stay at work, monthly report-backs, rotation, small assemblies where people know each other, and televised sessions. He concedes the rest: "nothing could be done" if people allow overreach. Rotation of the Central Council, which he offers as an alternative to election, is the nearest he comes to TNS's lot.
- **Castoriadis's case against a managing apparatus hits TNS squarely.** "The idea that socialist production or a socialist economy could be run, at any particular level, by managers (themselves supervised by Councils, or Soviets, or by any other body …) is quite nonsensical. Real power in any such society would rapidly fall into the hands of those who managed production" ([4](../Documents/Workers_Councils_and_the_Economics_of_a_Self-Managed_Society.md#4-socialism-and-the-transformation-of-work)). TNS's Planning, which owns, allocates and closes, supervised by juries, is that arrangement. Juries drawn by lot are individuals for a term; Castoriadis's councils are organised collectives with a standing interest. The TNS note reaches the same point from the other side ([A back door to Leninism?](towards-a-new-socialism-economic-model.md#where-power-concentrates)).
- **Castoriadis's case against referenda hits TNS's vote, and TNS has the answer.** He warns against "calling upon people electorally to comment upon incomprehensible questions". TNS's reply is the labour-time ballot: hours a week for health or education is not incomprehensible. His own plan vote is the same move, made in assemblies after discussion instead of alone in front of a screen.
- **The real difference is the constituency.** Castoriadis builds on the workplace because that is where people already act together and where their power over work, the centre of his socialism, lies; the price is that everyone without a workplace is left at the edge. TNS builds on the citizen, which includes everyone, and gives up organised power at work.

## The conceptual model

### Actors

| Actor | Role |
| --- | --- |
| Workers | Sit in their enterprise's General Assembly; elect and recall shop delegates; work, are paid equally per hour; consume freely |
| Primary groups and shops | Organise and discipline their own work |
| Factory Councils | Coordinate the enterprise; deal with the outside; decide how to meet targets |
| General Assemblies | Sovereign over the enterprise; vote on plans; elect delegates to the centre |
| Rural Communes, associations | The same for peasants and for petty trades; deal with the economy as a body |
| Branch and chain committees | Spread methods; bring makers and users of equipment together |
| Local and regional councils | Local affairs where home and work are apart; regional coordination, appeals, militia |
| Central Assembly and Central Council | Coordinate between plans; prepare questions; amend the plan; procedural rules for courts |
| Plan factory | Computes plans, implications and updates; decides nothing |
| Public enterprises | Former government departments, run by their workers, doing what the representative bodies allot |

### Rules

1. No separate managerial or political apparatus at any level.
2. Every delegate is elected, revocable at any time, stays at work and reports back.
3. The general assemblies decide; councils prepare and carry out.
4. Wages are equal per hour; production norms are abolished.
5. Consumer goods are priced at labour value; output, not price, absorbs errors.
6. The vote sets the hours of work and the split between private consumption, public consumption and investment; consumers set the mix of consumer goods.
7. Enterprises decide how to meet their targets; methods and equipment are decided by those who use them.
8. No forced collectivisation of peasants or petty trades.
9. No penal code or prisons; no standing army or police.

### Flows in one period

1. Assemblies discuss; councils propose their possibilities.
2. The plan factory combines the proposals, solves the equations and offers a few plans, each with its five implications.
3. Assemblies discuss, counter-propose, and vote by simple majority.
4. Each enterprise receives a target and means; its workers decide how; Factory Councils arrange supplies and deliveries directly with other enterprises.
5. Workers are paid equal hourly wages, a fraction of the hour's net product set by the vote, and spend them on goods priced at labour value.
6. Stocks and prices show where demand differs from the plan; output is adjusted.
7. The plan factory updates stocks and coefficients and reports needed changes; the Central Assembly proposes amendments to the assemblies.

### Control loops

| Loop | Signal | Response |
| --- | --- | --- |
| Consumer demand | Stocks falling or rising; temporary price changes | More or less of that good, until price equals labour value |
| Plan consistency | Proposals incompatible or with side effects | Plan factory groups them into achievable variants |
| Plan revision | New methods, products, stocks | Plan factory reports; Central Assembly proposes; assemblies decide |
| Centre's overreach | Central Council exceeds its jurisdiction | Central Assembly rescinds or dissolves it |
| Delegate's overreach | Delegate or Assembly exceeds its mandate | Recall by the electing assembly |
| Work discipline | A member doesn't do their share | The primary group asks them to leave |

### What the text leaves open

- Whether tokens are transferable, cancelled, or expire; how non-workers are paid; how private shopkeepers' and peasants' token incomes fit the books.
- How people without a workplace take part in decisions.
- How small workplaces elect delegates to the centre.
- How Peasant Councils and associations' councils are chosen.
- Whether time spent in assemblies and councils is paid work.
- Who can call a whole-population assembly, and when.
- What the "Council Administration" is.
- Foreign trade, beyond saying that the old departments become enterprises.
- How the plan factory's choice of what information to present is itself controlled, which Castoriadis admits is political.

## Corrections and slips

Found while writing this note:

- **Fixed (conversion error):** in [5 b](../Documents/Workers_Councils_and_the_Economics_of_a_Self-Managed_Society.md#b-institutions), "(probably on one or two half-days a week They would report back" had lost its closing parenthesis and full stop. The PDF (scan page 16) reads "(probably on one or two half-days a week). They would". Corrected in the single file, and recorded in its front matter. The book has no chapter folder.
- **Left as printed:** Solidarity's Factory Council box says relations with other organisations "in same industry (vertical cooperation) or same locality (horizontal cooperation)" (the PDF has the same). Chapter 6 b uses the words differently: horizontal cooperation is "organized according to branch or sector of industry", vertical cooperation joins "the different stages of a productive process". This note follows chapter 6 b, which is Castoriadis's; the box is Solidarity's summary.
- **Left as transcribed, not checked:** the summary box for the Central Assembly says "General Assembly is composed of revocable delegates" and "General Assembly elects its own Council", where the Central Assembly is meant. The box is not in the PDF's text layer and I haven't found it in the scan, so I can't say whether the slip is Solidarity's or the transcription's.
- **Small differences between box and text:** the General Assembly meets "say, 2 days a month" in the box and "one or two days each month" in the text; the Central Assembly "two days each week (or for one week each month)" in the box and "twice a week, or during one week of each month" in the text.

## Sources

- Cornelius Castoriadis, *Workers' Councils and the Economics of a Self-Managed Society* (Solidarity, London, 1972): [single file](../Documents/Workers_Councils_and_the_Economics_of_a_Self-Managed_Society.md), [PDF](../PDFs/WORKERS'%20COUNCILS%20AND%20THE%20ECONOMICS%20OF%20A%20SELF-MANAGED%20SOCIETY.pdf). Quotations are from this text unless marked as Curtis's.
- Cornelius Castoriadis, *On the Content of Socialism*, trans. David Ames Curtis, Part Two: [in this repository](../Documents/On_the_Content_of_Socialism.md#part-two).
- [Reception of *Workers' Councils and the Economics of a Self-Managed Society*](castoriadis-workers-councils-reception.md): who answered the text, including Buick's comparison of the translation with the French.
- W. Paul Cockshott and Allin Cottrell, *Towards a New Socialism*, [chapter 13](../Documents/towards_a_new_socialism/13_On_Democracy.md); and the [TNS economic model note](towards-a-new-socialism-economic-model.md).
- Peasants and farming: [FAO employment indicators 2000–2023](https://www.fao.org/statistics/highlights-archive/highlights-detail/employment-indicators-2000-2023-%28july-2025-update%29/en); [FAO on Lowder, Sánchez and Bertini (2021)](https://www.fao.org/newsroom/detail/small-family-farmers-produce-a-third-of-the-world-s-food/en); [World Bank, wage and salaried workers](https://data.worldbank.org/indicator/SL.EMP.WORK.ZS); [La Vía Campesina](https://en.wikipedia.org/wiki/Via_Campesina); [UN Declaration on the Rights of Peasants](https://en.wikipedia.org/wiki/United_Nations_Declaration_on_the_Rights_of_Peasants); Henry Bernstein, "[Farewells to the peasantry](https://d.lib.msu.edu/tran/488)" (2003) and [Yale colloquium paper](https://agrarianstudies.macmillan.yale.edu/sites/default/files/files/colloqpapers/20bernstein.pdf); Bridget O'Laughlin, "[Bernstein's puzzle](https://fenix.iseg.ulisboa.pt/downloadFile/1688983004255214/OLAUGHLIN%20Bernstein%20Puzzle.pdf)"; [France, 1954 (Économie et statistique, 1992)](https://ideas.repec.org/a/prs/ecstat/estat_0336-1454_1992_num_254_1_5661.html).
- Australia: [ABARES, agricultural workforce](https://www.agriculture.gov.au/abares/research-topics/agricultural-workforce/at-a-glance); [NFF farm facts](https://nff.org.au/initiatives/resources/farm-facts/); [ABS, Working arrangements, August 2025](https://www.abs.gov.au/statistics/labour/earnings-and-working-conditions/working-arrangements/aug-2025); [Selection (Australian history)](https://en.wikipedia.org/wiki/Selection_(Australian_history)).
- [Constitution of the RSFSR, 1918, Article 25](https://www.marxists.org/history/ussr/government/constitution/1918/article3.htm).

## ledpup's brief

> Analyse this to create a "political model" document, similar to the economic model documents of GIC and TNS. Castoriadis does not detail much of an economic model. It mentions equal wages and a new money, possibly in the form of tokens, but is not clear that they are no more money than a theatre ticket is. IMO this is the document's biggest weakness.
>
> This document describes workers' councils. There are assemblies, recommended numbers for delegates. I want to know the different types. The book has some diagrams of how these different councils link together. There is also a Central Council. A table of all the different types should be listed and how they relate to each other. We could have much better diagrams.
>
> Explore the relevance of a peasant council today. There are no peasants in Australia and never have been. Do many still exist around the world? Is that category still relevant or have they become workers in the same way that industrial and office workers exist? I.e., no way to survive except by the sale of their labour power.
>
> Castoriadis covers planning and supply chain. There are "intermediate targets", Leontief and simultaneous equations. The use of computers to help the plan factory. He talks of telecommunications and television to help in democracy. He shares some of this with TNS but it was written decades before TNS. The big point of departure is that Castoriadis insists on the workers' councils and assemblies as the decision makers. That planning starts there. I'm surprised how much it shared with TNS given how much older it is. He has "technical coefficient". Is that the same as "intermediate targets"? These chapters are the closest to the economic model chapters of GIC and TNS.
>
> Summarise what he writes on direct democracy. Compare with TNS on that.
