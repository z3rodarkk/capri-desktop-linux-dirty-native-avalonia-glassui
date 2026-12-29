using System;
using Avalonia;
using Avalonia.Automation;
using Avalonia.Controls;
using Avalonia.Media;

namespace CapriDesktop
{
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

    internal sealed class GlassHomeSheet : MainframeWindow
    {
        private readonly Pet pet;
        private readonly GlassCaption brain, voice, hearing, security, motion, character;
        private readonly GlassButton brainSwitch, motionSwitch, setup;
        private readonly GlassPill points;
        private readonly GlassCard card;

        internal GlassHomeSheet(Pet owner) : base("Glass Home")
        {
            pet = owner;
            ShowInTaskbar = false;
            Page.Width = 438;
            Page.Height = 704;
            Put(Page, new GlassGround(), 0, 0, 438, 704);
            var title = Put(Page, new GlassCaption { Text = "HOME", Size = 22, Track = 22 * .08, Ink = MainframeTheme.GlassRed }, 10, 8, 120, 28);
            AutomationProperties.SetName(title, "HOME");
            var close = Put(Page, new GlassButton { Style = GlassButtonStyle.KSmall, Text = "X" }, 402, 12, 26, 22, "Close");
            close.Click += delegate { Close(); };
            card = new GlassCard();
            Put(Page, card, 0, 44, 438, 162.4);
            character = Put(Page, new GlassCaption { Text = "CAPRI", Size = 16, Track = 16 * .06, Ink = MainframeTheme.GlassRed }, 124, 56, 160, 16);
            points = Put(Page, new GlassPill { Text = "0 PTS" }, 291, 53, 137, 25);
            brain = Cell("BRAIN", "LOCAL", 124, 95);
            brainSwitch = Put(Page, new GlassButton { Style = GlassButtonStyle.KSmall, Text = "TURN OFF" }, 191, 96.5, 79, 24, "Turn off her brain");
            brainSwitch.Click += delegate { pet.SetNoAi(!pet.MainframeNoAi); Sync(); };
            voice = Cell("VOICE", "OFF", 282, 95);
            hearing = Cell("HEARING", "AUTO", 124, 126);
            security = Cell("SECURITY", "TRUSTED", 282, 126);
            motion = Put(Page, new GlassCaption { Text = "Motion: FULL", Size = 11, Ink = MainframeTheme.GlassDim }, 124, 155, 150, 15);
            motionSwitch = Put(Page, new GlassButton { Style = GlassButtonStyle.KSmall, Text = "FULL" }, 184, 151.4, 86, 24, "Motion");
            setup = Put(Page, new GlassButton { Style = GlassButtonStyle.KSmall, Text = "SETUP >" }, 438 - 96, 151.4, 90, 24, "Set up her brain");
            setup.Click += delegate { new Mainframe(pet).OpenPage("setup"); Close(); };
            Sync();
            Fit(438, 704, 1);
        }

        private GlassCaption Cell(string label, string value, double x, double y)
        {
            var head = Put(Page, new GlassCaption { Text = label, Size = 9.5, Track = 9.5 * .2, Ink = new SolidColorBrush(MainframeTheme.GlassA("#F05A5E", 1)) }, x, y, 146, 11.4);
            AutomationProperties.SetName(head, label);
            var line = Put(Page, new GlassCaption { Text = value, Size = 13, Ink = MainframeTheme.GlassInk, Bold = false }, x, y + 11.4, 146, 17.55);
            AutomationProperties.SetName(line, label + " value");
            return line;
        }

        internal string BrainLabel { get { return brain.Text; } }
        internal string SecurityLabel { get { return security.Text; } }
        internal string PointsLabel { get { return points.Text; } }

        internal void Sync()
        {
            character.Text = Brain.Nickname ?? "CAPRI";
            brain.Text = pet.MainframeBrainKindLabel.ToUpperInvariant();
            brainSwitch.Text = pet.MainframeNoAi ? "TURN ON" : "TURN OFF";
            voice.Text = pet.MainframeVoiceMode == 0 ? "OFF" : pet.MainframeVoiceMode == 1 ? "RETAINED · LOCAL" : pet.MainframeVoiceMode == 2 ? "CUSTOM · LOCAL" : pet.MainframeVoiceMode == 3 ? "CLOUD" : "SYSTEM";
            hearing.Text = pet.HearingNow.Text.ToUpperInvariant();
            security.Text = Security.PresetName.ToUpperInvariant();
            PointsShop shop = pet.Points;
            points.Text = (shop == null ? 0 : shop.Balance) + " PTS";
            points.Lit = shop != null && shop.MaxReady;
            points.InvalidateVisual();
        }
    }
}