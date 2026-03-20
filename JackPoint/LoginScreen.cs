using Spectre.Console;
using System;
using System.Threading;

namespace JackPoint
{
    public static class LoginScreen
    {
        private const string ColPrimary  = "lime";
        private const string ColDim      = "green";
        private const string ColAccent   = "chartreuse1";
        private const string ColMuted    = "grey50";
        private const string ColWarning  = "yellow";
        private const string ColDanger   = "red";

        // Fake IP/node strings for flavour
        private static readonly string[] RelayNodes =
        [
            "TOR-EXIT-NODE-7.anon.matrix:4096",
            "PROXY-CHAIN: SEA >> SPRAWL >> NULL-IC >> JACKPOINT",
            "ROUTING VIA: Nexus-3 [Redmond Barrens Backbone]",
            "TUNNEL: AES-4096 / FRAG-ENCRYPT / NO-LOG",
        ];

        private static readonly Random _rng = new();

        public static bool Run()
        {
            Console.Clear();
            Console.CursorVisible = false;

            DrawBanner();
            Thread.Sleep(400);

            PrintStep("Initialising anonymous routing layer...", 600);
            PrintRelayChain();
            Thread.Sleep(300);

            PrintStep("Negotiating encrypted handshake...", 500);
            SimulateProgress("HANDSHAKE", ColDim, 40);
            Thread.Sleep(200);

            PrintStep("Verifying node certificates...", 400);
            SimulateProgress("CERT CHECK", ColDim, 30);
            Thread.Sleep(200);

            // Credential prompt
            Console.WriteLine();
            AnsiConsole.MarkupLine($"[{ColMuted}]──────────────────────────────────────────────────────[/]");
            AnsiConsole.MarkupLine($"[bold {ColAccent}] JACKPOINT AUTHENTICATION REQUIRED[/]");
            AnsiConsole.MarkupLine($"[{ColMuted}]──────────────────────────────────────────────────────[/]");
            Console.WriteLine();

            var handle = AnsiConsole.Ask<string>($"[{ColDim}] HANDLE >[/]");
            // Restore markup colour after input
            //AnsiConsole.MarkupLine($"[/]");

            // Password — mask with asterisks
            AnsiConsole.Markup($"[{ColDim}] PASSPHRASE >[/] ");
            var passphrase = ReadMasked();
            Console.WriteLine();
            Console.WriteLine();

            // Fake authentication sequence
            AnsiConsole.MarkupLine($"[{ColMuted}]──────────────────────────────────────────────────────[/]");
            PrintStep($"Authenticating [{handle}]...", 700);
            SimulateProgress("AUTH", ColWarning, 50);
            Thread.Sleep(300);

            PrintStep("Cross-referencing SIN scrubber...", 500);
            SimulateProgress("SIN SCRUB", ColDim, 35);
            Thread.Sleep(200);

            PrintStep("Verifying runner reputation index...", 600);
            SimulateProgress("REP INDEX", ColDim, 45);
            Thread.Sleep(300);

            // Simulate a brief "scare" — ICE detection
            Console.WriteLine();
            AnsiConsole.MarkupLine($"[bold {ColDanger}] !! INTRUSION COUNTERMEASURE PING DETECTED[/]");
            Thread.Sleep(300);
            AnsiConsole.MarkupLine($"[{ColWarning}]    Deploying spoof packet...[/]");
            Thread.Sleep(500);
            SimulateProgress("SPOOF", ColWarning, 25);
            Thread.Sleep(200);
            AnsiConsole.MarkupLine($"[{ColDim}]    ICE trace neutralised. Continuing.[/]");
            Thread.Sleep(400);

            // Final confirmation
            Console.WriteLine();
            PrintStep("Establishing secure tunnel...", 600);
            SimulateProgress("TUNNEL", ColPrimary, 60);
            Thread.Sleep(300);

            Console.WriteLine();
            AnsiConsole.MarkupLine($"[bold {ColPrimary}] ██ ACCESS GRANTED — WELCOME TO JACKPOINT, {handle.ToUpper()} ██[/]");
            Thread.Sleep(1200);

            // Wipe login screen before handing off
            Console.Clear();
            return true;
        }

        // ── Banner ────────────────────────────────────────────────────────────
        private static void DrawBanner()
        {
            Console.WriteLine();
            AnsiConsole.MarkupLine($"[bold {ColPrimary}]     ░░░░ JACKPOINT ░░░░[/]");
            AnsiConsole.MarkupLine($"[{ColDim}]     Shadowrunner Private Node — v4.1[/]");
            AnsiConsole.MarkupLine($"[{ColMuted}]     Unauthorised access is prosecuted under Corporate Law.[/]");
            AnsiConsole.MarkupLine($"[{ColMuted}]     (Not that you care.)[/]");
            Console.WriteLine();
            AnsiConsole.MarkupLine($"[{ColMuted}]──────────────────────────────────────────────────────[/]");
            Console.WriteLine();
        }

        // ── Relay chain printout ──────────────────────────────────────────────
        private static void PrintRelayChain()
        {
            foreach (var node in RelayNodes)
            {
                AnsiConsole.MarkupLine($"  [{ColMuted}]>>[/] [{ColDim}]{Markup.Escape(node)}[/]");
                Thread.Sleep(120);
            }
        }

        // ── Animated progress bar ─────────────────────────────────────────────
        private static void SimulateProgress(string label, string colour, int steps)
        {
            AnsiConsole.Markup($"  [{ColMuted}]{Markup.Escape(label.PadRight(12))}[/] [{colour}][/]");

            for (int i = 0; i < steps; i++)
            {
                AnsiConsole.Markup($"[{colour}]█[/]");
                Thread.Sleep(_rng.Next(18, 55));
            }

            AnsiConsole.MarkupLine($" [{ColPrimary}]OK[/]");
        }

        // ── Step label ────────────────────────────────────────────────────────
        private static void PrintStep(string text, int delayMs)
        {
            AnsiConsole.MarkupLine($"[{ColDim}] >> {Markup.Escape(text)}[/]");
            Thread.Sleep(delayMs);
        }

        // ── Masked password input ─────────────────────────────────────────────
        private static string ReadMasked()
        {
            //AnsiConsole.Markup($"[lime]");
            var prev = Console.ForegroundColor;
            Console.ForegroundColor = ConsoleColor.Green;
            var pass = new System.Text.StringBuilder();
            while (true)
            {
                var key = Console.ReadKey(intercept: true);
                if (key.Key == ConsoleKey.Enter) break;
                if (key.Key == ConsoleKey.Backspace)
                {
                    if (pass.Length > 0)
                    {
                        pass.Remove(pass.Length - 1, 1);
                        Console.Write("\b \b");
                    }
                }
                else
                {
                    pass.Append(key.KeyChar);
                    Console.Write('*');
                }
            }
            Console.ForegroundColor = prev;
            return pass.ToString();
        }
    }
}