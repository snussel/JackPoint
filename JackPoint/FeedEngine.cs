using System;
using System.Collections.Generic;
using System.Text;

namespace JackPoint
{
    public record FeedMessage(string Handle, string Color, string Text, string Timestamp);
    public class FeedEngine
    {
        private readonly List<FeedMessage> _messages = [];
        private readonly Random _rng = new();
        private DateTime _lastPost = DateTime.MinValue;

        public IReadOnlyList<FeedMessage> Messages => _messages;

        private static readonly (string Handle, string Color)[] Regulars =
[
    ("FastJack",    "bold red"),
        ("Netcat",      "bold cyan"),
        ("Bull",        "bold yellow"),
        ("Glitch",      "bold green"),
        ("Slamm-0!",    "bold blue"),
        ("Clockwork",   "bold yellow"),
        ("Marcos",      "bold magenta"),
        ("Winterhawk",  "bold white"),
        ("Axis Mundi",  "bold magenta"),
        (">_Ka-ge",     "bold grey50"),
        ("Pistons",     "bold yellow"),
        ("Mihoshi Oni", "bold cyan"),
    ];

        private static readonly string[] FeedPosts =
[
    "Anyone else notice Knight Errant checkpoints doubled in the Redmond barrens this week? Something's moving.",
        "Word from a contact in Aztlan: new blood magic legislation. 'Regulation.' Sure.",
        "Good run last night. Everybody walked out. That's a win in my book.",
        "Lofwyr published a shareholder letter today. Nine pages. I read all of it. I don't know why I did that.",
        "Street doc I vouched for just got raided by Lone Star. Moving this to the private channel.",
        "If anyone needs a rigger for a short-notice gig in the CAS, I know a reliable one. Ping me.",
        "The new Renraku commlink firmware has a backdoor. Not a maybe. A confirmed backdoor. Update nothing.",
        "Lost a runner today. Good person. The Shadows don't care about good people.",
        "Reminder: wards don't work if you didn't set them properly. Ask me how I know.",
        "Three days since I slept. Matrix deep dive. Found something I wasn't supposed to. Now I can't stop thinking about it.",
        "Fixer I know just got burned by a Johnson. Full details available. You want the name, you owe me.",
        "The trid is running a puff piece on Aztechnology's humanitarian work in Amazonia. I can't stop laughing.",
        "Anyone have a contact in DocWagon? Negotiating a premium contract and the rep sounds like he's reading from a script.",
        "Newly awakened teenager wandered into my neighborhood. Got her to a shaman I trust before the corps noticed. Win.",
        "Wired Reflex 2 installation went clean. First twelve hours are disorienting. Everything feels like it's moving slow.",
        "Job went sideways. Everyone lived. Nobody got paid. I'm calling that a philosophical success.",
        "The ghoul problem in the Ork Underground is getting worse. The city isn't going to help. Surprised? Neither am I.",
        "Somebody's using my old alias for runs in Hamburg. Not me. Whoever it is, stop. You're going to get me killed.",
        "Overheard at a meet: a Johnson offered 50k nuyen for a data extraction from Mitsuhama. Either the data's priceless or it's a setup.",
        "Reminder to new runners: always get paid half upfront. Always.",
        "Dragon was spotted near the Salish-Shidhe border. Not Lofwyr. Different dragon. Nobody's claiming it.",
        "My contact at Lone Star says they're contracting with Ares for surveillance drones over the Sprawl. Sleep tight.",
        "Good fake SINs are getting harder to source since the Mitsuhama registry push. Prices are up 40% in six weeks.",
        "Saw a technomancer sprite manifest in a coffeeshop host. The barista had no idea. The sprite was just... curious.",
        "Took a legit corporate job once. For about six hours. Then I remembered why I run shadows.",
        "New strain of HMHVV moving through Puyallup. If your contacts are in that area, check in.",
        "I've run with elves, orks, trolls, dwarves, humans, a shapeshifter, and once a free spirit. The spirit was the most reliable.",
        "Anyone got eyes on the Rat Shaman collective near Tacoma? They've gone quiet and quiet is never good.",
        "Just patched a zero-day in the GridGuide traffic system. You're welcome, Seattle.",
        "My fixer just sent me a job posting that was clearly written by someone who has never met a shadowrunner. Good morning.",
    ];

        public bool TryGeneratePost(out FeedMessage? message)
        {
            message = null;
            var now = DateTime.Now;
            var interval = TimeSpan.FromSeconds(_rng.Next(4, 12));
            if (now - _lastPost < interval) return false;

            _lastPost = now;
            var (handle, color) = Regulars[_rng.Next(Regulars.Length)];
            var text = FeedPosts[_rng.Next(FeedPosts.Length)];
            var ts = now.ToString("HH:mm:ss");

            message = new FeedMessage(handle, color, text, ts);
            _messages.Insert(0, message);
            if (_messages.Count > 60) _messages.RemoveAt(_messages.Count - 1);
            return true;
        }

        public void Seed()
        {
            // Pre-populate with a handful of messages so the feed isn't empty at launch
            var now = DateTime.Now;
            for (int i = 5; i >= 0; i--)
            {
                var (handle, color) = Regulars[_rng.Next(Regulars.Length)];
                var text = FeedPosts[_rng.Next(FeedPosts.Length)];
                var ts = now.AddMinutes(-i * 2).ToString("HH:mm:ss");
                _messages.Add(new FeedMessage(handle, color, text, ts));
            }
        }

    }
}
