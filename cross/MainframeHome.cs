using System;
using System.Collections.Generic;
using System.Linq;
using Avalonia;
using Avalonia.Automation;
using Avalonia.Controls;
using Avalonia.Input;
using Avalonia.Interactivity;
using Avalonia.Media;
using System.Threading;
using Avalonia.Threading;

namespace CapriDesktop
{
    // The glass ground behind the glass widgets: wine glow at the top fading down, a 32px grid and scanlines.
    internal sealed class GlassGround : Control
    {
        public override void Render(DrawingContext context)
        {
            if (Bounds.Width <= 0 || Bounds.Height <= 0) return;
            int look = MainframeTheme.GlassShade;
            Color ground = MainframeTheme.GlassA("#160A0E", 1), glow = MainframeTheme.GlassA("#6E1622", .24), grid = MainframeTheme.GlassA("#FF5F58", 14 / 255.0), scan = MainframeTheme.GlassA("#FFFFFF", 6 / 255.0);
            if (look > 0) { ground = MainframeTheme.MapGlass(ground, look); glow = MainframeTheme.MapGlass(glow, look); grid = MainframeTheme.MapGlass(grid, look); scan = MainframeTheme.MapGlass(scan, look); }
            var box = new Rect(0, 0, Bounds.Width, Bounds.Height);
            context.DrawRectangle(new SolidColorBrush(ground), null, box);
            var wine = new LinearGradientBrush { StartPoint = new RelativePoint(0, 0, RelativeUnit.Absolute), EndPoint = new RelativePoint(0, 220, RelativeUnit.Absolute), SpreadMethod = GradientSpreadMethod.Pad };
            wine.GradientStops.Add(new GradientStop(glow, 0));
            wine.GradientStops.Add(new GradientStop(Color.FromArgb(0, glow.R, glow.G, glow.B), 1));
            context.DrawRectangle(wine, null, new Rect(0, 0, box.Width, Math.Min(box.Height, 220)));
            var gridPen = new Pen(new SolidColorBrush(grid), Math.Max(1, 1));
            for (double x = 32; x < box.Width; x += 32) context.DrawLine(gridPen, new Point(x, 0), new Point(x, box.Height));
            for (double y = 32; y < box.Height; y += 32) context.DrawLine(gridPen, new Point(0, y), new Point(box.Width, y));
            var scanPen = new Pen(new SolidColorBrush(scan), 1);
            for (double y = 0; y < box.Height; y += Math.Max(2, 3)) context.DrawLine(scanPen, new Point(0, y), new Point(box.Width, y));
        }
    }

    // One glass tool on the HOME page, like Windows' GlassTool but opening a cross Mainframe entry point.
    internal sealed class GlassTool
    {
        internal readonly string Id, Name, Icon, Caption;
        internal readonly int Cat;
        internal readonly Action<Pet, Window> Open;

        internal GlassTool(string id, string name, int cat, string icon, string caption, Action<Pet, Window> open)
        {
            Id = id; Name = name; Cat = cat; Icon = icon; Caption = caption; Open = open;
        }
    }

    // The HOME page's tool table, like Windows' GlassHome.All: every tool opens its existing cross entry
    // point (sheet opener or pet verb) where one exists, and the old Neon Mainframe otherwise, so the demo
    // can't regress anything. Old Neon settings stay reachable through pet.Frame.OpenPage.
    internal static class GlassTools
    {
        internal static readonly string[] Cats = { "DO", "PLAY", "MAKE", "HER" };
        internal static readonly string[] Sorts = { "CATEGORY", "A–Z", "RECENT" };

        private static void Sheet(MainframeWindow sheet, Window frame) { sheet.Show(frame); }

        internal static readonly GlassTool[] All =
        {
            new GlassTool("computer", "HER COMPUTER", 0, "computer", "Her own little PC. She looks things up there first.", (pet, frame) => pet.Frame.OpenPage("main")),
            new GlassTool("scanner", "SCANNER", 0, "scan", "Tags every button, field and line of text on your screen.", (pet, frame) => pet.Frame.OpenPage("main")),
            new GlassTool("weather", "WEATHER", 0, "weather", "Weather for your city from Open-Meteo. No key needed.", (pet, frame) => pet.Frame.OpenPage("main")),
            new GlassTool("doomscroll", "DOOMSCROLL", 0, "hourglass", "She cuts your doomscrolling short. Say 5 more minutes and she gives you five.", (pet, frame) => pet.Frame.OpenPage("main")),
            new GlassTool("websites", "WEBSITE CHECKS", 0, "eye", "Watch a topic, page or price and get an alert when it matches.", (pet, frame) => { if (pet.WebsiteMonitor != null) Sheet(new WebsiteChecksSheet(pet.WebsiteMonitor), frame); }),
            new GlassTool("litechoices", "CAPRI LITE", 0, "wave", "Choose the features you want, use a still PNG or restore your setup.", (pet, frame) => Sheet(new LiteSheet(pet), frame)),
            new GlassTool("room", "ROOM CAMERA", 0, "room", "She comes into your room through your webcam.", (pet, frame) => pet.Frame.OpenPage("main")),
            new GlassTool("resources", "RESOURCES", 0, "wave", "What Capri and everything else is using on your PC.", (pet, frame) => Sheet(new ResourcesSheet(pet), frame)),
            new GlassTool("spend", "SPEND", 0, "spark", "What her brain cost on your API keys.", (pet, frame) => Sheet(new MainframeSheet(pet, "spend", "spend", "SPEND >"), frame)),
            new GlassTool("callmode", "CALL MODE", 0, "call", "She joins your voice calls and talks in them. Open it again to end call mode.", (pet, frame) => pet.Frame.OpenPage("main")),
            new GlassTool("security", "SECURITY", 0, "keys", "What she may do without asking you first.", (pet, frame) => Sheet(new MainframeSheet(pet, "SECURITY", "security"), frame)),
            new GlassTool("discord", "DISCORD BOT", 0, "call", "Set up Capri's own Discord bot for your server.", (pet, frame) => Pet.Browse(Pet.DiscordPage)),
            new GlassTool("extras", "EXTRAS", 0, "apps", "Her extras, the ones offered on a new install.", (pet, frame) => pet.Frame.OpenPage("main")),
            new GlassTool("report", "REPORT A PROBLEM", 0, "spark", "Tell us about a bug or a bad reply.", (pet, frame) => Pet.Browse("https://github.com/lachydotmcg/capri-desktop/issues")),
            new GlassTool("errors", "COPY ERRORS", 0, "trash", "Copy her error log to send to us.", (pet, frame) => pet.CopyErrors()),
            new GlassTool("privacy", "PRIVACY", 0, "eye", "Choose where Capri can connect.", (pet, frame) => Sheet(new PrivacySheet(pet), frame)),
            new GlassTool("games", "GAMES", 1, "games", "Chess, Connect four, Tic-tac-toe and RPS with her.", (pet, frame) => pet.Frame.OpenPage("main")),
            new GlassTool("music", "MUSIC", 1, "music", "She plays your music.", (pet, frame) => pet.Frame.OpenPage("main")),
            new GlassTool("clips", "CLIPS", 1, "clips", "Keeps the last two minutes of your game. Say clip that to save it.", (pet, frame) => pet.Frame.OpenPage("main")),
            new GlassTool("move", "MOVE", 1, "moves", "Dance, sit, hang, lie down, sleep or change screen.", (pet, frame) => pet.Frame.OpenPage("main")),
            new GlassTool("workspace", "WORKSPACE", 2, "code", "Her coding workspace. Needs Claude Code. Beta.", (pet, frame) => pet.Frame.OpenPage("main")),
            new GlassTool("editor", "FILE EDITOR", 2, "files", "Edit who she is and what she knows about you.", (pet, frame) => pet.OpenFiles(0)),
            new GlassTool("maker", "CHARACTERS", 2, "maker", "Switch characters, make one from a earlier drawing or share a pack for review.", (pet, frame) => pet.Frame.OpenPage("main")),
            new GlassTool("blocks", "BLOCK PLACER", 2, "apps", "Build and place a blueprint, or inspect a picture on this PC.", (pet, frame) => pet.Frame.OpenPage("main")),
            new GlassTool("rules", "HER RULES", 2, "files", "The rules she follows, like apps she never watches.", (pet, frame) => pet.Frame.OpenPage("main")),
            new GlassTool("modrules", "MOD RULES", 2, "mods", "What mods may and may not do.", (pet, frame) => pet.Frame.OpenPage("mods")),
            new GlassTool("memories", "MEMORIES", 3, "brain", "What she remembers about you.", (pet, frame) => pet.OpenMemories()),
            new GlassTool("gifs", "HER GIFS", 3, "gifs", "Her reaction GIFs.", (pet, frame) => pet.Frame.OpenPage("main")),
            new GlassTool("folder", "HER FOLDER", 3, "files", "The folder where she keeps her things.", (pet, frame) => pet.OpenNotes()),
            new GlassTool("commands", "COMMANDS", 3, "spark", "Things you can ask her.", (pet, frame) => pet.Frame.OpenPage("main")),
            new GlassTool("layers", "VOICE LAYERS", 3, "wave", "Robot, glitch and other effects on her voice.", (pet, frame) => Sheet(new MainframeSheet(pet, "VOICE LAYERS", "layers"), frame)),
            new GlassTool("mixer", "VOICE MIXER", 3, "speaker", "Her voice in your mic, for calls.", (pet, frame) => Sheet(new MainframeSheet(pet, "VOICE LAYERS", "layers"), frame)),
            new GlassTool("size", "SIZE", 3, "skin", "How big she is on your screen.", (pet, frame) => pet.Frame.OpenPage("main")),
            new GlassTool("join", "JOIN DISCORD", 3, "call", "Talk with other people who use Capri.", (pet, frame) => Pet.Browse(Pet.DiscordPage)),
            new GlassTool("pad", "NEONI PAD", 3, "room", "Her cozy cyber-pad. Watch mini Capri walk around, adopt a cat, name her hens, and feed her!", (pet, frame) => pet.Frame.OpenPage("main")),
        };

        // The shown order, like Windows' Order: a chip filters by category, and a sort picks category, A–Z or recent.
        internal static List<GlassTool> Order(int chipIndex, int sortIndex, string recent)
        {
            List<GlassTool> list = new List<GlassTool>();
            foreach (GlassTool tool in All) if (Index(chipIndex, tool)) list.Add(tool);
            if (sortIndex == 1) return list.OrderBy(t => t.Name, StringComparer.OrdinalIgnoreCase).ToList();
            if (sortIndex == 2)
            {
                List<string> seen = new List<string>((recent ?? "").Split(new[] { ',' }, StringSplitOptions.RemoveEmptyEntries));
                return list.OrderBy(t => { int at = seen.IndexOf(t.Id); return at < 0 ? int.MaxValue : at; }).ToList();
            }
            return list.OrderBy(t => t.Cat).ToList();
        }

        private static bool Index(int chipIndex, GlassTool tool) { return chipIndex == 0 || tool.Cat == chipIndex - 1; }

        // How many tools a chip shows, for the count in the corner of its pill.
        internal static int CountOf(int chipIndex)
        {
            int n = 0;
            foreach (GlassTool tool in All) if (Index(chipIndex, tool)) n++;
            return n;
        }

        // Remembering the last tool opened, for the RECENT sort.
        internal static string Remember(string recent, string id)
        {
            List<string> ids = new List<string>((recent ?? "").Split(new[] { ',' }, StringSplitOptions.RemoveEmptyEntries));
            ids.Remove(id);
            ids.Insert(0, id);
            if (ids.Count > 40) ids.RemoveRange(40, ids.Count - 40);
            return string.Join(",", ids.ToArray());
        }
    }

    // The framed glass mainframe window, like Windows' app/MainframeGlass.cs + MainframeGlassHome.cs: the
    // chamfered panel, header (version, CAPRI, rule, MAINFRAME bar), spine, title row (HOME, – ×), nav,
    // and the HOME page inside — ID card bound to real cross state, USING row fed by the resources
    // sampler, TOOLS header with sort dropdown, five chips, tile grid, strip and footer.
    internal sealed class GlassHomeSheet : MainframeWindow
    {
        private const double Wide = 544, Tall = 1002;
        private readonly Pet pet;
        private GlassCaption brain, voice, hearing, security, character, count, nameCaption, typeCaption, capCaption;
        private GlassButton brainSwitch, motionSwitch, setup, openButton;
        private GlassPill points;
        private GlassPill titlePill;
        private GlassCaption badge, maxNote;
        private GlassCharge maxBar;
        private GlassCard card;
        private GlassDropdown sort;
        private readonly GlassChip[] chips = new GlassChip[5];
        private GlassGridHost gridHost;
        private GlassIconBed stripIcon;
        private readonly GlassCaption[] usingNumbers = new GlassCaption[3];
        private readonly GlassMeter[] usingMeters = new GlassMeter[3];
        private int chipIndex, sortIndex, picked;
        private string recent = "";
        private readonly DispatcherTimer sampleClock = new DispatcherTimer { Interval = TimeSpan.FromMilliseconds(2000) };
        private readonly ResourceSampler sampler = new ResourceSampler();
        private bool sampling, closed, sampled;

        internal GlassHomeSheet(Pet owner) : base("Mainframe")
        {
            pet = owner;
            ShowInTaskbar = true;
            // The whole frame zooms to fit a small screen, like the Windows frame's SetScale.
            FitsScreen = true;
            Page.Width = Wide; Page.Height = Tall;
            Chrome();
            Card();
            UsingRow();
            ToolsRow();
            Strip();
            Footer();
            sampleClock.Tick += delegate { Program.Guard(Sample); };
            Opened += delegate { Fit(Wide, Tall, 1); Sample(); sampleClock.Start(); };
            Closed += delegate { closed = true; sampleClock.Stop(); };
            Fit(Wide, Tall, 1);
        }

        // The frame's chrome, like Windows' DrawHeader + DrawSpine + DrawPanel: version, CAPRI and the
        // MAINFRAME bar at the top (12,12), the spine at (12,130), the chamfered panel at (48,130) with
        // title row, nav and the HOME page at panel+(20,140), and the grip at the bottom corner.
        private void Chrome()
        {
            // The ground behind everything: full window, opaque.
            Put(Page, new GlassGround(), 0, 0, 544, 1002);
            // The header: version, CAPRI, rule, MAINFRAME bar.
            var version = Put(Page, new GlassCaption { Text = "CAPRI", Size = 12, Track = 12 * .12, Ink = MainframeTheme.GlassDim }, 12, 12, 200, 14);
            AutomationProperties.SetName(version, "CAPRI");
            var capri = Put(Page, new GlassCaption { Text = "CAPRI", Size = 46, Track = 46 * .05, Ink = MainframeTheme.GlassRed }, 12, 28, 300, 46);
            AutomationProperties.SetName(capri, "CAPRI");
            Put(Page, new GlassRule(), 12, 80, 400, 2);
            Put(Page, new GlassRule(), 12, 94, 44, 12);
            var bar = Put(Page, new GlassCaption { Text = "MAINFRAME", Size = 14, Track = 14 * .12, Ink = MainframeTheme.GlassRed }, 68, 92, 200, 16);
            AutomationProperties.SetName(bar, "MAINFRAME bar");
            // The spine: chamfered left rail with its lines and version mark, at (12,130).
            Put(Page, new GlassSpine(), 12, 130, 30, 860);
            // The panel: chamfered glass bed at (48,130), 484×860.
            Put(Page, new GlassPanel(), 48, 130, 484, 860);
            // The title row inside the panel: HOME at (68,146) and – × at the right.
            var title = Put(Page, new GlassCaption { Text = "HOME", Size = 26, Track = 26 * .05, Ink = MainframeTheme.GlassRed }, 68, 146, 250, 29);
            AutomationProperties.SetName(title, "HOME");
            // The points pill beside the title, like Windows' DrawTitle (TitleBox 284,21 → panel).
            titlePill = new GlassPill { Number = "0" };
            Put(Page, titlePill, 332, 151, 186, 24);
            var min = Put(Page, new GlassButton { Style = GlassButtonStyle.KSmall, Text = "–" }, 442, 148, 30, 30, "Minimize");
            min.Click += delegate { WindowState = WindowState.Minimized; };
            var close = Put(Page, new GlassButton { Style = GlassButtonStyle.KSmall, Text = "X" }, 476, 148, 30, 30, "Close");
            close.Click += delegate { Close(); };
            // The nav bar: Q [tabs] E at the top of the panel, and the moving cyan bar under the tabs.
            Put(Page, new GlassRule(), 68, 188, 438, 1);
            Nav();
        }

        // The nav row, like Windows' DrawNav: Q and E keycaps, four tabs, the single cyan bar under the
        // picked tab, and the |___|___| ruler under everything.
        private void Nav()
        {
            var q = Put(Page, new GlassKeyCap { Text = "Q" }, 80, 212, 20, 20, "Previous tab");
            var e = Put(Page, new GlassKeyCap { Text = "E" }, 474, 212, 20, 20, "Next tab");
            string[] tabNames = { "HOME", "CALLS", "MODS", "SETTINGS" };
            string[] tabIcons = { "apps", "call", "mods", "sliders" };
            for (int i = 0; i < 4; i++)
            {
                var tab = new GlassTab { Icon = tabIcons[i], Text = tabNames[i], On = i == 0 };
                Put(Page, tab, 106 + i * 92, 196, 86, 52);
            }
            // One cyan bar, under the picked tab (Windows: NavX + 16, width 54, blurred glow).
            Put(Page, new GlassNavRule(), 106 + 16, 246, 54, 2);
            // The ruler: 24px vertical ticks then a solid line, like Windows' ruler gradient.
            Put(Page, new GlassRuler(), 68, 252, 438, 5);
        }

        // The ID card, like Windows' DrawCard: her picture, name, title badge, points pill, state cells
        // with separators, the MAX READY charge row, Motion/Set once, and SETUP.
        private void Card()
        {
            card = new GlassCard();
            Put(Page, card, 68, 270, 438, 162.4);
            var pic = new GlassPic { Tag = "CAPRI" };
            Put(Page, pic, 78, 280, 100, 110);
            character = Put(Page, new GlassCaption { Text = "CAPRI", Size = 16, Track = 16 * .06, Ink = MainframeTheme.GlassRed }, 192, 282, 160, 16);
            // The title badge, like Windows' [NETRUNNER]: a red-inset chip beside her name.
            badge = new GlassCaption { Text = "NETRUNNER", Size = 10, Track = 10 * .16, Ink = new SolidColorBrush(MainframeTheme.GlassA("#F58078", 1)) };
            Put(Page, badge, 192 + 62, 281, 78, 18);
            var badgeFrame = new GlassBadgeFrame();
            Put(Page, badgeFrame, 192 + 62, 281, 78, 18);
            points = new GlassPill();
            Put(Page, points, 359, 279, 137, 25);
            brain = Cell("BRAIN", "LOCAL", 192, 321);
            brainSwitch = Put(Page, new GlassButton { Style = GlassButtonStyle.KSmall, Text = "TURN OFF" }, 259, 322.5, 79, 24, "Turn off her brain");
            brainSwitch.Click += delegate { pet.SetNoAi(!pet.MainframeNoAi); Sync(); };
            voice = Cell("VOICE", "OFF", 350, 321);
            hearing = Cell("HEARING", "AUTO", 192, 352);
            security = Cell("SECURITY", "TRUSTED", 350, 352);
            // The cells' separators, like Windows' Cell(line:true): a 1px rule under BRAIN and VOICE.
            Put(Page, new GlassRule(), 192, 350, 146, 1);
            Put(Page, new GlassRule(), 350, 350, 146, 1);
            var motion = Put(Page, new GlassCaption { Text = "Motion:", Size = 11, Ink = MainframeTheme.GlassDim, Bold = false }, 192, 381, 58, 15);
            motionSwitch = Put(Page, new GlassButton { Style = GlassButtonStyle.KSmall, Text = "FULL" }, 252, 377.4, 86, 24, "Motion");
            var setOnce = Put(Page, new GlassCaption { Text = "Set once:", Size = 11, Ink = MainframeTheme.GlassDim, Bold = false }, 350, 381, 68, 15);
            setup = Put(Page, new GlassButton { Style = GlassButtonStyle.KSmall, Text = "SETUP ›" }, 68 + 428 - 90, 377.4, 90, 24, "Set up her brain");
            setup.Click += delegate { pet.Frame?.OpenPage("setup"); Close(); };
            // The MAX READY row, like Windows' NoteRow: a charge bar across the card with the note right-aligned.
            maxBar = new GlassCharge();
            Put(Page, maxBar, 192, 311, 180, 3);
            maxNote = Put(Page, new GlassCaption { Text = "", Size = 10.5, Track = 10.5 * .16, Ink = MainframeTheme.GlassDim, Bold = false, Align = TextAlignment.Right }, 388, 303, 108, 14);
        }

        // A state cell on the ID card: a small tracked label over a mono value.
        private GlassCaption Cell(string label, string value, double x, double y)
        {
            var head = Put(Page, new GlassCaption { Text = label, Size = 9.5, Track = 9.5 * .2, Ink = new SolidColorBrush(MainframeTheme.GlassA("#F05A5E", 1)) }, x, y, 146, 11.4);
            AutomationProperties.SetName(head, label);
            var line = Put(Page, new GlassCaption { Text = value, Size = 13, Ink = MainframeTheme.GlassInk, Bold = false }, x, y + 11.4, 146, 17.55);
            AutomationProperties.SetName(line, label + " value");
            return line;
        }

        // The USING row, like Windows' DrawUsing: CPU, RAM and GPU with meters fed by the resources
        // sampler, the whole row a button opening the Resources sheet, and the arrow at its right.
        private void UsingRow()
        {
            Put(Page, new GlassRule(), 78, 401.9, 418, 1);
            Put(Page, new GlassCaption { Text = "USING", Size = 9.5, Track = 9.5 * .2, Ink = new SolidColorBrush(MainframeTheme.GlassA("#F05A5E", 1)) }, 78, 410.4, 45, 11.4);
            string[] names = { "CPU", "RAM", "GPU" };
            double[] slots = { 131, 239, 375 };
            for (int i = 0; i < 3; i++)
            {
                Put(Page, new GlassCaption { Text = names[i], Size = 9.5, Track = 9.5 * .2, Ink = new SolidColorBrush(MainframeTheme.GlassA("#F05A5E", 1)) }, slots[i], 410.4, 45, 11.4);
                usingMeters[i] = new GlassMeter();
                Put(Page, usingMeters[i], slots[i] + 30, 414.1, 36, 4);
                usingNumbers[i] = Put(Page, new GlassCaption { Text = "-", Size = 12.5, Ink = MainframeTheme.GlassInk, Bold = false }, slots[i] + 42, 409.9, 80, 12.5);
                AutomationProperties.SetName(usingNumbers[i], names[i] + " use");
            }
            // The whole row opens the Resources sheet, like Windows' home.using hit.
            var row = new Control { Cursor = new Cursor(StandardCursorType.Hand) };
            row.PointerPressed += (_, e) => { e.Handled = true; new ResourcesSheet(pet).Show(this); };
            Put(Page, row, 78, 402, 418, 20);
            // The right-pointing arrow at the row's end, like Windows' arrow poly.
            var arrow = new GlassArrow();
            Put(Page, arrow, 490, 411.6, 6, 9);
        }

        // The TOOLS row, like Windows' DrawHeader + DrawChips + DrawGrid: the TOOLS title, live count,
        // the SORTING label and sort dropdown, five chips, and the tile grid in its scroll region.
        private void ToolsRow()
        {
            Put(Page, new GlassCaption { Text = "TOOLS", Size = 22, Track = 22 * .08, Ink = MainframeTheme.GlassRed }, 68, 443.4, 80, 28);
            count = Put(Page, new GlassCaption { Text = "[35]", Size = 15, Ink = MainframeTheme.GlassCyan }, 138, 445.9, 66, 24);
            Put(Page, new GlassCaption { Text = "SORTING", Size = 11, Track = 11 * .18, Ink = new SolidColorBrush(MainframeTheme.GlassA("#E8423F", 1)) }, 305, 451.3, 60, 12);
            sort = new GlassDropdown();
            sort.Options(GlassTools.Sorts);
            sort.Pick(0);
            Put(Page, sort, 366, 443.4, 140, 28);
            sort.Changed += delegate (int index) { sortIndex = index; Deal(); };
            string[] chipNames = { "ALL", "DO", "PLAY", "MAKE", "HER" };
            string[] chipIcons = { "apps", "computer", "games", "code", "gifs" };
            int[] chipHues = { -1, 0, 1, 2, 3 };
            for (int i = 0; i < 5; i++)
            {
                int index = i;
                chips[i] = new GlassChip { Icon = chipIcons[i], Text = chipNames[i], Count = GlassTools.CountOf(i), Hue = chipHues[i] >= 0 ? chipHues[i] : default(int?), Picked = i == 0 };
                Put(Page, chips[i], 68 + i * 77, 480.4, 70, 46);
                chips[i].PointerPressed += delegate { SetChip(index); };
            }
            // The scroll region: the tile grid lives in a clipped viewport, like Windows' BeginScroll.
            gridHost = new GlassGridHost();
            Put(Page, gridHost, 62, 530.4, 444, 246);
            Deal();
        }

        private void SetChip(int index)
        {
            if (chipIndex == index) return;
            chipIndex = index;
            for (int i = 0; i < 5; i++) chips[i].Picked = i == chipIndex;
            Deal();
        }

        // Re-deals the tile grid for the chip and sort now chosen, like Windows' DrawGrid.
        private void Deal()
        {
            gridHost.Clear();
            int at = 0;
            foreach (GlassTool tool in GlassTools.Order(chipIndex, sortIndex, recent))
            {
                var tile = new GlassTile { Icon = tool.Icon, Tag = GlassTools.Cats[tool.Cat], Name = tool.Name, Hue = tool.Cat, Picked = tool.Id == "computer" };
                gridHost.Add(tile, (at % 4) * 109.5, (at / 4) * 102, 99.5, 92);
                string id = tool.Id;
                tile.PointerPressed += delegate { Pick(id); };
                at++;
            }
            count.Text = "[" + gridHost.Tiles + "]";
        }

        private void Pick(string id)
        {
            picked = Array.FindIndex(GlassTools.All, t => t.Id == id);
            gridHost.Pick(id);
            StripPick(id);
        }

        // The strip under the grid, like Windows' DrawStrip: the picked tool's icon bed, name, type and
        // caption, with OPEN [F].
        private void Strip()
        {
            var bed = new GlassStrip { Width = 438, Height = 71.2 };
            Put(Page, bed, 68, 784.4, 438, 71.2);
            stripIcon = new GlassIconBed { Width = 42, Height = 42 };
            Put(Page, stripIcon, 80, 799, 42, 42);
            nameCaption = Put(Page, new GlassCaption { Text = "HER COMPUTER", Size = 16, Track = 16 * .06, Ink = MainframeTheme.GlassRed }, 134, 792.4, 259, 21);
            typeCaption = Put(Page, new GlassCaption { Text = "TOOL · DO", Size = 11, Track = 11 * .18, Ink = new SolidColorBrush(MainframeTheme.HueColour(0)) }, 134, 799.4, 120, 11);
            capCaption = Put(Page, new GlassCaption { Text = "Her own little PC. She looks things up there first.", Size = 12, Ink = MainframeTheme.GlassInk, Bold = false }, 134, 816.4, 259, 31.2);
            openButton = Put(Page, new GlassButton { Style = GlassButtonStyle.CtaSmall, Text = "OPEN", KeyCap = "F", Lit = true }, 405, 803, 91, 34, "Open the picked tool");
            openButton.Click += delegate { OpenPicked(); };
        }

        // Puts the picked tool on the strip, like Windows' Pick + Info.
        private void StripPick(string id)
        {
            GlassTool tool = Array.Find(GlassTools.All, t => t.Id == id);
            if (tool == null) return;
            stripIcon.Icon = tool.Icon;
            stripIcon.Hue = tool.Cat;
            stripIcon.InvalidateVisual();
            nameCaption.Text = tool.Name;
            typeCaption.Text = "TOOL · " + GlassTools.Cats[tool.Cat];
            typeCaption.Ink = new SolidColorBrush(MainframeTheme.HueColour(tool.Cat));
            capCaption.Text = tool.Caption;
        }

        private void OpenPicked()
        {
            GlassTool tool = picked >= 0 && picked < GlassTools.All.Length ? GlassTools.All[picked] : null;
            if (tool == null) return;
            recent = GlassTools.Remember(recent, tool.Id);
            tool.Open(pet, this);
        }

        // The footer, like Windows' DrawFooter: CAPRI row (HIDE/BRING HERE/RIDE CURSOR/HOLOGRAM) and links.
        private void Footer()
        {
            Put(Page, new GlassRule(), 68, 884.6, 438, 1);
            Put(Page, new GlassCaption { Text = "CAPRI", Size = 11, Track = 11 * .16, Ink = new SolidColorBrush(MainframeTheme.GlassA("#F05A5E", 1)) }, 68, 902.1, 50, 11);
            string[] labels = { pet.Away ? "SHOW" : "HIDE", "BRING HERE", "RIDE CURSOR", "HOLOGRAM" };
            double x = 123.8;
            for (int i = 0; i < 4; i++)
            {
                int at = i;
                double w = MainframeTheme.TextWidth(labels[i], 10, MainframeTheme.Label, 10 * .12) + 18;
                var key = Put(Page, new GlassButton { Style = GlassButtonStyle.KSmall, Text = labels[i] }, x, 895.6, w, 24, labels[i]);
                key.Click += delegate
                {
                    if (at == 0) pet.MainframeToggleHidden();
                    else if (at == 1) pet.Bring();
                    else if (at == 2) pet.Let(true);
                    else pet.Talk.Answer("(hologram)", "Hologram mode is on Windows and Mac, not Linux yet.");
                };
                x += w + 8;
            }
            string[] links = { "Support", "Check for updates", "Help", "Legacy UI" };
            Action[] linkActs = { () => { if (Program.Smoke == null) Pet.Browse("https://ko-fi.com/lachysdev"); }, () => pet.CheckUpdate(true), () => Pet.Browse(Pet.HelpPage), () => pet.OpenMainframe() };
            double lx = 68;
            for (int i = 0; i < 4; i++)
            {
                int at = i;
                double w = links[i].Length * 6.485;
                var link = Put(Page, new GlassButton { Style = GlassButtonStyle.Link, Text = links[i] }, lx, 929.6, w, 14.4, links[i]);
                link.Click += delegate { linkActs[at](); };
                lx += w + 16;
            }
            double qw = "Quit Capri".Length * 6.485;
            var quit = Put(Page, new GlassButton { Style = GlassButtonStyle.Link, Text = "Quit Capri" }, 68 + 438 - qw, 929.6, qw, 14.4, "Quit Capri");
            quit.Click += delegate { pet.Quit(); };
        }

        // Reads the resources sampler in the background and lays the numbers on the USING row, like the
        // Windows panel's Tick.
        private void Sample()
        {
            if (closed || sampling) return;
            sampling = true;
            // The first read is synchronous so the USING numbers are there the moment she shows, like
            // Windows' first Sleep(700)-then-refresh; later reads stay on the pool.
            if (!sampled)
            {
                ResourceView first = null;
                try { first = sampler.Read(false); }
                catch (Exception) { }
                finally { sampling = false; }
                if (first != null) Take(first);
                return;
            }
            ThreadPool.QueueUserWorkItem(delegate
            {
                ResourceView view = null;
                try { view = sampler.Read(false); }
                catch (Exception) { }
                finally { sampling = false; }
                if (view == null) return;
                Dispatcher.UIThread.Post(delegate { Take(view); });
            });
        }

        private void Take(ResourceView view)
        {
            if (closed) return;
            double mine = view.Cpu < 0 ? 0 : view.CapriCpu;
            double rest = view.Cpu < 0 ? 0 : Math.Max(0, view.Cpu - mine);
            usingNumbers[0].Text = ResourceView.Percent(view.Cpu < 0 ? -1 : mine);
            usingMeters[0].Her = mine; usingMeters[0].Rest = rest;
            double ram = view.RamTotal > 0 ? 100.0 * view.CapriTotal.Ram / view.RamTotal : 0;
            double ramRest = view.RamTotal > 0 ? Math.Max(0, 100.0 * view.RamUsed / view.RamTotal - ram) : 0;
            usingNumbers[1].Text = view.RamTotal > 0 ? ResourceView.Bytes(view.CapriTotal.Ram) : "-";
            usingMeters[1].Her = ram; usingMeters[1].Rest = ramRest;
            if (view.Gpu >= 0)
            {
                double card = Math.Min(view.Gpu, Math.Max(0, view.CapriTotal.Gpu));
                usingNumbers[2].Text = ResourceView.Percent(card);
                usingMeters[2].Her = card; usingMeters[2].Rest = view.Gpu - card;
            }
            else { usingNumbers[2].Text = "-"; usingMeters[2].Her = usingMeters[2].Rest = 0; }
            for (int i = 0; i < 3; i++) usingMeters[i].InvalidateVisual();
            sampled = true;
        }

        // Puts her live state on the card and the title pill, like the old GlassHomeSheet's Sync.
        internal void Sync()
        {
            character.Text = Brain.Nickname ?? "CAPRI";
            brain.Text = pet.MainframeBrainKindLabel.ToUpperInvariant();
            brainSwitch.Text = pet.MainframeNoAi ? "TURN ON" : "TURN OFF";
            voice.Text = pet.MainframeVoiceMode == 0 ? "OFF" : pet.MainframeVoiceMode == 1 ? "RETAINED · LOCAL" : pet.MainframeVoiceMode == 2 ? "CUSTOM · LOCAL" : pet.MainframeVoiceMode == 3 ? "CLOUD" : "SYSTEM";
            hearing.Text = pet.HearingNow.Text.ToUpperInvariant();
            security.Text = Security.PresetName.ToUpperInvariant();
            PointsShop shop = pet.Points;
            string balance = shop == null ? "0" : shop.Balance.ToString("N0");
            points.Number = balance;
            points.Lit = shop != null && (shop.MaxReady || shop.MaxActive);
            points.InvalidateVisual();
            titlePill.Number = balance;
            titlePill.Lit = shop != null && shop.MaxActive;
            titlePill.InvalidateVisual();
            // The title badge and the MAX READY note, like Windows' NoteText + NoteRow.
            string title = shop == null ? null : shop.Title;
            badge.Text = string.IsNullOrEmpty(title) ? "NETRUNNER" : title.ToUpperInvariant();
            badge.InvalidateVisual();
            if (shop != null && shop.Enabled)
            {
                int goal = PointsShop.PassPrices[0];
                maxBar.Progress = Math.Min(1, (double)shop.Balance / goal);
                maxBar.Lit = shop.MaxReady || shop.MaxActive;
                maxBar.InvalidateVisual();
                maxNote.Text = shop.MaxReady ? "MAX READY" : shop.Balance < goal ? (goal - shop.Balance) + " TO MAX 1H" : "MAX OPENS SOON";
                maxNote.Ink = shop.MaxReady ? MainframeTheme.GlassCyan : MainframeTheme.GlassDim;
            }
            else { maxBar.Progress = 0; maxBar.InvalidateVisual(); maxNote.Text = ""; }
        }

        internal string BrainLabel { get { return brain.Text; } }
        internal string SecurityLabel { get { return security.Text; } }
        internal string PointsLabel { get { return points.Number + " PTS"; } }

    }

    // A flat glass rule line.
    internal sealed class GlassRule : Control
    {
        public override void Render(DrawingContext context)
        {
            if (Bounds.Width <= 0 || Bounds.Height <= 0) return;
            int look = MainframeTheme.GlassShade;
            Color ink = MainframeTheme.GlassA("#E84246", .7);
            if (look > 0) ink = MainframeTheme.MapGlass(ink, look);
            context.FillRectangle(new SolidColorBrush(ink), new Rect(0, 0, Bounds.Width, Bounds.Height));
        }
    }

    // The MAX charge bar, like Windows' GlassPoints.Charge: a track with the balance's progress filled
    // red, or cyan with a blur glow when Max is ready.
    internal sealed class GlassCharge : Control
    {
        internal double Progress;
        internal bool Lit;
        public override void Render(DrawingContext context)
        {
            if (Bounds.Width <= 0 || Bounds.Height <= 0) return;
            int look = MainframeTheme.GlassShade;
            Color track = MainframeTheme.GlassA("#FFFFFF", .1), red = MainframeTheme.GlassRedAsColor(), cyan = MainframeTheme.GlassCyanAsColor();
            if (look > 0) { track = MainframeTheme.MapGlass(track, look); red = MainframeTheme.MapGlass(red, look); cyan = MainframeTheme.MapGlass(cyan, look); }
            context.FillRectangle(new SolidColorBrush(track), new Rect(0, 0, Bounds.Width, Bounds.Height));
            double w = Math.Max(0, Math.Min(1, Progress)) * Bounds.Width;
            if (w <= 0) return;
            if (Lit) context.FillRectangle(new SolidColorBrush(MainframeTheme.GlassA("#5EF0F6", .7)), new Rect(-2, -2, w + 4, Bounds.Height + 4));
            context.FillRectangle(new SolidColorBrush(Lit ? cyan : red), new Rect(0, 0, w, Bounds.Height));
        }
    }

    // The card title badge's inset frame, like Windows' Tag: a red-inset chip around the title text.
    internal sealed class GlassBadgeFrame : Control
    {
        public override void Render(DrawingContext context)
        {
            if (Bounds.Width <= 0 || Bounds.Height <= 0) return;
            int look = MainframeTheme.GlassShade;
            Color rim = MainframeTheme.GlassA("#FF5F58", .6);
            if (look > 0) rim = MainframeTheme.MapGlass(rim, look);
            context.DrawRectangle(null, new Pen(new SolidColorBrush(rim), 1), new Rect(0, 0, Bounds.Width, Bounds.Height));
        }
    }

    // The nav ruler, like Windows' ruler gradient: a row of 24px vertical ticks over a solid line.
    internal sealed class GlassRuler : Control
    {
        public override void Render(DrawingContext context)
        {
            if (Bounds.Width <= 0 || Bounds.Height <= 0) return;
            int look = MainframeTheme.GlassShade;
            Color tick = MainframeTheme.GlassA("#FF5F58", .5), line = MainframeTheme.GlassA("#FF5F58", .45);
            if (look > 0) { tick = MainframeTheme.MapGlass(tick, look); line = MainframeTheme.MapGlass(line, look); }
            var pen = new Pen(new SolidColorBrush(tick), 1);
            for (double x = 0; x < Bounds.Width; x += 24) context.DrawLine(pen, new Point(x, 0), new Point(x, Bounds.Height - 1));
            context.FillRectangle(new SolidColorBrush(line), new Rect(0, Bounds.Height - 1, Bounds.Width, 1));
        }
    }

    // The tile grid's scroll region, like Windows' BeginScroll: a clipped viewport over the rows of
    // tiles, wheel- and drag-scrolled, with the red scrollbar at its right edge.
    internal sealed class GlassGridHost : Decorator
    {
        private readonly Canvas inner = new Canvas();
        private readonly List<GlassTile> tiles = new List<GlassTile>();
        private double offset, contentHeight, viewHeight;
        internal int Tiles { get { return tiles.Count; } }

        public GlassGridHost()
        {
            ClipToBounds = true;
            inner.Background = Brushes.Transparent;
            Child = inner;
            PointerWheelChanged += (_, e) =>
            {
                e.Handled = true;
                offset = Math.Max(0, Math.Min(MaxScroll, offset - e.Delta.Y * 36));
                inner.RenderTransform = new TranslateTransform(0, -offset);
                InvalidateVisual();
            };
        }

        private double MaxScroll { get { return Math.Max(0, contentHeight - viewHeight); } }

        internal void Clear()
        {
            tiles.Clear();
            inner.Children.Clear();
            offset = 0;
            inner.RenderTransform = new TranslateTransform(0, 0);
        }

        internal void Add(GlassTile tile, double x, double y, double w, double h)
        {
            tile.Width = w; tile.Height = h;
            Canvas.SetLeft(tile, x); Canvas.SetTop(tile, y);
            inner.Children.Add(tile);
            tiles.Add(tile);
            contentHeight = Math.Max(contentHeight, y + h);
        }

        internal void Pick(string id)
        {
            for (int i = 0; i < tiles.Count; i++) tiles[i].Picked = GlassTools.All[Math.Min(i, GlassTools.All.Length - 1)].Id == id;
        }

        protected override Size ArrangeOverride(Size finalSize)
        {
            viewHeight = finalSize.Height;
            return base.ArrangeOverride(finalSize);
        }

        public override void Render(DrawingContext context)
        {
            // The red scrollbar: a 4px rail at the right edge with a proportional thumb.
            if (contentHeight > viewHeight && viewHeight > 0)
            {
                int look = MainframeTheme.GlassShade;
                Color rail = MainframeTheme.GlassA("#FF5F58", .25), thumb = MainframeTheme.GlassRedAsColor();
                if (look > 0) { rail = MainframeTheme.MapGlass(rail, look); thumb = MainframeTheme.MapGlass(thumb, look); }
                double railX = Bounds.Width - 4;
                context.FillRectangle(new SolidColorBrush(rail), new Rect(railX, 0, 4, Bounds.Height));
                double k = viewHeight / contentHeight;
                double thumbH = Math.Max(24, Bounds.Height * k);
                double thumbY = MaxScroll <= 0 ? 0 : offset / MaxScroll * (Bounds.Height - thumbH);
                context.FillRectangle(new SolidColorBrush(thumb), new Rect(railX, thumbY, 4, thumbH));
            }
            base.Render(context);
        }
    }

    // The USING row's right-pointing arrow, like Windows' arrow poly (0,0 0,9 6,4.5).
    internal sealed class GlassArrow : Control
    {
        public override void Render(DrawingContext context)
        {
            if (Bounds.Width <= 0 || Bounds.Height <= 0) return;
            int look = MainframeTheme.GlassShade;
            Color ink = MainframeTheme.GlassA("#F58078", .8);
            if (look > 0) ink = MainframeTheme.MapGlass(ink, look);
            var tri = new StreamGeometry();
            using (var stream = tri.Open())
            {
                stream.BeginFigure(new Point(0, 0), true);
                stream.LineTo(new Point(0, Bounds.Height));
                stream.LineTo(new Point(Bounds.Width, Bounds.Height / 2));
                stream.EndFigure(true);
            }
            context.DrawGeometry(new SolidColorBrush(ink), null, tri);
        }
    }

    // The strip's icon bed, like Windows' DrawStrip: a dark square with hatching, a hue inset rim and
    // the tool's icon in its hue colour.
    internal sealed class GlassIconBed : Control
    {
        internal string Icon;
        internal int Hue;

        public override void Render(DrawingContext context)
        {
            var box = new Rect(0, 0, Bounds.Width, Bounds.Height);
            if (box.Width <= 0 || box.Height <= 0) return;
            int look = MainframeTheme.GlassShade;
            Color fill = MainframeTheme.GlassA("#28080E", .6), rim = MainframeTheme.GlassA("#FF5F58", .55);
            if (look > 0) { fill = MainframeTheme.MapGlass(fill, look); rim = MainframeTheme.MapGlass(rim, look); }
            context.FillRectangle(new SolidColorBrush(fill), box);
            MainframeTheme.GlassStripes(context, new RectangleGeometry(box), box, MainframeTheme.GlassA("#FF5F58", .1), 1.5, 5);
            context.DrawRectangle(null, new Pen(new SolidColorBrush(rim), 1), box);
            GlassIcons.Draw(context, Icon, new Rect((box.Width - 26) / 2, (box.Height - 26) / 2, 26, 26), new SolidColorBrush(MainframeTheme.HueColour(Hue)));
        }
    }

    // The spine: the chamfered left rail with its lines and version mark, like Windows' DrawSpine.
    internal sealed class GlassSpine : Control
    {
        public override void Render(DrawingContext context)
        {
            if (Bounds.Width <= 0 || Bounds.Height <= 0) return;
            int look = MainframeTheme.GlassShade;
            var box = new Rect(0, 0, Bounds.Width, Bounds.Height);
            Color spineInk = MainframeTheme.GlassA("#EE5A52", 1), lineInk = MainframeTheme.GlassA("#280A0E", .55);
            if (look > 0) { spineInk = MainframeTheme.MapGlass(spineInk, look); lineInk = MainframeTheme.MapGlass(lineInk, look); }
            // Poly: (0,10) (10,0) (30,0) (30,860) (0,860) — the spine path from the Windows frame.
            var shape = MainframeTheme.Poly(0, 10, 10, 0, 30, 0, 30, box.Height, 0, box.Height);
            context.DrawGeometry(new SolidColorBrush(spineInk), null, shape);
            using (context.PushClip(box))
            {
                MainframeTheme.GlassStripes(context, shape, box, lineInk, 1, 3);
                context.FillRectangle(new SolidColorBrush(lineInk), new Rect(9, box.Height / 2 - 7, 12, 2));
            }
        }
    }

    // The panel: the chamfered glass bed holding the page, like Windows' DrawPanel.
    internal sealed class GlassPanel : Control
    {
        public override void Render(DrawingContext context)
        {
            if (Bounds.Width <= 0 || Bounds.Height <= 0) return;
            int look = MainframeTheme.GlassShade;
            var box = new Rect(0, 0, Bounds.Width, Bounds.Height);
            Color fill = MainframeTheme.GlassA("#341E24", .78), rimInk = MainframeTheme.GlassA("#E84246", .85);
            if (look > 0) { fill = MainframeTheme.MapGlass(fill, look); rimInk = MainframeTheme.MapGlass(rimInk, look); }
            // Poly: (0,0) (462,0) (484,22) (484,336) (476,344) (476,840) (456,860) (0,860) — the panelPath.
            var shape = MainframeTheme.Poly(0, 0, 462, 0, 484, 22, 484, 336, 476, 344, 476, Math.Min(840, box.Height - 20), Math.Min(456, box.Width - 28), box.Height, 0, box.Height);
            context.DrawGeometry(new SolidColorBrush(fill), null, shape);
            using (context.PushClip(box))
            {
                // The grid inside the panel: horizontal lines every 32px.
                var gridPen = new Pen(new SolidColorBrush(MainframeTheme.GlassA("#FF5F58", 14 / 255.0)), 1);
                for (double y = 32; y < box.Height; y += 32) context.DrawLine(gridPen, new Point(0, y), new Point(box.Width, y));
            }
            context.DrawGeometry(new SolidColorBrush(rimInk), null, MainframeTheme.RimBottomRight(box, 1, 1));
        }
    }

    // The nav bar's cyan marker under the picked tab.
    internal sealed class GlassNavRule : Control
    {
        public override void Render(DrawingContext context)
        {
            if (Bounds.Width <= 0 || Bounds.Height <= 0) return;
            int look = MainframeTheme.GlassShade;
            Color cyan = MainframeTheme.GlassCyanAsColor();
            if (look > 0) cyan = MainframeTheme.MapGlass(cyan, look);
            context.FillRectangle(new SolidColorBrush(cyan), new Rect(0, 0, Bounds.Width, Bounds.Height));
        }
    }

    // The strip bed under the tile grid: dark glass cut at its top-left corner, with hatching.
    internal sealed class GlassStrip : Control
    {
        public override void Render(DrawingContext context)
        {
            if (Bounds.Width <= 0 || Bounds.Height <= 0) return;
            int look = MainframeTheme.GlassShade;
            var box = new Rect(0, 0, Bounds.Width, Bounds.Height);
            Color top = MainframeTheme.GlassA("#2C0A10", .55), bottom = MainframeTheme.GlassA("#0E0508", .72), rimInk = MainframeTheme.GlassA("#FF5F58", .55);
            if (look > 0) { top = MainframeTheme.MapGlass(top, look); bottom = MainframeTheme.MapGlass(bottom, look); rimInk = MainframeTheme.MapGlass(rimInk, look); }
            context.DrawGeometry(MainframeTheme.GlassFade(box, top, bottom), null, MainframeTheme.CutTopLeft(box, 10));
            MainframeTheme.GlassStripes(context, MainframeTheme.CutTopLeft(box, 10), box, MainframeTheme.GlassA("#FF5F58", .1), 1.5, 5);
            context.DrawGeometry(new SolidColorBrush(rimInk), null, MainframeTheme.RimTopLeft(box, 10, 1));
        }
    }
}