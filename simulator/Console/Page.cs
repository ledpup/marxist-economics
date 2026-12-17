using System.Text;
using Spectre.Console;

namespace Simulator.App;

/// <summary>
/// What a report says, laid out once and written twice: to the console with Spectre.Console,
/// and to a Markdown file in the repository's portable Markdown (GFM).
/// </summary>
internal sealed class Page
{
    private readonly List<object> blocks = [];

    public Page Heading(string text) { blocks.Add(new HeadingBlock(text)); return this; }

    public Page Text(string text) { blocks.Add(new TextBlock(text)); return this; }

    /// <summary>A table. Columns whose header starts with '>' are right-aligned (numbers).</summary>
    public Page Table(IReadOnlyList<string> headers, IEnumerable<IReadOnlyList<string>> rows)
    {
        blocks.Add(new TableBlock(headers, rows.ToList()));
        return this;
    }

    /// <summary>
    /// A log: one line per event. On screen, lines in columns with the kind in its colour;
    /// in Markdown, a table. Columns: time, kind, hours (right-aligned), what happened.
    /// </summary>
    public Page Log(IReadOnlyList<string> headers, IEnumerable<LogLine> lines)
    {
        blocks.Add(new LogBlock(headers, lines.ToList()));
        return this;
    }

    public void WriteToConsole()
    {
        foreach (var block in blocks)
        {
            switch (block)
            {
                case HeadingBlock h:
                    AnsiConsole.Write(new Rule($"[bold]{Markup.Escape(h.Text)}[/]").LeftJustified());
                    break;
                case TextBlock t:
                    AnsiConsole.WriteLine(t.Text);
                    break;
                case TableBlock t:
                    var table = new Table();
                    foreach (var header in t.Headers)
                        table.AddColumn(new TableColumn(Name(header)) { Alignment = Right(header) ? Justify.Right : Justify.Left });
                    foreach (var row in t.Rows)
                        table.AddRow(row.Select(cell => new Text(cell)));
                    AnsiConsole.Write(table);
                    break;
                case LogBlock l:
                    int Width(Func<LogLine, string> cell) => l.Lines.Max(x => cell(x).Length);
                    var (time, kind, hours) = (Width(x => x.Time), Width(x => x.Kind), Width(x => x.Hours));
                    foreach (var line in l.Lines)
                        AnsiConsole.MarkupLine(
                            $"{Markup.Escape(line.Time.PadRight(time))}  [{line.Colour}]{Markup.Escape(line.Kind.PadRight(kind))}[/]  " +
                            $"{Markup.Escape(line.Hours.PadLeft(hours))}  {Markup.Escape(line.Text)}");
                    break;
            }
            AnsiConsole.WriteLine();
        }
    }

    public string ToMarkdown(string title)
    {
        var md = new StringBuilder();
        md.Append("# ").Append(title).Append("\n\n");
        foreach (var block in blocks)
        {
            switch (block)
            {
                case HeadingBlock h:
                    md.Append("## ").Append(h.Text).Append('\n');
                    break;
                case TextBlock t:
                    md.Append(t.Text).Append('\n');
                    break;
                case TableBlock t:
                    md.Append("| ").AppendJoin(" | ", t.Headers.Select(Name)).Append(" |\n");
                    md.Append("| ").AppendJoin(" | ", t.Headers.Select(h => Right(h) ? "---:" : "---")).Append(" |\n");
                    foreach (var row in t.Rows)
                        md.Append("| ").AppendJoin(" | ", row.Select(c => c.Replace("|", "\\|"))).Append(" |\n");
                    break;
                case LogBlock l:
                    md.Append("| ").AppendJoin(" | ", l.Headers).Append(" |\n");
                    md.Append("| --- | --- | ---: | --- |\n");
                    foreach (var line in l.Lines)
                        md.Append("| ").AppendJoin(" | ", new[] { line.Time, line.Kind, line.Hours, line.Text }.Select(c => c.Replace("|", "\\|"))).Append(" |\n");
                    break;
            }
            md.Append('\n');
        }
        return md.ToString();
    }

    private static bool Right(string header) => header.StartsWith('>');
    private static string Name(string header) => header.TrimStart('>');

    private sealed record HeadingBlock(string Text);
    private sealed record TextBlock(string Text);
    private sealed record TableBlock(IReadOnlyList<string> Headers, IReadOnlyList<IReadOnlyList<string>> Rows);
    private sealed record LogBlock(IReadOnlyList<string> Headers, IReadOnlyList<LogLine> Lines);
}

/// <summary>One line of a log. The kind is a word, so nothing depends on its colour (a Spectre.Console colour name).</summary>
internal sealed record LogLine(string Time, string Kind, string Colour, string Text, string Hours);
