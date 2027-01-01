using System;
using System.Globalization;
using System.IO;
using Avalonia;
using Avalonia.Automation;
using Avalonia.Controls;
using Avalonia.Input;
using Avalonia.Media;
using Avalonia.Media.Imaging;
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
        internal static double SliceOpacity(double t) { return 1 - GlassEase.Steps1.At(Math.Max(0, Math.Min(1, t))); }
        internal static double Flash(double t) { double[] offsets = { 0, .15, 1 }, keys = { 0, .28, 0 }; return Keys(t, offsets, keys, GlassEase.Linear); }
        internal static double CallScanY(double t) { return 218 * GlassEase.Out.At(Math.Max(0, Math.Min(1, t))); }
        internal static double CallScanOpacity(double t) { double[] offsets = { 0, .8, 1 }, keys = { 1, 1, 0 }; return Keys(t, offsets, keys, GlassEase.Out); }
        internal static double RowDelay(int index, bool boot)
        {
            return (boot ? 300 : 0) + (index >= 11 ? 270 : 50 + index * 20);
        }
        private static double Keys(double t, double[] offsets, double[] keys, GlassCurve curve)
        {
            if (t <= offsets[0]) return keys[0];
            for (int i = 1; i < offsets.Length; i++)
                if (t <= offsets[i])
                {
                    double u = (t - offsets[i - 1]) / (offsets[i] - offsets[i - 1]);
                    return keys[i - 1] + (keys[i] - keys[i - 1]) * curve.At(u);
                }
            return keys[keys.Length - 1];
        }
        private static double Keys(double t, double[] offsets, double[] keys)
        {
            return Keys(t, offsets, keys, GlassEase.Steps1);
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
        private readonly GlassTween tween;
        internal bool Live;
        internal string StatusText = "IDLE";
        internal TimeSpan Elapsed;
        internal double Sweep;
        internal Point? AimPoint;
        internal Func<PixelPoint?> ScreenPointer;
        internal Point GazeLeft, GazeRight;
        private double gazeAt = double.NaN;
        private bool seen;
        private double liveAt = double.NaN;
        private double statusSeen = double.NaN;
        private int lastSecond = -1;
        private string clockText = "--:--";
        internal static Bitmap Art() { return GlassFace.Plate(); }
        public GlassCallsPortrait()
        {
            Focusable = false; Cursor = new Cursor(StandardCursorType.Hand);
            tween = new GlassTween(InvalidateVisual);
            PointerEntered += (_, _) => { tween.Value("hover", 1, 150, GlassEase.Out, Environment.TickCount); InvalidateVisual(); };
            PointerExited += (_, _) => { tween.Value("hover", 0, 150, GlassEase.Out, Environment.TickCount); InvalidateVisual(); };
            PointerMoved += (_, e) => { AimPoint = e.GetPosition(this); InvalidateVisual(); };
        }
        internal void Aim(Point at) { AimPoint = at; UpdateGaze(Environment.TickCount, true); InvalidateVisual(); }
        private bool ReadCursor(out Point at)
        {
            at = default(Point);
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
        private bool UpdateGaze(double now, bool snap = false)
        {
            if (!snap && now == gazeAt) return false;
            double dt = double.IsNaN(gazeAt) ? 16 : Math.Min(80, Math.Max(0, now - gazeAt));
            bool has = ReadCursor(out Point at);
            bool off = MainframeTheme.MotionOff;
            var frame = new Rect(0, 0, 438, 220);
            Point left = default(Point), right = default(Point);
            if (has && !off)
            {
                left = GlassFace.Aim(at, frame, false, 0);
                right = GlassFace.Aim(at, frame, false, 1);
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
            bool gazeMoved = UpdateGaze(now);
            int second = (int)Math.Max(0, Elapsed.TotalSeconds);
            string clock = Live ? GlassCallsUi.Clock(Elapsed) : "--:--";
            double sweep = ((now * .038) % 280) - 30;
            bool motion = !MainframeTheme.MotionOff;
            bool sweepChanged = motion && Math.Abs(sweep - Sweep) > .001;
            if (gazeMoved || sweepChanged || Math.Abs(hover - Hover) > .001 || second != lastSecond || clock != clockText)
            {
                Hover = hover; lastSecond = second; clockText = clock; Sweep = sweep;
                InvalidateVisual();
            }
        }
        internal double Hover;
        private void Scene(DrawingContext context, Rect box, Color deep) { GlassFace.Draw(context, box, false, deep, GazeLeft, GazeRight); }
        private static readonly Rect[] Slices = { new Rect(0, 38, 438, 14), new Rect(0, 104, 438, 8), new Rect(0, 150, 438, 18) };
        private static readonly double[] SliceShift = { 10, -14, 7 };
        private void Connect(DrawingContext context, Rect box, double now, Color cyan, Color deep)
        {
            double age = now - ConnectAt;
            for (int i = 0; i < Slices.Length; i++)
            {
                double t = (age - (i == 1 ? 40 : i == 2 ? 20 : 0)) / 280.0;
                if (t < 0 || t >= 1) continue;
                double opacity = GlassCallsUi.SliceOpacity(t);
                if (opacity <= 0) continue;
                double shift = GlassCallsUi.Slice(t, SliceShift[i]);
                using (context.PushOpacity(opacity))
                using (context.PushClip(Slices[i]))
                {
                    Scene(context, new Rect(shift, 0, box.Width, box.Height), deep);
                    context.FillRectangle(new SolidColorBrush(Color.FromArgb(56, cyan.R, cyan.G, cyan.B)), Slices[i]);
                }
            }
            double flash = age / 300.0;
            if (flash >= 0 && flash < 1)
            {
                double ink = GlassCallsUi.Flash(flash);
                if (ink > 0) context.FillRectangle(new SolidColorBrush(Color.FromArgb((byte)Math.Round(ink * 255), cyan.R, cyan.G, cyan.B)), box);
            }
            double scan = age / 460.0;
            if (scan < 0 || scan >= 1) return;
            double glow = GlassCallsUi.CallScanOpacity(scan);
            if (glow <= 0) return;
            double y = GlassCallsUi.CallScanY(scan);
            for (double spread = 7; spread > 0; spread -= 3.5)
                context.FillRectangle(new SolidColorBrush(Color.FromArgb((byte)Math.Round(glow * 26), cyan.R, cyan.G, cyan.B)), new Rect(0, y - spread, box.Width, 2 + spread * 2));
            context.FillRectangle(new SolidColorBrush(Color.FromArgb((byte)Math.Round(glow * 255), cyan.R, cyan.G, cyan.B)), new Rect(0, y, box.Width, 2));
        }
        public override void Render(DrawingContext context)
        {
            var box = new Rect(0, 0, Bounds.Width, Bounds.Height);
            if (box.Width <= 0 || box.Height <= 0) return;
            using (context.PushClip(box))
            {
                double now = Environment.TickCount;
                UpdateGaze(now);
                double hov = tween.Value("hover", IsPointerOver ? 1 : 0, 150, GlassEase.Out, now, GlassKind.Look);
                Hover = hov;
                int look = MainframeTheme.GlassShade;
                Color red = Red, cyan = Cyan, gold = Gold, deep = Deep;
                if (look > 0) { red = MainframeTheme.MapGlass(red, look); cyan = MainframeTheme.MapGlass(cyan, look); gold = MainframeTheme.MapGlass(gold, look); deep = MainframeTheme.MapGlass(deep, look); }
                Scene(context, box, deep);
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
                    Connect(context, box, now, cyan, deep);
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
    }

    internal sealed class GlassCallsRow : Control
    {
        private static readonly Color Red = Color.FromArgb(255, 255, 95, 88), Cyan = Color.FromArgb(255, 94, 240, 246);
        internal int Index;
        internal bool Picked, On;
        internal event Action Activated;
        private readonly GlassTween tween;
        private bool pressed, wasPicked;
        private double lockAt = double.NegativeInfinity;
        private bool lockPending;
        public GlassCallsRow()
        {
            Focusable = true; Cursor = new Cursor(StandardCursorType.Hand);
            tween = new GlassTween(InvalidateVisual);
            PointerPressed += (_, e) => { if (!e.GetCurrentPoint(this).Properties.IsLeftButtonPressed) return; Focus(); pressed = true; tween.Value("press", 1, 60, GlassEase.Back, Environment.TickCount, GlassKind.Move); InvalidateVisual(); MainframeTheme.KeyboardUsed = false; Activate(); };
            PointerReleased += (_, e) => { if (!pressed) return; pressed = false; tween.Value("press", 0, 240, GlassEase.Back, Environment.TickCount, GlassKind.Move); InvalidateVisual(); };
            PointerCaptureLost += (_, _) => { if (!pressed) return; pressed = false; tween.Value("press", 0, 240, GlassEase.Back, Environment.TickCount, GlassKind.Move); InvalidateVisual(); };
            PointerEntered += (_, _) => { InvalidateVisual(); };
            PointerExited += (_, _) => { InvalidateVisual(); };
        }
        internal void SetPicked(bool picked)
        {
            if (Picked == picked) return;
            Picked = picked;
            if (picked && !wasPicked) { lockAt = Environment.TickCount; lockPending = true; }
            wasPicked = picked;
            InvalidateVisual();
        }
        private void Activate()
        {
            if (!MainframeTheme.Silent) Sfx.Play(Cue.Click);
            if (Activated != null) Program.Guard(Activated);
        }
        protected override void OnKeyDown(KeyEventArgs e)
        {
            if (e.Key == Key.Enter || e.Key == Key.Space) { MainframeTheme.KeyboardUsed = true; Activate(); e.Handled = true; return; }
            base.OnKeyDown(e);
        }
        internal static double LockScaleOf(double t) { return 1.16 + (1 - 1.16) * GlassEase.Back.At(Math.Max(0, Math.Min(1, t))); }
        internal static double LockPivot(double centre, double scale) { return centre * (1 - scale); }
        public override void Render(DrawingContext context)
        {
            var box = new Rect(0, 0, Bounds.Width, Bounds.Height);
            if (box.Width <= 0 || box.Height <= 0) return;
            context.FillRectangle(Brushes.Transparent, box);
            double now = Environment.TickCount;
            double press = tween.Value("press", pressed ? 1 : 0, 60, GlassEase.Back, now, GlassKind.Move);
            bool lit = Picked || On, full = MainframeTheme.Motion == GlassMotionMode.Full;
            int look = MainframeTheme.GlassShade;
            Color restFill = Color.FromArgb(41, 90, 18, 28), onFill = Color.FromArgb(15, 94, 240, 246);
            Color restRim = Color.FromArgb(61, 255, 95, 88), hotRim = Color.FromArgb(178, 255, 95, 88), onRim = Color.FromArgb(115, 94, 240, 246);
            Color inkName = Red, soft = Color.FromArgb(255, 201, 116, 111), cyan = Cyan, rose = Color.FromArgb(255, 255, 93, 102);
            Color iconFill = Color.FromArgb(153, 40, 8, 14), iconStripe = Color.FromArgb(26, 255, 95, 88), iconRim = Color.FromArgb(140, 255, 93, 102);
            if (look > 0)
            {
                restFill = MainframeTheme.MapGlass(restFill, look); onFill = MainframeTheme.MapGlass(onFill, look);
                restRim = MainframeTheme.MapGlass(restRim, look); hotRim = MainframeTheme.MapGlass(hotRim, look); onRim = MainframeTheme.MapGlass(onRim, look);
                inkName = MainframeTheme.MapGlass(inkName, look); soft = MainframeTheme.MapGlass(soft, look); cyan = MainframeTheme.MapGlass(cyan, look);
                rose = MainframeTheme.MapGlass(rose, look);
                iconFill = MainframeTheme.MapGlass(iconFill, look); iconStripe = MainframeTheme.MapGlass(iconStripe, look); iconRim = MainframeTheme.MapGlass(iconRim, look);
            }
            Color fill = tween.Value("fill", lit ? onFill : restFill, 150, GlassEase.Out, now, GlassKind.Look);
            Color rim = tween.Value("rim", lit ? onRim : IsPointerOver ? hotRim : restRim, 150, GlassEase.Out, now, GlassKind.Look);
            double scale = 1 - .015 * press;
            using (context.PushTransform(Matrix.CreateScale(scale, scale) * Matrix.CreateTranslation(box.Width * (1 - scale) / 2, box.Height * (1 - scale) / 2)))
            {
                context.FillRectangle(new SolidColorBrush(fill), box);
                context.DrawRectangle(null, new Pen(new SolidColorBrush(rim), 1), new Rect(.5, .5, box.Width - 1, box.Height - 1));
                double rail = tween.Value("rail", IsPointerOver || lit ? 1 : 0, 200, GlassEase.Out, now, GlassKind.Move);
                if (rail > .001)
                {
                    Color railColour = tween.Value("rc", lit ? cyan : Red, 150, GlassEase.Linear, now, GlassKind.Move);
                    double h = (box.Height - 14) * rail;
                    context.FillRectangle(new SolidColorBrush(railColour), new Rect(box.X, box.Y + box.Height / 2 - h / 2, 2, h));
                }
                var iconBox = new Rect(6, 6, 34, 34);
                context.FillRectangle(new SolidColorBrush(iconFill), iconBox);
                MainframeTheme.GlassStripes(context, new RectangleGeometry(iconBox), iconBox, iconStripe, 1.5, 5);
                context.DrawRectangle(null, new Pen(new SolidColorBrush(iconRim), 1), new Rect(iconBox.X + .5, iconBox.Y + .5, iconBox.Width - 1, iconBox.Height - 1));
                GlassIcons.Draw(context, GlassCallsUi.Icons[Index], new Rect(iconBox.X + 7, iconBox.Y + 7, 20, 20), new SolidColorBrush(rose), .7);
                double right = On ? 52 : 12;
                MainframeTheme.GlassTyper.Draw(context, GlassCallsUi.Names[Index].ToUpperInvariant(), MainframeTheme.GlassFonts.CallsRow, new SolidColorBrush(inkName), new Rect(box.X + 52, box.Y + 7, box.Width - 52 - right, 15), TextAlignment.Left, 1, true);
                MainframeTheme.GlassTyper.Draw(context, GlassCallsUi.Tips[Index], MainframeTheme.GlassFonts.CallsTip, new SolidColorBrush(soft), new Rect(box.X + 52, box.Y + 25, box.Width - 52 - right, 12), TextAlignment.Left, 1, true);
                if (On)
                {
                    var liveFont = MainframeTheme.GlassFonts.CallsLive;
                    MainframeTheme.GlassTyper.Draw(context, "LIVE", liveFont, new SolidColorBrush(cyan), new Rect(box.Right - 46, box.Y + (box.Height - liveFont.Line) / 2, 34, liveFont.Line), TextAlignment.Right);
                }
            }
            if (Picked)
            {
                double lt = 1;
                if (lockAt != double.NegativeInfinity)
                {
                    double ms = full ? 280 : 160;
                    lt = lockPending ? tween.Play("lock", ms, GlassEase.Back, now, GlassKind.Move) : tween.Value("lock", 1, ms, GlassEase.Back, now, GlassKind.Move);
                    lockPending = false;
                    if (lt >= 1) lockAt = double.NegativeInfinity;
                }
                var br = new Rect(box.X - 5, box.Y - 5, box.Width + 10, box.Height + 10);
                double k = full ? LockScaleOf(lt) : 1;
                using (context.PushOpacity(full ? GlassEase.Back.At(lt) : GlassEase.Linear.At(lt)))
                    using (context.PushTransform(Matrix.CreateScale(k, k) * Matrix.CreateTranslation(LockPivot(br.Center.X, k), LockPivot(br.Center.Y, k))))
                        MainframeTheme.Brackets(context, br, new SolidColorBrush(cyan), 12, 2);
            }
            if (IsKeyboardFocusWithin && MainframeTheme.KeyboardUsed)
                context.DrawRectangle(null, new Pen(new SolidColorBrush(cyan), 1), new Rect(-2.5, -2.5, box.Width + 5, box.Height + 5));
        }
    }

    internal sealed class GlassCallsCheck : Control
    {
        private static readonly Color Red = Color.FromArgb(255, 255, 95, 88), Cyan = Color.FromArgb(255, 94, 240, 246), Deep = Color.FromArgb(255, 22, 10, 14), Ink = Color.FromArgb(255, 255, 138, 132), Hot = Color.FromArgb(255, 255, 179, 174);
        internal string Text;
        internal bool Checked, Usable = true;
        internal event Action Activated;
        private readonly GlassTween tween;
        private bool pressed, wasChecked;
        private double tickAt = double.NegativeInfinity;
        private bool tickPending;
        public GlassCallsCheck()
        {
            Focusable = true; Cursor = new Cursor(StandardCursorType.Hand);
            tween = new GlassTween(InvalidateVisual);
            PointerPressed += (_, e) => { if (!e.GetCurrentPoint(this).Properties.IsLeftButtonPressed) return; Focus(); pressed = true; tween.Value("press", 1, 60, GlassEase.Back, Environment.TickCount, GlassKind.Move); InvalidateVisual(); MainframeTheme.KeyboardUsed = false; if (Activated != null) Program.Guard(Activated); };
            PointerReleased += (_, e) => { if (!pressed) return; pressed = false; tween.Value("press", 0, 240, GlassEase.Back, Environment.TickCount, GlassKind.Move); InvalidateVisual(); };
            PointerCaptureLost += (_, _) => { if (!pressed) return; pressed = false; tween.Value("press", 0, 240, GlassEase.Back, Environment.TickCount, GlassKind.Move); InvalidateVisual(); };
            PointerEntered += (_, _) => { tween.Value("hover", 1, 150, GlassEase.Out, Environment.TickCount); InvalidateVisual(); };
            PointerExited += (_, _) => { tween.Value("hover", 0, 150, GlassEase.Out, Environment.TickCount); InvalidateVisual(); };
        }
        internal void SetUsable(bool usable)
        {
            if (Usable == usable) return;
            Usable = usable; Focusable = usable; Cursor = usable ? new Cursor(StandardCursorType.Hand) : Cursor.Default;
            InvalidateVisual();
        }
        internal void Set(bool value)
        {
            if (Checked == value) return;
            Checked = value;
            if (value && !wasChecked) { tickAt = Environment.TickCount; tickPending = true; }
            wasChecked = value;
            InvalidateVisual();
        }
        protected override void OnKeyDown(KeyEventArgs e)
        {
            if (!Usable) { base.OnKeyDown(e); return; }
            if (e.Key == Key.Enter || e.Key == Key.Space)
            {
                MainframeTheme.KeyboardUsed = true;
                if (Activated != null) Program.Guard(Activated);
                e.Handled = true; return;
            }
            base.OnKeyDown(e);
        }
        public override void Render(DrawingContext context)
        {
            var box = new Rect(0, 0, Bounds.Width, Bounds.Height);
            if (box.Width <= 0 || box.Height <= 0) return;
            context.FillRectangle(Brushes.Transparent, box);
            double now = Environment.TickCount;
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
            Color label = tween.Value("ink", Usable && IsPointerOver ? hot : ink, 150, GlassEase.Out, now, GlassKind.Look);
            if (!Usable) label = Color.FromArgb(153, label.R, label.G, label.B);
            double scale = 1 - .06 * press;
            using (context.PushTransform(Matrix.CreateScale(scale, scale) * Matrix.CreateTranslation(box.Width * (1 - scale) / 2, box.Height * (1 - scale) / 2)))
            {
                var mark = new Rect(0, (box.Height - 16) / 2, 16, 16);
                double ts = Checked && tickAt != double.NegativeInfinity ? .55 + .45 * GlassEase.Back.At(Math.Max(0, Math.Min(1, tick))) : 1;
                if (ts != 1) using (context.PushTransform(Matrix.CreateScale(ts, ts) * Matrix.CreateTranslation(mark.Center.X * (1 - ts), mark.Center.Y * (1 - ts))))
                    PaintMark(context, mark, Checked, red, cyan, deep);
                else PaintMark(context, mark, Checked, red, cyan, deep);
                var checkFont = MainframeTheme.GlassFonts.CallsCheck;
                MainframeTheme.GlassTyper.Draw(context, Text, checkFont, new SolidColorBrush(label), new Rect(26, (box.Height - checkFont.Line) / 2, box.Width - 26, checkFont.Line));
            }
            if (IsKeyboardFocusWithin && MainframeTheme.KeyboardUsed) context.DrawRectangle(null, new Pen(new SolidColorBrush(cyan), 1), new Rect(-2.5, -2.5, box.Width + 5, box.Height + 5));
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
        internal event Action Activated;
        private readonly GlassTween tween;
        private bool pressed, wasLit;
        private double chargeAt = double.NegativeInfinity;
        private bool chargePending;
        public GlassCallsCta()
        {
            Focusable = true; Cursor = new Cursor(StandardCursorType.Hand);
            tween = new GlassTween(InvalidateVisual);
            PointerPressed += (_, e) => { if (!e.GetCurrentPoint(this).Properties.IsLeftButtonPressed) return; Focus(); pressed = true; tween.Value("press", 1, 60, GlassEase.Back, Environment.TickCount, GlassKind.Move); InvalidateVisual(); MainframeTheme.KeyboardUsed = false; if (Activated != null) Program.Guard(Activated); };
            PointerReleased += (_, e) => { if (!pressed) return; pressed = false; tween.Value("press", 0, 240, GlassEase.Back, Environment.TickCount, GlassKind.Move); InvalidateVisual(); };
            PointerCaptureLost += (_, _) => { if (!pressed) return; pressed = false; tween.Value("press", 0, 240, GlassEase.Back, Environment.TickCount, GlassKind.Move); InvalidateVisual(); };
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
        protected override void OnKeyDown(KeyEventArgs e)
        {
            if (e.Key == Key.Enter || e.Key == Key.Space)
            {
                MainframeTheme.KeyboardUsed = true;
                if (Activated != null) Program.Guard(Activated);
                e.Handled = true; return;
            }
            base.OnKeyDown(e);
        }
        public override void Render(DrawingContext context)
        {
            var box = new Rect(0, 0, Bounds.Width, Bounds.Height);
            if (box.Width <= 0 || box.Height <= 0) return;
            context.FillRectangle(Brushes.Transparent, box);
            double now = Environment.TickCount;
            double press = tween.Value("press", pressed ? 1 : 0, 60, GlassEase.Back, now, GlassKind.Move);
            int look = MainframeTheme.GlassShade;
            Color cyan = Cyan, hot = Hot, ink = Ink;
            if (look > 0) { cyan = MainframeTheme.MapGlass(cyan, look); hot = MainframeTheme.MapGlass(hot, look); ink = MainframeTheme.MapGlass(ink, look); }
            Color fill = tween.Value("fill", IsPointerOver ? hot : cyan, 150, GlassEase.Out, now, GlassKind.Look);
            double scale = 1 - .015 * press;
            using (context.PushTransform(Matrix.CreateScale(scale, scale) * Matrix.CreateTranslation(box.Width * (1 - scale) / 2, box.Height * (1 - scale) / 2)))
            {
                var shape = MainframeTheme.CutBottomRight(box, 10);
                context.DrawGeometry(new SolidColorBrush(fill), null, shape);
                if (MainframeTheme.Motion == GlassMotionMode.Full && chargeAt != double.NegativeInfinity)
                {
                    double t = chargePending ? tween.Play("charge", 460, GlassEase.Linear, now, GlassKind.Look) : tween.Value("charge", 1, 460, GlassEase.Linear, now, GlassKind.Look);
                    chargePending = false;
                    if (t < 1)
                    {
                        double x = box.Width * (-1 + 2 * GlassEase.Out.At(t));
                        var band = new Rect(x, 0, box.Width, box.Height);
                        var sweep = new LinearGradientBrush { StartPoint = new RelativePoint(0, 0, RelativeUnit.Relative), EndPoint = new RelativePoint(0, 1, RelativeUnit.Relative) };
                        sweep.GradientStops.Add(new GradientStop(Color.FromArgb(0, 255, 255, 255), 0));
                        sweep.GradientStops.Add(new GradientStop(Color.FromArgb(153, 255, 255, 255), .5));
                        sweep.GradientStops.Add(new GradientStop(Color.FromArgb(0, 255, 255, 255), 1));
                        using (context.PushGeometryClip(shape)) context.FillRectangle(sweep, band);
                    }
                }
                var font = MainframeTheme.GlassFonts.CallsCta;
                double keyW = string.IsNullOrEmpty(KeyCap) ? 0 : Math.Max(20, MainframeTheme.GlassTyper.Measure(KeyCap, MainframeTheme.GlassFonts.CallsKey) + 10);
                double padL = 14, padR = 14;
                MainframeTheme.GlassTyper.Draw(context, Text, font, new SolidColorBrush(ink), new Rect(padL, (box.Height - font.Line) / 2, box.Width, font.Line));
                if (keyW > 0)
                {
                    var k = new Rect(box.Width - padR - keyW, (box.Height - 20) / 2, keyW, 20);
                    var keyInk = new Pen(new SolidColorBrush(Color.FromArgb(166, 6, 18, 26)), 1);
                    context.DrawRectangle(null, keyInk, new Rect(k.X + .5, k.Y + .5, k.Width - 1, k.Height - 1));
                    var keyFont = MainframeTheme.GlassFonts.CallsKey;
                    MainframeTheme.GlassTyper.Draw(context, KeyCap, keyFont, new SolidColorBrush(ink), new Rect(k.X, k.Y + (k.Height - keyFont.Line) / 2, k.Width, keyFont.Line), TextAlignment.Center);
                }
            }
            if (IsKeyboardFocusWithin && MainframeTheme.KeyboardUsed) context.DrawRectangle(null, new Pen(new SolidColorBrush(cyan), 1), new Rect(-2.5, -2.5, box.Width + 5, box.Height + 5));
        }
    }

    internal sealed class GlassCallsPage : Canvas
    {
        private readonly DispatcherTimer timer = new DispatcherTimer { Interval = TimeSpan.FromMilliseconds(33) };
        private readonly GlassCallsPortrait portrait;
        private readonly GlassCallsRow[] rows = new GlassCallsRow[5];
        private readonly GlassCallsCheck[] checks = new GlassCallsCheck[2];
        private readonly GlassCallsCta cta;
        private readonly GlassCaption note;
        internal string MicNote { get { return note.Text; } }
        private int picked, last = -1, liveLast = -1;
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
            CallMode = false; VoiceInMic = false; Live = 1;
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
                rows[i].Activated += delegate { Pick(at); };
            }
            cta = new GlassCallsCta { KeyCap = "F" };
            Put(cta, 0, 542, 438, 42);
            var sub = new GlassCaption { Text = "IN YOUR CALLS", Face = MainframeTheme.GlassFonts.CallsSub, Ink = new SolidColorBrush(Color.FromArgb(255, 232, 66, 63)) };
            Put(sub, 0, 600, 200, 12.1);
            checks[0] = new GlassCallsCheck { Text = "CALL MODE (BETA)" };
            Put(checks[0], 0, 622.1, 147, 16);
            AutomationProperties.SetName(checks[0], "CALL MODE (BETA)");
            checks[1] = new GlassCallsCheck { Text = "HER VOICE IN YOUR MIC" };
            Put(checks[1], 171, 622.1, 181, 16);
            AutomationProperties.SetName(checks[1], "HER VOICE IN YOUR MIC, not yet implemented on Linux");
            note = new GlassCaption { Text = "(NOT YET IMPLEMENTED)", Size = 10, Track = .1, Ellipsis = true, Ink = new SolidColorBrush(Color.FromArgb(200, 232, 66, 63)) };
            Put(note, 171, 640, 181, 10);
            checks[0].Activated += delegate { Flip(true); };
            checks[1].SetUsable(false);
            cta.Activated += Run;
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
        private static int RiseGroup(double top)
        {
            if (top < 100) return 0;
            if (top < 274) return 1;
            if (top < 500) return 2;
            if (top < 560) return 3;
            if (top < 610) return 4;
            return 5;
        }
        internal void Pick(int mode)
        {
            if (mode < 0 || mode >= rows.Length) return;
            picked = mode;
            if (Live != 0) Live = 1 << picked;
            Refresh(); Changed?.Invoke();
        }
        internal void Run()
        {
            Live = Live != 0 ? 0 : 1 << picked;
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
        private void Sync()
        {
            if (Live != 0 && liveLast == 0) portrait.BeginConnect(Environment.TickCount);
            liveLast = Live;
        }
        private void Refresh()
        {
            Sync();
            for (int i = 0; i < rows.Length; i++)
            {
                rows[i].On = i == picked && Live != 0;
                rows[i].SetPicked(i == picked);
            }
            checks[0].Set(CallMode); checks[1].Set(VoiceInMic);
            bool live = Live != 0;
            cta.Text = GlassCallsUi.ButtonText(picked, live);
            cta.SetLit(live);
            string callName = string.IsNullOrEmpty(CallName) ? "" : " · " + CallName.ToUpperInvariant();
            string text = !live ? "IDLE" : picked == 1 ? "FULL SIZE" + callName : picked == 0 ? "IN CALL" + callName : picked == 2 ? "ON CAMERA IN YOUR CALLS" : picked == 3 ? "IN YOUR ROOM" : "IDLE";
            portrait.StatusText = text;
            portrait.Elapsed = Elapsed;
            portrait.SetLive(text != "IDLE", Environment.TickCount);
            portrait.InvalidateVisual();
        }
        internal void Enter(double now)
        {
            enterAt = now; entered = true;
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
            bool moving = entered && MainframeTheme.Motion == GlassMotionMode.Full && !double.IsNaN(enterAt) && now >= enterAt && now < enterAt + 700;
            if (moving)
            {
                double ms = now - enterAt;
                foreach (Control child in Children)
                {
                    double top = Canvas.GetTop(child);
                    GlassCallsRow row = child as GlassCallsRow;
                    if (row != null)
                    {
                        double r = Math.Max(0, Math.Min(1, (ms - GlassCallsUi.RowDelay(row.Index, false)) / 260));
                        double up = GlassEase.Out.At(r);
                        child.Opacity = up;
                        child.RenderTransform = new TranslateTransform(0, 7 * (1 - up));
                        continue;
                    }
                    int index = RiseGroup(top);
                    double k = Math.Max(0, Math.Min(1, (ms - Math.Min(index, 6) * 30) / 320));
                    double rise = GlassEase.Out.At(k);
                    child.Opacity = rise;
                    child.RenderTransform = new TranslateTransform(18 * (1 - rise), 0);
                }
                last = 0;
            }
            else if (last != 1)
            {
                foreach (Control child in Children) { child.Opacity = 1; child.RenderTransform = null; }
                last = 1;
            }
        }
    }
}
