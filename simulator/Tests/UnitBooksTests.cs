using System.Text.Json;
using Simulator.Engine;

namespace Simulator.Tests;

public class UnitBooksTests
{
    private static string BookFactory =>
        File.ReadAllText(Path.Combine(AppContext.BaseDirectory, "scenarios", "book-factory.json"));

    [Fact]
    public void Money_books_convert_to_the_books_hours()
    {
        // Fundamental Principles, 17 c: Mark 1,000 = 1,250 hours, Mark 49,000 = 61,250 hours.
        var scenario = Scenario.Parse(BookFactory);
        var books = UnitBooks.Open(scenario.Unit, new KeyNumber(scenario.MoneyPerHour));

        Assert.Equal(Hours.From(1_250), books.F);
        Assert.Equal(Hours.From(61_250), books.C);
        Assert.Equal(Hours.From(62_500), books.L);
    }

    [Fact]
    public void The_production_equation_matches_the_book()
    {
        // Fundamental Principles, 7 d: 125,000 hours for 40,000 pairs, 3.125 a pair.
        var books = new UnitBooks(Hours.From(1_250), Hours.From(61_250), Hours.From(62_500), 40_000);

        Assert.Equal(Hours.From(125_000), books.Product);
        Assert.Equal(3.125m, books.HoursPerItem);
    }

    [Fact]
    public void Conversion_rounds_to_the_nearest_second()
    {
        // 1 in money at 0.70 an hour is 5,142.857 seconds.
        Assert.Equal(5_143, new KeyNumber(0.70m).Convert(1).Seconds);
    }

    [Fact]
    public void A_misspelt_field_is_an_error()
    {
        Assert.Throws<JsonException>(() => Scenario.Parse(BookFactory.Replace("hoursWorked", "hoursWorkd")));
    }
}
