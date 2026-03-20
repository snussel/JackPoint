using Spectre.Console;
using System;
using System.Threading;

namespace JackPoint
{
    public static class LogoutScreen
    {
        private const string ColPrimary = "lime";
        private const string ColDim = "green";
        private const string ColAccent = "chartreuse1";
        private const string ColMuted = "grey50";
        private const string ColWarning = "yellow";
        private const string ColDanger = "red";

        private static readonly Random _rng = new();

        private static readonly string[] WipeTargets =
        [
            "SESSION KEYS",
            "AUTH TOKENS",
            "ROUTING TABLE",
            "DNS CACHE",
            "MATRIX HANDSHAKE LOG",
            "PROXY CHAIN RECORDS",
            "COMMLINK ECHO DATA",
            "BUFFER FRAGMENTS",
            "TEMP HOST COOKIES",
            "ENCRYPTED TUNNEL CERT",
            "SIN SCRUBBER LOG",
            "ICE INTERACTION TRACE",
        ];

        private static readonly string[] FinalLines =
        [
            "You were never here.",
            "Ghost protocol complete.",
            "No trace. No trail. No name.",
            "The Shadows don't remember you. That's the point.",
            "Clean exit. Stay low out there.",
        ];

        public static void Run()
        {
            Console.Clear();
            Console.CursorVisible = false;

            Console.WriteLine();
            AnsiConsole.MarkupLine($"[bold {ColWarning}] !! INITIATING SECURE DISCONNECT[/]");
            AnsiConsole.MarkupLine($"[{ColMuted}]──────────────────────────────────────────────────────[/]");
            Console.WriteLine();

            Thread.Sleep(400);

            // Wipe each data category
            PrintStep("Terminating encrypted tunnel...", 500);
            SimulateProgress("TUNNEL KILL", ColDim, 35);
            Thread.Sleep(200);

            PrintStep("Purging session data...", 300);
            foreach (var target in WipeTargets)
            {
                SimulateWipe(target);
                Thread.Sleep(_rng.Next(60, 180));
            }

            Console.WriteLine();
            PrintStep("Overwriting memory buffers...", 400);
            SimulateProgress("MEM WIPE", ColWarning, 50);
            Thread.Sleep(200);

            PrintStep("Spoofing disconnect signature...", 500);
            SimulateProgress("SPOOF SIG", ColDim, 40);
            Thread.Sleep(200);

            PrintStep("Collapsing proxy chain...", 400);
            SimulateCollapsingChain();
            Thread.Sleep(300);

            PrintStep("Verifying zero trace...", 600);
            SimulateProgress("TRACE CHECK", ColDim, 45);
            Thread.Sleep(400);

            Console.WriteLine();
            AnsiConsole.MarkupLine($"[{ColMuted}]──────────────────────────────────────────────────────[/]");
            AnsiConsole.MarkupLine($"[bold {ColPrimary}] ██ WIPE COMPLETE. JACKPOINT OFFLINE. ██[/]");
            Console.WriteLine();

            var farewell = FinalLines[_rng.Next(FinalLines.Length)];
            AnsiConsole.MarkupLine($"[{ColMuted}]  {Markup.Escape(farewell)}[/]");
            Console.WriteLine();

            Thread.Sleep(1800);
            Console.Clear();
        }

        // ── Wipe a single named target ─────────────────────────────────────────
        private static void SimulateWipe(string target)
        {
            var padded = target.PadRight(28);
            AnsiConsole.Markup($"  [{ColMuted}]WIPE [{ColWarning}]{Markup.Escape(padded)}[/][/] ");

            // Short random bar
            var steps = _rng.Next(12, 28);
            var prev = Console.ForegroundColor;
            Console.ForegroundColor = ConsoleColor.DarkGreen;
            for (int i = 0; i < steps; i++)
            {
                Console.Write('░');
                Thread.Sleep(_rng.Next(8, 25));
            }
            Console.ForegroundColor = prev;

            AnsiConsole.MarkupLine($" [{ColAccent}]PURGED[/]");
        }

        // ── Proxy chain collapsing animation ──────────────────────────────────
        private static void SimulateCollapsingChain()
        {
            string[] chain = ["JACKPOINT", "NULL-IC", "SPRAWL", "SEA", "TOR-EXIT"];
            foreach (var node in chain)
            {
                AnsiConsole.MarkupLine($"  [{ColMuted}]>> NODE [{ColDanger}]{Markup.Escape(node)}[/] DROPPED[/]");
                Thread.Sleep(_rng.Next(100, 220));
            }
        }

        // ── Shared helpers ─────────────────────────────────────────────────────
        private static void SimulateProgress(string label, string colour, int steps)
        {
            AnsiConsole.Markup($"  [{ColMuted}]{Markup.Escape(label.PadRight(12))}[/] [{colour}][/]");

            var prev = Console.ForegroundColor;
            Console.ForegroundColor = ConsoleColor.Green;
            for (int i = 0; i < steps; i++)
            {
                Console.Write('█');
                Thread.Sleep(_rng.Next(18, 55));
            }
            Console.ForegroundColor = prev;

            AnsiConsole.MarkupLine($" [{ColPrimary}]OK[/]");
        }

        private static void PrintStep(string text, int delayMs)
        {
            AnsiConsole.MarkupLine($"[{ColDim}] >> {Markup.Escape(text)}[/]");
            Thread.Sleep(delayMs);
        }
    }
}