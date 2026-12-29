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
            Fit(438, 704, 1);
        }
    }
}