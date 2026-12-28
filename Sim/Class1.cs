namespace Sim;

public class Stock
{
    public string Ticker { get; set; } = "";
    public decimal Price { get; set; }
    public decimal AvgCost { get; set; }
    public int Shares { get; set; }
}

public record News(string Ticker, string Headline, decimal Effect, bool IsTrue);

[Flags]
public enum Evidence
{
    None = 0,
    OddTiming = 1,
    PaperTrail = 2,
}

public class Tip
{
    public string Ticker { get; set; } = "";
    public bool Up { get; set; }
    public bool Bought { get; set; }
    public bool Used { get; set; }
    public bool Recorded { get; set; }
}

public class GameState
{
    public int Seed { get; set; } = 1;
    public int Day { get; set; } = 1;
    public int Version { get; set; } = 1;
    public int Heat { get; set; }
    public int Hunger { get; set; } = 100;
    public decimal Cash { get; set; } = 500;
    public decimal Pay => 55m * Math.Clamp(Hunger / 100m, 0.5m, 1m);
    public decimal Rent { get; set; } = 1050;
    public bool Homeless { get; set; }
    public Evidence Evidence { get; set; }
    public bool Arrested => Heat >= 60 && Evidence.HasFlag(Evidence.PaperTrail);
    public bool Banned => Heat >= 60 && !Arrested;
    public bool Dead => Hunger <= 0;
    public bool HasPower { get; set; } = true;
    public Tip? Tip { get; set; }
    public News? Today { get; set; }
    public List<Stock> Stocks { get; set; } =
        new()
        {
            new() { Ticker = "ACME", Price = 20 },
            new() { Ticker = "NOVA", Price = 55 },
        };
}

public static class Simulation
{
    public static void PublishNews(GameState s)
    {
        var rng = new Random(s.Seed * 1000 + s.Day + 500_000);
        var stock = s.Stocks[rng.Next(s.Stocks.Count)];
        var good = rng.Next(2) == 0;
        var headline = good
            ? $"{stock.Ticker} rumored to land a big contract."
            : $"{stock.Ticker} rumored to be under investigation.";
        var tipRng = new Random(s.Seed * 1000 + s.Day + 900_000);

        s.Today = new News(stock.Ticker, headline, good ? 0.08m : -0.08m, rng.NextDouble() < 0.75);

        s.Tip =
            tipRng.NextDouble() < 0.2
                ? new Tip
                {
                    Ticker = s.Stocks[tipRng.Next(s.Stocks.Count)].Ticker,
                    Up = tipRng.Next(2) == 0,
                    Recorded = tipRng.Next(2) == 0,
                }
                : null;
    }

    public static bool Trade(GameState s, string ticker, int qty)
    {
        var stock = s.Stocks.Find(x => x.Ticker == ticker);

        if (stock == null || stock.Shares + qty < 0 || stock.Price * qty > s.Cash)
            return false;

        if (qty != 0 && s.Tip is { Bought: true, Used: false } tip && tip.Ticker == ticker)
        {
            tip.Used = true;
            s.Heat += 25;
            s.Evidence |= Evidence.OddTiming;
            if (tip.Recorded)
                s.Evidence |= Evidence.PaperTrail;
        }
        s.Cash -= stock.Price * qty;

        if (qty > 0)
            stock.AvgCost =
                (stock.AvgCost * stock.Shares + stock.Price * qty) / (stock.Shares + qty);
        stock.Shares += qty;

        if (stock.Shares == 0)
            stock.AvgCost = 0;

        return true;
    }

    public static bool BuyTip(GameState s)
    {
        if (s.Tip is not { Bought: false } || s.Cash < 100)
            return false;
        s.Cash -= 100;
        s.Tip.Bought = true;
        return true;
    }

    public static bool Eat(GameState s)
    {
        if (s.Cash < 29 || s.Hunger >= 100)
            return false;
        s.Cash -= 29;
        s.Hunger = Math.Max(100, s.Hunger + 40);
        return true;
    }

    public static void EndDay(GameState s)
    {
        var rng = new Random(s.Seed * 1000 + s.Day);

        foreach (var stock in s.Stocks)
        {
            var change = (decimal)(rng.NextDouble() * 0.10 - 0.05);

            if (s.Today is { IsTrue: true } n && n.Ticker == stock.Ticker)
                change += n.Effect;

            if (s.Tip is { } t && t.Ticker == stock.Ticker)
                change += t.Up ? 0.15m : -0.15m;
            stock.Price = Math.Max(0.01m, Math.Round(stock.Price * (1 + change), 2));
        }

        // Uber pay
        s.Cash += s.Pay;

        // Food
        s.Hunger -= 35;

        // Rent
        if (s.Day % 30 == 0)
        {
            s.Homeless = s.Cash < s.Rent;
            if (!s.Homeless)
                s.Cash -= s.Rent;
        }

        s.Heat = Math.Max(0, s.Heat - 2);
        if (s.Day % 30 == 3)
        {
            s.HasPower = s.Cash >= 40;
            if (s.HasPower)
                s.Cash -= 40;
        }
        s.Day++;
        PublishNews(s);
    }
}
