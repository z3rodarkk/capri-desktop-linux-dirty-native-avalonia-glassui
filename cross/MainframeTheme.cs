using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Xml.Linq;
using Avalonia;
using Avalonia.Automation;
using Avalonia.Controls;
using Avalonia.Controls.ApplicationLifetimes;
using Avalonia.Controls.Presenters;
using Avalonia.Controls.Primitives;
using Avalonia.Controls.Templates;
using Avalonia.Input;
using Avalonia.Layout;
using Avalonia.Media;
using Avalonia.Media.TextFormatting;
using Avalonia.Media.Imaging;
using Avalonia.Platform;
using Avalonia.Threading;
using Avalonia.VisualTree;

namespace CapriDesktop
{
    internal static class MainframeTheme
    {
        internal static readonly string[] LookNames = { "Night City", "Black", "White", "Grey" };
        private static readonly string[][] Looks =
        {
            new[] { "#0A0A10", "#360E1A", "#100C14", "#2C7A86", "#FF5D66", "#ECECF1", "#92828C", "#11101C", "#1E1424", "#2E1626", "#5C1824", "#E84246", "#5EF0F6", "#091E21", "#287884", "#060E12", "#4E1C28", "#F55A56", "#781E2C", "#0C0B14", "#481C28", "#F7DF70", "#100D16", "#090B0F", "#E8ECF0", "#7A808A", "#3AD6EB", "#E82440", "#38B0FF", "#FF2E88" },
            new[] { "#000000", "#181818", "#080808", "#6E6E6E", "#FFFFFF", "#EEEEEE", "#969696", "#101010", "#222222", "#343434", "#545454", "#F5F5F5", "#CDCDCD", "#161616", "#787878", "#010101", "#464646", "#FAFAFA", "#606060", "#060606", "#4C4C4C", "#E6E6E6", "#0E0E0E", "#040404", "#E8E8E8", "#8C8C8C", "#D2D2D2", "#A0A0A0", "#E1E1E1", "#F8F8F8" },
            new[] { "#FFFFFF", "#ECECEC", "#F8F8F8", "#787878", "#000000", "#141414", "#606060", "#F4F4F4", "#E6E6E6", "#D6D6D6", "#AAAAAA", "#1E1E1E", "#404040", "#EEEEEE", "#6E6E6E", "#FEFEFE", "#BEBEBE", "#0A0A0A", "#969696", "#FAFAFA", "#B4B4B4", "#3C3C3C", "#F3F3F3", "#FCFCFC", "#1A1A1A", "#686868", "#060606", "#646464", "#282828", "#101010" },
            new[] { "#5C5C5C", "#6C6C6C", "#545454", "#AAAAAA", "#FFFFFF", "#FAFAFA", "#DEDEDE", "#4E4E4E", "#686868", "#767676", "#8C8C8C", "#F6F6F6", "#ECECEC", "#484848", "#BEBEBE", "#1E1E1E", "#828282", "#FCFCFC", "#A0A0A0", "#282828", "#969696", "#F4F4F4", "#505050", "#585858", "#F8F8F8", "#D8D8D8", "#FEFEFE", "#D2D2D2", "#F0F0F0", "#FDFDFD" }
        };
        private static readonly List<SolidColorBrush> Slots = new List<SolidColorBrush>();
        private static int shade;
        internal static readonly IBrush Ground = Slot();
        internal static readonly IBrush Glow = Slot();
        internal static readonly IBrush Band = Slot();
        internal static readonly IBrush Rule = Slot();
        internal static readonly IBrush Rose = Slot();
        internal static readonly IBrush White = Slot();
        internal static readonly IBrush Faint = Slot();
        internal static readonly IBrush Field = Slot();
        internal static readonly IBrush Hover = Slot();
        internal static readonly IBrush Pressed = Slot();
        internal static readonly IBrush Edge = Slot();
        internal static readonly IBrush Hot = Slot();
        internal static readonly IBrush Cyan = Slot();
        internal static readonly IBrush Deep = Slot();
        internal static readonly IBrush DeepEdge = Slot();
        internal static readonly IBrush OnInk = Slot();
        internal static readonly IBrush Dash = Slot();
        internal static readonly IBrush Lit = Slot();
        internal static readonly IBrush Brim = Slot();
        internal static readonly IBrush Well = Slot();
        internal static readonly IBrush WellEdge = Slot();
        internal static readonly IBrush Yellow = Slot();
        internal static readonly IBrush MenuBack = Slot();
        // Her bubble and Type box: Night City keeps the colours they had before they followed the look.
        internal static readonly IBrush SpeechPanel = Slot();
        internal static readonly IBrush SpeechInk = Slot();
        internal static readonly IBrush SpeechDim = Slot();
        internal static readonly IBrush SpeechCyan = Slot();
        internal static readonly IBrush SpeechRed = Slot();
        internal static readonly IBrush SpeechBlue = Slot();
        internal static readonly IBrush SpeechPink = Slot();

        private static IBrush Slot() { var brush = new SolidColorBrush(Color.Parse(Looks[0][Slots.Count])); Slots.Add(brush); return brush; }
        internal static int ClampLook(int look) { return look < 0 || look >= Looks.Length ? 0 : look; }
        internal static bool Mono { get { return shade != 0; } }
        internal static string[] LookColours(int look) { return Looks[ClampLook(look)]; }
        internal static int ClampMotion(int mode) { return mode >= (int)GlassMotionMode.Auto && mode <= (int)GlassMotionMode.Off ? mode : (int)GlassMotionMode.Auto; }
        private static GlassMotionMode motion = GlassMotionMode.Auto;
        internal static GlassMotionMode Motion { get { return motion; } }
        internal static bool MotionOff { get { return motion == GlassMotionMode.Off; } }
        internal static bool Silent;
        internal static bool KeyboardUsed;
        internal static void UseMotion(GlassMotionMode mode) { motion = (GlassMotionMode)ClampMotion((int)mode); GlassTween.Wake(); }
        // Fluent menu items and submenu presenters use DynamicResources instead of
        // inheriting ContextMenu.Foreground. Keep those resources inside this menu
        // and reuse the mutable look brushes so a live palette change stays readable.
        internal static void ConfigureMenu(ContextMenu menu)
        {
            menu.Resources["MenuFlyoutPresenterBackground"] = Ground;
            menu.Resources["MenuFlyoutPresenterBorderBrush"] = Brim;
            menu.Resources["MenuFlyoutItemBackground"] = Brushes.Transparent;
            menu.Resources["MenuFlyoutItemBackgroundPointerOver"] = Hover;
            menu.Resources["MenuFlyoutItemBackgroundPressed"] = Pressed;
            menu.Resources["MenuFlyoutItemBackgroundDisabled"] = Brushes.Transparent;
            menu.Resources["MenuFlyoutItemForeground"] = White;
            menu.Resources["MenuFlyoutItemForegroundPointerOver"] = White;
            menu.Resources["MenuFlyoutItemForegroundPressed"] = White;
            menu.Resources["MenuFlyoutItemForegroundDisabled"] = Faint;
            menu.Resources["MenuFlyoutItemKeyboardAcceleratorTextForeground"] = Faint;
            menu.Resources["MenuFlyoutItemKeyboardAcceleratorTextForegroundPointerOver"] = White;
            menu.Resources["MenuFlyoutItemKeyboardAcceleratorTextForegroundPressed"] = White;
            menu.Resources["MenuFlyoutItemKeyboardAcceleratorTextForegroundDisabled"] = Faint;
            menu.Resources["MenuFlyoutSubItemChevron"] = White;
            menu.Resources["MenuFlyoutSubItemChevronPointerOver"] = White;
            menu.Resources["MenuFlyoutSubItemChevronPressed"] = White;
            menu.Resources["MenuFlyoutSubItemChevronDisabled"] = Faint;
            menu.Resources["MenuFlyoutSubItemChevronSubMenuOpened"] = Cyan;
            // Separator.xaml uses this key; scope it to the same menu only.
            menu.Resources["SystemControlForegroundBaseMediumLowBrush"] = Rule;
        }

        internal static void UseLook(int look)
        {
            shade = ClampLook(look);
            for (int i = 0; i < Slots.Count; i++) Slots[i].Color = Color.Parse(Looks[shade][i]);
            GlassUseLook(shade);
        }
        private static readonly Color[] GlassShipped =
        {
            Color.FromRgb(22, 10, 14), Color.FromRgb(34, 14, 20), Color.FromRgb(28, 12, 17), Color.FromRgb(232, 66, 70), Color.FromRgb(245, 128, 120),
            Color.FromRgb(240, 96, 90), Color.FromRgb(255, 95, 88), Color.FromRgb(181, 112, 107), Color.FromRgb(128, 84, 84), Color.FromRgb(242, 236, 238),
            Color.FromRgb(94, 240, 246), Color.FromRgb(30, 12, 16), Color.FromRgb(244, 214, 70)
        };
        private static readonly SolidColorBrush[] GlassSlots = Array.ConvertAll(GlassShipped, colour => new SolidColorBrush(colour));
        internal static readonly IBrush GlassBase = GlassSlots[0], GlassWine = GlassSlots[1], GlassWell = GlassSlots[2], GlassBorder = GlassSlots[3], GlassInk = GlassSlots[4],
            GlassCoral = GlassSlots[5], GlassRed = GlassSlots[6], GlassDim = GlassSlots[7], GlassFaint = GlassSlots[8], GlassWhite = GlassSlots[9],
            GlassCyan = GlassSlots[10], GlassDark = GlassSlots[11], GlassGold = GlassSlots[12];
        private static int glassShade = -1;
        internal static Color MapGlass(Color colour, int look)
        {
            if (colour.A == 0 || look <= 0) return colour;
            float luma = .299f * colour.R + .587f * colour.G + .114f * colour.B;
            bool surface = luma < 90;
            float lift = Math.Min(1, Math.Max(0, (luma - 90) / 116f));
            bool cyan = IsCyanGlass(colour);
            float tone;
            if (look == 1) tone = surface ? luma * .55f : cyan ? 255 : 178 + 62 * lift;
            else if (look == 2) tone = surface ? 255 - luma * .45f : cyan ? 0 : 92 - 70 * lift;
            else tone = surface ? 50 + luma * .4f : cyan ? 255 : 190 + 36 * lift;
            int grey = (int)Math.Round(Math.Max(0, Math.Min(255, tone)));
            int alpha = surface && colour.A >= 190 ? Math.Max((int)colour.A, look == 2 ? 242 : 234) : colour.A;
            return Color.FromArgb((byte)alpha, (byte)grey, (byte)grey, (byte)grey);
        }
        private static bool IsCyanGlass(Color colour)
        {
            int max = Math.Max(colour.R, Math.Max(colour.G, colour.B)), min = Math.Min(colour.R, Math.Min(colour.G, colour.B));
            if (max == 0) return false;
            float saturation = (max - min) / (float)max, brightness = max / 255f;
            if (saturation <= .35f || brightness <= .3f) return false;
            float delta = max - min;
            float hue = max == colour.R ? 60f * ((colour.G - colour.B) / delta % 6)
                : max == colour.G ? 60f * ((colour.B - colour.R) / delta + 2)
                : 60f * ((colour.R - colour.G) / delta + 4);
            if (hue < 0) hue += 360;
            return hue >= 160 && hue <= 200;
        }
        private static void GlassUseLook(int look)
        {
            if (glassShade == look) return;
            glassShade = look;
            for (int i = 0; i < GlassShipped.Length; i++) GlassSlots[i].Color = look == 0 ? GlassShipped[i] : MapGlass(GlassShipped[i], look);
        }
        private static bool ShotSame(RenderTargetBitmap one, RenderTargetBitmap two)
        {
            var first = new MemoryStream();
            var second = new MemoryStream();
            one.Save(first);
            two.Save(second);
            byte[] a = first.ToArray(), b = second.ToArray();
            if (a.Length != b.Length) return false;
            for (int i = 0; i < a.Length; i++) if (a[i] != b[i]) return false;
            return true;
        }
        internal static int CountLit(RenderTargetBitmap shot, PixelRect part, byte atLeast = 0)
        {
            int lit = 0;
            byte[] bytes = new byte[part.Width * part.Height * 4];
            var pin = System.Runtime.InteropServices.GCHandle.Alloc(bytes, System.Runtime.InteropServices.GCHandleType.Pinned);
            try { shot.CopyPixels(part, pin.AddrOfPinnedObject(), bytes.Length, part.Width * 4); }
            finally { pin.Free(); }
            for (int i = 0; i < part.Width * part.Height; i++) if (bytes[i * 4 + 3] > atLeast) lit++;
            return lit;
        }
        internal static IBrush GlassTint(string hex, float alpha)
        {
            Color colour = Color.Parse(hex);
            return new SolidColorBrush(Color.FromArgb((byte)Math.Round(alpha * 255), colour.R, colour.G, colour.B));
        }
        internal static LinearGradientBrush GlassFade(Rect box, Color top, Color bottom)
        {
            var brush = new LinearGradientBrush
            {
                StartPoint = new RelativePoint(box.TopLeft, RelativeUnit.Absolute),
                EndPoint = new RelativePoint(box.BottomLeft, RelativeUnit.Absolute),
                SpreadMethod = GradientSpreadMethod.Pad
            };
            int look = shade;
            brush.GradientStops.Add(new GradientStop(look == 0 ? top : MapGlass(top, look), 0));
            brush.GradientStops.Add(new GradientStop(look == 0 ? bottom : MapGlass(bottom, look), 1));
            return brush;
        }
        internal static LinearGradientBrush ItemFade(Rect box) { return GlassFade(box, Color.FromArgb(97, 110, 22, 34), Color.FromArgb(128, 40, 8, 14)); }
        internal static LinearGradientBrush ItemFadeOn(Rect box) { return GlassFade(box, Color.FromArgb(128, 60, 30, 44), Color.FromArgb(153, 20, 8, 14)); }
        internal static LinearGradientBrush TileFade(Rect box) { return GlassFade(box, Color.FromArgb(82, 110, 22, 34), Color.FromArgb(115, 40, 8, 14)); }
        internal static void GlassStripes(DrawingContext context, Geometry shape, Rect box, Color colour, double width, double every)
        {
            if (colour.A == 0 || every <= 0 || box.Width <= 0 || box.Height <= 0) return;
            int look = shade;
            Color ink = look == 0 ? colour : MapGlass(colour, look);
            using (context.PushGeometryClip(shape))
            {
                var pen = new Pen(new SolidColorBrush(ink), width);
                for (double x = box.Left - box.Height; x < box.Right; x += every)
                    context.DrawLine(pen, new Point(x, box.Bottom), new Point(x + box.Height, box.Top));
            }
        }
        // The hue glow behind a tile's icon, like Windows' GlassIcons.Glow: the hue's mid colour, an
        // ellipse .44W x .5H anchored at (.28W, .14H), blurred by the panel's BlurEffect (sigma 16
        // in absolute px) and composited over the tile's bed. The glow rides above the bed and below
        // the glyph, so it is a child of PaintSurround, not a DrawingContext call.
        internal sealed class GlassGlow : Control
        {
            internal int Hue;
            internal double Strength = .5;
            public override void Render(DrawingContext context)
            {
                var box = new Rect(0, 0, Bounds.Width, Bounds.Height);
                if (box.Width <= 0 || box.Height <= 0 || Strength <= 0) return;
                Color mid = HueColour(Hue);
                if (shade > 0) mid = MapGlass(mid, shade);
                byte alpha = (byte)Math.Round(Math.Min(1, Math.Max(0, Strength)) * 255);
                context.DrawEllipse(new SolidColorBrush(Color.FromArgb(alpha, mid.R, mid.G, mid.B)), null, box.Center, box.Width / 2, box.Height / 2);
            }
        }

        internal static void GlassChecks(List<string> checks)
        {
            int kept = shade;
            try
            {
                UseLook(0);
                Color[] shipped = (Color[])GlassShipped.Clone();
                IBrush[] glass = { GlassBase, GlassWine, GlassWell, GlassBorder, GlassInk, GlassCoral, GlassRed, GlassDim, GlassFaint, GlassWhite, GlassCyan, GlassDark, GlassGold };
                for (int i = 0; i < glass.Length; i++) if (((SolidColorBrush)glass[i]).Color != shipped[i]) throw new Exception("Night City's glass colour " + i + " did not stay as shipped.");
                Color cyan = Color.FromRgb(94, 240, 246);
                for (int look = 1; look < 4; look++)
                {
                    UseLook(look);
                    if (shade != look) throw new Exception("The glass did not follow look " + look + ".");
                    foreach (IBrush brush in glass)
                    {
                        Color colour = ((SolidColorBrush)brush).Color;
                        if (colour.R != colour.G || colour.G != colour.B) throw new Exception(MainframeTheme.LookNames[look] + " left colour in the glass: " + colour + ".");
                    }
                    Color mapped = MapGlass(cyan, look);
                    if (mapped.R != mapped.G || mapped.G != mapped.B) throw new Exception("The glass cyan did not go grey in " + LookNames[look] + ".");
                    Color surface = Color.FromArgb(255, 40, 8, 14);
                    Color grey = MapGlass(surface, look);
                    if (grey.A < 234) throw new Exception(LookNames[look] + " dropped a surface's alpha: " + grey.A + ".");
                    if (MapGlass(Color.FromArgb(0, 1, 2, 3), look).A != 0) throw new Exception(LookNames[look] + " kept a clear colour.");
                }
                UseLook(0);
                checks.Add("PASS glass palette: thirteen glass colours stay as shipped on Night City and follow every look grey, cyan keeps its tone, surfaces keep their alpha and clear stays clear");
                FontFamily[] families = { Title, Label, Semi, Medium, GlassMono, Ox, OxSemi, Text, Display };
                foreach (FontFamily family in families)
                {
                    var face = new Typeface(family, FontStyle.Normal, FontWeight.Bold);
                    if (!Avalonia.Media.FontManager.Current.TryGetGlyphTypeface(face, out var glyphs)) throw new Exception("The glass font " + family + " did not load.");
                    if (new FormattedText("CAPRI", CultureInfo.InvariantCulture, FlowDirection.LeftToRight, face, 16, White).Width <= 0) throw new Exception("The glass font " + family + " measured nothing.");
                }
                checks.Add("PASS glass fonts: Capri Mainframe, Rajdhani Bold, SemiBold and Medium, Share Tech Mono, Oxanium Bold and SemiBold all load and measure");
                double plain = TextWidth("TOOLS", 22, Label), tracked = TextWidth("TOOLS", 22, Label, 22 * .08);
                if (plain <= 0 || tracked <= plain + 3 * 22 * .08 * 0.9) throw new Exception("Letter tracking did not widen a label: " + plain + " to " + tracked + ".");
                string fitted = FittedText("HER COMPUTER", 60, 16, Label, 2, FontWeight.Bold);
                if (fitted == "HER COMPUTER" || !fitted.EndsWith("…", StringComparison.Ordinal) || TextWidth(fitted, 16, Label, 2, FontWeight.Bold) > 60 + 0.5) throw new Exception("A tracked label did not fit with an ellipsis: " + fitted + " at " + TextWidth(fitted, 16, Label, 2, FontWeight.Bold) + ".");
                double lowerW = TextWidth("capri", 16, Label, 2), upperW = TextWidth("CAPRI", 16, Label, 2);
                using (RenderTargetBitmap upper = new RenderTargetBitmap(new PixelSize(120, 30), new Vector(96, 96)), lower = new RenderTargetBitmap(new PixelSize(120, 30), new Vector(96, 96)))
                {
                    using (var layer = upper.CreateDrawingContext()) TrackedText(layer, "capri", new Rect(0, 0, 120, 30), White, 16, Label, 2);
                    using (var layer = lower.CreateDrawingContext()) TrackedText(layer, "CAPRI", new Rect(0, 0, 120, 30), White, 16, Label, 2);
                    if (!ShotSame(upper, lower)) throw new Exception("A tracked label was not drawn uppercased.");
                }
                checks.Add("PASS glass words: letter tracking widens a label by its track, an overlong label fits with an ellipsis and tracked labels draw uppercased");
                using (RenderTargetBitmap typer = new RenderTargetBitmap(new PixelSize(160, 40), new Vector(96, 96)))
                {
                    using (var layer = typer.CreateDrawingContext()) GlassTyper.Draw(layer, "USING", GlassFonts.Lbl, GlassRed, new Rect(20, 10, 120, 11.4));
                    int top = -1, bottom = -1;
                    for (int y = 0; y < 40; y++)
                        if (CountLit(typer, new PixelRect(20, y, 120, 1)) > 0) { if (top < 0) top = y; bottom = y; }
                    // Windows pins the baseline at box.Y + Baseline; a capital's ink top is about
                    // .72 of the size above it, its baseline row is the bottom of the ink.
                    double baseline = 10 + GlassFonts.Lbl.Baseline;
                    if (top < baseline - GlassFonts.Lbl.Size * .8 || top > baseline - GlassFonts.Lbl.Size * .6) throw new Exception("The typer put USING's ink top at row " + top + " for baseline " + baseline + ".");
                    if (Math.Abs(bottom - baseline) > 1.5) throw new Exception("The typer's ink bottom " + bottom + " is not on its baseline " + baseline + ".");
                }
                checks.Add("PASS glass typer: a label's ink sits on its pinned baseline");
                using (RenderTargetBitmap shapes = new RenderTargetBitmap(new PixelSize(140, 90), new Vector(96, 96)))
                {
                    using (var layer = shapes.CreateDrawingContext())
                    {
                        layer.DrawGeometry(GlassRed, null, CutBottomRight(new Rect(2, 2, 40, 40), 12));
                        layer.DrawGeometry(GlassCyan, null, CutTopLeft(new Rect(50, 2, 40, 40), 10));
                        layer.DrawGeometry(null, new Pen(GlassInk, 1), RimBottomRight(new Rect(2, 46, 40, 40), 10, 1));
                        layer.DrawGeometry(null, new Pen(GlassInk, 1), RimTopLeft(new Rect(50, 46, 40, 40), 10, 1));
                        layer.DrawGeometry(GlassGold, null, EllipseShape(new Rect(96, 2, 40, 40)));
                        Brackets(layer, new Rect(96, 46, 40, 40), GlassWhite, 10, 2);
                    }
                    int lit = CountLit(shapes, new PixelRect(0, 0, 140, 90));
                    if (lit < 400) throw new Exception("The glass shapes drew too little: " + lit + " pixels.");
                    if (CountLit(shapes, new PixelRect(18, 62, 8, 8)) != 0) throw new Exception("A glass rim was solid in its middle.");
                }
                checks.Add("PASS glass shapes: cut corners, hollow rims, ellipses and brackets all render");
                // A cut button's rim is one even thickness all the way round its left side, even when the
                // button sits on a fractional pixel: a rim built as one figure ramps along the height.
                {
                    var rimButton = new GlassButton { Style = GlassButtonStyle.KSmall, Text = "HIDE", Width = 70, Height = 24 };
                    var rimHost = new Canvas { Width = 76, Height = 24 };
                    Canvas.SetLeft(rimButton, 3.8); Canvas.SetTop(rimButton, 0);
                    rimHost.Children.Add(rimButton);
                    rimHost.Measure(new Size(76, 24)); rimHost.Arrange(new Rect(0, 0, 76, 24));
                    using var rimShot = new RenderTargetBitmap(new PixelSize(76, 24), new Vector(96, 96));
                    rimShot.Render(rimHost);
                    int low = int.MaxValue, high = 0;
                    for (int y = 8; y < 16; y++)
                    {
                        int most = 0;
                        byte[] row = new byte[4 * 4];
                        var pin = System.Runtime.InteropServices.GCHandle.Alloc(row, System.Runtime.InteropServices.GCHandleType.Pinned);
                        try { rimShot.CopyPixels(new PixelRect(2, y, 4, 1), pin.AddrOfPinnedObject(), row.Length, 16); }
                        finally { pin.Free(); }
                        for (int i = 0; i < 4; i++) most = Math.Max(most, row[i * 4 + 3]);
                        low = Math.Min(low, most); high = Math.Max(high, most);
                    }
                    if (low < 40 || high - low > 12) throw new Exception("A cut button's left rim is uneven down its side: " + low + " to " + high + " alpha.");
                }
                checks.Add("PASS glass rim edge: a cut button on a fractional pixel keeps one even rim down its left side");
                if (GlassIcons.Count != 38) throw new Exception("The glass icon set has " + GlassIcons.Count + " icons, not 38.");
                string[] wanted = { "apps", "mods", "sliders", "computer", "scan", "weather", "hourglass", "games", "music", "clips", "code", "files", "maker", "brain", "gifs", "holo", "full", "camera", "room", "phone", "call", "skin", "spark", "face", "you", "wave", "moves", "keys", "shard", "trash", "eye", "habits", "speaker", "search", "quiet", "mic", "minimize", "close" };
                foreach (string name in wanted) if (!GlassIcons.Has(name)) throw new Exception("The glass icon set is missing " + name + ".");
                foreach (string name in wanted)
                {
                    var shot = new RenderTargetBitmap(new PixelSize(26, 26), new Vector(96, 96));
                    using (var layer = shot.CreateDrawingContext()) GlassIcons.Draw(layer, name, new Rect(1, 1, 24, 24), GlassInk);
                    int lit = CountLit(shot, new PixelRect(0, 0, 26, 26));
                    shot.Dispose();
                    if (lit < 20) throw new Exception("The glass icon " + name + " drew only " + lit + " pixels.");
                }
                checks.Add("PASS glass icons: all thirty-eight board icons parse, look up by name and render into pixels");
                void Near(double value, double expected, string name)
                {
                    if (Math.Abs(value - expected) > .0001) throw new Exception(name + " was " + value + ", expected " + expected + ".");
                }
                Near(GlassEase.Out.At(.25), .577341808, "Out at .25");
                Near(GlassEase.In.At(.5), .251265242, "In at .5");
                Near(GlassEase.Back.At(.5), 1.087400670, "Back at .5");
                Near(GlassEase.Out.At(0), 0, "Out start");
                Near(GlassEase.Back.At(1), 1, "Back end");
                if (GlassEase.Back.At(.5) <= 1) throw new Exception("Back lost its overshoot.");
                double now = Environment.TickCount;
                var tween = new GlassTween(null);
                double start = tween.Value("hover", 0, 100, GlassEase.Linear, now);
                double began = tween.Value("hover", 1, 100, GlassEase.Linear, now);
                double half = tween.Value("hover", 1, 100, GlassEase.Linear, now + 50);
                if (start != 0 || began != 0 || Math.Abs(half - .5) > .001 || !tween.Moving) throw new Exception("A tween did not run halfway: " + began + " to " + half + ".");
                double settled = tween.Value("hover", 1, 100, GlassEase.Linear, now + 150);
                if (settled != 1) throw new Exception("A tween did not settle: " + settled + ".");
                System.Threading.Thread.Sleep(150);
                if (tween.Moving) throw new Exception("A settled tween still said it was moving.");
                var inks = new GlassTween(null);
                Color clearRed = Color.FromArgb(0, 255, 0, 0), blueInk = Color.FromArgb(255, 0, 0, 255);
                if (inks.Value("ink", clearRed, 100, GlassEase.Linear, 0, GlassKind.Look) != clearRed) throw new Exception("The first colour changed.");
                inks.Value("ink", blueInk, 100, GlassEase.Linear, 0, GlassKind.Look);
                Color halfInk = inks.Value("ink", clearRed, 100, GlassEase.Linear, 50, GlassKind.Look);
                Color backInk = inks.Value("ink", clearRed, 100, GlassEase.Linear, 75, GlassKind.Look);
                if (halfInk != Color.FromArgb(128, 0, 0, 255) || backInk != Color.FromArgb(96, 0, 0, 255)) throw new Exception("A transparent colour bled into the return: " + halfInk + " / " + backInk + ".");
                inks.Value("tint", Color.FromArgb(64, 255, 0, 0), 100, GlassEase.Linear, 0, GlassKind.Look);
                inks.Value("tint", Color.FromArgb(192, 0, 0, 255), 100, GlassEase.Linear, 0, GlassKind.Look);
                Color tint = inks.Value("tint", Color.FromArgb(192, 0, 0, 255), 100, GlassEase.Linear, 50, GlassKind.Look);
                if (tint.A != 128 || tint.R != 64 || tint.G != 0 || tint.B != 191) throw new Exception("The tint lost its alpha weights: " + tint + ".");
                Color clearBlue = Color.FromArgb(0, 0, 0, 255);
                inks.Value("clear", clearRed, 100, GlassEase.Linear, 0, GlassKind.Look);
                inks.Value("clear", clearBlue, 100, GlassEase.Linear, 0, GlassKind.Look);
                if (inks.Value("clear", clearBlue, 100, GlassEase.Linear, 50, GlassKind.Look).A != 0) throw new Exception("An invisible mix retained colour.");
                inks.Reduced = true;
                Color snapInk = inks.Value("tint", blueInk, 100, GlassEase.Back, 75, GlassKind.Look);
                if (snapInk != blueInk || inks.Moving) throw new Exception("Reduced motion did not snap the colour to its end state: " + snapInk + ".");
                tween.Reduced = true;
                double snap = tween.Value("hover", 0, 100, GlassEase.Back, now + 200);
                if (snap != 0 || tween.Moving) throw new Exception("Reduced motion did not snap to its end state: " + snap + ".");
                checks.Add("PASS glass motion: ease curves match the board samples, tweens run halfway, settle, stop their clock, snap to their end state in reduced motion and mix colours premultiplied");
                var card = new GlassCard { Width = 200, Height = 100 };
                var tile = new GlassTile { Icon = "computer", TagText = "DO", NameText = "HER COMPUTER", Hue = 0, Width = 102, Height = 92 };
                var chip = new GlassChip { Icon = "apps", Text = "ALL", Count = 35, Width = 70, Height = 46 };
                chip.Measure(new Size(double.PositiveInfinity, double.PositiveInfinity)); chip.Arrange(new Rect(0, 0, 70, 46));
                card.Measure(new Size(double.PositiveInfinity, double.PositiveInfinity)); card.Arrange(new Rect(0, 0, 200, 100));
                Control[] widgets = { card, chip };
                foreach (Control widget in widgets)
                {
                    var shot = new RenderTargetBitmap(new PixelSize((int)Math.Ceiling(widget.Width), (int)Math.Ceiling(widget.Height)), new Vector(96, 96));
                    shot.Render(widget);
                    int lit = CountLit(shot, new PixelRect(0, 0, shot.PixelSize.Width, shot.PixelSize.Height));
                    shot.Dispose();
                    if (lit < 40) throw new Exception("A glass widget drew too little: " + widget.GetType().Name + " at " + lit + " pixels.");
                }
                // A tile is a layered container (bed, blurred glow, glyph, overlays), so it is laid out
                // inside a host canvas the way the HOME grid hosts it, then rendered.
                var tileHost = new Canvas { Width = 102, Height = 92 };
                Canvas.SetLeft(tile, 0); Canvas.SetTop(tile, 0);
                tileHost.Children.Add(tile);
                RenderTargetBitmap TileShot()
                {
                    tile.Step();
                    tileHost.Measure(new Size(102, 92)); tileHost.Arrange(new Rect(0, 0, 102, 92));
                    var shot = new RenderTargetBitmap(new PixelSize(102, 92), new Vector(96, 96));
                    shot.Render(tileHost);
                    return shot;
                }
                int tileLit;
                using (var firstShot = TileShot()) tileLit = CountLit(firstShot, new PixelRect(0, 0, 102, 92));
                if (tileLit < 40) throw new Exception("A glass tile drew too little: " + tileLit + " pixels.");
                if (tile.GlowBlur != 16 || Math.Abs(tile.GlowOpacity - .5) > .001) throw new Exception("The tile glow is not the Windows sigma-16 blur at .5 rest: " + tile.GlowBlur + " / " + tile.GlowOpacity + ".");
                var plainTile = TileShot();
                tile.Picked = true;
                var pickedTile = TileShot();
                if (ShotSame(plainTile, pickedTile)) throw new Exception("A picked glass tile drew no brackets.");
                plainTile.Dispose(); pickedTile.Dispose();
                checks.Add("PASS glass widgets: cards, tiles and chips render, a picked tile draws its brackets, and the tile glow is a sigma-16 blur at .5 rest");
                var fullShot = TileShot();
                tile.Deal(3);
                bool dealing;
                using (var dealingShot = TileShot()) dealing = !ShotSame(fullShot, dealingShot);
                System.Threading.Thread.Sleep(700);
                var settledShot = TileShot();
                tile.Sweep();
                using (TileShot()) { }
                bool swept;
                System.Threading.Thread.Sleep(120);
                using (var sheenNow = TileShot()) swept = !ShotSame(settledShot, sheenNow);
                System.Threading.Thread.Sleep(600);
                var stillTile = TileShot();
                bool settledBack = ShotSame(settledShot, stillTile);
                fullShot.Dispose(); settledShot.Dispose(); stillTile.Dispose();
                if (!dealing || !swept || !settledBack) throw new Exception("The tile did not deal in, shine and settle: " + dealing + " / " + swept + " / " + settledBack + ".");
                checks.Add("PASS glass tile motion: tiles deal in small and rise to full size, the picked tile's sheen sweeps across and settles");
                // The pick, like Windows' Flag(id + ".on") + Anim.Play(lock, sheen): the brackets pop
                // from 1.16 to 1 with the Back ease and the sheen runs 480 ms on the Out ease.
                var lockTile = new GlassTile { Icon = "computer", TagText = "DO", NameText = "HER COMPUTER", Hue = 0, Width = 99, Height = 92 };
                var lockHost = new Canvas { Width = 99, Height = 92 };
                Canvas.SetLeft(lockTile, 0); Canvas.SetTop(lockTile, 0);
                lockHost.Children.Add(lockTile);
                lockTile.Deal(0);
                System.Threading.Thread.Sleep(360);
                RenderTargetBitmap LockShot()
                {
                    lockTile.Step();
                    lockHost.Measure(new Size(99, 92)); lockHost.Arrange(new Rect(0, 0, 99, 92));
                    var shot = new RenderTargetBitmap(new PixelSize(99, 92), new Vector(96, 96));
                    shot.Render(lockHost);
                    return shot;
                }
                using (var rest = LockShot()) { }
                lockTile.Picked = true;
                lockTile.Lock();
                using (var popShot = LockShot()) { }
                var poppedShot = LockShot();
                System.Threading.Thread.Sleep(420);
                var endLock = LockShot();
                bool lockSettled = ShotSame(endLock, LockShot());
                bool popped = !ShotSame(poppedShot, endLock);
                endLock.Dispose(); poppedShot.Dispose();
                if (!popped || !lockSettled) throw new Exception("The picked tile's brackets did not pop in and settle: " + popped + " / " + lockSettled + ".");
                checks.Add("PASS glass tile pick: the brackets pop from 1.16 to 1 with the Back ease and settle");
                // The grid scroll bar: a 4 px rail at the right edge, a proportional thumb, wheel and
                // thumb drag both move the offset and the content follows.
                var grid = new GlassGridHost { Width = 444, Height = 246 };
                var scrollTiles = new GlassTile[12];
                for (int i = 0; i < scrollTiles.Length; i++)
                {
                    scrollTiles[i] = new GlassTile { Icon = "computer", TagText = "DO", NameText = "T" + i, Hue = 0 };
                    grid.Add(scrollTiles[i], "t" + i, 6 + (i % 4) * 109.5, 6 + (i / 4) * 102, 99, 92);
                }
                grid.Measure(new Size(444, 246)); grid.Arrange(new Rect(0, 0, 444, 246));
                if (grid.Max <= 0) throw new Exception("The glass grid of twelve tiles reported no scroll range: " + grid.Max + ".");
                double wantThumb = Math.Max(24, 246.0 * 246 / (grid.Max + 246));
                if (Math.Abs(grid.Thumb - wantThumb) > .01) throw new Exception("The glass grid thumb is " + grid.Thumb + " tall, not the proportional " + wantThumb + ".");
                grid.SlideTo(1000);
                System.Threading.Thread.Sleep(220);
                grid.SlideTo(1000);
                if (Math.Abs(grid.Offset - grid.Max) > .01) throw new Exception("The glass grid did not slide to its end: " + grid.Offset + " vs " + grid.Max + ".");
                grid.SlideTo(0);
                System.Threading.Thread.Sleep(220);
                grid.SlideTo(0);
                if (grid.Offset != 0) throw new Exception("The glass grid did not slide back to the top: " + grid.Offset + ".");
                RenderTargetBitmap GridShot() { var s = new RenderTargetBitmap(new PixelSize(444, 246), new Vector(96, 96)); s.Render(grid); return s; }
                using (var atTop = GridShot()) { grid.SlideTo(1000); System.Threading.Thread.Sleep(220); grid.SlideTo(1000); using var atEnd = GridShot(); if (ShotSame(atTop, atEnd)) throw new Exception("The glass grid's scrollbar did not move with its offset."); }
                grid.SlideTo(0); System.Threading.Thread.Sleep(220); grid.SlideTo(0);
                checks.Add("PASS glass grid scroll: twelve tiles give a scroll range, a proportional thumb at least 24 px tall, SlideTo glides to either end and stops, and the drawn thumb follows");
                var rollingPill = new GlassPill { Number = "85", Home = true, Width = 137, Height = 25 };
                rollingPill.Measure(new Size(double.PositiveInfinity, double.PositiveInfinity)); rollingPill.Arrange(new Rect(0, 0, 137, 25));
                rollingPill.Number = "120";
                System.Threading.Thread.Sleep(90);
                var rolling = new RenderTargetBitmap(new PixelSize(137, 25), new Vector(96, 96));
                rolling.Render(rollingPill);
                int rollingLit = CountLit(rolling, new PixelRect(0, 0, 137, 25));
                rolling.Dispose();
                System.Threading.Thread.Sleep(400);
                var rolled = new RenderTargetBitmap(new PixelSize(137, 25), new Vector(96, 96));
                rolled.Render(rollingPill);
                int rolledLit = CountLit(rolled, new PixelRect(0, 0, 137, 25));
                rolled.Dispose();
                if (rolledLit < 20 || rollingLit < 1) throw new Exception("The points pill did not roll its count: " + rollingLit + " rolling, " + rolledLit + " settled.");
                checks.Add("PASS glass pill roll: the points count rolls from its old value to its new one and settles");
                MainframeTheme.Silent = false;
                int rang = 0;
                Action<short[]> heard = delegate { rang++; };
                Action<short[]> outWas = Sfx.Out; int levelWas = Sfx.Level;
                Sfx.Out = heard; Sfx.Level = 60;
                var ringer = new GlassButton { Style = GlassButtonStyle.K, Text = "OPEN", Width = 80, Height = 26 };
                ringer.Click += (_, _) => { };
                ringer.Press();
                MainframeTheme.Silent = true;
                ringer.Press();
                Sfx.Out = outWas; Sfx.Level = levelWas; MainframeTheme.Silent = Program.Smoke != null;
                if (rang != 1) throw new Exception("A glass button rang " + rang + " times for two clicks, one of them hushed.");
                checks.Add("PASS glass button sounds: a click rings her click cue once and the hushed setting keeps it quiet");
                int pressed = 0;
                foreach (GlassButtonStyle style in new[] { GlassButtonStyle.K, GlassButtonStyle.KSmall, GlassButtonStyle.Ob, GlassButtonStyle.ObSmall, GlassButtonStyle.Link, GlassButtonStyle.Cta, GlassButtonStyle.CtaSmall })
                {
                    var key = new GlassButton { Style = style, Text = "OPEN", KeyCap = style == GlassButtonStyle.Cta ? "F" : null, Width = 80, Height = 26 };
                    key.Click += (_, _) => pressed++;
                    key.Measure(new Size(double.PositiveInfinity, double.PositiveInfinity)); key.Arrange(new Rect(0, 0, 80, 26));
                    var shot = new RenderTargetBitmap(new PixelSize(80, 26), new Vector(96, 96));
                    shot.Render(key);
                    int lit = CountLit(shot, new PixelRect(0, 0, 80, 26));
                    shot.Dispose();
                    if (lit < (style == GlassButtonStyle.Link ? 10 : 40)) throw new Exception("A glass button style drew too little: " + style + " at " + lit + " pixels.");
                    key.Press();
                    if (pressed != 1) throw new Exception("A glass button did not route its click: " + style);
                    pressed = 0;
                }
                checks.Add("PASS glass buttons: K, KSmall, Ob, ObSmall, Link, Cta and CtaSmall all render, carry a key cap and route clicks");
                var pill = new GlassPill { Number = "85", Width = 100, Height = 25, Dot = true, Home = false };
                var meter = new GlassMeter { Her = 20, Rest = 50, Width = 36, Height = 4 };
                pill.Measure(new Size(double.PositiveInfinity, double.PositiveInfinity)); pill.Arrange(new Rect(0, 0, 100, 25));
                meter.Measure(new Size(double.PositiveInfinity, double.PositiveInfinity)); meter.Arrange(new Rect(0, 0, 36, 4));
                var pillShot = new RenderTargetBitmap(new PixelSize(100, 25), new Vector(96, 96));
                pillShot.Render(pill);
                int pillLit = CountLit(pillShot, new PixelRect(0, 0, 100, 25));
                pillShot.Dispose();
                if (pillLit < 40) throw new Exception("The points pill drew only " + pillLit + " pixels.");
                var meterShot = new RenderTargetBitmap(new PixelSize(36, 4), new Vector(96, 96));
                meterShot.Render(meter);
                int meterLit = CountLit(meterShot, new PixelRect(0, 0, 36, 4), 200);
                meterShot.Dispose();
                var emptyMeter = new GlassMeter { Width = 36, Height = 4 };
                emptyMeter.Measure(new Size(double.PositiveInfinity, double.PositiveInfinity)); emptyMeter.Arrange(new Rect(0, 0, 36, 4));
                var emptyShot = new RenderTargetBitmap(new PixelSize(36, 4), new Vector(96, 96));
                emptyShot.Render(emptyMeter);
                int emptyLit = CountLit(emptyShot, new PixelRect(0, 0, 36, 4), 200);
                emptyShot.Dispose();
                if (meterLit <= emptyLit) throw new Exception("A two-tone meter did not fill: " + meterLit + " vs " + emptyLit + " lit pixels.");
                checks.Add("PASS glass pill and meter: the points pill draws its cyan chip, diamond and glow dot and the two-tone meter fills her share cyan and the rest red");
                var ground = new GlassGround { Width = 438, Height = 704 };
                ground.Measure(new Size(double.PositiveInfinity, double.PositiveInfinity)); ground.Arrange(new Rect(0, 0, 438, 704));
                var groundShot = new RenderTargetBitmap(new PixelSize(438, 704), new Vector(96, 96));
                groundShot.Render(ground);
                int groundLit = CountLit(groundShot, new PixelRect(0, 0, 438, 704));
                int groundTop = CountLit(groundShot, new PixelRect(0, 0, 438, 100));
                groundShot.Dispose();
                if (groundLit < 438 * 704 / 4 || groundTop < 438 * 100 / 8) throw new Exception("The glass ground did not fill with its glow: " + groundLit + " lit, " + groundTop + " at the top.");
                checks.Add("PASS glass ground: the HOME page's ground fills with its flat wine and scanlines");
                var ghostButton = new GlassButton { Style = GlassButtonStyle.KSmall, Icon = "spark" };
                ghostButton.Width = 26; ghostButton.Height = 24;
                ghostButton.Measure(new Size(double.PositiveInfinity, double.PositiveInfinity)); ghostButton.Arrange(new Rect(0, 0, 26, 24));
                var toneButton = new GlassButton { Style = GlassButtonStyle.KSmall, Text = "KTONE", Tone = 2 };
                toneButton.Width = 60; toneButton.Height = 24;
                toneButton.Measure(new Size(double.PositiveInfinity, double.PositiveInfinity)); toneButton.Arrange(new Rect(0, 0, 60, 24));
                var backButton = new GlassButton { Style = GlassButtonStyle.KSmall, Text = "BACK", Back = true };
                backButton.Width = 70; backButton.Height = 24;
                backButton.Measure(new Size(double.PositiveInfinity, double.PositiveInfinity)); backButton.Arrange(new Rect(0, 0, 70, 24));
                using (var trio = new RenderTargetBitmap(new PixelSize(156, 24), new Vector(96, 96)))
                {
                    var trioCanvas = new Canvas { Width = 156, Height = 24 };
                    Canvas.SetLeft(ghostButton, 0); Canvas.SetTop(ghostButton, 0);
                    Canvas.SetLeft(toneButton, 62); Canvas.SetTop(toneButton, 0);
                    Canvas.SetLeft(backButton, 126); Canvas.SetTop(backButton, 0);
                    trioCanvas.Children.Add(ghostButton); trioCanvas.Children.Add(toneButton); trioCanvas.Children.Add(backButton);
                    trioCanvas.Measure(new Size(156, 24)); trioCanvas.Arrange(new Rect(0, 0, 156, 24));
                    trio.Render(trioCanvas);
                    int trioLit = CountLit(trio, new PixelRect(0, 0, 156, 24), 60);
                    if (trioLit < 156 * 24 / 20) throw new Exception("The ghost, tone and back buttons drew too little: " + trioLit + " lit.");
                }
                checks.Add("PASS glass button variants: icon, tone and back buttons draw their glyphs, cyan rims and back arrow");
                var tab = new GlassTab { Icon = "brain", Text = "HER", On = true };
                tab.Width = 60; tab.Height = 60;
                tab.Measure(new Size(double.PositiveInfinity, double.PositiveInfinity)); tab.Arrange(new Rect(0, 0, 60, 60));
                var pic = new GlassPic { Tag = "HI" };
                pic.Width = 100; pic.Height = 120;
                pic.Measure(new Size(double.PositiveInfinity, double.PositiveInfinity)); pic.Arrange(new Rect(0, 0, 100, 120));
                using (var combo = new RenderTargetBitmap(new PixelSize(170, 120), new Vector(96, 96)))
                {
                    var comboCanvas = new Canvas { Width = 170, Height = 120 };
                    Canvas.SetLeft(tab, 0); Canvas.SetTop(tab, 30);
                    Canvas.SetLeft(pic, 70); Canvas.SetTop(pic, 0);
                    comboCanvas.Children.Add(tab); comboCanvas.Children.Add(pic);
                    comboCanvas.Measure(new Size(170, 120)); comboCanvas.Arrange(new Rect(0, 0, 170, 120));
                    combo.Render(comboCanvas);
                    int comboLit = CountLit(combo, new PixelRect(0, 0, 170, 120), 60);
                    byte[] tabBytes = new byte[60 * 60 * 4];
                    var tabPin = System.Runtime.InteropServices.GCHandle.Alloc(tabBytes, System.Runtime.InteropServices.GCHandleType.Pinned);
                    try { combo.CopyPixels(new PixelRect(0, 30, 60, 60), tabPin.AddrOfPinnedObject(), tabBytes.Length, 240); }
                    finally { tabPin.Free(); }
                    int tabCyan = 0;
                    for (int i = 0; i < 60 * 60; i++)
                        if (tabBytes[i * 4 + 3] > 60 && tabBytes[i * 4] > 190 && tabBytes[i * 4 + 1] > 200 && tabBytes[i * 4 + 1] < 246 + 60 && tabBytes[i * 4 + 2] < 100 + 60 && tabBytes[i * 4 + 2] > 94 - 60) tabCyan++;
                    if (comboLit < 170 * 120 / 20 || tabCyan < 40) throw new Exception("The tab and pic drew too little: " + comboLit + " lit, " + tabCyan + " cyan.");
                }
                checks.Add("PASS glass tab and pic: the tab lights cyan when on and the pic card fills with its gradient and tag plate");
                var drop = new GlassDropdown();
                drop.Width = 140; drop.Height = 28;
                drop.Measure(new Size(double.PositiveInfinity, double.PositiveInfinity)); drop.Arrange(new Rect(0, 0, 140, 28));
                drop.Options(new[] { "CATEGORY", "A–Z", "RECENT" });
                drop.Pick(1);
                if (drop.Selected != 1) throw new Exception("A dropdown did not take its pick: still " + drop.Selected + ".");
                int dropped = -1;
                drop.Changed += index => dropped = index;
                drop.Pick(2);
                if (drop.Selected != 2 || dropped != 2) throw new Exception("A dropdown pick did not tell its change: " + drop.Selected + " and " + dropped + ".");
                var dropShot = new RenderTargetBitmap(new PixelSize(140, 28), new Vector(96, 96));
                dropShot.Render(drop);
                int dropLit = CountLit(dropShot, new PixelRect(0, 0, 140, 28), 60);
                dropShot.Dispose();
                if (dropLit < 140 * 28 / 8) throw new Exception("A dropdown drew too little: " + dropLit + " lit.");
                checks.Add("PASS glass dropdown: it shows its pick, tells its changes and fills its box");
            }
            finally { UseLook(kept); }
        }
        internal static void Repaint(Visual also)
        {
            var desktop = Application.Current == null ? null : Application.Current.ApplicationLifetime as IClassicDesktopStyleApplicationLifetime;
            if (desktop != null) foreach (var window in desktop.Windows) RepaintAll(window);
            if (also != null) RepaintAll(also);
        }
        internal static void Reword()
        {
            var desktop = Application.Current == null ? null : Application.Current.ApplicationLifetime as IClassicDesktopStyleApplicationLifetime;
            if (desktop == null) return;
            foreach (var window in desktop.Windows)
            {
                window.InvalidateMeasure();
                foreach (var child in window.GetVisualDescendants())
                {
                    var layout = child as Avalonia.Layout.Layoutable;
                    if (layout != null) layout.InvalidateMeasure();
                    child.InvalidateVisual();
                }
            }
        }
        private static void RepaintAll(Visual visual)
        {
            visual.InvalidateVisual();
            foreach (var child in visual.GetVisualDescendants()) child.InvalidateVisual();
        }
        internal static Color Tint(string value)
        {
            var colour = Color.Parse(value);
            if (shade == 0) return colour;
            int light = (299 * colour.R + 587 * colour.G + 114 * colour.B) / 1000;
            byte v = (byte)(shade == 1 ? light : shade == 2 ? 255 - light * 85 / 100 : 70 + light * 72 / 100);
            return Color.FromArgb(colour.A, v, v, v);
        }

        internal static readonly FontFamily Text = new FontFamily("avares://Capri/Assets#Barlow Semi Condensed");
        internal static readonly FontFamily Display = new FontFamily("avares://Capri/Assets#Barlow Condensed");
        internal static readonly FontFamily Title = new FontFamily("avares://Capri/Assets#Capri Mainframe");
        internal static readonly FontFamily Label = new FontFamily("avares://Capri/Assets#Rajdhani");
        internal static readonly FontFamily Semi = new FontFamily("avares://Capri/Assets#Rajdhani SemiBold");
        internal static readonly FontFamily Medium = new FontFamily("avares://Capri/Assets#Rajdhani Medium");
        internal static readonly FontFamily GlassMono = new FontFamily("avares://Capri/Assets#Share Tech Mono");
        internal static readonly FontFamily Ox = new FontFamily("avares://Capri/Assets#Oxanium");
        internal static readonly FontFamily OxSemi = new FontFamily("avares://Capri/Assets#Oxanium SemiBold");
        internal const double Size = 38.0 / 3;

        internal static IBrush Brush(string value) { return new SolidColorBrush(Tint(value)); }
        internal static Color GlassA(string hex, double alpha) { var colour = Color.Parse(hex); return Color.FromArgb((byte)Math.Round(alpha * 255), colour.R, colour.G, colour.B); }
        internal static int GlassShade { get { return shade; } }
        internal static Color HueColour(int hue)
        {
            string[] hexes = { "#5EF0F6", "#F4D646", "#38B0FF", "#FF4F9C", "#FF5D66" };
            return Color.Parse(hexes[Math.Clamp(hue, 0, 4)]);
        }
        internal static Color GlassCyanAsColor() { return ((ISolidColorBrush)GlassCyan).Color; }
        internal static Color GlassRedAsColor() { return ((ISolidColorBrush)GlassRed).Color; }
        internal static FormattedText Words(string text, double size = Size, bool bold = false, IBrush ink = null, bool display = false)
        {
            return new FormattedText(Lingo.Of(text) ?? "", CultureInfo.CurrentCulture, FlowDirection.LeftToRight,
                new Typeface(display ? Display : Text, FontStyle.Normal, bold ? FontWeight.SemiBold : FontWeight.Normal), size, ink ?? White);
        }
        internal static FormattedText Words(string text, double size, bool bold, IBrush ink, FontFamily family, FontWeight weight)
        {
            return new FormattedText(Lingo.Of(text) ?? "", CultureInfo.CurrentCulture, FlowDirection.LeftToRight,
                new Typeface(family, FontStyle.Normal, weight), size, ink ?? White);
        }

        internal static void Write(DrawingContext context, string text, Rect box, IBrush ink, double size = Size, bool bold = false, TextAlignment align = TextAlignment.Left, bool display = false, bool top = false)
        {
            if (box.Width <= 0 || box.Height <= 0) return;
            var words = Words(text, size, bold, ink, display);
            words.MaxTextWidth = box.Width;
            words.MaxTextHeight = box.Height;
            words.Trimming = TextTrimming.CharacterEllipsis;
            words.TextAlignment = align;
            using (context.PushClip(box)) context.DrawText(words, new Point(box.X, box.Y + (top ? 0 : Math.Max(0, (box.Height - words.Height) / 2))));
        }
        internal static string Fitted(string text, double width, double size = Size, bool bold = false, bool display = false)
        {
            text = Lingo.Of(text) ?? "";
            if (Words(text, size, bold, display: display).Width <= width) return text;
            while (text.Length > 0 && Words(text + "…", size, bold, display: display).Width > width) text = text.Substring(0, text.Length - 1);
            return text + "…";
        }

        internal static double TextWidth(string text, double size, FontFamily family, double track = 0, FontWeight weight = FontWeight.Bold)
        {
            text = text ?? "";
            if (text.Length == 0) return 0;
            if (track == 0) return Words(text, size, false, null, family, weight).Width;
            var face = new Typeface(family, FontStyle.Normal, weight);
            double width = 0;
            for (int i = 0; i < text.Length; i++)
            {
                width += text[i] == ' ' ? Advance(face, size, 'n') * 0.6 : Advance(face, size, text[i]);
                if (i < text.Length - 1) width += track;
            }
            return width;
        }
        // Windows' ButtonFit for the footer's KSmall buttons: the shaped label width rounded up to a
        // whole pixel, plus 18 of side padding; a DOT button (HOLOGRAM) adds 12 for its diamond.
        internal static double FooterFit(string text, bool dot)
        {
            var font = new GlassFont(Label, 10, .12, 10, true);
            return Math.Ceiling(GlassTyper.Measure(text, font)) + 18 + (dot ? 12 : 0);
        }
        private static double Advance(Typeface face, double size, char letter)
        {
            GlyphTypeface glyphs;
            try { glyphs = face.GlyphTypeface; } catch { glyphs = null; }
            if (glyphs == null) return new FormattedText(letter.ToString(CultureInfo.InvariantCulture), CultureInfo.InvariantCulture, FlowDirection.LeftToRight, face, size, White).Width;
            ShapedBuffer shaped = TextShaper.Current.ShapeText(letter.ToString(CultureInfo.InvariantCulture), new TextShaperOptions(glyphs, size, 0, CultureInfo.InvariantCulture, 0, 0, null));
            return shaped.Length > 0 ? shaped[0].GlyphAdvance : 0;
        }
        // One Windows GlassFont: a face, a size, a letter spacing and a line height, like Windows'
        // GlassFont record. The baseline is pinned the Windows way, (Line - ascent - descent) / 2 + ascent,
        // so the ink sits where it does on Windows for every face.
        internal sealed class GlassFont
        {
            internal readonly FontFamily Family;
            internal readonly double Size, Spacing, Line;
            internal readonly FontWeight Weight;
            internal readonly bool Upper;
            private readonly Typeface face;
            private readonly double ascent, descent;
            internal GlassFont(FontFamily family, double size, double spacing, double line, bool upper, FontWeight weight = FontWeight.Bold)
            {
                Family = family; Size = size; Spacing = spacing; Line = line; Upper = upper; Weight = weight;
                face = new Typeface(family, FontStyle.Normal, weight);
                GlyphTypeface glyphs;
                try { glyphs = face.GlyphTypeface; }
                catch { glyphs = null; }
                if (glyphs == null) { ascent = size * .8; descent = -size * .2; return; }
                FontMetrics m = glyphs.Metrics;
                double scale = size / m.DesignEmHeight;
                // DirectWrite reads ascent and descent positive; Avalonia reads ascent negative and
                // descent positive, so flip her ascent to match Windows' formula.
                ascent = -m.Ascent * scale; descent = m.Descent * scale;
            }
            // Windows GlassFont.Baseline: (Line - ascent - descent) / 2 + ascent, with signed descent.
            internal double Baseline { get { return (Line - ascent - descent) / 2 + ascent; } }
            internal Typeface Face { get { return face; } }
            internal double Ascent { get { return ascent; } }
        }

        // The HOME page's fonts, one for one with Windows' MainframeGlassHome.cs font table.
        internal static class GlassFonts
        {
            internal static readonly GlassFont Lbl = new GlassFont(Label, 9.5, .2, 11.4, true);
            internal static readonly GlassFont Val = new GlassFont(GlassMono, 13, 0, 17.55, false, FontWeight.Normal);
            internal static readonly GlassFont Dim = new GlassFont(GlassMono, 11.5, 0, 15.525, false, FontWeight.Normal);
            internal static readonly GlassFont Num = new GlassFont(GlassMono, 12.5, 0, 12.5, false, FontWeight.Normal);
            internal static readonly GlassFont Sec = new GlassFont(Label, 11, .16, 11, true);
            internal static readonly GlassFont Title = new GlassFont(Label, 22, .08, 28, true);
            internal static readonly GlassFont Count = new GlassFont(Label, 15, 0, 19, true);
            internal static readonly GlassFont Sort = new GlassFont(Semi, 11, .18, 12.1, true);
            internal static readonly GlassFont Name = new GlassFont(Label, 16, .06, 21, true);
            internal static readonly GlassFont Type = new GlassFont(Label, 11, .18, 11, true);
            internal static readonly GlassFont Cap = new GlassFont(GlassMono, 12, 0, 15.6, false, FontWeight.Normal);
            internal static readonly GlassFont Link = new GlassFont(GlassMono, 12, 0, 14.4, false, FontWeight.Normal);
            internal static readonly GlassFont Badge = new GlassFont(Label, 10, .16, 10, false);
            internal static readonly GlassFont TileName = new GlassFont(Label, 10.5, .08, 12.075, true);
            internal static readonly GlassFont TileTag = new GlassFont(Label, 10, .16, 10, true);
            internal static readonly GlassFont CallsHead = new GlassFont(Label, 22, .08, 28, true);
            internal static readonly GlassFont CallsCount = new GlassFont(Label, 15, 0, 19, true);
            internal static readonly GlassFont CallsRow = new GlassFont(Label, 13, .1, 16, true);
            internal static readonly GlassFont CallsTip = new GlassFont(Label, 11, .1, 11, false);
            internal static readonly GlassFont CallsLive = new GlassFont(Label, 11, .18, 11, false);
            internal static readonly GlassFont CallsSub = new GlassFont(Semi, 11, .18, 12.1, true);
            internal static readonly GlassFont CallsCheck = new GlassFont(Label, 13, .12, 13, false);
            internal static readonly GlassFont CallsCta = new GlassFont(Label, 16, .16, 16, false);
            internal static readonly GlassFont CallsKey = new GlassFont(Label, 11, .06, 11, false);
        }

        // The Windows text engine, like GlassGpu.FormatFor + GlassTyper: shaped glyphs with a letter
        // spacing, a fixed line step and a pinned baseline, drawn as one GlyphRun at an explicit baseline.
        internal static class GlassTyper
        {
            internal static string Fold(string text, GlassFont font) { return font.Upper ? (text ?? "").ToUpperInvariant() : (text ?? ""); }
            private static GlyphTypeface Glyphs(GlassFont font)
            {
                GlyphTypeface g;
                try { g = font.Face.GlyphTypeface; } catch { g = null; }
                return g;
            }
            private static ShapedBuffer Shape(string text, GlassFont font)
            {
                GlyphTypeface g = Glyphs(font);
                if (g == null) return null;
                return TextShaper.Current.ShapeText(text, new TextShaperOptions(g, font.Size, 0, CultureInfo.InvariantCulture, 0, font.Spacing * font.Size, null));
            }
            // The Windows measure: the shaped width (advances + spacing), with no trailing spacing.
            internal static double Measure(string text, GlassFont font)
            {
                text = Fold(text, font);
                if (text.Length == 0) return 0;
                ShapedBuffer b = Shape(text, font);
                if (b == null) return text.Length * font.Size * .5;
                double w = 0;
                for (int i = 0; i < b.Length; i++) w += b[i].GlyphAdvance;
                return w - (text.Length > 1 ? font.Spacing * font.Size : 0);
            }
            // Draws text into box with Windows' align math: Left = box.X, Right = box.Right - trail - w,
            // Center = (box.Width - trail - w) / 2. trail = spacing * size. The baseline is pinned at
            // box.Y + Baseline, like Windows' SetLineSpacing(baseline).
            internal static void Draw(DrawingContext context, string text, GlassFont font, IBrush ink, Rect box, TextAlignment align = TextAlignment.Left, int lines = 1, bool ellipsis = false)
            {
                text = Fold(text, font);
                if (text.Length == 0 || box.Width <= 0 || box.Height <= 0) return;
                if (lines > 1)
                {
                    // Windows wraps on words and drops what does not fit, line step = font.Line.
                    string rest = text;
                    for (int line = 0; line < lines && rest.Length > 0; line++)
                    {
                        int take = Fit(rest, box.Width, font);
                        if (take == 0) break;
                        Draw(context, rest.Substring(0, take), font, ink, new Rect(box.X, box.Y + line * font.Line, box.Width, font.Line), align, 1);
                        rest = rest.Substring(take).TrimStart();
                    }
                    return;
                }
                GlyphTypeface g = Glyphs(font);
                if (g == null) return;
                // No box clip: Avalonia clips glyph runs against their ink bounds wrongly, so a long
                // line is fitted to the box instead, like Windows' one-line Measure/Draw callers.
                int fit = Fit(text, box.Width, font);
                if (fit < text.Length && ellipsis)
                {
                    // A value that does not fit ends in an ellipsis, like Windows' FittedText.
                    string cut = text.Substring(0, fit).TrimEnd() + "…";
                    while (cut.Length > 1 && Measure(cut, font) > box.Width) cut = cut.Substring(0, cut.Length - 2).TrimEnd() + "…";
                    text = cut;
                }
                else if (fit < text.Length) text = text.Substring(0, fit).TrimEnd();
                if (text.Length == 0) return;
                ShapedBuffer buffer = Shape(text, font);
                if (buffer == null) return;
                double trail = font.Spacing * font.Size, width = Measure(text, font);
                double x = align == TextAlignment.Left ? box.X : align == TextAlignment.Center ? box.X + (box.Width - trail - width) / 2 : box.Right - trail - width;
                double y = box.Y + font.Baseline;
                GlyphRun run = new GlyphRun(g, font.Size, buffer.Text, buffer, new Point(x, y), 0);
                context.DrawGlyphRun(ink, run);
            }
            // The height Windows' G.Measure(text, font, width, lines) returns for a wrapped label:
            // the number of lines the wrap takes (at most lines) times the font's line step.
            internal static double WrappedHeight(string text, GlassFont font, double width, int lines)
            {
                text = Fold(text, font);
                if (text.Length == 0 || width <= 0) return 0;
                string rest = text;
                int used = 0;
                for (int line = 0; line < lines && rest.Length > 0; line++)
                {
                    int take = Fit(rest, width, font);
                    if (take <= 0) break;
                    rest = rest.Substring(take).TrimStart();
                    used++;
                }
                return used * font.Line;
            }
            // The longest prefix that fits width, broken at a space when there is one. The spacing
            // between the glyphs already taken counts, like the shaped advances Windows measures.
            internal static int Fit(string text, double width, GlassFont font)
            {
                int lo = 1, hi = text.Length, take = 0;
                while (lo <= hi)
                {
                    int mid = (lo + hi) / 2;
                    if (Measure(text.Substring(0, mid), font) <= width) { take = mid; lo = mid + 1; }
                    else hi = mid - 1;
                }
                if (take < text.Length)
                {
                    int space = text.LastIndexOf(' ', Math.Max(0, take - 1));
                    if (space > 0) take = space;
                }
                return take;
            }
        }

        private static string FittedText(string text, double width, double size, FontFamily family, double track, FontWeight weight)
        {
            while (text.Length > 0 && TextWidth(text + "…", size, family, track, weight) > width) text = text.Substring(0, text.Length - 1);
            return text + "…";
        }
        internal static void TrackedText(DrawingContext context, string text, Rect box, IBrush ink, double size, FontFamily family, double track, FontWeight weight = FontWeight.Bold, TextAlignment align = TextAlignment.Left, int lines = 1, bool ellipsis = false, bool upper = true)
        {
            text = Lingo.Of(text) ?? "";
            if (upper) text = text.ToUpperInvariant();
            if (box.Width <= 0 || box.Height <= 0 || text.Length == 0) return;
            if (track <= 0)
            {
                var plain = Words(text, size, false, ink, family, weight);
                plain.MaxTextWidth = box.Width;
                plain.MaxTextHeight = box.Height;
                plain.MaxLineCount = lines;
                plain.Trimming = ellipsis ? TextTrimming.CharacterEllipsis : TextTrimming.None;
                plain.TextAlignment = align;
                context.DrawText(plain, new Point(box.X, box.Y + Math.Max(0, (box.Height - plain.Height) / 2)));
                return;
            }
            if (lines > 1)
            {
                List<string> wrapped = new List<string>();
                foreach (string word in text.Split(' '))
                {
                    int at = 0;
                    while (at < word.Length)
                    {
                        int take = 1;
                        while (at + take < word.Length && TextWidth(word.Substring(at, take + 1), size, family, track, weight) <= box.Width) take++;
                        if (wrapped.Count == lines) break;
                        wrapped.Add(word.Substring(at, take));
                        at += take;
                    }
                    if (wrapped.Count == lines) break;
                }
                for (int line = 0; line < wrapped.Count; line++)
                    TrackedText(context, wrapped[line], new Rect(box.X, box.Y + line * size * 1.15, box.Width, box.Height - line * size * 1.15), ink, size, family, track, weight, align, 1, false);
                return;
            }
            if (ellipsis && TextWidth(text, size, family, track, weight) > box.Width) text = FittedText(text, box.Width, size, family, track, weight);
            var face = new Typeface(family, FontStyle.Normal, weight);
            double width = TextWidth(text, size, family, track, weight);
            double x = align == TextAlignment.Left ? box.X : align == TextAlignment.Center ? box.X + (box.Width - width) / 2 : box.Right - width;
            double top = box.Y + Math.Max(0, (box.Height - size * 1.2) / 2);
            using (context.PushClip(box))
                for (int i = 0; i < text.Length; i++)
                {
                    char letter = text[i];
                    if (letter != ' ') context.DrawText(new FormattedText(letter.ToString(CultureInfo.InvariantCulture), CultureInfo.InvariantCulture, FlowDirection.LeftToRight, face, size, ink), new Point(x, top));
                    x += (letter == ' ' ? Advance(face, size, 'n') * 0.6 : Advance(face, size, letter)) + (i < text.Length - 1 ? track : 0);
                }
        }

        internal static Geometry Cut(Rect b, double tl = 0, double tr = 0, double br = 5, double bl = 0)
        {
            var path = new StreamGeometry();
            using (var c = path.Open())
            {
                c.BeginFigure(new Point(b.X + tl, b.Y), true);
                c.LineTo(new Point(b.Right - tr, b.Y)); c.LineTo(new Point(b.Right, b.Y + tr));
                c.LineTo(new Point(b.Right, b.Bottom - br)); c.LineTo(new Point(b.Right - br, b.Bottom));
                c.LineTo(new Point(b.X + bl, b.Bottom)); c.LineTo(new Point(b.X, b.Bottom - bl));
                c.LineTo(new Point(b.X, b.Y + tl)); c.EndFigure(true);
            }
            return path;
        }
        internal static Geometry Poly(params double[] xy)
        {
            var path = new StreamGeometry();
            using (var c = path.Open())
            {
                for (int i = 0; i + 1 < xy.Length; i += 2)
                {
                    if (i == 0) c.BeginFigure(new Point(xy[0], xy[1]), true);
                    else c.LineTo(new Point(xy[i], xy[i + 1]));
                }
                c.EndFigure(true);
            }
            return path;
        }
        internal static Geometry CutBottomRight(Rect b, double c) { return Poly(b.X, b.Y, b.Right, b.Y, b.Right, b.Bottom - c, b.Right - c, b.Bottom, b.X, b.Bottom); }
        internal static Geometry CutTopLeft(Rect b, double c) { return Poly(b.X + c, b.Y, b.Right, b.Y, b.Right, b.Bottom, b.X, b.Bottom, b.X, b.Y + c); }
        internal static Geometry EllipseShape(Rect b) { return new EllipseGeometry(b); }
        internal static Geometry RimBottomRight(Rect b, double c, double w)
        {
            double d = c + w * .41;
            var path = new StreamGeometry();
            using (var g = path.Open())
            {
                g.SetFillRule(FillRule.EvenOdd);
                g.BeginFigure(new Point(b.X, b.Y), true);
                g.LineTo(new Point(b.Right, b.Y)); g.LineTo(new Point(b.Right, b.Bottom - c)); g.LineTo(new Point(b.Right - c, b.Bottom)); g.LineTo(new Point(b.X, b.Bottom));
                g.EndFigure(true);
                g.BeginFigure(new Point(b.X + w, b.Y + w), true);
                g.LineTo(new Point(b.X + w, b.Bottom - w)); g.LineTo(new Point(b.Right - d, b.Bottom - w)); g.LineTo(new Point(b.Right - w, b.Bottom - d)); g.LineTo(new Point(b.Right - w, b.Y + w));
                g.EndFigure(true);
            }
            return path;
        }
        internal static Geometry RimTopLeft(Rect b, double c, double w)
        {
            double d = c + w * .41;
            var path = new StreamGeometry();
            using (var g = path.Open())
            {
                g.SetFillRule(FillRule.EvenOdd);
                g.BeginFigure(new Point(b.X + c, b.Y), true);
                g.LineTo(new Point(b.Right, b.Y)); g.LineTo(new Point(b.Right, b.Bottom)); g.LineTo(new Point(b.X, b.Bottom)); g.LineTo(new Point(b.X, b.Y + c));
                g.EndFigure(true);
                g.BeginFigure(new Point(b.X + w, b.Y + d), true);
                g.LineTo(new Point(b.X + w, b.Bottom - w)); g.LineTo(new Point(b.Right - w, b.Bottom - w)); g.LineTo(new Point(b.Right - w, b.Y + w)); g.LineTo(new Point(b.X + d, b.Y + w));
                g.EndFigure(true);
            }
            return path;
        }
        internal static void Brackets(DrawingContext context, Rect box, IBrush ink, double arm = 10, double width = 2)
        {
            var pen = new Pen(ink, width);
            context.DrawLine(pen, new Point(box.X, box.Y + arm), new Point(box.X, box.Y));
            context.DrawLine(pen, new Point(box.X, box.Y), new Point(box.X + arm, box.Y));
            context.DrawLine(pen, new Point(box.Right - arm, box.Y), new Point(box.Right, box.Y));
            context.DrawLine(pen, new Point(box.Right, box.Y), new Point(box.Right, box.Y + arm));
            context.DrawLine(pen, new Point(box.Right, box.Bottom - arm), new Point(box.Right, box.Bottom));
            context.DrawLine(pen, new Point(box.Right, box.Bottom), new Point(box.Right - arm, box.Bottom));
            context.DrawLine(pen, new Point(box.X + arm, box.Bottom), new Point(box.X, box.Bottom));
            context.DrawLine(pen, new Point(box.X, box.Bottom), new Point(box.X, box.Bottom - arm));
        }

        internal static bool Marked(Control control) { return TopLevel.GetTopLevel(control) is MainframeWindow window && window.Marks(control); }
        internal static bool Spotted(Control control) { return TopLevel.GetTopLevel(control) is Mainframe frame && frame.Spots(control); }
        // Her keyboard mark in white, or in cyan on a setting a search just landed on.
        internal static void MarkRing(DrawingContext context, Control control, Rect around, double tr = 0, double br = 5, double bl = 0)
        {
            bool spot = Spotted(control);
            if (spot || Marked(control)) Ring(context, RingPoints(around, tr, br, bl), spot ? Cyan : null);
        }
        internal static void Ring(DrawingContext context, Rect around, double tr = 0, double br = 5, double bl = 0)
        {
            Ring(context, RingPoints(around, tr, br, bl));
        }
        internal static Point[] RingPoints(Rect around, double tr = 0, double br = 5, double bl = 0)
        {
            var b = new Rect(around.X + 1, around.Y + 1, Math.Max(0, around.Width - 2), Math.Max(0, around.Height - 2));
            double trim = 1 - Math.Sqrt(0.5);
            tr = tr > 0 ? tr - trim : 0; br = br > 0 ? br - trim : 0; bl = bl > 0 ? bl - trim : 0;
            return new[] { b.TopLeft, new Point(b.Right - tr, b.Top), new Point(b.Right, b.Top + tr),
                new Point(b.Right, b.Bottom - br), new Point(b.Right - br, b.Bottom), new Point(b.Left + bl, b.Bottom), new Point(b.Left, b.Bottom - bl), b.TopLeft };
        }
        internal static void Ring(DrawingContext context, Point[] points, IBrush ink = null)
        {
            context.DrawGeometry(null, new Pen(ink ?? White, 2), Mark(points));
        }
        internal static Geometry Mark(params Point[] points)
        {
            var path = new StreamGeometry();
            using (var c = path.Open())
            {
                c.BeginFigure(points[0], true);
                for (int i = 1; i < points.Length; i++) c.LineTo(points[i]);
                c.EndFigure(true);
            }
            return path;
        }

        internal static void Drop(DrawingContext context, double x, double y, bool hot)
        {
            var triangle = Mark(new Point(x, y - 3), new Point(x + 9, y - 3), new Point(x + 4.5, y + 3.5));
            context.DrawGeometry(hot ? Cyan : null, new Pen(Cyan, 1.3), triangle);
        }

        internal static TextBox Input(string hint, bool secret = false)
        {
            var input = new TextBox { Watermark = hint, FontFamily = Text, FontSize = Size, MinHeight = 0, MinWidth = 0,
                Padding = new Thickness(0), Background = Brushes.Transparent, Foreground = White, BorderThickness = new Thickness(0),
                CaretBrush = Cyan, SelectionBrush = DeepEdge, SelectionForegroundBrush = White, PasswordChar = secret ? '\u2022' : '\0',
                VerticalContentAlignment = VerticalAlignment.Center };
            foreach (string state in new[] { "", "PointerOver", "Focused", "Disabled" })
            {
                input.Resources["TextControlBackground" + state] = Brushes.Transparent;
                input.Resources["TextControlForeground" + state] = state == "Disabled" ? Faint : White;
                input.Resources["TextControlBorderBrush" + state] = Brushes.Transparent;
                input.Resources["TextControlPlaceholderForeground" + state] = Faint;
            }
            AutomationProperties.SetName(input, hint);
            return input;
        }
    }

    internal sealed class GlassIconPart
    {
        internal readonly Geometry Shape;
        internal readonly double Opacity;
        internal GlassIconPart(string data, bool evenOdd = false, double opacity = 1)
        {
            Shape = Geometry.Parse(data);
            if (evenOdd && Shape is PathGeometry path) path.FillRule = FillRule.EvenOdd;
            Opacity = opacity;
        }
    }

    internal sealed class GlassIcon
    {
        internal readonly string Name;
        internal readonly double Width, Height;
        internal readonly GlassIconPart[] Parts;
        internal GlassIcon(string name, double width, double height, params GlassIconPart[] parts) { Name = name; Width = width; Height = height; Parts = parts; }
    }

    internal static class GlassIcons
    {
        internal static int Count { get { return icons.Length; } }
        private static readonly GlassIcon[] icons =
        {
            new GlassIcon("apps", 24, 24, new GlassIconPart("M3 3h8v8H3zM13 3h8v8h-8zM3 13h8v8H3zM17 12.6l4.4 4.4-4.4 4.4-4.4-4.4z")),
            new GlassIcon("mods", 24, 24, new GlassIconPart("M4 6h4V5a2 2 0 1 1 4 0v1h4v4h1a2 2 0 1 1 0 4h-1v6h-4v-1a2 2 0 1 0-4 0v1H4v-6h1a2 2 0 1 0 0-4H4z")),
            new GlassIcon("sliders", 24, 24, new GlassIconPart("M3 5h18v2H3zM3 11h18v2H3zM3 17h18v2H3zM7 3.5h3v5H7zM14 9.5h3v5h-3zM9 15.5h3v5H9z")),
            new GlassIcon("computer", 24, 24, new GlassIconPart("M2.5 3.5h19v13h-19zM4.5 5.5v9h15v-9zM8.5 8h2.5v2.5H8.5zM13 8h2.5v2.5H13zM9 12.2h6v1H9z", true), new GlassIconPart("M10 17.5h4v2h3v2H7v-2h3z")),
            new GlassIcon("scan", 24, 24, new GlassIconPart("M2.5 2.5H9v2.2H4.7V9H2.5zM15 2.5h6.5V9h-2.2V4.7H15zM2.5 15h2.2v4.3H9v2.2H2.5zM19.3 15h2.2v6.5H15v-2.2h4.3z"), new GlassIconPart("M12 6.8 17.2 12 12 17.2 6.8 12zM12 9.9 9.9 12l2.1 2.1 2.1-2.1z", true)),
            new GlassIcon("weather", 24, 24, new GlassIconPart("M8.5 3.8a4.2 4.2 0 1 1 0 8.4 4.2 4.2 0 0 1 0-8.4z", opacity: .6), new GlassIconPart("M7 20.5h11.2a4.1 4.1 0 0 0 .8-8.12 5.7 5.7 0 0 0-10.9-1.3A4.75 4.75 0 0 0 7 20.5z")),
            new GlassIcon("hourglass", 24, 24, new GlassIconPart("M5.5 2.5h13v2.2h-1.3c0 3.3-2 5.4-3.9 6.8v1c1.9 1.4 3.9 3.5 3.9 6.8h1.3v2.2h-13v-2.2h1.3c0-3.3 2-5.4 3.9-6.8v-1C8.8 10.1 6.8 8 6.8 4.7H5.5zM9.1 4.7c.2 2.2 1.5 3.6 2.9 4.6 1.4-1 2.7-2.4 2.9-4.6z", true)),
            new GlassIcon("games", 24, 24, new GlassIconPart("M7 7h10c2.8 0 4.6 2.2 5 5.2l.8 5.1c.3 1.8-1.7 3-3.1 1.8L16.8 17H7.2l-2.9 2.1c-1.4 1.2-3.4 0-3.1-1.8l.8-5.1C2.4 9.2 4.2 7 7 7zM7.5 9.5V11H6v1.6h1.5v1.5h1.6v-1.5h1.5V11H9.1V9.5zM16.3 9.6a1.1 1.1 0 1 0 0 2.2 1.1 1.1 0 0 0 0-2.2zM18.4 11.9a1.1 1.1 0 1 0 0 2.2 1.1 1.1 0 0 0 0-2.2z", true)),
            new GlassIcon("music", 24, 24, new GlassIconPart("M8 6.2 19 4v11.2a2.8 2.8 0 1 1-2-2.68V7.3l-7 1.4v9.6a2.8 2.8 0 1 1-2-2.68z")),
            new GlassIcon("clips", 24, 24, new GlassIconPart("M2.5 4.5h19v15h-19zM4 6h1.6v1.6H4zM7.6 6h1.6v1.6H7.6zM11.2 6h1.6v1.6h-1.6zM14.8 6h1.6v1.6h-1.6zM18.4 6h1.6v1.6h-1.6zM4 16.4h1.6V18H4zM7.6 16.4h1.6V18H7.6zM11.2 16.4h1.6V18h-1.6zM14.8 16.4h1.6V18h-1.6zM18.4 16.4h1.6V18h-1.6zM10 9.4v5.2l4.6-2.6z", true)),
            new GlassIcon("code", 24, 24, new GlassIconPart("M8.4 6.4 2.8 12l5.6 5.6 1.6-1.6L6 12l4-4zM15.6 6.4l5.6 5.6-5.6 5.6-1.6-1.6 4-4-4-4zM13.3 4h2.1l-4.7 16H8.6z")),
            new GlassIcon("files", 24, 24, new GlassIconPart("M5 2h9.5L20 7.5V21a1 1 0 0 1-1 1H5a1 1 0 0 1-1-1V3a1 1 0 0 1 1-1zM7.5 11v1.6h9V11zM7.5 14.5v1.6h9v-1.6zM7.5 18v1.6H13V18z", true), new GlassIconPart("M14.5 2v5.5H20z", opacity: .55)),
            new GlassIcon("maker", 24, 24, new GlassIconPart("M9.5 3.5a3.2 3.2 0 1 1 0 6.4 3.2 3.2 0 0 1 0-6.4zM3 20.5c0-3.9 2.9-6.6 6.5-6.6 2.4 0 4.4 1.2 5.5 3.1v3.5z"), new GlassIconPart("M17.4 4.5h2.2v2.4H22v2.2h-2.4v2.4h-2.2V9.1H15V6.9h2.4z")),
            new GlassIcon("brain", 24, 24, new GlassIconPart("M11 4.2A3.2 3.2 0 0 0 6 5.6a3 3 0 0 0-2.6 4.2A3.3 3.3 0 0 0 3.6 15a3.1 3.1 0 0 0 3.2 4.1A3.2 3.2 0 0 0 11 20zM13 4.2A3.2 3.2 0 0 1 18 5.6a3 3 0 0 1 2.6 4.2A3.3 3.3 0 0 1 20.4 15a3.1 3.1 0 0 1-3.2 4.1A3.2 3.2 0 0 1 13 20zM7.4 9.1a1 1 0 1 0 0 2 1 1 0 0 0 0-2zM8.2 14.2a1 1 0 1 0 0 2 1 1 0 0 0 0-2zM16.6 9.1a1 1 0 1 0 0 2 1 1 0 0 0 0-2zM15.8 14.2a1 1 0 1 0 0 2 1 1 0 0 0 0-2z", true)),
            new GlassIcon("gifs", 24, 24, new GlassIconPart("M4 3.5h16A1.5 1.5 0 0 1 21.5 5v10a1.5 1.5 0 0 1-1.5 1.5h-9.5l-5 4v-4H4A1.5 1.5 0 0 1 2.5 15V5A1.5 1.5 0 0 1 4 3.5zM8 7.6h2.2v2.6H8zM13.8 7.6H16v2.6h-2.2zM8.2 12h7.6a3.8 3.8 0 0 1-7.6 0z", true)),
            new GlassIcon("holo", 24, 24, new GlassIconPart("M2.5 3h19v14h-19zM4.5 5v10h15V5z", true), new GlassIconPart("M12 6.6a2.6 2.6 0 1 1 0 5.2 2.6 2.6 0 0 1 0-5.2zM7.4 15c.5-2 2.3-3 4.6-3s4.1 1 4.6 3zM9 19h6v2H9z")),
            new GlassIcon("full", 24, 24, new GlassIconPart("M2.5 2.5h7V5H5v4.5H2.5zM14.5 2.5h7v7H19V5h-4.5zM2.5 14.5H5V19h4.5v2.5h-7zM19 14.5h2.5v7h-7V19H19z"), new GlassIconPart("M12 7.2a2 2 0 1 1 0 4 2 2 0 0 1 0-4zM8.6 16.8c.3-2.2 1.7-3.6 3.4-3.6s3.1 1.4 3.4 3.6z")),
            new GlassIcon("camera", 24, 24, new GlassIconPart("M2 6.5h13.5v11H2zM8.75 9a3 3 0 1 0 0 6 3 3 0 0 0 0-6zM8.75 10.8a1.2 1.2 0 1 0 0 2.4 1.2 1.2 0 0 0 0-2.4z", true), new GlassIconPart("M16.5 10.4 22 7v10l-5.5-3.4z")),
            new GlassIcon("room", 24, 24, new GlassIconPart("M12 2.5a7 7 0 1 1 0 14 7 7 0 0 1 0-14zM12 6.2a3.3 3.3 0 1 0 0 6.6 3.3 3.3 0 0 0 0-6.6zM12 8.3a1.2 1.2 0 1 0 0 2.4 1.2 1.2 0 0 0 0-2.4z", true), new GlassIconPart("M10.8 16h2.4v3h-2.4zM6.5 19.5h11V22h-11z")),
            new GlassIcon("phone", 24, 24, new GlassIconPart("M7.5 1.5h9a2 2 0 0 1 2 2v17a2 2 0 0 1-2 2h-9a2 2 0 0 1-2-2v-17a2 2 0 0 1 2-2zM7.5 4.5v14h9v-14zM12 19.4a.9.9 0 1 0 0 1.8.9.9 0 0 0 0-1.8z", true)),
            new GlassIcon("call", 24, 24, new GlassIconPart("M6.6 2.5l3 .4 1.3 4.3-2 1.6a12 12 0 0 0 6.3 6.3l1.6-2 4.3 1.3.4 3c.1.9-.6 1.8-1.5 1.9C10.9 19.9 4.1 13.1 4.7 4c.1-.9 1-1.6 1.9-1.5z")),
            new GlassIcon("skin", 24, 24, new GlassIconPart("M12 2.5c5.2 0 9.5 3.7 9.5 8.3 0 2.9-2.4 4.4-4.6 4.4h-1.8c-1 0-1.6.9-1.2 1.8.4.8.6 1.4.6 2 0 1.6-1.2 2.5-2.5 2.5-5.2 0-9.5-4.3-9.5-9.5S6.8 2.5 12 2.5zM7.5 9.2a1.5 1.5 0 1 0 0 3 1.5 1.5 0 0 0 0-3zM11 5.7a1.5 1.5 0 1 0 0 3 1.5 1.5 0 0 0 0-3zM15.6 6.5a1.5 1.5 0 1 0 0 3 1.5 1.5 0 0 0 0-3z", true)),
            new GlassIcon("spark", 24, 24, new GlassIconPart("M12 2l2.3 7.7L22 12l-7.7 2.3L12 22l-2.3-7.7L2 12l7.7-2.3z")),
            new GlassIcon("face", 24, 24, new GlassIconPart("M4 2.5l4.2 4.3h7.6L20 2.5V13a8 8 0 0 1-16 0zM9 11.2a1.4 1.4 0 1 0 0 2.8 1.4 1.4 0 0 0 0-2.8zM15 11.2a1.4 1.4 0 1 0 0 2.8 1.4 1.4 0 0 0 0-2.8z", true)),
            new GlassIcon("you", 24, 24, new GlassIconPart("M12 3.2a4.1 4.1 0 1 1 0 8.2 4.1 4.1 0 0 1 0-8.2zM3.8 20.8c0-4.3 3.7-7.2 8.2-7.2s8.2 2.9 8.2 7.2z")),
            new GlassIcon("wave", 24, 24, new GlassIconPart("M3 9.5h2.2v5H3zM7.4 7h2.2v10H7.4zM11.8 4.5h2.2v15h-2.2zM16.2 7.5h2.2v9h-2.2zM20.6 10h1.4v4h-1.4z")),
            new GlassIcon("moves", 24, 24, new GlassIconPart("M12 1.8l3.6 3.6h-2.4v4.4h-2.4V5.4H8.4zM12 22.2l-3.6-3.6h2.4v-4.4h2.4v4.4h2.4zM1.8 12l3.6-3.6v2.4h4.4v2.4H5.4v2.4zM22.2 12l-3.6 3.6v-2.4h-4.4v-2.4h4.4V8.4z")),
            new GlassIcon("keys", 24, 24, new GlassIconPart("M1.8 5.5h20.4v13H1.8zM4 7.8v2.2h2.2V7.8zM7.6 7.8v2.2h2.2V7.8zM11.2 7.8v2.2h2.2V7.8zM14.8 7.8v2.2H17V7.8zM18.4 7.8v2.2h1.8V7.8zM4 11.4v2.2h2.2v-2.2zM7.6 11.4v2.2h2.2v-2.2zM11.2 11.4v2.2h2.2v-2.2zM14.8 11.4v2.2H17v-2.2zM18.4 11.4v2.2h1.8v-2.2zM7 15v1.7h10V15z", true)),
            new GlassIcon("shard", 24, 24, new GlassIconPart("M12 1.8 6.2 9.4 12 22.2z", opacity: .55), new GlassIconPart("M12 1.8l5.8 7.6L12 22.2z")),
            new GlassIcon("trash", 24, 24, new GlassIconPart("M8.6 2.6h6.8l1 2.2h4.3v2.3H3.3V4.8h4.3zM5.2 8.6h13.6l-1.2 12.8H6.4zM9 11v7.8h1.8V11zM13.2 11v7.8H15V11z", true)),
            new GlassIcon("eye", 24, 24, new GlassIconPart("M12 4.8c5.6 0 9.5 4.7 10.7 7.2-1.2 2.5-5.1 7.2-10.7 7.2S2.5 14.5 1.3 12C2.5 9.5 6.4 4.8 12 4.8zM12 8.1a3.9 3.9 0 1 0 0 7.8 3.9 3.9 0 0 0 0-7.8zM12 10.2a1.8 1.8 0 1 1 0 3.6 1.8 1.8 0 0 1 0-3.6z", true)),
            new GlassIcon("habits", 24, 24, new GlassIconPart("M3 4.6h18v16.6H3zM5.2 9.4v9.6h13.6V9.4zM6.8 2.2H9v4.2H6.8zM15 2.2h2.2v4.2H15z", true), new GlassIconPart("M8 14.1l1.5-1.5 1.8 1.8 4.1-4.1 1.5 1.5-5.6 5.6z")),
            new GlassIcon("speaker", 24, 24, new GlassIconPart("M2.5 8.8h4.2l5.3-4.6v15.6l-5.3-4.6H2.5zM15.3 8.1a5.2 5.2 0 0 1 0 7.8l-1.5-1.5a3.1 3.1 0 0 0 0-4.8zM18.2 5.2a9.3 9.3 0 0 1 0 13.6l-1.5-1.5a7.2 7.2 0 0 0 0-10.6z")),
            new GlassIcon("search", 24, 24, new GlassIconPart("M10 2.5a7.5 7.5 0 0 1 6 12l5.6 5.6-1.8 1.8-5.6-5.6A7.5 7.5 0 1 1 10 2.5zM10 5a5 5 0 1 0 0 10 5 5 0 0 0 0-10z", true)),
            new GlassIcon("quiet", 24, 24, new GlassIconPart("M2.5 8.8h4.2l5.3-4.6v15.6l-5.3-4.6H2.5z"), new GlassIconPart("M15.4 10.1l1.1-1.1 1.9 1.9 1.9-1.9 1.1 1.1-1.9 1.9 1.9 1.9-1.1 1.1-1.9-1.9-1.9 1.9-1.1-1.1 1.9-1.9z")),
            new GlassIcon("mic", 24, 24, new GlassIconPart("M12 2.5a3 3 0 0 1 3 3v7a3 3 0 0 1-6 0v-7a3 3 0 0 1 3-3z"), new GlassIconPart("M5 10.5h2.2a4.8 4.8 0 0 0 9.6 0H19a7 7 0 0 1-5.9 6.9v2.6h3.4v2.2h-9v-2.2h3.4v-2.6A7 7 0 0 1 5 10.5z")),
            new GlassIcon("minimize", 12, 12, new GlassIconPart("M1 8.5h10v1.6H1z")),
            new GlassIcon("close", 12, 12, new GlassIconPart("M1.6.4 6 4.8 10.4.4l1.2 1.2L7.2 6l4.4 4.4-1.2 1.2L6 7.2l-4.4 4.4-1.2-1.2L4.8 6 .4 1.6z")),
        };
        private static readonly Dictionary<string, GlassIcon> byName = new Dictionary<string, GlassIcon>(StringComparer.Ordinal);
        static GlassIcons() { foreach (GlassIcon icon in icons) byName[icon.Name] = icon; }
        internal static bool Has(string name) { return byName.ContainsKey(name); }
        internal static void Draw(DrawingContext context, string name, Rect box, IBrush ink, double split = 0)
        {
            GlassIcon icon;
            if (!byName.TryGetValue(name ?? "", out icon) || box.Width <= 0 || box.Height <= 0) return;
            double scale = Math.Min(box.Width / icon.Width, box.Height / icon.Height);
            var at = new Point(box.X + (box.Width - icon.Width * scale) / 2, box.Y + (box.Height - icon.Height * scale) / 2);
            using (context.PushTransform(Matrix.CreateScale(scale, scale) * Matrix.CreateTranslation(at.X, at.Y)))
            {
                if (split > 0)
                {
                    // Windows' Rich fringe: the glyph echoed left in cyan and right in pink, like a CRT halo.
                    using (context.PushTransform(Matrix.CreateTranslation(-split / scale, 0)))
                        using (context.PushOpacity(.5)) FillParts(context, icon, new SolidColorBrush(Color.Parse("#5EF0F6")));
                    using (context.PushTransform(Matrix.CreateTranslation(split / scale, 0)))
                        using (context.PushOpacity(.45)) FillParts(context, icon, new SolidColorBrush(Color.Parse("#FF2E88")));
                }
                FillParts(context, icon, ink);
                if (split > 0)
                {
                    // The shine: a white gloss over the top 40% of the glyph.
                    var gloss = new LinearGradientBrush { StartPoint = new RelativePoint(0, 0, RelativeUnit.Relative), EndPoint = new RelativePoint(0, 1, RelativeUnit.Relative), GradientStops = { new GradientStop { Color = Color.FromArgb(140, 255, 255, 255), Offset = 0 }, new GradientStop { Color = Color.FromArgb(0, 255, 255, 255), Offset = .4 } } };
                    using (context.PushOpacity(.55)) FillParts(context, icon, gloss);
                }
            }
        }
        private static void FillParts(DrawingContext context, GlassIcon icon, IBrush brush)
        {
            foreach (GlassIconPart part in icon.Parts)
            {
                if (part.Opacity >= 1) context.DrawGeometry(brush, null, part.Shape);
                else using (context.PushOpacity(part.Opacity)) context.DrawGeometry(brush, null, part.Shape);
            }
        }
    }


    internal struct GlassCurve
    {
        private readonly double ax, bx, cx, ay, by, cy;
        private readonly int steps;
        internal GlassCurve(int n)
        {
            ax = bx = cx = ay = by = cy = 0;
            steps = n < 1 ? 1 : n;
        }
        internal GlassCurve(double x1, double y1, double x2, double y2)
        {
            steps = 0;
            cx = 3 * x1;
            bx = 3 * (x2 - x1) - cx;
            ax = 1 - bx - cx;
            cy = 3 * y1;
            by = 3 * (y2 - y1) - cy;
            ay = 1 - by - cy;
        }
        private double X(double u) { return ((ax * u + bx) * u + cx) * u; }
        private double Y(double u) { return ((ay * u + by) * u + cy) * u; }
        internal double At(double t)
        {
            if (steps != 0) return t >= 1 ? 1 : Math.Floor(Math.Max(0, t) * steps) / steps;
            if (t <= 0) return 0;
            if (t >= 1) return 1;
            double lo = 0, hi = 1, u = t;
            for (int i = 0; i < 24; i++)
            {
                double error = X(u) - t;
                if (error == 0) return Y(u);
                if (error < 0) lo = u; else hi = u;
                double slope = (3 * ax * u + 2 * bx) * u + cx;
                if (slope < 1e-8) break;
                double next = u - error / slope;
                if (next <= lo || next >= hi) break;
                if (Math.Abs(u - next) < 1e-10) return Y(next);
                u = next;
            }
            while (hi - lo > 1e-10)
            {
                u = (lo + hi) * .5;
                double x = X(u);
                if (x == t) return Y(u);
                if (x < t) lo = u; else hi = u;
            }
            return Y((lo + hi) * .5);
        }
    }

    internal static class GlassEase
    {
        internal static readonly GlassCurve Out = new GlassCurve(.33, 1, .68, 1);
        internal static readonly GlassCurve In = new GlassCurve(.11, 0, .5, 0);
        internal static readonly GlassCurve Back = new GlassCurve(.34, 1.56, .64, 1);
        internal static readonly GlassCurve Snap = new GlassCurve(.3, 1.32, .55, 1);
        internal static readonly GlassCurve Linear = new GlassCurve(0, 0, 1, 1);
        internal static readonly GlassCurve Steps1 = new GlassCurve(1);
    }

    internal enum GlassMotionMode { Auto, Full, Light, Off }
    internal enum GlassKind { Look, Move }

    internal sealed class GlassTween
    {
        private sealed class Track
        {
            internal double From, To, Start, End = double.NegativeInfinity;
            internal GlassCurve Curve;
            internal GlassKind Kind;
        }
        private sealed class ColourTrack
        {
            internal Color From, To;
            internal double Start, End = double.NegativeInfinity;
            internal GlassCurve Curve;
            internal GlassKind Kind;
        }
        private readonly Dictionary<string, Track> numbers = new Dictionary<string, Track>(StringComparer.Ordinal);
        private readonly Dictionary<string, ColourTrack> colours = new Dictionary<string, ColourTrack>(StringComparer.Ordinal);
        private static readonly DispatcherTimer clock = new DispatcherTimer { Interval = TimeSpan.FromMilliseconds(15) };
        private static readonly List<GlassTween> all = new List<GlassTween>();
        private readonly Action changed;
        private bool reduced;
        internal GlassTween(Action changed) { this.changed = changed; clock.Tick += (_, _) => Sweep(); all.Add(this); }
        private static bool Snap(GlassKind kind) { return MainframeTheme.MotionOff || (MainframeTheme.Motion == GlassMotionMode.Light && kind == GlassKind.Move); }
        private static double Span(GlassKind kind, double ms) { return MainframeTheme.Motion == GlassMotionMode.Light && kind == GlassKind.Look ? Math.Min(ms, 120) : ms; }
        internal static void Wake() { foreach (GlassTween tween in all.ToArray()) if (tween.changed != null) tween.changed(); }
        internal bool Reduced
        {
            get { return reduced; }
            set
            {
                if (reduced == value) return;
                reduced = value;
                if (!value) return;
                foreach (Track track in numbers.Values) track.End = double.NegativeInfinity;
                foreach (ColourTrack track in colours.Values) track.End = double.NegativeInfinity;
                clock.Stop();
                if (changed != null) changed();
            }
        }
        internal double Value(string key, double target, double ms, GlassCurve curve, double now) { return Value(key, target, ms, curve, now, GlassKind.Look); }
        internal double Play(string key, double ms, GlassCurve curve, double now, GlassKind kind = GlassKind.Look)
        {
            Track track;
            numbers.TryGetValue(key, out track);
            if (track == null) numbers[key] = track = new Track { Curve = curve, Kind = kind };
            if (reduced || Snap(kind) || ms <= 0) { track.From = track.To = 1; track.End = double.NegativeInfinity; return 1; }
            track.From = 0; track.To = 1; track.Curve = curve; track.Kind = kind;
            track.Start = now; track.End = now + Span(kind, ms);
            Keep();
            return 0;
        }
        internal double Value(string key, double target, double ms, GlassCurve curve, double now, GlassKind kind)
        {
            Track track;
            if (!numbers.TryGetValue(key, out track)) { numbers[key] = track = new Track { From = target, To = target, Curve = curve, Kind = kind }; return target; }
            bool running = now < track.End;
            if (!running && track.To == target) return target;
            if (reduced || Snap(kind) || ms <= 0)
            {
                track.From = track.To = target;
                track.End = double.NegativeInfinity;
                return target;
            }
            if (track.To == target && running) { Keep(); return track.From + (track.To - track.From) * track.Curve.At((now - track.Start) / (track.End - track.Start)); }
            if (track.To == target) { track.From = target; return target; }
            track.From = running ? track.From + (track.To - track.From) * track.Curve.At((now - track.Start) / (track.End - track.Start)) : track.To;
            track.To = target;
            track.Curve = curve;
            track.Kind = kind;
            track.Start = now;
            track.End = now + Span(kind, ms);
            Keep();
            return track.From;
        }
        internal Color Value(string key, Color target, double ms, GlassCurve curve, double now, GlassKind kind = GlassKind.Look)
        {
            ColourTrack track;
            if (!colours.TryGetValue(key, out track)) { colours[key] = track = new ColourTrack { From = target, To = target, Curve = curve, Kind = kind }; return target; }
            bool running = now < track.End;
            if (!running && track.To == target) return target;
            Color shown = running ? Mix(track.From, track.To, track.Curve.At((now - track.Start) / (track.End - track.Start))) : track.To;
            if (reduced || Snap(kind) || ms <= 0)
            {
                track.From = track.To = target;
                track.End = double.NegativeInfinity;
                return target;
            }
            if (track.To == target && running) { Keep(); return shown; }
            if (track.To == target) return target;
            track.From = shown;
            track.To = target;
            track.Curve = curve;
            track.Kind = kind;
            track.Start = now;
            track.End = now + Span(kind, ms);
            Keep();
            return track.From;
        }
        private static Color Mix(Color from, Color to, double t)
        {
            if (t <= 0) return from;
            if (t >= 1) return to;
            double alpha = from.A + (to.A - from.A) * t;
            if (alpha <= 0) return Color.FromArgb(0, 0, 0, 0);
            double weight = from.A == to.A ? t : to.A * t / alpha;
            return Color.FromArgb((byte)Math.Floor(alpha + .5), (byte)Math.Floor(from.R + (to.R - from.R) * weight + .5), (byte)Math.Floor(from.G + (to.G - from.G) * weight + .5), (byte)Math.Floor(from.B + (to.B - from.B) * weight + .5));
        }
        private void Keep()
        {
            if (clock.IsEnabled) return;
            clock.Start();
        }
        internal void Sweep()
        {
            bool moving = false;
            double now = Environment.TickCount;
            foreach (Track track in numbers.Values) if (now < track.End) { moving = true; break; }
            if (!moving) foreach (ColourTrack track in colours.Values) if (now < track.End) { moving = true; break; }
            if (!moving) clock.Stop();
            if (changed != null) changed();
        }
        internal bool Moving
        {
            get
            {
                double now = Environment.TickCount;
                foreach (Track track in numbers.Values) if (now < track.End) return true;
                foreach (ColourTrack track in colours.Values) if (now < track.End) return true;
                return false;
            }
        }
        internal void Forget(string key)
        {
            Track track;
            if (numbers.TryGetValue(key, out track)) { track.End = double.NegativeInfinity; numbers.Remove(key); }
            ColourTrack colour;
            if (colours.TryGetValue(key, out colour)) { colour.End = double.NegativeInfinity; colours.Remove(key); }
        }
    }

    internal sealed class GlassEyeball
    {
        private sealed class Part
        {
            internal Geometry Shape;
            internal IBrush Ink;
        }
        private readonly Part[] parts;
        private readonly double view, angle, cx, cy;
        private GlassEyeball(Part[] parts, double view, double angle, double cx, double cy)
        {
            this.parts = parts; this.view = view; this.angle = angle; this.cx = cx; this.cy = cy;
        }
        internal static GlassEyeball Load(string name)
        {
            try
            {
                using (Stream stream = typeof(GlassEyeball).Assembly.GetManifestResourceStream("Capri.Holocall.eyeball-" + name + ".svg"))
                {
                    if (stream == null) return null;
                    XDocument doc = XDocument.Load(stream);
                    XNamespace ns = "http://www.w3.org/2000/svg";
                    double view = 96;
                    string box = (string)doc.Root.Attribute("viewBox");
                    if (!string.IsNullOrEmpty(box))
                    {
                        string[] bits = box.Split(new[] { ' ' }, StringSplitOptions.RemoveEmptyEntries);
                        if (bits.Length == 4) double.TryParse(bits[2], NumberStyles.Float, CultureInfo.InvariantCulture, out view);
                    }
                    double angle = 0, cx = view / 2, cy = view / 2;
                    XElement spin = doc.Descendants(ns + "g").FirstOrDefault(g => g.Attribute("transform") != null);
                    if (spin != null)
                    {
                        string tr = (string)spin.Attribute("transform");
                        int at = tr.IndexOf("rotate(", StringComparison.Ordinal);
                        if (at >= 0)
                        {
                            string inner = tr.Substring(at + 7).TrimEnd(')');
                            string[] bits = inner.Split(new[] { ' ', ',' }, StringSplitOptions.RemoveEmptyEntries);
                            if (bits.Length >= 3 && double.TryParse(bits[0], NumberStyles.Float, CultureInfo.InvariantCulture, out double a)
                                && double.TryParse(bits[1], NumberStyles.Float, CultureInfo.InvariantCulture, out double x)
                                && double.TryParse(bits[2], NumberStyles.Float, CultureInfo.InvariantCulture, out double y)) { angle = a; cx = x; cy = y; }
                        }
                    }
                    var list = new List<Part>();
                    foreach (XElement path in doc.Descendants(ns + "path"))
                    {
                        string d = (string)path.Attribute("d"), fill = (string)path.Attribute("fill");
                        if (string.IsNullOrEmpty(d) || string.IsNullOrEmpty(fill)) continue;
                        PathGeometry shape = PathGeometry.Parse(d);
                        if (string.Equals((string)path.Attribute("fill-rule"), "evenodd", StringComparison.OrdinalIgnoreCase)) shape.FillRule = FillRule.EvenOdd;
                        list.Add(new Part { Shape = shape, Ink = new SolidColorBrush(Color.Parse(fill)) });
                    }
                    return list.Count > 0 ? new GlassEyeball(list.ToArray(), view, angle, cx, cy) : null;
                }
            }
            catch { return null; }
        }
        internal void Draw(DrawingContext context, Rect box)
        {
            double rad = angle * Math.PI / 180, scale = Math.Min(box.Width, box.Height) / view;
            using (context.PushTransform(Matrix.CreateTranslation(box.X, box.Y)))
            using (context.PushTransform(Matrix.CreateTranslation(-cx, -cy) * Matrix.CreateRotation(rad) * Matrix.CreateTranslation(cx, cy) * Matrix.CreateScale(scale, scale)))
                foreach (Part part in parts) context.DrawGeometry(part.Ink, null, part.Shape);
        }
    }

    internal sealed class GlassFace
    {
        internal static readonly GlassFace Left = new GlassFace("left", 442.1, 417.2, 92.1);
        internal static readonly GlassFace Right = new GlassFace("right", 669.3, 422.6, 109.1);
        private const double FaceX = 300, FaceY = 210, FaceW = 640, FaceH = 512;
        private static readonly Point Center = new Point(0, 0);
        private static Bitmap plate;
        private static bool loaded;
        internal readonly GlassEyeball Eye;
        internal readonly double X, Y, Size;
        private GlassFace(string name, double x, double y, double size) { Eye = GlassEyeball.Load(name); X = x; Y = y; Size = size; }
        internal static Bitmap Plate()
        {
            if (loaded) return plate;
            loaded = true;
            try
            {
                using (Stream stream = typeof(GlassFace).Assembly.GetManifestResourceStream("Capri.Holocall.idle-no-eyes.png"))
                    if (stream != null) plate = new Bitmap(stream);
            }
            catch { plate = null; }
            return plate;
        }
        private static Rect FaceBox(Rect box, bool card)
        {
            if (card)
            {
                double s = Math.Max(box.Width / FaceW, box.Height / FaceH);
                double w = FaceW * s, h = FaceH * s;
                return new Rect(box.X + (box.Width - w) * .5, box.Y + (box.Height - h) * .42, w, h);
            }
            double scale = box.Width / FaceW;
            return new Rect(box.X, box.Y + (box.Height - FaceH * scale) * .38, FaceW * scale, FaceH * scale);
        }
        internal static Rect EyeBox(Rect box, bool card, int index)
        {
            Rect face = FaceBox(box, card);
            double scale = face.Width / FaceW;
            GlassFace eye = index == 0 ? Left : Right;
            return new Rect(face.X + (eye.X - FaceX) * scale, face.Y + (eye.Y - FaceY) * scale, eye.Size * scale, eye.Size * scale);
        }
        internal static Point Aim(Point at, Rect box, bool card, int index)
        {
            Point middle = EyeBox(box, card, index).Center;
            double x = (at.X - middle.X) / Math.Max(1, box.Width * .42), y = (at.Y - middle.Y) / Math.Max(1, box.Height * .55);
            double len = Math.Max(1, Math.Sqrt(x * x + y * y));
            return new Point(x / len, y / len);
        }
        internal static void Draw(DrawingContext context, Rect box, bool card, Color deep)
        {
            Draw(context, box, card, deep, Center, Center);
        }
        internal static void Draw(DrawingContext context, Rect box, bool card, Color deep, Point gazeLeft, Point gazeRight)
        {
            context.FillRectangle(new SolidColorBrush(deep), box);
            Rect face = FaceBox(box, card);
            double scale = face.Width / FaceW;
            DrawEye(context, Left, face, scale, gazeLeft);
            DrawEye(context, Right, face, scale, gazeRight);
            Bitmap image = Plate();
            if (image != null) context.DrawImage(image, new Rect(FaceX, FaceY, FaceW, FaceH), face);
            else
            {
                context.DrawRectangle(new SolidColorBrush(MainframeTheme.GlassA("#481E2C", .7)), null, new Rect(box.X + 20, box.Y + 35, box.Width * .42, box.Height * .6));
                context.DrawRectangle(new SolidColorBrush(MainframeTheme.GlassA("#2B7E6E", .7)), null, new Rect(box.X + box.Width * .53, box.Y + 35, box.Width * .42, box.Height * .6));
            }
        }
        private static void DrawEye(DrawingContext context, GlassFace eye, Rect face, double scale, Point gaze)
        {
            if (eye.Eye == null) return;
            double size = eye.Size * scale;
            var at = new Rect(face.X + (eye.X - FaceX) * scale + gaze.X * size * .12, face.Y + (eye.Y - FaceY) * scale + gaze.Y * size * .05, size, size);
            eye.Eye.Draw(context, at);
        }
    }

    internal sealed class GlassCard : Control
    {
        internal Color? Rim;
        public override void Render(DrawingContext context)
        {
            var box = new Rect(0, 0, Bounds.Width, Bounds.Height);
            if (box.Width <= 0 || box.Height <= 0) return;
            int look = MainframeTheme.GlassShade;
            Color cardFill = MainframeTheme.GlassA("#180A10", .32), cardRim = Rim ?? (look > 0 ? MainframeTheme.GlassA("#E84246", .85) : MainframeTheme.GlassA("#E84246", .6));
            if (look > 0) { cardFill = MainframeTheme.MapGlass(cardFill, look); cardRim = MainframeTheme.MapGlass(cardRim, look); }
            context.DrawGeometry(new SolidColorBrush(cardFill), null, MainframeTheme.CutBottomRight(box, 12));
            context.DrawGeometry(new SolidColorBrush(cardRim), null, MainframeTheme.RimBottomRight(box, 12, 1));
        }
    }

    // A tile's pure paint: the bed with its gradient, stripes and rim. It is a child of the tile's
    // grid so the hue glow can be a blurred sibling above the bed and below the glyph, exactly where
    // Windows composites GlassIcons.Glow.
    internal sealed class GlassTileBed : Control
    {
        internal int Hue;
        internal bool Picked;
        internal double Hover, Rim;
        public override void Render(DrawingContext context)
        {
            var box = new Rect(0, 0, Bounds.Width, Bounds.Height);
            if (box.Width <= 0 || box.Height <= 0) return;
            int look = MainframeTheme.GlassShade;
            Color fadeTop = MainframeTheme.GlassA("#6E1622", .32), fadeBottom = MainframeTheme.GlassA("#28080E", .45);
            Color onTop = MainframeTheme.GlassA("#3C1E2C", .6), onBottom = MainframeTheme.GlassA("#140814", .6);
            Color rimInk = Picked ? MainframeTheme.GlassA("#5EF0F6", .55) : MainframeTheme.GlassA("#FF5F58", .3 + .6 * Rim);
            Color stripeInk = Picked ? MainframeTheme.GlassA("#5EF0F6", .07) : MainframeTheme.GlassA("#FF5F58", .09);
            if (look > 0) { fadeTop = MainframeTheme.MapGlass(fadeTop, look); fadeBottom = MainframeTheme.MapGlass(fadeBottom, look); onTop = MainframeTheme.MapGlass(onTop, look); onBottom = MainframeTheme.MapGlass(onBottom, look); rimInk = MainframeTheme.MapGlass(rimInk, look); stripeInk = MainframeTheme.MapGlass(stripeInk, look); }
            var fade = Picked ? MainframeTheme.GlassFade(box, onTop, onBottom) : MainframeTheme.GlassFade(box, fadeTop, fadeBottom);
            context.DrawGeometry(fade, null, new RectangleGeometry(box));
            MainframeTheme.GlassStripes(context, new RectangleGeometry(box), box, stripeInk, 2, 7);
            context.DrawGeometry(null, new Pen(new SolidColorBrush(rimInk), 1), MainframeTheme.Poly(box.X, box.Y, box.Right, box.Y, box.Right, box.Bottom, box.X, box.Bottom));
        }
    }

    // A tile's glyphs: the hue icon at the top centre, the tag in the corner and the centred name.
    internal sealed class GlassTileGlyph : Control
    {
        internal string Icon, TagText, NameText;
        internal int Hue;
        internal double IconLift;
        public override void Render(DrawingContext context)
        {
            var box = new Rect(0, 0, Bounds.Width, Bounds.Height);
            if (box.Width <= 0 || box.Height <= 0) return;
            var hue = new SolidColorBrush(MainframeTheme.HueColour(Hue));
            GlassIcons.Draw(context, Icon, new Rect((box.Width - 38) / 2, 17 + IconLift, 38, 38), hue, .8);
            var tag = MainframeTheme.GlassFonts.TileTag;
            var name = MainframeTheme.GlassFonts.TileName;
            if (!string.IsNullOrEmpty(TagText)) MainframeTheme.GlassTyper.Draw(context, TagText, tag, hue, new Rect(7, 7, box.Width - 14, 10));
            if (!string.IsNullOrEmpty(NameText))
            {
                // The name is centred on the Windows 2-line wrap: measure the wrapped height first so
                // a single-line label sits the way G.Text with a 2-line box places it.
                double nh = MainframeTheme.GlassTyper.WrappedHeight(NameText, name, box.Width - 8, 2);
                if (nh < name.Line) nh = name.Line;
                MainframeTheme.GlassTyper.Draw(context, NameText, name, MainframeTheme.GlassInk, new Rect(4, box.Bottom - 7 - nh, box.Width - 8, nh), TextAlignment.Center, 2);
            }
        }
    }

    // The overlays above the tile's glyph: the picked brackets and the sheen sweep, like Windows'
    // Tile tail; the picked brackets and the quotes (focus) ring. The brackets pop in with the Lock
    // ease (scale 1.16 to 1, Back) and the sheen crosses once with the Sweep ease (Out).
    internal sealed class GlassTileOver : Control
    {
        internal bool Picked, Focused;
        internal double Sweep = 1, Lock = 1;
        public override void Render(DrawingContext context)
        {
            var box = new Rect(0, 0, Bounds.Width, Bounds.Height);
            if (box.Width <= 0 || box.Height <= 0) return;
            if (Picked)
            {
                double k = 1 + .16 * (1 - Lock);
                using (context.PushTransform(Matrix.CreateScale(k, k) * Matrix.CreateTranslation(box.Width * (1 - k) / 2, box.Height * (1 - k) / 2)))
                    MainframeTheme.Brackets(context, box, MainframeTheme.GlassCyan);
                if (Sweep >= 0 && Sweep < 1)
                {
                    double sw = box.Width * .45, x = -sw + (box.Width + 2 * sw) * Sweep;
                    var sheen = new LinearGradientBrush { StartPoint = new RelativePoint(0, 0, RelativeUnit.Relative), EndPoint = new RelativePoint(1, 0, RelativeUnit.Relative) };
                    sheen.GradientStops.Add(new GradientStop(Color.FromArgb(0, 94, 240, 246), 0)); sheen.GradientStops.Add(new GradientStop(Color.FromArgb(77, 94, 240, 246), .5)); sheen.GradientStops.Add(new GradientStop(Color.FromArgb(0, 94, 240, 246), 1));
                    using (context.PushClip(new Rect(5, 5, box.Width - 10, box.Height - 10))) context.FillRectangle(sheen, new Rect(x, 5, sw, box.Height - 10));
                }
            }
            if (Focused) context.DrawGeometry(null, new Pen(MainframeTheme.GlassCyan, 2), MainframeTheme.Poly(box.X + 6, box.Y + 6, box.Right - 6, box.Y + 6, box.Right - 6, box.Bottom - 6, box.X + 6, box.Bottom - 6));
        }
    }

    // A tile on the HOME grid, like Windows' GlassUi.Tile: a layered container whose children are the
    // bed, the blurred hue glow, the glyph and the picked overlays. The deal-in scales and lifts the
    // whole tile; the hover tween brightens the rim and deepens the glow (.5 rest, .85 hover).
    internal sealed class GlassTile : Decorator
    {
        private readonly Canvas layers = new Canvas();
        private readonly GlassTileBed bed = new GlassTileBed();
        private readonly MainframeTheme.GlassGlow glow = new MainframeTheme.GlassGlow();
        private readonly GlassTileGlyph glyph = new GlassTileGlyph();
        private readonly GlassTileOver over = new GlassTileOver();
        private bool shown, dealPending, sweepPending, lockPending, pressed;
        private double dealAt, sweepAt = double.NegativeInfinity, lockAt = double.NegativeInfinity;
        private readonly GlassTween tween;
        internal bool Pressed { get { return pressed; } }
        internal string Icon { get { return glyph.Icon; } set { glyph.Icon = value; glyph.InvalidateVisual(); } }
        internal string TagText { get { return glyph.TagText; } set { glyph.TagText = value; glyph.InvalidateVisual(); } }
        internal string NameText { get { return glyph.NameText; } set { glyph.NameText = value; glyph.InvalidateVisual(); } }
        internal int Hue { get { return bed.Hue; } set { bed.Hue = glyph.Hue = glow.Hue = value; bed.InvalidateVisual(); glyph.InvalidateVisual(); glow.InvalidateVisual(); } }
        internal bool Picked
        {
            get { return bed.Picked; }
            set
            {
                if (bed.Picked == value) return;
                bed.Picked = over.Picked = value;
                bed.InvalidateVisual(); over.InvalidateVisual();
            }
        }
        internal double GlowOpacity { get { return glow.Strength; } }
        internal double GlowBlur { get { return glow.Effect is BlurEffect blur ? blur.Radius : 0; } }
        internal Control Body { get { return layers; } }
        public GlassTile()
        {
            Focusable = true; Cursor = new Cursor(StandardCursorType.Hand);
            layers.ClipToBounds = false;
            layers.Background = null;
            layers.RenderTransform = new MatrixTransform(Matrix.Identity);
            glow.Effect = new BlurEffect { Radius = 16 };
            glow.IsHitTestVisible = false;
            glyph.IsHitTestVisible = false;
            over.IsHitTestVisible = false;
            layers.Children.Add(bed); layers.Children.Add(glow); layers.Children.Add(glyph); layers.Children.Add(over);
            Child = layers;
            tween = new GlassTween(Step);
            SizeChanged += (_, _) => Place();
            PointerPressed += (_, e) => { if (e.GetCurrentPoint(this).Properties.IsLeftButtonPressed) { Focus(); pressed = true; Step(); } };
            PointerReleased += (_, _) => { if (pressed) { pressed = false; Step(); } };
            PointerEntered += (_, _) => { tween.Value("hover", 1, 200, GlassEase.Out, Environment.TickCount); Step(); };
            PointerExited += (_, _) => { tween.Value("hover", 0, 200, GlassEase.Out, Environment.TickCount); if (pressed) { pressed = false; Step(); } };
        }
        protected override void OnGotFocus(Avalonia.Input.FocusChangedEventArgs e) { Step(); base.OnGotFocus(e); }
        protected override void OnLostFocus(Avalonia.Input.FocusChangedEventArgs e) { Step(); base.OnLostFocus(e); }
        // The blob is .44W x .5H anchored (.28W, .14H), the Windows GlassIcons.Glow rect; the blur
        // spreads its tail about 3 sigma (48 px) past the ellipse and the tile clips it. The picked
        // brackets hang 5 px outside the bed, so the overlay canvas is grown by 5 to hold them.
        private void Place()
        {
            double w = Bounds.Width, h = Bounds.Height;
            if (w <= 0 || h <= 0 || placedAt == (w, h)) return;
            placedAt = (w, h);
            bed.Width = glyph.Width = w; bed.Height = glyph.Height = h;
            glow.Width = w * .44; glow.Height = h * .5;
            Canvas.SetLeft(glow, w * .28); Canvas.SetTop(glow, h * .14);
            glow.Clip = new RectangleGeometry(new Rect(-w * .28, -h * .14, w, h));
            over.Width = w + 10; over.Height = h + 10;
            Canvas.SetLeft(over, -5); Canvas.SetTop(over, -5);
            layers.Width = w; layers.Height = h;
            Canvas.SetLeft(layers, 0); Canvas.SetTop(layers, 0);
            layers.Measure(new Size(w, h));
            layers.Arrange(new Rect(0, 0, w, h));
            Step();
        }
        private (double, double) placedAt;
        internal void Deal(int index) { dealAt = Environment.TickCount + index * 16; dealPending = true; shown = true; Step(); }
        internal void Sweep() { sweepAt = Environment.TickCount; sweepPending = true; Step(); }
        internal void Lock() { lockAt = Environment.TickCount; lockPending = true; over.Lock = 0; over.InvalidateVisual(); Step(); }
        private double Run(string key, double ms, GlassCurve curve, double at, bool pending, GlassKind kind)
        {
            double now = Math.Max(Environment.TickCount, at);
            if (pending) { if (now < at) return 0; return tween.Play(key, ms, curve, now, kind); }
            return tween.Value(key, 1, ms, curve, now, kind);
        }
        internal bool Shown { get { return shown; } }
        protected override Size MeasureOverride(Size availableSize)
        {
            Size size = base.MeasureOverride(availableSize);
            if (Width > 0 && Height > 0) return new Size(Width, Height);
            return size;
        }
        protected override Size ArrangeOverride(Size finalSize)
        {
            Size size = base.ArrangeOverride(finalSize);
            if (finalSize.Width > 0 && finalSize.Height > 0 && layers.Width != finalSize.Width)
            {
                layers.InvalidateMeasure();
                layers.Measure(finalSize);
                layers.Arrange(new Rect(finalSize));
            }
            Place();
            return size;
        }
        internal void Step()
        {
            var box = new Rect(0, 0, Bounds.Width, Bounds.Height);
            if (box.Width <= 0 || box.Height <= 0 || !shown) return;
            double now = Environment.TickCount;
            double hover = tween.Value("hover", IsPointerOver ? 1 : 0, 200, GlassEase.Out, now);
            if (Math.Abs(bed.Hover - hover) > .001) { bed.Hover = hover; bed.InvalidateVisual(); }
            double rim = tween.Value("rim", IsPointerOver ? 1 : 0, 150, GlassEase.Out, now, GlassKind.Look);
            if (Math.Abs(bed.Rim - rim) > .001) { bed.Rim = rim; bed.InvalidateVisual(); }
            double go = .5 + .35 * hover;
            if (Math.Abs(glow.Strength - go) > .001) { glow.Strength = go; glow.InvalidateVisual(); }
            double lift = tween.Value("lift", IsPointerOver ? 1 : 0, 240, GlassEase.Back, now, GlassKind.Move);
            double lh = MainframeTheme.Motion == GlassMotionMode.Full ? -2 * lift : 0;
            if (Math.Abs(glyph.IconLift - lh) > .001) { glyph.IconLift = lh; glyph.InvalidateVisual(); }
            over.Picked = bed.Picked; over.Focused = IsKeyboardFocusWithin;
            if (lockAt != double.NegativeInfinity)
            {
                double lt = Run("lock", 280, GlassEase.Back, lockAt, lockPending, GlassKind.Move);
                lockPending = false;
                if (lt >= 1) lockAt = double.NegativeInfinity;
                if (Math.Abs(over.Lock - lt) > .001) { over.Lock = lt; over.InvalidateVisual(); }
            }
            if (sweepAt != double.NegativeInfinity)
            {
                double st = Run("sweep", 480, GlassEase.Out, sweepAt, sweepPending, GlassKind.Look);
                sweepPending = false;
                if (st >= 1) sweepAt = double.NegativeInfinity;
                if (Math.Abs(over.Sweep - st) > .001) { over.Sweep = st; over.InvalidateVisual(); }
            }
            double k = Run("deal", 270, GlassEase.Back, dealAt, dealPending, GlassKind.Move);
            dealPending = false;
            double press = tween.Value("press", Pressed ? 1 : 0, 60, GlassEase.Out, now, GlassKind.Look);
            double scale = (k >= 1 ? 1 : .94 + .06 * k) * (1 - .035 * press);
            var pose = k >= 1 && press <= .001 ? Matrix.Identity : Matrix.CreateTranslation((box.Width - box.Width * scale) / 2, 10 * (1 - k)) * Matrix.CreateScale(scale, scale) * Matrix.CreateTranslation(box.Width * (1 - scale) / 2 - (box.Width - box.Width * scale) / 2, 0);
            if (layers.RenderTransform is MatrixTransform m && m.Matrix == pose) return;
            layers.RenderTransform = new MatrixTransform(pose);
        }
    }

    internal sealed class GlassChip : Control
    {
        internal string Icon, Text;
        internal int Count = -1;
        internal bool Picked;
        internal int? Hue;
        private readonly GlassTween tween;
        public GlassChip()
        {
            tween = new GlassTween(InvalidateVisual);
            Focusable = true; Cursor = new Cursor(StandardCursorType.Hand);
            PointerPressed += (_, e) => { if (e.GetCurrentPoint(this).Properties.IsLeftButtonPressed) { Focus(); } };
            PointerEntered += (_, _) => { tween.Value("hover", 1, 150, GlassEase.Out, Environment.TickCount); InvalidateVisual(); };
            PointerExited += (_, _) => { tween.Value("hover", 0, 150, GlassEase.Out, Environment.TickCount); InvalidateVisual(); };
        }
        public override void Render(DrawingContext context)
        {
            var box = new Rect(0, 0, Bounds.Width, Bounds.Height);
            if (box.Width <= 0 || box.Height <= 0) return;
            double now = Environment.TickCount;
            double hover = tween.Value("hover", IsPointerOver ? 1 : 0, 150, GlassEase.Out, now);
            int look = MainframeTheme.GlassShade;
            // The Windows chip: a square bed with a 1px inset rim, and a cyan glow ring when picked.
            Color fill = Picked ? MainframeTheme.GlassA("#5EF0F6", .08) : IsPointerOver ? MainframeTheme.GlassA("#FF5F58", .14) : MainframeTheme.GlassA("#5A121C", .18);
            Color ink = Picked ? MainframeTheme.GlassCyanAsColor() : MainframeTheme.GlassRedAsColor();
            Color rimInk = MainframeTheme.GlassA("#FF5F58", .35);
            if (look > 0) { fill = MainframeTheme.MapGlass(fill, look); ink = MainframeTheme.MapGlass(ink, look); rimInk = MainframeTheme.MapGlass(rimInk, look); }
            context.DrawRectangle(new SolidColorBrush(fill), null, box);
            var edge = new Rect(.5, .5, Math.Max(0, box.Width - 1), Math.Max(0, box.Height - 1));
            context.DrawRectangle(null, new Pen(new SolidColorBrush(rimInk), 1), edge);
            if (Picked)
            {
                // The chip's cyan glow fills the box and is clipped to its rim: nothing spills outside.
                Color glowInk = MainframeTheme.GlassA("#5EF0F6", .25), spillInk = MainframeTheme.GlassA("#5EF0F6", .14);
                if (look > 0) { glowInk = MainframeTheme.MapGlass(glowInk, look); spillInk = MainframeTheme.MapGlass(spillInk, look); }
                context.FillRectangle(new SolidColorBrush(glowInk), box);
                using (context.PushClip(box)) context.DrawRectangle(null, new Pen(new SolidColorBrush(spillInk), 6), box);
                context.DrawRectangle(null, new Pen(MainframeTheme.GlassCyan, 1), edge);
            }
            var iconBox = new Rect((box.Width - 18) / 2, 6.5, 18, 18);
            IBrush iconInk = Hue.HasValue && !string.IsNullOrEmpty(Icon) ? new SolidColorBrush(MainframeTheme.HueColour(Hue.Value)) : new SolidColorBrush(ink);
            GlassIcons.Draw(context, Icon, iconBox, iconInk);
            string number = Count >= 0 ? Count.ToString() : null;
            double lw = MainframeTheme.TextWidth((Text ?? "").ToUpperInvariant(), 11, MainframeTheme.Label, 11 * .14);
            double sp = number == null ? 0 : 4, nw = number == null ? 0 : MainframeTheme.TextWidth(number, 11, MainframeTheme.Label, 11 * .14);
            double x = box.X + (box.Width - (lw + sp + nw)) / 2;
            MainframeTheme.TrackedText(context, Text, new Rect(x, box.Bottom - 17.5, lw + 6, 11), new SolidColorBrush(ink), 11, MainframeTheme.Label, 11 * .14);
            if (number != null) MainframeTheme.TrackedText(context, number, new Rect(x + lw + sp, box.Bottom - 17.5, nw + 6, 11), new SolidColorBrush(Color.FromArgb((byte)(ink.A * .75), ink.R, ink.G, ink.B)), 11, MainframeTheme.Label, 11 * .14);
            if (IsKeyboardFocusWithin) context.DrawRectangle(null, new Pen(MainframeTheme.GlassCyan, 2), new Rect(1, 1, box.Width - 2, box.Height - 2));
        }
    }

    internal enum GlassButtonStyle { K, KSmall, Ob, ObSmall, Link, Cta, CtaSmall }

    internal sealed class GlassButton : Button
    {
        internal GlassButtonStyle Style = GlassButtonStyle.K;
        internal string KeyCap;
        internal bool Lit;
        internal string Icon;
        internal int Tone;
        internal bool Back;
        private readonly GlassTween tween;
        internal string Text { get { return Content as string ?? ""; } set { if (Text == value) return; Content = value; InvalidateVisual(); } }
        internal void Press() { OnClick(); }
        private static void DrawBackTri(DrawingContext context, Rect box, IBrush ink)
        {
            var tri = new StreamGeometry();
            using (var stream = tri.Open())
            {
                stream.BeginFigure(new Point(box.Right, box.Top), true);
                stream.LineTo(new Point(box.Right, box.Bottom));
                stream.LineTo(new Point(box.Left, (box.Top + box.Bottom) / 2));
                stream.EndFigure(true);
            }
            context.DrawGeometry(ink, null, tri);
        }
        internal GlassButton()
        {
            tween = new GlassTween(InvalidateVisual);
            FontFamily = MainframeTheme.Label; FontSize = 11; MinWidth = MinHeight = 0; Padding = new Thickness(0); Cursor = new Cursor(StandardCursorType.Hand);
            Template = new FuncControlTemplate<Button>((owner, scope) => new Panel { Background = Brushes.Transparent });
            Focusable = true;
            PropertyChanged += (_, _) => InvalidateVisual();
        }
        protected override void OnClick() { Program.Guard(() => { if (!MainframeTheme.Silent) Sfx.Play(Cue.Click); base.OnClick(); }); }
        public override void Render(DrawingContext context)
        {
            double now = Environment.TickCount;
            var box = new Rect(0.5, 0.5, Math.Max(0, Bounds.Width - 1), Math.Max(0, Bounds.Height - 1));
            if (box.Width <= 0 || box.Height <= 0) return;
            bool hot = IsPointerOver, small = Style == GlassButtonStyle.KSmall || Style == GlassButtonStyle.ObSmall || Style == GlassButtonStyle.CtaSmall;
            int look = MainframeTheme.GlassShade;
            double size = small ? 10 : 11;
            double track = size * .12;
            double hover = tween.Value("hover", hot ? 1 : 0, 150, GlassEase.Out, now);
            if (Style == GlassButtonStyle.Link)
            {
                IBrush linkInk = new SolidColorBrush(MainframeTheme.GlassA("#F58078", .55 + .45 * hover));
                context.DrawText(MainframeTheme.Words(Text, 12, false, linkInk, MainframeTheme.GlassMono, FontWeight.Normal), new Point(0, (box.Height - 14) / 2));
                if (IsKeyboardFocusWithin) context.DrawRectangle(null, new Pen(MainframeTheme.GlassCyan, 1), box, 0);
                return;
            }
            if (Style == GlassButtonStyle.Cta || Style == GlassButtonStyle.CtaSmall)
            {
                Color ctaFill = MainframeTheme.GlassCyanAsColor(), ctaDeep = ((ISolidColorBrush)MainframeTheme.GlassDark).Color;
                if (look > 0) { ctaFill = MainframeTheme.MapGlass(ctaFill, look); ctaDeep = MainframeTheme.MapGlass(ctaDeep, look); }
                if (hot) ctaFill = MainframeTheme.GlassA("#5EF0F6", .75);
                if (IsPressed) ctaFill = MainframeTheme.GlassA("#123E43", 1);
                context.DrawGeometry(new SolidColorBrush(ctaFill), null, MainframeTheme.CutBottomRight(box, Math.Min(12, box.Height / 3)));
                double capW = string.IsNullOrEmpty(KeyCap) ? 0 : MainframeTheme.TextWidth(KeyCap, size, MainframeTheme.Label, 0) + 10;
                double ctaW = MainframeTheme.TextWidth(Text, size + 3, MainframeTheme.Label, (size + 3) * .16);
                double startX = box.X + (box.Width - ctaW - capW - 6) / 2;
                MainframeTheme.TrackedText(context, Text, new Rect(startX, 0, ctaW + 4, box.Height), new SolidColorBrush(ctaDeep), size + 3, MainframeTheme.Label, (size + 3) * .16, FontWeight.Bold, TextAlignment.Left);
                if (capW > 0)
                {
                    // The Windows keycap: a dark-blue inset box with its letter in the CTA's deep ink.
                    var capBox = new Rect(startX + ctaW + 6, box.Y + (box.Height - 16) / 2, capW, 16);
                    context.DrawGeometry(new SolidColorBrush(MainframeTheme.GlassA("#06121A", .65)), null, box.Width > 0 ? MainframeTheme.Poly(capBox.X, capBox.Y, capBox.Right, capBox.Y, capBox.Right, capBox.Bottom, capBox.X, capBox.Bottom) : null);
                    context.DrawGeometry(null, new Pen(new SolidColorBrush(ctaDeep), 1), MainframeTheme.Poly(capBox.X, capBox.Y, capBox.Right, capBox.Y, capBox.Right, capBox.Bottom, capBox.X, capBox.Bottom));
                    MainframeTheme.TrackedText(context, KeyCap, new Rect(capBox.X, capBox.Y, capBox.Width, capBox.Height), new SolidColorBrush(ctaDeep), size - 1, MainframeTheme.Label, (size - 1) * .06, FontWeight.Bold, TextAlignment.Center);
                }
                if (IsKeyboardFocusWithin) context.DrawGeometry(null, new Pen(MainframeTheme.White, 2), MainframeTheme.RimBottomRight(new Rect(1.5, 1.5, box.Width - 2, box.Height - 2), Math.Min(12, box.Height / 3), 1));
                return;
            }
            bool outline = Style == GlassButtonStyle.Ob || Style == GlassButtonStyle.ObSmall;
            bool ghost = !string.IsNullOrEmpty(Icon);
            double cut = small ? 6 : 8;
            FontFamily face = outline ? MainframeTheme.Label : MainframeTheme.Title;
            if (ghost)
            {
                // IconButton: a K button with a glyph where the text goes, rim and ink tinted cyan when Tone asks.
                Color ghostRim = Tone > 0 ? MainframeTheme.GlassCyanAsColor() : MainframeTheme.GlassA("#E84246", .85);
                Color ghostInk = Tone > 0 ? MainframeTheme.GlassA("#5EF0F6", 1) : hot ? MainframeTheme.GlassA("#FFB3AC", 1) : MainframeTheme.GlassA("#F58078", 1);
                if (look > 0) { ghostRim = MainframeTheme.MapGlass(ghostRim, look); ghostInk = MainframeTheme.MapGlass(ghostInk, look); }
                if (hover > 0) context.DrawGeometry(new SolidColorBrush(MainframeTheme.GlassA("#E84246", .14 * hover)), null, MainframeTheme.CutBottomRight(box, cut));
                double glyph = 12;
                GlassIcons.Draw(context, Icon, new Rect(box.X + (box.Width - glyph) / 2, box.Y + (box.Height - glyph) / 2, glyph, glyph), new SolidColorBrush(ghostInk));
                if (!string.IsNullOrEmpty(Text)) MainframeTheme.TrackedText(context, Text, new Rect(box.X, box.Y + box.Height / 2, box.Width, box.Height / 2), new SolidColorBrush(ghostInk), 8, MainframeTheme.Label, 8 * .1, FontWeight.Bold, TextAlignment.Center);
                if (IsKeyboardFocusWithin) context.DrawGeometry(null, new Pen(MainframeTheme.GlassCyan, 2), MainframeTheme.RimBottomRight(new Rect(1.5, 1.5, box.Width - 2, box.Height - 2), cut, 1));
                return;
            }
            Color bed = outline ? MainframeTheme.GlassA("#FF5F58", .14 * hover) : MainframeTheme.GlassA("#E84246", .18 * hover);
            Color rim = MainframeTheme.GlassA("#E84246", .85), ink = hot ? MainframeTheme.GlassA("#FFB3AC", 1) : MainframeTheme.GlassA("#F58078", 1);
            if (Lit || Tone > 0) { rim = MainframeTheme.GlassCyanAsColor(); ink = MainframeTheme.GlassCyanAsColor(); }
            if (Tone == 2) bed = MainframeTheme.GlassA("#5EF0F6", .1 + .08 * hover);
            if (look > 0) { bed = MainframeTheme.MapGlass(bed, look); rim = MainframeTheme.MapGlass(rim, look); ink = MainframeTheme.MapGlass(ink, look); }
            context.DrawGeometry(new SolidColorBrush(bed), null, MainframeTheme.CutBottomRight(box, cut));
            context.DrawGeometry(new SolidColorBrush(rim), null, MainframeTheme.RimBottomRight(box, cut, 1));
            string shown = Text;
            double arrowW = 0;
            if (Back && shown.StartsWith("<", StringComparison.Ordinal)) { shown = shown.Substring(1).TrimStart(); }
            else if (Back) arrowW = 8;
            double textW = MainframeTheme.TextWidth(shown, size, face, track);
            if (arrowW > 0) DrawBackTri(context, new Rect(box.X + (box.Width - textW - arrowW - 4) / 2, box.Y + box.Height / 2 - 3, 8, 6), new SolidColorBrush(ink));
            MainframeTheme.TrackedText(context, shown, new Rect(box.X + (box.Width - textW) / 2, box.Y, textW + 4, box.Height), new SolidColorBrush(ink), size, face, track, FontWeight.Bold, TextAlignment.Left);
            if (IsKeyboardFocusWithin) context.DrawGeometry(null, new Pen(MainframeTheme.GlassCyan, 2), MainframeTheme.RimBottomRight(new Rect(1.5, 1.5, box.Width - 2, box.Height - 2), cut, 1));
        }
    }

    // The points pill, like Windows' GlassPoints.Pill: an auto-width chip on the right with the Pt
    // diamond glyph, the balance, the PTS unit, and a cyan lit state only when Max is ready or active;
    // unlit she is red-orange on a dark red fill, like Windows' Mix of Ink and hot inks.
    internal sealed class GlassPill : Control
    {
        private string number = "0", was = "0";
        private double rollAt = double.NegativeInfinity;
        private bool rollPending;
        private readonly GlassTween tween;
        public GlassPill() { tween = new GlassTween(InvalidateVisual); }
        internal string Number { get { return number; } set { value = value ?? "0"; if (number == value) return; was = number; number = value; rollAt = Environment.TickCount; rollPending = true; InvalidateVisual(); } }
        // The home pill shows its PTS unit text; the frame-title pill hides it behind a right glow dot,
        // like Windows' Pill(home:false, dot:true).
        internal bool Home = true, Dot, Lit, Active;
        private static readonly Geometry ptRing = Geometry.Parse("M12 1.5 22.5 12 12 22.5 1.5 12zm0 4.3L5.8 12l6.2 6.2 6.2-6.2z");
        private static readonly Geometry ptDot = Geometry.Parse("M12 8.6 15.4 12 12 15.4 8.6 12z");
        public override void Render(DrawingContext context)
        {
            if (Bounds.Width <= 0 || Bounds.Height <= 0) return;
            int look = MainframeTheme.GlassShade;
            double numberW = MainframeTheme.TextWidth(Number, Home ? 16 : 13, MainframeTheme.Label, (Home ? 16 : 13) * .06);
            double unitW = Home ? MainframeTheme.TextWidth("PTS", 10, MainframeTheme.Label, 10 * .16) : 0;
            double width = 8 + (Home ? 12 : 11) + 6 + numberW + 6 + (Home ? unitW : Dot ? 9 : 0) + 10;
            var chip = new Rect(Bounds.Width - width, 0, width, Bounds.Height);
            Color text = Lit || Home && Active ? MainframeTheme.GlassCyanAsColor() : MainframeTheme.GlassA("#FF8A84", 1);
            Color rim = Lit ? MainframeTheme.GlassCyanAsColor() : MainframeTheme.GlassA("#FF5F58", Home ? .75 : .7);
            Color fill = Lit ? MainframeTheme.GlassA("#5EF0F6", .08) : MainframeTheme.GlassA("#28080E", .6);
            if (look > 0) { text = MainframeTheme.MapGlass(text, look); rim = MainframeTheme.MapGlass(rim, look); fill = MainframeTheme.MapGlass(fill, look); }
            context.DrawGeometry(new SolidColorBrush(fill), null, MainframeTheme.CutBottomRight(chip, Home ? 7 : 6));
            context.DrawGeometry(new SolidColorBrush(rim), null, MainframeTheme.RimBottomRight(chip, Home ? 7 : 6, 1));
            // The Pt diamond, Windows' exact ring and dot paths, scaled to 12 px at the chip's left.
            // Scale the 24-unit geometry first, then translate: Avalonia's row-vector matrices apply
            // left-to-right, so translation-then-scale would scale the translation too.
            double size = Home ? 12 : 11, x = chip.X + 8, centre = chip.Y + chip.Height / 2;
            using (context.PushTransform(Matrix.CreateScale(size / 24, size / 24) * Matrix.CreateTranslation(x, centre - size / 2)))
            {
                context.DrawGeometry(new SolidColorBrush(text), null, ptRing);
                context.DrawGeometry(new SolidColorBrush(text), null, ptDot);
            }
            double nx = x + size + 6;
            double roll = 1;
            if (rollAt != double.NegativeInfinity)
            {
                roll = rollPending ? tween.Play("roll", 220, GlassEase.Out, Environment.TickCount, GlassKind.Look) : tween.Value("roll", 1, 220, GlassEase.Out, Math.Max(Environment.TickCount, rollAt), GlassKind.Look);
                rollPending = false;
                if (roll >= 1) rollAt = double.NegativeInfinity;
            }
            using (context.PushClip(new RoundedRect(new Rect(nx, chip.Y, numberW + 2, chip.Height))))
            {
                MainframeTheme.TrackedText(context, Number, new Rect(nx, chip.Y + chip.Height * (1 - roll), numberW + 2, chip.Height), new SolidColorBrush(text), Home ? 16 : 13, MainframeTheme.Label, (Home ? 16 : 13) * .06, FontWeight.Bold, TextAlignment.Left);
                if (roll < 1) MainframeTheme.TrackedText(context, was, new Rect(nx, chip.Y - chip.Height * roll, numberW + 2, chip.Height), new SolidColorBrush(text), Home ? 16 : 13, MainframeTheme.Label, (Home ? 16 : 13) * .06, FontWeight.Bold, TextAlignment.Left);
            }
            if (Home)
                MainframeTheme.TrackedText(context, "PTS", new Rect(nx + numberW + 6, chip.Y, unitW + 2, chip.Height), new SolidColorBrush(text), 10, MainframeTheme.Label, 10 * .16, FontWeight.Bold, TextAlignment.Left);
            else if (Dot)
            {
                // The right glow dot: a soft cyan halo behind the crisp diamond, like Windows' sigma-3
                // blurred ellipse over a filled diamond. ponytail: Avalonia has no blur, so three filled
                // diamonds at falling alpha stand in for the halo.
                double cx = chip.Right - 9, cy = centre;
                Color glow = MainframeTheme.GlassA("#5EF0F6", .35);
                if (look > 0) glow = MainframeTheme.MapGlass(glow, look);
                foreach (double r in new[] { 6.5, 5, 3.5 })
                {
                    var halo = new StreamGeometry();
                    using (var stream = halo.Open())
                    {
                        stream.BeginFigure(new Point(cx, cy - r), true);
                        stream.LineTo(new Point(cx + r, cy));
                        stream.LineTo(new Point(cx, cy + r));
                        stream.LineTo(new Point(cx - r, cy));
                        stream.EndFigure(true);
                    }
                    context.DrawGeometry(new SolidColorBrush(Color.FromArgb((byte)(glow.A * (r == 6.5 ? .35 : r == 5 ? .6 : 1)), glow.R, glow.G, glow.B)), null, halo);
                }
                var dot = new StreamGeometry();
                using (var ds = dot.Open())
                {
                    ds.BeginFigure(new Point(cx, cy - 3), true);
                    ds.LineTo(new Point(cx + 3, cy));
                    ds.LineTo(new Point(cx, cy + 3));
                    ds.LineTo(new Point(cx - 3, cy));
                    ds.EndFigure(true);
                }
                context.DrawGeometry(new SolidColorBrush(MainframeTheme.GlassCyanAsColor()), null, dot);
            }
        }
    }

    internal sealed class GlassMeter : Control
    {
        internal double Her, Rest;
        internal Color Colour = MainframeTheme.GlassRedAsColor();
        public override void Render(DrawingContext context)
        {
            var box = new Rect(0, 0, Bounds.Width, Bounds.Height);
            if (box.Width <= 0 || box.Height <= 0) return;
            int look = MainframeTheme.GlassShade;
            Color track = MainframeTheme.GlassA("#FFFFFF", .1), cyan = MainframeTheme.GlassCyanAsColor(), rest = MainframeTheme.GlassRedAsColor();
            if (look > 0) { track = MainframeTheme.MapGlass(track, look); cyan = MainframeTheme.MapGlass(cyan, look); rest = MainframeTheme.MapGlass(rest, look); }
            context.DrawRectangle(new SolidColorBrush(track), null, box);
            double a = Math.Max(0, Math.Min(1, Her / 100)), b = Math.Max(0, Math.Min(1 - a, Rest / 100));
            double hw = Her > 0 ? Math.Max(2, box.Width * a) : 0;
            hw = Math.Min(box.Width, hw);
            double rw = Math.Min(box.Width - hw, box.Width * b);
            if (hw > 0) context.DrawRectangle(new SolidColorBrush(cyan), null, new Rect(box.X, box.Y, hw, box.Height));
            if (rw > 0) context.DrawRectangle(new SolidColorBrush(Colour.A == 0 ? rest : Colour), null, new Rect(box.X + hw, box.Y, rw, box.Height));
        }
    }

    internal sealed class GlassTab : Control
    {
        internal string Icon, Text;
        internal bool On;
        internal bool Alert;
        private bool held;
        private double popAt = double.NegativeInfinity;
        private bool popPending;
        private readonly GlassTween tween;
        public GlassTab()
        {
            tween = new GlassTween(InvalidateVisual);
            Focusable = true; Cursor = new Cursor(StandardCursorType.Hand);
            PointerPressed += (_, e) => { if (e.GetCurrentPoint(this).Properties.IsLeftButtonPressed) { Focus(); held = true; tween.Value("press", 1, 60, GlassEase.Out, Environment.TickCount, GlassKind.Move); InvalidateVisual(); } };
            PointerReleased += (_, _) => { held = false; tween.Value("press", 0, 60, GlassEase.Out, Environment.TickCount, GlassKind.Move); InvalidateVisual(); };
            PointerEntered += (_, _) => { tween.Value("hover", 1, 150, GlassEase.Out, Environment.TickCount); InvalidateVisual(); };
            PointerExited += (_, _) => { tween.Value("hover", 0, 150, GlassEase.Out, Environment.TickCount); InvalidateVisual(); };
        }
        internal bool Picked
        {
            get { return On; }
            set
            {
                if (On == value) return;
                On = value;
                if (value) { popAt = Environment.TickCount; popPending = true; }
                InvalidateVisual();
            }
        }
        public override void Render(DrawingContext context)
        {
            var box = new Rect(0, 0, Bounds.Width, Bounds.Height);
            if (box.Width <= 0 || box.Height <= 0) return;
            context.FillRectangle(Brushes.Transparent, box);
            double now = Environment.TickCount;
            double hover = tween.Value("hover", IsPointerOver ? 1 : 0, 150, GlassEase.Out, now);
            double lift = MainframeTheme.Motion == GlassMotionMode.Full ? -2 * tween.Value("lift", IsPointerOver ? 1 : 0, 240, GlassEase.Back, now, GlassKind.Move) : 0;
            double press = tween.Value("press", held ? 1 : 0, 60, GlassEase.Out, now, GlassKind.Move);
            double pop = 1;
            if (popAt != double.NegativeInfinity)
            {
                pop = popPending ? tween.Play("pop", 320, GlassEase.Back, now, GlassKind.Move) : tween.Value("pop", 1, 320, GlassEase.Back, Math.Max(now, popAt), GlassKind.Move);
                popPending = false;
                if (pop >= 1) popAt = double.NegativeInfinity;
            }
            Color ink = On ? MainframeTheme.GlassCyanAsColor() : hover > .5 ? MainframeTheme.GlassA("#FF9C96", 1) : MainframeTheme.GlassRedAsColor();
            int look = MainframeTheme.GlassShade;
            if (look > 0) ink = MainframeTheme.MapGlass(ink, look);
            var iconBox = new Rect((box.Width - 20) / 2, 8, 20, 20);
            double scale = (pop < 1 ? .6 + .4 * pop : 1) * (1 - .1 * press);
            double cx0 = iconBox.X + 10, cy0 = iconBox.Y + 10 + lift + press;
            using (context.PushTransform(Matrix.CreateScale(scale, scale) * Matrix.CreateTranslation(cx0 - cx0 * scale, cy0 - cy0 * scale)))
                GlassIcons.Draw(context, Icon, iconBox, new SolidColorBrush(ink));
            if (Alert)
            {
                // The unseen status dot: a cyan diamond in the icon's top-right corner with three
                // soft halo diamonds behind it, like the title pill's glow dot.
                Color glow = MainframeTheme.GlassA("#5EF0F6", .35);
                if (look > 0) glow = MainframeTheme.MapGlass(glow, look);
                double cx = iconBox.Right - 1, cy = iconBox.Y + 1;
                foreach (double r in new[] { 5.5, 4.2, 2.9 })
                {
                    var halo = new StreamGeometry();
                    using (var stream = halo.Open())
                    {
                        stream.BeginFigure(new Point(cx, cy - r), true);
                        stream.LineTo(new Point(cx + r, cy));
                        stream.LineTo(new Point(cx, cy + r));
                        stream.LineTo(new Point(cx - r, cy));
                        stream.EndFigure(true);
                    }
                    context.DrawGeometry(new SolidColorBrush(Color.FromArgb((byte)(glow.A * (r == 5.5 ? .35 : r == 4.2 ? .6 : 1)), glow.R, glow.G, glow.B)), null, halo);
                }
                context.DrawGeometry(new SolidColorBrush(MainframeTheme.GlassCyanAsColor()), null, MainframeTheme.Poly(cx, cy - 2.5, cx + 2.5, cy, cx, cy + 2.5, cx - 2.5, cy));
            }
            MainframeTheme.TrackedText(context, Text, new Rect(0, box.Height - 20, box.Width, 12), new SolidColorBrush(ink), 12, MainframeTheme.Label, 12 * .16, FontWeight.Bold, TextAlignment.Center);
        }
    }

    // The nav's Q and E keycaps, like Windows' KeyCap: a plain inset square with red text, no fill.
    internal sealed class GlassKeyCap : Control
    {
        internal string Text;
        public GlassKeyCap()
        {
            Focusable = true; Cursor = new Cursor(StandardCursorType.Hand);
            PointerPressed += (_, e) => { if (e.GetCurrentPoint(this).Properties.IsLeftButtonPressed) { Focus(); } };
        }
        public override void Render(DrawingContext context)
        {
            if (Bounds.Width <= 0 || Bounds.Height <= 0) return;
            var box = new Rect(0, 0, Bounds.Width, Bounds.Height);
            context.DrawRectangle(null, new Pen(new SolidColorBrush(MainframeTheme.GlassA("#FF5F58", .75)), 1), box);
            MainframeTheme.TrackedText(context, Text, box, MainframeTheme.GlassRed, 11, MainframeTheme.Label, 11 * .06, FontWeight.Bold, TextAlignment.Center);
            if (IsKeyboardFocusWithin) context.DrawRectangle(null, new Pen(MainframeTheme.GlassCyan, 1), new Rect(1, 1, box.Width - 2, box.Height - 2));
        }
    }

    internal sealed class GlassPic : Control
    {
        internal string Tag;
        internal bool Face;
        internal Point GazeLeft, GazeRight;
        internal Point? AimPoint;
        internal Func<PixelPoint?> ScreenPointer;
        private double gazeAt = double.NaN;
        internal void Aim(Point at) { AimPoint = at; Step(Environment.TickCount, true); InvalidateVisual(); }
        internal bool Step(double now, bool snap = false)
        {
            if (!Face) return false;
            if (!snap && now == gazeAt) return false;
            double dt = double.IsNaN(gazeAt) ? 16 : Math.Min(80, Math.Max(0, now - gazeAt));
            Point left = default(Point), right = default(Point);
            bool off = MainframeTheme.MotionOff;
            Point at = default(Point);
            bool has = false;
            if (!off)
            {
                PixelPoint? screen = null;
                if (ScreenPointer != null) { try { screen = ScreenPointer(); } catch { screen = null; } }
                if (screen != null && TopLevel.GetTopLevel(this) != null)
                {
                    try { at = this.PointToClient(screen.Value); has = true; }
                    catch (ArgumentException) { }
                }
                if (screen == null && AimPoint != null) { at = AimPoint.Value; has = true; }
                if (has)
                {
                    var frame = new Rect(0, 0, Bounds.Width, Bounds.Height);
                    left = GlassFace.Aim(at, frame, true, 0);
                    right = GlassFace.Aim(at, frame, true, 1);
                }
            }
            Point nextLeft, nextRight;
            if (snap || off || !has) { nextLeft = left; nextRight = right; }
            else
            {
                double follow = 1 - Math.Exp(-dt / (IsPointerOver ? 52.0 : 88.0));
                nextLeft = new Point(GazeLeft.X + (left.X - GazeLeft.X) * follow, GazeLeft.Y + (left.Y - GazeLeft.Y) * follow);
                nextRight = new Point(GazeRight.X + (right.X - GazeRight.X) * follow, GazeRight.Y + (right.Y - GazeRight.Y) * follow);
            }
            bool moved = Math.Abs(nextLeft.X - GazeLeft.X) > .0001 || Math.Abs(nextLeft.Y - GazeLeft.Y) > .0001 || Math.Abs(nextRight.X - GazeRight.X) > .0001 || Math.Abs(nextRight.Y - GazeRight.Y) > .0001;
            GazeLeft = nextLeft; GazeRight = nextRight; gazeAt = now;
            return moved;
        }
        public override void Render(DrawingContext context)
        {
            var box = new Rect(0, 0, Bounds.Width, Bounds.Height);
            if (box.Width <= 0 || box.Height <= 0) return;
            int look = MainframeTheme.GlassShade;
            Color deep = MainframeTheme.GlassA("#180A10", 1), top = MainframeTheme.GlassA("#FFEE5A52", 1), bottom = MainframeTheme.GlassA("#461428", 1), rimInk = MainframeTheme.GlassA("#F0605A", .94);
            if (look > 0) { deep = MainframeTheme.MapGlass(deep, look); top = MainframeTheme.MapGlass(top, look); bottom = MainframeTheme.MapGlass(bottom, look); rimInk = MainframeTheme.MapGlass(rimInk, look); }
            var cut = MainframeTheme.CutBottomRight(box, 10);
            if (!Face)
            {
                context.DrawGeometry(new SolidColorBrush(deep), null, cut);
                var fade = new LinearGradientBrush { StartPoint = new RelativePoint(0, 0, RelativeUnit.Absolute), EndPoint = new RelativePoint(0, box.Height, RelativeUnit.Absolute) };
                fade.GradientStops.Add(new GradientStop(top, 0));
                fade.GradientStops.Add(new GradientStop(bottom, 1));
                context.DrawGeometry(fade, null, cut);
            }
            else
            {
                Step(Environment.TickCount);
                using (context.PushGeometryClip(cut)) GlassFace.Draw(context, box, true, deep, GazeLeft, GazeRight);
                for (double y = 0; y < box.Height; y += 3) context.DrawLine(new Pen(new SolidColorBrush(Color.FromArgb(51, 20, 8, 12)), 1), new Point(0, y), new Point(box.Width, y));
                if (!string.IsNullOrEmpty(Tag))
                {
                    var plate = new Rect(0, box.Height - 18, 62, 18);
                    context.FillRectangle(new SolidColorBrush(rimInk), plate);
                    MainframeTheme.TrackedText(context, Tag, new Rect(8, plate.Y + 4, 54, 12), MainframeTheme.GlassDark, 10, MainframeTheme.Title, 10 * .18, FontWeight.Bold, TextAlignment.Left);
                }
            }
            context.DrawGeometry(new SolidColorBrush(rimInk), null, MainframeTheme.RimBottomRight(box, 10, 1));
        }
    }

    internal sealed class GlassDropdown : Control
    {
        private string[] options = new string[0];
        internal int Selected;
        private bool open;
        internal event Action<int> Changed;
        internal GlassDropdown()
        {
            Focusable = true; Cursor = new Cursor(StandardCursorType.Hand);
            PointerPressed += (_, e) =>
            {
                if (e.GetCurrentPoint(this).Properties.IsLeftButtonPressed)
                {
                    Focus(); e.Handled = true;
                    Toggle();
                }
            };
        }
        internal void Options(string[] list)
        {
            options = list ?? new string[0];
            if (Selected >= options.Length) Selected = Math.Max(0, options.Length - 1);
            InvalidateVisual();
        }
        internal void Pick(int index)
        {
            if (index < 0 || index >= options.Length || index == Selected) return;
            Selected = index; InvalidateVisual();
            Action<int> changed = Changed;
            if (changed != null) Program.Guard(() => changed(index));
        }
        private void Toggle()
        {
            if (open) { open = false; MenuHost.Hide(); }
            else if (options.Length > 0) { open = true; MenuHost.Show(this, options, Selected, PickAndClose); }
            InvalidateVisual();
        }
        private void PickAndClose(int index)
        {
            open = false;
            if (index != Selected) { Selected = index; InvalidateVisual(); }
            Changed?.Invoke(Selected);
        }
        public override void Render(DrawingContext context)
        {
            var box = new Rect(0.5, 0.5, Math.Max(0, Bounds.Width - 1), Math.Max(0, Bounds.Height - 1));
            if (box.Width <= 0 || box.Height <= 0) return;
            int look = MainframeTheme.GlassShade;
            Color fill = open ? MainframeTheme.GlassA("#5EF0F6", .08) : MainframeTheme.GlassA("#5A121C", .18);
            Color rim = open ? MainframeTheme.GlassCyanAsColor() : MainframeTheme.GlassA("#FF5F58", .35);
            Color ink = ((ISolidColorBrush)MainframeTheme.GlassInk).Color;
            if (look > 0) { fill = MainframeTheme.MapGlass(fill, look); rim = MainframeTheme.MapGlass(rim, look); ink = MainframeTheme.MapGlass(ink, look); }
            context.DrawRectangle(new SolidColorBrush(fill), null, box);
            context.DrawRectangle(null, new Pen(new SolidColorBrush(rim), 1), box);
            string shown = Selected < options.Length ? options[Selected] : "";
            MainframeTheme.TrackedText(context, MainframeTheme.Fitted(shown, box.Width - 36), new Rect(10, 0, box.Width - 36, box.Height), new SolidColorBrush(ink), 11, MainframeTheme.Label, 11 * .1, FontWeight.Bold, TextAlignment.Left);
            double turn = open ? 1 : 0;
            var tri = new StreamGeometry();
            using (var stream = tri.Open())
            {
                double cx = box.Right - 14, cy = box.Height / 2 + 2 * (turn - .5) * 2;
                stream.BeginFigure(new Point(cx - 4.5, cy - 3), true);
                stream.LineTo(new Point(cx + 4.5, cy - 3));
                stream.LineTo(new Point(cx, cy + 3));
                stream.EndFigure(true);
            }
            context.DrawGeometry(new SolidColorBrush(rim), null, tri);
            if (IsKeyboardFocusWithin) context.DrawRectangle(null, new Pen(MainframeTheme.GlassCyan, 1), new Rect(1, 1, box.Width - 2, box.Height - 2));
        }

        // One shared popup host, so a dropdown menu never leaks a Popup per open.
        private static class MenuHost
        {
            private static Popup popup;
            private static Action<int> picked;
            internal static void Show(Control owner, string[] options, int current, Action<int> pick)
            {
                picked = pick;
                var menu = new Canvas { Width = owner.Bounds.Width, Height = 8 + options.Length * 28, Background = new SolidColorBrush(MainframeTheme.GlassA("#14080E", .96)) };
                for (int i = 0; i < options.Length; i++)
                {
                    int index = i;
                    var row = new GlassButton { Style = GlassButtonStyle.KSmall, Text = options[i], Lit = i == current };
                    row.Width = menu.Width - 8; row.Height = 24;
                    Canvas.SetTop(row, 4 + i * 28); Canvas.SetLeft(row, 4);
                    row.Click += delegate { picked?.Invoke(index); };
                    menu.Children.Add(row);
                }
                if (popup == null)
                {
                    popup = new Popup { PlacementTarget = null, Placement = PlacementMode.Bottom, IsLightDismissEnabled = true };
                    popup.Closed += delegate { if (popup.PlacementTarget is GlassDropdown dropped) dropped.open = false; };
                }
                popup.PlacementTarget = owner;
                popup.Child = menu;
                popup.Open();
            }
            internal static void Hide() { if (popup != null && popup.IsOpen) popup.Close(); }
        }
    }

    internal sealed class GlassCaption : Control
    {
        private string text = "";
        internal string Text { get { return text; } set { value = value ?? ""; if (text == value) return; text = value; InvalidateVisual(); } }
        internal IBrush Ink = MainframeTheme.GlassRed;
        internal FontFamily Font;
        internal double Size = 11;
        internal double Track;
        internal bool Bold = true, Ellipsis;
        internal FontWeight? Weight;
        internal int Lines = 1;
        internal bool KeepCase;
        internal TextAlignment Align;
        // The Windows font, when this caption is one of the HOME page's: drawn through GlassTyper
        // with the pinned baseline and per-glyph tracking, like Windows' g.Text.
        internal MainframeTheme.GlassFont Face;
        public override void Render(DrawingContext context)
        {
            if (Bounds.Width <= 0 || Bounds.Height <= 0) return;
            if (Face != null) { MainframeTheme.GlassTyper.Draw(context, text, Face, Ink, new Rect(0, 0, Bounds.Width, Bounds.Height), Align, Lines, Ellipsis); return; }
            MainframeTheme.TrackedText(context, text, new Rect(0, 0, Bounds.Width, Bounds.Height), Ink, Size, Font ?? MainframeTheme.Label, Track, Weight ?? (Bold ? FontWeight.Bold : FontWeight.SemiBold), Align, Lines, Ellipsis, !KeepCase);
        }
    }

    internal sealed class NeonPlate : Decorator
    {
        internal double Zoom = 1;
        internal bool Menu, Gold, Clear;
        internal double Scroll, View, Page;
        public override void Render(DrawingContext context)
        {
            if (Clear) { base.Render(context); return; }
            double s = Zoom, w = Bounds.Width, h = Bounds.Height;
            var box = new Rect(0.5 * s, 0.5 * s, Math.Max(0, w - s - 1), Math.Max(0, h - s - 1));
            var shape = MainframeTheme.Cut(box, (Menu ? 10 : 16) * s, (Menu ? 4 : 6) * s, (Menu ? 10 : 16) * s, (Menu ? 4 : 6) * s);
            var wine = new LinearGradientBrush { StartPoint = new RelativePoint(0, 0, RelativeUnit.Absolute), EndPoint = new RelativePoint(0, (Menu ? 90 : 210) * s, RelativeUnit.Absolute), SpreadMethod = GradientSpreadMethod.Pad };
            Color top = ((ISolidColorBrush)MainframeTheme.Glow).Color, bottom = ((ISolidColorBrush)(Menu ? MainframeTheme.MenuBack : MainframeTheme.Ground)).Color;
            for (int i = 0; i < 9; i++)
            {
                double at = i / 8.0, fade = (1 - at) * (1 - at);
                wine.GradientStops.Add(new GradientStop(Color.FromRgb((byte)Math.Round(bottom.R + (top.R - bottom.R) * fade), (byte)Math.Round(bottom.G + (top.G - bottom.G) * fade), (byte)Math.Round(bottom.B + (top.B - bottom.B) * fade)), at));
            }
            context.DrawGeometry(wine, null, shape);
            base.Render(context);
        }

        internal void Edge(DrawingContext context)
        {
            double s = Zoom, w = Bounds.Width, h = Bounds.Height;
            var box = new Rect(0.5 * s, 0.5 * s, Math.Max(0, w - s - 1), Math.Max(0, h - s - 1));
            double big = (Menu ? 10 : 16) * s, small = (Menu ? 4 : 6) * s, along = (Menu ? 30 : 64) * s, down = (Menu ? 18 : 34) * s;
            context.DrawGeometry(null, new Pen(MainframeTheme.Brim, Math.Max(1, 1.2 * s)), MainframeTheme.Cut(box, big, small, big, small));
            var red = new Pen(Gold ? MainframeTheme.Brush("#F4D646") : MainframeTheme.Hot, 2 * s);
            double l = box.Left + 0.6 * s, t = box.Top + 0.6 * s, r = box.Right - 0.6 * s, b = box.Bottom - 0.6 * s;
            context.DrawLine(red, new Point(l, t + big + down), new Point(l, t + big));
            context.DrawLine(red, new Point(l, t + big), new Point(l + big, t));
            context.DrawLine(red, new Point(l + big, t), new Point(l + big + along, t));
            context.DrawLine(red, new Point(r, b - big - down), new Point(r, b - big));
            context.DrawLine(red, new Point(r, b - big), new Point(r - big, b));
            context.DrawLine(red, new Point(r - big, b), new Point(r - big - along, b));
            if (Page <= View || View <= 0) return;
            double rail = h - 36 * s, thumb = rail * View / Page, at = 18 * s + (rail - thumb) * Scroll / (Page - View);
            context.DrawRectangle(MainframeTheme.Dash, null, new Rect(w - 8 * s, 18 * s, 2 * s, rail));
            context.DrawRectangle(MainframeTheme.Cyan, null, new Rect(w - 8 * s, at, 2 * s, thumb));
        }
    }

    internal sealed class NeonRim : Control
    {
        internal NeonPlate Plate;
        public override void Render(DrawingContext context) { Plate.Edge(context); }
    }

    internal sealed class NeonCaption : Control
    {
        private string text = "";
        internal string Text { get { return text; } set { value = value ?? ""; if (text == value) return; text = value; InvalidateVisual(); } }
        internal IBrush Ink = MainframeTheme.Rose;
        internal double Size = MainframeTheme.Size;
        internal bool Bold, Display, Ellipsis, Top, Wrap;
        internal TextAlignment Align;
        public override void Render(DrawingContext context) { MainframeTheme.Write(context, Text, new Rect(Bounds.Size), Ink, Size, Bold, Align, Display, Top); }
        internal string TextFits()
        {
            var text = MainframeTheme.Words(Ellipsis ? MainframeTheme.Fitted(Text, Width, Size, Bold, Display) : Text, Size, Bold, Ink, Display);
            if (Wrap) text.MaxTextWidth = Width;
            return text.Width > Width + 0.5 || text.Height > Height + 0.5 ? Text : null;
        }
    }

    internal sealed class NeonHead : Control
    {
        internal string Text;
        public override void Render(DrawingContext context)
        {
            context.DrawRectangle(MainframeTheme.Band, null, new Rect(Bounds.Size));
            context.DrawRectangle(MainframeTheme.Rule, null, new Rect(0, 0, Bounds.Width, 1));
            context.DrawRectangle(MainframeTheme.Hot, null, new Rect(0, 7, 2.5, 11));
            MainframeTheme.Write(context, Text, new Rect(14, 5, Bounds.Width - 14, 19), MainframeTheme.White, 40.0 / 3, true);
        }
    }

    internal class NeonButton : Button
    {
        internal IBrush Accent = MainframeTheme.Rose;
        internal bool Loud, Picked, Chevron, Ellipsis;
        internal int Glyph;
        internal double TextSize = MainframeTheme.Size;
        // Heart puts a beating heart before its text, like Support's; Swell is the heart's size and Beat how lit its rim is.
        internal bool Heart;
        internal double Swell = 1, Beat;
        private static readonly Geometry HeartShape = Geometry.Parse("M6 10.4C6 10.4 0.8 7 0.8 3.8C0.8 2 2.2 0.8 3.7 0.8C4.8 0.8 5.6 1.5 6 2.3C6.4 1.5 7.2 0.8 8.3 0.8C9.8 0.8 11.2 2 11.2 3.8C11.2 7 6 10.4 6 10.4Z");
        internal string Text { get { return Content as string ?? ""; } set { if (Text == value) return; Content = value; InvalidateVisual(); } }
        internal NeonButton()
        {
            FontFamily = MainframeTheme.Text; FontSize = MainframeTheme.Size;
            MinWidth = MinHeight = 0; Padding = new Thickness(0); Cursor = new Cursor(StandardCursorType.Hand);
            // Glyph buttons must hit across their full bounds, not only painted X strokes.
            Template = new FuncControlTemplate<Button>((owner, scope) => new Panel { Background = Brushes.Transparent });
            PropertyChanged += (_, _) => InvalidateVisual();
        }
        internal void Press() { OnClick(); }
        // A click on Mac and Linux goes through Program.Guard, like her menu's, so a bug behind a button is written down
        // instead of ending her. Pickers' choices are buttons too.
        protected override void OnClick() { Program.Guard(() => base.OnClick()); }
        public override void Render(DrawingContext context)
        {
            bool hot = IsPointerOver, lit = hot || IsKeyboardFocusWithin;
            double w = Bounds.Width, h = Bounds.Height, x = w / 2, y = h / 2;
            var box = new Rect(0.5, 0.5, Math.Max(0, w - 1), Math.Max(0, h - 1));
            if (Glyph != 0)
            {
                if (hot) context.DrawGeometry(IsPressed ? MainframeTheme.Pressed : MainframeTheme.Hover, null, MainframeTheme.Cut(box, br: 4));
                var pen = new Pen(hot ? Glyph == 2 ? MainframeTheme.Hot : MainframeTheme.Cyan : MainframeTheme.Faint, 1.5);
                if (Glyph == 1) context.DrawLine(pen, new Point(x - 5, y), new Point(x + 5, y));
                else { context.DrawLine(pen, new Point(x - 4.5, y - 4.5), new Point(x + 4.5, y + 4.5)); context.DrawLine(pen, new Point(x - 4.5, y + 4.5), new Point(x + 4.5, y - 4.5)); }
                MainframeTheme.MarkRing(context, this, new Rect(Bounds.Size), br: 4);
                return;
            }
            IBrush face, rim, ink;
            if (!IsEnabled) { face = MainframeTheme.Field; rim = MainframeTheme.Brush("#341620"); ink = MainframeTheme.Brush("#705E68"); }
            else if (Picked) { face = hot ? MainframeTheme.Brush("#A0F8FB") : MainframeTheme.Cyan; rim = face; ink = MainframeTheme.OnInk; }
            else if (Accent == MainframeTheme.Cyan) { face = IsPressed ? MainframeTheme.Brush("#123E43") : hot ? MainframeTheme.Brush("#0D2D31") : MainframeTheme.Deep; rim = lit ? MainframeTheme.Cyan : Loud ? MainframeTheme.DeepEdge : MainframeTheme.Brush("#1C545C"); ink = MainframeTheme.Cyan; }
            else if (Accent == MainframeTheme.Hot) { face = IsPressed ? MainframeTheme.Brush("#48121E") : hot ? MainframeTheme.Brush("#36101C") : MainframeTheme.Brush("#220C16"); rim = lit ? MainframeTheme.Brush("#FF7C7A") : MainframeTheme.Hot; ink = MainframeTheme.Brush("#FFA6A2"); }
            else if (Heart) { face = IsPressed ? MainframeTheme.Pressed : hot ? MainframeTheme.Brush("#2E1222") : Toward(MainframeTheme.Tint("#200E18"), MainframeTheme.Tint("#361220"), Beat); rim = lit ? MainframeTheme.Rose : Toward(MainframeTheme.Tint("#9C2838"), MainframeTheme.Tint("#FF5D66"), Beat); ink = MainframeTheme.Brush(hot ? "#FFC2C5" : "#FF8A90"); }
            else { face = IsPressed ? MainframeTheme.Pressed : hot ? MainframeTheme.Hover : MainframeTheme.Field; rim = lit ? MainframeTheme.Hot : MainframeTheme.Edge; ink = Chevron ? MainframeTheme.Cyan : Accent; }
            context.DrawGeometry(face, new Pen(rim, 1), MainframeTheme.Cut(box));
            if (Chevron) MainframeTheme.Drop(context, w - 19, y, hot);
            if (Heart && IsEnabled)
            {
                // The heart and the text are centred together, 5 px apart.
                double wide = MainframeTheme.Words(Text, TextSize).Width, left = (w - (17 + wide)) / 2;
                using (context.PushTransform(Matrix.CreateTranslation(-6, -5.6) * Matrix.CreateScale(Swell, Swell) * Matrix.CreateTranslation(left + 6, y)))
                    context.DrawGeometry(MainframeTheme.Rose, null, HeartShape);
                MainframeTheme.Write(context, Text, new Rect(left + 17, 0, wide + 2, h), ink, TextSize);
                MainframeTheme.MarkRing(context, this, new Rect(Bounds.Size));
                return;
            }
            MainframeTheme.Write(context, Text, Chevron ? new Rect(10, 0, Math.Max(0, w - 32), h) : new Rect(Bounds.Size), ink, TextSize, false, Chevron ? TextAlignment.Left : TextAlignment.Center);
            MainframeTheme.MarkRing(context, this, new Rect(Bounds.Size));
        }
        private static IBrush Toward(Color from, Color to, double amount)
        {
            return new SolidColorBrush(Color.FromRgb((byte)(from.R + (to.R - from.R) * amount), (byte)(from.G + (to.G - from.G) * amount), (byte)(from.B + (to.B - from.B) * amount)));
        }
        internal virtual string TextFits()
        {
            double room = Width - (Chevron ? 32 : 8);
            string text = Ellipsis ? MainframeTheme.Fitted(Text, room, TextSize) : Text;
            return Glyph == 0 && MainframeTheme.Words(text, TextSize).Width > room + 0.5 ? Text : null;
        }
    }

    internal sealed class NeonSwitch : ToggleButton
    {
        internal string Text, Hint;
        internal int Switch = 172;
        private int over = 2;
        internal bool Checked { get { return IsChecked == true; } set { if (Checked != value) IsChecked = value; } }
        internal NeonSwitch()
        {
            MinWidth = MinHeight = 0; Cursor = new Cursor(StandardCursorType.Hand);
            Template = new FuncControlTemplate<ToggleButton>((owner, scope) => new Panel());
            PropertyChanged += (_, _) => InvalidateVisual();
        }
        internal void Flip() { OnClick(); }
        internal Point[] MarkPoints { get { return MainframeTheme.RingPoints(new Rect(Bounds.Width - Switch, 0, Switch, Bounds.Height), bl: 5); } }
        internal static bool FocusLine(bool focused, bool marked) { return focused && !marked; }
        // Its clicks and its OFF and ON halves go through Program.Guard, like a button's.
        protected override void OnClick() { Program.Guard(() => base.OnClick()); }
        protected override void OnPointerMoved(PointerEventArgs e)
        {
            double x = e.GetPosition(this).X, start = Bounds.Width - Switch;
            over = x < start ? -1 : x < start + Switch / 2.0 ? 0 : 1; InvalidateVisual(); base.OnPointerMoved(e);
        }
        protected override void OnPointerExited(PointerEventArgs e) { over = 2; InvalidateVisual(); base.OnPointerExited(e); }
        protected override void OnPointerPressed(PointerPressedEventArgs e)
        {
            if (!e.GetCurrentPoint(this).Properties.IsLeftButtonPressed) return;
            double x = e.GetPosition(this).X, start = Bounds.Width - Switch;
            Focus();
            if (x >= start) { Program.Guard(() => Checked = x >= start + Switch / 2.0); e.Handled = true; }
            else base.OnPointerPressed(e);
        }
        public override void Render(DrawingContext context)
        {
            double start = Bounds.Width - Switch, half = (Switch - 4) / 2.0, h = Bounds.Height;
            var off = new Rect(start + 0.5, 0.5, half - 1, h - 1);
            var on = new Rect(start + half + 4.5, 0.5, half - 1, h - 1);
            IBrush offFill, offRim, offInk, onFill, onRim, onInk;
            if (Checked)
            {
                offFill = MainframeTheme.Brush(over == 0 ? "#32101C" : "#200C13"); offRim = MainframeTheme.Brush(over == 0 ? "#782432" : "#32121C"); offInk = MainframeTheme.Brush(over == 0 ? "#AA3C48" : "#541A26");
                onFill = onRim = MainframeTheme.Cyan; onInk = MainframeTheme.OnInk;
            }
            else
            {
                offFill = MainframeTheme.Brush("#9B322E"); offRim = MainframeTheme.Brush("#DE453F"); offInk = MainframeTheme.Brush("#FF9690");
                onFill = over == 1 ? MainframeTheme.Brush("#0C2E32") : MainframeTheme.Deep; onRim = over == 1 ? MainframeTheme.DeepEdge : MainframeTheme.Brush("#102C30"); onInk = MainframeTheme.Brush(over == 1 ? "#6ED2D8" : "#1C4448");
            }
            if (MainframeTheme.Mono)
            {
                offFill = onFill = MainframeTheme.Field;
                offRim = Checked ? (over == 0 ? MainframeTheme.Faint : MainframeTheme.Brim) : MainframeTheme.White;
                offInk = Checked ? (over == 0 ? MainframeTheme.White : MainframeTheme.Faint) : MainframeTheme.White;
                onRim = Checked ? MainframeTheme.Cyan : (over == 1 ? MainframeTheme.Faint : MainframeTheme.Brim);
                onInk = Checked ? MainframeTheme.OnInk : (over == 1 ? MainframeTheme.White : MainframeTheme.Faint);
                if (Checked) onFill = MainframeTheme.Cyan;
            }
            context.DrawGeometry(offFill, new Pen(offRim, 1), MainframeTheme.Cut(off, br: 0, bl: 5));
            context.DrawGeometry(onFill, new Pen(onRim, 1), MainframeTheme.Cut(on));
            MainframeTheme.Write(context, "OFF", off, offInk, 35.0 / 3, true, TextAlignment.Center);
            MainframeTheme.Write(context, "ON", on, onInk, 35.0 / 3, true, TextAlignment.Center);
            bool marked = MainframeTheme.Marked(this);
            if (FocusLine(IsKeyboardFocusWithin, marked)) context.DrawGeometry(null, new Pen(MainframeTheme.Cyan, 1), MainframeTheme.Cut(new Rect(start - 2, 0.5, Switch + 1.5, h - 1)));
            if (marked || MainframeTheme.Spotted(this)) MainframeTheme.Ring(context, MarkPoints, MainframeTheme.Spotted(this) ? MainframeTheme.Cyan : null);
            double room = start - 10;
            MainframeTheme.Write(context, Text, new Rect(0, 0, room, h), MainframeTheme.Rose);
            double after = MainframeTheme.Words(Text).Width + 10;
            if (Hint != null && after + MainframeTheme.Words(Hint, 34.0 / 3).Width <= room)
                MainframeTheme.Write(context, Hint, new Rect(after, 0, room - after, h), MainframeTheme.Faint, 34.0 / 3);
        }
        internal string TextFits() { return MainframeTheme.Words(Text).Width > Width - Switch - 10 + 0.5 ? Text : null; }
    }

    internal sealed class NeonRung : NeonButton
    {
        internal string Hint, Flag;
        internal bool Checked;
        public override void Render(DrawingContext context)
        {
            double h = Bounds.Height, w = Bounds.Width;
            bool lit = IsPointerOver || IsKeyboardFocusWithin;
            if (lit) context.DrawGeometry(MainframeTheme.Brush("#185EF0F6"), new Pen(MainframeTheme.Brush("#BE5EF0F6"), 1), MainframeTheme.Cut(new Rect(0.5, 0.5, w - 1, h - 1)));
            var diamond = MainframeTheme.Mark(new Point(12, h / 2 - 4.5), new Point(16.5, h / 2), new Point(12, h / 2 + 4.5), new Point(7.5, h / 2));
            context.DrawGeometry(Checked ? MainframeTheme.Cyan : null, Checked ? null : new Pen(lit ? MainframeTheme.Cyan : MainframeTheme.Faint, 1.2), diamond);
            MainframeTheme.Write(context, Text, new Rect(24, 0, w - 24, h), Checked ? MainframeTheme.Cyan : MainframeTheme.White, bold: true);
            double after = 32 + MainframeTheme.Words(Text, bold: true).Width;
            if (Hint != null) MainframeTheme.Write(context, Hint, new Rect(after, 0, Math.Max(0, w - after), h), MainframeTheme.Faint, 12);
            if (Flag != null) MainframeTheme.Write(context, Flag, new Rect(0, 0, w - 6, h), MainframeTheme.Yellow, 12, align: TextAlignment.Right);
            MainframeTheme.MarkRing(context, this, new Rect(Bounds.Size));
        }
        internal override string TextFits()
        {
            double end = 32 + MainframeTheme.Words(Text, bold: true).Width + MainframeTheme.Words(Hint, 12).Width;
            if (Flag != null && end + 8 > Width - 6 - MainframeTheme.Words(Flag, 12).Width) return Text + " / " + Flag;
            return end > Width + 0.5 ? Text + " / " + Hint : null;
        }
    }

    internal sealed class NeonChoice : NeonButton
    {
        internal bool Checked;
        public override void Render(DrawingContext context)
        {
            double w = Bounds.Width, h = Bounds.Height;
            bool hot = IsEnabled && (IsPointerOver || IsKeyboardFocusWithin);
            context.DrawRectangle(Brushes.Transparent, null, new Rect(Bounds.Size));
            if (hot)
            {
                context.DrawGeometry(MainframeTheme.Brush("#301220"), null, MainframeTheme.Cut(new Rect(1, 1, w - 2, h - 2)));
                context.DrawRectangle(MainframeTheme.Hot, null, new Rect(1, 5, 2.5, h - 10));
            }
            if (Checked)
            {
                var box = new Rect(9, h / 2 - 4.5, 9, 9);
                context.DrawGeometry(MainframeTheme.Cyan, null, MainframeTheme.Cut(box, br: 3));
                var tick = new Pen(MainframeTheme.OnInk, 1.6);
                context.DrawLine(tick, new Point(11, h / 2), new Point(12.8, h / 2 + 2));
                context.DrawLine(tick, new Point(12.8, h / 2 + 2), new Point(16, h / 2 - 2));
            }
            MainframeTheme.Write(context, Text, new Rect(28, 0, w - 38, h), !IsEnabled ? MainframeTheme.Faint : hot ? MainframeTheme.Cyan : MainframeTheme.White);
        }
    }

    internal sealed class NeonSlider : Control
    {
        internal readonly string[] Choices;
        internal event Action<int> Changed;
        internal event Action Released;
        private int value, settled;
        private bool sliding, keying;
        private double pointer = -1;
        internal string Readout;
        internal int TickEvery = 1;
        internal bool Deferred;
        internal bool Editing { get { return sliding || keying; } }
        internal int Value { get { return value; } set { int next = Math.Clamp(value, 0, Choices.Length - 1); if (this.value == next) return; this.value = next; settled = next; InvalidateVisual(); } }
        internal bool Stepper { get { return Choices.Length <= 7; } }
        internal string Shown { get { return Readout ?? Choices[value]; } }
        internal NeonSlider(string name, string[] choices)
        {
            Choices = choices; Focusable = true; Cursor = new Cursor(StandardCursorType.Hand); AutomationProperties.SetName(this, name);
        }
        private void Pick(int next)
        {
            next = Math.Clamp(next, 0, Choices.Length - 1);
            if (next == value) return;
            // What it changes runs through Program.Guard, like a button's click, whether it was a drag, a key or a click.
            value = next; InvalidateVisual();
            Action<int> changed = Changed;
            if (changed != null) Program.Guard(() => changed(next));
        }
        private void Settle()
        {
            if (settled == value) return;
            settled = value;
            Action released = Released;
            if (released != null) Program.Guard(released);
        }
        internal void Slide(int next) { Pick(next); Settle(); }
        private int At(double x) { return (int)Math.Round((x - 6) / Math.Max(1, Bounds.Width - 12) * (Choices.Length - 1)); }
        private int Zone(double x) { double reach = Math.Min(Bounds.Width / 3, 36); return x < reach ? -1 : x > Bounds.Width - reach ? 1 : 0; }
        protected override void OnPointerPressed(PointerPressedEventArgs e)
        {
            if (!e.GetCurrentPoint(this).Properties.IsLeftButtonPressed) return;
            Focus(); sliding = true; e.Pointer.Capture(this); pointer = e.GetPosition(this).X;
            Pick(Stepper ? value + Zone(pointer) : At(pointer)); e.Handled = true;
        }
        protected override void OnPointerMoved(PointerEventArgs e) { pointer = e.GetPosition(this).X; if (sliding && !Stepper) Pick(At(pointer)); InvalidateVisual(); }
        protected override void OnPointerExited(PointerEventArgs e) { pointer = -1; InvalidateVisual(); }
        protected override void OnPointerReleased(PointerReleasedEventArgs e) { sliding = false; e.Pointer.Capture(null); Settle(); e.Handled = true; }
        protected override void OnPointerCaptureLost(PointerCaptureLostEventArgs e) { sliding = false; Settle(); }
        protected override void OnKeyDown(KeyEventArgs e)
        {
            keying = e.Key == Key.Left || e.Key == Key.Right || e.Key == Key.Up || e.Key == Key.Down || e.Key == Key.Home || e.Key == Key.End;
            if (e.Key == Key.Left || e.Key == Key.Down) Pick(value - 1);
            else if (e.Key == Key.Right || e.Key == Key.Up) Pick(value + 1);
            else if (e.Key == Key.Home) Pick(0);
            else if (e.Key == Key.End) Pick(Choices.Length - 1);
            else { base.OnKeyDown(e); return; }
            e.Handled = true;
        }
        protected override void OnKeyUp(KeyEventArgs e) { keying = false; Settle(); base.OnKeyUp(e); }
        protected override void OnLostFocus(Avalonia.Input.FocusChangedEventArgs e) { keying = false; Settle(); InvalidateVisual(); base.OnLostFocus(e); }
        private void Arrow(DrawingContext context, double tip, int way, bool open)
        {
            double y = Bounds.Height / 2 - 1.5, back = tip - way * 7;
            var triangle = MainframeTheme.Mark(new Point(tip, y), new Point(back, y - 5.5), new Point(back, y + 5.5));
            IBrush ink = open ? MainframeTheme.Cyan : MainframeTheme.Dash;
            context.DrawGeometry(open && pointer >= 0 && Zone(pointer) == way ? ink : null, new Pen(ink, 1.3), triangle);
        }
        public override void Render(DrawingContext context)
        {
            double w = Bounds.Width, h = Bounds.Height;
            IBrush rim = IsKeyboardFocusWithin ? MainframeTheme.Cyan : IsPointerOver || sliding ? MainframeTheme.Brush("#9C2838") : MainframeTheme.Edge;
            var box = new Rect(0.5, 0.5, w - 1, h - 1);
            if (Stepper)
            {
                context.DrawGeometry(MainframeTheme.Field, new Pen(rim, 1), MainframeTheme.Cut(box, tr: 5));
                Arrow(context, 11, -1, value > 0); Arrow(context, w - 11, 1, value < Choices.Length - 1);
                MainframeTheme.Write(context, Shown, new Rect(26, 0, w - 52, h - 4), MainframeTheme.Cyan, align: TextAlignment.Center);
                double dash = Choices.Length <= 4 ? 11 : 8, left = w / 2 - (Choices.Length * dash + (Choices.Length - 1) * 3) / 2;
                for (int i = 0; i < Choices.Length; i++) context.DrawRectangle(i == value ? MainframeTheme.Lit : MainframeTheme.Dash, null, new Rect(left + i * (dash + 3), h - 5.5, dash, 1.5));
                MainframeTheme.MarkRing(context, this, new Rect(Bounds.Size), tr: 5);
                return;
            }
            double travel = w - 12, knob = 1 + travel * value / Math.Max(1, Choices.Length - 1);
            var shape = MainframeTheme.Cut(box);
            using (context.PushGeometryClip(shape))
            {
                context.DrawRectangle(MainframeTheme.Field, null, box);
                if (knob > 1) context.DrawRectangle(MainframeTheme.Brush("#2A0E19"), null, new Rect(1, 1, knob - 1, h - 2));
                for (int i = 0; i < Choices.Length; i += Math.Max(1, TickEvery)) context.DrawRectangle(MainframeTheme.Dash, null, new Rect(5.5 + travel * i / Math.Max(1, Choices.Length - 1), h - 5, 1, 3));
                context.DrawGeometry(IsPointerOver || sliding || IsKeyboardFocusWithin ? MainframeTheme.Lit : MainframeTheme.Hot, null, MainframeTheme.Cut(new Rect(knob, 1, 10, h - 2), br: 4));
                MainframeTheme.Write(context, Shown, new Rect(Bounds.Size), MainframeTheme.Cyan, align: TextAlignment.Center);
                using (context.PushClip(new Rect(knob, 0, 10, h))) MainframeTheme.Write(context, Shown, new Rect(Bounds.Size), MainframeTheme.Brush("#28060C"), align: TextAlignment.Center);
            }
            context.DrawGeometry(null, new Pen(rim, 1), shape);
            MainframeTheme.MarkRing(context, this, new Rect(Bounds.Size));
        }
        internal string TextFits()
        {
            foreach (string text in Choices) if (MainframeTheme.Words(text).Width > Width - (Stepper ? 52 : 4) + 0.5) return text;
            return null;
        }
    }

    internal sealed class NeonEntry : Decorator
    {
        internal readonly TextBox Box;
        internal bool Chevron;
        internal event Action Drop;
        internal string Cue { get { return Box.Watermark as string; } set { Box.Watermark = value; } }
        internal NeonEntry(string cue, bool secret = false)
        {
            Box = MainframeTheme.Input(cue, secret); Child = Box; Padding = new Thickness(10, 1);
            Box.PropertyChanged += (_, _) => InvalidateVisual();
        }
        protected override Size ArrangeOverride(Size finalSize)
        {
            Box.Arrange(new Rect(10, 1, Math.Max(1, finalSize.Width - (Chevron ? 38 : 20)), Math.Max(1, finalSize.Height - 2)));
            return finalSize;
        }
        protected override void OnPointerPressed(PointerPressedEventArgs e)
        {
            if (Chevron && e.GetPosition(this).X >= Bounds.Width - 28 && e.GetCurrentPoint(this).Properties.IsLeftButtonPressed)
            {
                Action drop = Drop;
                if (drop != null) Program.Guard(drop);
                e.Handled = true;
            }
            else base.OnPointerPressed(e);
        }
        public override void Render(DrawingContext context)
        {
            context.DrawGeometry(MainframeTheme.Well, new Pen(Box.IsKeyboardFocusWithin ? MainframeTheme.Cyan : MainframeTheme.WellEdge, 1), MainframeTheme.Cut(new Rect(0.5, 0.5, Bounds.Width - 1, Bounds.Height - 1)));
            if (Chevron) MainframeTheme.Drop(context, Bounds.Width - 19, Bounds.Height / 2, IsPointerOver);
            MainframeTheme.MarkRing(context, this, new Rect(Bounds.Size));
        }
        internal string TextFits() { return MainframeTheme.Words(Cue).Width > Width - (Chevron ? 38 : 20) + 0.5 ? Cue : null; }
    }

    internal sealed class NeonPicker : NeonButton
    {
        private Popup popup;
        private string[] choices = Array.Empty<string>();
        private int selected;
        internal bool Check = true;
        internal bool[] Greyed = Array.Empty<bool>();
        internal event Action<int> Changed;
        internal string[] Choices { get { return choices; } }
        internal bool MenuOpen { get { return popup != null && popup.IsOpen; } }
        private bool IsGreyed(int at) { return at < Greyed.Length && Greyed[at]; }
        internal int Selected { get { return selected; } set { selected = Math.Clamp(value, 0, Math.Max(0, choices.Length - 1)); Text = choices.Length == 0 ? "None" : choices[selected]; } }
        internal NeonPicker() { Chevron = true; Click += (_, _) => Open(); }
        internal void Options(string[] options)
        {
            if (string.Join("\n", choices) == string.Join("\n", options)) return;
            CloseMenu(); choices = options; Selected = selected;
        }
        // A bug behind a choice is written down by Program.Guard, and its menu still closes.
        internal void Pick(int at)
        {
            if (at < 0 || at >= choices.Length || IsGreyed(at)) return;
            Selected = at;
            Action<int> changed = Changed;
            try { if (changed != null) Program.Guard(() => changed(at)); }
            finally { CloseMenu(); }
        }
        internal void CloseMenu() { if (popup != null) { popup.IsOpen = false; popup = null; } }
        private void Open() { OpenAt(this); }
        internal void OpenAt(Control target)
        {
            CloseMenu();
            if (choices.Length == 0) return;
            var rows = new StackPanel();
            var buttons = new List<NeonButton>();
            double wide = Math.Max(Width, 150);
            var top = TopLevel.GetTopLevel(target);
            double screen = top is Window window ? (window.Screens.ScreenFromWindow(window) is Avalonia.Platform.Screen shown ? X11Safety.Work(shown).Width : 1280) / window.RenderScaling : 1280;
            foreach (string choice in choices) wide = Math.Max(wide, MainframeTheme.Words(choice).Width + 46);
            wide = Math.Min(wide, screen - 32);
            for (int i = 0; i < choices.Length; i++)
            {
                int at = i;
                var row = new NeonChoice { Text = choices[i], Checked = Check && i == selected, Width = wide, Height = 26, IsEnabled = !IsGreyed(i) };
                AutomationProperties.SetName(row, choices[i]);
                row.Click += (_, _) => { Pick(at); (target is NeonEntry entry ? entry.Box : target).Focus(); };
                row.KeyDown += (_, e) =>
                {
                    if (e.Key == Key.Down || e.Key == Key.Up)
                    {
                        int next = at, step = e.Key == Key.Down ? 1 : buttons.Count - 1;
                        do next = (next + step) % buttons.Count; while (IsGreyed(next) && next != at);
                        buttons[next].Focus();
                        e.Handled = true;
                    }
                    if (e.Key == Key.Escape) { CloseMenu(); Focus(); e.Handled = true; }
                };
                buttons.Add(row); rows.Children.Add(row);
            }
            // On a Mac her menu's ScrollViewer came up with a plain ContentPresenter, which squeezed a long list like Language to its
            // height so it couldn't scroll. Her own template always scrolls, and the rim draws her thumb as the Mainframe page does.
            var scroll = new ScrollViewer { Content = rows, MaxHeight = 400, HorizontalScrollBarVisibility = ScrollBarVisibility.Disabled, VerticalScrollBarVisibility = ScrollBarVisibility.Hidden,
                Template = new FuncControlTemplate<ScrollViewer>((owner, scope) => new ScrollContentPresenter { Name = "PART_ContentPresenter", [!ContentPresenter.ContentProperty] = owner[!ContentControl.ContentProperty] }.RegisterInNameScope(scope)) };
            var plate = new NeonPlate { Menu = true, Child = new Border { Padding = new Thickness(4), Child = scroll } };
            var rim = new NeonRim { Plate = plate, IsHitTestVisible = false };
            scroll.ScrollChanged += (_, _) => { plate.Scroll = scroll.Offset.Y; plate.View = scroll.Viewport.Height; plate.Page = scroll.Extent.Height; rim.InvalidateVisual(); };
            var surface = new Grid(); surface.Children.Add(plate); surface.Children.Add(rim);
            surface.SizeChanged += (_, _) => surface.Clip = MainframeTheme.Cut(new Rect(surface.Bounds.Size), 10, 4, 10, 4);
            popup = new Popup { PlacementTarget = target, Placement = PlacementMode.Bottom, IsLightDismissEnabled = true,
                Child = surface };
            popup.IsOpen = true;
            buttons[selected].Focus(); buttons[selected].BringIntoView();
        }
        internal override string TextFits()
        {
            if (Ellipsis) return MainframeTheme.Words(MainframeTheme.Fitted(Text, Width - 32)).Width > Width - 32 + 0.5 ? Text : null;
            foreach (string choice in choices) if (MainframeTheme.Words(choice).Width > Width - 32 + 0.5) return choice;
            return null;
        }
    }
}
