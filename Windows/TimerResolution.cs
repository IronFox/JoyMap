using System.Runtime.InteropServices;

namespace JoyMap.Windows
{
    /// <summary>
    /// Controls how precisely Windows wakes this process from timed waits.
    /// </summary>
    internal static class TimerResolution
    {
        private const uint HighResolutionMs = 1;
        private const int ProcessPowerThrottling = 4;
        private const uint PowerThrottlingVersion = 1;
        private const uint IgnoreTimerResolution = 4;

        /// <summary>
        /// Requests a resolution of 1 ms instead of the system default of about 16 ms.
        /// Best effort: failures are ignored.
        /// </summary>
        public static bool IsHigh
        {
            get;
            set
            {
                if (field == value)
                    return;
                field = value;
                Apply(value);
            }
        }

        private static void Apply(bool high)
        {
            // Windows 11 otherwise ignores the request while all windows are covered, e.g. by a game.
            // Older versions do not know this flag and reject it, but do not need it either.
            var state = new PowerThrottlingState
            {
                Version = PowerThrottlingVersion,
                ControlMask = high ? IgnoreTimerResolution : 0,
                StateMask = 0
            };
            SetProcessInformation(GetCurrentProcess(), ProcessPowerThrottling, ref state, (uint)Marshal.SizeOf(state));

            if (high)
                timeBeginPeriod(HighResolutionMs);
            else
                timeEndPeriod(HighResolutionMs);
        }

        [StructLayout(LayoutKind.Sequential)]
        private struct PowerThrottlingState
        {
            public uint Version;
            public uint ControlMask;
            public uint StateMask;
        }

        [DllImport("winmm.dll")]
        private static extern uint timeBeginPeriod(uint period);

        [DllImport("winmm.dll")]
        private static extern uint timeEndPeriod(uint period);

        [DllImport("kernel32.dll")]
        private static extern IntPtr GetCurrentProcess();

        [DllImport("kernel32.dll", SetLastError = true)]
        private static extern bool SetProcessInformation(IntPtr process, int informationClass, ref PowerThrottlingState information, uint size);
    }
}
