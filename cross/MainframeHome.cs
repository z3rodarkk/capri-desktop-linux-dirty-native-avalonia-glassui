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
    // The glass ground behind the glass widgets: a flat dark wine fill and scanlines.
    internal sealed class GlassGround : Control
    {
        public override void Render(DrawingContext context)
        {
            if (Bounds.Width <= 0 || Bounds.Height <= 0) return;
            int look = MainframeTheme.GlassShade;
            Color ground = MainframeTheme.GlassA("#290F14", 1), scan = MainframeTheme.GlassA("#FFFFFF", 6 / 255.0);
            if (look > 0) { ground = MainframeTheme.MapGlass(ground, look); scan = MainframeTheme.MapGlass(scan, look); }
            var box = new Rect(0, 0, Bounds.Width, Bounds.Height);
            context.DrawRectangle(new SolidColorBrush(ground), null, box);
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
            new GlassTool("computer", "HER COMPUTER", 0, "computer", "Her own little PC. She looks things up there first.", (pet, frame) => pet.GlassRoute("main")),
            new GlassTool("scanner", "SCANNER", 0, "scan", "Tags every button, field and line of text on your screen.", (pet, frame) => pet.GlassRoute("main")),
            new GlassTool("weather", "WEATHER", 0, "weather", "Weather for your city from Open-Meteo. No key needed.", (pet, frame) => pet.GlassRoute("main")),
            new GlassTool("doomscroll", "DOOMSCROLL", 0, "hourglass", "She cuts your doomscrolling short. Say 5 more minutes and she gives you five.", (pet, frame) => pet.GlassRoute("main")),
            new GlassTool("websites", "WEBSITE CHECKS", 0, "eye", "Watch a topic, page or price and get an alert when it matches.", (pet, frame) => { if (pet.WebsiteMonitor != null) Sheet(new WebsiteChecksSheet(pet.WebsiteMonitor), frame); }),
            new GlassTool("litechoices", "CAPRI LITE", 0, "wave", "Choose the features you want, use a still PNG or restore your setup.", (pet, frame) => Sheet(new LiteSheet(pet), frame)),
            new GlassTool("room", "ROOM CAMERA", 0, "room", "She comes into your room through your webcam.", (pet, frame) => pet.GlassRoute("main")),
            new GlassTool("resources", "RESOURCES", 0, "wave", "What Capri and everything else is using on your PC.", (pet, frame) => Sheet(new ResourcesSheet(pet), frame)),
            new GlassTool("spend", "SPEND", 0, "spark", "What her brain cost on your API keys.", (pet, frame) => Sheet(new MainframeSheet(pet, "spend", "spend", "SPEND >"), frame)),
            new GlassTool("callmode", "CALL MODE", 0, "call", "She joins your voice calls and talks in them. Open it again to end call mode.", (pet, frame) => pet.GlassRoute("main")),
            new GlassTool("security", "SECURITY", 0, "keys", "What she may do without asking you first.", (pet, frame) => Sheet(new MainframeSheet(pet, "SECURITY", "security"), frame)),
            new GlassTool("discord", "DISCORD BOT", 0, "call", "Set up Capri's own Discord bot for your server.", (pet, frame) => Pet.Browse(Pet.DiscordPage)),
            new GlassTool("extras", "EXTRAS", 0, "apps", "Her extras, the ones offered on a new install.", (pet, frame) => pet.GlassRoute("main")),
            new GlassTool("report", "REPORT A PROBLEM", 0, "spark", "Tell us about a bug or a bad reply.", (pet, frame) => Pet.Browse("https://github.com/lachydotmcg/capri-desktop/issues")),
            new GlassTool("errors", "COPY ERRORS", 0, "trash", "Copy her error log to send to us.", (pet, frame) => pet.CopyErrors()),
            new GlassTool("privacy", "PRIVACY", 0, "eye", "Choose where Capri can connect.", (pet, frame) => Sheet(new PrivacySheet(pet), frame)),
            new GlassTool("games", "GAMES", 1, "games", "Chess, Connect four, Tic-tac-toe and RPS with her.", (pet, frame) => pet.GlassRoute("main")),
            new GlassTool("music", "MUSIC", 1, "music", "She plays your music.", (pet, frame) => pet.GlassRoute("main")),
            new GlassTool("clips", "CLIPS", 1, "clips", "Keeps the last two minutes of your game. Say clip that to save it.", (pet, frame) => pet.GlassRoute("main")),
            new GlassTool("move", "MOVE", 1, "moves", "Dance, sit, hang, lie down, sleep or change screen.", (pet, frame) => pet.GlassRoute("main")),
            new GlassTool("workspace", "WORKSPACE", 2, "code", "Her coding workspace. Needs Claude Code. Beta.", (pet, frame) => pet.GlassRoute("main")),
            new GlassTool("editor", "FILE EDITOR", 2, "files", "Edit who she is and what she knows about you.", (pet, frame) => pet.OpenFiles(0)),
            new GlassTool("maker", "CHARACTERS", 2, "maker", "Switch characters, make one from a earlier drawing or share a pack for review.", (pet, frame) => pet.GlassRoute("main")),
            new GlassTool("blocks", "BLOCK PLACER", 2, "apps", "Build and place a blueprint, or inspect a picture on this PC.", (pet, frame) => pet.GlassRoute("main")),
            new GlassTool("rules", "HER RULES", 2, "files", "The rules she follows, like apps she never watches.", (pet, frame) => pet.GlassRoute("main")),
            new GlassTool("modrules", "MOD RULES", 2, "mods", "What mods may and may not do.", (pet, frame) => pet.GlassRoute("mods")),
            new GlassTool("memories", "MEMORIES", 3, "brain", "What she remembers about you.", (pet, frame) => pet.OpenMemories()),
            new GlassTool("gifs", "HER GIFS", 3, "gifs", "Her reaction GIFs.", (pet, frame) => pet.GlassRoute("main")),
            new GlassTool("folder", "HER FOLDER", 3, "files", "The folder where she keeps her things.", (pet, frame) => pet.OpenNotes()),
            new GlassTool("commands", "COMMANDS", 3, "spark", "Things you can ask her.", (pet, frame) => pet.GlassRoute("main")),
            new GlassTool("layers", "VOICE LAYERS", 3, "wave", "Robot, glitch and other effects on her voice.", (pet, frame) => Sheet(new MainframeSheet(pet, "VOICE LAYERS", "layers"), frame)),
            new GlassTool("mixer", "VOICE MIXER", 3, "speaker", "Her voice in your mic, for calls.", (pet, frame) => Sheet(new MainframeSheet(pet, "VOICE LAYERS", "layers"), frame)),
            new GlassTool("size", "SIZE", 3, "skin", "How big she is on your screen.", (pet, frame) => pet.GlassRoute("main")),
            new GlassTool("join", "JOIN DISCORD", 3, "call", "Talk with other people who use Capri.", (pet, frame) => Pet.Browse(Pet.DiscordPage)),
            new GlassTool("pad", "NEONI PAD", 3, "room", "Her cozy cyber-pad. Watch mini Capri walk around, adopt a cat, name her hens, and feed her!", (pet, frame) => pet.GlassRoute("main")),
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
    // spine and chamfered panel, title row (HOME, – ×), nav, and the HOME page inside — ID card bound to
    // real cross state, USING row fed by the resources sampler, TOOLS header with sort dropdown, five
    // chips, tile grid, strip and footer.
    internal sealed class GlassHomeSheet : MainframeWindow
    {
        private const double Wide = 520, Tall = 860, CropX = 12, CropY = 130;
        private readonly Pet pet;

        // Puts a child at the layout's own coordinates, cropped to the page: the 12 px left margin and
        // 130 px header band above the panel are dropped, so the page is 520x860.
        private static T At<T>(Canvas canvas, T control, double x, double y, double width, double height, string name = null) where T : Control
        {
            return Put(canvas, control, x - CropX, y - CropY, width, height, name);
        }
        private GlassCaption brain, voice, hearing, security, character, count, nameCaption, typeCaption, capCaption;
        private GlassButton brainSwitch, motionSwitch, setup, openButton;
        private GlassPill points;
        private GlassPill titlePill;
        private GlassCaption badge, maxNote;
        private GlassCharge maxBar;
        private GlassCard card;
        private GlassDropdown sort;
        private GlassButton pad;
        private readonly GlassTab[] tabs = new GlassTab[4];
        private GlassNavRule navRule;
        private int tabIndex;
        private readonly GlassChip[] chips = new GlassChip[5];
        private GlassGridHost gridHost;
        private GlassIconBed stripIcon;
        private readonly GlassCaption[] usingNumbers = new GlassCaption[3];
        private readonly GlassMeter[] usingMeters = new GlassMeter[3];
        private int chipIndex, sortIndex;
        private string pickedId = "computer";
        private string recent = "";
        private readonly DispatcherTimer sampleClock = new DispatcherTimer { Interval = TimeSpan.FromMilliseconds(2000) };
        private readonly DispatcherTimer eyeClock = new DispatcherTimer { Interval = TimeSpan.FromMilliseconds(33) };
        private readonly ResourceSampler sampler = new ResourceSampler();
        private bool sampling, closed, sampled, risen, shown;
        private GlassPic facePic;
        private readonly List<Control> cardSection = new List<Control>(), usingSection = new List<Control>(), toolsSection = new List<Control>(), homeContent = new List<Control>();
        private readonly GlassTween rise;
        private GlassCaption titleCaption;
        private GlassCallsPage calls;

        internal GlassHomeSheet(Pet owner) : base("Mainframe")
        {
            pet = owner;
            ShowInTaskbar = true;
            // The whole frame zooms to fit a small screen, like the Windows frame's SetScale.
            FitsScreen = true; Rimless = true;
            Page.Width = Wide; Page.Height = Tall;
            rise = new GlassTween(RiseTick);
            Chrome();
            Card();
            UsingRow();
            ToolsRow();
            Strip();
            Kofi();
            Footer();
            Sections();
            calls = At(Page, new GlassCallsPage(), 68, 270, 438, 704, "CALLS page");
            if (Program.GlassShot == null) calls.ScreenPointer = delegate { try { return pet.MouseAt != null ? pet.MouseAt() : pet.Desk.Pointer(); } catch (Exception) { return null; } };
            calls.Changed += delegate { if (Program.Smoke != null) calls.InvalidateVisual(); };
            calls.IsVisible = false;
            sampleClock.Tick += delegate { Program.Guard(Sample); };
            eyeClock.Tick += delegate
            {
                if (facePic == null || closed || tabIndex == 1) { eyeClock.Stop(); return; }
                if (MainframeTheme.MotionOff) { eyeClock.Stop(); if (facePic.Step(Environment.TickCount, true)) facePic.InvalidateVisual(); return; }
                Program.Guard(() => { if (facePic.Step(Environment.TickCount)) facePic.InvalidateVisual(); });
            };
            AddHandler(KeyDownEvent, (_, e) => { if (!e.Handled) Program.Guard(() => { if (CycleKeys(e)) e.Handled = true; }); }, RoutingStrategies.Tunnel);
            // The first read is synchronous so the USING numbers are there the moment she shows.
            Program.Guard(Sample);
            Opened += delegate
            {
                Fit(Wide, Tall, 1); sampleClock.Start(); Rise(); shown = true;
                if (Program.GlassShot != null) return;
                if (tabIndex != 1 && !MainframeTheme.MotionOff) eyeClock.Start();
            };
            Closed += delegate { closed = true; shown = false; sampleClock.Stop(); eyeClock.Stop(); };
            Fit(Wide, Tall, 1);
        }

        // Sorts the page's children into the three rising sections by where they sit: the card and its
        // cells above the USING rule, the USING row up to TOOLS, and TOOLS with its chips and grid.
        private void Sections()
        {
            foreach (Control control in Page.Children)
            {
                if (control == calls) continue;
                double y = Canvas.GetTop(control) + CropY;
                if (y >= 270 && y < 401.9) cardSection.Add(control);
                else if (y >= 401.9 && y < 443.4) usingSection.Add(control);
                else if (y >= 443.4 && y < 530.4 + 246) toolsSection.Add(control);
                if (y >= 270 && y < 1000) homeContent.Add(control);
            }
        }
        private void ShowHome(bool home)
        {
            foreach (Control control in homeContent) control.IsVisible = home;
            if (calls != null) calls.IsVisible = !home;
            if (titleCaption != null) { titleCaption.Text = home ? "HOME" : "CALLS"; AutomationProperties.SetName(titleCaption, titleCaption.Text); }
            if (titlePill != null) titlePill.IsVisible = home;
        }

        // The card rise, like Windows' home.rise: each section slides up 18 px and fades in, the card
        // first, the USING row 30 ms later, TOOLS 60 ms after that; reduced and Off draw the end state.
        private void Rise()
        {
            if (risen) return;
            risen = true;
            if (MainframeTheme.MotionOff || MainframeTheme.Motion == GlassMotionMode.Light) return;
            double now = Environment.TickCount;
            rise.Value("card", 1, 320, GlassEase.Out, now, GlassKind.Move);
            rise.Value("using", 1, 320, GlassEase.Out, now + 30, GlassKind.Move);
            rise.Value("tools", 1, 320, GlassEase.Out, now + 60, GlassKind.Move);
            RiseTick();
        }

        private void RiseTick()
        {
            double now = Environment.TickCount;
            Shift(cardSection, rise.Value("card", 1, 320, GlassEase.Out, now, GlassKind.Move));
            Shift(usingSection, rise.Value("using", 1, 320, GlassEase.Out, now + 30, GlassKind.Move));
            Shift(toolsSection, rise.Value("tools", 1, 320, GlassEase.Out, now + 60, GlassKind.Move));
        }

        private static void Shift(List<Control> section, double k)
        {
            var move = k >= 1 ? null : new TranslateTransform(0, 18 * (1 - k));
            foreach (Control control in section) control.RenderTransform = move;
        }

        // The frame's chrome, like Windows' DrawSpine + DrawPanel: the spine at (12,130) and the chamfered
        // panel at (48,130) with title row, nav and the HOME page inside — cropped to (12,130).
        private void Chrome()
        {
            // The spine: chamfered left rail with its lines and version mark, at (12,130).
            At(Page, new GlassSpine { Version = typeof(Pet).Assembly.GetName().Version.ToString(3) + "V" }, 12, 130, 30, 860);
            // The panel: chamfered glass bed at (48,130), 484×860.
            At(Page, new GlassPanel(), 48, 130, 484, 860);
            var drag = At(Page, new Panel { Background = Brushes.Transparent }, 12, 130, 520, 58);
            drag.PointerPressed += (_, e) => { if (e.GetCurrentPoint(drag).Properties.IsLeftButtonPressed) { e.Handled = true; Program.Guard(() => BeginMoveDrag(e)); } };
            // The title row inside the panel: HOME at panel+(20, 16+(34-29)/2 = 18.5) and - x at the right.
            var title = At(Page, new GlassCaption { Text = "HOME", Size = 26, Track = 26 * .05, Font = MainframeTheme.Title, Ink = MainframeTheme.GlassInk }, 68, 148.5, 250, 29);
            AutomationProperties.SetName(title, "HOME");
            titleCaption = title;
            // The points pill beside the title, like Windows' DrawTitle (TitleBox 284,21 → panel-local = 332,151).
            titlePill = new GlassPill { Number = "0", Home = false, Dot = true };
            At(Page, titlePill, 332, 151, 100, 24);
            var min = At(Page, new GlassButton { Style = GlassButtonStyle.KSmall, Icon = "minimize" }, 442, 148, 30, 30, "Minimize");
            min.Click += delegate { WindowState = WindowState.Minimized; };
            var close = At(Page, new GlassButton { Style = GlassButtonStyle.KSmall, Icon = "close" }, 476, 148, 30, 30, "Close");
            close.Click += delegate { Close(); };
            // The nav bar: Q [tabs] E at the top of the panel, and the moving cyan bar under the tabs.
            At(Page, new GlassRule(), 68, 188, 438, 1);
            Nav();
        }

        // The nav row, like Windows' DrawNav: Q and E keycaps, four tabs, the single cyan bar under the
        // picked tab, and the |___|___| ruler under everything.
        private void Nav()
        {
            var q = At(Page, new GlassKeyCap { Text = "Q" }, 80, 212, 20, 20, "Previous tab");
            var e = At(Page, new GlassKeyCap { Text = "E" }, 474, 212, 20, 20, "Next tab");
            q.PointerPressed += delegate { ShowTab(tabIndex - 1); };
            e.PointerPressed += delegate { ShowTab(tabIndex + 1); };
            string[] tabNames = { "HOME", "CALLS", "MODS", "SETTINGS" };
            string[] tabIcons = { "apps", "call", "mods", "sliders" };
            for (int i = 0; i < 4; i++)
            {
                int at = i;
                tabs[i] = new GlassTab { Icon = tabIcons[i], Text = tabNames[i], On = i == 0 };
                At(Page, tabs[i], 106 + i * 92, 196, 86, 52, tabNames[i]);
                tabs[i].PointerPressed += delegate { ShowTab(at); };
            }
            // One cyan bar, under the picked tab (Windows: NavX + 16, width 54, blurred glow).
            navRule = At(Page, new GlassNavRule(), 106 + 16, 246, 54, 2);
            navRule.Target = 106 + 16 - CropX;
            // The ruler: 24px vertical ticks then a solid line, like Windows' ruler gradient.
            At(Page, new GlassRuler(), 68, 252, 438, 5);
        }

        // The ID card, like Windows' DrawCard: her picture, name, title badge, points pill, state cells
        // with separators, the MAX READY charge row, Motion/Set once, and SETUP.
        private void Card()
        {
            card = new GlassCard();
            At(Page, card, 68, 270, 438, 162.4);
            facePic = new GlassPic { Tag = "CAPRI", Face = true };
            if (Program.GlassShot == null) facePic.ScreenPointer = delegate { try { return pet.MouseAt != null ? pet.MouseAt() : pet.Desk.Pointer(); } catch (Exception) { return null; } };
            At(Page, facePic, 78, 280, 100, 110);
            character = At(Page, new GlassCaption { Text = "CAPRI", Size = 14, Track = 14 * .12, Font = MainframeTheme.Title, Ink = MainframeTheme.GlassRed }, 192, 282, 160, 17.5);
            // The title badge, like Windows' [NETRUNNER]: a red-inset chip beside her name.
            double nameW = MainframeTheme.TextWidth("CAPRI", 14, MainframeTheme.Title, 14 * .12);
            badge = new GlassCaption { Text = "NETRUNNER", Face = MainframeTheme.GlassFonts.Badge, Ink = new SolidColorBrush(MainframeTheme.GlassA("#F58078", 1)) };
            double badgeX = 192 + nameW + 8;
            At(Page, badge, badgeX, 281, 78, 18);
            var badgeFrame = new GlassBadgeFrame();
            At(Page, badgeFrame, badgeX, 281, 78, 18);
            points = new GlassPill();
            At(Page, points, 68 + 291, 279, 137, 25);
            brain = Cell("BRAIN", "LOCAL", 192, 318, 65);
            brainSwitch = At(Page, new GlassButton { Style = GlassButtonStyle.KSmall, Text = "TURN OFF" }, 259, 319.5, 79, 24, "Turn off her brain");
            brainSwitch.Click += delegate { pet.SetNoAi(!pet.MainframeNoAi); Sync(); };
            voice = Cell("VOICE", "OFF", 350, 318);
            hearing = Cell("HEARING", "AUTO", 192, 349);
            security = Cell("SECURITY", "TRUSTED", 350, 349);
            // The cells' separators, like Windows' Cell(line:true): a 1px rule under BRAIN and VOICE.
            At(Page, new GlassRule(), 192, 347, 146, 1);
            At(Page, new GlassRule(), 350, 347, 146, 1);
            var motion = At(Page, new GlassCaption { Text = "Motion:", Face = MainframeTheme.GlassFonts.Dim, Ink = MainframeTheme.GlassDim }, 192, 379.1, 58, 15.5);
            motionSwitch = At(Page, new GlassButton { Style = GlassButtonStyle.KSmall, Text = "FULL" }, 252, 374.9, 86, 24, "Motion");
            motionSwitch.Click += delegate { pet.SetMainframeMotion((int)(pet.MainframeMotion == GlassMotionMode.Full ? GlassMotionMode.Light : pet.MainframeMotion == GlassMotionMode.Light ? GlassMotionMode.Off : GlassMotionMode.Full)); Sync(); };
            var setOnce = At(Page, new GlassCaption { Text = "Set once:", Face = MainframeTheme.GlassFonts.Dim, Ink = MainframeTheme.GlassDim }, 350, 379.1, 68, 15.5);
            setup = At(Page, new GlassButton { Style = pet.MainframeNoAi ? GlassButtonStyle.ObSmall : GlassButtonStyle.KSmall, Text = "SETUP >" }, 68 + 428 - 90, 374.9, 90, 24, "Set up her brain");
            setup.Click += delegate { pet.GlassRoute("setup"); Close(); };
            // The MAX READY row, like Windows' NoteRow: a charge bar across the card with the note right-aligned.
            maxBar = new GlassCharge();
            At(Page, maxBar, 192, 310.5, 296, 3);
            maxNote = At(Page, new GlassCaption { Text = "", Size = 10.5, Track = 10.5 * .16, Ink = MainframeTheme.GlassDim, Bold = false, Align = TextAlignment.Right }, 388, 305, 108, 14);
        }

        // A state cell on the ID card: a small tracked label over a mono value. Windows' Cell takes a
        // valueWidth (65 for BRAIN, so the value never runs under the TURN OFF button); we match it.
        private GlassCaption Cell(string label, string value, double x, double y, double valueWidth = 146)
        {
            var head = At(Page, new GlassCaption { Text = label, Face = MainframeTheme.GlassFonts.Lbl, Ink = new SolidColorBrush(MainframeTheme.GlassA("#F05A5E", 1)) }, x, y, 146, 11.4);
            AutomationProperties.SetName(head, label);
            // Values clip and end in an ellipsis when they are too wide, like Windows' g.Text clip.
            var line = At(Page, new GlassCaption { Text = value, Face = MainframeTheme.GlassFonts.Val, Ink = MainframeTheme.GlassInk, Ellipsis = true }, x, y + 11.4, valueWidth, 17.55);
            AutomationProperties.SetName(line, label + " value");
            return line;
        }

        // The USING row, like Windows' DrawUsing: CPU, RAM and GPU with meters fed by the resources
        // sampler, the whole row a button opening the Resources sheet, and the arrow at its right.
        private void UsingRow()
        {
            At(Page, new GlassRule(), 78, 401.9, 418, 1);
            At(Page, new GlassCaption { Text = "USING", Face = MainframeTheme.GlassFonts.Lbl, Ink = new SolidColorBrush(MainframeTheme.GlassA("#F05A5E", 1)) }, 78, 410.4, 45, 11.4);
            string[] names = { "CPU", "RAM", "GPU" };
            double[] slots = { 131, 239, 375 };
            for (int i = 0; i < 3; i++)
            {
                At(Page, new GlassCaption { Text = names[i], Face = MainframeTheme.GlassFonts.Lbl, Ink = new SolidColorBrush(MainframeTheme.GlassA("#F05A5E", 1)) }, slots[i], 410.4, 45, 11.4);
                double labelW = MainframeTheme.TextWidth(names[i], 9.5, MainframeTheme.Label, 9.5 * .2);
                usingMeters[i] = new GlassMeter();
                At(Page, usingMeters[i], slots[i] + labelW + 6, 414.1, 36, 4);
                usingNumbers[i] = At(Page, new GlassCaption { Text = "-", Face = MainframeTheme.GlassFonts.Num, Ink = MainframeTheme.GlassInk }, slots[i] + labelW + 48, 409.9, 80, 12.5);
                AutomationProperties.SetName(usingNumbers[i], names[i] + " use");
            }
            // The whole row opens the Resources sheet, like Windows' home.using hit.
            var row = new Control { Cursor = new Cursor(StandardCursorType.Hand) };
            row.PointerPressed += (_, e) => { e.Handled = true; new ResourcesSheet(pet).Show(this); };
            At(Page, row, 78, 402, 418, 20);
            // The right-pointing arrow at the row's end, like Windows' arrow poly.
            var arrow = new GlassArrow();
            At(Page, arrow, 490, 411.6, 6, 9);
        }

        // The TOOLS row, like Windows' DrawHeader + DrawChips + DrawGrid: the TOOLS title, live count,
        // the SORTING label and sort dropdown, five chips, and the tile grid in its scroll region.
        private void ToolsRow()
        {
            At(Page, new GlassCaption { Text = "TOOLS", Face = MainframeTheme.GlassFonts.Title, Ink = MainframeTheme.GlassRed }, 68, 443.4, 80, 28);
            count = At(Page, new GlassCaption { Text = "[35]", Face = MainframeTheme.GlassFonts.Count, Ink = MainframeTheme.GlassCyan }, 68 + 73.6, 447.9, 40, 19);
            pad = At(Page, new GlassButton { Style = GlassButtonStyle.KSmall, Text = "NEONI PAD ›", Tone = 1 }, 68 + 118, 444.4, 108, 26, "Neoni pad");
            pad.Click += delegate { pet.GlassRoute("main"); Close(); };
            At(Page, new GlassCaption { Text = "SORTING", Face = MainframeTheme.GlassFonts.Sort, Ink = new SolidColorBrush(MainframeTheme.HueColour(0)) }, 68 + 237.1, 451.3, 60, 12.1);
            sort = new GlassDropdown();
            sort.Options(GlassTools.Sorts);
            sort.Pick(0);
            At(Page, sort, 68 + 298, 443.4, 140, 28);
            sort.Changed += delegate (int index) { sortIndex = index; Deal(); };
            string[] chipNames = { "ALL", "DO", "PLAY", "MAKE", "HER" };
            string[] chipIcons = { "apps", "computer", "games", "code", "gifs" };
            int[] chipHues = { -1, 0, 1, 2, 3 };
            for (int i = 0; i < 5; i++)
            {
                int index = i;
                chips[i] = new GlassChip { Icon = chipIcons[i], Text = chipNames[i], Count = GlassTools.CountOf(i), Hue = chipHues[i] >= 0 ? chipHues[i] : default(int?), Picked = i == 0 };
                At(Page, chips[i], 68 + i * 77, 480.4, 70, 46);
                chips[i].PointerPressed += delegate { SetChip(index); };
            }
            // The scroll region: the tile grid lives in a clipped viewport, like Windows' BeginScroll.
            gridHost = new GlassGridHost();
            At(Page, gridHost, 62, 530.4, 444, 246);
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
                var tile = new GlassTile { Icon = tool.Icon, TagText = GlassTools.Cats[tool.Cat], NameText = tool.Name, Hue = tool.Cat, Picked = tool.Id == pickedId };
                gridHost.Add(tile, tool.Id, Math.Round(6 + (at % 4) * 109.5), 6 + (at / 4) * 102, 99, 92);
                string id = tool.Id;
                tile.PointerPressed += delegate { Pick(id); };
                at++;
            }
            count.Text = "[" + gridHost.Tiles + "]";
        }

        private void Pick(string id)
        {
            pickedId = id;
            gridHost.Pick(id);
            StripPick(id);
        }

        // The strip under the grid, like Windows' DrawStrip: the picked tool's icon bed, name, type and
        // caption, with OPEN [F].
        private void Strip()
        {
            var bed = new GlassStrip { Width = 438, Height = 71.2 };
            At(Page, bed, 68, 784.4, 438, 71.2);
            stripIcon = new GlassIconBed { Width = 42, Height = 42 };
            At(Page, stripIcon, 80, 799, 42, 42);
            nameCaption = At(Page, new GlassCaption { Text = "HER COMPUTER", Face = MainframeTheme.GlassFonts.Name, Ink = MainframeTheme.GlassRed }, 134, 792.4, 259, 21);
            typeCaption = At(Page, new GlassCaption { Text = "TOOL · DO", Face = MainframeTheme.GlassFonts.Type, Ink = new SolidColorBrush(MainframeTheme.HueColour(0)) }, 134, 799.4, 120, 11);
            capCaption = At(Page, new GlassCaption { Text = "Her own little PC. She looks things up there first.", Face = MainframeTheme.GlassFonts.Cap, Ink = MainframeTheme.GlassInk, Lines = 2 }, 134, 816.4, 259, 31.2);
            openButton = At(Page, new GlassButton { Style = GlassButtonStyle.CtaSmall, Text = "OPEN", KeyCap = "F", Lit = true }, 405, 803, 91, 34, "Open the picked tool");
            openButton.Click += delegate { OpenPicked(); };
            StripPick(pickedId);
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
            double nameW = MainframeTheme.TextWidth(tool.Name, 16, MainframeTheme.Label, 16 * .06);
            Canvas.SetLeft(typeCaption, 134 + nameW + 8 - CropX);
            typeCaption.Text = "TOOL · " + GlassTools.Cats[tool.Cat];
            typeCaption.Ink = new SolidColorBrush(MainframeTheme.HueColour(tool.Cat));
            capCaption.Text = tool.Caption;
        }

        private void OpenPicked()
        {
            GlassTool tool = Array.Find(GlassTools.All, t => t.Id == pickedId);
            if (tool == null) return;
            recent = GlassTools.Remember(recent, tool.Id);
            tool.Open(pet, this);
        }

        // The kofi banner, like Windows' DrawKofi: a gold-tinted box with the heart badge, her support
        // pitch and the KO-FI › CTA.
        private void Kofi()
        {
            var box = new GlassKofi { Width = 438, Height = 44 };
            At(Page, box, 68, 862.6, 438, 44);
            box.PointerPressed += delegate { if (Program.Smoke == null) Pet.Browse("https://ko-fi.com/lachysdev"); };
            box.Cursor = new Cursor(StandardCursorType.Hand);
        }

        // The footer, like Windows' DrawFooter: CAPRI row (HIDE/BRING HERE/RIDE CURSOR/HOLOGRAM) and links.
        private void Footer()
        {
            At(Page, new GlassRule(), 68, 914.6, 438, 1);
            At(Page, new GlassCaption { Text = "CAPRI", Face = MainframeTheme.GlassFonts.Sec, Ink = new SolidColorBrush(MainframeTheme.GlassA("#F05A5E", 1)) }, 68, 932.1, 50, 11);
            string[] labels = { pet.Away ? "SHOW" : "HIDE", "BRING HERE", "RIDE CURSOR", "HOLOGRAM" };
            double x = 123.8;
            for (int i = 0; i < 4; i++)
            {
                int at = i;
                bool holo = i == 3;
                double w = MainframeTheme.FooterFit(labels[i], holo);
                var key = At(Page, new GlassButton { Style = GlassButtonStyle.KSmall, Text = labels[i] }, x, 925.6, w, 24, labels[i]);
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
            Action[] linkActs = { () => { if (Program.Smoke == null) Pet.Browse("https://ko-fi.com/lachysdev"); }, () => pet.CheckUpdate(true), () => Pet.Browse(Pet.HelpPage), () => pet.OpenLegacyMainframe() };
            double lx = 68;
            for (int i = 0; i < 4; i++)
            {
                int at = i;
                double w = links[i].Length * 6.485;
                var link = At(Page, new GlassButton { Style = GlassButtonStyle.Link, Text = links[i] }, lx, 959.6, w, 14.4, links[i]);
                link.Click += delegate { linkActs[at](); };
                lx += w + 16;
            }
            double qw = "Quit Capri".Length * 6.485;
            var quit = At(Page, new GlassButton { Style = GlassButtonStyle.Link, Text = "Quit Capri" }, 68 + 438 - qw, 959.6, qw, 14.4, "Quit Capri");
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

        // The picked tab; HOME is the only glass page so far, so the other three just move her nav
        // highlight until their pages are ported.
        internal int Tab { get { return tabIndex; } }
        internal GlassNavRule NavBar { get { return navRule; } }
        internal GlassTab TabAt(int index) { return tabs[index]; }
        internal void ShowTab(int index)
        {
            index = ((index % 4) + 4) % 4;
            Pick(index);
        }
        private void Pick(int index)
        {
            tabIndex = index;
            for (int i = 0; i < tabs.Length; i++) if (tabs[i] != null) tabs[i].Picked = i == index;
            if (navRule != null) navRule.Slide(106 + index * 92 + 16 - CropX);
            ShowHome(index != 1);
            if (calls != null) { if (index == 1) calls.Enter(Environment.TickCount); else calls.Leave(); }
            bool eyes = shown && !closed && index != 1 && !MainframeTheme.MotionOff && Program.GlassShot == null;
            if (eyes) { if (!eyeClock.IsEnabled) eyeClock.Start(); }
            else eyeClock.Stop();
        }

        // Q and E cycle the tabs, like Windows' Handle2: plain keys only, and never while a text box
        // has the keyboard (the legacy search box and the sort box type letters).
        private bool CycleKeys(KeyEventArgs e)
        {
            if (e.KeyModifiers != KeyModifiers.None) return false;
            if (FocusManager?.GetFocusedElement() is TextBox) return false;
            if (e.Key == Key.Q || e.Key == Key.E) { ShowTab(tabIndex + (e.Key == Key.E ? 1 : -1)); return true; }
            return tabIndex == 1 && CallsKey(e.Key);
        }
        private bool CallsKey(Key key)
        {
            if (calls == null) return false;
            int at = key >= Key.D1 && key <= Key.D5 ? key - Key.D1 : key >= Key.NumPad1 && key <= Key.NumPad5 ? key - Key.NumPad1 : -1;
            if (at >= 0) { calls.Pick(at); return true; }
            if (key == Key.F) { calls.Run(); return true; }
            return false;
        }
        internal GlassCallsPage Calls { get { return calls; } }
        internal GlassPic FacePic { get { return facePic; } }
        internal bool EyeTicking { get { return eyeClock.IsEnabled; } }

        // Puts her live state on the card and the title pill, like the old GlassHomeSheet's Sync.
        internal void Sync()
        {
            character.Text = Brain.Nickname ?? "CAPRI";
            brain.Text = pet.MainframeBrainKindLabel.ToUpperInvariant();
            brainSwitch.Text = pet.MainframeNoAi ? "TURN ON" : "TURN OFF";
            brainSwitch.Style = pet.MainframeNoAi ? GlassButtonStyle.ObSmall : GlassButtonStyle.KSmall;
            motionSwitch.Text = pet.MainframeMotion == GlassMotionMode.Off ? "OFF" : pet.MainframeMotion == GlassMotionMode.Light ? "LIGHT" : "FULL";
            voice.Text = pet.MainframeVoiceMode == 0 ? "OFF" : pet.MainframeVoiceMode == 1 ? "RETAINED · LOCAL" : pet.MainframeVoiceMode == 2 ? "CUSTOM · LOCAL" : pet.MainframeVoiceMode == 3 ? "CLOUD" : "SYSTEM";
            hearing.Text = pet.HearingNow.Text.ToUpperInvariant();
            security.Text = Security.PresetName.ToUpperInvariant();
            PointsShop shop = pet.Points;
            string balance = shop == null ? "0" : shop.Balance.ToString("N0");
            points.Number = balance;
            points.Lit = shop != null && (shop.MaxReady || shop.MaxActive);
            points.InvalidateVisual();
            titlePill.Number = balance;
            titlePill.Lit = shop != null && (shop.MaxReady || shop.MaxActive);
            titlePill.InvalidateVisual();
            // A reward waiting on MAX puts the unseen dot on the HOME tab's icon, the same signal
            // the title pill's glow dot gives (Windows' maxDot).
            if (tabs[0] != null) { bool unseen = shop != null && shop.MaxReady && !shop.MaxActive; if (tabs[0].Alert != unseen) { tabs[0].Alert = unseen; tabs[0].InvalidateVisual(); } }
            // The title badge and the MAX note, like Windows' NoteText + NoteRow.
            string title = shop == null ? null : shop.Title;
            badge.Text = string.IsNullOrEmpty(title) ? "NETRUNNER" : title.ToUpperInvariant();
            badge.InvalidateVisual();
            if (shop != null && shop.Enabled)
            {
                int goal = PointsShop.PassPrices[0];
                string note;
                bool lit = shop.MaxActive;
                if (shop.MaxActive) note = shop.PassPill;
                else if (!PointsShop.FundedMax) note = shop.Balance < goal ? goal - shop.Balance + " TO MAX 1H" : "MAX OPENS SOON";
                else if (shop.MaxReady) note = "MAX READY";
                else note = shop.Balance < goal ? goal - shop.Balance + " TO MAX 1H" : "MAX BACK AT MIDNIGHT";
                if (shop.MaxReady || shop.MaxActive) lit = true;
                maxNote.Text = note;
                maxNote.Ink = lit ? MainframeTheme.GlassCyan : MainframeTheme.GlassDim;
                double noteW = MainframeTheme.TextWidth(note, 10.5, MainframeTheme.Label, 10.5 * .16);
                maxBar.Width = Math.Max(20, 496 - noteW - 8 - 192);
                maxBar.Progress = Math.Min(1, (double)shop.Balance / goal);
                maxBar.Lit = lit;
                maxBar.InvalidateVisual();
            }
            else { maxBar.Progress = 0; maxBar.InvalidateVisual(); maxNote.Text = ""; }
            bool eyes = shown && !closed && tabIndex != 1 && !MainframeTheme.MotionOff && Program.GlassShot == null;
            if (eyes) { if (!eyeClock.IsEnabled) eyeClock.Start(); }
            else eyeClock.Stop();
        }

        internal string BrainLabel { get { return brain.Text; } }
        internal string SecurityLabel { get { return security.Text; } }
        internal string PointsLabel { get { return points.Number + " PTS"; } }
        // The layout guard the smoke reads: a value box and the button beside it, in page coordinates,
        // so no value can run under its button.
        internal Rect BrainValueBox { get { return BoxOf(brain); } }
        internal Rect BrainButtonBox { get { return BoxOf(brainSwitch); } }
        internal Rect HearingValueBox { get { return BoxOf(hearing); } }
        internal double CardRight { get { return 68 - CropX + 438; } }
        internal string SetupText { get { return setup.Text; } }
        internal string StripName { get { return nameCaption.Text; } }
        internal GlassGridHost Grid { get { return gridHost; } }
        internal Control ChipAt(int index) { return chips[index]; }
        private Rect BoxOf(Control child)
        {
            Point? p = child.TranslatePoint(new Point(0, 0), Page);
            return p.HasValue ? new Rect(p.Value, child.Bounds.Size) : new Rect(0, 0, 0, 0);
        }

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
        private const double RailW = 4, GrabW = 12, Step = 54, GlideMs = 140;
        private readonly Canvas inner = new Canvas();
        private readonly List<GlassTile> tiles = new List<GlassTile>();
        private readonly List<string> ids = new List<string>();
        private readonly GlassTween tween;
        private double offset, target, contentHeight, viewHeight;
        private bool dragging;
        private double dragStart, dragFrom;
        internal int Tiles { get { return tiles.Count; } }
        internal double Offset { get { return offset; } }
        internal double Max { get { return MaxScroll; } }
        internal double Thumb { get { return ThumbHeight; } }
        internal Control TileAt(int index) { return tiles[index]; }

        public GlassGridHost()
        {
            ClipToBounds = true;
            Child = inner;
            tween = new GlassTween(() => Apply(Environment.TickCount));
            AddHandler(PointerPressedEvent, (_, e) => Press(e), RoutingStrategies.Tunnel);
            AddHandler(PointerMovedEvent, (_, e) => Move(e), RoutingStrategies.Tunnel);
            AddHandler(PointerReleasedEvent, (_, e) => Release(e), RoutingStrategies.Tunnel);
            AddHandler(PointerWheelChangedEvent, (_, e) => Wheel(e), RoutingStrategies.Bubble, true);
        }

        private double MaxScroll { get { return Math.Max(0, contentHeight - viewHeight); } }
        private double ThumbHeight { get { return MaxScroll <= 0 ? 0 : Math.Max(24, viewHeight * viewHeight / contentHeight); } }
        private double RailX { get { return Bounds.Width - RailW; } }
        private double ThumbY { get { return MaxScroll <= 0 ? 0 : offset / MaxScroll * (viewHeight - ThumbHeight); } }
        private bool InGrab(Point p) { return p.X >= RailX - (GrabW - RailW) && p.Y >= 0 && p.Y <= viewHeight; }

        internal void SlideTo(double y)
        {
            target = Math.Max(0, Math.Min(MaxScroll, y));
            tween.Value("sc", target, GlideMs, GlassEase.Out, Environment.TickCount, GlassKind.Move);
            Apply(Environment.TickCount);
        }

        private void Apply(double now, bool snap = false)
        {
            offset = snap ? target : Math.Max(0, Math.Min(MaxScroll, tween.Value("sc", target, GlideMs, GlassEase.Out, now, GlassKind.Move)));
            inner.RenderTransform = new TranslateTransform(0, -offset);
            InvalidateVisual();
        }

        private void Wheel(PointerWheelEventArgs e)
        {
            e.Handled = true;
            if (MaxScroll <= 0) return;
            target = Math.Max(0, Math.Min(MaxScroll, target - e.Delta.Y * Step));
            double now = Environment.TickCount;
            tween.Value("sc", target, GlideMs, GlassEase.Out, now, GlassKind.Move);
            Apply(now, e.IsInertial);
        }

        private void Press(PointerPressedEventArgs e)
        {
            if (MaxScroll <= 0 || !e.GetCurrentPoint(this).Properties.IsLeftButtonPressed) return;
            Point p = e.GetPosition(this);
            if (!InGrab(p)) return;
            double th = ThumbHeight;
            if (p.Y >= ThumbY && p.Y <= ThumbY + th) { dragStart = target; dragFrom = p.Y; }
            else
            {
                double at = Math.Max(0, Math.Min(MaxScroll, (p.Y - th / 2) / Math.Max(1, viewHeight - th) * MaxScroll));
                dragStart = at; dragFrom = p.Y;
                SlideTo(at);
            }
            dragging = true;
            e.Pointer.Capture(this);
            e.Handled = true;
        }

        private void Move(PointerEventArgs e)
        {
            if (!dragging) return;
            double th = ThumbHeight, span = Math.Max(1, viewHeight - th);
            target = Math.Max(0, Math.Min(MaxScroll, dragStart + (e.GetPosition(this).Y - dragFrom) / span * MaxScroll));
            tween.Value("sc", target, GlideMs, GlassEase.Out, Environment.TickCount, GlassKind.Move);
            Apply(Environment.TickCount);
        }

        private void Release(PointerReleasedEventArgs e)
        {
            if (!dragging) return;
            dragging = false;
            e.Pointer.Capture(null);
            e.Handled = true;
        }

        protected override void OnPointerCaptureLost(PointerCaptureLostEventArgs e) { dragging = false; base.OnPointerCaptureLost(e); }

        internal void Clear()
        {
            tiles.Clear();
            ids.Clear();
            inner.Children.Clear();
            offset = target = 0;
            inner.RenderTransform = new TranslateTransform(0, 0);
            contentHeight = 0;
        }

        internal void Add(GlassTile tile, string id, double x, double y, double w, double h)
        {
            tile.Width = w; tile.Height = h;
            Canvas.SetLeft(tile, x); Canvas.SetTop(tile, y);
            inner.Children.Add(tile);
            tiles.Add(tile);
            ids.Add(id);
            contentHeight = Math.Max(contentHeight, y + h);
            tile.Deal(tiles.Count - 1);
        }

        internal void Pick(string id)
        {
            for (int i = 0; i < tiles.Count; i++)
            {
                bool on = ids[i] == id;
                if (on && !tiles[i].Picked) { tiles[i].Lock(); tiles[i].Sweep(); }
                tiles[i].Picked = on;
                if (on && MaxScroll > 0)
                {
                    double y = Canvas.GetTop(tiles[i]), h = tiles[i].Height;
                    if (y < target) SlideTo(y);
                    else if (y + h > target + viewHeight) SlideTo(y + h - viewHeight);
                }
            }
            InvalidateVisual();
        }

        protected override void OnKeyDown(KeyEventArgs e)
        {
            if (MaxScroll > 0)
            {
                double page = Math.Max(102, viewHeight - 8);
                if (e.Key == Key.PageDown) { SlideTo(target + page); e.Handled = true; return; }
                if (e.Key == Key.PageUp) { SlideTo(target - page); e.Handled = true; return; }
                if (e.Key == Key.Home) { SlideTo(0); e.Handled = true; return; }
                if (e.Key == Key.End) { SlideTo(MaxScroll); e.Handled = true; return; }
            }
            base.OnKeyDown(e);
        }

        protected override Size ArrangeOverride(Size finalSize)
        {
            viewHeight = finalSize.Height;
            return base.ArrangeOverride(finalSize);
        }

        public override void Render(DrawingContext context)
        {
            // The scrolled inner canvas moves up, so its own background no longer covers the
            // viewport's lower part: the host itself catches the pointer over the gaps between tiles.
            if (Bounds.Width <= 0 || Bounds.Height <= 0) return;
            context.FillRectangle(Brushes.Transparent, new Rect(Bounds.Size));
            // The red scrollbar: a 4px rail at the right edge with a proportional thumb.
            if (contentHeight > viewHeight && viewHeight > 0)
            {
                int look = MainframeTheme.GlassShade;
                Color rail = MainframeTheme.GlassA("#FF5F58", .25), thumb = MainframeTheme.GlassRedAsColor();
                if (look > 0) { rail = MainframeTheme.MapGlass(rail, look); thumb = MainframeTheme.MapGlass(thumb, look); }
                double railX = RailX;
                context.FillRectangle(new SolidColorBrush(rail), new Rect(railX, 0, RailW, Bounds.Height));
                context.FillRectangle(new SolidColorBrush(thumb), new Rect(railX, ThumbY, RailW, ThumbHeight));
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
            Color rimHue = MainframeTheme.HueColour(Hue); if (look > 0) rimHue = MainframeTheme.MapGlass(rimHue, look);
            context.DrawRectangle(null, new Pen(new SolidColorBrush(Color.FromArgb(140, rimHue.R, rimHue.G, rimHue.B)), 1), box);
            // Rich, like Windows' strip: the RGB-split fringe and shine are her halo here — no tile glow.
            GlassIcons.Draw(context, Icon, new Rect((box.Width - 26) / 2, (box.Height - 26) / 2, 26, 26), new SolidColorBrush(MainframeTheme.HueColour(Hue)), .7);
        }
    }

    // The spine: the chamfered left rail with its lines and version mark, like Windows' DrawSpine.
    internal sealed class GlassSpine : Control
    {
        internal string Version = "";
        public override void Render(DrawingContext context)
        {
            if (Bounds.Width <= 0 || Bounds.Height <= 0) return;
            int look = MainframeTheme.GlassShade;
            var box = new Rect(0, 0, Bounds.Width, Bounds.Height);
            Color spineInk = MainframeTheme.GlassA("#EE5A52", 1), lineInk = MainframeTheme.GlassA("#280A0E", .09);
            if (look > 0) { spineInk = MainframeTheme.MapGlass(spineInk, look); lineInk = MainframeTheme.MapGlass(lineInk, look); }
            // Poly: (0,10) (10,0) (30,0) (30,860) (0,860) — the spine path from the Windows frame.
            var shape = MainframeTheme.Poly(0, 10, 10, 0, 30, 0, 30, box.Height, 0, box.Height);
            context.DrawGeometry(new SolidColorBrush(spineInk), null, shape);
            using (context.PushClip(box))
            {
                MainframeTheme.GlassStripes(context, shape, box, lineInk, 1, 3);
                context.FillRectangle(new SolidColorBrush(MainframeTheme.GlassA("#3A1418", 1)), new Rect(9, 420, 12, 2));
                // The rotated version mark at the spine's foot, like Windows' fSpine text.
                using (context.PushTransform(Matrix.CreateTranslation(15, 844) * Matrix.CreateRotation(-Math.PI / 2)))
                    MainframeTheme.TrackedText(context, Version, new Rect(0, -9, 100, 18), new SolidColorBrush(MainframeTheme.GlassA("#2A1015", 1)), 15, MainframeTheme.Title, 15 * .1, FontWeight.Bold, TextAlignment.Left);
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
            Color fill = MainframeTheme.GlassA("#28161C", 248 / 255.0), rimInk = MainframeTheme.GlassA("#E84246", 1);
            if (look > 0) { fill = MainframeTheme.MapGlass(fill, look); rimInk = MainframeTheme.MapGlass(rimInk, look); }
            // Poly: (0,0) (462,0) (484,22) (484,336) (476,344) (476,840) (456,860) (0,860) — the panelPath.
            var shape = MainframeTheme.Poly(0, 0, 462, 0, 484, 22, 484, 840, 456, 860, 0, 860);
            context.DrawGeometry(new SolidColorBrush(fill), null, shape);
            using (context.PushClip(box))
            {
                // The scanlines inside the panel: 3px apart, like Windows.
                var scanPen = new Pen(new SolidColorBrush(MainframeTheme.GlassA("#FFFFFF", 6 / 255.0)), 1);
                for (double y = 3; y < box.Height; y += 3) context.DrawLine(scanPen, new Point(0, y), new Point(box.Width, y));
            }
            // The rim: Windows' 1.5px outline stroke of the panel path inset .75.
            var outline = MainframeTheme.Poly(.75, .75, 461.69, .75, 483.25, 22.31, 483.25, 839.69, 455.69, 859.25, .75, 859.25);
            context.DrawGeometry(null, new Pen(new SolidColorBrush(rimInk), 1.5), outline);
        }
    }

    // The nav bar's cyan marker under the picked tab: it snaps to the picked tab's x on
    // Windows' NavSnapMs (300 ms) overshoot curve.
    internal sealed class GlassNavRule : Control
    {
        private double from, target, at = double.NegativeInfinity;
        private readonly GlassTween tween;
        public GlassNavRule() { tween = new GlassTween(Step); }
        internal double Target { get { return target; } set { if (at == double.NegativeInfinity) { Canvas.SetLeft(this, value); target = value; from = value; } } }
        internal double X
        {
            get
            {
                if (at == double.NegativeInfinity) return target;
                double k = tween.Value("nav", 1, 300, GlassEase.Snap, Math.Max(Environment.TickCount, at), GlassKind.Move);
                if (k >= 1) { at = double.NegativeInfinity; return target; }
                return from + (target - from) * k;
            }
        }
        internal bool Moving { get { return at != double.NegativeInfinity && Environment.TickCount < at + 300; } }
        internal void Slide(double x)
        {
            if (x == target && at == double.NegativeInfinity) return;
            from = X;
            target = x; at = Environment.TickCount;
            tween.Play("nav", 300, GlassEase.Snap, at, GlassKind.Move);
            Step();
        }
        private void Step()
        {
            double x = X;
            if (Math.Abs(x - Canvas.GetLeft(this)) > .01) Canvas.SetLeft(this, x);
            InvalidateVisual();
        }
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

    // The kofi banner, like Windows' DrawKofi: a gold-tinted cut bed, a dark heart badge with the gold
    // heart, her support pitch, and the gold KO-FI › CTA.
    internal sealed class GlassKofi : Control
    {
        private static readonly Geometry heart = Geometry.Parse("M12 21.35l-1.45-1.32C5.4 15.36 2 12.28 2 8.5 2 5.42 4.42 3 7.5 3c1.74 0 3.41.81 4.5 2.09C13.09 3.81 14.76 3 16.5 3 19.58 3 22 5.42 22 8.5c0 3.78-3.4 6.86-8.55 11.54L12 21.35z");
        public override void Render(DrawingContext context)
        {
            if (Bounds.Width <= 0 || Bounds.Height <= 0) return;
            int look = MainframeTheme.GlassShade;
            var box = new Rect(0, 0, Bounds.Width, Bounds.Height);
            Color fill = MainframeTheme.GlassA("#F4D646", .094), rim = MainframeTheme.GlassA("#F4D646", .77), gold = MainframeTheme.GlassA("#F4D646", 1);
            if (look > 0) { fill = MainframeTheme.MapGlass(fill, look); rim = MainframeTheme.MapGlass(rim, look); gold = MainframeTheme.MapGlass(gold, look); }
            context.DrawGeometry(new SolidColorBrush(fill), null, MainframeTheme.CutBottomRight(box, 10));
            context.DrawGeometry(new SolidColorBrush(rim), null, MainframeTheme.RimBottomRight(box, 10, 1));
            var badge = new Rect(10, 9, 26, 26);
            context.DrawGeometry(new SolidColorBrush(MainframeTheme.GlassA("#F4D646", .157)), null, MainframeTheme.Poly(badge.X, badge.Y, badge.Right, badge.Y, badge.Right, badge.Bottom, badge.X, badge.Bottom));
            context.DrawRectangle(null, new Pen(new SolidColorBrush(MainframeTheme.GlassA("#F4D646", .55)), 1), badge);
            using (context.PushTransform(Matrix.CreateScale(15 / 24.0, 15 / 24.0) * Matrix.CreateTranslation(badge.X + 5.5, badge.Y + 5.5)))
                context.DrawGeometry(new SolidColorBrush(gold), null, heart);
            MainframeTheme.TrackedText(context, "KEEP CAPRI & FREE MAX ONLINE", new Rect(46, 7.5, 283, 14.5), new SolidColorBrush(gold), 13, MainframeTheme.Label, 13 * .08, FontWeight.Bold, TextAlignment.Left);
            MainframeTheme.TrackedText(context, "ko-fi.com/lachysdev · optional support", new Rect(46, 23.5, 283, 13), new SolidColorBrush(MainframeTheme.GlassA("#F4E08E", .84)), 10.5, MainframeTheme.GlassMono, 0, FontWeight.Normal, TextAlignment.Left);
            var cta = new Rect(box.Width - 101, 7, 91, 30);
            context.DrawGeometry(new SolidColorBrush(gold), null, MainframeTheme.CutBottomRight(cta, 8));
            MainframeTheme.TrackedText(context, "KO-FI ›", new Rect(cta.X, cta.Y, cta.Width - 2, cta.Height), new SolidColorBrush(MainframeTheme.GlassA("#1A1006", 1)), 13.5, MainframeTheme.Label, 13.5 * .14, FontWeight.Bold, TextAlignment.Center);
        }
    }
}