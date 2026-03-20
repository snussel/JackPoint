using Spectre.Console;
using Spectre.Console.Rendering;

namespace JackPoint;

public class JackPointUI(FeedEngine feed, LoreEngine lore)
{
    private bool _running = true;
    private readonly string _handle = "GhostRun3r";
    private string _statusMsg = "Encrypted tunnel established. Welcome to JackPoint.";

    // Matrix-green palette — all validated Spectre.Console colour names
    private const string ColPrimary = "lime";
    private const string ColDim = "green";
    private const string ColAccent = "chartreuse1";
    private const string ColMuted = "grey50";
    private const string ColWarning = "yellow";
    private const string ColHeader = "lime";

    public void Run()
    {
        feed.Seed();
        AnsiConsole.Clear();

        var inputThread = new Thread(InputLoop) { IsBackground = true };
        inputThread.Start();

        while (_running)
        {
            Render();
            Thread.Sleep(500);
        }

        //AnsiConsole.Clear();
        //AnsiConsole.MarkupLine($"[{ColDim}]Connection terminated. Stay safe out there, chummer.[/]");
        LogoutScreen.Run();
    }

    private const int MinHeight = 30;
    private const int MaxHeight = 42;
    private const int MinWidth = 100;
    private const int MaxWidth = 160;

    private void Render()
    {
        feed.TryGeneratePost(out _);

        // Clamp terminal size to a comfortable band
        var termH = Console.WindowHeight;
        var termW = Console.WindowWidth;
        var height = Math.Clamp(termH, MinHeight, MaxHeight);
        var width = Math.Clamp(termW, MinWidth, MaxWidth);

        // Body rows = total height minus header (5) and footer (3)
        var bodyHeight = height - 5 - 3;

        // How many feed entries fit: each entry is 3 rows (header + text + rule)
        // minus 2 for panel padding top/bottom
        var feedEntries = Math.Max(1, (bodyHeight - 2) / 3);

        var layout = new Layout("Root")
            .SplitRows(
                new Layout("Header").Size(5),
                new Layout("Body").Size(bodyHeight).SplitColumns(
                    new Layout("Lore"),
                    new Layout("Feed").Size(42)
                ),
                new Layout("Footer").Size(3)
            );

        layout["Header"].Update(BuildHeader());
        layout["Lore"].Update(BuildLorePanel());
        layout["Feed"].Update(BuildFeedPanel(feedEntries));
        layout["Footer"].Update(BuildFooter());

        // Set cursor to top-left and write within our clamped area
        AnsiConsole.Cursor.SetPosition(0, 0);
        AnsiConsole.Write(layout);
    }

    // ── Header ────────────────────────────────────────────────────────────────
    private Panel BuildHeader()
    {
        var timeStr = DateTime.Now.ToString("yyyy-MM-dd  HH:mm:ss");

        var col1 = new Markup($"[bold {ColHeader}]░░ JACKPOINT v4.1 ░░[/]\n[{ColDim}]Shadowrunner's Private Node[/]");
        var col2 = new Markup(
            $"[{ColDim}]USER :[/] [{ColAccent}]{Markup.Escape(_handle)}[/]\n" +
            $"[{ColDim}]SIN  :[/] [{ColMuted}]REDACTED[/]");
        var col3 = new Markup(
            $"[{ColMuted}]{Markup.Escape(timeStr)}[/]\n" +
            $"[{ColDim}]ENCRYPTION:[/] [{ColAccent}]AES-4096[/]");

        var grid = new Grid();
        grid.AddColumn(new GridColumn().NoWrap().PadRight(2));
        grid.AddColumn(new GridColumn().Width(32));
        grid.AddColumn(new GridColumn().NoWrap().RightAligned());
        grid.AddRow(col1, col2, col3);

        return new Panel(grid)
        {
            Border = BoxBorder.Double,
            BorderStyle = new Style(Color.Green),
            Padding = new Padding(1, 0),
        };
    }

    // ── Lore panel ────────────────────────────────────────────────────────────
    private Panel BuildLorePanel()
    {
        var topic = lore.Current;
        var page = $"{lore.CurrentIndex + 1}/{lore.TotalTopics}";

        var items = new List<IRenderable>();
        items.Add(new Markup($"[{ColMuted}]TAG:[/] [{ColWarning}]{Markup.Escape(topic.Tag)}[/]   [{ColMuted}]PAGE:[/] [{ColAccent}]{Markup.Escape(page)}[/]   [{ColMuted}]A=PREV  D=NEXT[/]"));
        items.Add(new Rule() { Style = new Style(Color.Green) });
        foreach (var p in topic.BodyParagraphs)
        {
            items.Add(new Markup($"[white]{Markup.Escape(p)}[/]"));
            items.Add(new Text(""));
        }
        items.Add(new Rule($"[{ColDim}]// CHATTER[/]") { Style = new Style(Color.Green), Justification = Justify.Left });
        foreach (var c in topic.Comments)
        {
            var handleStyle = Style.Parse(c.Color);
            var grid = new Grid();
            grid.AddColumn(new GridColumn().NoWrap().Width(16));
            grid.AddColumn();
            grid.AddRow(
                new Text(c.Handle, handleStyle),
                new Text(c.Text, new Style(Color.Grey84))
            );
            items.Add(grid);
        }

        return new Panel(new Rows(items))
        {
            Header = new PanelHeader($"[bold {ColHeader}] {Markup.Escape(topic.Title)} [/]"),
            Border = BoxBorder.Rounded,
            BorderStyle = new Style(Color.Green),
            Padding = new Padding(1, 0, 1, 0),
        };
    }


    // ── Feed panel ────────────────────────────────────────────────────────────
    private Panel BuildFeedPanel(int maxEntries = 10)
    {
        var items = new List<IRenderable>();

        foreach (var msg in feed.Messages.Take(maxEntries))
        {
            var handleStyle = Style.Parse(msg.Color);
            var header = new Grid();
            header.AddColumn(new GridColumn().NoWrap().Width(10));
            header.AddColumn();
            header.AddRow(
                new Text(msg.Timestamp, new Style(Color.Grey50)),
                new Text(msg.Handle, handleStyle)
            );
            items.Add(header);
            items.Add(new Text("  " + msg.Text, new Style(Color.Lime)));
            items.Add(new Rule() { Style = new Style(Color.Grey, decoration: Decoration.Dim) });
        }

        if (items.Count == 0)
            items.Add(new Markup($"[{ColMuted}]... Waiting for chatter ...[/]"));

        return new Panel(new Rows(items))
        {
            Header = new PanelHeader($"[bold {ColHeader}] LIVE FEED [/]"),
            Border = BoxBorder.Rounded,
            BorderStyle = new Style(Color.Green),
            Padding = new Padding(1, 0, 1, 0),
        };
    }

    // ── Footer ────────────────────────────────────────────────────────────────
    private Panel BuildFooter()
    {
        var controls = new Markup($"[{ColDim}][[ A / D ]][/] [{ColAccent}]Browse Lore[/]   [{ColDim}][[ Q ]][/] [{ColAccent}]Disconnect[/]");
        var status = new Markup($"[{ColMuted}]STATUS:[/] [{ColDim}]{Markup.Escape(_statusMsg)}[/]");

        var grid = new Grid();
        grid.AddColumn();
        grid.AddColumn(new GridColumn().RightAligned());
        grid.AddRow(status, controls);

        return new Panel(grid)
        {
            Border = BoxBorder.Rounded,
            BorderStyle = new Style(Color.Green),
            Padding = new Padding(1, 0),
        };
    }

    // ── Input ─────────────────────────────────────────────────────────────────
    private void InputLoop()
    {
        while (_running)
        {
            if (!Console.KeyAvailable) { Thread.Sleep(50); continue; }
            var key = Console.ReadKey(intercept: true);
            switch (key.Key)
            {
                case ConsoleKey.RightArrow:
                case ConsoleKey.D:
                    lore.Next();
                    _statusMsg = $"Loading topic: {lore.Current.Title}";
                    break;
                case ConsoleKey.LeftArrow:
                case ConsoleKey.A:
                    lore.Prev();
                    _statusMsg = $"Loading topic: {lore.Current.Title}";
                    break;
                case ConsoleKey.Q:
                    _running = false;
                    break;
            }
        }
    }
}