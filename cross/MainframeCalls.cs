using System;
using System.Globalization;
using System.IO;
using System.Runtime.InteropServices;
using Avalonia;
using Avalonia.Automation;
using Avalonia.Controls;
using Avalonia.Input;
using Avalonia.Media;
using Avalonia.Media.Imaging;
using Avalonia.Platform;
using Avalonia.Threading;

namespace CapriDesktop
{
    internal static class GlassCallsUi
    {
        internal static readonly string[] Names = { "Holocall", "Full size", "Capri Camera", "Room", "Phone" };
        internal static readonly string[] Icons = { "holo", "full", "camera", "room", "phone" };
        internal static readonly string[] Tips = {
            "Her in a small hologram call window", "Her hologram window, full size", "Her on the Capri Camera webcam in your calls",
            "She comes into your room through your webcam", "Capri Remote: text her, call her, watch your PC"
        };
        private static readonly string[] Verbs = { "START HOLOCALL", "GO FULL SIZE", "TURN ON CAPRI CAMERA", "OPEN ROOM", "PAIR A PHONE" };
        internal static string ButtonText(int mode, bool live) { return live ? "END " + Names[mode].ToUpperInvariant() : Verbs[mode]; }
        internal static string Clock(TimeSpan elapsed) { return ((int)Math.Max(0, elapsed.TotalMinutes)).ToString("D2", CultureInfo.InvariantCulture) + ":" + Math.Max(0, elapsed.Seconds).ToString("D2", CultureInfo.InvariantCulture); }
        internal static double Slice(double t, double x)
        {
            double[] offsets = { 0, .25, .5, .75, 1 }, keys = { 1, -.6, .4, -.2, 0 };
            return x * Keys(t, offsets, keys);
        }
        internal static double Flash(double t) { double[] offsets = { 0, .15, 1 }, keys = { 0, .28, 0 }; return Keys(t, offsets, keys); }
        internal static double CallScanY(double t) { return 218 * GlassEase.Out.At(Math.Max(0, Math.Min(1, t))); }
        private static double Keys(double t, double[] offsets, double[] keys)
        {
            if (t <= offsets[0]) return keys[0];
            for (int i = 1; i < offsets.Length; i++)
                if (t <= offsets[i])
                {
                    double u = (t - offsets[i - 1]) / (offsets[i] - offsets[i - 1]);
                    return keys[i - 1] + (keys[i] - keys[i - 1]) * (u < .5 ? 0 : 1);
                }
            return keys[keys.Length - 1];
        }
    }

    internal sealed class GlassCallsTitle : Control
    {
        internal string Text;
        public override void Render(DrawingContext context)
        {
            var box = new Rect(0, 0, Bounds.Width, Bounds.Height);
            MainframeTheme.GlassTyper.Draw(context, Text, MainframeTheme.GlassFonts.CallsHead, MainframeTheme.GlassRed, box);
        }
    }

    internal sealed class GlassCallsPortrait : Control
    {
        internal static readonly MainframeTheme.GlassFont Sub = new MainframeTheme.GlassFont(MainframeTheme.Semi, 11, .18, 12.1, true);
        internal static readonly MainframeTheme.GlassFont Title = new MainframeTheme.GlassFont(MainframeTheme.Title, 24, 0, 29, true);
        internal static readonly MainframeTheme.GlassFont Status = new MainframeTheme.GlassFont(MainframeTheme.Label, 11, .18, 12.1, true);
        internal static readonly MainframeTheme.GlassFont ClockFont = new MainframeTheme.GlassFont(MainframeTheme.GlassMono, 14, 0, 15, false, FontWeight.Normal);
        private static readonly Color Red = Color.FromArgb(255, 255, 95, 88), Cyan = Color.FromArgb(255, 94, 240, 246), Gold = Color.FromArgb(255, 244, 214, 70), Deep = Color.FromArgb(255, 10, 10, 16);
        private const int CropW = 640, CropH = 322, CropX = 300, CropY = 282;
        private static readonly int[] EyeX = { 429, 651 }, EyeY = { 391, 407 }, EyeW = { 129, 148 }, EyeH = { 119, 109 };
        private sealed class EyeLayer { internal int X, Y, W, H; internal bool[] Move, Clip; }
        private static Bitmap art;
        private static bool loaded;
        private static bool platesReady;
        private static byte[] sourcePixels, cleanPixels;
        private static EyeLayer[] eyeLayers;
        private WriteableBitmap gazeBitmap;
        private bool gazeDrawn;
        private int lastDxL, lastDyL, lastDxR, lastDyR;
        private double gazeAt = double.NaN;
        private readonly GlassTween tween;
        internal bool Live;
        internal string StatusText = "IDLE";
        internal TimeSpan Elapsed;
        internal double Sweep;
        internal Point? AimPoint;
        internal Func<PixelPoint?> ScreenPointer;
        internal Point GazeLeft, GazeRight;
        private bool seen;
        private double liveAt = double.NaN;
        private double statusSeen = double.NaN;
        private int lastSecond = -1;
        private string clockText = "--:--";
        internal static Bitmap Art()
        {
            if (loaded) return art;
            loaded = true;
            try
            {
                using (Stream stream = typeof(GlassCallsPortrait).Assembly.GetManifestResourceStream("Capri.Holocall.idle.png"))
                    if (stream != null) art = new Bitmap(stream);
            }
            catch { art = null; }
            return art;
        }
        public GlassCallsPortrait()
        {
            Focusable = false; Cursor = new Cursor(StandardCursorType.Hand);
            tween = new GlassTween(InvalidateVisual);
            PointerEntered += (_, _) => { tween.Value("hover", 1, 150, GlassEase.Out, Environment.TickCount); InvalidateVisual(); };
            PointerExited += (_, _) => { tween.Value("hover", 0, 150, GlassEase.Out, Environment.TickCount); InvalidateVisual(); };
            PointerMoved += (_, e) => { AimPoint = e.GetPosition(this); if (MainframeTheme.MotionOff) InvalidateVisual(); };
        }
        private static bool IsGreen(byte[] p, int i)
        {
            int b = p[i], g = p[i + 1], r = p[i + 2], a = p[i + 3];
            return a > 180 && r < 75 && g > 150 && b >= 35 && b < 164 && g > b + 65;
        }
        private static bool IsIris(byte[] p, int i)
        {
            int b = p[i], g = p[i + 1], r = p[i + 2];
            return b > 155 && ((r + 70 < b && g + 40 < b) || Math.Min(r, g) > 150);
        }
        private static void Visit(bool[] area, int[] queue, ref int end, int i)
        {
            if (area[i]) return;
            area[i] = true;
            queue[end++] = i;
        }
        private static bool Prepare()
        {
            if (platesReady) return cleanPixels != null;
            platesReady = true;
            Bitmap image = Art();
            if (image == null) return false;
            try
            {
                sourcePixels = new byte[CropW * CropH * 4];
                var pin = GCHandle.Alloc(sourcePixels, GCHandleType.Pinned);
                try { image.CopyPixels(new PixelRect(CropX, CropY, CropW, CropH), pin.AddrOfPinnedObject(), sourcePixels.Length, CropW * 4); }
                finally { pin.Free(); }
                int probe = (109 * CropW + 129) * 4;
                bool premul = sourcePixels[probe + 1] != 249;
                if (!premul)
                    for (int i = 0; i < sourcePixels.Length; i += 4)
                    {
                        int a = sourcePixels[i + 3];
                        if (a == 255) continue;
                        sourcePixels[i] = (byte)((sourcePixels[i] * a + 127) / 255);
                        sourcePixels[i + 1] = (byte)((sourcePixels[i + 1] * a + 127) / 255);
                        sourcePixels[i + 2] = (byte)((sourcePixels[i + 2] * a + 127) / 255);
                    }
                cleanPixels = (byte[])sourcePixels.Clone();
                eyeLayers = new EyeLayer[2];
                for (int e = 0; e < 2; e++)
                {
                    int x = EyeX[e] - CropX, y = EyeY[e] - CropY, w = EyeW[e], h = EyeH[e];
                    var layer = new EyeLayer { X = x, Y = y, W = w, H = h };
                    byte[] box = new byte[w * h * 4];
                    for (int row = 0; row < h; row++)
                        Buffer.BlockCopy(sourcePixels, ((y + row) * CropW + x) * 4, box, row * w * 4, w * 4);
                    bool[] open = new bool[w * h];
                    int sumX = 0, sumY = 0, count = 0;
                    for (int i = 0; i < w * h; i++)
                    {
                        bool green = IsGreen(box, i * 4);
                        open[i] = !green;
                        if (IsIris(box, i * 4)) { sumX += i % w; sumY += i / w; count++; }
                    }
                    if (count == 0) { cleanPixels = null; return false; }
                    int cx = sumX / count, cy = sumY / count;
                    bool[] comp = new bool[w * h];
                    int[] queue = new int[w * h];
                    int end = 0;
                    Visit(comp, queue, ref end, cy * w + cx);
                    for (int n = 0; n < end; n++)
                    {
                        int i = queue[n], px = i % w, py = i / w;
                        if (px > 0 && open[i - 1]) Visit(comp, queue, ref end, i - 1);
                        if (px + 1 < w && open[i + 1]) Visit(comp, queue, ref end, i + 1);
                        if (py > 0 && open[i - w]) Visit(comp, queue, ref end, i - w);
                        if (py + 1 < h && open[i + w]) Visit(comp, queue, ref end, i + w);
                    }
                    layer.Clip = comp;
                    layer.Move = new bool[w * h];
                    for (int i = 0; i < w * h; i++)
                    {
                        if (!comp[i]) continue;
                        int at = i * 4;
                        int b = box[at], g = box[at + 1], r = box[at + 2];
                        bool iris = IsIris(box, at);
                        bool soft = !IsGreen(box, at) && b > 90 && b > r + 35 && b > g + 15;
                        if (!iris && !soft) continue;
                        layer.Move[i] = true;
                        int gi = ((y + i / w) * CropW + (x + i % w)) * 4;
                        cleanPixels[gi] = 0; cleanPixels[gi + 1] = 0; cleanPixels[gi + 2] = 0; cleanPixels[gi + 3] = 255;
                    }
                    eyeLayers[e] = layer;
                }
                return true;
            }
            catch { cleanPixels = null; eyeLayers = null; return false; }
        }
        private void EnsureGazeBitmap()
        {
            if (gazeBitmap != null || !Prepare()) return;
            gazeBitmap = new WriteableBitmap(new PixelSize(CropW, CropH), new Vector(96, 96), PixelFormat.Bgra8888, AlphaFormat.Premul);
        }
        private void PaintGaze(int dxL, int dyL, int dxR, int dyR)
        {
            EnsureGazeBitmap();
            if (gazeBitmap == null) return;
            byte[] buffer = (byte[])cleanPixels.Clone();
            int[] dxs = { dxL, dxR }, dys = { dyL, dyR };
            for (int e = 0; e < 2; e++)
            {
                EyeLayer layer = eyeLayers[e];
                int dx = dxs[e], dy = dys[e];
                for (int y = 0; y < layer.H; y++)
                    for (int x = 0; x < layer.W; x++)
                    {
                        if (!layer.Clip[y * layer.W + x]) continue;
                        int sx = x - dx, sy = y - dy;
                        if (sx < 0 || sx >= layer.W || sy < 0 || sy >= layer.H || !layer.Move[sy * layer.W + sx]) continue;
                        int gi = ((layer.Y + y) * CropW + (layer.X + x)) * 4;
                        int si = ((layer.Y + sy) * CropW + (layer.X + sx)) * 4;
                        buffer[gi] = sourcePixels[si]; buffer[gi + 1] = sourcePixels[si + 1];
                        buffer[gi + 2] = sourcePixels[si + 2]; buffer[gi + 3] = sourcePixels[si + 3];
                    }
            }
            using (ILockedFramebuffer frame = gazeBitmap.Lock())
                for (int y = 0; y < CropH; y++)
                    Marshal.Copy(buffer, y * CropW * 4, IntPtr.Add(frame.Address, y * frame.RowBytes), CropW * 4);
            lastDxL = dxL; lastDyL = dyL; lastDxR = dxR; lastDyR = dyR; gazeDrawn = true;
        }
        private static Point Aim(Point at, Point middle, double w, double h)
        {
            double x = (at.X - middle.X) / Math.Max(1, w * .42), y = (at.Y - middle.Y) / Math.Max(1, h * .55);
            double len = Math.Max(1, Math.Sqrt(x * x + y * y));
            return new Point(x / len, y / len);
        }
        private bool ReadCursor(out Point at)
        {
            at = default;
            PixelPoint? screen = null;
            if (ScreenPointer != null) { try { screen = ScreenPointer(); } catch { screen = null; } }
            if (screen != null && TopLevel.GetTopLevel(this) != null)
            {
                try { at = this.PointToClient(screen.Value); return true; }
                catch (ArgumentException) { }
            }
            if (AimPoint != null) { at = AimPoint.Value; return true; }
            return false;
        }
        private static bool SameGaze(Point a, Point b) { return Math.Abs(a.X - b.X) < .0001 && Math.Abs(a.Y - b.Y) < .0001; }
        private bool UpdateGaze(double now, bool snap = false)
        {
            if (!snap && now == gazeAt) return false;
            double dt = double.IsNaN(gazeAt) ? 16 : Math.Min(80, Math.Max(0, now - gazeAt));
            Point left = default, right = default;
            bool has = ReadCursor(out Point at);
            bool off = MainframeTheme.MotionOff;
            if (has && !off)
            {
                left = Aim(at, new Point(132.426, 115.124), 438, 220);
                right = Aim(at, new Point(290.86, 122.64), 438, 220);
            }
            Point nextLeft, nextRight;
            if (snap || off) { nextLeft = left; nextRight = right; }
            else
            {
                double follow = 1 - Math.Exp(-dt / (IsPointerOver ? 52.0 : 88.0));
                nextLeft = new Point(GazeLeft.X + (left.X - GazeLeft.X) * follow, GazeLeft.Y + (left.Y - GazeLeft.Y) * follow);
                nextRight = new Point(GazeRight.X + (right.X - GazeRight.X) * follow, GazeRight.Y + (right.Y - GazeRight.Y) * follow);
            }
            bool moved = !SameGaze(nextLeft, GazeLeft) || !SameGaze(nextRight, GazeRight);
            GazeLeft = nextLeft; GazeRight = nextRight; gazeAt = now;
            int dxL = (int)Math.Round(GazeLeft.X * EyeW[0] * .12), dyL = (int)Math.Round(GazeLeft.Y * EyeW[0] * .05);
            int dxR = (int)Math.Round(GazeRight.X * EyeW[1] * .12), dyR = (int)Math.Round(GazeRight.Y * EyeW[1] * .05);
            if (!gazeDrawn || dxL != lastDxL || dyL != lastDyL || dxR != lastDxR || dyR != lastDyR)
            {
                PaintGaze(dxL, dyL, dxR, dyR);
                moved = true;
            }
            return moved;
        }
        internal void Aim(Point at) { AimPoint = at; UpdateGaze(Environment.TickCount, true); InvalidateVisual(); }
        internal void SetLive(bool live, double now)
        {
            if (Live == live) return;
            Live = live;
            statusSeen = live && seen ? now : double.NaN;
            seen = true;
            InvalidateVisual();
        }
        internal void BeginConnect(double now)
        {
            liveAt = now;
            InvalidateVisual();
        }
        internal void Finish()
        {
            liveAt = double.NaN;
            statusSeen = double.NaN;
            InvalidateVisual();
        }
        internal double ConnectAt { get { return liveAt; } }
        internal string ClockText { get { return Live ? GlassCallsUi.Clock(Elapsed) : "--:--"; } }
        internal void Step(double now)
        {
            double hover = tween.Value("hover", IsPointerOver ? 1 : 0, 150, GlassEase.Out, Environment.TickCount, GlassKind.Look);
            bool gaze = UpdateGaze(now);
            int second = (int)Math.Max(0, Elapsed.TotalSeconds);
            string clock = Live ? GlassCallsUi.Clock(Elapsed) : "--:--";
            double sweep = ((now * .038) % 280) - 30;
            bool motion = !MainframeTheme.MotionOff;
            bool sweepChanged = motion && Math.Abs(sweep - Sweep) > .001;
            if (gaze || sweepChanged || Math.Abs(hover - Hover) > .001 || second != lastSecond || clock != clockText)
            {
                Hover = hover; lastSecond = second; clockText = clock; Sweep = sweep;
                InvalidateVisual();
            }
        }
        internal double Hover;
        public override void Render(DrawingContext context)
        {
            var box = new Rect(0, 0, Bounds.Width, Bounds.Height);
            if (box.Width <= 0 || box.Height <= 0) return;
            double now = Environment.TickCount;
            double hov = tween.Value("hover", IsPointerOver ? 1 : 0, 150, GlassEase.Out, now, GlassKind.Look);
            Hover = hov;
            int look = MainframeTheme.GlassShade;
            Color red = Red, cyan = Cyan, gold = Gold, deep = Deep;
            if (look > 0) { red = MainframeTheme.MapGlass(red, look); cyan = MainframeTheme.MapGlass(cyan, look); gold = MainframeTheme.MapGlass(gold, look); deep = MainframeTheme.MapGlass(deep, look); }
            context.FillRectangle(new SolidColorBrush(deep), box);
            UpdateGaze(now);
            Bitmap bitmap = Art();
            if (gazeDrawn) context.DrawImage(gazeBitmap, new Rect(0, 0, CropW, CropH), box);
            else if (bitmap != null) context.DrawImage(bitmap, new Rect(300, 282, 640, 322), box);
            else
            {
                context.DrawRectangle(new SolidColorBrush(MainframeTheme.GlassA("#481E2C", .7)), null, new Rect(20, 35, 185, 130));
                context.DrawRectangle(new SolidColorBrush(MainframeTheme.GlassA("#2B7E6E", .7)), null, new Rect(232, 35, 185, 130));
            }
            for (double y = 0; y < box.Height; y += 3) context.DrawLine(new Pen(new SolidColorBrush(Color.FromArgb(22, 255, 255, 255)), 1), new Point(0, y), new Point(box.Width, y));
            if (Sweep > -30 && Sweep < box.Height)
            {
                var band = new Rect(0, Sweep, box.Width, 30);
                var sweep = new LinearGradientBrush { StartPoint = new RelativePoint(0, 0, RelativeUnit.Relative), EndPoint = new RelativePoint(0, 1, RelativeUnit.Relative) };
                sweep.GradientStops.Add(new GradientStop(Color.FromArgb(0, 94, 240, 246), 0));
                sweep.GradientStops.Add(new GradientStop(Color.FromArgb(26, 94, 240, 246), 1));
                context.FillRectangle(sweep, band);
            }
            for (double y = 0; y < box.Height; y += 3) context.DrawLine(new Pen(new SolidColorBrush(Color.FromArgb(64, 10, 7, 9)), 1), new Point(0, y), new Point(box.Width, y));
            var strip = new Rect(1, 116.9, 436, 102.1);
            var shade = new LinearGradientBrush { StartPoint = new RelativePoint(0, 1, RelativeUnit.Relative), EndPoint = new RelativePoint(0, 0, RelativeUnit.Relative) };
            shade.GradientStops.Add(new GradientStop(Color.FromArgb(242, 10, 7, 9), 0));
            shade.GradientStops.Add(new GradientStop(Color.FromArgb(0, 10, 7, 9), 1));
            context.FillRectangle(shade, strip);
            if (!double.IsNaN(ConnectAt) && MainframeTheme.Motion == GlassMotionMode.Full)
            {
                double ct = (now - ConnectAt) / 420.0;
                if (ct >= 0 && ct < 1)
                {
                    if (ct < .34)
                    {
                        double flash = GlassCallsUi.Flash(ct / .34);
                        if (flash > 0) context.FillRectangle(new SolidColorBrush(Color.FromArgb((byte)Math.Round(flash * 255), cyan.R, cyan.G, cyan.B)), box);
                    }
                    double scan = GlassCallsUi.CallScanY(ct);
                    if (scan > 0 && scan < box.Height)
                        context.FillRectangle(new SolidColorBrush(Color.FromArgb(64, cyan.R, cyan.G, cyan.B)), new Rect(0, scan, box.Width, 2));
                }
            }
            if (!double.IsNaN(ConnectAt) && MainframeTheme.Motion == GlassMotionMode.Full)
            {
                double st = (now - ConnectAt) / 380.0;
                if (st >= 0 && st < 1)
                    foreach (double sy in new[] { 38.0, 104.0, 150.0 })
                    {
                        double shift = GlassCallsUi.Slice(st, sy < 80 ? 10 : sy < 130 ? -14 : 7);
                        double h = sy < 80 ? 14 : sy < 130 ? 8 : 18;
                        using (context.PushClip(new Rect(0, sy, box.Width, h)))
                        {
                            context.FillRectangle(new SolidColorBrush(deep), new Rect(0, sy, box.Width, h));
                            if (gazeDrawn) context.DrawImage(gazeBitmap, new Rect(0, 0, CropW, CropH), new Rect(shift, 0, box.Width, box.Height));
                            else if (bitmap != null) context.DrawImage(bitmap, new Rect(300, 282, 640, 322), new Rect(shift, 0, box.Width, box.Height));
                            context.FillRectangle(new SolidColorBrush(Color.FromArgb(42, cyan.R, cyan.G, cyan.B)), new Rect(0, sy, box.Width, h));
                        }
                    }
            }
            context.DrawRectangle(null, new Pen(new SolidColorBrush(red), 1), new Rect(.5, .5, box.Width - 1, box.Height - 1));
            Brush redBrush = new SolidColorBrush(red), cyanBrush = new SolidColorBrush(cyan), goldBrush = new SolidColorBrush(gold);
            foreach (var c in new[] { new Rect(8, 8, 16, 2), new Rect(8, 8, 2, 16), new Rect(414, 8, 16, 2), new Rect(428, 8, 2, 16), new Rect(8, 210, 16, 2), new Rect(8, 196, 2, 16), new Rect(414, 210, 16, 2), new Rect(428, 196, 2, 16) })
                context.FillRectangle(redBrush, c);
            MainframeTheme.GlassTyper.Draw(context, "HOLOCALL", Sub, new SolidColorBrush(Color.FromArgb(255, 232, 66, 63)), new Rect(17, 146.9, 100, 12.1));
            MainframeTheme.GlassTyper.Draw(context, "CAPRI", Title, redBrush, new Rect(17, 164, 342, 24));
            string said = StatusText ?? "IDLE";
            bool liveNow = Live;
            double gt = liveNow && !double.IsNaN(statusSeen) ? (now - statusSeen) / 320.0 : -1;
            Color saidInk = liveNow ? cyan : Color.FromArgb(255, 255, 93, 102);
            if (liveNow && gt >= 0 && gt < 1)
            {
                double shakeX = gt < .62 ? ((int)(gt * 60) % 2 == 0 ? 1.5 : -1.5) * (1 - gt) : 0;
                double split = gt < .62 ? 2.5 * (1 - gt / .62) : 0;
                using (context.PushOpacity(gt > .5 ? 1 : gt * 2))
                {
                    MainframeTheme.GlassTyper.Draw(context, said, Status, new SolidColorBrush(Color.FromArgb(255, 255, 46, 136)), new Rect(17 + shakeX + split, 194, 260, 12.1));
                    MainframeTheme.GlassTyper.Draw(context, said, Status, cyanBrush, new Rect(17 + shakeX - split, 194, 260, 12.1));
                    MainframeTheme.GlassTyper.Draw(context, said, Status, new SolidColorBrush(saidInk), new Rect(17 + shakeX, 194, 260, 12.1));
                }
            }
            else MainframeTheme.GlassTyper.Draw(context, said, Status, new SolidColorBrush(saidInk), new Rect(17, 194, 260, 12.1));
            int second = (int)Math.Max(0, Elapsed.TotalSeconds);
            if (Live && second != lastSecond) { lastSecond = second; clockText = GlassCallsUi.Clock(Elapsed); }
            MainframeTheme.GlassTyper.Draw(context, Live ? clockText : "--:--", ClockFont, goldBrush, new Rect(309, 190, 112, 15), TextAlignment.Right);
            if (hov > .001)
                context.DrawRectangle(null, new Pen(new SolidColorBrush(Color.FromArgb((byte)Math.Round(32 * hov), cyan.R, cyan.G, cyan.B)), 2.5), new Rect(1.25, 1.25, box.Width - 2.5, box.Height - 2.5));
        }
    }

    internal sealed class GlassCallsRow : Control
    {
        private static readonly Color Red = Color.FromArgb(255, 255, 95, 88), Cyan = Color.FromArgb(255, 94, 240, 246), Deep = Color.FromArgb(255, 22, 10, 14);
        internal int Index;
        internal bool Picked, On;
        private readonly GlassTween tween;
        private bool pressed, wasPicked;
        private double lockAt = double.NegativeInfinity;
        private bool lockPending;
        private double hoverMs = 150;
        public GlassCallsRow()
        {
            Focusable = true; Cursor = new Cursor(StandardCursorType.Hand);
            tween = new GlassTween(InvalidateVisual);
            PointerPressed += (_, e) => { if (e.GetCurrentPoint(this).Properties.IsLeftButtonPressed) { Focus(); pressed = true; tween.Value("press", 1, 60, GlassEase.Back, Environment.TickCount, GlassKind.Move); InvalidateVisual(); } };
            PointerReleased += (_, _) => { pressed = false; tween.Value("press", 0, 240, GlassEase.Back, Environment.TickCount, GlassKind.Move); InvalidateVisual(); };
            PointerEntered += (_, _) => { tween.Value("hover", 1, hoverMs, GlassEase.Out, Environment.TickCount); InvalidateVisual(); };
            PointerExited += (_, _) => { tween.Value("hover", 0, hoverMs, GlassEase.Out, Environment.TickCount); InvalidateVisual(); };
        }
        internal void SetPicked(bool picked)
        {
            if (Picked == picked) return;
            Picked = picked;
            if (picked && !wasPicked) { lockAt = Environment.TickCount; lockPending = true; }
            wasPicked = picked;
            InvalidateVisual();
        }
        internal double LockK(double now)
        {
            double t = lockPending ? tween.Play("lock", 280, GlassEase.Back, now, GlassKind.Move) : tween.Value("lock", 1, 280, GlassEase.Back, now, GlassKind.Move);
            lockPending = false;
            if (t >= 1) lockAt = double.NegativeInfinity;
            return t;
        }
        internal static double LockScaleOf(double t) { return 1.16 + (1 - 1.16) * GlassEase.Back.At(Math.Max(0, Math.Min(1, t))); }
        internal static double LockPivot(double centre, double scale) { return centre * (1 - scale); }
        public override void Render(DrawingContext context)
        {
            var box = new Rect(0, 0, Bounds.Width, Bounds.Height);
            if (box.Width <= 0 || box.Height <= 0) return;
            double now = Environment.TickCount;
            double hover = tween.Value("hover", IsPointerOver ? 1 : 0, 150, GlassEase.Out, now, GlassKind.Look);
            double press = tween.Value("press", pressed ? 1 : 0, 60, GlassEase.Back, now, GlassKind.Move);
            double rail = tween.Value("rail", IsPointerOver || Picked || On ? 1 : 0, 200, GlassEase.Out, now, GlassKind.Move);
            double railColour = tween.Value("rc", Picked || On ? 1 : 0, 150, GlassEase.Linear, now, GlassKind.Move);
            int look = MainframeTheme.GlassShade;
            bool lit = Picked || On;
            Color fillRest = Color.FromArgb(41, 90, 18, 28), fillLit = Color.FromArgb(15, 94, 240, 246);
            Color rimRest = Color.FromArgb(61, 255, 95, 88), rimHot = Color.FromArgb(178, 255, 95, 88), rimLit = Color.FromArgb(115, 94, 240, 246);
            Color inkName = Color.FromArgb(255, 255, 95, 88), soft = Color.FromArgb(255, 201, 116, 111), cyan = Cyan;
            Color iconFill = Color.FromArgb(153, 40, 8, 14), iconRim = Color.FromArgb(140, 255, 95, 88);
            if (look > 0)
            {
                fillRest = MainframeTheme.MapGlass(fillRest, look); fillLit = MainframeTheme.MapGlass(fillLit, look);
                rimRest = MainframeTheme.MapGlass(rimRest, look); rimHot = MainframeTheme.MapGlass(rimHot, look); rimLit = MainframeTheme.MapGlass(rimLit, look);
                inkName = MainframeTheme.MapGlass(inkName, look); soft = MainframeTheme.MapGlass(soft, look); cyan = MainframeTheme.MapGlass(cyan, look);
                iconFill = MainframeTheme.MapGlass(iconFill, look); iconRim = MainframeTheme.MapGlass(iconRim, look);
            }
            double scale = 1 - .015 * press;
            if (scale < .999)
                using (context.PushTransform(Matrix.CreateScale(scale, scale) * Matrix.CreateTranslation(box.Width * (1 - scale) / 2, box.Height * (1 - scale) / 2)))
                    PaintRow(context, box, lit, hover, rail, railColour, fillRest, fillLit, rimRest, rimHot, rimLit, inkName, soft, cyan, iconFill, iconRim);
            else PaintRow(context, box, lit, hover, rail, railColour, fillRest, fillLit, rimRest, rimHot, rimLit, inkName, soft, cyan, iconFill, iconRim);
            if (Picked)
            {
                var br = new Rect(box.X - 5, box.Y - 5, box.Width + 10, box.Height + 10);
                if (lockAt != double.NegativeInfinity)
                {
                    double lt = LockK(now);
                    double k = LockScaleOf(lt);
                    if (k != 1) using (context.PushTransform(Matrix.CreateScale(k, k) * Matrix.CreateTranslation(LockPivot(br.Center.X, k), LockPivot(br.Center.Y, k))))
                        MainframeTheme.Brackets(context, br, new SolidColorBrush(cyan), 12, 2);
                    else MainframeTheme.Brackets(context, br, new SolidColorBrush(cyan), 12, 2);
                }
                else MainframeTheme.Brackets(context, br, new SolidColorBrush(cyan), 12, 2);
            }
            if (IsKeyboardFocusWithin)
                context.DrawRectangle(null, new Pen(new SolidColorBrush(cyan), 1), new Rect(-2.5, -2.5, box.Width + 5, box.Height + 5));
        }
        private void PaintRow(DrawingContext context, Rect box, bool lit, double hover, double rail, double railColour, Color fillRest, Color fillLit, Color rimRest, Color rimHot, Color rimLit, Color inkName, Color soft, Color cyan, Color iconFill, Color iconRim)
        {
            Color fill = lit ? fillLit : fillRest;
            Color rim = lit ? rimLit : hover > 0.5 ? rimHot : rimRest;
            context.FillRectangle(new SolidColorBrush(fill), box);
            context.DrawRectangle(null, new Pen(new SolidColorBrush(rim), 1), new Rect(.5, .5, box.Width - 1, box.Height - 1));
            if (rail > .001)
            {
                double h = (box.Height - 14) * rail;
                Color rc = railColour > .5 ? cyan : rimHot;
                if (railColour > .001 && railColour < .999)
                {
                    Color restR = rimHot; rc = Color.FromArgb((byte)Math.Round(restR.A + (cyan.A - restR.A) * railColour), (byte)Math.Round(restR.R + (cyan.R - restR.R) * railColour), (byte)Math.Round(restR.G + (cyan.G - restR.G) * railColour), (byte)Math.Round(restR.B + (cyan.B - restR.B) * railColour));
                }
                context.FillRectangle(new SolidColorBrush(rc), new Rect(box.X, box.Y + box.Height / 2 - h / 2, 2, h));
            }
            var iconBox = new Rect(6, 6, 34, 34);
            context.FillRectangle(new SolidColorBrush(iconFill), iconBox);
            using (context.PushGeometryClip(new RectangleGeometry(iconBox)))
            {
                var pen = new Pen(new SolidColorBrush(Color.FromArgb(26, 255, 95, 88)), 1.5);
                for (double x = iconBox.Left - iconBox.Height; x < iconBox.Right; x += 5)
                    context.DrawLine(pen, new Point(x, iconBox.Bottom), new Point(x + iconBox.Height, iconBox.Top));
            }
            context.DrawRectangle(null, new Pen(new SolidColorBrush(iconRim), 1), new Rect(iconBox.X + .5, iconBox.Y + .5, iconBox.Width - 1, iconBox.Height - 1));
            var glyph = new Rect(iconBox.X + 7, iconBox.Y + 7, 20, 20);
            GlassIcons.Draw(context, GlassCallsUi.Icons[Index], glyph, new SolidColorBrush(inkName), .7);
            MainframeTheme.GlassTyper.Draw(context, GlassCallsUi.Names[Index].ToUpperInvariant(), MainframeTheme.GlassFonts.CallsRow, new SolidColorBrush(inkName), new Rect(box.X + 52, box.Y + 7, box.Width - 52 - (On ? 52 : 12), 15), TextAlignment.Left, 1, true);
            MainframeTheme.GlassTyper.Draw(context, GlassCallsUi.Tips[Index], MainframeTheme.GlassFonts.CallsTip, new SolidColorBrush(soft), new Rect(box.X + 52, box.Y + 25, box.Width - 52 - (On ? 52 : 12), 12), TextAlignment.Left, 1, true);
            if (On) MainframeTheme.GlassTyper.Draw(context, "LIVE", MainframeTheme.GlassFonts.CallsLive, new SolidColorBrush(cyan), new Rect(box.Right - 46, box.Y, 34, box.Height), TextAlignment.Right);
        }
    }

    internal sealed class GlassCallsCheck : Control
    {
        private static readonly Color Red = Color.FromArgb(255, 255, 95, 88), Cyan = Color.FromArgb(255, 94, 240, 246), Deep = Color.FromArgb(255, 22, 10, 14), Ink = Color.FromArgb(255, 255, 138, 132), Hot = Color.FromArgb(255, 255, 179, 174);
        internal string Text;
        internal bool Checked;
        private readonly GlassTween tween;
        private bool pressed, wasChecked;
        private double tickAt = double.NegativeInfinity;
        private bool tickPending;
        public GlassCallsCheck()
        {
            Focusable = true; Cursor = new Cursor(StandardCursorType.Hand);
            tween = new GlassTween(InvalidateVisual);
            PointerPressed += (_, e) => { if (e.GetCurrentPoint(this).Properties.IsLeftButtonPressed) { Focus(); pressed = true; tween.Value("press", 1, 60, GlassEase.Back, Environment.TickCount, GlassKind.Move); InvalidateVisual(); } };
            PointerReleased += (_, _) => { pressed = false; tween.Value("press", 0, 240, GlassEase.Back, Environment.TickCount, GlassKind.Move); InvalidateVisual(); };
            PointerEntered += (_, _) => { tween.Value("hover", 1, 150, GlassEase.Out, Environment.TickCount); InvalidateVisual(); };
            PointerExited += (_, _) => { tween.Value("hover", 0, 150, GlassEase.Out, Environment.TickCount); InvalidateVisual(); };
        }
        internal void Set(bool value)
        {
            if (Checked == value) return;
            Checked = value;
            if (value && !wasChecked) { tickAt = Environment.TickCount; tickPending = true; }
            wasChecked = value;
            InvalidateVisual();
        }
        public override void Render(DrawingContext context)
        {
            var box = new Rect(0, 0, Bounds.Width, Bounds.Height);
            if (box.Width <= 0 || box.Height <= 0) return;
            double now = Environment.TickCount;
            double hover = tween.Value("hover", IsPointerOver ? 1 : 0, 150, GlassEase.Out, now, GlassKind.Look);
            double press = tween.Value("press", pressed ? 1 : 0, 60, GlassEase.Back, now, GlassKind.Move);
            double tick = 1;
            if (tickAt != double.NegativeInfinity)
            {
                tick = tickPending ? tween.Play("tick", 300, GlassEase.Back, now, GlassKind.Move) : tween.Value("tick", 1, 300, GlassEase.Back, now, GlassKind.Move);
                tickPending = false;
                if (tick >= 1) tickAt = double.NegativeInfinity;
            }
            int look = MainframeTheme.GlassShade;
            Color red = Red, cyan = Cyan, deep = Deep, ink = Ink, hot = Hot;
            if (look > 0) { red = MainframeTheme.MapGlass(red, look); cyan = MainframeTheme.MapGlass(cyan, look); deep = MainframeTheme.MapGlass(deep, look); ink = MainframeTheme.MapGlass(ink, look); hot = MainframeTheme.MapGlass(hot, look); }
            Color label = Color.FromArgb((byte)Math.Round(ink.A + (hot.A - ink.A) * hover), (byte)Math.Round(ink.R + (hot.R - ink.R) * hover), (byte)Math.Round(ink.G + (hot.G - ink.G) * hover), (byte)Math.Round(ink.B + (hot.B - ink.B) * hover));
            double scale = 1 - .06 * press;
            using (context.PushTransform(Matrix.CreateScale(scale, scale) * Matrix.CreateTranslation(box.Width * (1 - scale) / 2, box.Height * (1 - scale) / 2)))
            {
                var mark = new Rect(0, (box.Height - 16) / 2, 16, 16);
                double ts = Checked && tickAt != double.NegativeInfinity ? .55 + .45 * GlassEase.Back.At(Math.Max(0, Math.Min(1, tick))) : 1;
                if (ts != 1) using (context.PushTransform(Matrix.CreateScale(ts, ts) * Matrix.CreateTranslation(mark.Center.X * (1 - ts), mark.Center.Y * (1 - ts))))
                    PaintMark(context, mark, Checked, red, cyan, deep);
                else PaintMark(context, mark, Checked, red, cyan, deep);
                MainframeTheme.GlassTyper.Draw(context, Text, MainframeTheme.GlassFonts.CallsCheck, new SolidColorBrush(label), new Rect(26, 0, box.Width - 26, box.Height));
            }
            if (IsKeyboardFocusWithin) context.DrawRectangle(null, new Pen(new SolidColorBrush(cyan), 1), new Rect(-2.5, -2.5, box.Width + 5, box.Height + 5));
        }
        private void PaintMark(DrawingContext context, Rect b, bool on, Color red, Color cyan, Color deep)
        {
            if (on)
            {
                context.FillRectangle(new SolidColorBrush(cyan), b);
                context.DrawRectangle(new SolidColorBrush(deep), null, new Rect(b.X + 4, b.Y + 4, b.Width - 8, b.Height - 8));
                context.DrawRectangle(null, new Pen(new SolidColorBrush(cyan), 1), new Rect(b.X + .5, b.Y + .5, b.Width - 1, b.Height - 1));
            }
            else context.DrawRectangle(null, new Pen(new SolidColorBrush(red), 1), new Rect(b.X + .5, b.Y + .5, b.Width - 1, b.Height - 1));
        }
    }

    internal sealed class GlassCallsCta : Control
    {
        private static readonly Color Cyan = Color.FromArgb(255, 94, 240, 246), Hot = Color.FromArgb(255, 162, 248, 251), Ink = Color.FromArgb(255, 6, 18, 26);
        internal string Text, KeyCap;
        internal bool Lit;
        private readonly GlassTween tween;
        private bool pressed, wasLit;
        private double chargeAt = double.NegativeInfinity;
        private bool chargePending;
        public GlassCallsCta()
        {
            Focusable = true; Cursor = new Cursor(StandardCursorType.Hand);
            tween = new GlassTween(InvalidateVisual);
            PointerPressed += (_, e) => { if (e.GetCurrentPoint(this).Properties.IsLeftButtonPressed) { Focus(); pressed = true; tween.Value("press", 1, 60, GlassEase.Back, Environment.TickCount, GlassKind.Move); InvalidateVisual(); } };
            PointerReleased += (_, _) => { pressed = false; tween.Value("press", 0, 240, GlassEase.Back, Environment.TickCount, GlassKind.Move); InvalidateVisual(); };
            PointerEntered += (_, _) => { tween.Value("hover", 1, 150, GlassEase.Out, Environment.TickCount); InvalidateVisual(); };
            PointerExited += (_, _) => { tween.Value("hover", 0, 150, GlassEase.Out, Environment.TickCount); InvalidateVisual(); };
        }
        internal void SetLit(bool lit)
        {
            if (Lit == lit) return;
            Lit = lit;
            if (lit && !wasLit) { chargeAt = Environment.TickCount; chargePending = true; }
            wasLit = lit;
            InvalidateVisual();
        }
        public override void Render(DrawingContext context)
        {
            var box = new Rect(0, 0, Bounds.Width, Bounds.Height);
            if (box.Width <= 0 || box.Height <= 0) return;
            double now = Environment.TickCount;
            double hover = tween.Value("hover", IsPointerOver ? 1 : 0, 150, GlassEase.Out, now, GlassKind.Look);
            double press = tween.Value("press", pressed ? 1 : 0, 60, GlassEase.Back, now, GlassKind.Move);
            double charge = 1;
            if (chargeAt != double.NegativeInfinity)
            {
                charge = chargePending ? tween.Play("charge", 460, GlassEase.Out, now, GlassKind.Look) : tween.Value("charge", 1, 460, GlassEase.Out, now, GlassKind.Look);
                chargePending = false;
                if (charge >= 1) chargeAt = double.NegativeInfinity;
            }
            int look = MainframeTheme.GlassShade;
            Color cyan = Cyan, hot = Hot, ink = Ink;
            if (look > 0) { cyan = MainframeTheme.MapGlass(cyan, look); hot = MainframeTheme.MapGlass(hot, look); ink = MainframeTheme.MapGlass(ink, look); }
            Color fill = Color.FromArgb((byte)Math.Round(cyan.A + (hot.A - cyan.A) * hover), (byte)Math.Round(cyan.R + (hot.R - cyan.R) * hover), (byte)Math.Round(cyan.G + (hot.G - cyan.G) * hover), (byte)Math.Round(cyan.B + (hot.B - cyan.B) * hover));
            double scale = 1 - .015 * press;
            using (context.PushTransform(Matrix.CreateScale(scale, scale) * Matrix.CreateTranslation(box.Width * (1 - scale) / 2, box.Height * (1 - scale) / 2)))
            {
                var shape = MainframeTheme.CutBottomRight(box, 10);
                context.DrawGeometry(new SolidColorBrush(fill), null, shape);
                if (chargeAt != double.NegativeInfinity && charge < 1)
                {
                    double x = box.Width * (-1 + 2 * GlassEase.Out.At(charge));
                    using (context.PushGeometryClip(shape))
                        context.FillRectangle(new SolidColorBrush(Color.FromArgb(153, 255, 255, 255)), new Rect(x, 0, box.Width, box.Height));
                }
                var font = MainframeTheme.GlassFonts.CallsCta;
                double keyW = string.IsNullOrEmpty(KeyCap) ? 0 : Math.Max(20, MainframeTheme.GlassTyper.Measure(KeyCap, MainframeTheme.GlassFonts.CallsKey) + 10);
                double padL = 14, padR = 14;
                MainframeTheme.GlassTyper.Draw(context, Text, font, new SolidColorBrush(ink), new Rect(padL, (box.Height - font.Line) / 2, box.Width, font.Line));
                if (keyW > 0)
                {
                    var k = new Rect(box.Width - padR - keyW, (box.Height - 20) / 2, keyW, 20);
                    context.DrawRectangle(null, new Pen(new SolidColorBrush(Color.FromArgb(166, 6, 18, 26)), 1), new Rect(k.X + .5, k.Y + .5, k.Width - 1, k.Height - 1));
                    MainframeTheme.GlassTyper.Draw(context, KeyCap, MainframeTheme.GlassFonts.CallsKey, new SolidColorBrush(ink), k, TextAlignment.Center);
                }
            }
            if (IsKeyboardFocusWithin) context.DrawRectangle(null, new Pen(new SolidColorBrush(cyan), 1), new Rect(-2.5, -2.5, box.Width + 5, box.Height + 5));
        }
    }

    internal sealed class GlassCallsPage : Canvas
    {
        private readonly DispatcherTimer timer = new DispatcherTimer { Interval = TimeSpan.FromMilliseconds(33) };
        private readonly GlassCallsPortrait portrait;
        private readonly GlassCallsRow[] rows = new GlassCallsRow[5];
        private readonly GlassCallsCheck[] checks = new GlassCallsCheck[2];
        private readonly GlassCallsCta cta;
        private int picked, last = -1;
        private double enterAt = double.NaN, runAt = double.NegativeInfinity;
        private bool entered;
        private readonly GlassTween tween;
        internal bool CallMode, VoiceInMic;
        internal int Live = 1;
        internal string CallName = "Squad VC";
        internal TimeSpan Elapsed = TimeSpan.FromSeconds(267);
        internal int Picked { get { return picked; } }
        internal string CtaText { get { return cta.Text; } }
        internal Control RowAt(int index) { return rows[index]; }
        internal Control CheckAt(int index) { return checks[index]; }
        internal GlassCallsPortrait Portrait { get { return portrait; } }
        internal Func<PixelPoint?> ScreenPointer { set { portrait.ScreenPointer = value; } }
        internal Control Cta { get { return cta; } }
        internal int RunCount { get; private set; }
        internal bool Ticking { get { return timer.IsEnabled; } }
        internal bool CallModeOn { get { return CallMode; } }
        internal bool VoiceMicOn { get { return VoiceInMic; } }
        internal string PortraitStatus { get { return portrait.StatusText; } }
        internal string PortraitClock { get { return portrait.ClockText; } }
        internal bool PortraitLive { get { return portrait.Live; } }
        internal double PortraitSweep { get { return portrait.Sweep; } }
        internal Rect PortraitBounds { get { return new Rect(0, 0, 438, 220); } }
        internal event Action Changed;
        public GlassCallsPage()
        {
            Width = 438; Height = 704; Focusable = false; ClipToBounds = true;
            tween = new GlassTween(InvalidateVisual);
            CallMode = true; VoiceInMic = false; Live = 1;
            portrait = new GlassCallsPortrait();
            Put(portrait, 0, 0, 438, 220);
            double headW = MainframeTheme.GlassTyper.Measure("CALL HER", MainframeTheme.GlassFonts.CallsHead);
            var title = new GlassCallsTitle { Text = "CALL HER" };
            AutomationProperties.SetName(title, "CALL HER");
            Put(title, 0, 235, Math.Max(140, Math.Ceiling(headW) + 12), 28);
            var count = new GlassCaption { Text = "[5]", Face = MainframeTheme.GlassFonts.CallsCount, Ink = MainframeTheme.GlassCyan };
            AutomationProperties.SetName(count, "5 call modes");
            Put(count, 107, 239.5, 40, 19);
            for (int i = 0; i < 5; i++)
            {
                int at = i;
                rows[i] = new GlassCallsRow { Index = i };
                AutomationProperties.SetName(rows[i], GlassCallsUi.Names[i]);
                Put(rows[i], 0, 274 + i * 52, 438, 46);
                rows[i].PointerPressed += (_, e) => { if (e.GetCurrentPoint(rows[i]).Properties.IsLeftButtonPressed) { Pick(at); } };
            }
            cta = new GlassCallsCta { KeyCap = "F" };
            Put(cta, 0, 542, 438, 42);
            cta.PointerPressed += (_, e) => { if (e.GetCurrentPoint(cta).Properties.IsLeftButtonPressed) { cta.Focus(); Run(); } };
            var sub = new GlassCaption { Text = "IN YOUR CALLS", Face = MainframeTheme.GlassFonts.CallsSub, Ink = new SolidColorBrush(Color.FromArgb(255, 232, 66, 63)) };
            Put(sub, 0, 600, 200, 12.1);
            checks[0] = new GlassCallsCheck { Text = "CALL MODE (BETA)" };
            Put(checks[0], 0, 622.1, 26 + Math.Ceiling(MainframeTheme.GlassTyper.Measure("CALL MODE (BETA)", MainframeTheme.GlassFonts.CallsCheck)), 16);
            AutomationProperties.SetName(checks[0], "CALL MODE (BETA)");
            checks[1] = new GlassCallsCheck { Text = "HER VOICE IN YOUR MIC" };
            Put(checks[1], 171, 622.1, 26 + Math.Ceiling(MainframeTheme.GlassTyper.Measure("HER VOICE IN YOUR MIC", MainframeTheme.GlassFonts.CallsCheck)), 16);
            AutomationProperties.SetName(checks[1], "HER VOICE IN YOUR MIC");
            checks[0].PointerPressed += (_, e) => { if (e.GetCurrentPoint(checks[0]).Properties.IsLeftButtonPressed) Flip(true); };
            checks[1].PointerPressed += (_, e) => { if (e.GetCurrentPoint(checks[1]).Properties.IsLeftButtonPressed) Flip(false); };
            Refresh();
            portrait.Step(0);
            portrait.InvalidateVisual();
            timer.Tick += delegate { double now = Environment.TickCount; portrait.Step(now); Posed(now); };
        }
        private void Put(Control control, double x, double y, double w, double h)
        {
            Canvas.SetLeft(control, x); Canvas.SetTop(control, y);
            control.Width = w; control.Height = h;
            Children.Add(control);
        }
        internal void Pick(int mode) { if (mode < 0 || mode >= rows.Length) return; picked = mode; Refresh(); Changed?.Invoke(); }
        internal void Run()
        {
            int bit = 1 << picked;
            Live = (Live & bit) != 0 ? Live & ~bit : Live | bit;
            runAt = Environment.TickCount;
            RunCount++;
            if (!MainframeTheme.Silent) Sfx.Play(Cue.Click);
            Refresh(); Changed?.Invoke();
        }
        internal void Flip(bool callMode)
        {
            if (callMode) CallMode = !CallMode; else VoiceInMic = !VoiceInMic;
            if (!MainframeTheme.Silent) Sfx.Play(Cue.Click);
            Refresh(); Changed?.Invoke();
        }
        private void Refresh()
        {
            for (int i = 0; i < rows.Length; i++)
            {
                rows[i].On = (Live & (1 << i)) != 0;
                rows[i].SetPicked(i == picked);
            }
            checks[0].Set(CallMode); checks[1].Set(VoiceInMic);
            bool live = (Live & (1 << picked)) != 0;
            cta.Text = GlassCallsUi.ButtonText(picked, live);
            cta.SetLit(live);
            string callName = string.IsNullOrEmpty(CallName) ? "" : " · " + CallName.ToUpperInvariant();
            string text = (Live & 2) != 0 ? "FULL SIZE" + callName : (Live & 1) != 0 ? "IN CALL" + callName : (Live & 4) != 0 ? "ON CAMERA IN YOUR CALLS" : (Live & 8) != 0 ? "IN YOUR ROOM" : "IDLE";
            portrait.StatusText = text;
            portrait.Elapsed = Elapsed;
            portrait.SetLive(text != "IDLE", Environment.TickCount);
            portrait.InvalidateVisual();
        }
        internal void Enter(double now)
        {
            enterAt = now; entered = true;
            if (MainframeTheme.Motion == GlassMotionMode.Full) portrait.BeginConnect(now);
            Refresh();
            Posed(now);
            if (!MainframeTheme.MotionOff) timer.Start();
            InvalidateVisual();
        }
        internal void Leave() { timer.Stop(); }
        internal void Settle()
        {
            enterAt = double.NaN;
            portrait.Finish();
            Posed(double.PositiveInfinity);
            timer.Stop();
        }
        internal double RunAge(double now) { return now - runAt; }
        private void Posed(double now)
        {
            bool moving = entered && !MainframeTheme.MotionOff && MainframeTheme.Motion != GlassMotionMode.Light && !double.IsNaN(enterAt) && now >= enterAt && now < enterAt + 420;
            double ms = now - enterAt;
            if (moving)
            {
                foreach (Control child in Children)
                {
                    double top = Canvas.GetTop(child);
                    double delay = top >= 274 && top < 530 ? 80 + (top - 274) / 52 * 40 : top >= 530 ? 220 : 0;
                    double k = Math.Max(0, Math.Min(1, (ms - delay) / 200.0));
                    child.Opacity = k;
                    child.RenderTransform = new TranslateTransform(0, 12 * (1 - k));
                }
                last = 0;
            }
            else if (last != 1)
            {
                foreach (Control child in Children) { child.Opacity = 1; child.RenderTransform = null; }
                last = 1;
            }
            double runAge = now - runAt;
            if (entered && !MainframeTheme.MotionOff && MainframeTheme.Motion == GlassMotionMode.Full && runAge >= 0 && runAge < 460 && picked >= 0 && picked < rows.Length)
                rows[picked].InvalidateVisual();
        }
    }
}
