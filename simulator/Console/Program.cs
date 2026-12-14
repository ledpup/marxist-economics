using System.Globalization;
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

static string Number(decimal value) => value.ToString("#,0.###");
