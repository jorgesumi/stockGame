using Sim;

var path = "save.json";
var s = SaveGame.Load(path) ?? new GameState();
if (s.Today == null)
    Simulation.PublishNews(s);

var showMenu = true;

while (!s.Dead && !s.Banned && !s.Arrested)
{
    if (showMenu)
    {
        Console.Clear();

        Console.WriteLine($"NEWS: {s.Today?.Headline}");
        Console.WriteLine("========================");
        Console.WriteLine(
            $"Day {s.Day}  Cash ${s.Cash:F2}  Heat: {s.Heat} {(s.Homeless ? "  (homeless)" : "")}"
        );
        Console.Write("-----------------------\n");
        foreach (var x in s.Stocks)
            Console.WriteLine(
                $"{x.Ticker} | ${x.Price:F2} | owned: {x.Shares} | avg ${x.AvgCost:F2} | P/L ${(x.Price - x.AvgCost) * x.Shares:F2}"
            );

        Console.WriteLine("-----------------------");
        Console.WriteLine(" => Buy(TICKER, QTY)\n => Sell(TICKER, QTY)");
        if (s.Tip is { Bought: false })
            Console.WriteLine($" => Tip($100) {(s.Tip.Recorded ? "texts" : "whispers")}");
        Console.WriteLine(" => Next\n => Save \n => Quit");
        Console.WriteLine("-----------------------");
        showMenu = false;
    }

    var p = (Console.ReadLine() ?? "quit").Split(' ', StringSplitOptions.RemoveEmptyEntries);

    if (p is ["quit"])
        break;

    if (p is ["next"])
    {
        Simulation.EndDay(s);
        showMenu = true;
    }
    else if (p is ["save"])
    {
        SaveGame.Save(s, path);
        Console.WriteLine("Saved.");
    }
    else if (p is ["tip"] && Simulation.BuyTip(s))
        Console.WriteLine($"{s.Tip!.Ticker} will go {(s.Tip.Up ? "up" : "down")} tomorrow.");
    else if (
        p is [("buy" or "sell") and var cmd, var t, var n]
        && int.TryParse(n, out var q)
        && q > 0
        && Simulation.Trade(s, t.ToUpper(), cmd == "buy" ? q : -q)
    )
    {
        Console.WriteLine($"Done. Cash ${s.Cash:F2}");

        var held = s.Stocks.Find(x => x.Ticker == t.ToUpper())!;

        if (held.Shares > 0)
            Console.WriteLine($"{held.Ticker}: {held.Shares} shares, avg ${held.AvgCost:F2}");
    }
    else
        Console.WriteLine("Can't do that.");
}

if (s.Banned)
    Console.WriteLine("The SEC has banned you from trading.");
if (s.Dead)
    Console.WriteLine("You starved.");
if (s.Arrested)
    Console.WriteLine("You've been arrested. They have your messages.");
