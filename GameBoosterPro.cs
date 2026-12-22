using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Runtime.InteropServices;
using System.Threading;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Controls.Primitives;
using System.Windows.Input;
using System.Windows.Markup;
using System.Windows.Media;
using System.Windows.Media.Animation;
using System.Windows.Media.Effects;
using System.Windows.Shapes;
using System.Windows.Threading;

namespace GameBoosterPro
{
    public static class SwissPalette
    {
        // Neon.com Dark-first Minimalism + Swiss Architectural Grid
        // Primary: #000F0C | Secondary: #00E599
        public static readonly Color PrimaryBg = Color.FromRgb(0, 15, 12);         // #000F0C
        public static readonly Color Surface = Color.FromRgb(5, 22, 18);           // #051612
        public static readonly Color SurfaceAlt = Color.FromRgb(10, 31, 26);       // #0A1F1A
        public static readonly Color SurfaceHover = Color.FromRgb(15, 43, 36);     // #0F2B24

        public static readonly Color Accent = Color.FromRgb(0, 229, 153);          // #00E599 (Neon Mint)
        public static readonly Color AccentHover = Color.FromRgb(51, 236, 176);    // #33ECB0
        public static readonly Color AccentDim = Color.FromRgb(0, 179, 119);       // #00B377

        public static readonly Color BorderHairline = Color.FromRgb(19, 44, 38);   // #132C26
        public static readonly Color BorderStrong = Color.FromRgb(29, 66, 57);     // #1D4239

        public static readonly Color TextPrimary = Color.FromRgb(238, 246, 243);   // #EEF6F3
        public static readonly Color TextSecondary = Color.FromRgb(143, 168, 160); // #8FA8A0
        public static readonly Color TextMuted = Color.FromRgb(95, 126, 117);      // #5F7E75

        public static SolidColorBrush BrushPrimaryBg { get { return new SolidColorBrush(PrimaryBg); } }
        public static SolidColorBrush BrushSurface { get { return new SolidColorBrush(Surface); } }
        public static SolidColorBrush BrushSurfaceAlt { get { return new SolidColorBrush(SurfaceAlt); } }
        public static SolidColorBrush BrushSurfaceHover { get { return new SolidColorBrush(SurfaceHover); } }

        public static SolidColorBrush BrushAccent { get { return new SolidColorBrush(Accent); } }
        public static SolidColorBrush BrushAccentHover { get { return new SolidColorBrush(AccentHover); } }
        public static SolidColorBrush BrushAccentDim { get { return new SolidColorBrush(AccentDim); } }
        public static SolidColorBrush BrushAccentTint { get { return new SolidColorBrush(Color.FromArgb(26, 0, 229, 153)); } }
        public static SolidColorBrush BrushAccentBorder { get { return new SolidColorBrush(Color.FromArgb(95, 0, 229, 153)); } }

        public static SolidColorBrush BrushBorderHairline { get { return new SolidColorBrush(BorderHairline); } }
        public static SolidColorBrush BrushBorderStrong { get { return new SolidColorBrush(BorderStrong); } }

        public static SolidColorBrush BrushTextPrimary { get { return new SolidColorBrush(TextPrimary); } }
        public static SolidColorBrush BrushTextSecondary { get { return new SolidColorBrush(TextSecondary); } }
        public static SolidColorBrush BrushTextMuted { get { return new SolidColorBrush(TextMuted); } }

        public static readonly FontFamily FontDisplay = new FontFamily("Segoe UI");
        public static readonly FontFamily FontMono = new FontFamily("Consolas");

        // Neon.com Architectural Coordinate Grid Brush
        public static Brush CreateGridBrush(double cellSize, byte lineAlpha, bool withCrosshair)
        {
            DrawingGroup group = new DrawingGroup();

            GeometryGroup lines = new GeometryGroup();
            lines.Children.Add(new LineGeometry(new Point(0, 0), new Point(cellSize, 0)));
            lines.Children.Add(new LineGeometry(new Point(0, 0), new Point(0, cellSize)));

            Pen gridPen = new Pen(new SolidColorBrush(Color.FromArgb(lineAlpha, 0, 229, 153)), 0.7);
            group.Children.Add(new GeometryDrawing(null, gridPen, lines));

            if (withCrosshair)
            {
                RectangleGeometry dot = new RectangleGeometry(new Rect(0, 0, 2, 2));
                group.Children.Add(new GeometryDrawing(new SolidColorBrush(Color.FromArgb((byte)Math.Min(255, lineAlpha * 2), 0, 229, 153)), null, dot));
            }

            DrawingBrush brush = new DrawingBrush(group)
            {
                TileMode = TileMode.Tile,
                Viewport = new Rect(0, 0, cellSize, cellSize),
                ViewportUnits = BrushMappingMode.Absolute
            };
            return brush;
        }
    }

    [StructLayout(LayoutKind.Sequential, CharSet = CharSet.Auto)]
    public class MEMORYSTATUSEX
    {
        public uint dwLength;
        public uint dwMemoryLoad;
        public ulong ullTotalPhys;
        public ulong ullAvailPhys;
        public ulong ullTotalPageFile;
        public ulong ullAvailPageFile;
        public ulong ullTotalVirtual;
        public ulong ullAvailVirtual;
        public ulong ullAvailExtendedVirtual;

        public MEMORYSTATUSEX()
        {
            this.dwLength = (uint)Marshal.SizeOf(typeof(MEMORYSTATUSEX));
        }
    }

    public partial class MainWindow : Window
    {
        [DllImport("kernel32.dll", CharSet = CharSet.Auto, SetLastError = true)]
        public static extern bool GlobalMemoryStatusEx([In, Out] MEMORYSTATUSEX lpBuffer);

        [DllImport("kernel32.dll", SetLastError = true)]
        public static extern bool GetSystemTimes(out long idleTime, out long kernelTime, out long userTime);

        [DllImport("user32.dll", SetLastError = true)]
        private static extern bool RegisterHotKey(IntPtr hWnd, int id, uint fsModifiers, uint vk);

        [DllImport("user32.dll", SetLastError = true)]
        private static extern bool UnregisterHotKey(IntPtr hWnd, int id);

        private const int WM_HOTKEY = 0x0312;
        private const uint MOD_CONTROL = 0x0002;
        private const uint MOD_SHIFT = 0x0004;
        private const uint VK_H = 0x48;
        private const uint VK_B = 0x42;
        private const int HOTKEY_HUD = 9001;
        private const int HOTKEY_BOOST = 9002;
        private IntPtr mainHwnd = IntPtr.Zero;

        // Core state
        private HardwareProfile hwProfile;
        private AppSettings appSettings;
        private long prevIdle = 0;
        private long prevKernel = 0;
        private long prevUser = 0;

        // Window Chrome / Root elements
        private Border rootBorder;
        private Border sideBorder;

        // Navigation elements
        private List<Border> navBorders = new List<Border>();
        private List<Grid> viewPanels = new List<Grid>();
        private int currentViewIndex = 0;

        // Clean cache data
        private List<CleanTargetItem> scannedTempCache = new List<CleanTargetItem>();
        private List<CleanTargetItem> scannedLeftovers = new List<CleanTargetItem>();

        // View 0 (Dashboard) Elements
        private System.Windows.Shapes.Path arcProgress;
        private TextBlock txtScorePercent;
        private TextBlock txtScoreStatus;

        private TextBlock txtCpuVal;
        private TextBlock txtRamVal;
        private TextBlock txtDiskVal;
        private TextBlock txtTempVal;

        private TextBlock txtCpuSub;
        private TextBlock txtRamSub;
        private TextBlock txtDiskSub;
        private TextBlock txtGpuSub;

        private TextBlock txtCpuDetail;
        private TextBlock txtRamDetail;
        private TextBlock txtDiskDetail;
        private TextBlock txtGpuDetail;

        private LiveTelemetrySample liveTelemetry = new LiveTelemetrySample();
        private bool isSamplingLiveTelemetry = false;
        private List<double> gpuHistory = new List<double>();

        private Canvas canvasCpuMini;
        private System.Windows.Shapes.Path pathCpuMiniLine;
        private System.Windows.Shapes.Path pathCpuMiniArea;

        private ProgressBar pbRamDash;
        private ProgressBar pbDiskDash;

        private Canvas canvasGpuMini;
        private System.Windows.Shapes.Path pathGpuMiniLine;
        private System.Windows.Shapes.Path pathGpuMiniArea;

        private TextBlock tbBannerTitle;
        private TextBlock tbBannerSub;
        private Border bannerOpt;

        private Canvas canvasHistory;
        private System.Windows.Shapes.Path pathHistoryCpuLine;
        private System.Windows.Shapes.Path pathHistoryCpuArea;
        private System.Windows.Shapes.Path pathHistoryRamLine;
        private System.Windows.Shapes.Path pathHistoryRamArea;
        private TextBlock txtTimePill;
        private int timeRangeMode = 0;

        private StackPanel panelProcessesDash;
        private TextBlock txtCleanSize;
        private Button btnCleanFiles;

        private TextBlock txtTipMsg;
        private int tipIndex = 0;
        private string[] tipsList = new string[] {
            "Verifique na aba Hardware se o seu monitor está operando na taxa máxima de atualização (Hz).",
            "Fechar navegadores e launchers em segundo plano melhora diretamente o 1% Low FPS em jogos competitivos.",
            "Na aba CS2 Pro, gere seu autoexec.cfg e copie as Launch Options calculadas para os núcleos da sua CPU.",
            "Em GPUs AMD e NVIDIA, desativar MPO e limpar caches de shaders antigos elimina travamentos sutis.",
            "Use a Limpeza Profunda regularmente para remover arquivos temporários, caches e restos de apps removidos."
        };

        private TextBlock txtFooterTime;
        private TextBlock txtTopStatus;
        private Rectangle dotTopStatus;

        // Dynamic Island Toast System
        private Border toastBorder;
        private TranslateTransform toastTranslate;
        private TextBlock txtToastTitle;
        private TextBlock txtToastMsg;
        private DispatcherTimer toastTimer;

        // System Tray, Auto-Boost, Mini HUD & Thermal Alert state
        private System.Windows.Forms.NotifyIcon trayIcon;
        private HudOverlayWindow hudWindow;
        private Button btnToggleHud;
        private bool forceExit = false;
        private bool trayTipShown = false;
        private string activeAutoBoostGame = null;
        private bool manualWatchdogActive = false;
        private HashSet<int> appliedCustomAffinityPids = new HashSet<int>();
        private List<StutterCulpritItem> lastWatchdogResults = new List<StutterCulpritItem>();
        private DateTime lastThermalAlertUtc = DateTime.MinValue;
        private static readonly string[] WatchedGameProcesses = new string[] {
            "cs2", "VALORANT-Win64-Shipping", "FortniteClient-Win64-Shipping",
            "r5apex", "cod", "League of Legends", "Overwatch", "dota2",
            "RocketLeague", "RainbowSix", "TslGame"
        };

        // Hardware Monitor Timer
        private DispatcherTimer timer;
        private List<double> cpuHistory = new List<double>();
        private List<double> ramHistory = new List<double>();
        private Random rnd = new Random();

        public MainWindow()
        {
            for (int i = 0; i < 15; i++)
            {
                cpuHistory.Add(14 + rnd.Next(-3, 6));
                ramHistory.Add(34 + rnd.Next(-2, 4));
                gpuHistory.Add(8 + rnd.Next(-2, 5));
            }

            appSettings = AppSettings.Load();
            hwProfile = new HardwareProfile();

            ApplySwissThemeStyles();
            InitializeComponent();
            InitSystemTray();
            InitGlobalHotkeys();
            InitTimer();
            UpdateMetrics();

            ThreadPool.QueueUserWorkItem(delegate {
                HardwareProfile detected = SystemEngine.DetectHardware();
                Dispatcher.Invoke((Action)delegate {
                    hwProfile = detected;
                    if (hwProfile.MonitorMaxSupportedHz > hwProfile.MonitorRefreshHz)
                    {
                        tipsList[0] = string.Format("Seu monitor está em {0} Hz, mas suporta {1} Hz — acesse Hardware para ajustar no Windows!", hwProfile.MonitorRefreshHz, hwProfile.MonitorMaxSupportedHz);
                    }
                    else
                    {
                        tipsList[0] = string.Format("Monitor operando na taxa máxima de {0} Hz ({1}) — fluidez ideal!", hwProfile.MonitorRefreshHz, hwProfile.MonitorResolution);
                    }
                    tipsList[3] = hwProfile.IsNvidiaGpu
                        ? "GPU NVIDIA detectada: ative NVIDIA Reflex (Ativado + Boost) no CS2 e limpe NV_Cache periodicamente."
                        : (hwProfile.IsAmdGpu
                            ? "GPU AMD Radeon detectada: ative Radeon Anti-Lag no Adrenalin, desative MPO e limpe AMD DxCache."
                            : "Limpe o cache de shaders DirectX e mantenha o driver de vídeo atualizado para evitar stutters.");
                    if (txtTipMsg != null && tipIndex == 0) txtTipMsg.Text = tipsList[0];
                    UpdateDashboardHardwareLabels();
                    RefreshHardwareView();
                    SelectCs2Profile(selectedCs2Profile);
                });
            });

            ScanAllCleanTargets();
        }

        // ================= WINDOW DRAG & STATE MANAGEMENT =================
        private static bool IsInteractiveControl(DependencyObject source)
        {
            while (source != null)
            {
                if (source is ButtonBase || source is TextBoxBase || source is ComboBox || source is ScrollBar || source is Thumb || source is Slider)
                    return true;
                source = VisualTreeHelper.GetParent(source);
            }
            return false;
        }

        private void HandleWindowDrag(object sender, MouseButtonEventArgs e, bool allowDoubleClickMax)
        {
            if (e.ChangedButton != MouseButton.Left) return;
            if (IsInteractiveControl(e.OriginalSource as DependencyObject)) return;

            if (allowDoubleClickMax && e.ClickCount == 2)
            {
                ToggleMaximizeRestore();
                e.Handled = true;
                return;
            }

            if (e.ButtonState == MouseButtonState.Pressed)
            {
                try
                {
                    if (this.WindowState == WindowState.Maximized)
                    {
                        double pctX = this.ActualWidth > 0 ? e.GetPosition(this).X / this.ActualWidth : 0.5;
                        Point screenPos = this.PointToScreen(e.GetPosition(this));
                        this.WindowState = WindowState.Normal;
                        this.Left = screenPos.X - (this.Width * pctX);
                        this.Top = Math.Max(0, screenPos.Y - 18);
                    }
                    this.DragMove();
                }
                catch { }
            }
        }

        private void ToggleMaximizeRestore()
        {
            if (this.WindowState == WindowState.Maximized)
            {
                this.WindowState = WindowState.Normal;
            }
            else
            {
                this.MaxHeight = SystemParameters.WorkArea.Height + 12;
                this.MaxWidth = SystemParameters.WorkArea.Width + 12;
                this.WindowState = WindowState.Maximized;
            }
        }

        // ================= SYSTEM TRAY (BANDEJA DO SISTEMA) =================
        private void InitSystemTray()
        {
            try
            {
                trayIcon = new System.Windows.Forms.NotifyIcon();
                try
                {
                    string exeFile = Process.GetCurrentProcess().MainModule.FileName;
                    trayIcon.Icon = System.Drawing.Icon.ExtractAssociatedIcon(exeFile);
                }
                catch
                {
                    trayIcon.Icon = System.Drawing.SystemIcons.Application;
                }
                trayIcon.Text = "Framex 2.0 — Monitoramento Ativo";
                trayIcon.Visible = true;

                System.Windows.Forms.ContextMenuStrip menu = new System.Windows.Forms.ContextMenuStrip();
                menu.Items.Add("Abrir Framex", null, delegate { RestoreFromTray(); });
                menu.Items.Add("Mostrar / Ocultar Mini HUD", null, delegate { Dispatcher.Invoke((Action)delegate { ToggleHudOverlay(); }); });
                menu.Items.Add("Executar Super Boost", null, delegate { Dispatcher.Invoke((Action)delegate { ExecuteFullBoost(false); }); });
                menu.Items.Add("Verificar Atualizações", null, delegate { Dispatcher.Invoke((Action)delegate { RestoreFromTray(); SwitchView(7); CheckForUpdatesAsync(); }); });
                menu.Items.Add(new System.Windows.Forms.ToolStripSeparator());
                menu.Items.Add("Sair", null, delegate { ExitApplication(); });
                trayIcon.ContextMenuStrip = menu;

                trayIcon.DoubleClick += delegate { RestoreFromTray(); };

                this.Closing += delegate(object s, System.ComponentModel.CancelEventArgs e) {
                    if (!forceExit && appSettings != null && appSettings.MinimizeToTray)
                    {
                        e.Cancel = true;
                        this.Hide();
                        if (!trayTipShown)
                        {
                            trayTipShown = true;
                            ShowTrayBalloon("Framex ativo na bandeja", "Monitorando jogos para Auto-Boost e alertas térmicos.", System.Windows.Forms.ToolTipIcon.Info);
                        }
                    }
                    else
                    {
                        DisposeTray();
                    }
                };
            }
            catch { }
        }

        public void RestoreFromTray()
        {
            Dispatcher.Invoke((Action)delegate {
                this.Show();
                if (this.WindowState == WindowState.Minimized) this.WindowState = WindowState.Normal;
                this.Activate();
                bool prevTop = this.Topmost;
                this.Topmost = true;
                this.Topmost = prevTop;
                this.Focus();
            });
        }

        private void ExitApplication()
        {
            Dispatcher.Invoke((Action)delegate {
                forceExit = true;
                try { if (hudWindow != null) { hudWindow.Close(); hudWindow = null; } } catch { }
                DisposeTray();
                this.Close();
                Application.Current.Shutdown();
            });
        }

        private void ToggleHudOverlay()
        {
            try
            {
                if (hudWindow == null || !hudWindow.IsLoaded)
                {
                    hudWindow = new HudOverlayWindow(
                        delegate { ExecuteFullBoost(false); },
                        delegate { RestoreFromTray(); },
                        delegate { UpdateHudButtonState(false); }
                    );
                    hudWindow.Show();
                    UpdateHudButtonState(true);
                    UpdateMetrics();
                }
                else if (hudWindow.Visibility == Visibility.Visible)
                {
                    hudWindow.Hide();
                    UpdateHudButtonState(false);
                }
                else
                {
                    hudWindow.Show();
                    UpdateHudButtonState(true);
                    UpdateMetrics();
                }
            }
            catch { }
        }

        private void UpdateHudButtonState(bool active)
        {
            if (btnToggleHud == null) return;
            btnToggleHud.Foreground = active ? SwissPalette.BrushPrimaryBg : SwissPalette.BrushAccent;
            btnToggleHud.Background = active ? SwissPalette.BrushAccent : SwissPalette.BrushAccentTint;
        }

        private void InitGlobalHotkeys()
        {
            this.SourceInitialized += delegate {
                try
                {
                    mainHwnd = new System.Windows.Interop.WindowInteropHelper(this).Handle;
                    System.Windows.Interop.HwndSource source = System.Windows.Interop.HwndSource.FromHwnd(mainHwnd);
                    if (source != null) source.AddHook(HotkeyWndProc);
                    RegisterHotKey(mainHwnd, HOTKEY_HUD, MOD_CONTROL | MOD_SHIFT, VK_H);
                    RegisterHotKey(mainHwnd, HOTKEY_BOOST, MOD_CONTROL | MOD_SHIFT, VK_B);
                }
                catch { }
            };
        }

        private IntPtr HotkeyWndProc(IntPtr hwnd, int msg, IntPtr wParam, IntPtr lParam, ref bool handled)
        {
            if (msg == WM_HOTKEY)
            {
                int id = wParam.ToInt32();
                if (id == HOTKEY_HUD)
                {
                    ToggleHudOverlay();
                    handled = true;
                }
                else if (id == HOTKEY_BOOST)
                {
                    ExecuteFullBoost(false);
                    ShowTrayBalloon("Framex — Super Boost", "Boost executado via atalho Ctrl+Shift+B.", System.Windows.Forms.ToolTipIcon.Info);
                    handled = true;
                }
            }
            return IntPtr.Zero;
        }

        private void DisposeTray()
        {
            try
            {
                if (mainHwnd != IntPtr.Zero)
                {
                    UnregisterHotKey(mainHwnd, HOTKEY_HUD);
                    UnregisterHotKey(mainHwnd, HOTKEY_BOOST);
                }
                if (trayIcon != null)
                {
                    trayIcon.Visible = false;
                    trayIcon.Dispose();
                    trayIcon = null;
                }
            }
            catch { }
        }

        private void ShowTrayBalloon(string title, string msg, System.Windows.Forms.ToolTipIcon icon)
        {
            try
            {
                if (trayIcon != null)
                {
                    trayIcon.BalloonTipTitle = title;
                    trayIcon.BalloonTipText = msg;
                    trayIcon.BalloonTipIcon = icon;
                    trayIcon.ShowBalloonTip(3500);
                }
            }
            catch { }
        }

        private void CheckAutoBoostGames(Process[] allProcs)
        {
            if (appSettings == null || !appSettings.AutoBoostOnGameLaunch) return;

            Process detected = null;
            foreach (Process p in allProcs)
            {
                try
                {
                    foreach (string g in WatchedGameProcesses)
                    {
                        if (p.ProcessName.Equals(g, StringComparison.OrdinalIgnoreCase))
                        {
                            detected = p;
                            break;
                        }
                    }
                    if (detected != null) break;
                }
                catch { }
            }

            if (detected != null && activeAutoBoostGame == null)
            {
                activeAutoBoostGame = detected.ProcessName;
                try { detected.PriorityClass = ProcessPriorityClass.AboveNormal; } catch { }

                string isoNote = "";
                if (appSettings.AutoIsolateGameCores)
                {
                    CoreIsolationSummary iso = SystemEngine.ApplyCoreIsolation(detected, hwProfile);
                    if (iso.Supported) isoNote = string.Format(" • {0} apps isolados nos núcleos secundários", iso.BackgroundAppsIsolated);

                    // Per-game custom affinity overrides generic topology GameMask
                    long customMask;
                    if (appSettings.ApplyGameAffinitiesOnStartup && appSettings.GameCpuAffinities != null &&
                        appSettings.GameCpuAffinities.TryGetValue(detected.ProcessName, out customMask) && customMask > 0)
                    {
                        try
                        {
                            long validMask = customMask & SystemEngine.GetFullCpuAffinityMask();
                            if (validMask > 0)
                            {
                                detected.ProcessorAffinity = new IntPtr(validMask);
                                appliedCustomAffinityPids.Add(detected.Id);
                            }
                        }
                        catch { }
                    }
                }

                if (appSettings.EnableStutterWatchdog)
                {
                    SystemEngine.ResetStutterWatchdog();
                    lastWatchdogResults.Clear();
                }

                ExecuteFullBoost(false);
                ShowTrayBalloon("Auto-Boost Ativado", string.Format("Jogo detectado ({0}): RAM liberada, prioridade elevada{1}.", activeAutoBoostGame, isoNote), System.Windows.Forms.ToolTipIcon.Info);
            }
            else if (detected == null && activeAutoBoostGame != null)
            {
                string ended = activeAutoBoostGame;
                activeAutoBoostGame = null;
                if (appSettings.AutoIsolateGameCores) SystemEngine.RestoreAllCoreAffinities();

                if (appSettings.EnableStutterWatchdog && lastWatchdogResults.Count > 0)
                {
                    StutterCulpritItem top = lastWatchdogResults[0];
                    string summary = string.Format("{0} encerrado • Stutter Watchdog flagrou {1} vilão(ões): {2} ({3} picos, {4:F0}% CPU). Veja na aba Monitor!",
                        ended, lastWatchdogResults.Count, top.ProcessName, top.SpikeCount, top.PeakCpuPercent);
                    ShowToast("Relatório Pós-Partida", summary, false);
                    ShowTrayBalloon("Stutter Watchdog — Pós-Partida", summary, System.Windows.Forms.ToolTipIcon.Warning);
                }
                else
                {
                    ShowToast("Partida Encerrada", ended + " fechado. Núcleos restaurados e Auto-Boost pronto.", true);
                }
            }

            // Sample Stutter Watchdog when a game is running OR manual live mode is toggled on
            if ((appSettings.EnableStutterWatchdog && activeAutoBoostGame != null) || manualWatchdogActive)
            {
                lastWatchdogResults = SystemEngine.SampleStutterWatchdog(allProcs, activeAutoBoostGame);
                RefreshStutterWatchdogUI();
            }
        }

        private void CheckCustomGameAffinities(Process[] allProcs)
        {
            if (appSettings == null || !appSettings.ApplyGameAffinitiesOnStartup) return;
            if (appSettings.GameCpuAffinities == null || appSettings.GameCpuAffinities.Count == 0) return;

            long fullMask = SystemEngine.GetFullCpuAffinityMask();
            HashSet<int> alivePids = appliedCustomAffinityPids.Count > 64 ? new HashSet<int>() : null;

            foreach (Process p in allProcs)
            {
                try
                {
                    int pid = p.Id;
                    if (alivePids != null) alivePids.Add(pid);
                    if (appliedCustomAffinityPids.Contains(pid)) continue;

                    long customMask;
                    if (appSettings.GameCpuAffinities.TryGetValue(p.ProcessName, out customMask) && customMask > 0)
                    {
                        long validMask = customMask & fullMask;
                        if (validMask > 0)
                        {
                            p.ProcessorAffinity = new IntPtr(validMask);
                            appliedCustomAffinityPids.Add(pid);
                        }
                    }
                }
                catch { }
            }

            if (alivePids != null)
            {
                appliedCustomAffinityPids.RemoveWhere(delegate(int pid) { return !alivePids.Contains(pid); });
            }
        }

        private void CheckThermalAlerts(LiveTelemetrySample sample)
        {
            if (sample == null || appSettings == null || appSettings.ThermalAlertThresholdC <= 0) return;
            if ((DateTime.UtcNow - lastThermalAlertUtc).TotalSeconds < 60) return;

            int limit = appSettings.ThermalAlertThresholdC;
            if (sample.CpuTempC >= limit || sample.GpuTempC >= limit)
            {
                lastThermalAlertUtc = DateTime.UtcNow;
                string target = (sample.CpuTempC >= limit && sample.GpuTempC >= limit)
                    ? string.Format("CPU ({0:F0}°C) e GPU ({1:F0}°C)", sample.CpuTempC, sample.GpuTempC)
                    : (sample.CpuTempC >= limit
                        ? string.Format("CPU ({0:F0}°C)", sample.CpuTempC)
                        : string.Format("GPU ({0:F0}°C)", sample.GpuTempC));
                string msg = string.Format("Temperatura acima do limite de {0}°C: {1}. Verifique ventilação/curva de fans.", limit, target);
                ShowToast("ALERTA TÉRMICO", msg, false);
                ShowTrayBalloon("Alerta Térmico — Framex", msg, System.Windows.Forms.ToolTipIcon.Warning);
            }
        }

        // ================= DARK-FIRST MINIMALISM + SWISS STYLE GLOBAL STYLES =================
        private void ApplySwissThemeStyles()
        {
            try
            {
                string xaml = "<ResourceDictionary xmlns=\"http://schemas.microsoft.com/winfx/2006/xaml/presentation\" xmlns:x=\"http://schemas.microsoft.com/winfx/2006/xaml\">"
                    // Precision 4px Neon ScrollBar
                    + "<Style TargetType=\"ScrollBar\">"
                    + "  <Setter Property=\"Width\" Value=\"4\"/>"
                    + "  <Setter Property=\"Background\" Value=\"Transparent\"/>"
                    + "  <Setter Property=\"Template\">"
                    + "    <Setter.Value>"
                    + "      <ControlTemplate TargetType=\"ScrollBar\">"
                    + "        <Grid Background=\"Transparent\">"
                    + "          <Track Name=\"PART_Track\" IsDirectionReversed=\"true\">"
                    + "            <Track.Thumb>"
                    + "              <Thumb>"
                    + "                <Thumb.Template>"
                    + "                  <ControlTemplate TargetType=\"Thumb\">"
                    + "                    <Border Name=\"thumbBorder\" Background=\"#1D4239\" CornerRadius=\"0\"/>"
                    + "                    <ControlTemplate.Triggers>"
                    + "                      <Trigger Property=\"IsMouseOver\" Value=\"true\">"
                    + "                        <Setter TargetName=\"thumbBorder\" Property=\"Background\" Value=\"#00E599\"/>"
                    + "                      </Trigger>"
                    + "                    </ControlTemplate.Triggers>"
                    + "                  </ControlTemplate>"
                    + "                </Thumb.Template>"
                    + "              </Thumb>"
                    + "            </Track.Thumb>"
                    + "          </Track>"
                    + "        </Grid>"
                    + "      </ControlTemplate>"
                    + "    </Setter.Value>"
                    + "  </Setter>"
                    + "</Style>"
                    // Neon.com Precision Rectangular Toggle Switch
                    + "<Style TargetType=\"CheckBox\">"
                    + "  <Setter Property=\"Cursor\" Value=\"Hand\"/>"
                    + "  <Setter Property=\"Foreground\" Value=\"#EEF6F3\"/>"
                    + "  <Setter Property=\"Template\">"
                    + "    <Setter.Value>"
                    + "      <ControlTemplate TargetType=\"CheckBox\">"
                    + "        <StackPanel Orientation=\"Horizontal\" VerticalAlignment=\"Center\" Background=\"Transparent\">"
                    + "          <Border Name=\"track\" Width=\"34\" Height=\"18\" CornerRadius=\"1\" Background=\"#051612\" BorderBrush=\"#1D4239\" BorderThickness=\"1\" VerticalAlignment=\"Center\">"
                    + "            <Border Name=\"knob\" Width=\"12\" Height=\"12\" CornerRadius=\"1\" Background=\"#5F7E75\" HorizontalAlignment=\"Left\" VerticalAlignment=\"Center\" Margin=\"2,0,2,0\"/>"
                    + "          </Border>"
                    + "          <ContentPresenter Name=\"cp\" Margin=\"10,0,0,0\" VerticalAlignment=\"Center\" RecognizesAccessKey=\"True\"/>"
                    + "        </StackPanel>"
                    + "        <ControlTemplate.Triggers>"
                    + "          <Trigger Property=\"IsChecked\" Value=\"true\">"
                    + "            <Setter TargetName=\"track\" Property=\"Background\" Value=\"#00E599\"/>"
                    + "            <Setter TargetName=\"track\" Property=\"BorderBrush\" Value=\"#00E599\"/>"
                    + "            <Setter TargetName=\"knob\" Property=\"Background\" Value=\"#000F0C\"/>"
                    + "            <Setter TargetName=\"knob\" Property=\"HorizontalAlignment\" Value=\"Right\"/>"
                    + "          </Trigger>"
                    + "          <Trigger Property=\"Content\" Value=\"{x:Null}\">"
                    + "            <Setter TargetName=\"cp\" Property=\"Margin\" Value=\"0\"/>"
                    + "          </Trigger>"
                    + "        </ControlTemplate.Triggers>"
                    + "      </ControlTemplate>"
                    + "    </Setter.Value>"
                    + "  </Setter>"
                    + "</Style>"
                    // Swiss Flat Instrument ProgressBar
                    + "<Style TargetType=\"ProgressBar\">"
                    + "  <Setter Property=\"Template\">"
                    + "    <Setter.Value>"
                    + "      <ControlTemplate TargetType=\"ProgressBar\">"
                    + "        <Grid>"
                    + "          <Border Name=\"PART_Track\" Background=\"{TemplateBinding Background}\" CornerRadius=\"0\"/>"
                    + "          <Border Name=\"PART_Indicator\" Background=\"{TemplateBinding Foreground}\" CornerRadius=\"0\" HorizontalAlignment=\"Left\"/>"
                    + "        </Grid>"
                    + "      </ControlTemplate>"
                    + "    </Setter.Value>"
                    + "  </Setter>"
                    + "</Style>"
                    + "</ResourceDictionary>";

                ResourceDictionary rd = (ResourceDictionary)XamlReader.Parse(xaml);
                this.Resources.MergedDictionaries.Add(rd);
            }
            catch { }
        }

        private void InitializeComponent()
        {
            this.Title = "Framex";
            this.Width = 1160;
            this.Height = 810;
            this.MinWidth = 1000;
            this.MinHeight = 720;
            this.WindowStartupLocation = WindowStartupLocation.CenterScreen;
            this.WindowStyle = WindowStyle.None;
            this.AllowsTransparency = true;
            this.ResizeMode = ResizeMode.CanResizeWithGrip;
            this.Background = Brushes.Transparent;
            this.FontFamily = new FontFamily("Segoe UI");

            this.StateChanged += delegate {
                bool isMax = (this.WindowState == WindowState.Maximized);
                if (rootBorder != null)
                {
                    rootBorder.CornerRadius = new CornerRadius(0);
                    rootBorder.BorderThickness = isMax ? new Thickness(0) : new Thickness(1);
                }
            };

            // Outer Swiss Dark-first Shell (#000F0C matte canvas, razor-sharp 1px grid frame)
            rootBorder = new Border
            {
                Background = SwissPalette.BrushPrimaryBg,
                BorderBrush = SwissPalette.BrushBorderStrong,
                BorderThickness = new Thickness(1),
                CornerRadius = new CornerRadius(0),
                ClipToBounds = true
            };

            rootBorder.MouseLeftButtonDown += delegate(object s, MouseButtonEventArgs e) {
                HandleWindowDrag(s, e, false);
            };

            Grid mainGrid = new Grid();
            mainGrid.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(236) });
            mainGrid.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });

            // ================= SWISS ARCHITECTURAL SIDEBAR =================
            sideBorder = new Border
            {
                Background = SwissPalette.BrushPrimaryBg,
                BorderBrush = SwissPalette.BrushBorderHairline,
                BorderThickness = new Thickness(0, 0, 1, 0),
                CornerRadius = new CornerRadius(0)
            };

            Grid sideGrid = new Grid();
            sideGrid.RowDefinitions.Add(new RowDefinition { Height = new GridLength(88) });
            sideGrid.RowDefinitions.Add(new RowDefinition { Height = new GridLength(1, GridUnitType.Star) });
            sideGrid.RowDefinitions.Add(new RowDefinition { Height = new GridLength(146) });

            // Swiss Brand Header (draggable)
            Border logoContainer = new Border
            {
                BorderBrush = SwissPalette.BrushBorderHairline,
                BorderThickness = new Thickness(0, 0, 0, 1),
                Background = Brushes.Transparent,
                Padding = new Thickness(18, 0, 18, 0)
            };
            logoContainer.MouseLeftButtonDown += delegate(object s, MouseButtonEventArgs e) {
                HandleWindowDrag(s, e, true);
            };

            StackPanel brandRow = new StackPanel { Orientation = Orientation.Horizontal, HorizontalAlignment = HorizontalAlignment.Left, VerticalAlignment = VerticalAlignment.Center };
            Border logoBadge = new Border
            {
                Width = 34,
                Height = 34,
                CornerRadius = new CornerRadius(0),
                Background = SwissPalette.BrushAccent,
                Margin = new Thickness(0, 0, 12, 0)
            };
            logoBadge.Child = CreateLucideIcon(
                "M13 2L3 14h9l-1 8 10-12h-9l1-8z",
                SwissPalette.PrimaryBg,
                17,
                2.2
            );

            StackPanel brandTexts = new StackPanel { VerticalAlignment = VerticalAlignment.Center };
            brandTexts.Children.Add(new TextBlock
            {
                Text = "FRAMEX",
                FontSize = 16,
                FontWeight = FontWeights.Bold,
                Foreground = SwissPalette.BrushTextPrimary
            });
            brandTexts.Children.Add(new TextBlock
            {
                Text = "FPS & TELEMETRY // 2.0",
                FontFamily = SwissPalette.FontMono,
                FontSize = 9,
                Foreground = SwissPalette.BrushAccent
            });

            brandRow.Children.Add(logoBadge);
            brandRow.Children.Add(brandTexts);
            logoContainer.Child = brandRow;

            Grid.SetRow(logoContainer, 0);
            sideGrid.Children.Add(logoContainer);

            // Swiss Indexed Navigation Rail
            StackPanel navPanel = new StackPanel { Margin = new Thickness(0, 12, 0, 0) };

            string[] navItems = new string[] {
                "01|Visão Geral|M3 3h7v9H3z M14 3h7v5h-7z M14 12h7v9h-7z M3 16h7v5H3z",
                "02|Windows|M12 2L2 7l10 5 10-5-10-5z M2 17l10 5 10-5 M2 12l10 5 10-5",
                "03|Jogos|M6 12h4 M8 10v4 M15 13h.01 M18 11h.01 M2 12a10 10 0 0 0 20 0c0-4.42-3-8-8-8H10c-5 0-8 3.58-8 8z",
                "04|Limpeza|M3 6h18 M19 6v14a2 2 0 0 1-2 2H7a2 2 0 0 1-2-2V6 M8 6V4a2 2 0 0 1 2-2h4a2 2 0 0 1 2 2v2",
                "05|Hardware|M4 4h16v16H4z M9 9h6v6H9z M9 1v3 M15 1v3 M9 20v3 M15 20v3 M20 9h3 M20 15h3 M1 9h3 M1 15h3",
                "06|Processos|M22 12h-4l-3 9L9 3l-3 9H2",
                "07|Monitor|M3 3v18h18 M7 14l4-4 3 3 5-6",
                "08|Ajustes|M4 21v-7 M4 10V3 M12 21v-9 M12 8V3 M20 21v-5 M20 12V3 M1 14h6 M9 8h6 M17 16h6"
            };

            for (int i = 0; i < navItems.Length; i++)
            {
                int viewIdx = i;
                string[] parts = navItems[i].Split('|');
                string idxCode = parts[0];
                string text = parts[1];
                string pathData = parts[2];

                Border itemBorder = new Border
                {
                    Height = 35,
                    CornerRadius = new CornerRadius(0),
                    Margin = new Thickness(0, 1, 0, 1),
                    Cursor = Cursors.Hand,
                    Background = Brushes.Transparent,
                    BorderThickness = new Thickness(3, 0, 0, 0),
                    BorderBrush = Brushes.Transparent
                };

                Grid row = new Grid { VerticalAlignment = VerticalAlignment.Center, Margin = new Thickness(15, 0, 14, 0) };
                row.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(24) });
                row.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(24) });
                row.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });

                TextBlock tbIdx = new TextBlock
                {
                    Text = idxCode,
                    FontFamily = SwissPalette.FontMono,
                    FontSize = 10,
                    Foreground = (i == 0) ? SwissPalette.BrushAccent : SwissPalette.BrushTextMuted,
                    VerticalAlignment = VerticalAlignment.Center
                };
                Grid.SetColumn(tbIdx, 0);

                System.Windows.Shapes.Path icon = CreateLucideIcon(
                    pathData,
                    (i == 0) ? SwissPalette.Accent : SwissPalette.TextSecondary,
                    14,
                    1.8
                );
                icon.HorizontalAlignment = HorizontalAlignment.Left;
                Grid.SetColumn(icon, 1);

                TextBlock tb = new TextBlock
                {
                    Text = text,
                    Foreground = (i == 0) ? SwissPalette.BrushTextPrimary : SwissPalette.BrushTextSecondary,
                    FontSize = 12.5,
                    FontWeight = (i == 0) ? FontWeights.SemiBold : FontWeights.Normal,
                    VerticalAlignment = VerticalAlignment.Center
                };
                Grid.SetColumn(tb, 2);

                row.Children.Add(tbIdx);
                row.Children.Add(icon);
                row.Children.Add(tb);
                itemBorder.Child = row;

                itemBorder.MouseLeftButtonDown += delegate(object s, MouseButtonEventArgs e) {
                    e.Handled = true;
                    SwitchView(viewIdx);
                };

                itemBorder.MouseEnter += delegate(object s, MouseEventArgs e) {
                    if (currentViewIndex != viewIdx)
                        ((Border)s).Background = SwissPalette.BrushSurface;
                };
                itemBorder.MouseLeave += delegate(object s, MouseEventArgs e) {
                    if (currentViewIndex != viewIdx)
                        ((Border)s).Background = Brushes.Transparent;
                };

                navBorders.Add(itemBorder);
                navPanel.Children.Add(itemBorder);
            }

            Grid.SetRow(navPanel, 1);
            sideGrid.Children.Add(navPanel);

            // Bottom Neon Action Module
            Border promoCard = new Border
            {
                Background = SwissPalette.BrushSurface,
                BorderBrush = SwissPalette.BrushBorderHairline,
                BorderThickness = new Thickness(0, 1, 0, 0),
                CornerRadius = new CornerRadius(0),
                Padding = new Thickness(16, 14, 16, 14)
            };
            StackPanel promoStack = new StackPanel { VerticalAlignment = VerticalAlignment.Center };
            StackPanel promoHead = new StackPanel { Orientation = Orientation.Horizontal, VerticalAlignment = VerticalAlignment.Center };
            System.Windows.Shapes.Path promoIco = CreateLucideIcon("M13 2L3 14h9l-1 8 10-12h-9l1-8z", SwissPalette.Accent, 12, 2.0);
            promoIco.Margin = new Thickness(0, 0, 6, 0);
            promoHead.Children.Add(promoIco);
            promoHead.Children.Add(new TextBlock
            {
                Text = "MODO COMPETITIVO",
                FontFamily = SwissPalette.FontMono,
                FontWeight = FontWeights.Bold,
                FontSize = 10,
                Foreground = SwissPalette.BrushAccent,
                VerticalAlignment = VerticalAlignment.Center
            });
            promoStack.Children.Add(promoHead);
            promoStack.Children.Add(new TextBlock
            {
                Text = "Otimiza RAM, DNS e inicia o CS2 com prioridade.",
                FontSize = 10.5,
                Foreground = SwissPalette.BrushTextSecondary,
                TextWrapping = TextWrapping.Wrap,
                Margin = new Thickness(0, 5, 0, 12)
            });

            Button btnPromo = CreatePrimarySwissButton("INICIAR CS2", 34, delegate {
                ExecuteFullBoost(true);
            });
            promoStack.Children.Add(btnPromo);
            promoCard.Child = promoStack;

            Grid.SetRow(promoCard, 2);
            sideGrid.Children.Add(promoCard);

            sideBorder.Child = sideGrid;
            Grid.SetColumn(sideBorder, 0);
            mainGrid.Children.Add(sideBorder);

            // ================= RIGHT CONTENT AREA (NEON.COM ARCHITECTURAL GRID) =================
            Grid contentWrapper = new Grid { Background = SwissPalette.CreateGridBrush(32, 22, true) };
            contentWrapper.RowDefinitions.Add(new RowDefinition { Height = new GridLength(44) }); // Top Bar
            contentWrapper.RowDefinitions.Add(new RowDefinition { Height = new GridLength(1, GridUnitType.Star) }); // Views
            contentWrapper.RowDefinitions.Add(new RowDefinition { Height = new GridLength(30) }); // Footer Bar

            // Subtle Neon.com top-edge emerald glow over the grid
            Rectangle topNeonGlow = new Rectangle
            {
                Height = 140,
                VerticalAlignment = VerticalAlignment.Top,
                IsHitTestVisible = false,
                Fill = new LinearGradientBrush(Color.FromArgb(24, 0, 229, 153), Color.FromArgb(0, 0, 229, 153), 90.0)
            };
            Grid.SetRowSpan(topNeonGlow, 2);
            contentWrapper.Children.Add(topNeonGlow);

            // --- NEON / SWISS TOP BAR ---
            Border topBarBorder = new Border
            {
                Background = new SolidColorBrush(Color.FromArgb(228, 0, 15, 12)),
                BorderBrush = SwissPalette.BrushBorderHairline,
                BorderThickness = new Thickness(0, 0, 0, 1),
                Padding = new Thickness(20, 0, 12, 0)
            };
            Grid topBar = new Grid { Background = Brushes.Transparent };
            topBar.MouseLeftButtonDown += delegate(object s, MouseButtonEventArgs e) {
                HandleWindowDrag(s, e, true);
            };

            // Neon.com Status Pill Badge
            Border statusBadge = new Border
            {
                Background = SwissPalette.BrushAccentTint,
                BorderBrush = SwissPalette.BrushAccentBorder,
                BorderThickness = new Thickness(1),
                CornerRadius = new CornerRadius(2),
                Padding = new Thickness(10, 4, 12, 4),
                HorizontalAlignment = HorizontalAlignment.Left,
                VerticalAlignment = VerticalAlignment.Center
            };
            StackPanel statusInner = new StackPanel { Orientation = Orientation.Horizontal, VerticalAlignment = VerticalAlignment.Center };
            dotTopStatus = new Rectangle { Width = 6, Height = 6, Fill = SwissPalette.BrushAccent, Margin = new Thickness(0, 0, 8, 0) };
            txtTopStatus = new TextBlock
            {
                Text = SystemEngine.IsAdministrator() ? "SISTEMA OTIMIZADO // ADMIN" : "SISTEMA OTIMIZADO",
                FontFamily = SwissPalette.FontMono,
                Foreground = SwissPalette.BrushAccent,
                FontSize = 10,
                FontWeight = FontWeights.Bold
            };
            statusInner.Children.Add(dotTopStatus);
            statusInner.Children.Add(txtTopStatus);
            statusBadge.Child = statusInner;
            topBar.Children.Add(statusBadge);

            // Top-right Controls: Mini HUD Toggle + Lucide Window Controls (minus, square, x)
            StackPanel winControls = new StackPanel { Orientation = Orientation.Horizontal, HorizontalAlignment = HorizontalAlignment.Right, VerticalAlignment = VerticalAlignment.Center };

            btnToggleHud = new Button
            {
                Content = "HUD",
                Height = 24,
                Foreground = SwissPalette.BrushAccent,
                Background = SwissPalette.BrushAccentTint,
                FontFamily = SwissPalette.FontMono,
                FontWeight = FontWeights.Bold,
                FontSize = 9.5,
                Cursor = Cursors.Hand,
                BorderThickness = new Thickness(0),
                Margin = new Thickness(0, 0, 10, 0),
                ToolTip = "Mostrar / Ocultar Mini HUD flutuante (Atalho global: Ctrl+Shift+H)"
            };
            ControlTemplate hudTpl = new ControlTemplate(typeof(Button));
            FrameworkElementFactory hudBd = new FrameworkElementFactory(typeof(Border));
            hudBd.Name = "bd";
            hudBd.SetValue(Border.CornerRadiusProperty, new CornerRadius(2));
            hudBd.SetValue(Border.BackgroundProperty, new TemplateBindingExtension(Button.BackgroundProperty));
            hudBd.SetValue(Border.BorderBrushProperty, SwissPalette.BrushAccentBorder);
            hudBd.SetValue(Border.BorderThicknessProperty, new Thickness(1));
            hudBd.SetValue(Border.PaddingProperty, new Thickness(9, 0, 9, 0));
            FrameworkElementFactory hudCp = new FrameworkElementFactory(typeof(ContentPresenter));
            hudCp.SetValue(ContentPresenter.HorizontalAlignmentProperty, HorizontalAlignment.Center);
            hudCp.SetValue(ContentPresenter.VerticalAlignmentProperty, VerticalAlignment.Center);
            hudBd.AppendChild(hudCp);
            hudTpl.VisualTree = hudBd;
            btnToggleHud.Template = hudTpl;
            btnToggleHud.Click += delegate { ToggleHudOverlay(); };
            winControls.Children.Add(btnToggleHud);

            winControls.Children.Add(CreateWinButton("M5 12h14", delegate { this.WindowState = WindowState.Minimized; }));
            winControls.Children.Add(CreateWinButton("M4 4h16v16H4z", delegate { ToggleMaximizeRestore(); }));
            winControls.Children.Add(CreateWinButton("M18 6L6 18 M6 6l12 12", delegate { this.Close(); }));
            topBar.Children.Add(winControls);

            topBarBorder.Child = topBar;
            Grid.SetRow(topBarBorder, 0);
            contentWrapper.Children.Add(topBarBorder);

            // Views Container
            Grid viewsContainer = new Grid { Margin = new Thickness(20, 16, 20, 14) };
            Grid.SetRow(viewsContainer, 1);
            contentWrapper.Children.Add(viewsContainer);

            viewsContainer.Children.Add(BuildView0_Dashboard());
            viewsContainer.Children.Add(BuildView1_WindowsOptimizer());
            viewsContainer.Children.Add(BuildView2_GameOptimizer());
            viewsContainer.Children.Add(BuildView4_DeepClean());
            viewsContainer.Children.Add(BuildView5_HardwareBoost());
            viewsContainer.Children.Add(BuildView6_ProcessesStartup());
            viewsContainer.Children.Add(BuildView7_HardwareMonitor());
            viewsContainer.Children.Add(BuildView8_Settings());

            // Swiss Precision Toast Notification
            toastTranslate = new TranslateTransform(0, -35);
            toastBorder = new Border
            {
                Background = SwissPalette.BrushSurface,
                BorderBrush = SwissPalette.BrushAccent,
                BorderThickness = new Thickness(3, 1, 1, 1),
                CornerRadius = new CornerRadius(0),
                Padding = new Thickness(16, 10, 20, 10),
                HorizontalAlignment = HorizontalAlignment.Center,
                VerticalAlignment = VerticalAlignment.Top,
                Margin = new Thickness(0, 8, 0, 0),
                Opacity = 0.0,
                Visibility = Visibility.Collapsed,
                RenderTransform = toastTranslate,
                IsHitTestVisible = false
            };

            StackPanel toastStack = new StackPanel { Orientation = Orientation.Horizontal, VerticalAlignment = VerticalAlignment.Center };
            Border toastDotWrap = new Border { Width = 22, Height = 22, CornerRadius = new CornerRadius(0), Background = SwissPalette.BrushAccent, Margin = new Thickness(0, 0, 12, 0) };
            toastDotWrap.Child = CreateLucideIcon("M20 6L9 17l-5-5", SwissPalette.PrimaryBg, 12, 2.5);

            StackPanel toastTexts = new StackPanel { VerticalAlignment = VerticalAlignment.Center };
            txtToastTitle = new TextBlock { Text = "CONCLUÍDO", FontFamily = SwissPalette.FontMono, FontWeight = FontWeights.Bold, FontSize = 11, Foreground = SwissPalette.BrushTextPrimary };
            txtToastMsg = new TextBlock { Text = "Ação finalizada.", FontSize = 11, Foreground = SwissPalette.BrushTextSecondary };
            toastTexts.Children.Add(txtToastTitle);
            toastTexts.Children.Add(txtToastMsg);
            toastStack.Children.Add(toastDotWrap);
            toastStack.Children.Add(toastTexts);
            toastBorder.Child = toastStack;

            Grid.SetRow(toastBorder, 1);
            Panel.SetZIndex(toastBorder, 999);
            contentWrapper.Children.Add(toastBorder);

            // Swiss Minimalist Footer
            Border footerBorder = new Border
            {
                Background = SwissPalette.BrushPrimaryBg,
                BorderBrush = SwissPalette.BrushBorderHairline,
                BorderThickness = new Thickness(0, 1, 0, 0),
                Padding = new Thickness(20, 0, 20, 0)
            };
            Grid footer = new Grid();
            footer.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });
            footer.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(190) });

            txtFooterTime = new TextBlock
            {
                Text = string.Format("ÚLTIMA VERIFICAÇÃO // {0}", DateTime.Now.ToString("HH:mm")),
                FontFamily = SwissPalette.FontMono,
                FontSize = 9.5,
                Foreground = SwissPalette.BrushTextMuted,
                VerticalAlignment = VerticalAlignment.Center
            };
            Grid.SetColumn(txtFooterTime, 0);
            footer.Children.Add(txtFooterTime);

            TextBlock footRight = new TextBlock
            {
                Text = "NEON GRID 2.0  ↻",
                FontFamily = SwissPalette.FontMono,
                FontSize = 9.5,
                Foreground = SwissPalette.BrushAccent,
                HorizontalAlignment = HorizontalAlignment.Right,
                VerticalAlignment = VerticalAlignment.Center,
                Cursor = Cursors.Hand
            };
            footRight.MouseLeftButtonDown += delegate(object s, MouseButtonEventArgs e) {
                e.Handled = true;
                UpdateMetrics();
                ScanAllCleanTargets();
                ShowToast("Atualizado", "Telemetria e análise de sistema renovadas.", true);
            };
            Grid.SetColumn(footRight, 1);
            footer.Children.Add(footRight);

            footerBorder.Child = footer;
            Grid.SetRow(footerBorder, 2);
            contentWrapper.Children.Add(footerBorder);

            Grid.SetColumn(contentWrapper, 1);
            mainGrid.Children.Add(contentWrapper);

            rootBorder.Child = mainGrid;
            this.Content = rootBorder;

            SwitchView(0);
        }

        // ================= VIEW SWITCHER =================
        private void SwitchView(int targetIndex)
        {
            currentViewIndex = targetIndex;
            for (int i = 0; i < navBorders.Count; i++)
            {
                Grid row = (Grid)navBorders[i].Child;
                TextBlock tbIdx = (TextBlock)row.Children[0];
                System.Windows.Shapes.Path ico = (System.Windows.Shapes.Path)row.Children[1];
                TextBlock tb = (TextBlock)row.Children[2];

                if (i == targetIndex)
                {
                    navBorders[i].Background = SwissPalette.BrushSurfaceAlt;
                    navBorders[i].BorderBrush = SwissPalette.BrushAccent;
                    tbIdx.Foreground = SwissPalette.BrushAccent;
                    ico.Stroke = SwissPalette.BrushAccent;
                    tb.Foreground = SwissPalette.BrushTextPrimary;
                    tb.FontWeight = FontWeights.SemiBold;
                }
                else
                {
                    navBorders[i].Background = Brushes.Transparent;
                    navBorders[i].BorderBrush = Brushes.Transparent;
                    tbIdx.Foreground = SwissPalette.BrushTextMuted;
                    ico.Stroke = SwissPalette.BrushTextSecondary;
                    tb.Foreground = SwissPalette.BrushTextSecondary;
                    tb.FontWeight = FontWeights.Normal;
                }
            }

            for (int j = 0; j < viewPanels.Count; j++)
            {
                viewPanels[j].Visibility = (j == targetIndex) ? Visibility.Visible : Visibility.Collapsed;
            }

            if (targetIndex == 1) RefreshWinOptimizerStatus();
            else if (targetIndex == 2) { RefreshWinOptimizerStatus(); LoadDetectedGamesList(); RefreshCs2HardwareRecommendations(); }
            else if (targetIndex == 4) RefreshHardwareView();
            else if (targetIndex == 5) { if (procSubTab == 0) LoadProcessesFullList(); else LoadStartupFullList(); }
            else if (targetIndex == 6) UpdateMetrics();
        }

        // ================= DYNAMIC ISLAND TOAST =================
        private void ShowToast(string title, string msg, bool isSuccess)
        {
            txtToastTitle.Text = title;
            txtToastMsg.Text = msg;
            toastBorder.Visibility = Visibility.Visible;

            DoubleAnimation fadeIn = new DoubleAnimation(0.0, 1.0, TimeSpan.FromMilliseconds(220));
            DoubleAnimation slideDown = new DoubleAnimation(-24.0, 0.0, TimeSpan.FromMilliseconds(260));
            slideDown.DecelerationRatio = 0.4;

            toastBorder.BeginAnimation(UIElement.OpacityProperty, fadeIn);
            toastTranslate.BeginAnimation(TranslateTransform.YProperty, slideDown);

            if (toastTimer != null) toastTimer.Stop();
            toastTimer = new DispatcherTimer { Interval = TimeSpan.FromSeconds(3.5) };
            toastTimer.Tick += delegate {
                toastTimer.Stop();
                DoubleAnimation fadeOut = new DoubleAnimation(1.0, 0.0, TimeSpan.FromMilliseconds(280));
                DoubleAnimation slideUp = new DoubleAnimation(0.0, -24.0, TimeSpan.FromMilliseconds(280));
                fadeOut.Completed += delegate { toastBorder.Visibility = Visibility.Collapsed; };
                toastBorder.BeginAnimation(UIElement.OpacityProperty, fadeOut);
                toastTranslate.BeginAnimation(TranslateTransform.YProperty, slideUp);
            };
            toastTimer.Start();
        }

        // ================= VIEW 0: VISÃO GERAL (NEON GRID DASHBOARD) =================
        private Grid BuildView0_Dashboard()
        {
            Grid dash = new Grid();
            dash.RowDefinitions.Add(new RowDefinition { Height = new GridLength(278) });
            dash.RowDefinitions.Add(new RowDefinition { Height = new GridLength(66) });
            dash.RowDefinitions.Add(new RowDefinition { Height = new GridLength(1, GridUnitType.Star) });
            dash.RowDefinitions.Add(new RowDefinition { Height = new GridLength(1, GridUnitType.Star) });

            // ROW 1: HEALTH RING & 4 METRICS
            Grid row1Grid = new Grid { Margin = new Thickness(0, 0, 0, 12) };
            row1Grid.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(272) });
            row1Grid.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });

            Border cardGauge = CreateModernCard(true);
            cardGauge.Background = new SolidColorBrush(Color.FromArgb(240, 5, 22, 18));
            cardGauge.Margin = new Thickness(0, 0, 12, 0);

            Grid gaugeGrid = new Grid { Background = SwissPalette.CreateGridBrush(24, 18, false) };
            Canvas gaugeCanvas = new Canvas { Width = 166, Height = 166, HorizontalAlignment = HorizontalAlignment.Center, VerticalAlignment = VerticalAlignment.Center };

            System.Windows.Shapes.Path trackPath = new System.Windows.Shapes.Path
            {
                Data = CreateArcGeometry(83, 83, 66, 135, 405),
                Stroke = SwissPalette.BrushBorderHairline,
                StrokeThickness = 8,
                StrokeStartLineCap = PenLineCap.Flat,
                StrokeEndLineCap = PenLineCap.Flat
            };
            gaugeCanvas.Children.Add(trackPath);

            arcProgress = new System.Windows.Shapes.Path
            {
                Data = CreateArcGeometry(83, 83, 66, 135, 394),
                Stroke = SwissPalette.BrushAccent,
                StrokeThickness = 8,
                StrokeStartLineCap = PenLineCap.Flat,
                StrokeEndLineCap = PenLineCap.Flat
            };
            gaugeCanvas.Children.Add(arcProgress);

            StackPanel centerGauge = new StackPanel { HorizontalAlignment = HorizontalAlignment.Center, VerticalAlignment = VerticalAlignment.Center, Margin = new Thickness(0, 6, 0, 0) };
            txtScorePercent = new TextBlock { Text = "94%", FontFamily = SwissPalette.FontMono, FontSize = 36, FontWeight = FontWeights.Bold, Foreground = SwissPalette.BrushTextPrimary, TextAlignment = TextAlignment.Center };
            centerGauge.Children.Add(txtScorePercent);
            centerGauge.Children.Add(new TextBlock { Text = "SAÚDE DO SISTEMA", FontFamily = SwissPalette.FontMono, FontSize = 8.5, FontWeight = FontWeights.SemiBold, Foreground = SwissPalette.BrushTextMuted, TextAlignment = TextAlignment.Center, Margin = new Thickness(0, 0, 0, 3) });
            txtScoreStatus = new TextBlock { Text = "Excelente", FontFamily = SwissPalette.FontMono, FontSize = 11, FontWeight = FontWeights.Bold, Foreground = SwissPalette.BrushAccent, TextAlignment = TextAlignment.Center };
            centerGauge.Children.Add(txtScoreStatus);

            gaugeGrid.Children.Add(gaugeCanvas);
            gaugeGrid.Children.Add(centerGauge);
            cardGauge.Child = gaugeGrid;
            Grid.SetColumn(cardGauge, 0);
            row1Grid.Children.Add(cardGauge);

            // 4 Metric Neon Instrument Tiles (Generous spacing + Timeline graphs for CPU/GPU + Progress bars for RAM/Disk)
            Border cardNumbers = CreateModernCard(false);
            Grid numbersGrid = new Grid { Margin = new Thickness(16, 14, 16, 14) };
            numbersGrid.RowDefinitions.Add(new RowDefinition { Height = new GridLength(24) });
            numbersGrid.RowDefinitions.Add(new RowDefinition { Height = new GridLength(1, GridUnitType.Star) });

            numbersGrid.Children.Add(CreateSectionHeader("M22 12h-4l-3 9L9 3l-3 9H2", "TELEMETRIA EM TEMPO REAL"));

            Grid subCardGrid = new Grid { Margin = new Thickness(0, 10, 0, 0) };
            subCardGrid.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });
            subCardGrid.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });
            subCardGrid.RowDefinitions.Add(new RowDefinition { Height = new GridLength(1, GridUnitType.Star) });
            subCardGrid.RowDefinitions.Add(new RowDefinition { Height = new GridLength(1, GridUnitType.Star) });

            Border bCpu = CreateTimelineMetricCard("CPU", "M4 4h16v16H4z M9 9h6v6H9z", out txtCpuVal, "12%", out txtCpuSub, "Detectando CPU...", out txtCpuDetail, "Uso em tempo real", out canvasCpuMini, out pathCpuMiniLine, out pathCpuMiniArea, SwissPalette.Accent);
            bCpu.Margin = new Thickness(0, 0, 8, 8);
            Grid.SetRow(bCpu, 0); Grid.SetColumn(bCpu, 0);
            subCardGrid.Children.Add(bCpu);

            Border bRam = CreateProgressMetricCard("MEMÓRIA RAM", "M6 2v20 M18 2v20 M2 6h20 M2 18h20", out txtRamVal, "36%", out txtRamSub, "Detectando RAM...", out txtRamDetail, "-- / -- GB", out pbRamDash, SwissPalette.Accent);
            bRam.Margin = new Thickness(4, 0, 0, 8);
            Grid.SetRow(bRam, 0); Grid.SetColumn(bRam, 1);
            subCardGrid.Children.Add(bRam);

            Border bDisk = CreateProgressMetricCard("DISCO C:", "M22 12H2 M5.45 5.11L2 12v6a2 2 0 0 0 2 2h16a2 2 0 0 0 2-2v-6", out txtDiskVal, "68%", out txtDiskSub, "Detectando disco...", out txtDiskDetail, "-- / -- GB", out pbDiskDash, SwissPalette.Accent);
            bDisk.Margin = new Thickness(0, 4, 8, 0);
            Grid.SetRow(bDisk, 1); Grid.SetColumn(bDisk, 0);
            subCardGrid.Children.Add(bDisk);

            Border bGpu = CreateTimelineMetricCard("GPU", "M2 3h20v14H2z M8 21h8 M12 17v4", out txtTempVal, "0%", out txtGpuSub, "Detectando GPU...", out txtGpuDetail, "VRAM -- / --", out canvasGpuMini, out pathGpuMiniLine, out pathGpuMiniArea, SwissPalette.Accent);
            bGpu.Margin = new Thickness(4, 4, 0, 0);
            Grid.SetRow(bGpu, 1); Grid.SetColumn(bGpu, 1);
            subCardGrid.Children.Add(bGpu);

            Grid.SetRow(subCardGrid, 1);
            numbersGrid.Children.Add(subCardGrid);
            cardNumbers.Child = numbersGrid;
            Grid.SetColumn(cardNumbers, 1);
            row1Grid.Children.Add(cardNumbers);

            Grid.SetRow(row1Grid, 0);
            dash.Children.Add(row1Grid);

            // ROW 2: SWISS SIGNAL HERO BOOST BAR (#00FF00 on #000F0C)
            bannerOpt = new Border
            {
                Background = SwissPalette.BrushAccent,
                BorderBrush = SwissPalette.BrushAccent,
                BorderThickness = new Thickness(1),
                CornerRadius = new CornerRadius(0),
                Height = 56,
                Margin = new Thickness(0, 0, 0, 12),
                Cursor = Cursors.Hand
            };
            bannerOpt.MouseEnter += delegate { bannerOpt.Background = SwissPalette.BrushAccentHover; };
            bannerOpt.MouseLeave += delegate { bannerOpt.Background = SwissPalette.BrushAccent; };
            bannerOpt.MouseLeftButtonDown += delegate(object s, MouseButtonEventArgs e) {
                e.Handled = true;
                ExecuteFullBoost(false);
            };

            Grid bannerGrid = new Grid { Margin = new Thickness(16, 0, 16, 0) };
            bannerGrid.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(42) });
            bannerGrid.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });
            bannerGrid.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(36) });

            Border boltBadge = new Border { Width = 32, Height = 32, CornerRadius = new CornerRadius(0), Background = SwissPalette.BrushPrimaryBg, HorizontalAlignment = HorizontalAlignment.Left, VerticalAlignment = VerticalAlignment.Center };
            boltBadge.Child = CreateLucideIcon("M13 2L3 14h9l-1 8 10-12h-9l1-8z", SwissPalette.Accent, 16, 2.2);
            Grid.SetColumn(boltBadge, 0);
            bannerGrid.Children.Add(boltBadge);

            StackPanel bannerTexts = new StackPanel { VerticalAlignment = VerticalAlignment.Center };
            tbBannerTitle = new TextBlock { Text = "OTIMIZAR AGORA", FontSize = 14.5, FontWeight = FontWeights.Bold, Foreground = SwissPalette.BrushPrimaryBg };
            tbBannerSub = new TextBlock { Text = "Libera memória RAM, limpa cache DNS, encerra apps pesados e ativa energia máxima", FontSize = 11, FontWeight = FontWeights.Medium, Foreground = SwissPalette.BrushPrimaryBg };
            bannerTexts.Children.Add(tbBannerTitle);
            bannerTexts.Children.Add(tbBannerSub);
            Grid.SetColumn(bannerTexts, 1);
            bannerGrid.Children.Add(bannerTexts);

            Border arrowBox = new Border { Width = 30, Height = 30, CornerRadius = new CornerRadius(0), Background = SwissPalette.BrushPrimaryBg, HorizontalAlignment = HorizontalAlignment.Right, VerticalAlignment = VerticalAlignment.Center };
            arrowBox.Child = CreateLucideIcon("M9 18l6-6-6-6", SwissPalette.Accent, 13, 2.4);
            Grid.SetColumn(arrowBox, 2);
            bannerGrid.Children.Add(arrowBox);

            bannerOpt.Child = bannerGrid;
            Grid.SetRow(bannerOpt, 1);
            dash.Children.Add(bannerOpt);

            // ROW 3: DEEP CLEAN & TOP PROCESSES
            Grid row3Grid = new Grid { Margin = new Thickness(0, 0, 0, 12) };
            row3Grid.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });
            row3Grid.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });

            Border cardClean = CreateModernCard(false);
            cardClean.Margin = new Thickness(0, 0, 6, 0);

            Grid cleanGrid = new Grid { Margin = new Thickness(16, 12, 16, 12) };
            cleanGrid.RowDefinitions.Add(new RowDefinition { Height = new GridLength(20) });
            cleanGrid.RowDefinitions.Add(new RowDefinition { Height = new GridLength(22) });
            cleanGrid.RowDefinitions.Add(new RowDefinition { Height = new GridLength(1, GridUnitType.Star) });

            cleanGrid.Children.Add(CreateSectionHeader("M22 12H2 M5.45 5.11L2 12v6a2 2 0 0 0 2 2h16a2 2 0 0 0 2-2v-6", "ARMAZENAMENTO & CACHES"));
            TextBlock tbCleanDesc = new TextBlock { Text = "Temporários, shaders AMD/NVIDIA/DirectX e resíduos órfãos.", FontSize = 10.5, Foreground = SwissPalette.BrushTextSecondary };
            Grid.SetRow(tbCleanDesc, 1);
            cleanGrid.Children.Add(tbCleanDesc);

            Grid cleanLower = new Grid { VerticalAlignment = VerticalAlignment.Bottom };
            cleanLower.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });
            cleanLower.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });

            StackPanel cleanStat = new StackPanel();
            txtCleanSize = new TextBlock { Text = "Analisando...", FontFamily = SwissPalette.FontMono, FontSize = 23, FontWeight = FontWeights.Bold, Foreground = SwissPalette.BrushTextPrimary };
            cleanStat.Children.Add(txtCleanSize);
            cleanStat.Children.Add(new TextBlock { Text = "recuperáveis agora", FontSize = 10.5, Foreground = SwissPalette.BrushTextMuted });
            Grid.SetColumn(cleanStat, 0);
            cleanLower.Children.Add(cleanStat);

            btnCleanFiles = CreateSecondarySwissButton("LIMPAR ›", 32, delegate { SwitchView(3); }, true);
            btnCleanFiles.VerticalAlignment = VerticalAlignment.Bottom;
            Grid.SetColumn(btnCleanFiles, 1);
            cleanLower.Children.Add(btnCleanFiles);

            Grid.SetRow(cleanLower, 2);
            cleanGrid.Children.Add(cleanLower);
            cardClean.Child = cleanGrid;
            Grid.SetColumn(cardClean, 0);
            row3Grid.Children.Add(cardClean);

            // Top Real Processes
            Border cardProcs = CreateModernCard(false);
            cardProcs.Margin = new Thickness(6, 0, 0, 0);

            Grid procGrid = new Grid { Margin = new Thickness(16, 12, 16, 12) };
            procGrid.RowDefinitions.Add(new RowDefinition { Height = new GridLength(22) });
            procGrid.RowDefinitions.Add(new RowDefinition { Height = new GridLength(1, GridUnitType.Star) });
            procGrid.RowDefinitions.Add(new RowDefinition { Height = new GridLength(18) });

            procGrid.Children.Add(CreateSectionHeader("M12 2L2 7l10 5 10-5-10-5z M2 17l10 5 10-5 M2 12l10 5 10-5", "MAIOR CONSUMO DE MEMÓRIA"));
            panelProcessesDash = new StackPanel { VerticalAlignment = VerticalAlignment.Center };
            Grid.SetRow(panelProcessesDash, 1);
            procGrid.Children.Add(panelProcessesDash);

            TextBlock linkProcs = new TextBlock { Text = "GERENCIAR PROCESSOS ›", FontFamily = SwissPalette.FontMono, Foreground = SwissPalette.BrushAccent, FontSize = 10, FontWeight = FontWeights.Bold, HorizontalAlignment = HorizontalAlignment.Right, VerticalAlignment = VerticalAlignment.Bottom, Cursor = Cursors.Hand };
            linkProcs.MouseLeftButtonDown += delegate(object s, MouseButtonEventArgs e) { e.Handled = true; SwitchView(5); };
            Grid.SetRow(linkProcs, 2);
            procGrid.Children.Add(linkProcs);

            cardProcs.Child = procGrid;
            Grid.SetColumn(cardProcs, 1);
            row3Grid.Children.Add(cardProcs);

            Grid.SetRow(row3Grid, 2);
            dash.Children.Add(row3Grid);

            // ROW 4: SWISS TELEMETRY CHART & INSIGHTS
            Grid row4Grid = new Grid();
            row4Grid.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });
            row4Grid.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });

            Border cardGraph = CreateModernCard(false);
            cardGraph.Margin = new Thickness(0, 0, 6, 0);

            Grid histGrid = new Grid { Margin = new Thickness(16, 12, 16, 12) };
            histGrid.RowDefinitions.Add(new RowDefinition { Height = new GridLength(24) });
            histGrid.RowDefinitions.Add(new RowDefinition { Height = new GridLength(1, GridUnitType.Star) });

            Grid histHeader = new Grid();
            histHeader.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });
            histHeader.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });

            histHeader.Children.Add(CreateSectionHeader("M22 12h-4l-3 9L9 3l-3 9H2", "ATIVIDADE CPU & RAM"));

            StackPanel legendStack = new StackPanel { Orientation = Orientation.Horizontal, VerticalAlignment = VerticalAlignment.Center };
            legendStack.Children.Add(new Rectangle { Width = 6, Height = 6, Fill = SwissPalette.BrushAccent, Margin = new Thickness(0, 0, 5, 0) });
            legendStack.Children.Add(new TextBlock { Text = "CPU", FontFamily = SwissPalette.FontMono, Foreground = SwissPalette.BrushTextPrimary, FontSize = 9.5, Margin = new Thickness(0, 0, 10, 0) });
            legendStack.Children.Add(new Rectangle { Width = 6, Height = 6, Fill = SwissPalette.BrushTextSecondary, Margin = new Thickness(0, 0, 5, 0) });
            legendStack.Children.Add(new TextBlock { Text = "RAM", FontFamily = SwissPalette.FontMono, Foreground = SwissPalette.BrushTextSecondary, FontSize = 9.5, Margin = new Thickness(0, 0, 10, 0) });

            Border pillTime = new Border { Background = SwissPalette.BrushSurfaceAlt, BorderBrush = SwissPalette.BrushBorderStrong, BorderThickness = new Thickness(1), CornerRadius = new CornerRadius(0), Padding = new Thickness(8, 2, 8, 2), Cursor = Cursors.Hand };
            txtTimePill = new TextBlock { Text = "AO VIVO", FontFamily = SwissPalette.FontMono, FontSize = 9, Foreground = SwissPalette.BrushAccent };
            pillTime.Child = txtTimePill;
            pillTime.MouseLeftButtonDown += delegate(object s, MouseButtonEventArgs e) {
                e.Handled = true;
                timeRangeMode = (timeRangeMode + 1) % 2;
                txtTimePill.Text = timeRangeMode == 0 ? "AO VIVO" : "RECENTE";
                RedrawHistoryChart();
            };
            legendStack.Children.Add(pillTime);
            Grid.SetColumn(legendStack, 1);
            histHeader.Children.Add(legendStack);

            Grid.SetRow(histHeader, 0);
            histGrid.Children.Add(histHeader);

            canvasHistory = new Canvas { ClipToBounds = true, Margin = new Thickness(0, 8, 0, 0), Background = SwissPalette.CreateGridBrush(28, 22, false) };
            pathHistoryRamArea = new System.Windows.Shapes.Path { Fill = new LinearGradientBrush(Color.FromArgb(30, 143, 168, 160), Color.FromArgb(0, 143, 168, 160), 90.0) };
            pathHistoryCpuArea = new System.Windows.Shapes.Path { Fill = new LinearGradientBrush(Color.FromArgb(46, 0, 229, 153), Color.FromArgb(0, 0, 229, 153), 90.0) };
            pathHistoryRamLine = new System.Windows.Shapes.Path { Stroke = SwissPalette.BrushTextSecondary, StrokeThickness = 1.5 };
            pathHistoryCpuLine = new System.Windows.Shapes.Path { Stroke = SwissPalette.BrushAccent, StrokeThickness = 2.0 };

            canvasHistory.Children.Add(pathHistoryRamArea);
            canvasHistory.Children.Add(pathHistoryRamLine);
            canvasHistory.Children.Add(pathHistoryCpuArea);
            canvasHistory.Children.Add(pathHistoryCpuLine);
            canvasHistory.SizeChanged += delegate { RedrawHistoryChart(); };

            Grid.SetRow(canvasHistory, 1);
            histGrid.Children.Add(canvasHistory);
            cardGraph.Child = histGrid;
            Grid.SetColumn(cardGraph, 0);
            row4Grid.Children.Add(cardGraph);

            // Smart Insights Card
            Border cardTips = CreateModernCard(false);
            cardTips.Margin = new Thickness(6, 0, 0, 0);

            Grid tipGrid = new Grid { Margin = new Thickness(16, 12, 16, 12) };
            tipGrid.RowDefinitions.Add(new RowDefinition { Height = new GridLength(22) });
            tipGrid.RowDefinitions.Add(new RowDefinition { Height = new GridLength(1, GridUnitType.Star) });
            tipGrid.RowDefinitions.Add(new RowDefinition { Height = new GridLength(20) });

            tipGrid.Children.Add(CreateSectionHeader("M12 2v4 M12 18v4 M4.93 4.93l2.83 2.83 M16.24 16.24l2.83 2.83 M2 12h4 M18 12h4 M4.93 19.07l2.83-2.83 M16.24 7.76l2.83-2.83", "RECOMENDAÇÕES DO SETUP"));

            Border tipBox = new Border
            {
                Background = SwissPalette.BrushPrimaryBg,
                BorderBrush = SwissPalette.BrushAccent,
                BorderThickness = new Thickness(2, 0, 0, 0),
                CornerRadius = new CornerRadius(0),
                Padding = new Thickness(13, 10, 13, 10),
                VerticalAlignment = VerticalAlignment.Center
            };
            txtTipMsg = new TextBlock { Text = tipsList[0], Foreground = SwissPalette.BrushTextPrimary, FontSize = 11.5, TextWrapping = TextWrapping.Wrap };
            tipBox.Child = txtTipMsg;
            Grid.SetRow(tipBox, 1);
            tipGrid.Children.Add(tipBox);

            Grid tipFoot = new Grid();
            tipFoot.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });
            tipFoot.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });

            TextBlock linkCs2 = new TextBlock { Text = "CONFIGURAR CS2 ›", FontFamily = SwissPalette.FontMono, Foreground = SwissPalette.BrushAccent, FontSize = 10, FontWeight = FontWeights.Bold, VerticalAlignment = VerticalAlignment.Bottom, Cursor = Cursors.Hand };
            linkCs2.MouseLeftButtonDown += delegate(object s, MouseButtonEventArgs e) { e.Handled = true; SwitchView(2); SwitchGamesSubTab(2); };
            Grid.SetColumn(linkCs2, 0);
            tipFoot.Children.Add(linkCs2);

            TextBlock linkTips = new TextBlock { Text = "PRÓXIMA DICA ›", FontFamily = SwissPalette.FontMono, Foreground = SwissPalette.BrushTextSecondary, FontSize = 10, FontWeight = FontWeights.Medium, HorizontalAlignment = HorizontalAlignment.Right, VerticalAlignment = VerticalAlignment.Bottom, Cursor = Cursors.Hand };
            linkTips.MouseLeftButtonDown += delegate(object s, MouseButtonEventArgs e) {
                e.Handled = true;
                tipIndex = (tipIndex + 1) % tipsList.Length;
                txtTipMsg.Text = tipsList[tipIndex];
            };
            Grid.SetColumn(linkTips, 1);
            tipFoot.Children.Add(linkTips);

            Grid.SetRow(tipFoot, 2);
            tipGrid.Children.Add(tipFoot);
            cardTips.Child = tipGrid;
            Grid.SetColumn(cardTips, 1);
            row4Grid.Children.Add(cardTips);

            Grid.SetRow(row4Grid, 3);
            dash.Children.Add(row4Grid);

            viewPanels.Add(dash);
            return dash;
        }

        // ================= NEON / SWISS UI HELPERS =================
        private static StackPanel CreateSectionHeader(string lucidePath, string title)
        {
            StackPanel sp = new StackPanel { Orientation = Orientation.Horizontal, VerticalAlignment = VerticalAlignment.Center };
            System.Windows.Shapes.Path ico = CreateLucideIcon(lucidePath, SwissPalette.Accent, 13, 1.8);
            ico.Margin = new Thickness(0, 0, 7, 0);
            sp.Children.Add(ico);
            sp.Children.Add(new TextBlock
            {
                Text = title,
                FontFamily = SwissPalette.FontMono,
                FontWeight = FontWeights.Bold,
                FontSize = 10.5,
                Foreground = SwissPalette.BrushTextMuted,
                VerticalAlignment = VerticalAlignment.Center
            });
            return sp;
        }

        private static Border CreateLucideIconBadge(string lucidePath, bool accentHighlight)
        {
            Border b = new Border
            {
                Width = 30,
                Height = 30,
                CornerRadius = new CornerRadius(2),
                Background = accentHighlight ? SwissPalette.BrushAccentTint : SwissPalette.BrushSurfaceAlt,
                BorderBrush = accentHighlight ? SwissPalette.BrushAccentBorder : SwissPalette.BrushBorderHairline,
                BorderThickness = new Thickness(1),
                VerticalAlignment = VerticalAlignment.Center,
                Margin = new Thickness(0, 0, 12, 0)
            };
            b.Child = CreateLucideIcon(lucidePath, SwissPalette.Accent, 14, 1.8);
            return b;
        }

        private static System.Windows.Shapes.Path CreateLucideIcon(string pathData, Color color, double size, double strokeWidth = 1.8)
        {
            return new System.Windows.Shapes.Path
            {
                Data = Geometry.Parse(pathData),
                Stroke = new SolidColorBrush(color),
                StrokeThickness = strokeWidth,
                StrokeStartLineCap = PenLineCap.Round,
                StrokeEndLineCap = PenLineCap.Round,
                StrokeLineJoin = PenLineJoin.Round,
                Width = size,
                Height = size,
                Stretch = Stretch.Uniform,
                VerticalAlignment = VerticalAlignment.Center,
                HorizontalAlignment = HorizontalAlignment.Center
            };
        }

        private Border CreateModernCard(bool elevated)
        {
            return new Border
            {
                Background = elevated ? new SolidColorBrush(Color.FromArgb(242, 10, 31, 26)) : new SolidColorBrush(Color.FromArgb(238, 5, 22, 18)),
                BorderBrush = elevated ? SwissPalette.BrushBorderStrong : SwissPalette.BrushBorderHairline,
                BorderThickness = new Thickness(1),
                CornerRadius = new CornerRadius(2)
            };
        }

        private Border CreateSwissRowBorder()
        {
            return new Border
            {
                Background = new SolidColorBrush(Color.FromArgb(230, 0, 15, 12)),
                BorderBrush = SwissPalette.BrushBorderHairline,
                BorderThickness = new Thickness(1),
                CornerRadius = new CornerRadius(2),
                Padding = new Thickness(14, 10, 14, 10),
                Margin = new Thickness(0, 3, 6, 4)
            };
        }

        private Button CreateWinButton(string lucidePath, RoutedEventHandler handler)
        {
            Button btn = new Button
            {
                Content = CreateLucideIcon(lucidePath, SwissPalette.TextSecondary, 11, 1.9),
                Width = 32,
                Height = 26,
                Background = Brushes.Transparent,
                Foreground = SwissPalette.BrushTextSecondary,
                BorderThickness = new Thickness(0),
                Cursor = Cursors.Hand,
                Margin = new Thickness(1, 0, 1, 0)
            };

            ControlTemplate tpl = new ControlTemplate(typeof(Button));
            FrameworkElementFactory bd = new FrameworkElementFactory(typeof(Border));
            bd.Name = "bd";
            bd.SetValue(Border.CornerRadiusProperty, new CornerRadius(2));
            bd.SetValue(Border.BackgroundProperty, Brushes.Transparent);
            FrameworkElementFactory cp = new FrameworkElementFactory(typeof(ContentPresenter));
            cp.SetValue(ContentPresenter.HorizontalAlignmentProperty, HorizontalAlignment.Center);
            cp.SetValue(ContentPresenter.VerticalAlignmentProperty, VerticalAlignment.Center);
            bd.AppendChild(cp);
            tpl.VisualTree = bd;

            Trigger over = new Trigger { Property = Button.IsMouseOverProperty, Value = true };
            over.Setters.Add(new Setter(Border.BackgroundProperty, SwissPalette.BrushSurfaceHover, "bd"));
            tpl.Triggers.Add(over);

            btn.Template = tpl;
            btn.Click += handler;
            return btn;
        }

        // Swiss Primary Action Button (#00FF00 solid crisp rectangle, #000F0C bold text)
        private Button CreatePrimarySwissButton(string text, int height, RoutedEventHandler handler)
        {
            Button btn = new Button
            {
                Content = text,
                Height = height,
                Foreground = SwissPalette.BrushPrimaryBg,
                FontFamily = SwissPalette.FontMono,
                FontWeight = FontWeights.Bold,
                FontSize = 11,
                Cursor = Cursors.Hand,
                BorderThickness = new Thickness(0),
                Background = Brushes.Transparent
            };

            ControlTemplate template = new ControlTemplate(typeof(Button));
            FrameworkElementFactory border = new FrameworkElementFactory(typeof(Border));
            border.Name = "border";
            border.SetValue(Border.CornerRadiusProperty, new CornerRadius(2));
            border.SetValue(Border.BackgroundProperty, SwissPalette.BrushAccent);
            border.SetValue(Border.PaddingProperty, new Thickness(16, 0, 16, 0));

            FrameworkElementFactory content = new FrameworkElementFactory(typeof(ContentPresenter));
            content.SetValue(ContentPresenter.HorizontalAlignmentProperty, HorizontalAlignment.Center);
            content.SetValue(ContentPresenter.VerticalAlignmentProperty, VerticalAlignment.Center);
            border.AppendChild(content);
            template.VisualTree = border;

            Trigger triggerOver = new Trigger { Property = Button.IsMouseOverProperty, Value = true };
            triggerOver.Setters.Add(new Setter(Border.BackgroundProperty, SwissPalette.BrushAccentHover, "border"));
            template.Triggers.Add(triggerOver);

            Trigger triggerPress = new Trigger { Property = Button.IsPressedProperty, Value = true };
            triggerPress.Setters.Add(new Setter(Border.BackgroundProperty, SwissPalette.BrushAccentDim, "border"));
            template.Triggers.Add(triggerPress);

            btn.Template = template;
            if (handler != null) btn.Click += handler;
            return btn;
        }

        // Swiss Secondary Architectural Button (#041814 / 1px hairline border, #00FF00 hover)
        private Button CreateSecondarySwissButton(string text, int height, RoutedEventHandler handler, bool emphasized)
        {
            Button btn = new Button
            {
                Content = text,
                Height = height,
                Foreground = emphasized ? SwissPalette.BrushAccent : SwissPalette.BrushTextPrimary,
                FontFamily = SwissPalette.FontMono,
                FontWeight = emphasized ? FontWeights.Bold : FontWeights.Medium,
                FontSize = 10.5,
                Cursor = Cursors.Hand,
                BorderThickness = new Thickness(0),
                Background = Brushes.Transparent
            };

            ControlTemplate template = new ControlTemplate(typeof(Button));
            FrameworkElementFactory border = new FrameworkElementFactory(typeof(Border));
            border.Name = "border";
            border.SetValue(Border.CornerRadiusProperty, new CornerRadius(2));
            border.SetValue(Border.BackgroundProperty, emphasized ? SwissPalette.BrushSurfaceAlt : SwissPalette.BrushSurface);
            border.SetValue(Border.BorderBrushProperty, emphasized ? SwissPalette.BrushAccent : SwissPalette.BrushBorderStrong);
            border.SetValue(Border.BorderThicknessProperty, new Thickness(1));
            border.SetValue(Border.PaddingProperty, new Thickness(14, 0, 14, 0));

            FrameworkElementFactory content = new FrameworkElementFactory(typeof(ContentPresenter));
            content.SetValue(ContentPresenter.HorizontalAlignmentProperty, HorizontalAlignment.Center);
            content.SetValue(ContentPresenter.VerticalAlignmentProperty, VerticalAlignment.Center);
            border.AppendChild(content);
            template.VisualTree = border;

            Trigger triggerOver = new Trigger { Property = Button.IsMouseOverProperty, Value = true };
            triggerOver.Setters.Add(new Setter(Border.BackgroundProperty, SwissPalette.BrushSurfaceHover, "border"));
            triggerOver.Setters.Add(new Setter(Border.BorderBrushProperty, SwissPalette.BrushAccent, "border"));
            template.Triggers.Add(triggerOver);

            Trigger triggerPress = new Trigger { Property = Button.IsPressedProperty, Value = true };
            triggerPress.Setters.Add(new Setter(Border.OpacityProperty, 0.78, "border"));
            template.Triggers.Add(triggerPress);

            btn.Template = template;
            if (handler != null) btn.Click += handler;
            return btn;
        }

        private Border CreateTimelineMetricCard(string title, string iconPath, out TextBlock txtVal, string defaultVal, out TextBlock txtSub, string defaultSub, out TextBlock txtDetail, string defaultDetail, out Canvas miniCanvas, out System.Windows.Shapes.Path miniLine, out System.Windows.Shapes.Path miniArea, Color lineColor)
        {
            Border b = new Border
            {
                Background = SwissPalette.BrushPrimaryBg,
                BorderBrush = SwissPalette.BrushBorderHairline,
                BorderThickness = new Thickness(1),
                CornerRadius = new CornerRadius(2),
                Padding = new Thickness(14, 10, 14, 10)
            };

            Grid g = new Grid();
            g.RowDefinitions.Add(new RowDefinition { Height = GridLength.Auto });
            g.RowDefinitions.Add(new RowDefinition { Height = GridLength.Auto });
            g.RowDefinitions.Add(new RowDefinition { Height = new GridLength(1, GridUnitType.Star) });
            g.RowDefinitions.Add(new RowDefinition { Height = GridLength.Auto });

            Grid topRow = new Grid();
            topRow.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });
            topRow.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });

            StackPanel head = new StackPanel { Orientation = Orientation.Horizontal, VerticalAlignment = VerticalAlignment.Center };
            System.Windows.Shapes.Path ico = CreateLucideIcon(iconPath, SwissPalette.Accent, 12, 1.8);
            ico.Margin = new Thickness(0, 0, 6, 0);
            head.Children.Add(ico);
            head.Children.Add(new TextBlock { Text = title, FontFamily = SwissPalette.FontMono, FontSize = 10, FontWeight = FontWeights.Bold, Foreground = SwissPalette.BrushTextMuted });
            Grid.SetColumn(head, 0);
            topRow.Children.Add(head);

            txtVal = new TextBlock { Text = defaultVal, FontFamily = SwissPalette.FontMono, FontSize = 18, FontWeight = FontWeights.Bold, Foreground = SwissPalette.BrushTextPrimary, VerticalAlignment = VerticalAlignment.Center };
            Grid.SetColumn(txtVal, 1);
            topRow.Children.Add(txtVal);

            Grid.SetRow(topRow, 0);
            g.Children.Add(topRow);

            txtSub = new TextBlock
            {
                Text = defaultSub,
                FontSize = 10,
                Foreground = SwissPalette.BrushTextSecondary,
                TextTrimming = TextTrimming.CharacterEllipsis,
                Margin = new Thickness(0, 2, 0, 6)
            };
            Grid.SetRow(txtSub, 1);
            g.Children.Add(txtSub);

            miniCanvas = new Canvas
            {
                Height = 28,
                ClipToBounds = true,
                Background = SwissPalette.CreateGridBrush(16, 18, false),
                VerticalAlignment = VerticalAlignment.Center
            };
            miniArea = new System.Windows.Shapes.Path
            {
                Fill = new LinearGradientBrush(Color.FromArgb(46, lineColor.R, lineColor.G, lineColor.B), Color.FromArgb(0, lineColor.R, lineColor.G, lineColor.B), 90.0)
            };
            miniLine = new System.Windows.Shapes.Path
            {
                Stroke = new SolidColorBrush(lineColor),
                StrokeThickness = 1.8,
                StrokeStartLineCap = PenLineCap.Round,
                StrokeEndLineCap = PenLineCap.Round
            };
            miniCanvas.Children.Add(miniArea);
            miniCanvas.Children.Add(miniLine);
            miniCanvas.SizeChanged += delegate { RedrawMiniTimelines(); };
            Grid.SetRow(miniCanvas, 2);
            g.Children.Add(miniCanvas);

            txtDetail = new TextBlock
            {
                Text = defaultDetail,
                FontFamily = SwissPalette.FontMono,
                FontSize = 9.5,
                Foreground = SwissPalette.BrushAccent,
                TextTrimming = TextTrimming.CharacterEllipsis,
                Margin = new Thickness(0, 6, 0, 0)
            };
            Grid.SetRow(txtDetail, 3);
            g.Children.Add(txtDetail);

            b.Child = g;
            return b;
        }

        private Border CreateProgressMetricCard(string title, string iconPath, out TextBlock txtVal, string defaultVal, out TextBlock txtSub, string defaultSub, out TextBlock txtDetail, string defaultDetail, out ProgressBar pb, Color barColor)
        {
            Border b = new Border
            {
                Background = SwissPalette.BrushPrimaryBg,
                BorderBrush = SwissPalette.BrushBorderHairline,
                BorderThickness = new Thickness(1),
                CornerRadius = new CornerRadius(2),
                Padding = new Thickness(14, 10, 14, 10)
            };

            Grid g = new Grid();
            g.RowDefinitions.Add(new RowDefinition { Height = GridLength.Auto });
            g.RowDefinitions.Add(new RowDefinition { Height = GridLength.Auto });
            g.RowDefinitions.Add(new RowDefinition { Height = new GridLength(1, GridUnitType.Star) });
            g.RowDefinitions.Add(new RowDefinition { Height = GridLength.Auto });

            Grid topRow = new Grid();
            topRow.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });
            topRow.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });

            StackPanel head = new StackPanel { Orientation = Orientation.Horizontal, VerticalAlignment = VerticalAlignment.Center };
            System.Windows.Shapes.Path ico = CreateLucideIcon(iconPath, SwissPalette.Accent, 12, 1.8);
            ico.Margin = new Thickness(0, 0, 6, 0);
            head.Children.Add(ico);
            head.Children.Add(new TextBlock { Text = title, FontFamily = SwissPalette.FontMono, FontSize = 10, FontWeight = FontWeights.Bold, Foreground = SwissPalette.BrushTextMuted });
            Grid.SetColumn(head, 0);
            topRow.Children.Add(head);

            txtVal = new TextBlock { Text = defaultVal, FontFamily = SwissPalette.FontMono, FontSize = 18, FontWeight = FontWeights.Bold, Foreground = SwissPalette.BrushTextPrimary, VerticalAlignment = VerticalAlignment.Center };
            Grid.SetColumn(txtVal, 1);
            topRow.Children.Add(txtVal);

            Grid.SetRow(topRow, 0);
            g.Children.Add(topRow);

            txtSub = new TextBlock
            {
                Text = defaultSub,
                FontSize = 10,
                Foreground = SwissPalette.BrushTextSecondary,
                TextTrimming = TextTrimming.CharacterEllipsis,
                Margin = new Thickness(0, 2, 0, 8)
            };
            Grid.SetRow(txtSub, 1);
            g.Children.Add(txtSub);

            pb = new ProgressBar
            {
                Height = 7,
                Maximum = 100,
                Value = 0,
                Background = SwissPalette.BrushBorderHairline,
                Foreground = new SolidColorBrush(barColor),
                BorderThickness = new Thickness(0),
                VerticalAlignment = VerticalAlignment.Center
            };
            Grid.SetRow(pb, 2);
            g.Children.Add(pb);

            txtDetail = new TextBlock
            {
                Text = defaultDetail,
                FontFamily = SwissPalette.FontMono,
                FontSize = 9.5,
                Foreground = SwissPalette.BrushAccent,
                TextTrimming = TextTrimming.CharacterEllipsis,
                Margin = new Thickness(0, 8, 0, 0)
            };
            Grid.SetRow(txtDetail, 3);
            g.Children.Add(txtDetail);

            b.Child = g;
            return b;
        }

        private void UpdateDashboardHardwareLabels()
        {
            if (hwProfile == null) return;
            if (txtCpuSub != null) txtCpuSub.Text = hwProfile.CpuName;
            if (txtRamSub != null)
            {
                txtRamSub.Text = hwProfile.RamSpeedMhz > 0
                    ? string.Format("{0} GB RAM • {1} MHz ({2}x)", hwProfile.RamTotalGb, hwProfile.RamSpeedMhz, Math.Max(1, hwProfile.RamModules))
                    : string.Format("{0} GB RAM Instalada", hwProfile.RamTotalGb);
            }
            if (txtDiskSub != null) txtDiskSub.Text = hwProfile.PrimaryDiskModel;
            if (txtGpuSub != null) txtGpuSub.Text = hwProfile.GpuName;
        }

        private static Point PolarToCartesian(double cx, double cy, double r, double angleDegrees)
        {
            double rad = (angleDegrees - 90.0) * Math.PI / 180.0;
            return new Point(cx + r * Math.Cos(rad), cy + r * Math.Sin(rad));
        }

        private static Geometry CreateArcGeometry(double cx, double cy, double r, double startAngle, double endAngle)
        {
            Point start = PolarToCartesian(cx, cy, r, startAngle);
            Point end = PolarToCartesian(cx, cy, r, endAngle);
            double diff = endAngle - startAngle;
            bool isLarge = diff > 180.0;

            PathGeometry geom = new PathGeometry();
            PathFigure fig = new PathFigure { StartPoint = start };
            fig.Segments.Add(new ArcSegment(end, new Size(r, r), 0, isLarge, SweepDirection.Clockwise, true));
            geom.Figures.Add(fig);
            return geom;
        }

        private void InitTimer()
        {
            timer = new DispatcherTimer { Interval = TimeSpan.FromSeconds(2.0) };
            timer.Tick += delegate { UpdateMetrics(); };
            timer.Start();
        }

        private void UpdateMetrics()
        {
            try
            {
                MEMORYSTATUSEX mem = new MEMORYSTATUSEX();
                int ramPercent = 36;
                double ramTotalGb = 0;
                double ramUsedGb = 0;
                double ramAvailGb = 0;
                if (GlobalMemoryStatusEx(mem))
                {
                    ramPercent = (int)mem.dwMemoryLoad;
                    ramTotalGb = (double)mem.ullTotalPhys / (1024.0 * 1024.0 * 1024.0);
                    ramAvailGb = (double)mem.ullAvailPhys / (1024.0 * 1024.0 * 1024.0);
                    ramUsedGb = Math.Max(0, ramTotalGb - ramAvailGb);
                }
                txtRamVal.Text = string.Format("{0}%", ramPercent);
                if (txtRamDetail != null && ramTotalGb > 0)
                    txtRamDetail.Text = string.Format("{0:F1} / {1:F1} GB ({2:F1} GB livre)", ramUsedGb, ramTotalGb, ramAvailGb);

                long idle, kernel, user;
                int cpuPercent = 12;
                if (GetSystemTimes(out idle, out kernel, out user))
                {
                    if (prevIdle != 0)
                    {
                        long usr = user - prevUser;
                        long ker = kernel - prevKernel;
                        long idl = idle - prevIdle;
                        long sys = usr + ker;
                        if (sys > 0)
                        {
                            double cpuVal = (double)(sys - idl) * 100.0 / (double)sys;
                            cpuPercent = Math.Max(1, Math.Min(99, (int)cpuVal));
                        }
                    }
                    prevIdle = idle;
                    prevKernel = kernel;
                    prevUser = user;
                }
                txtCpuVal.Text = string.Format("{0}%", cpuPercent);

                int diskPercent = 60;
                double diskTotalGb = 0;
                double diskUsedGb = 0;
                double diskFreeGb = 0;
                try
                {
                    DriveInfo cDrive = new DriveInfo("C");
                    if (cDrive.IsReady && cDrive.TotalSize > 0)
                    {
                        diskTotalGb = (double)cDrive.TotalSize / (1024.0 * 1024.0 * 1024.0);
                        diskFreeGb = (double)cDrive.AvailableFreeSpace / (1024.0 * 1024.0 * 1024.0);
                        diskUsedGb = Math.Max(0, diskTotalGb - diskFreeGb);
                        diskPercent = (int)((diskUsedGb / diskTotalGb) * 100.0);
                    }
                }
                catch { }
                txtDiskVal.Text = string.Format("{0}%", diskPercent);
                if (txtDiskDetail != null && diskTotalGb > 0)
                    txtDiskDetail.Text = string.Format("{0:F0} / {1:F0} GB ({2:F0} GB livres)", diskUsedGb, diskTotalGb, diskFreeGb);

                Process[] allProcs = Process.GetProcesses();
                int procCount = allProcs.Length;
                if (txtCpuDetail != null)
                {
                    double ghz = hwProfile != null && hwProfile.CpuMaxMhz > 0 ? hwProfile.CpuMaxMhz / 1000.0 : 0;
                    int cores = hwProfile != null ? hwProfile.CpuCores : Environment.ProcessorCount;
                    int threads = hwProfile != null ? hwProfile.CpuThreads : Environment.ProcessorCount;
                    txtCpuDetail.Text = ghz > 0
                        ? string.Format("{0}C/{1}T • {2:F2} GHz • {3} procs", cores, threads, ghz, procCount)
                        : string.Format("{0}C/{1}T • {2} processos", cores, threads, procCount);
                }

                int gpuPercent = liveTelemetry != null ? liveTelemetry.GpuPercent : 0;
                txtTempVal.Text = string.Format("{0}%", gpuPercent);
                if (txtGpuDetail != null)
                {
                    long vramUsed = liveTelemetry != null ? liveTelemetry.GpuVramUsedMb : 0;
                    long vramTot = hwProfile != null ? hwProfile.GpuVramMb : 0;
                    if (vramTot > 0)
                        txtGpuDetail.Text = string.Format("VRAM {0:F1} / {1:F1} GB • {2} Hz", vramUsed / 1024.0, vramTot / 1024.0, hwProfile.MonitorRefreshHz);
                    else
                        txtGpuDetail.Text = string.Format("VRAM {0} MB em uso", vramUsed);
                }

                int healthScore = Math.Max(65, Math.Min(99, 100 - (cpuPercent / 3) - (ramPercent / 4)));
                txtScorePercent.Text = string.Format("{0}%", healthScore);
                txtScoreStatus.Text = healthScore >= 88 ? "Excelente" : (healthScore >= 75 ? "Estável" : "Carga Elevada");
                double sweep = 135.0 + (270.0 * (healthScore / 100.0));
                arcProgress.Data = CreateArcGeometry(83, 83, 66, 135, sweep);

                if (pbRamDash != null) pbRamDash.Value = ramPercent;
                if (pbDiskDash != null) pbDiskDash.Value = diskPercent;

                cpuHistory.RemoveAt(0);
                cpuHistory.Add(cpuPercent);
                ramHistory.RemoveAt(0);
                ramHistory.Add(ramPercent);
                gpuHistory.RemoveAt(0);
                gpuHistory.Add(gpuPercent);

                RedrawMiniTimelines();
                RedrawHistoryChart();
                if (currentViewIndex == 0) RefreshProcessesDash(allProcs);
                UpdateHardwareMonitorView(cpuPercent, ramPercent, ramUsedGb, ramTotalGb, ramAvailGb, diskPercent, diskUsedGb, diskTotalGb, diskFreeGb, procCount, liveTelemetry);
                if (hudWindow != null && hudWindow.Visibility == Visibility.Visible)
                    hudWindow.UpdateTelemetry(cpuPercent, ramPercent, ramUsedGb, gpuPercent, liveTelemetry);
                CheckAutoBoostGames(allProcs);
                CheckCustomGameAffinities(allProcs);
                CheckThermalAlerts(liveTelemetry);

                // Sample GPU / Disk I/O / Network asynchronously without blocking the UI thread
                if (!isSamplingLiveTelemetry)
                {
                    isSamplingLiveTelemetry = true;
                    ThreadPool.QueueUserWorkItem(delegate {
                        try
                        {
                            LiveTelemetrySample s = SystemEngine.SampleLiveTelemetry();
                            Dispatcher.Invoke((Action)delegate {
                                liveTelemetry = s;
                            });
                        }
                        catch { }
                        finally { isSamplingLiveTelemetry = false; }
                    });
                }
            }
            catch { }
        }

        private void RedrawMiniTimelines()
        {
            if (canvasCpuMini != null && canvasCpuMini.ActualWidth >= 10 && canvasCpuMini.ActualHeight >= 10)
            {
                double w = canvasCpuMini.ActualWidth;
                double h = canvasCpuMini.ActualHeight;
                pathCpuMiniLine.Data = CreateSmoothWave(cpuHistory, w, h, false);
                pathCpuMiniArea.Data = CreateSmoothWave(cpuHistory, w, h, true);
            }
            if (canvasGpuMini != null && canvasGpuMini.ActualWidth >= 10 && canvasGpuMini.ActualHeight >= 10)
            {
                double w = canvasGpuMini.ActualWidth;
                double h = canvasGpuMini.ActualHeight;
                pathGpuMiniLine.Data = CreateSmoothWave(gpuHistory, w, h, false);
                pathGpuMiniArea.Data = CreateSmoothWave(gpuHistory, w, h, true);
            }
        }

        private void RedrawHistoryChart()
        {
            if (canvasHistory == null || canvasHistory.ActualWidth < 10 || canvasHistory.ActualHeight < 10) return;
            double w = canvasHistory.ActualWidth;
            double h = canvasHistory.ActualHeight;
            pathHistoryCpuLine.Data = CreateSmoothWave(cpuHistory, w, h, false);
            pathHistoryCpuArea.Data = CreateSmoothWave(cpuHistory, w, h, true);
            pathHistoryRamLine.Data = CreateSmoothWave(ramHistory, w, h, false);
            pathHistoryRamArea.Data = CreateSmoothWave(ramHistory, w, h, true);
        }

        private Geometry CreateSmoothWave(List<double> values, double w, double h, bool isArea)
        {
            PathGeometry geom = new PathGeometry();
            PathFigure fig = new PathFigure();
            int n = values.Count;
            double step = w / (n - 1);
            double firstY = h - (values[0] / 100.0 * (h - 8));

            if (isArea)
            {
                fig.StartPoint = new Point(0, h);
                fig.Segments.Add(new LineSegment(new Point(0, firstY), true));
            }
            else
            {
                fig.StartPoint = new Point(0, firstY);
            }

            for (int i = 1; i < n; i++)
            {
                double x = i * step;
                double y = h - (values[i] / 100.0 * (h - 8));
                fig.Segments.Add(new LineSegment(new Point(x, y), true));
            }

            if (isArea)
            {
                fig.Segments.Add(new LineSegment(new Point(w, h), true));
                fig.IsClosed = true;
            }
            geom.Figures.Add(fig);
            return geom;
        }

        private void RefreshProcessesDash(Process[] allProcs)
        {
            if (panelProcessesDash == null) return;
            panelProcessesDash.Children.Clear();

            Dictionary<string, long> memByName = new Dictionary<string, long>(StringComparer.OrdinalIgnoreCase);
            foreach (Process p in allProcs)
            {
                try
                {
                    if (p.WorkingSet64 < 20 * 1024 * 1024) continue;
                    string n = p.ProcessName;
                    if (n.Equals("Memory Compression", StringComparison.OrdinalIgnoreCase) || n.Equals("Idle", StringComparison.OrdinalIgnoreCase)) continue;
                    if (!memByName.ContainsKey(n)) memByName[n] = 0;
                    memByName[n] += p.WorkingSet64;
                }
                catch { }
            }

            List<KeyValuePair<string, long>> sorted = new List<KeyValuePair<string, long>>(memByName);
            sorted.Sort(delegate(KeyValuePair<string, long> a, KeyValuePair<string, long> b) {
                return b.Value.CompareTo(a.Value);
            });

            Color[] palette = new Color[] { SwissPalette.Accent, SwissPalette.TextPrimary, SwissPalette.TextSecondary };
            for (int i = 0; i < Math.Min(3, sorted.Count); i++)
            {
                long mb = sorted[i].Value / (1024 * 1024);
                panelProcessesDash.Children.Add(CreateProcessRow(sorted[i].Key, mb, palette[i]));
            }
        }

        private Grid CreateProcessRow(string name, long mb, Color barColor)
        {
            Grid g = new Grid { Margin = new Thickness(0, 4, 0, 4) };
            g.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(14) });
            g.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(120) });
            g.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });
            g.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(66) });

            Rectangle dot = new Rectangle { Width = 6, Height = 6, Fill = new SolidColorBrush(barColor), VerticalAlignment = VerticalAlignment.Center };
            Grid.SetColumn(dot, 0);
            g.Children.Add(dot);

            TextBlock tbName = new TextBlock { Text = name, Foreground = SwissPalette.BrushTextPrimary, FontSize = 11, FontWeight = FontWeights.Medium, VerticalAlignment = VerticalAlignment.Center, TextTrimming = TextTrimming.CharacterEllipsis };
            Grid.SetColumn(tbName, 1);
            g.Children.Add(tbName);

            ProgressBar bar = new ProgressBar { Height = 4, Maximum = 1500, Value = Math.Min(1500, mb), Background = SwissPalette.BrushBorderHairline, Foreground = new SolidColorBrush(barColor), BorderThickness = new Thickness(0), VerticalAlignment = VerticalAlignment.Center, Margin = new Thickness(6, 0, 10, 0) };
            Grid.SetColumn(bar, 2);
            g.Children.Add(bar);

            TextBlock tbVal = new TextBlock { Text = string.Format("{0} MB", mb), FontFamily = SwissPalette.FontMono, Foreground = SwissPalette.BrushTextSecondary, FontSize = 10, HorizontalAlignment = HorizontalAlignment.Right, VerticalAlignment = VerticalAlignment.Center };
            Grid.SetColumn(tbVal, 3);
            g.Children.Add(tbVal);

            return g;
        }

        private void ExecuteFullBoost(bool startCs2)
        {
            txtTopStatus.Text = "OTIMIZANDO...";
            dotTopStatus.Fill = SwissPalette.BrushTextMuted;
            tbBannerTitle.Text = "OTIMIZANDO SISTEMA...";
            tbBannerSub.Text = "Liberando RAM, renovando DNS e priorizando hardware...";

            ThreadPool.QueueUserWorkItem(delegate {
                if (appSettings.KillBloatOnBoost)
                {
                    List<string> targets = new List<string>(new string[] { "EpicGamesLauncher", "UnrealCEFSubProcess", "EADesktop", "EALocalHostSvc", "DubbingAI", "OneDrive" });
                    if (appSettings.CustomKillOnBoost != null)
                    {
                        foreach (string c in appSettings.CustomKillOnBoost)
                            if (!targets.Contains(c)) targets.Add(c);
                    }
                    foreach (string t in targets)
                    {
                        try
                        {
                            Process[] ps = Process.GetProcessesByName(t);
                            foreach (Process p in ps) try { p.Kill(); } catch { }
                        }
                        catch { }
                    }
                }

                if (appSettings.ClearRamOnBoost)
                {
                    try
                    {
                        Process[] allProcs = Process.GetProcesses();
                        foreach (Process p in allProcs) try { SystemEngine.EmptyWorkingSet(p.Handle); } catch { }
                        GC.Collect();
                        GC.WaitForPendingFinalizers();
                    }
                    catch { }
                }

                if (appSettings.FlushDnsOnBoost)
                {
                    SystemEngine.RunCommandSilent("ipconfig", "/flushdns", 2000);
                }

                if (appSettings.ForceHighPerfPowerPlan)
                {
                    SystemEngine.ActivateBestPowerPlan();
                    if (hwProfile == null || !hwProfile.IsHybridIntelCpu)
                        SystemEngine.SetCoreParkingDisabled(true);
                }

                if (startCs2)
                {
                    try { Process.Start("steam://rungameid/730"); } catch { }
                    if (appSettings.AutoBoostCs2Priority)
                    {
                        for (int i = 0; i < 20; i++)
                        {
                            Thread.Sleep(2000);
                            Process[] csPs = Process.GetProcessesByName("cs2");
                            if (csPs.Length > 0)
                            {
                                foreach (Process p in csPs) try { p.PriorityClass = ProcessPriorityClass.AboveNormal; } catch { }
                                break;
                            }
                        }
                    }
                }

                Dispatcher.Invoke((Action)delegate {
                    txtTopStatus.Text = SystemEngine.IsAdministrator() ? "SISTEMA OTIMIZADO // ADMIN" : "SISTEMA OTIMIZADO";
                    dotTopStatus.Fill = SwissPalette.BrushAccent;
                    txtFooterTime.Text = string.Format("ÚLTIMA OTIMIZAÇÃO // {0}", DateTime.Now.ToString("HH:mm"));
                    tbBannerTitle.Text = "SISTEMA OTIMIZADO";
                    tbBannerSub.Text = "Memória liberada, DNS renovado e hardware em alto desempenho.";

                    ShowToast(startCs2 ? "CS2 Iniciado" : "Otimização Concluída",
                        startCs2 ? "Prioridade aplicada e plano de energia ativo." : "RAM liberada, DNS renovado e CPU priorizada.", true);

                    UpdateMetrics();

                    DispatcherTimer resetBanner = new DispatcherTimer { Interval = TimeSpan.FromSeconds(3.5) };
                    resetBanner.Tick += delegate {
                        tbBannerTitle.Text = "OTIMIZAR AGORA";
                        tbBannerSub.Text = "Libera memória RAM, limpa cache DNS, encerra apps pesados e ativa energia máxima";
                        resetBanner.Stop();
                    };
                    resetBanner.Start();
                });
            });
        }

        [STAThread]
        public static void Main()
        {
            bool createdNew;
            using (Mutex instanceMutex = new Mutex(true, @"Local\Framex_SingleInstance_Mutex", out createdNew))
            {
                if (!createdNew)
                {
                    try
                    {
                        using (EventWaitHandle activateEv = EventWaitHandle.OpenExisting(@"Local\Framex_Activate_Event"))
                        {
                            activateEv.Set();
                        }
                    }
                    catch { }
                    return;
                }

                using (EventWaitHandle activateEvent = new EventWaitHandle(false, EventResetMode.AutoReset, @"Local\Framex_Activate_Event"))
                {
                    Application app = new Application();
                    MainWindow win = new MainWindow();

                    bool shuttingDown = false;
                    Thread listener = new Thread(delegate() {
                        while (!shuttingDown)
                        {
                            try
                            {
                                if (activateEvent.WaitOne())
                                {
                                    if (shuttingDown) break;
                                    win.RestoreFromTray();
                                }
                            }
                            catch { break; }
                        }
                    });
                    listener.IsBackground = true;
                    listener.Start();

                    app.Run(win);
                    shuttingDown = true;
                    try { activateEvent.Set(); } catch { }
                }
            }
        }
    }

    // ================= MINI HUD FLUTUANTE (NEON ALWAYS-ON-TOP WIDGET) =================
    public class HudOverlayWindow : Window
    {
        private TextBlock txtCpu;
        private TextBlock txtCpuTemp;
        private TextBlock txtGpu;
        private TextBlock txtGpuTemp;
        private TextBlock txtRam;
        private TextBlock txtPing;
        private TextBlock txtNet;
        private Action onQuickBoost;
        private Action onOpenMain;
        private Action onHidden;

        public HudOverlayWindow(Action quickBoostCallback, Action openMainCallback, Action hiddenCallback)
        {
            onQuickBoost = quickBoostCallback;
            onOpenMain = openMainCallback;
            onHidden = hiddenCallback;

            this.Title = "Framex — Mini HUD";
            this.WindowStyle = WindowStyle.None;
            this.AllowsTransparency = true;
            this.Background = Brushes.Transparent;
            this.Topmost = true;
            this.ShowInTaskbar = false;
            this.ResizeMode = ResizeMode.NoResize;
            this.SizeToContent = SizeToContent.WidthAndHeight;
            this.Top = 10;

            Border shell = new Border
            {
                Background = new SolidColorBrush(Color.FromArgb(238, 0, 15, 12)),
                BorderBrush = SwissPalette.BrushAccentBorder,
                BorderThickness = new Thickness(2, 1, 1, 1),
                CornerRadius = new CornerRadius(2)
            };

            Border gridOverlay = new Border
            {
                Background = SwissPalette.CreateGridBrush(16, 18, false),
                Padding = new Thickness(10, 6, 8, 6)
            };

            StackPanel row = new StackPanel { Orientation = Orientation.Horizontal, VerticalAlignment = VerticalAlignment.Center };

            // Brand bolt mark (double-click restores main window)
            Border boltBox = new Border
            {
                Width = 20,
                Height = 20,
                CornerRadius = new CornerRadius(1),
                Background = SwissPalette.BrushAccent,
                Margin = new Thickness(0, 0, 10, 0),
                Cursor = Cursors.SizeAll,
                ToolTip = "Arraste para mover • Duplo clique para abrir o Framex"
            };
            boltBox.Child = CreateHudIcon("M13 2L3 14h9l-1 8 10-12h-9l1-8z", SwissPalette.PrimaryBg, 11, 2.2);
            row.Children.Add(boltBox);

            // CPU segment
            row.Children.Add(CreateHudSegment("M4 4h16v16H4z M9 9h6v6H9z", "CPU", out txtCpu, "0%", out txtCpuTemp));
            txtCpuTemp.Text = "• --°C";
            txtCpuTemp.Foreground = SwissPalette.BrushTextMuted;
            txtCpuTemp.Visibility = Visibility.Visible;
            row.Children.Add(CreateHudDivider());

            // GPU segment
            row.Children.Add(CreateHudSegment("M2 3h20v14H2z M8 21h8 M12 17v4", "GPU", out txtGpu, "0%", out txtGpuTemp));
            txtGpuTemp.Text = "• --°C";
            txtGpuTemp.Foreground = SwissPalette.BrushTextMuted;
            txtGpuTemp.Visibility = Visibility.Visible;
            row.Children.Add(CreateHudDivider());

            // RAM segment
            TextBlock dummyRamTemp;
            row.Children.Add(CreateHudSegment("M6 2v20 M18 2v20 M2 6h20 M2 18h20", "RAM", out txtRam, "0%", out dummyRamTemp));
            dummyRamTemp.Visibility = Visibility.Collapsed;
            row.Children.Add(CreateHudDivider());

            // Live Ping segment
            TextBlock dummyPingTemp;
            row.Children.Add(CreateHudSegment("M22 12h-4l-3 9L9 3l-3 9H2", "PING", out txtPing, "--", out dummyPingTemp));
            dummyPingTemp.Visibility = Visibility.Collapsed;
            row.Children.Add(CreateHudDivider());

            // Network segment
            TextBlock dummyNetTemp;
            row.Children.Add(CreateHudSegment("M5 12.55a11 11 0 0 1 14.08 0 M8.53 16.11a6 6 0 0 1 6.95 0 M12 20h.01", "NET", out txtNet, "0K", out dummyNetTemp));
            dummyNetTemp.Visibility = Visibility.Collapsed;
            row.Children.Add(CreateHudDivider());

            // Quick Boost mini button
            Button btnBoost = CreateHudActionBtn("M13 2L3 14h9l-1 8 10-12h-9l1-8z", SwissPalette.Accent, "Super Boost rápido", delegate {
                if (onQuickBoost != null) onQuickBoost();
            });
            btnBoost.Margin = new Thickness(0, 0, 4, 0);
            row.Children.Add(btnBoost);

            // Hide HUD mini button
            Button btnClose = CreateHudActionBtn("M18 6L6 18 M6 6l12 12", SwissPalette.TextSecondary, "Ocultar Mini HUD", delegate {
                this.Hide();
                if (onHidden != null) onHidden();
            });
            row.Children.Add(btnClose);

            gridOverlay.Child = row;
            shell.Child = gridOverlay;
            this.Content = shell;

            this.MouseLeftButtonDown += delegate(object s, MouseButtonEventArgs e) {
                DependencyObject src = e.OriginalSource as DependencyObject;
                while (src != null)
                {
                    if (src is ButtonBase) return;
                    src = VisualTreeHelper.GetParent(src);
                }
                if (e.ClickCount == 2)
                {
                    if (onOpenMain != null) onOpenMain();
                    return;
                }
                if (e.ButtonState == MouseButtonState.Pressed)
                {
                    try { this.DragMove(); } catch { }
                }
            };

            this.Loaded += delegate {
                this.Left = Math.Max(10, (SystemParameters.PrimaryScreenWidth - this.ActualWidth) / 2.0);
            };
        }

        private static System.Windows.Shapes.Path CreateHudIcon(string pathData, Color color, double size, double strokeWidth)
        {
            return new System.Windows.Shapes.Path
            {
                Data = Geometry.Parse(pathData),
                Stroke = new SolidColorBrush(color),
                StrokeThickness = strokeWidth,
                StrokeStartLineCap = PenLineCap.Round,
                StrokeEndLineCap = PenLineCap.Round,
                StrokeLineJoin = PenLineJoin.Round,
                Width = size,
                Height = size,
                Stretch = Stretch.Uniform,
                VerticalAlignment = VerticalAlignment.Center,
                HorizontalAlignment = HorizontalAlignment.Center
            };
        }

        private static StackPanel CreateHudSegment(string iconPath, string label, out TextBlock valTxt, string defVal, out TextBlock tempTxt)
        {
            StackPanel sp = new StackPanel { Orientation = Orientation.Horizontal, VerticalAlignment = VerticalAlignment.Center };
            System.Windows.Shapes.Path ico = CreateHudIcon(iconPath, SwissPalette.Accent, 11, 1.8);
            ico.Margin = new Thickness(0, 0, 5, 0);
            sp.Children.Add(ico);
            sp.Children.Add(new TextBlock { Text = label, FontFamily = SwissPalette.FontMono, FontSize = 9.5, FontWeight = FontWeights.Bold, Foreground = SwissPalette.BrushTextMuted, VerticalAlignment = VerticalAlignment.Center, Margin = new Thickness(0, 0, 5, 0) });
            valTxt = new TextBlock { Text = defVal, FontFamily = SwissPalette.FontMono, FontSize = 11, FontWeight = FontWeights.Bold, Foreground = SwissPalette.BrushTextPrimary, VerticalAlignment = VerticalAlignment.Center };
            sp.Children.Add(valTxt);
            tempTxt = new TextBlock { Text = "", FontFamily = SwissPalette.FontMono, FontSize = 10, FontWeight = FontWeights.Bold, Foreground = SwissPalette.BrushAccent, VerticalAlignment = VerticalAlignment.Center, Margin = new Thickness(5, 0, 0, 0), Visibility = Visibility.Collapsed };
            sp.Children.Add(tempTxt);
            return sp;
        }

        private static Border CreateHudDivider()
        {
            return new Border { Width = 1, Height = 16, Background = SwissPalette.BrushBorderHairline, Margin = new Thickness(10, 0, 10, 0), VerticalAlignment = VerticalAlignment.Center };
        }

        private static Button CreateHudActionBtn(string iconPath, Color icoColor, string tip, RoutedEventHandler handler)
        {
            Button btn = new Button
            {
                Content = CreateHudIcon(iconPath, icoColor, 11, 2.0),
                Width = 22,
                Height = 20,
                Background = Brushes.Transparent,
                BorderThickness = new Thickness(0),
                Cursor = Cursors.Hand,
                ToolTip = tip
            };
            ControlTemplate tpl = new ControlTemplate(typeof(Button));
            FrameworkElementFactory bd = new FrameworkElementFactory(typeof(Border));
            bd.Name = "bd";
            bd.SetValue(Border.CornerRadiusProperty, new CornerRadius(2));
            bd.SetValue(Border.BackgroundProperty, Brushes.Transparent);
            FrameworkElementFactory cp = new FrameworkElementFactory(typeof(ContentPresenter));
            cp.SetValue(ContentPresenter.HorizontalAlignmentProperty, HorizontalAlignment.Center);
            cp.SetValue(ContentPresenter.VerticalAlignmentProperty, VerticalAlignment.Center);
            bd.AppendChild(cp);
            tpl.VisualTree = bd;

            Trigger over = new Trigger { Property = Button.IsMouseOverProperty, Value = true };
            over.Setters.Add(new Setter(Border.BackgroundProperty, SwissPalette.BrushSurfaceHover, "bd"));
            tpl.Triggers.Add(over);

            btn.Template = tpl;
            btn.Click += handler;
            return btn;
        }

        public void UpdateTelemetry(int cpuPct, int ramPct, double ramUsedGb, int gpuPct, LiveTelemetrySample sample)
        {
            txtCpu.Text = string.Format("{0}%", cpuPct);
            txtGpu.Text = string.Format("{0}%", gpuPct);
            txtRam.Text = ramUsedGb > 0 ? string.Format("{0}% ({1:F1}G)", ramPct, ramUsedGb) : string.Format("{0}%", ramPct);

            if (sample != null)
            {
                ApplyMiniTemp(txtCpuTemp, sample.CpuTempC);
                ApplyMiniTemp(txtGpuTemp, sample.GpuTempC);
                if (txtPing != null)
                {
                    if (sample.LivePingMs >= 0)
                    {
                        txtPing.Text = string.Format("{0}ms", sample.LivePingMs);
                        txtPing.Foreground = sample.LivePingMs >= 130
                            ? new SolidColorBrush(Color.FromRgb(239, 68, 68))
                            : (sample.LivePingMs >= 70 ? new SolidColorBrush(Color.FromRgb(245, 158, 11)) : SwissPalette.BrushAccent);
                    }
                    else
                    {
                        txtPing.Text = "--";
                        txtPing.Foreground = SwissPalette.BrushTextMuted;
                    }
                }
                string dStr = sample.NetDownKbps >= 1024 ? string.Format("{0:F1}M", sample.NetDownKbps / 1024.0) : string.Format("{0:F0}K", sample.NetDownKbps);
                string uStr = sample.NetUpKbps >= 1024 ? string.Format("{0:F1}M", sample.NetUpKbps / 1024.0) : string.Format("{0:F0}K", sample.NetUpKbps);
                txtNet.Text = string.Format("↓{0} ↑{1}", dStr, uStr);
            }
        }

        private static void ApplyMiniTemp(TextBlock tb, double tempC)
        {
            tb.Visibility = Visibility.Visible;
            if (tempC <= 0)
            {
                tb.Text = "• --°C";
                tb.Foreground = SwissPalette.BrushTextMuted;
                tb.ToolTip = "Sensor de temperatura indisponível sem driver/bridge (ex: LibreHardwareMonitor ou OpenHardwareMonitor).";
                return;
            }
            tb.ToolTip = null;
            tb.Text = string.Format("• {0:F0}°C", tempC);
            tb.Foreground = tempC >= 83
                ? new SolidColorBrush(Color.FromRgb(239, 68, 68))
                : (tempC >= 70 ? new SolidColorBrush(Color.FromRgb(245, 158, 11)) : SwissPalette.BrushAccent);
        }
    }
}
