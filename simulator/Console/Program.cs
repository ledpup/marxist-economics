using System.Globalization;
using System.Reflection;
using System.Text;
using Simulator.App;
using Simulator.Engine;
using Spectre.Console;

Console.OutputEncoding = Encoding.UTF8;
CultureInfo.CurrentCulture = CultureInfo.GetCultureInfo("en-GB");

var scenarioFile = args.FirstOrDefault()
    ?? Path.Combine(AppContext.BaseDirectory, "scenarios", "book-factory.json");
var messages = new Messages(File.ReadAllText(Path.Combine(AppContext.BaseDirectory, "lang", "en.json")));

var scenario = Scenario.Parse(File.ReadAllText(scenarioFile));
var key = new KeyNumber(scenario.MoneyPerHour);
var books = UnitBooks.Open(scenario.Unit, key);

var table = new Table()
    .Title(messages.Get("books.title", ("unit", messages.Get(scenario.Unit.NameKey))))
    .AddColumn(messages.Get("books.line"))
    .AddColumn(messages.Get("books.money"), c => c.RightAligned())
    .AddColumn(messages.Get("books.hours"), c => c.RightAligned());
table.AddRow(messages.Get("books.f"), Number(scenario.Unit.FixedMeans), Number(books.F.InHours));
table.AddRow(messages.Get("books.c"), Number(scenario.Unit.CirculatingMeans), Number(books.C.InHours));
table.AddRow(messages.Get("books.l"), "", Number(books.L.InHours));
table.AddRow($"[bold]{messages.Get("books.product")}[/]", "", $"[bold green]{Number(books.Product.InHours)}[/]");

AnsiConsole.WriteLine(messages.Get("books.key-number",
    ("moneyPerHour", scenario.MoneyPerHour.ToString("0.00")),
    ("hoursPerMoney", Number(key.HoursPerMoney))));
AnsiConsole.WriteLine();
AnsiConsole.Write(table);
AnsiConsole.WriteLine();
AnsiConsole.WriteLine(messages.Get("books.equation",
    ("f", Number(books.F.InHours)),
    ("c", Number(books.C.InHours)),
    ("l", Number(books.L.InHours)),
    ("product", Number(books.Product.InHours))));
AnsiConsole.WriteLine(messages.Get("books.per-pair",
    ("output", Number(books.Output)),
    ("hours", Number(books.HoursPerItem))));
AnsiConsole.WriteLine();

// Step 2: one batch on paper, from the recipes alone.
var crate = CrateOnPaper.Build(scenario.Definitions, messages);
crate.WriteToConsole();

// Steps 3 to 5b: the clock starts, and many crates go through the factory over its first week.
var (week, weekLog) = WeekAtFactory.Build(scenario, messages);
var factoryTitle = messages.Get("run.title", ("unit", messages.Get(scenario.Unit.NameKey)));
var logTitle = messages.Get("week.log-title", ("unit", messages.Get(scenario.Unit.NameKey)));
AnsiConsole.Write(new Rule($"[bold]{Markup.Escape(factoryTitle)}[/]").LeftJustified());
AnsiConsole.WriteLine();
week.WriteToConsole();

// Step 6: a year at the factory, with its books month by month beside step 1's.
var yearTitle = messages.Get("year.title", ("unit", messages.Get(scenario.Unit.NameKey)));
var year = AnsiConsole.Status().Start(messages.Get("year.running"), _ => YearAtFactory.Build(scenario, messages));
AnsiConsole.Write(new Rule($"[bold]{Markup.Escape(yearTitle)}[/]").LeftJustified());
AnsiConsole.WriteLine();
year.WriteToConsole();

// The run's reports: a folder per run under runs/, with a README.md that says what was run.
var scenarioName = Path.GetFileName(scenarioFile);
var build = typeof(Scenario).Assembly
    .GetCustomAttribute<AssemblyInformationalVersionAttribute>()?.InformationalVersion ?? "";
var folder = Path.Combine("runs", $"{Path.GetFileNameWithoutExtension(scenarioFile)}-{DateTime.Now:yyyy-MM-dd-HHmmss}");
Directory.CreateDirectory(folder);
File.WriteAllText(Path.Combine(folder, "crate.md"), crate.ToMarkdown(messages.Get("crate.title")));
File.WriteAllText(Path.Combine(folder, "week.md"), week.ToMarkdown(factoryTitle));
File.WriteAllText(Path.Combine(folder, "log.md"), weekLog.ToMarkdown(logTitle));
File.WriteAllText(Path.Combine(folder, "year.md"), year.ToMarkdown(yearTitle));
File.WriteAllText(Path.Combine(folder, "README.md"), new Page()
    .Table([messages.Get("report.scenario"), messages.Get("report.build")], [[scenarioName, build]])
    .Text(messages.Get("report.contents") + ":")
    .Text($"- [{messages.Get("crate.title")}](crate.md)\n- [{factoryTitle}](week.md)\n- [{logTitle}](log.md)\n- [{yearTitle}](year.md)")
    .ToMarkdown(messages.Get("report.title", ("scenario", scenarioName))));
AnsiConsole.WriteLine(messages.Get("report.saved", ("folder", Path.GetFullPath(folder))));

static string Number(decimal value) => value.ToString("#,0.###");
