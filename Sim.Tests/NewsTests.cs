using Sim;

public class NewsTests
{
    [Fact]
    public void FollowingNewsBeatsIgnoringIt()
    {
        decimal follow = 0,
            ignore = 0;
        int followed = 0,
            all = 0;

        for (int seed = 1; seed <= 500; seed++)
        {
            var s = new GameState { Seed = seed };
            Simulation.PublishNews(s);

            for (int day = 0; day < 30; day++)
            {
                var news = s.Today!;
                var before = s.Stocks.ToDictionary(x => x.Ticker, x => x.Price);
                Simulation.EndDay(s);

                foreach (var x in s.Stocks)
                {
                    var r = x.Price / before[x.Ticker] - 1;
                    ignore += r;
                    all++;
                    if (x.Ticker == news.Ticker && news.Effect > 0)
                    {
                        follow += r;
                        followed++;
                    }
                }
            }
        }

        Assert.True(follow / followed > ignore / all + 0.03m);
    }
}
