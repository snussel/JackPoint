using System;
using System.Collections.Generic;
using System.Text;

namespace JackPoint
{
    public record LoreTopic(string Title, string Tag, string[] BodyParagraphs, Commentary[] Comments);
    public record Commentary(string Handle, string Color, string Text);

    public class LoreEngine
    {
        private int _currentIndex = 0;

        public LoreTopic Current => Topics[_currentIndex];
        public int CurrentIndex => _currentIndex;
        public int TotalTopics => Topics.Length;

        public void Next() => _currentIndex = (_currentIndex + 1) % Topics.Length;
        public void Prev() => _currentIndex = (_currentIndex - 1 + Topics.Length) % Topics.Length;

        public static readonly LoreTopic[] Topics =
    [
        new(
            "The Sixth World: A Primer",
            "WORLD",
            [
                "It's 2075. Magic returned to the world on December 21, 2012 — not with trumpets, but with a geological convulsion that cracked highways and woke things sleeping under the earth. They call it the Awakening. The old rules stopped applying that morning.",
                "Metahumanity followed. Humans gave birth to elves, dwarves, orks, and trolls almost overnight — a process called goblinization that tore families apart and rewrote sociology in a single generation. The United Nations collapsed under the weight of new nations carved from the old by metahuman separatists and corporate armies.",
                "Today, the megacorporations are the real governments. Ares Macrotechnology. Aztechnology. Saeder-Krupp. Shiawase. They have their own laws, their own armies, their own courts. Extraterritoriality means a Renraku facility in Seattle is legally Japanese soil. The local Star can't walk through that door without an invitation.",
                "You live in the cracks between those towers of power. The Shadows are everywhere the corps can't quite reach — or everywhere they need reach without fingerprints. That's where you come in, chummer.",
            ],
            [
                new("FastJack", "bold red", "Twenty years I've been running the Shadows. It doesn't get cleaner. It gets more complicated."),
                new("Netcat", "bold cyan", "The Awakening is taught as history now. Kids in the barrens grew up with a dragon on the corporate board. Wild."),
                new("Bull", "bold yellow", "Don't romanticize it. The cracks are where the rats live too."),
                new("Glitch", "bold green", "Extraterritoriality is the greatest legal scam ever pulled. Change my mind."),
            ]
        ),
        new(
            "Megacorporations: The Big Ten",
            "CORPS",
            [
                "The Corporate Court ranks corporations on a tiered system based on assets, military strength, and political influence. The AAA rating — the Big Ten — represents entities powerful enough to challenge nations. Below them, the AA and A corps scramble for scraps and contracts.",
                "Ares Macrotechnology is America's darling: weapons, aerospace, security. If it kills efficiently and looks patriotic, Ares makes it. Their subsidiary Knight Errant Security handles policing contracts across the UCAS, which should tell you everything about conflict of interest.",
                "Aztechnology operates out of the Aztlan nation — the old Mexico, expanded. They dominate consumer goods and petrochemicals, and rumor ties their executive culture to blood magic practices that would get anyone else black-listed by the Corporate Court. Rumor, of course.",
                "Saeder-Krupp is unique: its majority shareholder and CEO is Lofwyr, a Great Dragon. A literal dragon. Sits in boardrooms. Files earnings reports. Has never lost a negotiation in recorded history. Sleep well.",
            ],
            [
                new("Marcos", "bold magenta", "Knight Errant shot my cousin. Hired them for my building's security last year. Funny world."),
                new("Clockwork", "bold yellow", "Aztechnology's marketing division is the most dangerous thing they produce. Believe that."),
                new("FastJack", "bold red", "I ran a job inside a Saeder-Krupp facility once. Once. We don't talk about that run."),
                new("Netcat", "bold cyan", "A dragon doing quarterly earnings calls is the most 2075 thing I can imagine."),
            ]
        ),
        new(
            "The Matrix: Ghost in the Machine",
            "MATRIX",
            [
                "The old wired Matrix died in 2064 when a rogue AI called Deus — and the counterstrike against it — burned the infrastructure to slag in an event called Crash 2.0. Millions of users were braindead before the servers finished cooling. The corps rebuilt on wireless architecture, and the new Matrix was born.",
                "Everything is wireless now. Your commlink. Your car. Your toaster. Every device broadcasts, connects, negotiates. The world is layered — physical reality sits beneath an Augmented Reality overlay that most people wear like a second skin, icons and data ghosts drifting through public spaces.",
                "Deckers punch through all of that. A cyberdeck and the right programs let you enter systems, spoof credentials, crash ICE, and pull data that was never meant to leave the host. The corps employ their own deckers — and worse, their own AI constructs — to keep intruders out.",
                "Technomancers complicate everything. They interface with the Matrix using only their minds, no hardware required. Nobody fully understands how. The corps collect them like specimens.",
            ],
            [
                new("Netcat", "bold cyan", "Crash 2.0 took my mentor. I don't forgive the AI. I don't forgive the corps that built it either."),
                new("Glitch", "bold green", "Technomancers give me the creeps, and I say that as someone whose brain is half chrome."),
                new("Slamm-0!", "bold blue", "The toaster thing isn't a joke. I once got into a corporate host through a connected coffee machine. Security is a myth."),
                new("FastJack", "bold red", "Everything's wireless. Everything's hackable. Plan accordingly."),
            ]
        ),
        new(
            "Running the Shadows: The Life",
            "RUNNING",
            [
                "A shadowrun is a deniable operation — theft, extraction, destruction, protection, assassination — conducted by freelancers operating outside the law and, more importantly, outside the paper trail. The corp hires a fixer. The fixer hires you. The corp never spoke to you. You never spoke to them. Clean.",
                "The Johnson is whoever's buying your skills. Could be corporate. Could be a crime syndicate. Could be a desperate parent trying to pull a kid out of a cult compound. You don't always know, and you learn quickly that asking too many questions costs you work.",
                "Nuyen is the universal currency — the new yen, pegged to corporate indices rather than any national bank. You'll spend it on ammo, medical attention, bribes, and gear. In that order, usually on the same night.",
                "The golden rule: don't burn your contacts. Every fixer, street doc, arms dealer, and info broker in your network is worth more alive, happy, and trusting you than any single payout. The Shadows run on reputation. Lose yours and you stop getting calls.",
            ],
            [
                new("Bull", "bold yellow", "Every runner who's still alive knows: the job that sounds too good usually is."),
                new("Marcos", "bold magenta", "I asked too many questions on my third run. We lost two people. I stopped asking and started listening."),
                new("FastJack", "bold red", "Your word is your credibility. Your credibility is your life. Simple math."),
                new("Clockwork", "bold yellow", "Nuyen in your pocket is worthless if you're too shot-up to spend it. Negotiate medical into the contract."),
            ]
        ),
        new(
            "Magic in the Sixth World",
            "ARCANA",
            [
                "The Awakening didn't distribute magic evenly. Some people — mages, shamans, adepts — were born able to touch it. Most weren't. The gap that opened between the Awakened and the mundane world is social, political, and sometimes violent.",
                "Hermetic mages approach magic as a formal system — equations, formulae, structured ritual. Shamanic traditions read it as relationship — with spirits, with the urban and natural world, with forces that have personality and will. Both work. They argue about it constantly.",
                "Adepts channel magic inward, hardening their bodies, sharpening their reflexes, honing their senses to supernatural levels. No fireballs. No spirits. Just a human being running faster and hitting harder than physics should strictly allow.",
                "The Astral Plane underlies physical reality. Awakened individuals can perceive it — read the magical aura of people and places — or project into it entirely, leaving their body behind. Corporate facilities are warded against astral intrusion. So are certain criminal operations. Some places have auras that make the hair stand up for reasons nobody wants to investigate.",
            ],
            [
                new("Axis Mundi", "bold magenta", "Hermetic theory is elegant. Shamanic tradition is alive. Neither camp will admit the other has a point."),
                new("Winterhawk", "bold cyan", "I've astrally projected into a Renraku host. The aesthetics were immaculate. Also terrifying."),
                new("Bull", "bold yellow", "I don't do magic. Magic does things I can't predict and I can't put a stop to. I prefer problems I can shoot."),
                new("Netcat", "bold cyan", "The Astral Plane responds to belief and emotion. Barrens neighborhoods look like what you'd expect. Don't go there."),
            ]
        ),
        new(
            "Street Gear: Chrome and Steel",
            "GEAR",
            [
                "Cyberware is the great equalizer. A datajack lets anyone interface with systems directly. Wired reflexes make you faster than biology permits. A smartgun link turns a shaking hand into a steady one. Ares, Renraku, Aztechnology, and a dozen smaller corps manufacture the hardware; back-alley ripperdocs install it for those without corporate medical coverage.",
                "Every piece of chrome you take costs you a fraction of your connection to the Awakened world. Essence — that indefinable quality of selfhood — erodes with every implant. Mages guard their Essence carefully. Street samurai spend it like nuyen on a good night out.",
                "Weapons in the Sixth World follow the same logic as everything else: cheap knockoffs flood the low end, and precision-engineered corporate gear defines the high end. An Ares Predator V pistol has been the baseline sidearm for twenty years. There's a reason for that.",
                "Armor is unglamorous and non-negotiable. An armor jacket stops small arms fire well enough to matter. Mil-spec gear stops more, weighs more, and marks you as either military or someone pretending to be. Both attract attention.",
            ],
            [
                new("Slamm-0!", "bold blue", "A datajack is the best fifty nuyen you will ever spend. Everything else is optional. The jack is not."),
                new("Clockwork", "bold yellow", "I know a ripperdoc who installs used cyberware. You get what you pay for, and sometimes what the last guy left behind."),
                new("Bull", "bold yellow", "Ares Predator. Twenty years. If it were a bad weapon it would have been replaced. Trust the classics."),
                new("FastJack", "bold red", "Armor chafes. Not wearing it chafes more. Source: my left shoulder, 2068."),
            ]
        ),
    ];
    }
}
