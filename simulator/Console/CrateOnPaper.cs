using Simulator.Engine;

namespace Simulator.App;

/// <summary>Build step 2: what one batch takes at each function, and through them all, read from the recipes alone.</summary>
internal static class CrateOnPaper
{
    public static Page Build(Definitions definitions, Messages m)
    {
        var units = definitions.Products.ToDictionary(p => p.Id, p => p.Unit);
        string Unit(string product) => m.Get(MeasureKey(units[product]));
        string Steps(IEnumerable<int> ids) => string.Join(" → ", ids);

        var page = new Page();
        foreach (var function in definitions.Functions)
        {
            var main = function.MainOutput;
            var chain = function.LongestChain();

            page.Heading(m.Get(function.Id));
            page.Table(
                [m.Get("crate.line"), m.Get("crate.product"), ">" + m.Get("crate.quantity"), m.Get("crate.unit")],
                function.Inputs.Select(i => Row(m.Get("crate.input"), m.Get(i.Product), Number(i.Quantity), Unit(i.Product)))
                    .Concat(function.Outputs.Select(o => Row(m.Get(OutputKey(o.Kind)), m.Get(o.Product), Number(o.Quantity), Unit(o.Product)))));
            page.Table(
                [">" + m.Get("crate.step"), m.Get("crate.what"), m.Get("crate.kind"), ">" + m.Get("crate.minutes"),
                 m.Get("crate.crew"), ">" + m.Get("crate.person-minutes"), m.Get("crate.equipment"), m.Get("crate.after")],
                function.Steps.Select(s => Row(
                    s.Id.ToString(),
                    m.Get($"{function.Id}.{s.Id}"),
                    m.Get(s.Kind == StepKind.Hand ? "crate.hand" : "crate.machine"),
                    Number(s.Minutes),
                    string.Join(", ", s.Crew.Select(c => m.Get("crate.count", ("count", Number(c.People)), ("name", m.Get(c.Role))))),
                    Number(s.PersonMinutes),
                    string.Join(", ", s.Equipment.Select(e => e.Until is { } until
                        ? m.Get("crate.count-until", ("count", Number(e.Count)), ("name", m.Get(e.Product)), ("step", until.ToString()))
                        : m.Get("crate.count", ("count", Number(e.Count)), ("name", m.Get(e.Product))))),
                    string.Join(", ", s.After))));
            page.Text(m.Get("crate.labour",
                ("minutes", Number(function.StandardLabourMinutes)),
                ("perUnit", Number(function.StandardLabourPerUnit)),
                ("unit", Unit(main.Product))));
            page.Text(m.Get("crate.chain", ("steps", Steps(chain.Steps)), ("minutes", Number(chain.Minutes))));
        }

        var functions = definitions.Functions;
        var last = functions[^1].MainOutput;
        var total = functions.Sum(f => f.StandardLabourMinutes);
        var perUnit = functions.Sum(f => f.StandardLabourPerUnit);

        page.Heading(m.Get("crate.through-all"));
        page.Text(m.Get("crate.sum",
            ("terms", string.Join(" + ", functions.Select(f => Number(f.StandardLabourMinutes)))),
            ("minutes", Number(total)),
            ("perUnit", Number(perUnit)),
            ("unit", Unit(last.Product))));
        page.Table(
            [m.Get("crate.function"), ">" + m.Get("crate.person-minutes"), ">" + m.Get("crate.per-unit", ("unit", Unit(last.Product))),
             ">" + m.Get("crate.longest-chain"), m.Get("crate.chain-steps")],
            functions.Select(f =>
            {
                var chain = f.LongestChain();
                return Row(m.Get(f.Id), Number(f.StandardLabourMinutes), Number(f.StandardLabourPerUnit), Number(chain.Minutes), Steps(chain.Steps));
            }));
        page.Text(m.Get("crate.from-outside"));
        page.Table(
            [m.Get("crate.product"), ">" + m.Get("crate.quantity"), m.Get("crate.unit")],
            Definitions.InputsFromOutside(functions).Select(i => Row(m.Get(i.Product), Number(i.Quantity), Unit(i.Product))));
        page.Text(m.Get("crate.to-outside"));
        page.Table(
            [m.Get("crate.line"), m.Get("crate.product"), ">" + m.Get("crate.quantity"), m.Get("crate.unit")],
            Definitions.OutputsToOutside(functions).Select(o => Row(m.Get(OutputKey(o.Kind)), m.Get(o.Product), Number(o.Quantity), Unit(o.Product))));
        return page;
    }

    private static IReadOnlyList<string> Row(params string[] cells) => cells;

    private static string Number(decimal value) => value.ToString("#,0.###");

    private static string OutputKey(OutputKind kind) => kind switch
    {
        OutputKind.Main => "crate.main",
        OutputKind.ByProduct => "crate.by-product",
        _ => "crate.waste",
    };

    private static string MeasureKey(Measure measure) => "measure." + measure.ToString().ToLowerInvariant();
}
