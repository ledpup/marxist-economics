[↑ Plans](README.md)

---

# Glossary

The terms the simulation uses on screen and in code, the term in the English translation of the *Fundamental Principles* where it differs, and the Spanish. Definitions are in [The economic model of the *Fundamental Principles*](../../research-opus5_5/fundamental-principles-economic-model.md).

**The Spanish is provisional.** Check it against a Spanish edition of the *Fundamental Principles* and the usual Spanish translations of Marx's *Critique of the Gotha Programme* before it is fixed. Also decide on Spain's Spanish or a Latin American one ([Internationalisation](internationalisation.md)).

## Changed from the book

The brief replaces three terms ([Plans](README.md#decisions-taken-from-the-brief)):

| Simulation | Book (translation) | Spanish | Why |
| --- | --- | --- | --- |
| **Labour certificate** | consumption money | certificado de trabajo (Spanish translations of Marx may use *bono de trabajo*: to check) | Marx's term; avoids "money" |
| **Direct transfer** | giro settlement, giro transaction | transferencia directa | "Giro" is unfamiliar outside Continental Europe ([note](../../research-opus5_5/fundamental-principles-economic-model.md#old-words-given-new-content)) |
| **By-product method** | (not in the book) | método del subproducto | The method chosen for joint products |

The giro office becomes the **public accounting office**, from the book's own "general social accounting" (contabilidad social general).

## The model

| Simulation | Book, where different | Spanish | Note |
| --- | --- | --- | --- |
| Operational unit | | unidad operativa | Check the Spanish edition: it may use *empresa* or *explotación* |
| Productive / public / mixed unit | | unidad productiva / pública / mixta | |
| Branch | industrial branch, sector | rama | |
| General social work (GSW) | | trabajo social general (TSG) | |
| Payout factor | also factor of individual consumption (FIC) | factor de pago; factor de consumo individual (FCI) | |
| Production time | | tiempo de producción | |
| Socially average working hour | | hora de trabajo social media | |
| Social average | | media social | |
| Over, under | over, deficit; "rationality" | exceso, déficit | |
| Withdrawn from the community | | retirado de la comunidad | |
| Transferred to the community | | transferido a la comunidad | |
| Fixed means of production (f) | | medios de producción fijos | |
| Circulating means of production (c) | | medios de producción circulantes | |
| Living labour (l) | | trabajo vivo | |
| Wear and tear | | desgaste | |
| Consumer cooperative | cooperative | cooperativa de consumo | |
| Key number | key number, key figure | número clave | Hours per unit of money; converts the opening money books to hours once, on day one ([17 c](../../Documents/fundamental_principles/17_Final_Considerations.md#c-the-key-number)) |
| Simple reproduction | | reproducción simple | |
| Expansion | | ampliación de la producción | |
| Split-off point | (not in the book) | punto de separación | |

## The simulation only

| Simulation | Spanish | Note |
| --- | --- | --- |
| Chain | cadena de producción | Units that feed each other to make one final product: the [shoe chain](shoe-chain.md) from hide to shoe, the [bread chain](bread-chain.md) from field to loaf. It crosses several branches: a branch is all the units that make the same product |
| Town | pueblo (to check) | Where the chains sit, with what they share: homes, school, power station, waterworks, store |
| Scenario | escenario | The file a run starts from: which chains, how many people, which figures and rules ([data model](data-model.md#scenario-and-rules)). The [book check](shoe-chain.md#two-versions) is one |
| Rest of the economy | resto de la economía | The aggregate unit at the map's edge |
| Batch, crate | lote, caja | |
| Function | función | |
| Recipe | receta | What a function needs and makes for one batch: inputs (power and water among them), outputs (main, by-product or waste), the steps of the work. The standard term in batch manufacturing. Divided by the batch size, its input lines give the [technical coefficients](#planning) |
| Asset | activo | A fixed means of production: equipment (tools and machines), a vehicle, a building, tooling, a container, a network, a design; later land, living assets and natural resources. Its hours pass into products as f by one rule ([gap 68](gaps-decided.md#the-data)) |
| Asset use | uso del activo | The record of an asset's past labour passing into a product as f. No new hours are worked |
| Step | paso | One piece of the work on a batch: hand or machine, its minutes at standard pace, its crew and equipment, and the steps it waits for. Steps that don't wait for each other run in parallel ([gap 57](gaps-decided.md#the-data)) |
| Workstation | puesto de trabajo | A function in a building, with its machines and the runs on it ([gap 63](gaps-decided.md#the-data)) |
| Run | lote en curso | A batch being made: work in progress, with the inputs it took and the hours built up on it so far. Not a run of the simulation ([gap 63](gaps-decided.md#the-data)) |
| Status | estado | What a workstation, run, asset or person is doing, why, and since when: "idle: no upper leather" ([gap 64](gaps-decided.md#the-data)) |
| Stock target | existencias objetivo | A building's reorder point, order quantity and lead time for one product: what pull reorders by ([gap 65](gaps-decided.md#the-data)) |
| Production order | orden de producción | How many batches of a function a unit is to make in a period, issued by a plan policy ([gap 65](gaps-decided.md#the-data)) |
| Report | parte | What a unit states (work logged, inputs used, output, a stock count), written by its clerk. The books are written from reports only ([gap 66](gaps-decided.md#the-data)) |
| Freight | transporte de mercancías | |
| Household | hogar | The people who live together in a dwelling: a family, a sharehouse or a commune ([gap 26](gaps-decided.md#the-data)) |
| Sharehouse | piso compartido | A household whose adults keep their own certificates |
| Commune | comuna | A household that pools its members' certificates, as a family does |
| Medical centre | centro médico | A public unit, free to use |
| Child care unit | unidad de cuidado infantil | The public unit that runs the child care centre and records child carers' hours |
| Child care centre | centro de cuidado infantil | |
| Free supply | suministro gratuito | What a mixed unit gives homes free in a period: what it supplied, less the units' metered use and losses ([Accounting](accounting.md#mixed-units)) |
| Waterworks | planta de agua | The mixed unit that supplies water and treats sewage: charged to units, free to homes |
| Effluent | efluente | Waste water from a unit: a waste output of its recipe, treated by the waterworks and charged to the unit |
| Pace | ritmo | How fast a person works by hand |
| Minder | vigilancia de máquinas (to check) | A person who watches running machines and mends breaks, rather than working on them throughout. One minder can watch several machines, which the model doesn't cover yet ([Work study](work-study.md#several-machines-for-one-person-and-machine-interference)). The English translation of *Capital* says "tent" for "tend": "giving the workman more machinery to tent" (vol. I, ch. 15, 3 c). That is the word of the Lancashire mills, where a minder was a *tenter*, not a misprint |
| Rostered work | trabajo por turnos rotativos (to check) | Patrols and cleaning taken in turn by everyone in the units, as each unit's council moves them off the cleaners and guards it inherited ([gap 75](gaps-in-the-brief.md#the-economics)) |
| Duty | tarea rotativa (to check) | A patrol, a shop floor's cleaning or a general cleaning round, covered by the unit's cleaners or guards where it still has them, and otherwise rostered. An activity, not a role: a shoemaker on patrol is still a shoemaker ([data model](data-model.md#duty)) |
| Block | bloque de turnos (to check) | One turn on the roster: a working week of four 8-hour shifts, with at most one night |
| Shop-floor cleaning | limpieza del taller | Cleaning the workshops, round the machines and benches. Once rostered, done by everyone in the unit, office workers included, once they have been shown how |
| General cleaning | limpieza general | Toilets, showers, kitchens and eating areas, offices, corridors. Anyone can do it |
| Patrol | ronda de vigilancia (to check) | An unarmed round of the workplaces while they stand empty, to watch for fire, faults and theft. Not a police force |
| Seed | semilla | |
| Simulation rules | reglas de la simulación | The settings a scenario gives a run (SimulationRules). They stand for decisions of the congress of councils ([data model](data-model.md#scenario-and-rules)) |
| Council policies | políticas del consejo | A council's own settings (CouncilPolicies), in the same shape as the simulation rules, which they override for its unit: the working week, shifts, boutique days ([gap 47](gaps-decided.md#the-economics)) |

## Planning

Terms from input–output planning, for the [`plan-io` policy](planning.md). They come from *Towards a New Socialism* ([ch. 6](../../Documents/towards_a_new_socialism/06_Detailed_Planning.md)) and Castoriadis's *Workers' Councils and the Economics of a Self-Managed Society* ([7 b](../../Documents/Workers_Councils_and_the_Economics_of_a_Self-Managed_Society.md#b-the-plan-factory)). The simulation uses the standard names, which are also TNS's. Castoriadis's own names are given as other names. See [Planning and the supply chain](../../research-opus5_5/workers-councils-political-model.md#planning-and-the-supply-chain) for how they fit together.

| Simulation | Other names | Spanish | Note |
| --- | --- | --- | --- |
| Technical coefficient (*a*<sub>ij</sub>) | input coefficient; Castoriadis: current technical coefficient | coeficiente técnico | How much of product *i* is used directly to make one unit of product *j*. A recipe's input line divided by the batch size: 2 m² of lining a crate is 0.1 m² a pair. It describes how things are made, and changes only when the technique does. All of them together form the matrix *A* |
| Final output (*f*) | final demand, net output; Castoriadis: ultimate targets | producción final, demanda final | What the plan aims at: the goods for consumption, public use and investment in the period. An input to the calculation |
| Intermediate output (*Ag*) | intermediate consumption; Castoriadis: intermediate targets | producción intermedia, consumo intermedio | The part of each product used up in making others. An output of the calculation |
| Gross output (*g*) | | producción bruta | All of a product made in the period, intermediate plus final: *g* = *Ag* + *f* |
| Stocks and capacities | Castoriadis: initial conditions | existencias y capacidades | What the plan starts with: equipment, stocks, labour. Used to check whether the solved plan can be carried out. Not "initial conditions", which TNS uses for the starting guess of the iteration |

## Roles

The model holds no gender, so in Spanish a role is named by its trade or activity, not by the person ([Internationalisation](internationalisation.md#job-titles)).

| English | Spanish label |
| --- | --- |
| Shoemaker | Zapatería |
| Designer | Diseño |
| Chemical worker | Trabajo químico |
| Electrician | Electricidad |
| Water worker | Tratamiento de agua |
| Textile worker | Trabajo textil |
| Driver | Conducción |
| Store worker | Atención en tienda |
| Child carer | Cuidado infantil |
| Student | Estudios |
| Teacher | Docencia |
| Doctor | Medicina |
| Nurse | Enfermería |
| Clerk | Administración |
| Storeperson | Almacén |
| Maintenance fitter | Mantenimiento |
| Cleaner | Limpieza |
| Security guard | Vigilancia |
| Receptionist (a clerk at the medical centre) | Recepción |

---

[↑ Plans](README.md)
