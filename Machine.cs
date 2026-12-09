using System;
using System.Globalization;
using System.IO;
using System.Runtime.InteropServices;

namespace RebootyMcRealmface
{
    /// <summary>
    /// Uptime and memory. Uptime is wall clock since the mod loaded (a few seconds after the process started). Memory is the
    /// resident size: Linux hosts (most rented Valheim servers) from /proc/self/status VmRSS and VmHWM, the way BetterContinents'
    /// server probe reads it (BetterContinents10\tools\high-tests\rig\probe\BCServerProbe\Plugin.cs:97-110); Windows from
    /// kernel32 K32GetProcessMemoryInfo. -1 when neither answers.
    /// </summary>
    internal static class Machine
    {
        internal static double UptimeHours(DateTime nowUtc) => (nowUtc - Plugin.StartedUtc).TotalHours;

        /// <summary>Resident memory now, in GB; -1 when it cannot be read.</summary>
    internal static double MemoryGB() => Read().now;

    /// <summary>The most this process has held since it started (Linux VmHWM, Windows PeakWorkingSetSize), in GB; -1 unknown.</summary>
    internal static double PeakMemoryGB() => Read().peak;

    private static (double now, double peak) Read()
    {
        try
        {
            const string status = "/proc/self/status";
            if (File.Exists(status))
            {
                double now = -1, peak = -1;
                foreach (string line in File.ReadAllLines(status))
                {
                    if (line.StartsWith("VmRSS:", StringComparison.Ordinal)) now = Kb(line);
                    else if (line.StartsWith("VmHWM:", StringComparison.Ordinal)) peak = Kb(line);
                }
                if (now >= 0) return (now, peak);
            }
        }
        catch (Exception) { }
        // Windows: Mono's Process.WorkingSet64 read 0 on the Windows dedicated server (smoke, 2026-12-08), so ask the OS directly
        try
        {
            var c = new Counters { cb = (uint)Marshal.SizeOf(typeof(Counters)) };
            if (K32GetProcessMemoryInfo(GetCurrentProcess(), ref c, c.cb))
                return (c.WorkingSetSize.ToUInt64() / 1073741824.0, c.PeakWorkingSetSize.ToUInt64() / 1073741824.0);
        }
        catch (Exception) { }   // not Windows, or no kernel32: unknown
        return (-1, -1);
    }

    private static double Kb(string line)
    {
        string[] parts = line.Substring(6).Trim().Split(' ');
        return long.TryParse(parts[0], NumberStyles.Integer, CultureInfo.InvariantCulture, out long kb) ? kb / 1048576.0 : -1;
    }

    [StructLayout(LayoutKind.Sequential)]
    private struct Counters
    {
        public uint cb, PageFaultCount;
        public UIntPtr PeakWorkingSetSize, WorkingSetSize, QuotaPeakPagedPoolUsage, QuotaPagedPoolUsage,
            QuotaPeakNonPagedPoolUsage, QuotaNonPagedPoolUsage, PagefileUsage, PeakPagefileUsage;
    }

    [DllImport("kernel32.dll")] private static extern IntPtr GetCurrentProcess();
    [DllImport("kernel32.dll")] private static extern bool K32GetProcessMemoryInfo(IntPtr process, ref Counters counters, uint size);
}
}
