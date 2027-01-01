using System;
using System.Collections.Generic;
using System.Runtime.Serialization;
using Avalonia.Threading;

namespace CapriDesktop
{
    internal sealed partial class Settings
    {
        [DataMember(EmitDefaultValue = false)] internal int? PerchFps, PowerSaver;
        [DataMember(EmitDefaultValue = false)] internal int PatStroke;
    }

    internal sealed partial class Pet
    {
        internal const int SaverFps = 15;
        private static readonly int[] PatTimes = { 2, 3, 4 }, PatTurns = { 3, 3, 4 };
        private static readonly int[] PerchRates = { 10, 15, 20, 30, 40, 50, 60 };
        private DispatcherTimer pacer;
        private bool fullScreenNow;
        private int paceSamples;

        internal int PerchFps { get { return PerchRate(Saved.PerchFps ?? 30); } }

        internal int PowerSaver { get { return Math.Max(0, Math.Min(2, Saved.PowerSaver ?? 1)); } }

        internal int PatStroke { get { return Math.Max(0, Math.Min(2, Saved.PatStroke)); } }

        private int PatReach { get { return PatStroke == 0 ? 6 : (int)(body.Size * PatStroke / 16); } }

        private double PatWithin { get { return PatTimes[PatStroke]; } }

        private int PatNeeded { get { return PatTurns[PatStroke]; } }

        internal bool Saving { get { return Saved.Lite || PowerSaver == 2 || PowerSaver == 1 && fullScreenNow; } }

        private void SetUpPace()
        {
            pacer = new DispatcherTimer { Interval = TimeSpan.FromMilliseconds(100) };
            pacer.Tick += delegate { Program.Guard(Pace); };
            pacer.Start();
        }

        private bool StillSeat { get { return (seat != null || lying) && !riding && !dragging && !walking && !falling && outro == null && Talk.Quiet && (clip == perch || clip == laydown); } }

        private bool StillStand { get { return clip == idle && seat == null && !riding && !dragging && !walking && !falling && outro == null && Talk.Quiet; } }

        private int FrameMs()
        {
            if (Saving && (StillSeat || StillStand)) return 1000 / Math.Min(SaverFps, StillSeat ? PerchFps : SaverFps);
            if (StillSeat && clip == perch && PerchFps < 30) return 1000 / PerchFps;
            return 33;
        }

        private void Pace()
        {
            if (QuietPng) return;
            if (Program.Smoke == null && ++paceSamples >= 10) { paceSamples = 0; fullScreenNow = FullScreen(); }
            TimeSpan want = TimeSpan.FromMilliseconds(FrameMs());
            if (frames.Interval != want) frames.Interval = want;
        }

        internal static int PerchRate(int fps)
        {
            if (fps <= 0) return 30;
            int near = 0;
            for (int i = 0; i < PerchRates.Length; i++) if (Math.Abs(PerchRates[i] - fps) < Math.Abs(PerchRates[near] - fps)) near = i;
            return PerchRates[near];
        }

        internal void SetPerchFps(int fps)
        {
            Saved.PerchFps = PerchRate(fps);
            Save();
            Pace();
        }

        internal void SetPowerSaver(int level)
        {
            Saved.PowerSaver = Math.Max(0, Math.Min(2, level));
            Save();
            Pace();
        }

        internal void SetPatStroke(int level)
        {
            Saved.PatStroke = Math.Max(0, Math.Min(2, level));
            ForgetStroke();
            Save();
        }

        internal void PaceChecks(List<string> checks)
        {
            int perch = PerchFps, saver = PowerSaver, stroke = PatStroke;
            try
            {
                SetLevel("perch_fps", 1);
                if (PerchFps != 15 || LevelOf("perch_fps") != 1) throw new Exception("Perch frame rate didn't move to 15 fps.");
                SetLevel("power_saver", 2);
                if (!Saving || LevelOf("power_saver") != 2) throw new Exception("Power saver Always didn't save.");
                SetLevel("pat_stroke", 2);
                if (LevelOf("pat_stroke") != 2 || PatNeeded != 4 || PatWithin != 4 || PatReach <= 6) throw new Exception("A Long pat stroke didn't ask for more.");
                if (PerchRate(37) != 40 || PerchRate(0) != 30 || PerchRate(99) != 60 || PerchRate(7) != 10) throw new Exception("Perch frame rate didn't snap to the nearest step.");
                Settings savedPace = new Settings { PerchFps = 60, PowerSaver = 0, PatStroke = 2 };
                Settings keptPace = Pet.Kept(new Settings { VoiceProvider = "off" }, Pet.Newest(savedPace));
                if (keptPace.PerchFps != 60 || keptPace.PowerSaver != 0 || keptPace.PatStroke != 2) throw new Exception("Pace settings didn't copy forward from the sidecar.");
                frames.Interval = TimeSpan.FromMilliseconds(100);
                Pace();
                if (frames.Interval != TimeSpan.FromMilliseconds(FrameMs())) throw new Exception("Pace left the frame interval at " + frames.Interval.TotalMilliseconds + " ms.");
            }
            finally
            {
                SetPerchFps(perch);
                SetPowerSaver(saver);
                SetPatStroke(stroke);
                Pace();
            }
            checks.Add("PASS perch frame rate, Power saver and Pat stroke on Linux pace her frames and her head pats like Windows");
        }
    }
}
