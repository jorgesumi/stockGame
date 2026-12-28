using Microsoft.Xna.Framework;
using Myra;
using Myra.Graphics2D.Brushes;
using Myra.Graphics2D.UI;
using Sim;

namespace Game;

public class Game1 : Microsoft.Xna.Framework.Game
{
    private readonly GraphicsDeviceManager _graphics;
    private readonly GameState _state = new();
    private Desktop _desktop;
    private Grid _table;
    private Label _status,
        _stats,
        _news;
    private HorizontalProgressBar _hunger;

    public Game1()
    {
        _graphics = new GraphicsDeviceManager(this)
        {
            PreferredBackBufferWidth = 1280,
            PreferredBackBufferHeight = 720,
        };
        IsMouseVisible = true;
    }

    protected override void LoadContent()
    {
        MyraEnvironment.Game = this;
        Simulation.PublishNews(_state);

        _stats = new Label();
        _status = new Label();
        _news = new Label();
        _table = new Grid { ColumnSpacing = 16, RowSpacing = 8 };
        _hunger = new HorizontalProgressBar
        {
            Minimum = 0,
            Maximum = 100,
            Width = 200,
        };

        var root = new VerticalStackPanel { Spacing = 12 };
        root.Widgets.Add(_status);
        root.Widgets.Add(_news);
        root.Widgets.Add(_table);
        root.Widgets.Add(MakeButton("End day", () => Simulation.EndDay(_state)));
        root.Widgets.Add(MakeButton("Eat ($29)", () => Simulation.Eat(_state)));

        var stats = new VerticalStackPanel { Spacing = 9 };
        stats.Widgets.Add(_stats);
        stats.Widgets.Add(new Label { Text = "Food" });
        stats.Widgets.Add(_hunger);

        _desktop = new Desktop();
        new Window { Title = "Terminal", Content = root }.Show(_desktop, new Point(40, 40));
        Refresh();
        var statsWindow = new Window
        {
            Title = "Stats",
            Content = stats,
            DragDirection = DragDirection.None,
        };
        statsWindow.CloseButton.Visible = false;
        statsWindow.Show(_desktop, new Point(600, 0));
    }

    private Button MakeButton(string text, System.Action action)
    {
        var button = new Button { Content = new Label { Text = text } };
        button.Click += (_, _) =>
        {
            if (_state.Dead || _state.Banned || _state.Arrested)
                return;
            action();
            Refresh();
        };
        return button;
    }

    private void Refresh()
    {
        _hunger.Value = _state.Hunger;
        _status.Text = $"Cash ${_state.Cash:F2}";
        _stats.Text = $"Day {_state.Day}  Heat {_state.Heat} Pay {_state.Pay:F2}";
        _news.Text = _state.Today?.Headline ?? "";
        _table.Widgets.Clear();

        for (var row = 0; row < _state.Stocks.Count; row++)
        {
            var stock = _state.Stocks[row];
            Add(new Label { Text = stock.Ticker }, 0, row);
            Add(new Label { Text = $"${stock.Price:F2}" }, 1, row);
            Add(new Label { Text = $"{stock.Shares} owned" }, 2, row);
            Add(MakeButton("Buy", () => Simulation.Trade(_state, stock.Ticker, 1)), 3, row);
            Add(MakeButton("Sell", () => Simulation.Trade(_state, stock.Ticker, -1)), 4, row);
        }
    }

    private void Add(Widget widget, int column, int row)
    {
        Grid.SetColumn(widget, column);
        Grid.SetRow(widget, row);
        _table.Widgets.Add(widget);
    }

    protected override void Draw(GameTime gameTime)
    {
        GraphicsDevice.Clear(Color.DarkSlateGray);
        _desktop.Render();
        base.Draw(gameTime);
    }
}
