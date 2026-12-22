using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Management;
using System.Net;
using System.Net.NetworkInformation;
using System.Runtime.InteropServices;
using System.Security.Principal;
using System.Text;
using System.Text.RegularExpressions;
using Microsoft.Win32;

namespace GameBoosterPro
{
    public class HardwareProfile
    {
        public string CpuName = "Detectando CPU...";
        public int CpuCores = Environment.ProcessorCount;
        public int CpuThreads = Environment.ProcessorCount;
        public int CpuMaxMhz = 0;

        public string GpuName = "Detectando GPU...";
        public string GpuDriver = "N/A";
        public long GpuVramMb = 0;
        public int MonitorRefreshHz = 60;
        public int MonitorMaxSupportedHz = 60;
        public string MonitorResolution = "1920x1080";

        public long RamTotalGb = 0;
        public int RamSpeedMhz = 0;
        public int RamModules = 0;

        public string OsName = "Windows";
        public string OsBuild = "";

        public string NetworkAdapter = "Ethernet / Rede";
        public string PrimaryDiskModel = "SSD / Disco Principal";
        public string ActivePowerPlanName = "Desconhecido";
        public string ActivePowerPlanGuid = "";

        public List<DiskInfoItem> Disks = new List<DiskInfoItem>();
        public List<PowerPlanItem> PowerPlans = new List<PowerPlanItem>();

        public bool IsAmdCpu { get { return CpuName != null && CpuName.IndexOf("AMD", StringComparison.OrdinalIgnoreCase) >= 0; } }
        public bool IsIntelCpu { get { return CpuName != null && CpuName.IndexOf("Intel", StringComparison.OrdinalIgnoreCase) >= 0; } }
        public bool IsAmdGpu { get { return GpuName != null && (GpuName.IndexOf("Radeon", StringComparison.OrdinalIgnoreCase) >= 0 || GpuName.IndexOf("AMD", StringComparison.OrdinalIgnoreCase) >= 0); } }
        public bool IsNvidiaGpu { get { return GpuName != null && (GpuName.IndexOf("NVIDIA", StringComparison.OrdinalIgnoreCase) >= 0 || GpuName.IndexOf("GeForce", StringComparison.OrdinalIgnoreCase) >= 0 || GpuName.IndexOf("RTX", StringComparison.OrdinalIgnoreCase) >= 0 || GpuName.IndexOf("GTX", StringComparison.OrdinalIgnoreCase) >= 0); } }
        public bool IsIntelGpu { get { return GpuName != null && GpuName.IndexOf("Intel", StringComparison.OrdinalIgnoreCase) >= 0; } }
        public bool IsLowThreadCpu { get { return CpuThreads <= 6; } }
        public bool IsHybridIntelCpu
        {
            get
            {
                if (!IsIntelCpu || CpuName == null) return false;
                return CpuName.IndexOf("12th", StringComparison.OrdinalIgnoreCase) >= 0
                    || CpuName.IndexOf("13th", StringComparison.OrdinalIgnoreCase) >= 0
                    || CpuName.IndexOf("14th", StringComparison.OrdinalIgnoreCase) >= 0
                    || CpuName.IndexOf("Ultra", StringComparison.OrdinalIgnoreCase) >= 0
                    || CpuName.IndexOf("-12", StringComparison.OrdinalIgnoreCase) >= 0
                    || CpuName.IndexOf("-13", StringComparison.OrdinalIgnoreCase) >= 0
                    || CpuName.IndexOf("-14", StringComparison.OrdinalIgnoreCase) >= 0;
            }
        }
        public string GpuVendorLabel
        {
            get
            {
                if (IsNvidiaGpu) return "NVIDIA";
                if (IsAmdGpu) return "AMD Radeon";
                if (IsIntelGpu) return "Intel Graphics";
                return "GPU";
            }
        }
        public string CpuVendorLabel
        {
            get
            {
                if (IsAmdCpu) return "AMD Ryzen";
                if (IsIntelCpu) return "Intel Core";
                return "CPU";
            }
        }
    }

    public class DiskInfoItem
    {
        public string DriveLetter;
        public string Label;
        public double TotalGb;
        public double FreeGb;
        public double UsedPercent;
    }

    public class PowerPlanItem
    {
        public string Guid;
        public string Name;
        public bool IsActive;
    }

    public class AppSettings
    {
        public bool StartWithWindows = false;
        public bool AutoBoostCs2Priority = true;
        public bool ForceHighPerfPowerPlan = true;
        public bool ClearRamOnBoost = true;
        public bool FlushDnsOnBoost = true;
        public bool KillBloatOnBoost = true;
        public bool MinimizeToTray = true;
        public bool AutoBoostOnGameLaunch = true;
        public bool AutoIsolateGameCores = true;
        public bool ApplyGameAffinitiesOnStartup = true;
        public bool EnableStutterWatchdog = true;
        public int ThermalAlertThresholdC = 85; // 0 = disabled
        public List<string> CustomKillOnBoost = new List<string>();
        public Dictionary<string, long> GameCpuAffinities = new Dictionary<string, long>(StringComparer.OrdinalIgnoreCase);

        private static string ConfigPath
        {
            get
            {
                string dir = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), "GameBoosterPro");
                return Path.Combine(dir, "config.ini");
            }
        }

        public static AppSettings Load()
        {
            AppSettings s = new AppSettings();
            try
            {
                // Sync StartWithWindows with actual Registry
                using (RegistryKey rk = Registry.CurrentUser.OpenSubKey(@"Software\Microsoft\Windows\CurrentVersion\Run", false))
                {
                    if (rk != null) s.StartWithWindows = rk.GetValue("PCBoosterPro") != null;
                }

                if (File.Exists(ConfigPath))
                {
                    string[] lines = File.ReadAllLines(ConfigPath);
                    foreach (string line in lines)
                    {
                        int idx = line.IndexOf('=');
                        if (idx <= 0) continue;
                        string k = line.Substring(0, idx).Trim();
                        string v = line.Substring(idx + 1).Trim();
                        bool bv = (v == "1" || v.Equals("true", StringComparison.OrdinalIgnoreCase));
                        if (k == "AutoBoostCs2Priority") s.AutoBoostCs2Priority = bv;
                        else if (k == "ForceHighPerfPowerPlan") s.ForceHighPerfPowerPlan = bv;
                        else if (k == "ClearRamOnBoost") s.ClearRamOnBoost = bv;
                        else if (k == "FlushDnsOnBoost") s.FlushDnsOnBoost = bv;
                        else if (k == "KillBloatOnBoost") s.KillBloatOnBoost = bv;
                        else if (k == "MinimizeToTray") s.MinimizeToTray = bv;
                        else if (k == "AutoBoostOnGameLaunch") s.AutoBoostOnGameLaunch = bv;
                        else if (k == "AutoIsolateGameCores") s.AutoIsolateGameCores = bv;
                        else if (k == "ApplyGameAffinitiesOnStartup") s.ApplyGameAffinitiesOnStartup = bv;
                        else if (k == "EnableStutterWatchdog") s.EnableStutterWatchdog = bv;
                        else if (k == "GameCpuAffinities" && !string.IsNullOrEmpty(v))
                        {
                            foreach (string entry in v.Split(new char[] { ';' }, StringSplitOptions.RemoveEmptyEntries))
                            {
                                int sep = entry.LastIndexOf(':');
                                if (sep <= 0) continue;
                                string pName = entry.Substring(0, sep).Trim();
                                string mStr = entry.Substring(sep + 1).Trim();
                                long maskVal;
                                if (!string.IsNullOrEmpty(pName) && long.TryParse(mStr, out maskVal) && maskVal > 0)
                                    s.GameCpuAffinities[pName] = maskVal;
                            }
                        }
                        else if (k == "CustomKillOnBoost" && !string.IsNullOrEmpty(v))
                        {
                            foreach (string item in v.Split(new char[] { ',' }, StringSplitOptions.RemoveEmptyEntries))
                            {
                                string trimmed = item.Trim();
                                if (!string.IsNullOrEmpty(trimmed) && !s.CustomKillOnBoost.Contains(trimmed))
                                    s.CustomKillOnBoost.Add(trimmed);
                            }
                        }
                        else if (k == "ThermalAlertThresholdC")
                        {
                            int tVal;
                            if (int.TryParse(v, out tVal) && tVal >= 0 && tVal <= 110) s.ThermalAlertThresholdC = tVal;
                        }
                    }
                }
            }
            catch { }
            return s;
        }

        public void Save()
        {
            try
            {
                string dir = Path.GetDirectoryName(ConfigPath);
                if (!Directory.Exists(dir)) Directory.CreateDirectory(dir);

                StringBuilder sb = new StringBuilder();
                sb.AppendLine("AutoBoostCs2Priority=" + (AutoBoostCs2Priority ? "1" : "0"));
                sb.AppendLine("ForceHighPerfPowerPlan=" + (ForceHighPerfPowerPlan ? "1" : "0"));
                sb.AppendLine("ClearRamOnBoost=" + (ClearRamOnBoost ? "1" : "0"));
                sb.AppendLine("FlushDnsOnBoost=" + (FlushDnsOnBoost ? "1" : "0"));
                sb.AppendLine("KillBloatOnBoost=" + (KillBloatOnBoost ? "1" : "0"));
                sb.AppendLine("MinimizeToTray=" + (MinimizeToTray ? "1" : "0"));
                sb.AppendLine("AutoBoostOnGameLaunch=" + (AutoBoostOnGameLaunch ? "1" : "0"));
                sb.AppendLine("AutoIsolateGameCores=" + (AutoIsolateGameCores ? "1" : "0"));
                sb.AppendLine("ApplyGameAffinitiesOnStartup=" + (ApplyGameAffinitiesOnStartup ? "1" : "0"));
                sb.AppendLine("EnableStutterWatchdog=" + (EnableStutterWatchdog ? "1" : "0"));
                sb.AppendLine("ThermalAlertThresholdC=" + ThermalAlertThresholdC);
                if (CustomKillOnBoost != null && CustomKillOnBoost.Count > 0)
                    sb.AppendLine("CustomKillOnBoost=" + string.Join(",", CustomKillOnBoost.ToArray()));
                if (GameCpuAffinities != null && GameCpuAffinities.Count > 0)
                {
                    List<string> pairs = new List<string>();
                    foreach (KeyValuePair<string, long> kv in GameCpuAffinities)
                    {
                        if (!string.IsNullOrEmpty(kv.Key) && kv.Value > 0)
                            pairs.Add(kv.Key + ":" + kv.Value.ToString());
                    }
                    if (pairs.Count > 0)
                        sb.AppendLine("GameCpuAffinities=" + string.Join(";", pairs.ToArray()));
                }
                File.WriteAllText(ConfigPath, sb.ToString(), Encoding.UTF8);

                // Apply startup registry
                using (RegistryKey rk = Registry.CurrentUser.OpenSubKey(@"Software\Microsoft\Windows\CurrentVersion\Run", true))
                {
                    if (rk != null)
                    {
                        if (StartWithWindows)
                        {
                            string exe = Process.GetCurrentProcess().MainModule.FileName;
                            rk.SetValue("PCBoosterPro", "\"" + exe + "\"");
                        }
                        else
                        {
                            if (rk.GetValue("PCBoosterPro") != null)
                                rk.DeleteValue("PCBoosterPro", false);
                        }
                    }
                }
            }
            catch { }
        }
    }

    public class CleanTargetItem
    {
        public string Id;
        public string Category; // "Temp", "Cache", "Leftover"
        public string Name;
        public string Description;
        public List<string> Paths = new List<string>();
        public long SizeBytes;
        public int FileCount;
        public bool Selected = true;
        public bool RequiresAdmin = false;
        public bool IsSpecialAction = false; // e.g., RecycleBin, FlushDns, RegistryKey, BrokenShortcut
        public string RegistrySubKey;
        public bool IsHklm = false;
    }

    public class StartupEntryItem
    {
        public string Name;
        public string Command;
        public string Source; // "HKCU", "HKLM", "StartupFolder"
        public bool CanDelete;
    }

    public class DetectedGameItem
    {
        public string Name;
        public string ExePath;
        public bool HighPerfGpuEnabled;
    }

    public class LiveTelemetrySample
    {
        public int GpuPercent = 0;
        public long GpuVramUsedMb = 0;
        public int DiskActivityPercent = 0;
        public double DiskReadMbPerSec = 0;
        public double DiskWriteMbPerSec = 0;
        public double NetDownKbps = 0;
        public double NetUpKbps = 0;

        public double CpuTempC = 0;
        public double GpuTempC = 0;
        public double DiskTempC = 0;
        public double SystemTempC = 0;
        public int LivePingMs = -1;
    }

    public class DnsBenchmarkResult
    {
        public string Name;
        public string PrimaryIp;
        public string SecondaryIp;
        public bool CanApplyDns;
        public double AvgPingMs;
        public double JitterMs;
        public int PacketLossPct;
        public bool Success;
    }

    public class FpsGamePreset
    {
        public string Id;
        public string Name;
        public string Engine;
        public string IconPath;
        public string ProcessName;
        public string ExePath;
        public bool IsInstalled;
        public string LaunchOrConfigTitle;
        public string LaunchOrConfigValue;
        public string LaunchOrConfigNote;
        public List<string> CacheFolders = new List<string>();
        public List<string> VideoChecklist = new List<string>();
    }

    public class UpdateCheckResult
    {
        public bool Success;
        public bool UpdateAvailable;
        public string CurrentVersion;
        public string LatestVersion;
        public string ReleaseUrl;
        public string DownloadUrl;
        public string Message;
    }

    public class StutterCulpritItem
    {
        public string ProcessName;
        public int SpikeCount;
        public double PeakCpuPercent;
        public long PeakRamMb;
        public string LastSeenTime;
    }

    public class CoreIsolationSummary
    {
        public bool Supported;
        public int GameThreadCount;
        public int BgThreadCount;
        public int BackgroundAppsIsolated;
        public bool GameAffinitySet;
        public string Description;
    }

    public static class SystemEngine
    {
        [DllImport("shell32.dll", CharSet = CharSet.Unicode)]
        private static extern uint SHEmptyRecycleBin(IntPtr hwnd, string pszRootPath, uint dwFlags);

        [DllImport("psapi.dll")]
        public static extern int EmptyWorkingSet(IntPtr hwProc);

        [StructLayout(LayoutKind.Sequential, CharSet = CharSet.Ansi)]
        private struct DEVMODE
        {
            [MarshalAs(UnmanagedType.ByValTStr, SizeConst = 32)]
            public string dmDeviceName;
            public short dmSpecVersion;
            public short dmDriverVersion;
            public short dmSize;
            public short dmDriverExtra;
            public int dmFields;
            public int dmPositionX;
            public int dmPositionY;
            public int dmDisplayOrientation;
            public int dmDisplayFixedOutput;
            public short dmColor;
            public short dmDuplex;
            public short dmYResolution;
            public short dmTTOption;
            public short dmCollate;
            [MarshalAs(UnmanagedType.ByValTStr, SizeConst = 32)]
            public string dmFormName;
            public short dmLogPixels;
            public int dmBitsPerPel;
            public int dmPelsWidth;
            public int dmPelsHeight;
            public int dmDisplayFlags;
            public int dmDisplayFrequency;
            public int dmICMMethod;
            public int dmICMIntent;
            public int dmMediaType;
            public int dmDitherType;
            public int dmReserved1;
            public int dmReserved2;
            public int dmPanningWidth;
            public int dmPanningHeight;
        }

        [DllImport("user32.dll", CharSet = CharSet.Ansi)]
        private static extern bool EnumDisplaySettings(string lpszDeviceName, int iModeNum, ref DEVMODE lpDevMode);

        private const int ENUM_CURRENT_SETTINGS = -1;

        public static void DetectMonitorRefreshRates(out int currentHz, out int maxSupportedHz, out int width, out int height)
        {
            currentHz = 60;
            maxSupportedHz = 60;
            width = 1920;
            height = 1080;
            try
            {
                DEVMODE cur = new DEVMODE();
                cur.dmSize = (short)Marshal.SizeOf(typeof(DEVMODE));
                if (EnumDisplaySettings(null, ENUM_CURRENT_SETTINGS, ref cur))
                {
                    if (cur.dmDisplayFrequency > 0) currentHz = cur.dmDisplayFrequency;
                    if (cur.dmPelsWidth > 0) width = cur.dmPelsWidth;
                    if (cur.dmPelsHeight > 0) height = cur.dmPelsHeight;
                    maxSupportedHz = currentHz;
                }

                DEVMODE mode = new DEVMODE();
                mode.dmSize = (short)Marshal.SizeOf(typeof(DEVMODE));
                int i = 0;
                while (EnumDisplaySettings(null, i, ref mode))
                {
                    if (mode.dmPelsWidth == width && mode.dmPelsHeight == height && mode.dmDisplayFrequency > maxSupportedHz)
                    {
                        maxSupportedHz = mode.dmDisplayFrequency;
                    }
                    i++;
                    if (i > 500) break;
                }
            }
            catch { }
        }

        private const uint SHERB_NOCONFIRMATION = 0x00000001;
        private const uint SHERB_NOPROGRESSUI = 0x00000002;
        private const uint SHERB_NOSOUND = 0x00000004;

        public static bool IsAdministrator()
        {
            try
            {
                WindowsIdentity id = WindowsIdentity.GetCurrent();
                WindowsPrincipal principal = new WindowsPrincipal(id);
                return principal.IsInRole(WindowsBuiltInRole.Administrator);
            }
            catch { return false; }
        }

        public static bool RestartAsAdmin()
        {
            try
            {
                ProcessStartInfo psi = new ProcessStartInfo();
                psi.FileName = Process.GetCurrentProcess().MainModule.FileName;
                psi.UseShellExecute = true;
                psi.Verb = "runas";
                Process.Start(psi);
                return true;
            }
            catch { return false; }
        }

        public static string RunCommandOutput(string fileName, string args, int timeoutMs)
        {
            try
            {
                ProcessStartInfo psi = new ProcessStartInfo(fileName, args);
                psi.CreateNoWindow = true;
                psi.UseShellExecute = false;
                psi.RedirectStandardOutput = true;
                psi.RedirectStandardError = true;
                psi.StandardOutputEncoding = Encoding.UTF8;
                using (Process p = Process.Start(psi))
                {
                    string output = p.StandardOutput.ReadToEnd();
                    p.WaitForExit(timeoutMs);
                    return output;
                }
            }
            catch { return ""; }
        }

        public static bool RunCommandSilent(string fileName, string args, int timeoutMs)
        {
            try
            {
                ProcessStartInfo psi = new ProcessStartInfo(fileName, args);
                psi.CreateNoWindow = true;
                psi.UseShellExecute = false;
                using (Process p = Process.Start(psi))
                {
                    p.WaitForExit(timeoutMs);
                    return p.ExitCode == 0;
                }
            }
            catch { return false; }
        }

        public static string FormatBytes(long bytes)
        {
            if (bytes < 0) bytes = 0;
            if (bytes >= 1024L * 1024L * 1024L)
                return string.Format("{0:F2} GB", (double)bytes / (1024.0 * 1024.0 * 1024.0));
            if (bytes >= 1024L * 1024L)
                return string.Format("{0:F1} MB", (double)bytes / (1024.0 * 1024.0));
            if (bytes >= 1024L)
                return string.Format("{0:F0} KB", (double)bytes / 1024.0);
            return string.Format("{0} B", bytes);
        }

        // ================= HARDWARE DETECTION =================
        public static HardwareProfile DetectHardware()
        {
            HardwareProfile hw = new HardwareProfile();

            // CPU
            try
            {
                using (ManagementObjectSearcher s = new ManagementObjectSearcher("SELECT Name, NumberOfCores, NumberOfLogicalProcessors, MaxClockSpeed FROM Win32_Processor"))
                {
                    foreach (ManagementObject obj in s.Get())
                    {
                        hw.CpuName = Convert.ToString(obj["Name"]).Trim();
                        hw.CpuCores = Convert.ToInt32(obj["NumberOfCores"]);
                        hw.CpuThreads = Convert.ToInt32(obj["NumberOfLogicalProcessors"]);
                        hw.CpuMaxMhz = Convert.ToInt32(obj["MaxClockSpeed"]);
                        break;
                    }
                }
            }
            catch
            {
                try
                {
                    using (RegistryKey rk = Registry.LocalMachine.OpenSubKey(@"HARDWARE\DESCRIPTION\System\CentralProcessor\0"))
                    {
                        if (rk != null) hw.CpuName = Convert.ToString(rk.GetValue("ProcessorNameString")).Trim();
                    }
                }
                catch { }
            }

            // GPU
            try
            {
                using (ManagementObjectSearcher s = new ManagementObjectSearcher("SELECT Name, DriverVersion, AdapterRAM, CurrentRefreshRate, CurrentHorizontalResolution, CurrentVerticalResolution FROM Win32_VideoController"))
                {
                    foreach (ManagementObject obj in s.Get())
                    {
                        string name = Convert.ToString(obj["Name"]);
                        if (string.IsNullOrEmpty(name)) continue;
                        hw.GpuName = name.Trim();
                        hw.GpuDriver = Convert.ToString(obj["DriverVersion"]);
                        try { hw.MonitorRefreshHz = Convert.ToInt32(obj["CurrentRefreshRate"]); } catch { }
                        try
                        {
                            int w = Convert.ToInt32(obj["CurrentHorizontalResolution"]);
                            int h = Convert.ToInt32(obj["CurrentVerticalResolution"]);
                            if (w > 0 && h > 0) hw.MonitorResolution = w + "x" + h;
                        }
                        catch { }
                        try
                        {
                            long ram = Convert.ToInt64(obj["AdapterRAM"]);
                            hw.GpuVramMb = ram / (1024 * 1024);
                        }
                        catch { }
                        break;
                    }
                }
            }
            catch { }

            // Detect real current & maximum supported monitor refresh rate via Win32
            int curHz, maxHz, monW, monH;
            DetectMonitorRefreshRates(out curHz, out maxHz, out monW, out monH);
            if (curHz > 0) hw.MonitorRefreshHz = curHz;
            hw.MonitorMaxSupportedHz = Math.Max(hw.MonitorRefreshHz, maxHz);
            if (monW > 0 && monH > 0) hw.MonitorResolution = monW + "x" + monH;

            // Check accurate 64-bit VRAM from Registry if 32-bit WMI capped at 4GB
            try
            {
                using (RegistryKey rk = Registry.LocalMachine.OpenSubKey(@"SYSTEM\ControlSet001\Control\Class\{4d36e968-e325-11ce-bfc1-08002be10318}\0000"))
                {
                    if (rk != null)
                    {
                        object qw = rk.GetValue("HardwareInformation.qwMemorySize");
                        if (qw != null)
                        {
                            long realBytes = Convert.ToInt64(qw);
                            if (realBytes > 0) hw.GpuVramMb = realBytes / (1024 * 1024);
                        }
                    }
                }
            }
            catch { }

            // RAM
            try
            {
                long totalBytes = 0;
                int speed = 0;
                int count = 0;
                using (ManagementObjectSearcher s = new ManagementObjectSearcher("SELECT Capacity, Speed FROM Win32_PhysicalMemory"))
                {
                    foreach (ManagementObject obj in s.Get())
                    {
                        totalBytes += Convert.ToInt64(obj["Capacity"]);
                        int sp = 0;
                        try { sp = Convert.ToInt32(obj["Speed"]); } catch { }
                        if (sp > speed) speed = sp;
                        count++;
                    }
                }
                if (totalBytes > 0) hw.RamTotalGb = totalBytes / (1024L * 1024L * 1024L);
                hw.RamSpeedMhz = speed;
                hw.RamModules = count;
            }
            catch { }

            // OS
            try
            {
                using (ManagementObjectSearcher s = new ManagementObjectSearcher("SELECT Caption, BuildNumber FROM Win32_OperatingSystem"))
                {
                    foreach (ManagementObject obj in s.Get())
                    {
                        hw.OsName = Convert.ToString(obj["Caption"]).Trim();
                        hw.OsBuild = Convert.ToString(obj["BuildNumber"]).Trim();
                        break;
                    }
                }
            }
            catch { }

            // Network
            try
            {
                using (ManagementObjectSearcher s = new ManagementObjectSearcher("SELECT Description FROM Win32_NetworkAdapterConfiguration WHERE IPEnabled = True"))
                {
                    foreach (ManagementObject obj in s.Get())
                    {
                        string d = Convert.ToString(obj["Description"]);
                        if (!string.IsNullOrEmpty(d))
                        {
                            hw.NetworkAdapter = d.Trim();
                            break;
                        }
                    }
                }
            }
            catch { }

            // Disks & Primary Physical Drive Model
            try
            {
                using (ManagementObjectSearcher s = new ManagementObjectSearcher("SELECT Model FROM Win32_DiskDrive"))
                {
                    foreach (ManagementObject obj in s.Get())
                    {
                        string m = Convert.ToString(obj["Model"]);
                        if (!string.IsNullOrEmpty(m))
                        {
                            hw.PrimaryDiskModel = m.Trim();
                            break;
                        }
                    }
                }
            }
            catch { }

            try
            {
                foreach (DriveInfo d in DriveInfo.GetDrives())
                {
                    if (d.IsReady && d.DriveType == DriveType.Fixed)
                    {
                        double total = (double)d.TotalSize / (1024.0 * 1024.0 * 1024.0);
                        double free = (double)d.AvailableFreeSpace / (1024.0 * 1024.0 * 1024.0);
                        double usedPct = total > 0 ? ((total - free) / total) * 100.0 : 0;
                        hw.Disks.Add(new DiskInfoItem
                        {
                            DriveLetter = d.Name.TrimEnd('\\'),
                            Label = string.IsNullOrEmpty(d.VolumeLabel) ? "Disco Local" : d.VolumeLabel,
                            TotalGb = total,
                            FreeGb = free,
                            UsedPercent = usedPct
                        });
                    }
                }
            }
            catch { }

            // Power Plans
            hw.PowerPlans = GetPowerPlans();
            foreach (PowerPlanItem pp in hw.PowerPlans)
            {
                if (pp.IsActive)
                {
                    hw.ActivePowerPlanGuid = pp.Guid;
                    hw.ActivePowerPlanName = pp.Name;
                    break;
                }
            }

            return hw;
        }

        private static long prevNetRx = -1;
        private static long prevNetTx = -1;
        private static DateTime prevNetTime = DateTime.MinValue;

        public static LiveTelemetrySample SampleLiveTelemetry()
        {
            LiveTelemetrySample sample = new LiveTelemetrySample();

            // 1. Real-time Network Throughput (Download / Upload KB/s)
            try
            {
                long totalRx = 0;
                long totalTx = 0;
                foreach (NetworkInterface ni in NetworkInterface.GetAllNetworkInterfaces())
                {
                    if (ni.OperationalStatus != OperationalStatus.Up) continue;
                    if (ni.NetworkInterfaceType == NetworkInterfaceType.Loopback || ni.NetworkInterfaceType == NetworkInterfaceType.Tunnel) continue;
                    try
                    {
                        IPv4InterfaceStatistics stats = ni.GetIPv4Statistics();
                        totalRx += stats.BytesReceived;
                        totalTx += stats.BytesSent;
                    }
                    catch { }
                }
                DateTime now = DateTime.UtcNow;
                if (prevNetRx >= 0 && prevNetTime != DateTime.MinValue)
                {
                    double dt = (now - prevNetTime).TotalSeconds;
                    if (dt > 0.2)
                    {
                        long dRx = Math.Max(0, totalRx - prevNetRx);
                        long dTx = Math.Max(0, totalTx - prevNetTx);
                        sample.NetDownKbps = (dRx / 1024.0) / dt;
                        sample.NetUpKbps = (dTx / 1024.0) / dt;
                    }
                }
                prevNetRx = totalRx;
                prevNetTx = totalTx;
                prevNetTime = now;
            }
            catch { }

            // 2. Real-time Disk Active % & Read/Write MB/s (Windows WMI PerfFormattedData)
            try
            {
                using (ManagementObjectSearcher s = new ManagementObjectSearcher("SELECT Name, PercentDiskTime, DiskReadBytesPersec, DiskWriteBytesPersec FROM Win32_PerfFormattedData_PerfDisk_PhysicalDisk WHERE Name = '_Total'"))
                {
                    foreach (ManagementObject obj in s.Get())
                    {
                        try { sample.DiskActivityPercent = Math.Min(100, Math.Max(0, Convert.ToInt32(obj["PercentDiskTime"]))); } catch { }
                        try { sample.DiskReadMbPerSec = Convert.ToDouble(obj["DiskReadBytesPersec"]) / (1024.0 * 1024.0); } catch { }
                        try { sample.DiskWriteMbPerSec = Convert.ToDouble(obj["DiskWriteBytesPersec"]) / (1024.0 * 1024.0); } catch { }
                        break;
                    }
                }
            }
            catch { }

            // 3. Real-time GPU Utilization % (Windows 10/11 WDDM GPU Performance Counters - all engine types)
            try
            {
                Dictionary<string, double> engineTotals = new Dictionary<string, double>(StringComparer.OrdinalIgnoreCase);
                using (ManagementObjectSearcher s = new ManagementObjectSearcher("SELECT Name, UtilizationPercentage FROM Win32_PerfFormattedData_GPUPerformanceCounters_GPUEngine"))
                {
                    foreach (ManagementObject obj in s.Get())
                    {
                        string name = Convert.ToString(obj["Name"]);
                        if (string.IsNullOrEmpty(name)) continue;
                        int engIdx = name.IndexOf("engtype_", StringComparison.OrdinalIgnoreCase);
                        if (engIdx < 0) continue;
                        string engType = name.Substring(engIdx + 8);
                        double u = 0;
                        try { u = Convert.ToDouble(obj["UtilizationPercentage"]); } catch { }
                        if (u <= 0) continue;
                        if (engineTotals.ContainsKey(engType)) engineTotals[engType] += u;
                        else engineTotals[engType] = u;
                    }
                }
                double maxEngine = 0;
                foreach (double v in engineTotals.Values)
                {
                    if (v > maxEngine) maxEngine = v;
                }
                sample.GpuPercent = Math.Min(100, Math.Max(0, (int)Math.Round(maxEngine)));
            }
            catch { }

            // 4. Real-time GPU Dedicated VRAM Usage (MB)
            try
            {
                long vramSum = 0;
                using (ManagementObjectSearcher s = new ManagementObjectSearcher("SELECT DedicatedUsage FROM Win32_PerfFormattedData_GPUPerformanceCounters_GPUAdapterMemory"))
                {
                    foreach (ManagementObject obj in s.Get())
                    {
                        try { vramSum += Convert.ToInt64(obj["DedicatedUsage"]); } catch { }
                    }
                }
                sample.GpuVramUsedMb = vramSum / (1024 * 1024);
            }
            catch { }

            // 5. Real-time Hardware Temperatures (CPU, GPU, Disk, System) + AMD ADL GPU fallback
            SampleHardwareTemperatures(sample);
            if (sample.GpuPercent <= 0 || sample.GpuTempC <= 0)
            {
                int adlPct = 0;
                double adlTemp = 0;
                if (TrySampleAmdAdlTelemetry(out adlPct, out adlTemp))
                {
                    if (sample.GpuPercent <= 0 && adlPct >= 0) sample.GpuPercent = Math.Min(100, adlPct);
                    if (sample.GpuTempC <= 0 && adlTemp > 5 && adlTemp < 125) sample.GpuTempC = adlTemp;
                }
            }

            // 6. Lightweight Live Ping (ms) for Mini HUD
            try
            {
                using (Ping pinger = new Ping())
                {
                    PingReply rep = pinger.Send("1.1.1.1", 500);
                    if (rep != null && rep.Status == IPStatus.Success)
                        sample.LivePingMs = (int)rep.RoundtripTime;
                }
            }
            catch { }

            return sample;
        }

        private static bool? hasNvidiaSmi = null;
        private static bool? hasAmdAdl = null;

        [UnmanagedFunctionPointer(CallingConvention.StdCall)]
        private delegate IntPtr AdlMallocCallback(int size);

        [DllImport("atiadlxx.dll", CallingConvention = CallingConvention.Cdecl)]
        private static extern int ADL2_Main_Control_Create(AdlMallocCallback callback, int enumConnectedAdapters, out IntPtr context);

        [DllImport("atiadlxx.dll", CallingConvention = CallingConvention.Cdecl)]
        private static extern int ADL2_Main_Control_Destroy(IntPtr context);

        [DllImport("atiadlxx.dll", CallingConvention = CallingConvention.Cdecl)]
        private static extern int ADL2_Adapter_NumberOfAdapters_Get(IntPtr context, ref int numAdapters);

        [DllImport("atiadlxx.dll", CallingConvention = CallingConvention.Cdecl)]
        private static extern int ADL2_New_QueryPMLogData_Get(IntPtr context, int iAdapterIndex, ref AdlPmLogDataOutput lpPMLogDataOutput);

        [DllImport("atiadlxx.dll", CallingConvention = CallingConvention.Cdecl)]
        private static extern int ADL2_Overdrive5_Temperature_Get(IntPtr context, int iAdapterIndex, int iThermalControllerIndex, ref AdlTemperature lpTemperature);

        [DllImport("atiadlxx.dll", CallingConvention = CallingConvention.Cdecl)]
        private static extern int ADL2_Overdrive5_CurrentActivity_Get(IntPtr context, int iAdapterIndex, ref AdlPmActivity lpActivity);

        [StructLayout(LayoutKind.Sequential)]
        private struct AdlSingleSensorData
        {
            public int supported;
            public int value;
        }

        [StructLayout(LayoutKind.Sequential)]
        private struct AdlPmLogDataOutput
        {
            public int size;
            [MarshalAs(UnmanagedType.ByValArray, SizeConst = 256)]
            public AdlSingleSensorData[] sensors;
        }

        [StructLayout(LayoutKind.Sequential)]
        private struct AdlTemperature
        {
            public int iSize;
            public int iTemperature;
        }

        [StructLayout(LayoutKind.Sequential)]
        private struct AdlPmActivity
        {
            public int iSize;
            public int iEngineClock;
            public int iMemoryClock;
            public int iVddc;
            public int iActivityPercent;
            public int iCurrentPerformanceLevel;
            public int iCurrentBusSpeed;
            public int iCurrentBusLanes;
            public int iMaximumBusLanes;
            public int iReserved;
        }

        private static IntPtr AdlAlloc(int size)
        {
            return Marshal.AllocCoTaskMem(size);
        }

        private static bool TrySampleAmdAdlTelemetry(out int gpuPercent, out double gpuTempC)
        {
            gpuPercent = -1;
            gpuTempC = 0;
            if (hasAmdAdl == false) return false;

            IntPtr ctx = IntPtr.Zero;
            try
            {
                AdlMallocCallback cb = new AdlMallocCallback(AdlAlloc);
                int rc = ADL2_Main_Control_Create(cb, 1, out ctx);
                if (rc != 0 || ctx == IntPtr.Zero)
                {
                    hasAmdAdl = false;
                    return false;
                }
                hasAmdAdl = true;

                int n = 0;
                ADL2_Adapter_NumberOfAdapters_Get(ctx, ref n);
                for (int i = 0; i < n; i++)
                {
                    AdlPmLogDataOutput pm = new AdlPmLogDataOutput();
                    pm.size = Marshal.SizeOf(typeof(AdlPmLogDataOutput));
                    pm.sensors = new AdlSingleSensorData[256];
                    if (ADL2_New_QueryPMLogData_Get(ctx, i, ref pm) == 0 && pm.sensors != null)
                    {
                        // Index 4 = Edge temp (tenths of C on RDNA, or C on some drivers), Index 8 = GFX activity %
                        if (pm.sensors[4].supported != 0 && pm.sensors[4].value > 0)
                        {
                            double t = pm.sensors[4].value;
                            if (t > 150) t = t / 10.0;
                            if (t > 5 && t < 125) gpuTempC = t;
                        }
                        if (pm.sensors[8].supported != 0 && pm.sensors[8].value >= 0)
                        {
                            gpuPercent = Math.Min(100, pm.sensors[8].value);
                        }
                        if (gpuTempC > 0 || gpuPercent >= 0) return true;
                    }

                    // Fallback for older GCN/Polaris GPUs
                    AdlTemperature ot = new AdlTemperature();
                    ot.iSize = Marshal.SizeOf(typeof(AdlTemperature));
                    if (ADL2_Overdrive5_Temperature_Get(ctx, i, 0, ref ot) == 0 && ot.iTemperature > 0)
                    {
                        double t = ot.iTemperature / 1000.0;
                        if (t > 5 && t < 125) gpuTempC = t;
                    }
                    AdlPmActivity oa = new AdlPmActivity();
                    oa.iSize = Marshal.SizeOf(typeof(AdlPmActivity));
                    if (ADL2_Overdrive5_CurrentActivity_Get(ctx, i, ref oa) == 0 && oa.iActivityPercent >= 0)
                    {
                        gpuPercent = Math.Min(100, oa.iActivityPercent);
                    }
                    if (gpuTempC > 0 || gpuPercent >= 0) return true;
                }
            }
            catch (DllNotFoundException)
            {
                hasAmdAdl = false;
            }
            catch { }
            finally
            {
                if (ctx != IntPtr.Zero)
                {
                    try { ADL2_Main_Control_Destroy(ctx); } catch { }
                }
            }
            return false;
        }

        private static void SampleHardwareTemperatures(LiveTelemetrySample sample)
        {
            // A. Optional OpenHardwareMonitor / LibreHardwareMonitor WMI bridge (exact sensors if running)
            string[] hwNamespaces = new string[] { @"root\LibreHardwareMonitor", @"root\OpenHardwareMonitor" };
            foreach (string ns in hwNamespaces)
            {
                try
                {
                    using (ManagementObjectSearcher s = new ManagementObjectSearcher(ns, "SELECT Name, Value, Parent FROM Sensor WHERE SensorType='Temperature'"))
                    {
                        foreach (ManagementObject obj in s.Get())
                        {
                            string n = Convert.ToString(obj["Name"]) ?? "";
                            string p = Convert.ToString(obj["Parent"]) ?? "";
                            double val = 0;
                            try { val = Convert.ToDouble(obj["Value"]); } catch { }
                            if (val <= 5 || val > 125) continue;

                            if (sample.CpuTempC <= 0 && (p.IndexOf("cpu", StringComparison.OrdinalIgnoreCase) >= 0 || n.IndexOf("CPU", StringComparison.OrdinalIgnoreCase) >= 0 || n.IndexOf("Core", StringComparison.OrdinalIgnoreCase) >= 0))
                                sample.CpuTempC = val;
                            else if (sample.GpuTempC <= 0 && (p.IndexOf("gpu", StringComparison.OrdinalIgnoreCase) >= 0 || n.IndexOf("GPU", StringComparison.OrdinalIgnoreCase) >= 0))
                                sample.GpuTempC = val;
                            else if (sample.DiskTempC <= 0 && (p.IndexOf("hdd", StringComparison.OrdinalIgnoreCase) >= 0 || p.IndexOf("nvme", StringComparison.OrdinalIgnoreCase) >= 0 || n.IndexOf("Drive", StringComparison.OrdinalIgnoreCase) >= 0 || n.IndexOf("SSD", StringComparison.OrdinalIgnoreCase) >= 0))
                                sample.DiskTempC = val;
                            else if (sample.SystemTempC <= 0)
                                sample.SystemTempC = val;
                        }
                    }
                }
                catch { }
            }

            // B. NVIDIA GPU Temperature via nvidia-smi (zero admin required)
            if (sample.GpuTempC <= 0 && hasNvidiaSmi != false)
            {
                try
                {
                    string outStr = RunCommandOutput("nvidia-smi", "--query-gpu=temperature.gpu --format=csv,noheader,nounits", 800).Trim();
                    if (string.IsNullOrEmpty(outStr))
                    {
                        string nvsmiPath = @"C:\Program Files\NVIDIA Corporation\NVSMI\nvidia-smi.exe";
                        if (File.Exists(nvsmiPath))
                            outStr = RunCommandOutput(nvsmiPath, "--query-gpu=temperature.gpu --format=csv,noheader,nounits", 800).Trim();
                    }
                    if (!string.IsNullOrEmpty(outStr))
                    {
                        hasNvidiaSmi = true;
                        string firstLine = outStr.Split(new char[] { '\r', '\n' }, StringSplitOptions.RemoveEmptyEntries)[0].Trim();
                        double gTemp;
                        if (double.TryParse(firstLine, System.Globalization.NumberStyles.Any, System.Globalization.CultureInfo.InvariantCulture, out gTemp) && gTemp > 5 && gTemp < 125)
                            sample.GpuTempC = gTemp;
                    }
                    else
                    {
                        hasNvidiaSmi = false;
                    }
                }
                catch { hasNvidiaSmi = false; }
            }

            // C. Windows Thermal Zone Information (non-admin CIMV2 — works on Windows 10/11)
            if (sample.CpuTempC <= 0 || sample.SystemTempC <= 0)
            {
                try
                {
                    using (ManagementObjectSearcher s = new ManagementObjectSearcher(@"root\CIMV2", "SELECT Name, Temperature FROM Win32_PerfFormattedData_Counters_ThermalZoneInformation"))
                    {
                        foreach (ManagementObject obj in s.Get())
                        {
                            double kelvin = 0;
                            try { kelvin = Convert.ToDouble(obj["Temperature"]); } catch { }
                            double c = kelvin - 273.15;
                            if (c > 10 && c < 120)
                            {
                                string zName = Convert.ToString(obj["Name"]) ?? "";
                                if (sample.CpuTempC <= 0 && (zName.IndexOf("CPU", StringComparison.OrdinalIgnoreCase) >= 0 || zName.IndexOf("TZ0", StringComparison.OrdinalIgnoreCase) >= 0))
                                    sample.CpuTempC = c;
                                else if (sample.SystemTempC <= 0)
                                    sample.SystemTempC = c;
                            }
                        }
                    }
                }
                catch { }
            }

            // C2. Win32_TemperatureProbe (non-admin CIMV2 fallback)
            if (sample.CpuTempC <= 0)
            {
                try
                {
                    using (ManagementObjectSearcher s = new ManagementObjectSearcher(@"root\CIMV2", "SELECT CurrentReading FROM Win32_TemperatureProbe"))
                    {
                        foreach (ManagementObject obj in s.Get())
                        {
                            if (obj["CurrentReading"] == null) continue;
                            double raw = Convert.ToDouble(obj["CurrentReading"]);
                            double c = raw > 2000 ? (raw / 10.0) - 273.15 : (raw > 200 ? raw - 273.15 : raw);
                            if (c > 10 && c < 120)
                            {
                                sample.CpuTempC = c;
                                break;
                            }
                        }
                    }
                }
                catch { }
            }

            // D. ACPI Thermal Zone (root\WMI — typically requires Admin)
            if (sample.CpuTempC <= 0 || sample.SystemTempC <= 0)
            {
                try
                {
                    using (ManagementObjectSearcher s = new ManagementObjectSearcher(@"root\WMI", "SELECT CurrentTemperature FROM MSAcpi_ThermalZoneTemperature"))
                    {
                        foreach (ManagementObject obj in s.Get())
                        {
                            double raw = 0;
                            try { raw = Convert.ToDouble(obj["CurrentTemperature"]); } catch { }
                            double c = (raw / 10.0) - 273.15;
                            if (c > 10 && c < 120)
                            {
                                if (sample.CpuTempC <= 0) sample.CpuTempC = c;
                                else if (sample.SystemTempC <= 0) sample.SystemTempC = c;
                            }
                        }
                    }
                }
                catch { }
            }

            // E. SSD / NVMe / HDD Storage Reliability Temperature (root\Microsoft\Windows\Storage)
            if (sample.DiskTempC <= 0)
            {
                try
                {
                    using (ManagementObjectSearcher s = new ManagementObjectSearcher(@"root\Microsoft\Windows\Storage", "SELECT Temperature FROM MSFT_StorageReliabilityCounter"))
                    {
                        foreach (ManagementObject obj in s.Get())
                        {
                            double t = 0;
                            try { t = Convert.ToDouble(obj["Temperature"]); } catch { }
                            if (t > 5 && t < 110)
                            {
                                sample.DiskTempC = t;
                                break;
                            }
                        }
                    }
                }
                catch { }
            }

            // Fallback: if only SystemTempC was detected, mirror to CPU if CPU is still 0
            if (sample.CpuTempC <= 0 && sample.SystemTempC > 0) sample.CpuTempC = sample.SystemTempC;
            if (sample.SystemTempC <= 0 && sample.CpuTempC > 0) sample.SystemTempC = sample.CpuTempC;
        }

        // ================= DNS BENCHMARK & LATENCY MONITOR =================
        public static List<DnsBenchmarkResult> RunDnsBenchmark()
        {
            string[][] targets = new string[][] {
                new string[] { "Cloudflare DNS", "1.1.1.1", "1.0.0.1", "1" },
                new string[] { "Google Public DNS", "8.8.8.8", "8.8.4.4", "1" },
                new string[] { "Quad9 Security DNS", "9.9.9.9", "149.112.112.112", "1" },
                new string[] { "OpenDNS Cisco", "208.67.222.222", "208.67.220.220", "1" },
                new string[] { "Valve / Steam BR (GRU)", "155.133.227.34", "", "0" }
            };

            List<DnsBenchmarkResult> results = new List<DnsBenchmarkResult>();
            foreach (string[] t in targets)
            {
                DnsBenchmarkResult r = new DnsBenchmarkResult
                {
                    Name = t[0],
                    PrimaryIp = t[1],
                    SecondaryIp = t[2],
                    CanApplyDns = (t[3] == "1")
                };

                List<long> rtts = new List<long>();
                int attempts = 4;
                int lost = 0;
                using (Ping pinger = new Ping())
                {
                    for (int i = 0; i < attempts; i++)
                    {
                        try
                        {
                            PingReply rep = pinger.Send(r.PrimaryIp, 700);
                            if (rep != null && rep.Status == IPStatus.Success)
                                rtts.Add(rep.RoundtripTime);
                            else
                                lost++;
                        }
                        catch { lost++; }
                    }
                }

                r.PacketLossPct = (int)Math.Round((lost * 100.0) / attempts);
                if (rtts.Count > 0)
                {
                    r.Success = true;
                    double sum = 0;
                    foreach (long v in rtts) sum += v;
                    r.AvgPingMs = sum / rtts.Count;

                    if (rtts.Count > 1)
                    {
                        double jSum = 0;
                        for (int k = 1; k < rtts.Count; k++) jSum += Math.Abs(rtts[k] - rtts[k - 1]);
                        r.JitterMs = jSum / (rtts.Count - 1);
                    }
                }
                else
                {
                    r.Success = false;
                    r.AvgPingMs = 999;
                    r.JitterMs = 0;
                }
                results.Add(r);
            }

            results.Sort(delegate(DnsBenchmarkResult a, DnsBenchmarkResult b) {
                if (a.CanApplyDns != b.CanApplyDns) return a.CanApplyDns ? -1 : 1;
                return a.AvgPingMs.CompareTo(b.AvgPingMs);
            });
            return results;
        }

        public static bool ApplyDnsServer(string primaryIp, string secondaryIp, out string activeInterfaceName)
        {
            activeInterfaceName = "";
            try
            {
                foreach (NetworkInterface ni in NetworkInterface.GetAllNetworkInterfaces())
                {
                    if (ni.OperationalStatus != OperationalStatus.Up) continue;
                    if (ni.NetworkInterfaceType == NetworkInterfaceType.Loopback || ni.NetworkInterfaceType == NetworkInterfaceType.Tunnel) continue;
                    IPInterfaceProperties props = ni.GetIPProperties();
                    if (props.GatewayAddresses.Count > 0)
                    {
                        activeInterfaceName = ni.Name;
                        break;
                    }
                }
                if (string.IsNullOrEmpty(activeInterfaceName)) return false;

                bool ok1 = RunCommandSilent("netsh", string.Format("interface ip set dns name=\"{0}\" static {1} primary", activeInterfaceName, primaryIp), 4000);
                if (!string.IsNullOrEmpty(secondaryIp))
                    RunCommandSilent("netsh", string.Format("interface ip add dns name=\"{0}\" {1} index=2", activeInterfaceName, secondaryIp), 4000);
                RunCommandSilent("ipconfig", "/flushdns", 2000);
                return ok1;
            }
            catch { return false; }
        }

        // ================= EXPORTABLE DIAGNOSTIC REPORT =================
        public static string BuildDiagnosticReport(HardwareProfile hw, LiveTelemetrySample sample)
        {
            StringBuilder sb = new StringBuilder();
            sb.AppendLine("====================================================================");
            sb.AppendLine("  FRAMEX 2.0 // RELATORIO DE DIAGNOSTICO DO SISTEMA");
            sb.AppendLine("====================================================================");
            sb.AppendLine("Data/Hora:   " + DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss"));
            sb.AppendLine("Privilegio:  " + (IsAdministrator() ? "Administrador" : "Usuario Padrao"));
            if (hw != null)
            {
                sb.AppendLine("Sistema:     " + hw.OsName + " (Build " + hw.OsBuild + ")");
                sb.AppendLine();
                sb.AppendLine("[HARDWARE]");
                sb.AppendLine(string.Format("  CPU:       {0} ({1}C/{2}T @ {3:F2} GHz)", hw.CpuName, hw.CpuCores, hw.CpuThreads, hw.CpuMaxMhz / 1000.0));
                sb.AppendLine(string.Format("  GPU:       {0} ({1} MB VRAM | Driver {2})", hw.GpuName, hw.GpuVramMb, hw.GpuDriver));
                sb.AppendLine(string.Format("  Monitor:   {0} @ {1} Hz (Max suportado: {2} Hz)", hw.MonitorResolution, hw.MonitorRefreshHz, hw.MonitorMaxSupportedHz));
                sb.AppendLine(string.Format("  RAM:       {0} GB ({1} modulos | {2} MHz)", hw.RamTotalGb, hw.RamModules, hw.RamSpeedMhz));
                sb.AppendLine("  Disco:     " + hw.PrimaryDiskModel);
                sb.AppendLine("  Rede:      " + hw.NetworkAdapter);
                sb.AppendLine("  Energia:   " + hw.ActivePowerPlanName);
            }
            sb.AppendLine();
            sb.AppendLine("[VOLUMES DE DISCO]");
            try
            {
                foreach (DriveInfo d in DriveInfo.GetDrives())
                {
                    if (!d.IsReady || d.DriveType != DriveType.Fixed) continue;
                    double tot = (double)d.TotalSize / (1024.0 * 1024.0 * 1024.0);
                    double free = (double)d.AvailableFreeSpace / (1024.0 * 1024.0 * 1024.0);
                    double used = Math.Max(0, tot - free);
                    sb.AppendLine(string.Format("  {0} ({1}): {2:F1} / {3:F1} GB usados ({4:F0}% | {5:F1} GB livres)",
                        d.Name.TrimEnd('\\'), string.IsNullOrEmpty(d.VolumeLabel) ? "Local" : d.VolumeLabel, used, tot, tot > 0 ? (used / tot) * 100.0 : 0, free));
                }
            }
            catch { }

            if (sample != null)
            {
                sb.AppendLine();
                sb.AppendLine("[TELEMETRIA & TEMPERATURAS]");
                sb.AppendLine(string.Format("  GPU 3D:    {0}% | VRAM usada: {1} MB", sample.GpuPercent, sample.GpuVramUsedMb));
                sb.AppendLine(string.Format("  Disco I/O: {0}% ativo | R: {1:F1} MB/s | W: {2:F1} MB/s", sample.DiskActivityPercent, sample.DiskReadMbPerSec, sample.DiskWriteMbPerSec));
                sb.AppendLine(string.Format("  Rede:      Down {0:F0} KB/s | Up {1:F0} KB/s", sample.NetDownKbps, sample.NetUpKbps));
                sb.AppendLine(string.Format("  Temps:     CPU {0} | GPU {1} | Disco {2} | Sistema {3}",
                    sample.CpuTempC > 0 ? string.Format("{0:F0}C", sample.CpuTempC) : "N/D",
                    sample.GpuTempC > 0 ? string.Format("{0:F0}C", sample.GpuTempC) : "N/D",
                    sample.DiskTempC > 0 ? string.Format("{0:F0}C", sample.DiskTempC) : "N/D",
                    sample.SystemTempC > 0 ? string.Format("{0:F0}C", sample.SystemTempC) : "N/D"));
            }

            sb.AppendLine();
            sb.AppendLine("[OTIMIZACOES ATIVAS]");
            sb.AppendLine("  Modo de Jogo:      " + (IsGameModeEnabled() ? "ATIVO" : "Padrao"));
            sb.AppendLine("  Game DVR Off:      " + (IsGameDvrDisabled() ? "ATIVO" : "Padrao"));
            sb.AppendLine("  Mouse 1:1:         " + (IsMouseAccelDisabled() ? "ATIVO" : "Padrao"));
            sb.AppendLine("  MMCSS Jogos:       " + (IsMmcssOptimized() ? "ATIVO" : "Padrao"));
            sb.AppendLine("  MPO Desativado:    " + (IsMpoDisabled() ? "ATIVO" : "Padrao"));
            sb.AppendLine("  Core Parking Off:  " + (IsCoreParkingDisabled() ? "ATIVO" : "Padrao"));
            sb.AppendLine("  PCIe ASPM Off:     " + (IsPciePowerSavingOff() ? "ATIVO" : "Padrao"));
            sb.AppendLine("  HAGS GPU:          " + (IsHagsEnabled() ? "ATIVO" : "Padrao"));
            sb.AppendLine("====================================================================");
            return sb.ToString();
        }

        // ================= UNIVERSAL FPS GAME PRESETS & OPTIMIZER =================
        public static bool SetDisableFullscreenOptimizations(string exePath, bool disable)
        {
            if (string.IsNullOrEmpty(exePath)) return false;
            try
            {
                using (RegistryKey rk = Registry.CurrentUser.CreateSubKey(@"Software\Microsoft\Windows NT\CurrentVersion\AppCompatFlags\Layers"))
                {
                    if (rk == null) return false;
                    if (disable) rk.SetValue(exePath, "~ DISABLEDXMAXIMIZEDWINDOWEDMODE", RegistryValueKind.String);
                    else if (rk.GetValue(exePath) != null) rk.DeleteValue(exePath, false);
                    return true;
                }
            }
            catch { return false; }
        }

        private static string FindExistingPath(params string[] candidates)
        {
            foreach (string c in candidates)
            {
                try { if (!string.IsNullOrEmpty(c) && File.Exists(c)) return c; } catch { }
            }
            return "";
        }

        public static List<FpsGamePreset> GetFpsGamePresets(HardwareProfile hw)
        {
            int cores = (hw != null && hw.CpuCores > 0) ? hw.CpuCores : Environment.ProcessorCount;
            int threads = (hw != null && hw.CpuThreads > 0) ? hw.CpuThreads : Environment.ProcessorCount;
            int codWorkers = Math.Max(2, Math.Min(12, cores - 1));
            bool isNv = hw != null && hw.IsNvidiaGpu;
            bool isAmd = hw != null && hw.IsAmdGpu;
            string reflexTip = isNv
                ? "• NVIDIA Reflex Baixa Latência: Ativado + Boost (menor input lag no pipeline de render)"
                : (isAmd
                    ? "• AMD Adrenalin: Radeon Anti-Lag Ativado • Radeon Chill Desativado • Enhanced Sync Off"
                    : "• Driver Gráfico: Modo de Baixa Latência Ativado • V-Sync Desativado");

            string local = Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData);
            string pf = Environment.GetFolderPath(Environment.SpecialFolder.ProgramFiles);
            string pf86 = Environment.GetFolderPath(Environment.SpecialFolder.ProgramFilesX86);

            List<FpsGamePreset> list = new List<FpsGamePreset>();

            // 1. VALORANT
            FpsGamePreset val = new FpsGamePreset
            {
                Id = "valorant",
                Name = "VALORANT",
                Engine = "Unreal Engine 4 • Riot",
                IconPath = "M12 22a10 10 0 1 0 0-20 10 10 0 0 0 0 20z M12 16a4 4 0 1 0 0-8 4 4 0 0 0 0 8z",
                ProcessName = "VALORANT-Win64-Shipping",
                ExePath = FindExistingPath(
                    @"C:\Riot Games\VALORANT\live\ShooterGame\Binaries\Win64\VALORANT-Win64-Shipping.exe",
                    @"D:\Riot Games\VALORANT\live\ShooterGame\Binaries\Win64\VALORANT-Win64-Shipping.exe"),
                LaunchOrConfigTitle = "Ajustes Chave de Engine & Input (VALORANT)",
                LaunchOrConfigValue = "RawInputBuffer=ON  |  MultithreadedRendering=ON  |  VSync=OFF",
                LaunchOrConfigNote = "Ative 'Buffer de Entrada Bruta' em Geral > Mouse para polling rate 1000Hz–8000Hz sem micro-stutters."
            };
            val.IsInstalled = !string.IsNullOrEmpty(val.ExePath);
            val.CacheFolders.Add(Path.Combine(local, @"VALORANT\Saved\webcache"));
            val.CacheFolders.Add(Path.Combine(local, @"VALORANT\Saved\webcache_4430"));
            val.CacheFolders.Add(Path.Combine(local, @"VALORANT\Saved\Logs"));
            val.VideoChecklist.Add("• Renderização Multithread: Ativado (essencial para FPS alto na sua CPU)");
            val.VideoChecklist.Add("• Material / Textura / Detalhe / UI: Baixo  |  Vinheta & V-Sync: Desativado");
            val.VideoChecklist.Add("• Anti-Aliasing: MSAA 2x ou Nenhum  |  Filtragem Anisotrópica: 2x ou 4x");
            val.VideoChecklist.Add("• Melhorar Clareza / Bloom / Distorção / Sombras Projetadas: Desativado");
            val.VideoChecklist.Add(reflexTip);
            list.Add(val);

            // 2. CALL OF DUTY / WARZONE
            FpsGamePreset cod = new FpsGamePreset
            {
                Id = "cod",
                Name = "Call of Duty / Warzone",
                Engine = "IW 9.0 Engine • Activision",
                IconPath = "M12 2L2 7l10 5 10-5-10-5z M2 17l10 5 10-5 M2 12l10 5 10-5",
                ProcessName = "cod",
                ExePath = FindExistingPath(
                    Path.Combine(pf86, @"Call of Duty\_retail_\cod.exe"),
                    Path.Combine(pf86, @"Steam\steamapps\common\Call of Duty HQ\cod.exe"),
                    @"D:\Games\Call of Duty\_retail_\cod.exe",
                    @"D:\SteamLibrary\steamapps\common\Call of Duty HQ\cod.exe"),
                LaunchOrConfigTitle = string.Format("Configuração options.4.cod23.cst (Calculado para {0} Núcleos)", cores),
                LaunchOrConfigValue = string.Format("RendererWorkerCount:0.0 = {0}  |  VideoMemoryScale:0.0 = 0.75", codWorkers),
                LaunchOrConfigNote = "Abra Documentos\\Call of Duty\\players\\options.*.cst e defina RendererWorkerCount para (núcleos físicos - 1) para eliminar stutters no Warzone."
            };
            cod.IsInstalled = !string.IsNullOrEmpty(cod.ExePath);
            cod.CacheFolders.Add(Path.Combine(local, @"Activision\Call of Duty\shadercache"));
            cod.CacheFolders.Add(Path.Combine(local, @"NVIDIA\DXCache"));
            cod.VideoChecklist.Add("• Modo de Exibição: Tela Cheia Exclusiva  |  Escala de VRAM: 70%–80%");
            cod.VideoChecklist.Add("• Upscaling: FidelityFX CAS (70–80%) para nitidez ou DLSS/FSR em Desempenho");
            cod.VideoChecklist.Add("• Streaming de Texturas Sob Demanda: Mínimo (evita picos de ping e lag)");
            cod.VideoChecklist.Add("• Sombras / Reflexos / Volumetria / Água / Clima: Baixo ou Desativado");
            cod.VideoChecklist.Add(reflexTip);
            list.Add(cod);

            // 3. RAINBOW SIX SIEGE
            FpsGamePreset r6 = new FpsGamePreset
            {
                Id = "r6",
                Name = "Rainbow Six Siege",
                Engine = "AnvilNext 2.0 • Ubisoft",
                IconPath = "M12 22s8-4 8-10V5l-8-3-8 3v7c0 6 8 10 8 10z M9 12l2 2 4-4",
                ProcessName = "RainbowSix",
                ExePath = FindExistingPath(
                    Path.Combine(pf86, @"Steam\steamapps\common\Tom Clancy's Rainbow Six Siege\RainbowSix.exe"),
                    Path.Combine(pf86, @"Ubisoft\Ubisoft Game Launcher\games\Tom Clancy's Rainbow Six Siege\RainbowSix.exe"),
                    @"D:\SteamLibrary\steamapps\common\Tom Clancy's Rainbow Six Siege\RainbowSix.exe"),
                LaunchOrConfigTitle = "Parâmetros Competitivos Recomendados (R6 Siege)",
                LaunchOrConfigValue = "DirectX 12 / Vulkan  |  RawInput=ON  |  VSync=OFF",
                LaunchOrConfigNote = "Mantenha Sombras em 'Médio' (nunca Baixo) para continuar vendo sombras dinâmicas de operadores inimigos em corredores."
            };
            r6.IsInstalled = !string.IsNullOrEmpty(r6.ExePath);
            r6.CacheFolders.Add(Path.Combine(local, @"Ubisoft\r6siege"));
            r6.VideoChecklist.Add("• Qualidade de Sombras: Médio (essencial para ver sombras de inimigos)");
            r6.VideoChecklist.Add("• Qualidade de LOD: Médio ou Alto (melhora visibilidade em pixels distantes)");
            r6.VideoChecklist.Add("• Texturas: Médio/Alto (conforme VRAM)  |  Shading / Reflexos / Oclusão: Baixo/Off");
            r6.VideoChecklist.Add("• Anti-Aliasing: Desativado ou T-AA com Escala 100% + Nitidez 50");
            r6.VideoChecklist.Add(reflexTip);
            list.Add(r6);

            // 4. FORTNITE
            FpsGamePreset fn = new FpsGamePreset
            {
                Id = "fortnite",
                Name = "Fortnite",
                Engine = "Unreal Engine 5 • Epic Games",
                IconPath = "M13 2L3 14h9l-1 8 10-12h-9l1-8z",
                ProcessName = "FortniteClient-Win64-Shipping",
                ExePath = FindExistingPath(
                    Path.Combine(pf, @"Epic Games\Fortnite\FortniteGame\Binaries\Win64\FortniteClient-Win64-Shipping.exe"),
                    @"D:\Epic Games\Fortnite\FortniteGame\Binaries\Win64\FortniteClient-Win64-Shipping.exe"),
                LaunchOrConfigTitle = "Argumentos de Linha de Comando (Epic Games Launcher)",
                LaunchOrConfigValue = "-USEALLAVAILABLECORES -nosplash -notexturestreaming -lanplay",
                LaunchOrConfigNote = "Na Epic Games: Configurações > Fortnite > Argumentos adicionais de linha de comando. Use Modo Desempenho (DirectX 11) para máximo FPS."
            };
            fn.IsInstalled = !string.IsNullOrEmpty(fn.ExePath);
            fn.CacheFolders.Add(Path.Combine(local, @"FortniteGame\Saved\Logs"));
            fn.CacheFolders.Add(Path.Combine(local, @"FortniteGame\Saved\Crashes"));
            fn.VideoChecklist.Add("• Modo de Renderização: Desempenho (Fidelidade Gráfica Baixa) ou DirectX 12");
            fn.VideoChecklist.Add("• Nanite / Lumen / Sombras / Pós-Processamento / Efeitos: Desativado ou Baixo");
            fn.VideoChecklist.Add("• Distância de Visão: Média ou Longe  |  Malhas (Meshes): Baixo (competitivo)");
            fn.VideoChecklist.Add("• Replays: Desative gravação de Replays em Configurações para reduzir quedas de FPS");
            fn.VideoChecklist.Add(reflexTip);
            list.Add(fn);

            // 5. APEX LEGENDS
            FpsGamePreset apex = new FpsGamePreset
            {
                Id = "apex",
                Name = "Apex Legends",
                Engine = "Source (Respawn) • EA",
                IconPath = "M22 12h-4l-3 9L9 3l-3 9H2",
                ProcessName = "r5apex",
                ExePath = FindExistingPath(
                    Path.Combine(pf86, @"Steam\steamapps\common\Apex Legends\r5apex.exe"),
                    Path.Combine(pf, @"EA Games\Apex\r5apex.exe"),
                    @"D:\SteamLibrary\steamapps\common\Apex Legends\r5apex.exe"),
                LaunchOrConfigTitle = string.Format("Opções de Inicialização Steam / EA App ({0} Threads)", threads),
                LaunchOrConfigValue = string.Format("-novid -dev +fps_max 0 +cl_showfps 4 -threads {0}", threads),
                LaunchOrConfigNote = "Cole nas Opções de Inicialização do Apex Legends na Steam ou EA App para pular intros e liberar o teto de FPS."
            };
            apex.IsInstalled = !string.IsNullOrEmpty(apex.ExePath);
            apex.CacheFolders.Add(Path.Combine(local, @"Respawn\Apex\local"));
            apex.VideoChecklist.Add("• Modo de Exibição: Tela Cheia  |  V-Sync: Desativado  |  Adaptive Res: 0");
            apex.VideoChecklist.Add("• Orçamento de Streaming de Textura: 2–3 GB (evita engasgos de VRAM)");
            apex.VideoChecklist.Add("• Detalhe de Modelo: Baixo/Médio  |  Sombras / Iluminação Volumétrica / Ragdolls: Baixo/Off");
            apex.VideoChecklist.Add(reflexTip);
            list.Add(apex);

            // 6. OVERWATCH 2
            FpsGamePreset ow = new FpsGamePreset
            {
                Id = "overwatch2",
                Name = "Overwatch 2",
                Engine = "Blizzard Engine • Battle.net",
                IconPath = "M4 4h16v16H4z M9 9h6v6H9z",
                ProcessName = "Overwatch",
                ExePath = FindExistingPath(
                    Path.Combine(pf86, @"Overwatch\_retail_\Overwatch.exe"),
                    Path.Combine(pf86, @"Steam\steamapps\common\Overwatch\Overwatch.exe"),
                    @"D:\SteamLibrary\steamapps\common\Overwatch\Overwatch.exe"),
                LaunchOrConfigTitle = "Ajustes de Baixa Latência (Overwatch 2)",
                LaunchOrConfigValue = "ReduceBuffering=ON  |  HighPrecisionMouseInput=ON  |  DynamicRenderScale=OFF",
                LaunchOrConfigNote = "Ative 'Entrada de Mouse de Alta Precisão' em Jogabilidade para disparos registrados entre frames (sub-tick)."
            };
            ow.IsInstalled = !string.IsNullOrEmpty(ow.ExePath);
            ow.CacheFolders.Add(Path.Combine(local, @"Blizzard Entertainment\Overwatch\Cache"));
            ow.VideoChecklist.Add("• Escala de Renderização Dinâmica: Desativado  |  Escala Fixa: 75% ou 100%");
            ow.VideoChecklist.Add("• Reduzir Buffering: Ativado  |  V-Sync & Buffering Triplo: Desativado");
            ow.VideoChecklist.Add("• Qualidade Gráfica Geral: Baixo  |  Qualidade de Texturas: Médio");
            ow.VideoChecklist.Add(reflexTip);
            list.Add(ow);

            return list;
        }

        public static long CleanFpsGameCaches(FpsGamePreset preset, out int deletedFiles)
        {
            deletedFiles = 0;
            long freed = 0;
            List<string> folders = new List<string>();
            if (preset != null && preset.CacheFolders != null) folders.AddRange(preset.CacheFolders);

            // Also include DirectX Shader Cache for smooth frame pacing
            string local = Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData);
            folders.Add(Path.Combine(local, "D3DSCache"));

            foreach (string dir in folders)
            {
                try
                {
                    if (!Directory.Exists(dir)) continue;
                    foreach (string file in Directory.GetFiles(dir, "*", SearchOption.AllDirectories))
                    {
                        try
                        {
                            long sz = new FileInfo(file).Length;
                            File.Delete(file);
                            freed += sz;
                            deletedFiles++;
                        }
                        catch { }
                    }
                }
                catch { }
            }
            return freed;
        }

        public static string ApplyFpsGamePreset(FpsGamePreset preset)
        {
            if (preset == null) return "Nenhum jogo selecionado.";
            List<string> applied = new List<string>();

            if (!string.IsNullOrEmpty(preset.ExePath) && File.Exists(preset.ExePath))
            {
                if (SetGameHighPerfGpu(preset.ExePath, true)) applied.Add("GPU Alto Desempenho");
                if (SetDisableFullscreenOptimizations(preset.ExePath, true)) applied.Add("FSO Off (menor input lag)");
            }

            ApplyWinTweak("gamemode", true);
            ApplyWinTweak("gamedvr", true);
            ApplyWinTweak("mouse1to1", true);
            ApplyWinTweak("mmcss", true);
            ActivateBestPowerPlan();
            applied.Add("Pacote Competitivo + Energia Máxima");

            int delFiles;
            long freed = CleanFpsGameCaches(preset, out delFiles);
            if (freed > 0) applied.Add("Cache limpo (" + FormatBytes(freed) + ")");

            return string.Join(" • ", applied.ToArray());
        }

        // ================= APP UPDATE CHECKER (GITHUB RELEASES API) =================
        public const string CurrentAppVersion = "2.1.0";

        // ================= CORE ISOLATION (WIN32 GetSystemCpuSetInformation) =================
        [DllImport("kernel32.dll", SetLastError = true)]
        private static extern bool GetSystemCpuSetInformation(IntPtr Information, uint BufferLength, out uint ReturnedLength, IntPtr Process, uint Flags);

        private class CpuSetEntry
        {
            public byte LogicalIndex;
            public byte CoreIndex;
            public byte LlcIndex;
            public byte EfficiencyClass;
        }

        public class CpuTopologyInfo
        {
            public bool Supported;
            public bool DetectedViaWin32;
            public long GameMask;
            public long BgMask;
            public int GameThreads;
            public int BgThreads;
            public string ModeLabel;
            public string SummaryLabel;
        }

        private static CpuTopologyInfo cachedTopology = null;

        public static CpuTopologyInfo DetectCpuTopology(HardwareProfile hw)
        {
            if (cachedTopology != null) return cachedTopology;

            CpuTopologyInfo info = new CpuTopologyInfo();
            int total = Math.Min(64, Environment.ProcessorCount);
            if (total < 6)
            {
                info.Supported = false;
                info.ModeLabel = "Compacta";
                info.SummaryLabel = string.Format("CPU com {0} threads — isolamento automático desativado (requer 6+ threads).", total);
                cachedTopology = info;
                return info;
            }

            List<CpuSetEntry> entries = QueryWin32CpuSets();
            if (entries.Count >= 6)
            {
                info.DetectedViaWin32 = true;
                info.Supported = true;

                // Tier 1: Hybrid CPU (distinct EfficiencyClass -> P-Cores vs E-Cores / Zen4c-5c)
                byte minEff = 255, maxEff = 0;
                foreach (CpuSetEntry e in entries)
                {
                    if (e.EfficiencyClass < minEff) minEff = e.EfficiencyClass;
                    if (e.EfficiencyClass > maxEff) maxEff = e.EfficiencyClass;
                }

                if (maxEff > minEff)
                {
                    HashSet<byte> pCores = new HashSet<byte>();
                    HashSet<byte> eCores = new HashSet<byte>();
                    foreach (CpuSetEntry e in entries)
                    {
                        if (e.LogicalIndex >= 64) continue;
                        if (e.EfficiencyClass == maxEff)
                        {
                            info.GameMask |= (1L << e.LogicalIndex);
                            info.GameThreads++;
                            pCores.Add(e.CoreIndex);
                        }
                        else
                        {
                            info.BgMask |= (1L << e.LogicalIndex);
                            info.BgThreads++;
                            eCores.Add(e.CoreIndex);
                        }
                    }
                    info.ModeLabel = "Híbrida (P-Cores / E-Cores)";
                    info.SummaryLabel = string.Format("Topologia Real (Híbrida): {0}P/{1}T (Jogo) • {2}E/{3}T (Fundo) via Win32 CpuSet.",
                        pCores.Count, info.GameThreads, eCores.Count, info.BgThreads);
                    cachedTopology = info;
                    return info;
                }

                // Tier 2: Multi-CCD CPU (distinct LastLevelCacheIndex -> CCD0 / 3D V-Cache vs CCD1)
                List<byte> llcList = new List<byte>();
                foreach (CpuSetEntry e in entries)
                    if (!llcList.Contains(e.LlcIndex)) llcList.Add(e.LlcIndex);
                llcList.Sort();

                if (llcList.Count > 1)
                {
                    byte primaryLlc = llcList[0];
                    HashSet<byte> ccd0Cores = new HashSet<byte>();
                    HashSet<byte> ccd1Cores = new HashSet<byte>();
                    foreach (CpuSetEntry e in entries)
                    {
                        if (e.LogicalIndex >= 64) continue;
                        if (e.LlcIndex == primaryLlc)
                        {
                            info.GameMask |= (1L << e.LogicalIndex);
                            info.GameThreads++;
                            ccd0Cores.Add(e.CoreIndex);
                        }
                        else
                        {
                            info.BgMask |= (1L << e.LogicalIndex);
                            info.BgThreads++;
                            ccd1Cores.Add(e.CoreIndex);
                        }
                    }
                    info.ModeLabel = "Multi-CCD (CCD0 / CCD1)";
                    info.SummaryLabel = string.Format("Topologia Real (Multi-CCD): CCD0 {0}C/{1}T (Jogo) • CCD1+ {2}C/{3}T (Fundo) via Win32 CpuSet.",
                        ccd0Cores.Count, info.GameThreads, ccd1Cores.Count, info.BgThreads);
                    cachedTopology = info;
                    return info;
                }

                // Tier 3: Homogeneous Single-CCD CPU (group by physical CoreIndex, reserve last 1-2 physical cores)
                List<byte> coreIds = new List<byte>();
                foreach (CpuSetEntry e in entries)
                    if (!coreIds.Contains(e.CoreIndex)) coreIds.Add(e.CoreIndex);
                coreIds.Sort();

                int bgCoreCount = coreIds.Count >= 6 ? 2 : 1;
                int gameCoreCount = Math.Max(2, coreIds.Count - bgCoreCount);
                HashSet<byte> gameCoreSet = new HashSet<byte>();
                for (int i = 0; i < gameCoreCount; i++) gameCoreSet.Add(coreIds[i]);

                foreach (CpuSetEntry e in entries)
                {
                    if (e.LogicalIndex >= 64) continue;
                    if (gameCoreSet.Contains(e.CoreIndex))
                    {
                        info.GameMask |= (1L << e.LogicalIndex);
                        info.GameThreads++;
                    }
                    else
                    {
                        info.BgMask |= (1L << e.LogicalIndex);
                        info.BgThreads++;
                    }
                }
                info.ModeLabel = "Homogênea";
                info.SummaryLabel = string.Format("Topologia Real (Homogênea): {0}C/{1}T (Jogo) • {2}C/{3}T (Fundo) via Win32 CpuSet.",
                    gameCoreCount, info.GameThreads, coreIds.Count - gameCoreCount, info.BgThreads);
                cachedTopology = info;
                return info;
            }

            // Fallback heuristic (legacy Windows < 10)
            info.Supported = true;
            info.DetectedViaWin32 = false;
            int fallbackGame = ComputeGameThreadCount(total, hw);
            info.GameThreads = fallbackGame;
            info.BgThreads = total - fallbackGame;
            for (int i = 0; i < fallbackGame; i++) info.GameMask |= (1L << i);
            for (int i = fallbackGame; i < total; i++) info.BgMask |= (1L << i);
            info.ModeLabel = "Heurística";
            info.SummaryLabel = string.Format("CPU ({0}T): Jogo nos núcleos 0–{1} • Apps de fundo nos núcleos {2}–{3}.",
                total, fallbackGame - 1, fallbackGame, total - 1);
            cachedTopology = info;
            return info;
        }

        private static List<CpuSetEntry> QueryWin32CpuSets()
        {
            List<CpuSetEntry> list = new List<CpuSetEntry>();
            IntPtr buf = IntPtr.Zero;
            try
            {
                uint reqLen = 0;
                GetSystemCpuSetInformation(IntPtr.Zero, 0, out reqLen, IntPtr.Zero, 0);
                if (reqLen == 0) return list;

                buf = Marshal.AllocHGlobal((int)reqLen);
                uint retLen = 0;
                if (!GetSystemCpuSetInformation(buf, reqLen, out retLen, IntPtr.Zero, 0)) return list;

                int offset = 0;
                while (offset + 20 <= (int)retLen)
                {
                    int size = Marshal.ReadInt32(buf, offset);
                    int type = Marshal.ReadInt32(buf, offset + 4);
                    if (size <= 0) break;
                    if (type == 0) // CpuSetInformation
                    {
                        short group = Marshal.ReadInt16(buf, offset + 12);
                        if (group == 0)
                        {
                            list.Add(new CpuSetEntry
                            {
                                LogicalIndex = Marshal.ReadByte(buf, offset + 14),
                                CoreIndex = Marshal.ReadByte(buf, offset + 15),
                                LlcIndex = Marshal.ReadByte(buf, offset + 16),
                                EfficiencyClass = Marshal.ReadByte(buf, offset + 18)
                            });
                        }
                    }
                    offset += size;
                }
            }
            catch { }
            finally
            {
                if (buf != IntPtr.Zero) Marshal.FreeHGlobal(buf);
            }
            return list;
        }

        private static readonly string[] BackgroundAffinityTargets = new string[] {
            "chrome", "msedge", "brave", "opera", "firefox", "Discord", "Spotify",
            "obs64", "obs32", "steamwebhelper", "EpicGamesLauncher", "UnrealCEFSubProcess",
            "OneDrive", "Teams", "WhatsApp", "Code", "SearchHost"
        };
        private static List<int> isolatedBgPids = new List<int>();

        public static string GetCoreIsolationTopologyLabel(HardwareProfile hw)
        {
            return DetectCpuTopology(hw).SummaryLabel;
        }

        private static int ComputeGameThreadCount(int total, HardwareProfile hw)
        {
            if (total >= 20) return 12;
            if (total >= 16) return 12;
            if (total >= 12) return 8;
            if (total >= 8) return 6;
            return total - 2;
        }

        public static CoreIsolationSummary ApplyCoreIsolation(Process gameProc, HardwareProfile hw)
        {
            CoreIsolationSummary sum = new CoreIsolationSummary();
            CpuTopologyInfo topo = DetectCpuTopology(hw);
            if (!topo.Supported || topo.GameMask == 0 || topo.BgMask == 0)
            {
                sum.Supported = false;
                sum.Description = topo.SummaryLabel;
                return sum;
            }

            sum.Supported = true;
            sum.GameThreadCount = topo.GameThreads;
            sum.BgThreadCount = topo.BgThreads;

            if (gameProc != null)
            {
                try
                {
                    gameProc.ProcessorAffinity = new IntPtr(topo.GameMask);
                    sum.GameAffinitySet = true;
                }
                catch { sum.GameAffinitySet = false; }
            }

            int isolatedCount = 0;
            foreach (string name in BackgroundAffinityTargets)
            {
                try
                {
                    foreach (Process p in Process.GetProcessesByName(name))
                    {
                        try
                        {
                            p.ProcessorAffinity = new IntPtr(topo.BgMask);
                            if (!isolatedBgPids.Contains(p.Id)) isolatedBgPids.Add(p.Id);
                            isolatedCount++;
                        }
                        catch { }
                    }
                }
                catch { }
            }
            sum.BackgroundAppsIsolated = isolatedCount;
            sum.Description = string.Format("{0} processos de fundo isolados ({1}) • {2} threads livres para jogos.",
                isolatedCount, topo.ModeLabel, topo.GameThreads);
            return sum;
        }

        public static int RestoreAllCoreAffinities()
        {
            int total = Math.Min(64, Environment.ProcessorCount);
            long allMask = 0;
            for (int i = 0; i < total; i++) allMask |= (1L << i);
            IntPtr fullAffinity = new IntPtr(allMask);

            int restored = 0;
            foreach (int pid in isolatedBgPids)
            {
                try
                {
                    Process p = Process.GetProcessById(pid);
                    p.ProcessorAffinity = fullAffinity;
                    restored++;
                }
                catch { }
            }
            isolatedBgPids.Clear();
            return restored;
        }

        public static long GetFullCpuAffinityMask()
        {
            int total = Math.Min(64, Environment.ProcessorCount);
            long allMask = 0;
            for (int i = 0; i < total; i++) allMask |= (1L << i);
            return allMask;
        }

        public static string FormatCpuAffinityMask(long mask)
        {
            int total = Math.Min(64, Environment.ProcessorCount);
            long full = GetFullCpuAffinityMask();
            if (mask <= 0 || (mask & full) == full) return "Padrão (Todos)";

            List<int> selected = new List<int>();
            for (int i = 0; i < total; i++)
            {
                if ((mask & (1L << i)) != 0) selected.Add(i);
            }
            if (selected.Count == 0) return "Padrão (Todos)";

            if (selected.Count <= 8)
            {
                List<string> ids = new List<string>();
                foreach (int id in selected) ids.Add(id.ToString());
                return string.Format("CPUs: {0} ({1}T)", string.Join(", ", ids.ToArray()), selected.Count);
            }

            // Format contiguous ranges compactly (e.g. 0-5, 8-11)
            List<string> parts = new List<string>();
            int start = selected[0];
            int prev = selected[0];
            for (int i = 1; i < selected.Count; i++)
            {
                if (selected[i] == prev + 1)
                {
                    prev = selected[i];
                }
                else
                {
                    parts.Add(start == prev ? start.ToString() : (start + "-" + prev));
                    start = selected[i];
                    prev = selected[i];
                }
            }
            parts.Add(start == prev ? start.ToString() : (start + "-" + prev));

            return string.Format("CPUs: {0} ({1}T)", string.Join(", ", parts.ToArray()), selected.Count);
        }

        public static string FormatCpuAffinityBadge(long mask)
        {
            int total = Math.Min(64, Environment.ProcessorCount);
            long full = GetFullCpuAffinityMask();
            if (mask <= 0 || (mask & full) == full) return "AFINIDADE CPU";

            List<int> selected = new List<int>();
            for (int i = 0; i < total; i++)
            {
                if ((mask & (1L << i)) != 0) selected.Add(i);
            }
            if (selected.Count == 0) return "AFINIDADE CPU";

            if (selected.Count <= 4)
            {
                List<string> ids = new List<string>();
                foreach (int id in selected) ids.Add(id.ToString());
                return "CPU // " + string.Join(",", ids.ToArray());
            }

            return string.Format("CPU // {0}T", selected.Count);
        }

        public static int ApplyProcessCpuAffinity(string processName, long mask)
        {
            if (string.IsNullOrEmpty(processName)) return 0;
            long full = GetFullCpuAffinityMask();
            long target = (mask > 0) ? (mask & full) : full;
            if (target == 0) target = full;

            int count = 0;
            try
            {
                foreach (Process p in Process.GetProcessesByName(processName))
                {
                    try
                    {
                        p.ProcessorAffinity = new IntPtr(target);
                        count++;
                    }
                    catch { }
                }
            }
            catch { }
            return count;
        }

        // ================= STUTTER WATCHDOG (1% LOW CULPRIT DETECTOR) =================
        private static Dictionary<int, TimeSpan> prevProcCpuTimes = new Dictionary<int, TimeSpan>();
        private static DateTime prevWatchdogUtc = DateTime.MinValue;
        private static Dictionary<string, StutterCulpritItem> watchdogCulprits = new Dictionary<string, StutterCulpritItem>(StringComparer.OrdinalIgnoreCase);

        public static void ResetStutterWatchdog()
        {
            prevProcCpuTimes.Clear();
            watchdogCulprits.Clear();
            prevWatchdogUtc = DateTime.MinValue;
        }

        public static List<StutterCulpritItem> SampleStutterWatchdog(Process[] allProcs, string activeGameName)
        {
            DateTime now = DateTime.UtcNow;
            double dtMs = prevWatchdogUtc == DateTime.MinValue ? 0 : (now - prevWatchdogUtc).TotalMilliseconds;
            int logicalCpus = Math.Max(1, Environment.ProcessorCount);
            int myPid = Process.GetCurrentProcess().Id;

            Dictionary<int, TimeSpan> nextTimes = new Dictionary<int, TimeSpan>();
            foreach (Process p in allProcs)
            {
                try
                {
                    if (p.Id == myPid || p.Id == 0 || p.Id == 4) continue;
                    string name = p.ProcessName;
                    if (string.IsNullOrEmpty(name)) continue;
                    if (name.Equals("Idle", StringComparison.OrdinalIgnoreCase)
                        || name.Equals("System", StringComparison.OrdinalIgnoreCase)
                        || name.Equals("Registry", StringComparison.OrdinalIgnoreCase)
                        || name.Equals("Memory Compression", StringComparison.OrdinalIgnoreCase)) continue;
                    if (!string.IsNullOrEmpty(activeGameName) && name.Equals(activeGameName, StringComparison.OrdinalIgnoreCase)) continue;

                    TimeSpan curCpu = p.TotalProcessorTime;
                    nextTimes[p.Id] = curCpu;

                    if (dtMs > 400 && prevProcCpuTimes.ContainsKey(p.Id))
                    {
                        double cpuDeltaMs = (curCpu - prevProcCpuTimes[p.Id]).TotalMilliseconds;
                        double cpuPct = (cpuDeltaMs / (dtMs * logicalCpus)) * 100.0;
                        long ramMb = p.WorkingSet64 / (1024 * 1024);

                        // Flag process as a 1% Low stutter culprit if it spikes CPU >= 8% or combines high RAM + CPU >= 3.5%
                        if (cpuPct >= 8.0 || (ramMb >= 800 && cpuPct >= 3.5))
                        {
                            StutterCulpritItem item;
                            if (!watchdogCulprits.TryGetValue(name, out item))
                            {
                                item = new StutterCulpritItem { ProcessName = name, SpikeCount = 0, PeakCpuPercent = 0, PeakRamMb = 0 };
                                watchdogCulprits[name] = item;
                            }
                            item.SpikeCount++;
                            if (cpuPct > item.PeakCpuPercent) item.PeakCpuPercent = cpuPct;
                            if (ramMb > item.PeakRamMb) item.PeakRamMb = ramMb;
                            item.LastSeenTime = DateTime.Now.ToString("HH:mm:ss");
                        }
                    }
                }
                catch { }
            }

            prevProcCpuTimes = nextTimes;
            prevWatchdogUtc = now;

            List<StutterCulpritItem> list = new List<StutterCulpritItem>(watchdogCulprits.Values);
            list.Sort(delegate(StutterCulpritItem a, StutterCulpritItem b) {
                int c = b.SpikeCount.CompareTo(a.SpikeCount);
                return c != 0 ? c : b.PeakCpuPercent.CompareTo(a.PeakCpuPercent);
            });
            return list;
        }
        public const string RepoReleasesUrl = "https://github.com/jhonxtan/Framex/releases";
        private const string RepoApiLatestRelease = "https://api.github.com/repos/jhonxtan/Framex/releases/latest";

        public static UpdateCheckResult CheckForAppUpdates()
        {
            UpdateCheckResult res = new UpdateCheckResult
            {
                CurrentVersion = CurrentAppVersion,
                LatestVersion = CurrentAppVersion,
                ReleaseUrl = RepoReleasesUrl,
                DownloadUrl = RepoReleasesUrl
            };

            try
            {
                // Enable TLS 1.2 (3072) required by GitHub API on .NET Framework 4.0
                try { ServicePointManager.SecurityProtocol = (SecurityProtocolType)3072 | SecurityProtocolType.Tls; } catch { }

                HttpWebRequest req = (HttpWebRequest)WebRequest.Create(RepoApiLatestRelease);
                req.Method = "GET";
                req.UserAgent = "Framex/" + CurrentAppVersion;
                req.Accept = "application/vnd.github+json";
                req.Timeout = 6000;
                req.ReadWriteTimeout = 6000;

                using (HttpWebResponse resp = (HttpWebResponse)req.GetResponse())
                using (StreamReader sr = new StreamReader(resp.GetResponseStream(), Encoding.UTF8))
                {
                    string json = sr.ReadToEnd();
                    string tag = ExtractJsonString(json, "tag_name");
                    string htmlUrl = ExtractJsonString(json, "html_url");
                    string dlUrl = ExtractExeDownloadUrl(json);

                    if (!string.IsNullOrEmpty(htmlUrl)) res.ReleaseUrl = htmlUrl;
                    res.DownloadUrl = !string.IsNullOrEmpty(dlUrl) ? dlUrl : res.ReleaseUrl;

                    if (!string.IsNullOrEmpty(tag))
                    {
                        string cleanTag = tag.TrimStart('v', 'V').Trim();
                        res.LatestVersion = cleanTag;
                        res.Success = true;
                        res.UpdateAvailable = IsNewerVersion(cleanTag, CurrentAppVersion);
                        res.Message = res.UpdateAvailable
                            ? string.Format("Nova versão disponível: v{0} (você está na v{1}).", cleanTag, CurrentAppVersion)
                            : string.Format("Você já está na versão mais recente (v{0}).", CurrentAppVersion);
                    }
                    else
                    {
                        res.Success = true;
                        res.UpdateAvailable = false;
                        res.Message = string.Format("Você já está na versão mais recente (v{0}).", CurrentAppVersion);
                    }
                }
            }
            catch (WebException wex)
            {
                HttpWebResponse errResp = wex.Response as HttpWebResponse;
                if (errResp != null && errResp.StatusCode == HttpStatusCode.NotFound)
                {
                    // No GitHub Release published yet
                    res.Success = true;
                    res.UpdateAvailable = false;
                    res.Message = string.Format("Você está na versão mais recente (v{0}) — nenhuma release mais nova publicada no GitHub.", CurrentAppVersion);
                }
                else
                {
                    res.Success = false;
                    res.Message = "Não foi possível consultar o GitHub (verifique sua conexão com a internet).";
                }
            }
            catch
            {
                res.Success = false;
                res.Message = "Não foi possível verificar atualizações no momento.";
            }

            return res;
        }

        private static string ExtractJsonString(string json, string key)
        {
            Match m = Regex.Match(json, "\"" + Regex.Escape(key) + "\"\\s*:\\s*\"([^\"]+)\"");
            return m.Success ? m.Groups[1].Value : "";
        }

        private static string ExtractExeDownloadUrl(string json)
        {
            Match m = Regex.Match(json, "\"browser_download_url\"\\s*:\\s*\"([^\"]+\\.exe)\"", RegexOptions.IgnoreCase);
            return m.Success ? m.Groups[1].Value : "";
        }

        private static bool IsNewerVersion(string remoteVer, string localVer)
        {
            try
            {
                Version r = new Version(NormalizeVersion(remoteVer));
                Version l = new Version(NormalizeVersion(localVer));
                return r.CompareTo(l) > 0;
            }
            catch { return !string.Equals(remoteVer, localVer, StringComparison.OrdinalIgnoreCase); }
        }

        private static string NormalizeVersion(string v)
        {
            string clean = Regex.Replace(v ?? "0.0.0", "[^0-9.]", "");
            string[] parts = clean.Split(new char[] { '.' }, StringSplitOptions.RemoveEmptyEntries);
            if (parts.Length == 1) return parts[0] + ".0.0";
            if (parts.Length == 2) return parts[0] + "." + parts[1] + ".0";
            if (parts.Length >= 3) return parts[0] + "." + parts[1] + "." + parts[2];
            return "0.0.0";
        }

        public static List<PowerPlanItem> GetPowerPlans()
        {
            List<PowerPlanItem> list = new List<PowerPlanItem>();
            try
            {
                string output = RunCommandOutput("powercfg", "/list", 3000);
                string[] lines = output.Split(new char[] { '\r', '\n' }, StringSplitOptions.RemoveEmptyEntries);
                foreach (string line in lines)
                {
                    int idxColon = line.IndexOf(':');
                    int idxOpen = line.IndexOf('(');
                    int idxClose = line.LastIndexOf(')');
                    if (idxColon > 0 && idxOpen > idxColon && idxClose > idxOpen)
                    {
                        string guidPart = line.Substring(idxColon + 1, idxOpen - idxColon - 1).Trim();
                        string namePart = line.Substring(idxOpen + 1, idxClose - idxOpen - 1).Trim();
                        bool isActive = line.Trim().EndsWith("*");
                        if (guidPart.Length >= 32)
                        {
                            list.Add(new PowerPlanItem { Guid = guidPart, Name = namePart, IsActive = isActive });
                        }
                    }
                }
            }
            catch { }
            return list;
        }

        public static bool SetActivePowerPlan(string guid)
        {
            if (string.IsNullOrEmpty(guid)) return false;
            return RunCommandSilent("powercfg", "/setactive " + guid, 2500);
        }

        public static string ActivateBestPowerPlan()
        {
            List<PowerPlanItem> plans = GetPowerPlans();
            // Priority order: AMD Ryzen High Performance -> Bitsum Highest -> Ultimate -> High Performance
            string[] preferred = new string[] {
                "AMD Ryzen",
                "High Performance",
                "Alto desempenho",
                "Bitsum",
                "Desempenho Máximo",
                "Ultimate"
            };

            // First try AMD Ryzen High Performance specifically
            foreach (PowerPlanItem p in plans)
            {
                if (p.Name.IndexOf("Ryzen", StringComparison.OrdinalIgnoreCase) >= 0 &&
                    (p.Name.IndexOf("High", StringComparison.OrdinalIgnoreCase) >= 0 || p.Name.IndexOf("Alto", StringComparison.OrdinalIgnoreCase) >= 0))
                {
                    if (SetActivePowerPlan(p.Guid)) return p.Name;
                }
            }

            foreach (string kw in preferred)
            {
                foreach (PowerPlanItem p in plans)
                {
                    if (p.Name.IndexOf(kw, StringComparison.OrdinalIgnoreCase) >= 0 &&
                        p.Name.IndexOf("Balanced", StringComparison.OrdinalIgnoreCase) < 0 &&
                        p.Name.IndexOf("Equilibrado", StringComparison.OrdinalIgnoreCase) < 0)
                    {
                        if (SetActivePowerPlan(p.Guid)) return p.Name;
                    }
                }
            }
            // Fallback standard High Performance GUID
            if (SetActivePowerPlan("8c5e7fda-e8bf-4a96-9a85-a6e23a8c635c")) return "Alto Desempenho";
            return "";
        }

        [DllImport("powrprof.dll")]
        private static extern uint PowerGetActiveScheme(IntPtr UserRootPowerKey, out IntPtr ActivePolicyGuid);

        [DllImport("powrprof.dll")]
        private static extern uint PowerReadACValueIndex(IntPtr RootPowerKey, ref Guid SchemeGuid, ref Guid SubGroupOfPowerSettingsGuid, ref Guid PowerSettingGuid, out uint AcValueIndex);

        [DllImport("powrprof.dll")]
        private static extern uint PowerWriteACValueIndex(IntPtr RootPowerKey, ref Guid SchemeGuid, ref Guid SubGroupOfPowerSettingsGuid, ref Guid PowerSettingGuid, uint AcValueIndex);

        [DllImport("powrprof.dll")]
        private static extern uint PowerSetActiveScheme(IntPtr UserRootPowerKey, ref Guid SchemeGuid);

        [DllImport("kernel32.dll")]
        private static extern IntPtr LocalFree(IntPtr hMem);

        private static readonly Guid GUID_SUB_PROCESSOR = new Guid("54533251-82be-4824-96c1-47b60b740d00");
        private static readonly Guid GUID_PROCTHROTTLEMIN = new Guid("893dee8e-2bef-41e0-89c6-b55d0929964c");
        private static readonly Guid GUID_CPMINCORES = new Guid("0cc5b647-c1df-4637-891a-dec35c318583");
        private static readonly Guid GUID_SUB_PCIEXPRESS = new Guid("501a4d13-42af-4429-9fd1-a8218c268e20");
        private static readonly Guid GUID_PCI_ASPM = new Guid("ee12f906-d277-404b-b6da-e5fa1a576df5");

        private static bool GetActivePowerSchemeGuid(out Guid schemeGuid)
        {
            schemeGuid = Guid.Empty;
            IntPtr pGuid = IntPtr.Zero;
            try
            {
                if (PowerGetActiveScheme(IntPtr.Zero, out pGuid) == 0 && pGuid != IntPtr.Zero)
                {
                    schemeGuid = (Guid)Marshal.PtrToStructure(pGuid, typeof(Guid));
                    return true;
                }
            }
            catch { }
            finally
            {
                if (pGuid != IntPtr.Zero) LocalFree(pGuid);
            }
            return false;
        }

        private static int ReadActiveAcPowerSetting(Guid subGroup, Guid setting)
        {
            Guid scheme;
            if (!GetActivePowerSchemeGuid(out scheme)) return -1;
            uint val = 0;
            if (PowerReadACValueIndex(IntPtr.Zero, ref scheme, ref subGroup, ref setting, out val) == 0)
                return (int)val;
            return -1;
        }

        private static bool WriteActiveAcPowerSetting(Guid subGroup, Guid setting, uint value)
        {
            Guid scheme;
            if (!GetActivePowerSchemeGuid(out scheme)) return false;
            uint r1 = PowerWriteACValueIndex(IntPtr.Zero, ref scheme, ref subGroup, ref setting, value);
            if (r1 == 0)
            {
                PowerSetActiveScheme(IntPtr.Zero, ref scheme);
                return true;
            }
            return false;
        }

        // ================= HARDWARE SPECIFIC TWEAKS (UNIVERSAL AMD/INTEL/NVIDIA) =================
        public static bool IsCoreParkingDisabled()
        {
            int cpMin = ReadActiveAcPowerSetting(GUID_SUB_PROCESSOR, GUID_CPMINCORES);
            int procMin = ReadActiveAcPowerSetting(GUID_SUB_PROCESSOR, GUID_PROCTHROTTLEMIN);
            if (cpMin >= 0 && procMin >= 0) return (cpMin >= 100 && procMin >= 100);
            if (procMin >= 0) return procMin >= 100;
            return cpMin >= 100;
        }

        public static bool SetCoreParkingDisabled(bool disable)
        {
            uint val = disable ? 100u : 5u;
            bool ok1 = WriteActiveAcPowerSetting(GUID_SUB_PROCESSOR, GUID_CPMINCORES, val);
            bool ok2 = WriteActiveAcPowerSetting(GUID_SUB_PROCESSOR, GUID_PROCTHROTTLEMIN, val);
            if (!ok1 || !ok2)
            {
                string sVal = disable ? "100" : "5";
                RunCommandSilent("powercfg", "/setacvalueindex scheme_current sub_processor CPMINCORES " + sVal, 2500);
                RunCommandSilent("powercfg", "/setacvalueindex scheme_current sub_processor PROCTHROTTLEMIN " + sVal, 2500);
                RunCommandSilent("powercfg", "/setactive scheme_current", 2500);
            }
            return IsCoreParkingDisabled() == disable;
        }

        public static bool ApplyRyzenNoCoreParking()
        {
            return SetCoreParkingDisabled(true);
        }

        public static bool IsPciePowerSavingOff()
        {
            int val = ReadActiveAcPowerSetting(GUID_SUB_PCIEXPRESS, GUID_PCI_ASPM);
            return val == 0;
        }

        public static bool SetPciePowerSavingOff(bool disableSaving)
        {
            // 0 = Off (max performance), 1 = Moderate power savings
            uint val = disableSaving ? 0u : 1u;
            bool ok = WriteActiveAcPowerSetting(GUID_SUB_PCIEXPRESS, GUID_PCI_ASPM, val);
            if (!ok)
            {
                string sVal = disableSaving ? "0" : "1";
                RunCommandSilent("powercfg", "/setacvalueindex scheme_current 501a4d13-42af-4429-9fd1-a8218c268e20 ee12f906-d277-404b-b6da-e5fa1a576df5 " + sVal, 2500);
                RunCommandSilent("powercfg", "/setactive scheme_current", 2500);
            }
            return IsPciePowerSavingOff() == disableSaving;
        }

        public static bool ApplyPciePowerSavingOff()
        {
            return SetPciePowerSavingOff(true);
        }

        public static bool IsHagsEnabled()
        {
            return GetRegDwordEquals(Registry.LocalMachine, @"SYSTEM\CurrentControlSet\Control\GraphicsDrivers", "HwSchMode", 2);
        }

        public static bool SetHagsEnabled(bool enable)
        {
            return SetRegDword(Registry.LocalMachine, @"SYSTEM\CurrentControlSet\Control\GraphicsDrivers", "HwSchMode", enable ? 2 : 1);
        }

        public static bool IsMpoDisabled()
        {
            try
            {
                using (RegistryKey rk = Registry.LocalMachine.OpenSubKey(@"SOFTWARE\Microsoft\Windows\Dwm", false))
                {
                    if (rk != null)
                    {
                        object v = rk.GetValue("OverlayTestMode");
                        return v != null && Convert.ToInt32(v) == 5;
                    }
                }
            }
            catch { }
            return false;
        }

        public static bool SetMpoDisabled(bool disable)
        {
            try
            {
                using (RegistryKey rk = Registry.LocalMachine.CreateSubKey(@"SOFTWARE\Microsoft\Windows\Dwm"))
                {
                    if (rk == null) return false;
                    if (disable)
                        rk.SetValue("OverlayTestMode", 5, RegistryValueKind.DWord);
                    else
                        rk.DeleteValue("OverlayTestMode", false);
                    return true;
                }
            }
            catch { return false; }
        }

        public static bool RunSsdTrim(string driveLetter)
        {
            string letter = driveLetter.Replace(":", "").Trim();
            return RunCommandSilent("powershell", "-NoProfile -Command \"Optimize-Volume -DriveLetter " + letter + " -ReTrim -Verbose\"", 15000);
        }

        // ================= WINDOWS OPTIMIZER =================
        public static bool GetRegDwordEquals(RegistryKey root, string subKey, string name, int expected)
        {
            try
            {
                using (RegistryKey rk = root.OpenSubKey(subKey, false))
                {
                    if (rk == null) return false;
                    object val = rk.GetValue(name);
                    if (val == null) return false;
                    return Convert.ToInt32(val) == expected;
                }
            }
            catch { return false; }
        }

        public static bool SetRegDword(RegistryKey root, string subKey, string name, int value)
        {
            try
            {
                using (RegistryKey rk = root.CreateSubKey(subKey))
                {
                    if (rk == null) return false;
                    rk.SetValue(name, value, RegistryValueKind.DWord);
                    return true;
                }
            }
            catch { return false; }
        }

        public static bool SetRegString(RegistryKey root, string subKey, string name, string value)
        {
            try
            {
                using (RegistryKey rk = root.CreateSubKey(subKey))
                {
                    if (rk == null) return false;
                    rk.SetValue(name, value, RegistryValueKind.String);
                    return true;
                }
            }
            catch { return false; }
        }

        public static bool IsGameModeEnabled()
        {
            return GetRegDwordEquals(Registry.CurrentUser, @"Software\Microsoft\GameBar", "AutoGameModeEnabled", 1);
        }

        public static bool IsGameDvrDisabled()
        {
            return GetRegDwordEquals(Registry.CurrentUser, @"System\GameConfigStore", "GameDVR_Enabled", 0);
        }

        public static bool IsBackgroundAppsDisabled()
        {
            return GetRegDwordEquals(Registry.CurrentUser, @"Software\Microsoft\Windows\CurrentVersion\BackgroundAccessApplications", "GlobalUserDisabled", 1);
        }

        public static bool IsTransparencyDisabled()
        {
            return GetRegDwordEquals(Registry.CurrentUser, @"Software\Microsoft\Windows\CurrentVersion\Themes\Personalize", "EnableTransparency", 0);
        }

        public static bool IsTelemetryReduced()
        {
            return GetRegDwordEquals(Registry.CurrentUser, @"Software\Microsoft\Windows\CurrentVersion\AdvertisingInfo", "Enabled", 0) &&
                   GetRegDwordEquals(Registry.CurrentUser, @"Software\Microsoft\Windows\CurrentVersion\Privacy", "TailoredExperiencesWithDiagnosticDataEnabled", 0);
        }

        public static bool IsMenuDelayFast()
        {
            try
            {
                using (RegistryKey rk = Registry.CurrentUser.OpenSubKey(@"Control Panel\Desktop", false))
                {
                    if (rk == null) return false;
                    string v = Convert.ToString(rk.GetValue("MenuShowDelay"));
                    int ms;
                    return int.TryParse(v, out ms) && ms <= 50;
                }
            }
            catch { return false; }
        }

        public static bool IsMouseAccelDisabled()
        {
            try
            {
                using (RegistryKey rk = Registry.CurrentUser.OpenSubKey(@"Control Panel\Mouse", false))
                {
                    if (rk == null) return false;
                    return Convert.ToString(rk.GetValue("MouseSpeed")) == "0";
                }
            }
            catch { return false; }
        }

        public static bool IsMmcssOptimized()
        {
            return GetRegDwordEquals(Registry.LocalMachine, @"SOFTWARE\Microsoft\Windows NT\CurrentVersion\Multimedia\SystemProfile", "SystemResponsiveness", 0) &&
                   GetRegDwordEquals(Registry.LocalMachine, @"SOFTWARE\Microsoft\Windows NT\CurrentVersion\Multimedia\SystemProfile\Tasks\Games", "GPU Priority", 8);
        }

        public static bool IsAnimationsDisabled()
        {
            try
            {
                using (RegistryKey rk = Registry.CurrentUser.OpenSubKey(@"Control Panel\Desktop\WindowMetrics", false))
                {
                    if (rk != null && Convert.ToString(rk.GetValue("MinAnimate")) == "0") return true;
                }
            }
            catch { }
            return GetRegDwordEquals(Registry.CurrentUser, @"Software\Microsoft\Windows\CurrentVersion\Explorer\VisualEffects", "VisualFXSetting", 2);
        }

        public static bool IsWidgetsDisabled()
        {
            return GetRegDwordEquals(Registry.CurrentUser, @"Software\Microsoft\Windows\CurrentVersion\Explorer\Advanced", "TaskbarDa", 0);
        }

        public static bool IsServiceDisabled(string serviceName)
        {
            return GetRegDwordEquals(Registry.LocalMachine, @"SYSTEM\CurrentControlSet\Services\" + serviceName, "Start", 4);
        }

        public static bool IsForegroundPriorityOptimized()
        {
            return GetRegDwordEquals(Registry.LocalMachine, @"SYSTEM\CurrentControlSet\Control\PriorityControl", "Win32PrioritySeparation", 0x26);
        }

        public static bool IsHibernationDisabled()
        {
            return GetRegDwordEquals(Registry.LocalMachine, @"SYSTEM\CurrentControlSet\Control\Power", "HibernateEnabled", 0);
        }

        public static bool IsNagleDisabled()
        {
            try
            {
                using (RegistryKey ifaces = Registry.LocalMachine.OpenSubKey(@"SYSTEM\CurrentControlSet\Services\Tcpip\Parameters\Interfaces", false))
                {
                    if (ifaces == null) return false;
                    foreach (string sub in ifaces.GetSubKeyNames())
                    {
                        using (RegistryKey rk = ifaces.OpenSubKey(sub, false))
                        {
                            if (rk == null) continue;
                            object ack = rk.GetValue("TcpAckFrequency");
                            object nodelay = rk.GetValue("TCPNoDelay");
                            if (ack != null && nodelay != null && Convert.ToInt32(ack) == 1 && Convert.ToInt32(nodelay) == 1)
                                return true;
                        }
                    }
                }
            }
            catch { }
            return false;
        }

        public static bool SetNagleDisabled(bool disable)
        {
            if (!IsAdministrator()) return false;
            int updated = 0;
            try
            {
                using (RegistryKey ifaces = Registry.LocalMachine.OpenSubKey(@"SYSTEM\CurrentControlSet\Services\Tcpip\Parameters\Interfaces", false))
                {
                    if (ifaces == null) return false;
                    foreach (string sub in ifaces.GetSubKeyNames())
                    {
                        using (RegistryKey rk = ifaces.OpenSubKey(sub, true))
                        {
                            if (rk == null) continue;
                            string dhcp = Convert.ToString(rk.GetValue("DhcpIPAddress"));
                            object ipObj = rk.GetValue("IPAddress");
                            bool hasIp = (!string.IsNullOrEmpty(dhcp) && dhcp != "0.0.0.0") || (ipObj != null);
                            if (!hasIp) continue;

                            if (disable)
                            {
                                rk.SetValue("TcpAckFrequency", 1, RegistryValueKind.DWord);
                                rk.SetValue("TCPNoDelay", 1, RegistryValueKind.DWord);
                                rk.SetValue("TcpDelAckTicks", 0, RegistryValueKind.DWord);
                            }
                            else
                            {
                                if (rk.GetValue("TcpAckFrequency") != null) rk.DeleteValue("TcpAckFrequency", false);
                                if (rk.GetValue("TCPNoDelay") != null) rk.DeleteValue("TCPNoDelay", false);
                                if (rk.GetValue("TcpDelAckTicks") != null) rk.DeleteValue("TcpDelAckTicks", false);
                            }
                            updated++;
                        }
                    }
                }
            }
            catch { return false; }
            return updated > 0;
        }

        public static bool ApplyWinTweak(string id, bool enable)
        {
            switch (id)
            {
                case "gamemode":
                    SetRegDword(Registry.CurrentUser, @"Software\Microsoft\GameBar", "AllowAutoGameMode", enable ? 1 : 0);
                    return SetRegDword(Registry.CurrentUser, @"Software\Microsoft\GameBar", "AutoGameModeEnabled", enable ? 1 : 0);

                case "gamedvr":
                    SetRegDword(Registry.CurrentUser, @"System\GameConfigStore", "GameDVR_Enabled", enable ? 0 : 1);
                    SetRegDword(Registry.CurrentUser, @"Software\Microsoft\Windows\CurrentVersion\GameDVR", "AppCaptureEnabled", enable ? 0 : 1);
                    SetRegDword(Registry.CurrentUser, @"Software\Microsoft\GameBar", "UseNexusForGameBarEnabled", enable ? 0 : 1);
                    return true;

                case "bgapps":
                    SetRegDword(Registry.CurrentUser, @"Software\Microsoft\Windows\CurrentVersion\BackgroundAccessApplications", "GlobalUserDisabled", enable ? 1 : 0);
                    SetRegDword(Registry.CurrentUser, @"Software\Microsoft\Windows\CurrentVersion\Search", "BackgroundAppGlobalToggle", enable ? 0 : 1);
                    return true;

                case "visuals":
                    SetRegDword(Registry.CurrentUser, @"Software\Microsoft\Windows\CurrentVersion\Themes\Personalize", "EnableTransparency", enable ? 0 : 1);
                    SetRegString(Registry.CurrentUser, @"Control Panel\Desktop", "MenuShowDelay", enable ? "10" : "400");
                    return true;

                case "telemetry":
                    SetRegDword(Registry.CurrentUser, @"Software\Microsoft\Windows\CurrentVersion\AdvertisingInfo", "Enabled", enable ? 0 : 1);
                    SetRegDword(Registry.CurrentUser, @"Software\Microsoft\Windows\CurrentVersion\Privacy", "TailoredExperiencesWithDiagnosticDataEnabled", enable ? 0 : 1);
                    SetRegDword(Registry.CurrentUser, @"Software\Microsoft\Windows\CurrentVersion\ContentDeliveryManager", "SubscribedContent-338389Enabled", enable ? 0 : 1);
                    SetRegDword(Registry.CurrentUser, @"Software\Microsoft\Windows\CurrentVersion\ContentDeliveryManager", "SystemPaneSuggestionsEnabled", enable ? 0 : 1);
                    SetRegDword(Registry.CurrentUser, @"Software\Microsoft\Windows\CurrentVersion\ContentDeliveryManager", "SoftLandingEnabled", enable ? 0 : 1);
                    if (IsAdministrator())
                    {
                        SetRegDword(Registry.LocalMachine, @"SOFTWARE\Policies\Microsoft\Windows\DataCollection", "AllowTelemetry", enable ? 0 : 1);
                    }
                    return true;

                case "mouse1to1":
                    SetRegString(Registry.CurrentUser, @"Control Panel\Mouse", "MouseSpeed", enable ? "0" : "1");
                    SetRegString(Registry.CurrentUser, @"Control Panel\Mouse", "MouseThreshold1", enable ? "0" : "6");
                    SetRegString(Registry.CurrentUser, @"Control Panel\Mouse", "MouseThreshold2", enable ? "0" : "10");
                    return true;

                case "network":
                    RunCommandSilent("ipconfig", "/flushdns", 2000);
                    if (IsAdministrator())
                    {
                        SetRegDword(Registry.LocalMachine, @"SOFTWARE\Microsoft\Windows NT\CurrentVersion\Multimedia\SystemProfile", "NetworkThrottlingIndex", enable ? unchecked((int)0xffffffff) : 10);
                        SetRegDword(Registry.LocalMachine, @"SOFTWARE\Policies\Microsoft\Windows\DeliveryOptimization", "DODownloadMode", enable ? 0 : 1);
                    }
                    return true;

                case "mmcss":
                    if (!IsAdministrator()) return false;
                    SetRegDword(Registry.LocalMachine, @"SOFTWARE\Microsoft\Windows NT\CurrentVersion\Multimedia\SystemProfile", "SystemResponsiveness", enable ? 0 : 20);
                    SetRegDword(Registry.LocalMachine, @"SOFTWARE\Microsoft\Windows NT\CurrentVersion\Multimedia\SystemProfile\Tasks\Games", "GPU Priority", enable ? 8 : 2);
                    SetRegDword(Registry.LocalMachine, @"SOFTWARE\Microsoft\Windows NT\CurrentVersion\Multimedia\SystemProfile\Tasks\Games", "Priority", enable ? 6 : 2);
                    SetRegString(Registry.LocalMachine, @"SOFTWARE\Microsoft\Windows NT\CurrentVersion\Multimedia\SystemProfile\Tasks\Games", "Scheduling Category", enable ? "High" : "Medium");
                    SetRegString(Registry.LocalMachine, @"SOFTWARE\Microsoft\Windows NT\CurrentVersion\Multimedia\SystemProfile\Tasks\Games", "SFIO Priority", enable ? "High" : "Normal");
                    return true;

                case "mpo":
                    if (!IsAdministrator()) return false;
                    return SetMpoDisabled(enable);

                case "animations":
                    SetRegString(Registry.CurrentUser, @"Control Panel\Desktop\WindowMetrics", "MinAnimate", enable ? "0" : "1");
                    SetRegDword(Registry.CurrentUser, @"Software\Microsoft\Windows\CurrentVersion\Explorer\VisualEffects", "VisualFXSetting", enable ? 2 : 0);
                    SetRegDword(Registry.CurrentUser, @"Software\Microsoft\Windows\CurrentVersion\Explorer\Advanced", "TaskbarAnimations", enable ? 0 : 1);
                    return true;

                case "widgets":
                    SetRegDword(Registry.CurrentUser, @"Software\Microsoft\Windows\CurrentVersion\Explorer\Advanced", "TaskbarDa", enable ? 0 : 1);
                    SetRegDword(Registry.CurrentUser, @"Software\Microsoft\Windows\CurrentVersion\Feeds", "ShellFeedsTaskbarViewMode", enable ? 2 : 0);
                    if (IsAdministrator())
                    {
                        SetRegDword(Registry.LocalMachine, @"SOFTWARE\Policies\Microsoft\Edge", "StartupBoostEnabled", enable ? 0 : 1);
                        SetRegDword(Registry.LocalMachine, @"SOFTWARE\Policies\Microsoft\Edge", "BackgroundModeEnabled", enable ? 0 : 1);
                    }
                    return true;

                case "sysmain":
                    if (!IsAdministrator()) return false;
                    if (enable)
                    {
                        RunCommandSilent("sc", "stop SysMain", 3000);
                        return RunCommandSilent("sc", "config SysMain start= disabled", 3000);
                    }
                    else
                    {
                        bool ok = RunCommandSilent("sc", "config SysMain start= auto", 3000);
                        RunCommandSilent("sc", "start SysMain", 3000);
                        return ok;
                    }

                case "wsearch":
                    if (!IsAdministrator()) return false;
                    if (enable)
                    {
                        RunCommandSilent("sc", "stop WSearch", 3000);
                        return RunCommandSilent("sc", "config WSearch start= disabled", 3000);
                    }
                    else
                    {
                        bool ok = RunCommandSilent("sc", "config WSearch start= delayed-auto", 3000);
                        RunCommandSilent("sc", "start WSearch", 3000);
                        return ok;
                    }

                case "win32prio":
                    if (!IsAdministrator()) return false;
                    return SetRegDword(Registry.LocalMachine, @"SYSTEM\CurrentControlSet\Control\PriorityControl", "Win32PrioritySeparation", enable ? 0x26 : 0x02);

                case "hibernation":
                    if (!IsAdministrator()) return false;
                    return RunCommandSilent("powercfg", enable ? "/h off" : "/h on", 4000);

                case "nagle":
                    if (!IsAdministrator()) return false;
                    return SetNagleDisabled(enable);
            }
            return false;
        }

        // 3-State Windows Tweak Mode: 0 = OFF, 1 = PADRÃO, 2 = OTIMIZADO
        public static bool ApplyWinTweakMode(string id, int mode)
        {
            if (mode == 2) return ApplyWinTweak(id, true);
            if (mode == 1)
            {
                if (id == "gamemode")
                {
                    // Windows 10/11 default: AutoGameMode enabled
                    SetRegDword(Registry.CurrentUser, @"Software\Microsoft\GameBar", "AllowAutoGameMode", 1);
                    return SetRegDword(Registry.CurrentUser, @"Software\Microsoft\GameBar", "AutoGameModeEnabled", 1);
                }
                return ApplyWinTweak(id, false);
            }
            // mode == 0 (OFF)
            if (id == "gamemode")
            {
                SetRegDword(Registry.CurrentUser, @"Software\Microsoft\GameBar", "AllowAutoGameMode", 0);
                return SetRegDword(Registry.CurrentUser, @"Software\Microsoft\GameBar", "AutoGameModeEnabled", 0);
            }
            return ApplyWinTweak(id, false);
        }

        public static int GetWinTweakMode(string id)
        {
            switch (id)
            {
                case "gamemode": return IsGameModeEnabled() ? 2 : 0;
                case "gamedvr": return IsGameDvrDisabled() ? 2 : 1;
                case "bgapps": return IsBackgroundAppsDisabled() ? 2 : 1;
                case "visuals": return (IsTransparencyDisabled() || IsMenuDelayFast()) ? 2 : 1;
                case "telemetry": return IsTelemetryReduced() ? 2 : 1;
                case "mouse1to1": return IsMouseAccelDisabled() ? 2 : 1;
                case "network": return GetRegDwordEquals(Registry.LocalMachine, @"SOFTWARE\Microsoft\Windows NT\CurrentVersion\Multimedia\SystemProfile", "NetworkThrottlingIndex", unchecked((int)0xffffffff)) ? 2 : 1;
                case "mmcss": return IsMmcssOptimized() ? 2 : 1;
                case "mpo": return IsMpoDisabled() ? 2 : 1;
                case "animations": return IsAnimationsDisabled() ? 2 : 1;
                case "widgets": return IsWidgetsDisabled() ? 2 : 1;
                case "sysmain": return IsServiceDisabled("SysMain") ? 2 : 1;
                case "wsearch": return IsServiceDisabled("WSearch") ? 2 : 1;
                case "win32prio": return IsForegroundPriorityOptimized() ? 2 : 1;
                case "hibernation": return IsHibernationDisabled() ? 2 : 1;
                case "nagle": return IsNagleDisabled() ? 2 : 1;
            }
            return 1;
        }

        // ================= GAME OPTIMIZATION =================
        public static List<DetectedGameItem> DetectInstalledGames()
        {
            List<DetectedGameItem> games = new List<DetectedGameItem>();
            Dictionary<string, string> candidates = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);

            // Known game executables across common Steam/Epic/Riot paths
            string[] roots = new string[] {
                @"C:\Program Files (x86)\Steam\steamapps\common",
                @"C:\Program Files\Steam\steamapps\common",
                @"D:\SteamLibrary\steamapps\common",
                @"D:\Jogos",
                @"E:\SteamLibrary\steamapps\common",
                @"E:\Jogos",
                @"C:\Riot Games"
            };

            string[][] knownGames = new string[][] {
                new string[] { "Counter-Strike 2", @"Counter-Strike Global Offensive\game\bin\win64\cs2.exe" },
                new string[] { "VALORANT", @"VALORANT\live\ShooterGame\Binaries\Win64\VALORANT-Win64-Shipping.exe" },
                new string[] { "GTA V", @"Grand Theft Auto V\GTA5.exe" },
                new string[] { "Apex Legends", @"Apex Legends\r5apex.exe" },
                new string[] { "Dota 2", @"dota 2 beta\game\bin\win64\dota2.exe" },
                new string[] { "PUBG", @"PUBG\TslGame\Binaries\Win64\TslGame.exe" },
                new string[] { "Rust", @"Rust\RustClient.exe" },
                new string[] { "Rainbow Six Siege", @"Tom Clancy's Rainbow Six Siege\RainbowSix.exe" },
                new string[] { "Rocket League", @"rocketleague\Binaries\Win64\RocketLeague.exe" },
                new string[] { "Red Dead Redemption 2", @"Red Dead Redemption 2\RDR2.exe" },
                new string[] { "Cyberpunk 2077", @"Cyberpunk 2077\bin\x64\Cyberpunk2077.exe" }
            };

            foreach (string r in roots)
            {
                if (!Directory.Exists(r)) continue;
                foreach (string[] kg in knownGames)
                {
                    string full = Path.Combine(r, kg[1]);
                    if (File.Exists(full) && !candidates.ContainsKey(full))
                    {
                        candidates[full] = kg[0];
                    }
                }
            }

            // Also include any games already registered in UserGpuPreferences
            try
            {
                using (RegistryKey rk = Registry.CurrentUser.OpenSubKey(@"Software\Microsoft\DirectX\UserGpuPreferences", false))
                {
                    if (rk != null)
                    {
                        foreach (string valName in rk.GetValueNames())
                        {
                            if (valName.EndsWith(".exe", StringComparison.OrdinalIgnoreCase) && File.Exists(valName) && !candidates.ContainsKey(valName))
                            {
                                candidates[valName] = Path.GetFileNameWithoutExtension(valName);
                            }
                        }
                    }
                }
            }
            catch { }

            // Check GPU preference status for each
            using (RegistryKey rk = Registry.CurrentUser.OpenSubKey(@"Software\Microsoft\DirectX\UserGpuPreferences", false))
            {
                foreach (KeyValuePair<string, string> kv in candidates)
                {
                    bool hp = false;
                    if (rk != null)
                    {
                        string v = Convert.ToString(rk.GetValue(kv.Key));
                        if (v != null && v.IndexOf("GpuPreference=2", StringComparison.OrdinalIgnoreCase) >= 0) hp = true;
                    }
                    games.Add(new DetectedGameItem { Name = kv.Value, ExePath = kv.Key, HighPerfGpuEnabled = hp });
                }
            }

            return games;
        }

        public static bool SetGameHighPerfGpu(string exePath, bool enable)
        {
            try
            {
                using (RegistryKey rk = Registry.CurrentUser.CreateSubKey(@"Software\Microsoft\DirectX\UserGpuPreferences"))
                {
                    if (rk == null) return false;
                    if (enable)
                        rk.SetValue(exePath, "GpuPreference=2;", RegistryValueKind.String);
                    else
                        rk.DeleteValue(exePath, false);
                    return true;
                }
            }
            catch { return false; }
        }

        // ================= CS2 PRO CONFIG ENGINE =================
        public static string FindCs2CfgDirectory()
        {
            string[] candidates = new string[] {
                @"C:\Program Files (x86)\Steam\steamapps\common\Counter-Strike Global Offensive\game\csgo\cfg",
                @"C:\Program Files\Steam\steamapps\common\Counter-Strike Global Offensive\game\csgo\cfg",
                @"D:\SteamLibrary\steamapps\common\Counter-Strike Global Offensive\game\csgo\cfg",
                @"E:\SteamLibrary\steamapps\common\Counter-Strike Global Offensive\game\csgo\cfg"
            };
            foreach (string c in candidates)
            {
                if (Directory.Exists(c)) return c;
            }
            return candidates[0];
        }

        public static string GetRecommendedCs2LaunchOptions(HardwareProfile hw)
        {
            int cores = (hw != null && hw.CpuCores >= 2) ? hw.CpuCores : Environment.ProcessorCount;
            int threadsParam = Math.Min(17, cores + 1);
            return string.Format("-novid -nojoy -threads {0} +exec autoexec.cfg", threadsParam);
        }

        public static string GenerateCs2Autoexec(int profileIndex, HardwareProfile hw)
        {
            int monitorHz = (hw != null && hw.MonitorMaxSupportedHz >= 60) ? hw.MonitorMaxSupportedHz : 100;
            string hwLabel = (hw != null && !string.IsNullOrEmpty(hw.CpuName))
                ? (hw.CpuName + " + " + hw.GpuName)
                : "Hardware Detectado";

            int fpsCap = 0;
            string profileTitle = "COMPETITIVO MAX FPS (" + hwLabel + ")";
            int netBuf = 0;
            int hudTele = 2;

            if (profileIndex == 1)
            {
                profileTitle = "ZERO STUTTER & 1% LOW ESTAVEL (Frame Pacing " + monitorHz + "Hz)";
                fpsCap = Math.Max(180, monitorHz * 2);
                netBuf = 0;
            }
            else if (profileIndex == 2)
            {
                profileTitle = "COMPETITIVO EQUILIBRADO (Visibilidade + Performance)";
                fpsCap = 0;
                netBuf = 0;
                hudTele = 1;
            }

            StringBuilder sb = new StringBuilder();
            sb.AppendLine("// ========================================================");
            sb.AppendLine("// FRAMEX v2.0 - CS2 AUTOEXEC (UNIVERSAL)");
            sb.AppendLine("// Perfil: " + profileTitle);
            sb.AppendLine("// Gerado em: " + DateTime.Now.ToString("dd/MM/yyyy HH:mm"));
            sb.AppendLine("// ========================================================");
            sb.AppendLine("");
            sb.AppendLine("// --- FPS e Gerenciamento de CPU/GPU ---");
            sb.AppendLine("fps_max " + fpsCap + "                               // " + (fpsCap == 0 ? "FPS destravado na partida (menor input lag)" : "Trava estavel (2x Hz do monitor) para maximizar 1% Low FPS"));
            sb.AppendLine("fps_max_ui 120                          // Limita menu em 120 FPS (menos calor e consumo de GPU)");
            sb.AppendLine("fps_max_tools 120                       // Limita ferramentas/workshop");
            sb.AppendLine("");
            sb.AppendLine("// --- Latencia de Input & Frame Pacing (Source 2) ---");
            sb.AppendLine("engine_low_latency_sleep_after_client_tick true // Sincroniza entrega de frames apos client tick");
            sb.AppendLine("r_fullscreen_gamma 2.2                  // Brilho/visibilidade padrao competitiva");
            sb.AppendLine("");
            sb.AppendLine("// --- Interface Panorama & Telemetria (Ganho real em 1% Low) ---");
            sb.AppendLine("cl_allow_animated_avatars false         // Remove travamentos ao abrir TAB");
            sb.AppendLine("cl_teamcounter_playercount_large 1      // Mostra numero de jogadores vivos em vez de mini-avatares");
            sb.AppendLine("r_show_build_info false                 // Remove marca d'agua da build");
            sb.AppendLine("cl_hud_telemetry_frametime_show " + hudTele + "       // Mostra FPS e frametime apenas se houver problema/sempre");
            sb.AppendLine("cl_hud_telemetry_ping_show " + hudTele + "            // Monitoramento de ping");
            sb.AppendLine("cl_hud_telemetry_net_misdelivery_show 2 // Alerta se houver perda/jitter de pacotes");
            sb.AppendLine("hud_scaling 0.85                        // HUD limpo com maior visao periferica");
            sb.AppendLine("");
            sb.AppendLine("// --- Rede & Subtick (Otimizado para Fibra 1Gbps Cabeada) ---");
            sb.AppendLine("rate 786432                             // Banda maxima oficial CS2");
            sb.AppendLine("cl_net_buffer_ticks " + netBuf + "                   // 0 = menor atraso de interpolacao (ideal para cabo estavel)");
            sb.AppendLine("mm_dedicated_search_maxping 50          // Evita servidores com ping alto");
            sb.AppendLine("");
            sb.AppendLine("// --- Audio Competitivo (Clareza maxima de passos) ---");
            sb.AppendLine("speaker_config 2                        // Estereo limpo para fone de ouvido");
            sb.AppendLine("snd_headphone_eq 1                      // Equalizacao Natural (destaca passos e granadas)");
            sb.AppendLine("snd_spatialize_lerp 0.5                 // Equilibrio de isolamento L/R para localizacao precisa");
            sb.AppendLine("snd_steamaudio_enable_perspective_correction true // Audio 3D preciso");
            sb.AppendLine("snd_mute_losefocus false                // Continua ouvindo partida ao dar Alt+Tab");
            sb.AppendLine("snd_menumusic_volume 0                  // Remove musica de menu");
            sb.AppendLine("snd_roundstart_volume 0                 // Remove musica de inicio de round");
            sb.AppendLine("snd_roundend_volume 0                   // Remove musica de fim de round");
            sb.AppendLine("snd_tensecondwarning_volume 0.15        // Aviso discreto de 10 segundos da C4");
            sb.AppendLine("");
            sb.AppendLine("// --- Mira, Visibilidade & Qualidade de Vida ---");
            sb.AppendLine("cl_autohelp false                       // Remove dicas pop-up");
            sb.AppendLine("gameinstructor_enable false             // Desativa instrutor de jogo");
            sb.AppendLine("r_drawtracers_firstperson true          // Tracantes proprios para controle de spray");
            sb.AppendLine("cl_radar_always_centered false          // Radar mostra mais area do mapa");
            sb.AppendLine("cl_radar_scale 0.4                      // Zoom ideal para ver todo o mapa");
            sb.AppendLine("");
            sb.AppendLine("host_writeconfig");
            sb.AppendLine("echo \"==========================================================\"");
            sb.AppendLine("echo \">> PC BOOSTER PRO v2.0 - CS2 AUTOEXEC CARREGADA! <<\"");
            sb.AppendLine("echo \"==========================================================\"");
            return sb.ToString();
        }

        public static bool SaveCs2Autoexec(string content, out string savedPath, out string backupPath)
        {
            string cfgDir = FindCs2CfgDirectory();
            savedPath = Path.Combine(cfgDir, "autoexec.cfg");
            backupPath = "";
            try
            {
                if (!Directory.Exists(cfgDir)) Directory.CreateDirectory(cfgDir);
                if (File.Exists(savedPath))
                {
                    backupPath = Path.Combine(cfgDir, "autoexec.backup_" + DateTime.Now.ToString("yyyyMMdd_HHmmss") + ".cfg");
                    File.Copy(savedPath, backupPath, true);
                }
                File.WriteAllText(savedPath, content, new UTF8Encoding(false));
                return true;
            }
            catch { return false; }
        }

        // ================= DEEP CLEANER: TEMP, CACHES & LEFTOVERS =================
        private static void MeasureDirectory(string path, ref long totalBytes, ref int totalFiles, int maxDepth)
        {
            if (maxDepth <= 0 || string.IsNullOrEmpty(path) || !Directory.Exists(path)) return;
            try
            {
                foreach (string f in Directory.GetFiles(path))
                {
                    try
                    {
                        FileInfo fi = new FileInfo(f);
                        totalBytes += fi.Length;
                        totalFiles++;
                    }
                    catch { }
                }
                foreach (string d in Directory.GetDirectories(path))
                {
                    MeasureDirectory(d, ref totalBytes, ref totalFiles, maxDepth - 1);
                }
            }
            catch { }
        }

        public static List<CleanTargetItem> ScanTempAndCacheTargets()
        {
            List<CleanTargetItem> targets = new List<CleanTargetItem>();
            string local = Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData);
            string roaming = Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData);
            string winDir = Environment.GetFolderPath(Environment.SpecialFolder.Windows);
            string progData = Environment.GetFolderPath(Environment.SpecialFolder.CommonApplicationData);

            // --- TEMPORARY FILES ---
            AddMeasuredTarget(targets, "temp_user", "Temp", "Arquivos Temporários do Usuário (%TEMP%)",
                "Arquivos temporários de instaladores e apps.", new string[] { Path.GetTempPath() }, false, true);

            AddMeasuredTarget(targets, "temp_win", "Temp", "Temporários do Windows (Windows\\Temp)",
                "Arquivos temporários do sistema operacional.", new string[] { Path.Combine(winDir, "Temp") }, true, true);

            AddMeasuredTarget(targets, "temp_dumps", "Temp", "Crash Dumps & Relatórios de Erro (WER)",
                "Arquivos de despejo de travamentos antigos.", new string[] {
                    Path.Combine(local, "CrashDumps"),
                    Path.Combine(local, @"Microsoft\Windows\WER"),
                    Path.Combine(progData, @"Microsoft\Windows\WER\ReportQueue"),
                    Path.Combine(progData, @"Microsoft\Windows\WER\ReportArchive")
                }, false, true);

            AddMeasuredTarget(targets, "temp_winupdate", "Temp", "Cache de Downloads do Windows Update",
                "Pacotes antigos já instalados em SoftwareDistribution.", new string[] { Path.Combine(winDir, @"SoftwareDistribution\Download") }, true, false);

            AddMeasuredTarget(targets, "temp_prefetch", "Temp", "Prefetch Antigo do Windows",
                "Registros antigos de carregamento de aplicativos.", new string[] { Path.Combine(winDir, "Prefetch") }, true, false);

            // Recycle Bin (special)
            CleanTargetItem recycle = new CleanTargetItem
            {
                Id = "temp_recycle",
                Category = "Temp",
                Name = "Lixeira do Windows",
                Description = "Esvazia arquivos excluídos que ainda ocupam espaço nos discos.",
                IsSpecialAction = true,
                Selected = false
            };
            targets.Add(recycle);

            // --- CACHES ---
            AddMeasuredTarget(targets, "cache_gpu_amd", "Cache", "Cache de Shaders DirectX, AMD & NVIDIA (DxCache/GLCache/NV_Cache)",
                "Remove shaders corrompidos ou antigos de placas AMD, NVIDIA e Intel que causam stutters.", new string[] {
                    Path.Combine(local, "D3DSCache"),
                    Path.Combine(local, @"AMD\DxCache"),
                    Path.Combine(local, @"AMD\GLCache"),
                    Path.Combine(local, @"AMD\VkCache"),
                    Path.Combine(local, @"NVIDIA\DXCache"),
                    Path.Combine(local, @"NVIDIA\GLCache"),
                    Path.Combine(local, @"NVIDIA Corporation\NV_Cache"),
                    Path.Combine(progData, @"NVIDIA Corporation\NV_Cache")
                }, false, true);

            AddMeasuredTarget(targets, "cache_browsers", "Cache", "Cache de Navegadores (Chrome, Edge, Brave, Opera, Firefox)",
                "Limpa apenas cache de mídia/scripts. Senhas, favoritos e login ficam intactos!", new string[] {
                    Path.Combine(local, @"Google\Chrome\User Data\Default\Cache\Cache_Data"),
                    Path.Combine(local, @"Google\Chrome\User Data\Default\Code Cache"),
                    Path.Combine(local, @"Google\Chrome\User Data\Default\GPUCache"),
                    Path.Combine(local, @"Microsoft\Edge\User Data\Default\Cache\Cache_Data"),
                    Path.Combine(local, @"Microsoft\Edge\User Data\Default\Code Cache"),
                    Path.Combine(local, @"Microsoft\Edge\User Data\Default\GPUCache"),
                    Path.Combine(local, @"BraveSoftware\Brave-Browser\User Data\Default\Cache\Cache_Data"),
                    Path.Combine(local, @"BraveSoftware\Brave-Browser\User Data\Default\Code Cache"),
                    Path.Combine(roaming, @"Opera Software\Opera GX Stable\Cache\Cache_Data"),
                    Path.Combine(roaming, @"Opera Software\Opera Stable\Cache\Cache_Data")
                }, false, true);

            AddMeasuredTarget(targets, "cache_discord", "Cache", "Cache do Discord",
                "Imagens, GIFs e arquivos em cache do Discord (não desloga sua conta).", new string[] {
                    Path.Combine(roaming, @"discord\Cache\Cache_Data"),
                    Path.Combine(roaming, @"discord\Code Cache"),
                    Path.Combine(roaming, @"discord\GPUCache")
                }, false, true);

            AddMeasuredTarget(targets, "cache_launchers", "Cache", "Cache de Launchers (Steam, Epic Games, EA)",
                "Cache web da loja/overlay do Steam e Epic Games.", new string[] {
                    Path.Combine(local, @"Steam\htmlcache\Cache\Cache_Data"),
                    Path.Combine(local, @"Steam\htmlcache\Code Cache"),
                    @"C:\Program Files (x86)\Steam\appcache\httpcache",
                    Path.Combine(local, @"EpicGamesLauncher\Saved\webcache"),
                    Path.Combine(local, @"EpicGamesLauncher\Saved\webcache_4430"),
                    Path.Combine(local, @"EpicGamesLauncher\Saved\webcache_4147")
                }, false, true);

            AddMeasuredTarget(targets, "cache_thumbs", "Cache", "Cache de Miniaturas do Windows Explorer",
                "Recria miniaturas corrompidas e libera espaço em LocalAppData.", new string[] {
                    Path.Combine(local, @"Microsoft\Windows\Explorer")
                }, false, false);

            CleanTargetItem dns = new CleanTargetItem
            {
                Id = "cache_dns",
                Category = "Cache",
                Name = "Cache de Resolução DNS (ipconfig /flushdns)",
                Description = "Renova rotas de rede e limpa entradas DNS obsoletas.",
                IsSpecialAction = true,
                Selected = true
            };
            targets.Add(dns);

            return targets;
        }

        private static void AddMeasuredTarget(List<CleanTargetItem> list, string id, string cat, string name, string desc, string[] dirs, bool reqAdmin, bool defSelected)
        {
            CleanTargetItem item = new CleanTargetItem
            {
                Id = id,
                Category = cat,
                Name = name,
                Description = desc,
                RequiresAdmin = reqAdmin,
                Selected = defSelected
            };
            long bytes = 0;
            int files = 0;
            foreach (string d in dirs)
            {
                if (Directory.Exists(d))
                {
                    item.Paths.Add(d);
                    if (id == "cache_thumbs")
                    {
                        try
                        {
                            foreach (string f in Directory.GetFiles(d, "thumbcache_*.db"))
                            {
                                bytes += new FileInfo(f).Length;
                                files++;
                            }
                        }
                        catch { }
                    }
                    else
                    {
                        MeasureDirectory(d, ref bytes, ref files, 6);
                    }
                }
            }
            item.SizeBytes = bytes;
            item.FileCount = files;
            list.Add(item);
        }

        // ================= DEEP LEFTOVER SCANNER (RESÍDUOS DE APPS DESINSTALADOS) =================
        public static List<CleanTargetItem> ScanUninstalledAppLeftovers()
        {
            List<CleanTargetItem> leftovers = new List<CleanTargetItem>();

            // 1. Collect all currently installed app names & publishers & running processes
            HashSet<string> installedTokens = new HashSet<string>(StringComparer.OrdinalIgnoreCase);

            // Strict whitelist of critical OS, hardware, runtime, and common active ecosystems
            string[] systemWhitelist = new string[] {
                "Microsoft", "Windows", "WindowsApps", "Packages", "Temp", "Programs", "ConnectedDevicesPlatform",
                "Comms", "D3DSCache", "Publishers", "PeerDistRepub", "ElevatedDiagnostics", "CrashDumps",
                "AMD", "ATI", "NVIDIA", "NVIDIA Corporation", "Intel", "Realtek", "Radeon", "Vulkan",
                "Google", "Mozilla", "BraveSoftware", "Opera Software", "Vivaldi",
                "Steam", "Valve", "EpicGamesLauncher", "Epic", "EA Desktop", "Electronic Arts", "Origin", "Ubisoft", "Battle.net", "Riot Games",
                "Discord", "Spotify", "WhatsApp", "Telegram Desktop", "OBS", "obs-studio", "GameBoosterPro",
                "Antigravity", "Cursor", "Code", "Visual Studio", "JetBrains", "GitHub", "npm", "pip", "Python", "Node", "NuGet",
                "dotnet", "Package Cache", "Assembly", "Common Files", "Reference Assemblies", "WindowsPowerShell",
                "WinRAR", "7-Zip", "Adobe", "Java", "Oracle", "Sun", "Logitech", "LGHUB", "Razer", "Corsair", "MSI", "ASUS", "Gigabyte", "ASRock",
                "OpenAL", "DirectX", "Khronos", "CEF", "SquirrelTemp", "CrashRpt", "IconCache", "FontCache", "Identities", "Low", "VirtualStore",
                "Application Data", "History", "Start Menu", "Templates", "SendTo", "Recent", "Links", "Favorites", "NetHood", "PrintHood",
                "Regid.1991-06.com.microsoft", "USOPrivate", "USOShared", "ssh", "gnupg", "gemini", "agents", "cache", "local", "config"
            };
            foreach (string w in systemWhitelist) installedTokens.Add(w);

            // Read Uninstall Registry entries (also detect broken uninstall keys!)
            string[] uninstallKeys = new string[] {
                @"SOFTWARE\Microsoft\Windows\CurrentVersion\Uninstall",
                @"SOFTWARE\WOW6432Node\Microsoft\Windows\CurrentVersion\Uninstall"
            };

            ScanUninstallRegistry(Registry.LocalMachine, uninstallKeys[0], installedTokens, leftovers, true);
            ScanUninstallRegistry(Registry.LocalMachine, uninstallKeys[1], installedTokens, leftovers, true);
            ScanUninstallRegistry(Registry.CurrentUser, uninstallKeys[0], installedTokens, leftovers, false);

            // Add Program Files folder names to installedTokens
            string[] pfDirs = new string[] {
                Environment.GetFolderPath(Environment.SpecialFolder.ProgramFiles),
                Environment.GetFolderPath(Environment.SpecialFolder.ProgramFilesX86)
            };
            foreach (string pf in pfDirs)
            {
                try
                {
                    if (!Directory.Exists(pf)) continue;
                    foreach (string d in Directory.GetDirectories(pf))
                    {
                        string dn = Path.GetFileName(d);
                        AddNameTokens(installedTokens, dn);
                    }
                }
                catch { }
            }

            // Add running process names
            try
            {
                foreach (Process p in Process.GetProcesses())
                {
                    try { AddNameTokens(installedTokens, p.ProcessName); } catch { }
                }
            }
            catch { }

            // 2. Scan AppData\Local, AppData\Roaming and ProgramData for orphan folders
            string[] scanRoots = new string[] {
                Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),
                Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData),
                Environment.GetFolderPath(Environment.SpecialFolder.CommonApplicationData)
            };

            DateTime recentCutoff = DateTime.Now.AddDays(-7); // Don't flag folders actively modified in the last 7 days

            foreach (string root in scanRoots)
            {
                if (!Directory.Exists(root)) continue;
                bool isProgData = root.IndexOf("ProgramData", StringComparison.OrdinalIgnoreCase) >= 0;
                try
                {
                    foreach (string dir in Directory.GetDirectories(root))
                    {
                        try
                        {
                            DirectoryInfo di = new DirectoryInfo(dir);
                            string name = di.Name;
                            if (name.StartsWith(".") || name.StartsWith("{") || name.StartsWith("Microsoft") || name.StartsWith("Windows")) continue;
                            if ((di.Attributes & FileAttributes.Hidden) != 0 || (di.Attributes & FileAttributes.System) != 0) continue;

                            // Check if matches any installed app or whitelist
                            if (IsTokenKnown(installedTokens, name)) continue;

                            // Check if modified very recently (active portable app)
                            if (di.LastWriteTime > recentCutoff) continue;

                            // Measure folder
                            long sz = 0;
                            int fc = 0;
                            MeasureDirectory(dir, ref sz, ref fc, 5);

                            // Flag as likely leftover (either empty orphan folder or unassociated old folder)
                            string reason = (fc == 0) ? "Pasta vazia órfã" : "Resíduo de app não instalado";
                            CleanTargetItem item = new CleanTargetItem
                            {
                                Id = "leftover_dir_" + dir.GetHashCode(),
                                Category = "Leftover",
                                Name = name + " (" + (isProgData ? "ProgramData" : (root.IndexOf("Roaming", StringComparison.OrdinalIgnoreCase) >= 0 ? "AppData\\Roaming" : "AppData\\Local")) + ")",
                                Description = reason + " • " + dir + " • Último uso: " + di.LastWriteTime.ToString("dd/MM/yyyy"),
                                SizeBytes = sz,
                                FileCount = fc,
                                Selected = false, // Require explicit user confirmation for safety!
                                RequiresAdmin = isProgData
                            };
                            item.Paths.Add(dir);
                            leftovers.Add(item);
                        }
                        catch { }
                    }
                }
                catch { }
            }

            // 3. Scan broken shortcuts (.lnk) on Desktop & Start Menu
            string[] lnkDirs = new string[] {
                Environment.GetFolderPath(Environment.SpecialFolder.DesktopDirectory),
                Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData), @"Microsoft\Windows\Start Menu\Programs")
            };
            foreach (string ld in lnkDirs)
            {
                ScanBrokenShortcuts(ld, leftovers, 3);
            }

            // Sort leftovers by size descending
            leftovers.Sort(delegate(CleanTargetItem a, CleanTargetItem b) {
                return b.SizeBytes.CompareTo(a.SizeBytes);
            });

            return leftovers;
        }

        private static void ScanUninstallRegistry(RegistryKey root, string subPath, HashSet<string> tokens, List<CleanTargetItem> leftovers, bool isHklm)
        {
            try
            {
                using (RegistryKey rk = root.OpenSubKey(subPath, false))
                {
                    if (rk == null) return;
                    foreach (string skName in rk.GetSubKeyNames())
                    {
                        try
                        {
                            using (RegistryKey sub = rk.OpenSubKey(skName, false))
                            {
                                if (sub == null) continue;
                                string dispName = Convert.ToString(sub.GetValue("DisplayName"));
                                string pub = Convert.ToString(sub.GetValue("Publisher"));
                                string loc = Convert.ToString(sub.GetValue("InstallLocation"));
                                string uninst = Convert.ToString(sub.GetValue("UninstallString"));

                                if (!string.IsNullOrEmpty(dispName)) AddNameTokens(tokens, dispName);
                                if (!string.IsNullOrEmpty(pub)) AddNameTokens(tokens, pub);
                                if (!string.IsNullOrEmpty(loc))
                                {
                                    string trimmed = loc.Trim('"', ' ', '\\');
                                    if (!string.IsNullOrEmpty(trimmed))
                                    {
                                        AddNameTokens(tokens, Path.GetFileName(trimmed));
                                        // Check if InstallLocation no longer exists (orphan uninstall entry!)
                                        if (!string.IsNullOrEmpty(dispName) && trimmed.Length > 4 && trimmed.Contains(@":\") && !Directory.Exists(trimmed))
                                        {
                                            // Double-check UninstallString exe also doesn't exist
                                            bool uninstMissing = true;
                                            if (!string.IsNullOrEmpty(uninst))
                                            {
                                                string exeCheck = ExtractExePath(uninst);
                                                if (!string.IsNullOrEmpty(exeCheck) && File.Exists(exeCheck)) uninstMissing = false;
                                                if (uninst.IndexOf("msiexec", StringComparison.OrdinalIgnoreCase) >= 0) uninstMissing = false;
                                            }
                                            if (uninstMissing)
                                            {
                                                leftovers.Add(new CleanTargetItem
                                                {
                                                    Id = "leftover_reg_" + skName,
                                                    Category = "Leftover",
                                                    Name = "[Registro Órfão] " + dispName,
                                                    Description = "Entrada de desinstalação cujo diretório não existe mais: " + trimmed,
                                                    IsSpecialAction = true,
                                                    RegistrySubKey = subPath + "\\" + skName,
                                                    IsHklm = isHklm,
                                                    RequiresAdmin = isHklm,
                                                    Selected = true
                                                });
                                            }
                                        }
                                    }
                                }
                            }
                        }
                        catch { }
                    }
                }
            }
            catch { }
        }

        private static string ExtractExePath(string cmd)
        {
            if (string.IsNullOrEmpty(cmd)) return "";
            cmd = cmd.Trim();
            if (cmd.StartsWith("\""))
            {
                int end = cmd.IndexOf('"', 1);
                if (end > 1) return cmd.Substring(1, end - 1);
            }
            int exeIdx = cmd.IndexOf(".exe", StringComparison.OrdinalIgnoreCase);
            if (exeIdx > 0) return cmd.Substring(0, exeIdx + 4).Trim('"');
            return "";
        }

        private static void ScanBrokenShortcuts(string dir, List<CleanTargetItem> leftovers, int depth)
        {
            if (depth <= 0 || !Directory.Exists(dir)) return;
            try
            {
                foreach (string f in Directory.GetFiles(dir, "*.lnk"))
                {
                    try
                    {
                        // Resolve target via WScript.Shell COM late binding (no extra DLL needed)
                        Type shellType = Type.GetTypeFromProgID("WScript.Shell");
                        if (shellType == null) return;
                        object shell = Activator.CreateInstance(shellType);
                        object shortcut = shellType.InvokeMember("CreateShortcut", System.Reflection.BindingFlags.InvokeMethod, null, shell, new object[] { f });
                        string target = Convert.ToString(shortcut.GetType().InvokeMember("TargetPath", System.Reflection.BindingFlags.GetProperty, null, shortcut, null));
                        if (!string.IsNullOrEmpty(target) && target.Contains(@":\") && !File.Exists(target) && !Directory.Exists(target))
                        {
                            // Avoid flagging Windows Installer advertised shortcuts
                            if (target.IndexOf("Installer", StringComparison.OrdinalIgnoreCase) >= 0) continue;
                            CleanTargetItem item = new CleanTargetItem
                            {
                                Id = "leftover_lnk_" + f.GetHashCode(),
                                Category = "Leftover",
                                Name = "[Atalho Quebrado] " + Path.GetFileName(f),
                                Description = "Aponta para arquivo removido: " + target,
                                SizeBytes = new FileInfo(f).Length,
                                FileCount = 1,
                                IsSpecialAction = true,
                                Selected = true
                            };
                            item.Paths.Add(f);
                            leftovers.Add(item);
                        }
                    }
                    catch { }
                }
                foreach (string sub in Directory.GetDirectories(dir))
                {
                    ScanBrokenShortcuts(sub, leftovers, depth - 1);
                }
            }
            catch { }
        }

        private static void AddNameTokens(HashSet<string> tokens, string raw)
        {
            if (string.IsNullOrEmpty(raw)) return;
            tokens.Add(raw.Trim());
            string[] parts = raw.Split(new char[] { ' ', '-', '_', '.', '(', ')', '/', '\\' }, StringSplitOptions.RemoveEmptyEntries);
            foreach (string p in parts)
            {
                if (p.Length >= 3) tokens.Add(p);
            }
        }

        private static bool IsTokenKnown(HashSet<string> tokens, string folderName)
        {
            if (tokens.Contains(folderName)) return true;
            string clean = folderName.Replace(" ", "").Replace("-", "").Replace("_", "");
            foreach (string t in tokens)
            {
                if (t.Length < 4) continue;
                if (folderName.IndexOf(t, StringComparison.OrdinalIgnoreCase) >= 0) return true;
                if (t.IndexOf(folderName, StringComparison.OrdinalIgnoreCase) >= 0 && folderName.Length >= 4) return true;
                if (clean.Length >= 4 && t.Replace(" ", "").Equals(clean, StringComparison.OrdinalIgnoreCase)) return true;
            }
            return false;
        }

        public static long ExecuteCleanItems(List<CleanTargetItem> items, out int deletedFiles, out int deletedItems)
        {
            long freedBytes = 0;
            deletedFiles = 0;
            deletedItems = 0;

            foreach (CleanTargetItem item in items)
            {
                if (!item.Selected) continue;

                try
                {
                    if (item.Id == "temp_recycle")
                    {
                        SHEmptyRecycleBin(IntPtr.Zero, null, SHERB_NOCONFIRMATION | SHERB_NOPROGRESSUI | SHERB_NOSOUND);
                        deletedItems++;
                        continue;
                    }

                    if (item.Id == "cache_dns")
                    {
                        RunCommandSilent("ipconfig", "/flushdns", 2000);
                        deletedItems++;
                        continue;
                    }

                    if (!string.IsNullOrEmpty(item.RegistrySubKey))
                    {
                        try
                        {
                            RegistryKey root = item.IsHklm ? Registry.LocalMachine : Registry.CurrentUser;
                            int lastSlash = item.RegistrySubKey.LastIndexOf('\\');
                            if (lastSlash > 0)
                            {
                                string parent = item.RegistrySubKey.Substring(0, lastSlash);
                                string child = item.RegistrySubKey.Substring(lastSlash + 1);
                                using (RegistryKey pk = root.OpenSubKey(parent, true))
                                {
                                    if (pk != null)
                                    {
                                        pk.DeleteSubKeyTree(child, false);
                                        deletedItems++;
                                    }
                                }
                            }
                        }
                        catch { }
                        continue;
                    }

                    if (item.Id.StartsWith("leftover_lnk_"))
                    {
                        foreach (string p in item.Paths)
                        {
                            try
                            {
                                if (File.Exists(p))
                                {
                                    freedBytes += new FileInfo(p).Length;
                                    File.Delete(p);
                                    deletedFiles++;
                                    deletedItems++;
                                }
                            }
                            catch { }
                        }
                        continue;
                    }

                    if (item.Id.StartsWith("leftover_dir_"))
                    {
                        foreach (string p in item.Paths)
                        {
                            if (Directory.Exists(p))
                            {
                                long fBytes = 0; int fCount = 0;
                                DeleteDirectoryContents(p, ref fBytes, ref fCount, true);
                                freedBytes += fBytes;
                                deletedFiles += fCount;
                                try { Directory.Delete(p, true); deletedItems++; } catch { }
                            }
                        }
                        continue;
                    }

                    // Normal Temp / Cache directory cleanup (keep root folder, delete contents)
                    foreach (string p in item.Paths)
                    {
                        if (!Directory.Exists(p)) continue;
                        if (item.Id == "cache_thumbs")
                        {
                            foreach (string f in Directory.GetFiles(p, "thumbcache_*.db"))
                            {
                                try
                                {
                                    long sz = new FileInfo(f).Length;
                                    File.Delete(f);
                                    freedBytes += sz;
                                    deletedFiles++;
                                }
                                catch { }
                            }
                        }
                        else
                        {
                            long fBytes = 0; int fCount = 0;
                            DeleteDirectoryContents(p, ref fBytes, ref fCount, false);
                            freedBytes += fBytes;
                            deletedFiles += fCount;
                        }
                    }
                    deletedItems++;
                }
                catch { }
            }

            return freedBytes;
        }

        private static void DeleteDirectoryContents(string dir, ref long freedBytes, ref int deletedFiles, bool deleteSubDirs)
        {
            try
            {
                foreach (string f in Directory.GetFiles(dir))
                {
                    try
                    {
                        FileInfo fi = new FileInfo(f);
                        long sz = fi.Length;
                        fi.Attributes = FileAttributes.Normal;
                        fi.Delete();
                        freedBytes += sz;
                        deletedFiles++;
                    }
                    catch { }
                }
                foreach (string sub in Directory.GetDirectories(dir))
                {
                    DeleteDirectoryContents(sub, ref freedBytes, ref deletedFiles, true);
                    if (deleteSubDirs)
                    {
                        try { Directory.Delete(sub, false); } catch { }
                    }
                }
            }
            catch { }
        }

        // ================= STARTUP MANAGER =================
        public static List<StartupEntryItem> GetStartupEntries()
        {
            List<StartupEntryItem> list = new List<StartupEntryItem>();
            ReadStartupReg(Registry.CurrentUser, @"Software\Microsoft\Windows\CurrentVersion\Run", "Usuário (HKCU)", true, list);
            ReadStartupReg(Registry.LocalMachine, @"Software\Microsoft\Windows\CurrentVersion\Run", "Sistema (HKLM)", IsAdministrator(), list);
            try
            {
                string startupFolder = Environment.GetFolderPath(Environment.SpecialFolder.Startup);
                if (Directory.Exists(startupFolder))
                {
                    foreach (string f in Directory.GetFiles(startupFolder))
                    {
                        if (Path.GetFileName(f).Equals("desktop.ini", StringComparison.OrdinalIgnoreCase)) continue;
                        list.Add(new StartupEntryItem
                        {
                            Name = Path.GetFileNameWithoutExtension(f),
                            Command = f,
                            Source = "Pasta Inicializar",
                            CanDelete = true
                        });
                    }
                }
            }
            catch { }
            return list;
        }

        private static void ReadStartupReg(RegistryKey root, string path, string label, bool canDel, List<StartupEntryItem> list)
        {
            try
            {
                using (RegistryKey rk = root.OpenSubKey(path, false))
                {
                    if (rk == null) return;
                    foreach (string name in rk.GetValueNames())
                    {
                        list.Add(new StartupEntryItem
                        {
                            Name = name,
                            Command = Convert.ToString(rk.GetValue(name)),
                            Source = label,
                            CanDelete = canDel
                        });
                    }
                }
            }
            catch { }
        }

        public static bool RemoveStartupEntry(StartupEntryItem entry)
        {
            try
            {
                if (entry.Source == "Pasta Inicializar")
                {
                    if (File.Exists(entry.Command)) { File.Delete(entry.Command); return true; }
                    return false;
                }
                RegistryKey root = entry.Source.Contains("HKLM") ? Registry.LocalMachine : Registry.CurrentUser;
                using (RegistryKey rk = root.OpenSubKey(@"Software\Microsoft\Windows\CurrentVersion\Run", true))
                {
                    if (rk != null)
                    {
                        rk.DeleteValue(entry.Name, false);
                        return true;
                    }
                }
            }
            catch { }
            return false;
        }
    }
}
