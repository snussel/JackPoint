using Spectre.Console;

namespace JackPoint
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.Title = "JackPoint";
            Console.WriteLine("Hello, World!");

            Console.OutputEncoding = System.Text.Encoding.UTF8;
            Console.CursorVisible = false;

            // Run the secure login sequence before entering the main UI
            if (!LoginScreen.Run())
            {
                AnsiConsole.MarkupLine("[red]Authentication failed. Connection terminated.[/]");
                return;
            }

            var feed = new FeedEngine();
            var lore = new LoreEngine();
            var ui = new JackPointUI(feed, lore);

            ui.Run();
        }
    }
}
