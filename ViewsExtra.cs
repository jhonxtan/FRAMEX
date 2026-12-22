using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Text;
using System.Threading;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Media;
using Microsoft.Win32;

namespace GameBoosterPro
{
    public partial class MainWindow : Window
    {
        // View 1: Windows Optimizer elements (3-State Switch: 0=OFF, 1=PADRÃO, 2=OTIMIZADO)
        private Dictionary<string, Border[]> winTweakSwitches = new Dictionary<string, Border[]>();
        private Dictionary<string, int> winTweakModes = new Dictionary<string, int>();

        // View 2: Game Optimizer, FPS Pro Presets & CS2 Pro Sub-tabs
        private StackPanel panelDetectedGames;
        private TextBlock txtGameModeStatus;
        private TextBlock txtMmcssStatus;
        private TextBlock txtMouseStatus;
        private int gamesSubTab = 0;
        private Border tabBtnGamesMain;
        private Border tabBtnGamesFps;
        private Border tabBtnGamesCs2;
        private UIElement panelGamesMainWrap;
        private UIElement panelGamesFpsWrap;
        private UIElement panelGamesCs2Wrap;

        // FPS Pro Presets UI state
        private List<FpsGamePreset> fpsPresets = new List<FpsGamePreset>();
        private List<Border> fpsGameCards = new List<Border>();
        private int selectedFpsIndex = 0;
        private TextBlock txtFpsSelectedTitle;
        private TextBlock txtFpsSelectedPath;
        private TextBlock txtFpsLaunchTitle;
        private TextBlock txtFpsLaunchVal;
        private TextBlock txtFpsLaunchNote;
        private StackPanel panelFpsChecklist;

        // View 3: CS2 Pro Config elements
        private TextBox txtCs2Preview;
        private int selectedCs2Profile = 0;
        private List<Border> cs2ProfileCards = new List<Border>();
        private TextBlock txtCs2PathInfo;
        private TextBlock txtCs2LaunchTitle;
        private TextBlock txtCs2LaunchCmd;
        private TextBlock txtCs2LaunchNote;
        private StackPanel panelCs2VideoTips;
        private TextBlock txtCs2VideoHeader;

        // View 4: Deep Clean elements
        private TextBlock txtDeepCleanTotal;
        private TextBlock txtDeepCleanSub;
        private ProgressBar pbDeepClean;
        private TextBlock txtDeepCleanStatus;
        private StackPanel panelTempItems;
        private StackPanel panelCacheItems;
        private StackPanel panelLeftoverItems;
        private TextBlock txtLeftoverHeader;
        private Dictionary<string, CheckBox> cleanCheckBoxes = new Dictionary<string, CheckBox>();
        private int cleanSubTab = 0;
        private List<Border> cleanTabButtons = new List<Border>();
        private List<UIElement> cleanTabPanels = new List<UIElement>();

        // View 5: Hardware Boost elements
        private StackPanel panelHardwareCards;
        private StackPanel panelPowerPlans;
        private Border bannerMonitorAlert;
        private TextBlock txtMonitorAlertDesc;
        private Button btnFixHzAlert;
        private TextBlock txtHwSubtitle;
        private CheckBox chkHwCoreParking;
        private TextBlock badgeHwCoreParking;
        private TextBlock descHwCoreParking;
        private CheckBox chkHwPcieOff;
        private TextBlock badgeHwPcieOff;
        private CheckBox chkHwMpoOff;
        private TextBlock badgeHwMpoOff;
        private CheckBox chkHwHags;
        private TextBlock badgeHwHags;
        private Button btnHwTrimAction;
        private TextBlock txtHwActionFeedback;
        private bool isUpdatingHwToggles = false;

        // View 6: Processes & Startup elements
        private StackPanel listProcessesFull;
        private StackPanel listStartupFull;
        private TextBox txtProcSearch;
        private int procSubTab = 0;
        private Border tabBtnProcs;
        private Border tabBtnStartup;
        private UIElement panelProcsWrap;
        private UIElement panelStartupWrap;

        // View 7: Hardware Monitor elements
        private TextBlock txtMonCpuName;
        private TextBlock txtMonCpuPct;
        private TextBlock txtMonCpuDetail;
        private ProgressBar pbMonCpu;

        private TextBlock txtMonRamName;
        private TextBlock txtMonRamPct;
        private TextBlock txtMonRamDetail;
        private ProgressBar pbMonRam;

        private TextBlock txtMonGpuName;
        private TextBlock txtMonGpuPct;
        private TextBlock txtMonGpuDetail;
        private ProgressBar pbMonGpu;

        private TextBlock txtMonIoName;
        private TextBlock txtMonDiskIo;
        private TextBlock txtMonNetIo;
        private ProgressBar pbMonDiskIo;

        private TextBlock txtTempCpu;
        private ProgressBar pbTempCpu;
        private TextBlock txtTempGpu;
        private ProgressBar pbTempGpu;
        private TextBlock txtTempDisk;
        private ProgressBar pbTempDisk;
        private TextBlock txtTempSys;
        private ProgressBar pbTempSys;

        private Canvas canvasMonChart;
        private System.Windows.Shapes.Path pathMonCpuLine;
        private System.Windows.Shapes.Path pathMonCpuArea;
        private System.Windows.Shapes.Path pathMonRamLine;
        private System.Windows.Shapes.Path pathMonGpuLine;
        private StackPanel panelMonDisks;
        private StackPanel panelDnsResults;
        private Button btnRunDnsBench;
        private StackPanel panelWatchdogList;
        private Button btnToggleWatchdog;
        private TextBlock txtWatchdogStatus;
        private TextBlock txtCoreIsoTopology;

        // View 8: Settings elements
        private CheckBox chkSetStartup;
        private CheckBox chkSetCs2Prio;
        private CheckBox chkSetPowerPlan;
        private CheckBox chkSetClearRam;
        private CheckBox chkSetFlushDns;
        private CheckBox chkSetKillBloat;
        private CheckBox chkSetTray;
        private CheckBox chkSetAutoGame;
        private CheckBox chkSetCoreIso;
        private CheckBox chkSetGameAffinity;
        private CheckBox chkSetWatchdog;
        private List<Border> thermalLimitBtns = new List<Border>();
        private int selectedThermalLimit = 85;
        private TextBlock txtUpdateStatus;
        private Button btnCheckUpdate;
        private Button btnDownloadUpdate;
        private string pendingUpdateUrl = SystemEngine.RepoReleasesUrl;

        // =========================================================================
        // VIEW 1: OTIMIZADOR DE WINDOWS (SWISS DARK)
        // =========================================================================
        private Grid BuildView1_WindowsOptimizer()
        {
            Grid view = new Grid();
            view.RowDefinitions.Add(new RowDefinition { Height = new GridLength(60) });
            view.RowDefinitions.Add(new RowDefinition { Height = new GridLength(1, GridUnitType.Star) });

            Grid head = new Grid();
            head.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });
            head.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });

            StackPanel spTitle = new StackPanel { VerticalAlignment = VerticalAlignment.Center };
            spTitle.Children.Add(new TextBlock { Text = "OTIMIZADOR DE WINDOWS", FontSize = 18, FontWeight = FontWeights.Bold, Foreground = SwissPalette.BrushTextPrimary });
            spTitle.Children.Add(new TextBlock { Text = "Reduza latência, telemetria e tarefas em segundo plano com precisão.", FontSize = 11, Foreground = SwissPalette.BrushTextSecondary, Margin = new Thickness(0, 2, 0, 0) });
            Grid.SetColumn(spTitle, 0);
            head.Children.Add(spTitle);

            StackPanel headBtns = new StackPanel { Orientation = Orientation.Horizontal, VerticalAlignment = VerticalAlignment.Center };
            if (!SystemEngine.IsAdministrator())
            {
                Button btnAdmin = CreateSecondarySwissButton("MODO ADMIN", 32, delegate {
                    if (SystemEngine.RestartAsAdmin()) this.Close();
                }, false);
                btnAdmin.Margin = new Thickness(0, 0, 8, 0);
                headBtns.Children.Add(btnAdmin);
            }
            Button btnLowEnd = CreateSecondarySwissButton("MODO PC FRACO", 32, delegate {
                ApplyLowEndPcPreset();
            }, true);
            btnLowEnd.Margin = new Thickness(0, 0, 8, 0);

            Button btnRestoreWin = CreateSecondarySwissButton("RESTAURAR PADRÃO", 32, delegate {
                ApplyAllWinTweaksMode(1);
            }, false);
            btnRestoreWin.Margin = new Thickness(0, 0, 8, 0);

            Button btnApplyWin = CreatePrimarySwissButton("OTIMIZAR TODOS", 32, delegate {
                ApplyAllWinTweaksMode(2);
            });

            headBtns.Children.Add(btnLowEnd);
            headBtns.Children.Add(btnRestoreWin);
            headBtns.Children.Add(btnApplyWin);
            Grid.SetColumn(headBtns, 1);
            head.Children.Add(headBtns);

            Grid.SetRow(head, 0);
            view.Children.Add(head);

            ScrollViewer scroller = new ScrollViewer { VerticalScrollBarVisibility = ScrollBarVisibility.Auto };
            StackPanel stack = new StackPanel { Margin = new Thickness(0, 4, 8, 10) };

            if (!SystemEngine.IsAdministrator())
            {
                Border warn = CreateModernCard(true);
                warn.BorderBrush = SwissPalette.BrushAccent;
                warn.BorderThickness = new Thickness(2, 1, 1, 1);
                warn.Padding = new Thickness(14, 10, 14, 10);
                warn.Margin = new Thickness(0, 0, 0, 10);
                warn.Child = new TextBlock
                {
                    Text = "Nota: Ajustes marcados com [Admin] (MMCSS, Rede avançada e MPO) requerem elevação. Clique em 'MODO ADMIN' para liberar todos os controles.",
                    Foreground = SwissPalette.BrushTextPrimary,
                    FontSize = 11,
                    TextWrapping = TextWrapping.Wrap
                };
                stack.Children.Add(warn);
            }

            AddWinTweakRow(stack, "gamemode", "M6 12h4 M8 10v4 M15 13h.01 M18 11h.01 M2 12a10 10 0 0 0 20 0c0-4.42-3-8-8-8H10c-5 0-8 3.58-8 8z", "Modo de Jogo do Windows", "Prioriza CPU e pausa processos secundários durante partidas.", false);
            AddWinTweakRow(stack, "gamedvr", "M16 16v1a2 2 0 0 1-2 2H3a2 2 0 0 1-2-2V7a2 2 0 0 1 2-2h2 M10.66 5H14a2 2 0 0 1 2 2v3.34l1 1L23 7v10 M1 1l22 22", "Desativar Xbox Game Bar & DVR", "Remove gravação oculta que consome GPU/VRAM e aumenta frametime.", false);
            AddWinTweakRow(stack, "bgapps", "M12 2L2 7l10 5 10-5-10-5z M2 17l10 5 10-5 M2 12l10 5 10-5", "Desativar Apps UWP em Segundo Plano", "Impede aplicativos da Microsoft Store de consumir recursos ocultos.", false);
            AddWinTweakRow(stack, "visuals", "M2 12s3-7 10-7 10 7 10 7-3 7-10 7-10-7-10-7z M12 9a3 3 0 1 0 0 6 3 3 0 0 0 0-6z", "Reduzir Transparência & Menu Rápido (10ms)", "Desativa efeitos acrílicos pesados do Windows e acelera menus.", false);
            AddWinTweakRow(stack, "telemetry", "M12 22s8-4 8-10V5l-8-3-8 3v7c0 6 8 10 8 10z M9 12l2 2 4-4", "Reduzir Telemetria & Anúncios", "Desativa ID de publicidade, sugestões e coleta diagnóstica.", false);
            AddWinTweakRow(stack, "mouse1to1", "M12 22a10 10 0 1 0 0-20 10 10 0 0 0 0 20z M12 16a4 4 0 1 0 0-8 4 4 0 0 0 0 8z M12 2v4 M12 18v4 M2 12h4 M18 12h4", "Precisão 1:1 de Mouse (Sem Aceleração)", "Remove curva de aceleração do ponteiro para mira consistente em FPS.", false);
            AddWinTweakRow(stack, "network", "M5 12.55a11 11 0 0 1 14.08 0 M1.42 9a16 16 0 0 1 21.16 0 M8.53 16.11a6 6 0 0 1 6.95 0 M12 20h.01", "Latência de Rede & DNS [Admin]", "Renova DNS, remove NetworkThrottlingIndex e P2P do Windows Update.", true);
            AddWinTweakRow(stack, "nagle", "M22 12h-4l-3 9L9 3l-3 9H2", "Desativar Algoritmo de Nagle (TCPNoDelay) [Admin]", "Define TcpAckFrequency=1 e TCPNoDelay=1 na placa de rede para menor latência em jogos FPS.", true);
            AddWinTweakRow(stack, "mmcss", "M4 4h16v16H4z M9 9h6v6H9z M9 1v3 M15 1v3 M9 20v3 M15 20v3 M20 9h3 M20 15h3 M1 9h3 M1 15h3", "Agendador MMCSS de Jogos [Admin]", "Define SystemResponsiveness=0 e GPU Priority=8 no kernel multimídia.", true);
            AddWinTweakRow(stack, "mpo", "M2 3h20v14H2z M8 21h8 M12 17v4", "Desativar MPO (Multi-Plane Overlay) [Admin]", "Recomendado para GPUs AMD e NVIDIA (elimina stutters em Alt+Tab e tela preta).", true);

            // Low-End PC Section Header
            StackPanel lowEndHead = CreateSectionHeader("M13 2L3 14h9l-1 8 10-12h-9l1-8z", "OTIMIZAÇÕES PARA PC FRACO (MENOS RAM, CPU & DISCO 100%)");
            lowEndHead.Margin = new Thickness(2, 14, 0, 6);
            stack.Children.Add(lowEndHead);

            AddWinTweakRow(stack, "animations", "M12 2v4 M12 18v4 M4.93 4.93l2.83 2.83 M16.24 16.24l2.83 2.83 M2 12h4 M18 12h4", "Desativar Animações & Sombras de Janela", "Remove animações ao minimizar/abrir janelas e sombras — alivia CPU e vídeo integrado.", false);
            AddWinTweakRow(stack, "widgets", "M3 3h7v7H3z M14 3h7v7h-7z M14 14h7v7h-7z M3 14h7v7H3z", "Desativar Widgets, Notícias & Edge Boost", "Evita carregamento constante do WebView2/Edge em segundo plano (economiza 200–500 MB RAM).", false);
            AddWinTweakRow(stack, "sysmain", "M22 12H2 M5.45 5.11L2 12v6a2 2 0 0 0 2 2h16a2 2 0 0 0 2-2v-6", "Desativar SysMain / Superfetch [Admin]", "Elimina picos de Disco em 100% e travamentos em HDs mecânicos ou PCs com 4–8 GB RAM.", true);
            AddWinTweakRow(stack, "wsearch", "M11 19a8 8 0 1 0 0-16 8 8 0 0 0 0 16z M21 21l-4.35-4.35", "Desativar Indexação Windows Search [Admin]", "Interrompe a indexação contínua de arquivos que consome CPU e disco em segundo plano.", true);
            AddWinTweakRow(stack, "win32prio", "M22 12h-4l-3 9L9 3l-3 9H2", "Prioridade para Janela Ativa (Win32Priority) [Admin]", "Otimiza o escalonador do Windows (0x26) para priorizar o jogo/app aberto em CPUs modestas.", true);
            AddWinTweakRow(stack, "hibernation", "M18.36 6.64a9 9 0 1 1-12.73 0 M12 2v10", "Desativar Hibernação (Liberar 3–8 GB) [Admin]", "Remove o arquivo oculto hiberfil.sys do Disco C: e reduz escritas desnecessárias no disco.", true);

            scroller.Content = stack;
            Grid.SetRow(scroller, 1);
            view.Children.Add(scroller);

            RefreshWinOptimizerStatus();
            viewPanels.Add(view);
            return view;
        }

        private void AddWinTweakRow(StackPanel parent, string id, string iconPath, string title, string desc, bool adminOnly)
        {
            string tweakId = id;
            bool requiresAdmin = adminOnly;

            Border card = CreateModernCard(false);
            card.Padding = new Thickness(15, 11, 15, 11);
            card.Margin = new Thickness(0, 3, 0, 5);

            Grid g = new Grid();
            g.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });
            g.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });
            g.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });

            Border icoBadge = CreateLucideIconBadge(iconPath, false);
            Grid.SetColumn(icoBadge, 0);
            g.Children.Add(icoBadge);

            StackPanel sp = new StackPanel { VerticalAlignment = VerticalAlignment.Center, Margin = new Thickness(0, 0, 14, 0) };
            sp.Children.Add(new TextBlock { Text = title, FontSize = 12.5, FontWeight = FontWeights.SemiBold, Foreground = SwissPalette.BrushTextPrimary });
            sp.Children.Add(new TextBlock { Text = desc, FontSize = 10.5, Foreground = SwissPalette.BrushTextSecondary, Margin = new Thickness(0, 2, 0, 0), TextWrapping = TextWrapping.Wrap });
            Grid.SetColumn(sp, 1);
            g.Children.Add(sp);

            // 3-State Segmented Switch: OFF | PADRÃO | OTIMIZADO
            Border swOuter = new Border
            {
                Background = SwissPalette.BrushPrimaryBg,
                BorderBrush = SwissPalette.BrushBorderHairline,
                BorderThickness = new Thickness(1),
                CornerRadius = new CornerRadius(2),
                Padding = new Thickness(2),
                VerticalAlignment = VerticalAlignment.Center,
                HorizontalAlignment = HorizontalAlignment.Right
            };
            StackPanel swRow = new StackPanel { Orientation = Orientation.Horizontal };
            string[] labels = new string[] { "OFF", "PADRÃO", "OTIMIZADO" };
            Border[] segs = new Border[3];

            for (int m = 0; m < 3; m++)
            {
                int targetMode = m;
                Border seg = new Border
                {
                    CornerRadius = new CornerRadius(1),
                    Padding = new Thickness(9, 5, 9, 5),
                    Cursor = Cursors.Hand,
                    Background = Brushes.Transparent
                };
                seg.Child = new TextBlock
                {
                    Text = labels[m],
                    FontFamily = SwissPalette.FontMono,
                    FontSize = 9.5,
                    FontWeight = FontWeights.Bold,
                    Foreground = SwissPalette.BrushTextMuted
                };
                seg.MouseLeftButtonDown += delegate(object s, MouseButtonEventArgs e) {
                    e.Handled = true;
                    if (requiresAdmin && !SystemEngine.IsAdministrator())
                    {
                        ShowToast("Requer Modo Admin", "Clique em 'MODO ADMIN' no topo para alterar '" + title + "'.", false);
                        return;
                    }
                    bool ok = SystemEngine.ApplyWinTweakMode(tweakId, targetMode);
                    if (ok)
                    {
                        winTweakModes[tweakId] = targetMode;
                        UpdateWin3StateVisual(tweakId, targetMode);
                        if (txtGameModeStatus != null) txtGameModeStatus.Text = SystemEngine.IsGameModeEnabled() ? "Ativo" : "Inativo";
                        if (txtMmcssStatus != null) txtMmcssStatus.Text = SystemEngine.IsMmcssOptimized() ? "Otimizado" : (SystemEngine.IsAdministrator() ? "Padrão" : "Requer Admin");
                        if (txtMouseStatus != null) txtMouseStatus.Text = SystemEngine.IsMouseAccelDisabled() ? "Precisão 1:1" : "Aceleração On";
                        SyncHardwareControlStates();
                        ShowToast(title, "Modo definido para: " + labels[targetMode], true);
                    }
                    else
                    {
                        ShowToast("Aviso", "Não foi possível alterar este ajuste (verifique permissões de Admin).", false);
                    }
                };
                segs[m] = seg;
                swRow.Children.Add(seg);
            }
            swOuter.Child = swRow;
            Grid.SetColumn(swOuter, 2);
            g.Children.Add(swOuter);

            card.Child = g;
            parent.Children.Add(card);

            winTweakSwitches[tweakId] = segs;
            winTweakModes[tweakId] = 1;
        }

        private void UpdateWin3StateVisual(string id, int mode)
        {
            if (!winTweakSwitches.ContainsKey(id)) return;
            Border[] segs = winTweakSwitches[id];
            for (int i = 0; i < 3; i++)
            {
                TextBlock tb = (TextBlock)segs[i].Child;
                if (i == mode)
                {
                    if (mode == 2) // OTIMIZADO
                    {
                        segs[i].Background = SwissPalette.BrushAccent;
                        tb.Foreground = SwissPalette.BrushPrimaryBg;
                    }
                    else if (mode == 0) // OFF
                    {
                        segs[i].Background = new SolidColorBrush(Color.FromArgb(46, 239, 68, 68));
                        tb.Foreground = new SolidColorBrush(Color.FromRgb(239, 68, 68));
                    }
                    else // PADRÃO
                    {
                        segs[i].Background = SwissPalette.BrushSurfaceHover;
                        tb.Foreground = SwissPalette.BrushTextPrimary;
                    }
                }
                else
                {
                    segs[i].Background = Brushes.Transparent;
                    tb.Foreground = SwissPalette.BrushTextMuted;
                }
            }
        }

        private void RefreshWinOptimizerStatus()
        {
            List<string> keys = new List<string>(winTweakSwitches.Keys);
            foreach (string id in keys)
            {
                int detected = SystemEngine.GetWinTweakMode(id);
                // Preserve explicit OFF (0) selection when Windows default & OFF share the same registry state
                if (detected == 1 && winTweakModes.ContainsKey(id) && winTweakModes[id] == 0)
                    detected = 0;
                winTweakModes[id] = detected;
                UpdateWin3StateVisual(id, detected);
            }

            if (txtGameModeStatus != null) txtGameModeStatus.Text = SystemEngine.IsGameModeEnabled() ? "Ativo" : "Inativo";
            if (txtMmcssStatus != null) txtMmcssStatus.Text = SystemEngine.IsMmcssOptimized() ? "Otimizado" : (SystemEngine.IsAdministrator() ? "Padrão" : "Requer Admin");
            if (txtMouseStatus != null) txtMouseStatus.Text = SystemEngine.IsMouseAccelDisabled() ? "Precisão 1:1" : "Aceleração On";
            SyncHardwareControlStates();
        }

        private void ApplyLowEndPcPreset()
        {
            string[] lowEndIds = new string[] {
                "gamemode", "gamedvr", "bgapps", "visuals", "animations",
                "widgets", "telemetry", "mouse1to1", "network", "mmcss",
                "sysmain", "wsearch", "win32prio", "hibernation"
            };

            int applied = 0;
            int skippedAdmin = 0;
            foreach (string id in lowEndIds)
            {
                if (SystemEngine.ApplyWinTweakMode(id, 2))
                {
                    winTweakModes[id] = 2;
                    applied++;
                }
                else skippedAdmin++;
            }
            SystemEngine.ActivateBestPowerPlan();
            RefreshWinOptimizerStatus();

            string extra = skippedAdmin > 0 ? string.Format(" ({0} exigem Modo Admin)", skippedAdmin) : "";
            ShowToast("Modo PC Fraco Ativado", string.Format("{0} ajustes definidos para OTIMIZADO{1}.", applied, extra), true);
        }

        private void ApplyAllWinTweaksMode(int mode)
        {
            int applied = 0;
            int skippedAdmin = 0;
            List<string> keys = new List<string>(winTweakSwitches.Keys);
            foreach (string id in keys)
            {
                if (SystemEngine.ApplyWinTweakMode(id, mode))
                {
                    winTweakModes[id] = mode;
                    applied++;
                }
                else skippedAdmin++;
            }
            RefreshWinOptimizerStatus();
            if (mode == 2)
            {
                string extra = skippedAdmin > 0 ? string.Format(" ({0} exigem Modo Admin)", skippedAdmin) : "";
                ShowToast("Windows Otimizado", string.Format("{0} ajustes definidos para OTIMIZADO{1}.", applied, extra), true);
            }
            else
            {
                ShowToast("Padrão Restaurado", string.Format("{0} ajustes restaurados para PADRÃO.", applied), true);
            }
        }

        // =========================================================================
        // VIEW 2: OTIMIZAÇÃO DE JOGOS (+ SUB-ABA CS2 PRO CONFIG)
        // =========================================================================
        private Grid BuildView2_GameOptimizer()
        {
            Grid view = new Grid();
            view.RowDefinitions.Add(new RowDefinition { Height = new GridLength(56) });
            view.RowDefinitions.Add(new RowDefinition { Height = new GridLength(42) });
            view.RowDefinitions.Add(new RowDefinition { Height = new GridLength(1, GridUnitType.Star) });

            StackPanel spTitle = new StackPanel { VerticalAlignment = VerticalAlignment.Center };
            spTitle.Children.Add(new TextBlock { Text = "OTIMIZAÇÃO DE JOGOS", FontSize = 18, FontWeight = FontWeights.Bold, Foreground = SwissPalette.BrushTextPrimary });
            spTitle.Children.Add(new TextBlock { Text = "Priorize sua GPU dedicada, estabilize frametimes e configure o CS2 Pro em um só lugar.", FontSize = 11, Foreground = SwissPalette.BrushTextSecondary, Margin = new Thickness(0, 2, 0, 0) });
            Grid.SetRow(spTitle, 0);
            view.Children.Add(spTitle);

            // Neon Segmented Sub-Tab Bar (Otimizador & Biblioteca | CS2 Pro Config)
            Border segOuter = new Border
            {
                Background = SwissPalette.BrushSurface,
                BorderBrush = SwissPalette.BrushBorderHairline,
                BorderThickness = new Thickness(1),
                CornerRadius = new CornerRadius(2),
                Padding = new Thickness(2),
                HorizontalAlignment = HorizontalAlignment.Left,
                VerticalAlignment = VerticalAlignment.Center,
                Margin = new Thickness(0, 0, 0, 8)
            };
            StackPanel tabRow = new StackPanel { Orientation = Orientation.Horizontal };

            tabBtnGamesMain = new Border { CornerRadius = new CornerRadius(2), Padding = new Thickness(16, 6, 16, 6), Cursor = Cursors.Hand };
            tabBtnGamesMain.Child = new TextBlock { Text = "OTIMIZADOR & BIBLIOTECA", FontFamily = SwissPalette.FontMono, FontSize = 10.5, FontWeight = FontWeights.Bold, Foreground = SwissPalette.BrushTextSecondary };
            tabBtnGamesMain.MouseLeftButtonDown += delegate(object s, MouseButtonEventArgs e) { e.Handled = true; SwitchGamesSubTab(0); };

            tabBtnGamesFps = new Border { CornerRadius = new CornerRadius(2), Padding = new Thickness(16, 6, 16, 6), Cursor = Cursors.Hand };
            tabBtnGamesFps.Child = new TextBlock { Text = "FPS PRO PRESETS", FontFamily = SwissPalette.FontMono, FontSize = 10.5, FontWeight = FontWeights.Bold, Foreground = SwissPalette.BrushTextSecondary };
            tabBtnGamesFps.MouseLeftButtonDown += delegate(object s, MouseButtonEventArgs e) { e.Handled = true; SwitchGamesSubTab(1); };

            tabBtnGamesCs2 = new Border { CornerRadius = new CornerRadius(2), Padding = new Thickness(16, 6, 16, 6), Cursor = Cursors.Hand };
            tabBtnGamesCs2.Child = new TextBlock { Text = "CS2 PRO CONFIG", FontFamily = SwissPalette.FontMono, FontSize = 10.5, FontWeight = FontWeights.Bold, Foreground = SwissPalette.BrushTextSecondary };
            tabBtnGamesCs2.MouseLeftButtonDown += delegate(object s, MouseButtonEventArgs e) { e.Handled = true; SwitchGamesSubTab(2); };

            tabRow.Children.Add(tabBtnGamesMain);
            tabRow.Children.Add(tabBtnGamesFps);
            tabRow.Children.Add(tabBtnGamesCs2);
            segOuter.Child = tabRow;
            Grid.SetRow(segOuter, 1);
            view.Children.Add(segOuter);

            Grid subContainer = new Grid();
            ScrollViewer scroller = new ScrollViewer { VerticalScrollBarVisibility = ScrollBarVisibility.Auto };
            StackPanel stack = new StackPanel { Margin = new Thickness(0, 4, 8, 10) };

            Border cardTurbo = CreateModernCard(true);
            cardTurbo.BorderBrush = SwissPalette.BrushAccent;
            cardTurbo.BorderThickness = new Thickness(2, 1, 1, 1);
            cardTurbo.Padding = new Thickness(18);
            cardTurbo.Margin = new Thickness(0, 0, 0, 12);
            StackPanel spTurbo = new StackPanel();
            spTurbo.Children.Add(new TextBlock { Text = "MOTOR TURBO GAMER", FontFamily = SwissPalette.FontMono, FontSize = 12, FontWeight = FontWeights.Bold, Foreground = SwissPalette.BrushAccent });
            spTurbo.Children.Add(new TextBlock { Text = "Encerra launchers em segundo plano, libera RAM standby, limpa cache DNS e ativa energia máxima.", FontSize = 11, Foreground = SwissPalette.BrushTextSecondary, Margin = new Thickness(0, 4, 0, 14), TextWrapping = TextWrapping.Wrap });

            StackPanel btnRow = new StackPanel { Orientation = Orientation.Horizontal };
            btnRow.Children.Add(CreatePrimarySwissButton("EXECUTAR SUPER BOOST", 34, delegate {
                ExecuteFullBoost(false);
            }));
            Button btnStartCs = CreateSecondarySwissButton("INICIAR CS2 COM BOOST", 34, delegate {
                ExecuteFullBoost(true);
            }, true);
            btnStartCs.Margin = new Thickness(10, 0, 0, 0);
            btnRow.Children.Add(btnStartCs);

            Button btnGamingTweaks = CreateSecondarySwissButton("APLICAR PACOTE GAMER", 34, delegate {
                SystemEngine.ApplyWinTweak("gamemode", true);
                SystemEngine.ApplyWinTweak("gamedvr", true);
                SystemEngine.ApplyWinTweak("mouse1to1", true);
                SystemEngine.ApplyWinTweak("mmcss", true);
                SystemEngine.ActivateBestPowerPlan();
                RefreshWinOptimizerStatus();
                ShowToast("Pacote Gamer Aplicado", "Game Mode, DVR Off, Mouse 1:1 e Plano de Energia ativos.", true);
            }, false);
            btnGamingTweaks.Margin = new Thickness(10, 0, 0, 0);
            btnRow.Children.Add(btnGamingTweaks);
            spTurbo.Children.Add(btnRow);
            cardTurbo.Child = spTurbo;
            stack.Children.Add(cardTurbo);

            // 3 Neon Status Tiles with Lucide icons
            Grid statusRow = new Grid { Margin = new Thickness(0, 0, 0, 12) };
            statusRow.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });
            statusRow.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });
            statusRow.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });

            Border st1 = CreateMiniStatusCard("M6 12h4 M8 10v4 M15 13h.01 M18 11h.01 M2 12a10 10 0 0 0 20 0c0-4.42-3-8-8-8H10c-5 0-8 3.58-8 8z", "MODO DE JOGO", out txtGameModeStatus);
            st1.Margin = new Thickness(0, 0, 6, 0);
            Border st2 = CreateMiniStatusCard("M4 4h16v16H4z M9 9h6v6H9z M9 1v3 M15 1v3 M9 20v3 M15 20v3", "PRIORIDADE MMCSS", out txtMmcssStatus);
            st2.Margin = new Thickness(3, 0, 3, 0);
            Border st3 = CreateMiniStatusCard("M12 22a10 10 0 1 0 0-20 10 10 0 0 0 0 20z M12 16a4 4 0 1 0 0-8 4 4 0 0 0 0 8z M12 2v4 M12 18v4", "MOUSE", out txtMouseStatus);
            st3.Margin = new Thickness(6, 0, 0, 0);
            Grid.SetColumn(st1, 0); Grid.SetColumn(st2, 1); Grid.SetColumn(st3, 2);
            statusRow.Children.Add(st1); statusRow.Children.Add(st2); statusRow.Children.Add(st3);
            stack.Children.Add(statusRow);

            // Detected Games Card
            Border cardGames = CreateModernCard(false);
            cardGames.Padding = new Thickness(18);
            StackPanel spGames = new StackPanel();

            Grid gamesHead = new Grid { Margin = new Thickness(0, 0, 0, 12) };
            gamesHead.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });
            gamesHead.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });

            StackPanel ght = new StackPanel();
            ght.Children.Add(new TextBlock { Text = "BIBLIOTECA & GPU DE ALTO DESEMPENHO", FontFamily = SwissPalette.FontMono, FontSize = 11, FontWeight = FontWeights.Bold, Foreground = SwissPalette.BrushTextMuted });
            ght.Children.Add(new TextBlock { Text = "Força sua placa de vídeo dedicada (AMD ou NVIDIA) em desempenho máximo no DirectX.", FontSize = 10.5, Foreground = SwissPalette.BrushTextSecondary, Margin = new Thickness(0, 2, 0, 0) });
            Grid.SetColumn(ght, 0);
            gamesHead.Children.Add(ght);

            StackPanel gBtns = new StackPanel { Orientation = Orientation.Horizontal, VerticalAlignment = VerticalAlignment.Center };
            Button btnAddGame = CreateSecondarySwissButton("+ ADICIONAR .EXE", 30, delegate {
                OpenFileDialog ofd = new OpenFileDialog { Filter = "Executáveis (*.exe)|*.exe", Title = "Selecione o executável do jogo" };
                if (ofd.ShowDialog() == true)
                {
                    SystemEngine.SetGameHighPerfGpu(ofd.FileName, true);
                    LoadDetectedGamesList();
                    ShowToast("Jogo Adicionado", System.IO.Path.GetFileName(ofd.FileName) + " configurado para GPU Alto Desempenho.", true);
                }
            }, false);
            Button btnOptAll = CreatePrimarySwissButton("OTIMIZAR TODOS", 30, delegate {
                List<DetectedGameItem> list = SystemEngine.DetectInstalledGames();
                foreach (DetectedGameItem gi in list) SystemEngine.SetGameHighPerfGpu(gi.ExePath, true);
                LoadDetectedGamesList();
                ShowToast("Biblioteca Otimizada", string.Format("{0} jogos configurados para GPU máxima.", list.Count), true);
            });
            btnOptAll.Margin = new Thickness(8, 0, 0, 0);
            gBtns.Children.Add(btnAddGame);
            gBtns.Children.Add(btnOptAll);
            Grid.SetColumn(gBtns, 1);
            gamesHead.Children.Add(gBtns);

            spGames.Children.Add(gamesHead);
            panelDetectedGames = new StackPanel();
            spGames.Children.Add(panelDetectedGames);
            cardGames.Child = spGames;
            stack.Children.Add(cardGames);

            scroller.Content = stack;
            panelGamesMainWrap = scroller;

            Grid fpsEmbedded = BuildFpsProPresetsPanel();
            fpsEmbedded.Visibility = Visibility.Collapsed;
            panelGamesFpsWrap = fpsEmbedded;

            Grid cs2Embedded = BuildView3_Cs2ProConfig();
            cs2Embedded.Visibility = Visibility.Collapsed;
            panelGamesCs2Wrap = cs2Embedded;

            subContainer.Children.Add(scroller);
            subContainer.Children.Add(fpsEmbedded);
            subContainer.Children.Add(cs2Embedded);
            Grid.SetRow(subContainer, 2);
            view.Children.Add(subContainer);

            SwitchGamesSubTab(0);
            RefreshWinOptimizerStatus();
            LoadDetectedGamesList();
            viewPanels.Add(view);
            return view;
        }

        private void SwitchGamesSubTab(int idx)
        {
            gamesSubTab = idx;
            if (tabBtnGamesMain == null || tabBtnGamesFps == null || tabBtnGamesCs2 == null) return;

            Border[] btns = new Border[] { tabBtnGamesMain, tabBtnGamesFps, tabBtnGamesCs2 };
            UIElement[] panels = new UIElement[] { panelGamesMainWrap, panelGamesFpsWrap, panelGamesCs2Wrap };
            for (int i = 0; i < btns.Length; i++)
            {
                bool active = (i == idx);
                TextBlock tb = (TextBlock)btns[i].Child;
                btns[i].Background = active ? SwissPalette.BrushAccent : Brushes.Transparent;
                tb.Foreground = active ? SwissPalette.BrushPrimaryBg : SwissPalette.BrushTextSecondary;
                tb.FontWeight = active ? FontWeights.Bold : FontWeights.Medium;
                if (panels[i] != null) panels[i].Visibility = active ? Visibility.Visible : Visibility.Collapsed;
            }
            if (idx == 1) SelectFpsPreset(selectedFpsIndex);
            else if (idx == 2) RefreshCs2HardwareRecommendations();
        }

        private Grid BuildFpsProPresetsPanel()
        {
            Grid root = new Grid();
            ScrollViewer sv = new ScrollViewer { VerticalScrollBarVisibility = ScrollBarVisibility.Auto };
            StackPanel stack = new StackPanel { Margin = new Thickness(0, 4, 8, 10) };

            fpsPresets = SystemEngine.GetFpsGamePresets(hwProfile);
            fpsGameCards.Clear();

            // 2x3 Interactive FPS Game Selector Grid
            Grid gridGames = new Grid { Margin = new Thickness(0, 0, 0, 12) };
            gridGames.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });
            gridGames.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });
            gridGames.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });
            gridGames.RowDefinitions.Add(new RowDefinition { Height = GridLength.Auto });
            gridGames.RowDefinitions.Add(new RowDefinition { Height = GridLength.Auto });

            for (int i = 0; i < fpsPresets.Count; i++)
            {
                int idx = i;
                FpsGamePreset p = fpsPresets[i];
                Border card = CreateModernCard(false);
                card.Padding = new Thickness(13, 10, 13, 10);
                card.Margin = new Thickness((i % 3) == 0 ? 0 : 5, i >= 3 ? 8 : 0, (i % 3) == 2 ? 0 : 5, 0);
                card.Cursor = Cursors.Hand;

                StackPanel sp = new StackPanel();
                StackPanel top = new StackPanel { Orientation = Orientation.Horizontal, VerticalAlignment = VerticalAlignment.Center };
                System.Windows.Shapes.Path ico = CreateLucideIcon(p.IconPath, SwissPalette.Accent, 13, 1.9);
                ico.Margin = new Thickness(0, 0, 7, 0);
                top.Children.Add(ico);
                top.Children.Add(new TextBlock { Text = p.Name, FontSize = 12, FontWeight = FontWeights.Bold, Foreground = SwissPalette.BrushTextPrimary, TextTrimming = TextTrimming.CharacterEllipsis });
                sp.Children.Add(top);

                sp.Children.Add(new TextBlock { Text = p.Engine, FontFamily = SwissPalette.FontMono, FontSize = 9, Foreground = SwissPalette.BrushTextMuted, Margin = new Thickness(0, 3, 0, 2) });
                sp.Children.Add(new TextBlock { Text = p.IsInstalled ? "■ INSTALADO" : "□ PRESET PRONTO", FontFamily = SwissPalette.FontMono, FontSize = 9, FontWeight = FontWeights.Bold, Foreground = p.IsInstalled ? SwissPalette.BrushAccent : SwissPalette.BrushTextSecondary });
                card.Child = sp;

                card.MouseLeftButtonDown += delegate(object s, MouseButtonEventArgs e) {
                    e.Handled = true;
                    SelectFpsPreset(idx);
                };

                Grid.SetRow(card, i / 3);
                Grid.SetColumn(card, i % 3);
                gridGames.Children.Add(card);
                fpsGameCards.Add(card);
            }
            stack.Children.Add(gridGames);

            // Selected Game Action Bar
            Border actCard = CreateModernCard(true);
            actCard.BorderBrush = SwissPalette.BrushAccent;
            actCard.BorderThickness = new Thickness(2, 1, 1, 1);
            actCard.Padding = new Thickness(16, 13, 16, 13);
            actCard.Margin = new Thickness(0, 0, 0, 12);
            StackPanel actSp = new StackPanel();

            txtFpsSelectedTitle = new TextBlock { Text = "VALORANT // OTIMIZAÇÃO COMPETITIVA", FontFamily = SwissPalette.FontMono, FontSize = 12, FontWeight = FontWeights.Bold, Foreground = SwissPalette.BrushAccent };
            txtFpsSelectedPath = new TextBlock { Text = "Executável não detectado automaticamente (você pode apontar o .exe abaixo).", FontFamily = SwissPalette.FontMono, FontSize = 9.5, Foreground = SwissPalette.BrushTextSecondary, TextTrimming = TextTrimming.CharacterEllipsis, Margin = new Thickness(0, 3, 0, 12) };
            actSp.Children.Add(txtFpsSelectedTitle);
            actSp.Children.Add(txtFpsSelectedPath);

            WrapPanel actBtns = new WrapPanel();
            Button btnApplyFps = CreatePrimarySwissButton("APLICAR OTIMIZAÇÃO COMPLETA", 32, delegate {
                if (selectedFpsIndex < 0 || selectedFpsIndex >= fpsPresets.Count) return;
                FpsGamePreset cur = fpsPresets[selectedFpsIndex];
                string summary = SystemEngine.ApplyFpsGamePreset(cur);
                RefreshWinOptimizerStatus();
                ShowToast(cur.Name + " Otimizado", summary, true);
            });
            btnApplyFps.Margin = new Thickness(0, 0, 8, 6);

            Button btnCleanFps = CreateSecondarySwissButton("LIMPAR SHADERS & CACHE", 32, delegate {
                if (selectedFpsIndex < 0 || selectedFpsIndex >= fpsPresets.Count) return;
                FpsGamePreset cur = fpsPresets[selectedFpsIndex];
                int df;
                long freed = SystemEngine.CleanFpsGameCaches(cur, out df);
                ShowToast("Caches Limpos (" + cur.Name + ")", string.Format("{0} liberados ({1} arquivos removidos).", SystemEngine.FormatBytes(freed), df), true);
            }, true);
            btnCleanFps.Margin = new Thickness(0, 0, 8, 6);

            Button btnPickExe = CreateSecondarySwissButton("VINCULAR .EXE", 32, delegate {
                if (selectedFpsIndex < 0 || selectedFpsIndex >= fpsPresets.Count) return;
                FpsGamePreset cur = fpsPresets[selectedFpsIndex];
                OpenFileDialog ofd = new OpenFileDialog { Filter = "Executável (*.exe)|*.exe", Title = "Selecione o executável de " + cur.Name };
                if (ofd.ShowDialog() == true)
                {
                    cur.ExePath = ofd.FileName;
                    cur.IsInstalled = true;
                    SystemEngine.SetGameHighPerfGpu(cur.ExePath, true);
                    SystemEngine.SetDisableFullscreenOptimizations(cur.ExePath, true);
                    SelectFpsPreset(selectedFpsIndex);
                    ShowToast("Executável Vinculado", cur.Name + " configurado para GPU Alto Desempenho + FSO Off.", true);
                }
            }, false);
            btnPickExe.Margin = new Thickness(0, 0, 8, 6);

            actBtns.Children.Add(btnApplyFps);
            actBtns.Children.Add(btnCleanFps);
            actBtns.Children.Add(btnPickExe);
            actSp.Children.Add(actBtns);
            actCard.Child = actSp;
            stack.Children.Add(actCard);

            // Launch Options / Engine Config Card
            Border lCard = CreateModernCard(false);
            lCard.Padding = new Thickness(16, 12, 16, 12);
            lCard.Margin = new Thickness(0, 0, 0, 12);
            Grid lg = new Grid();
            lg.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });
            lg.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });

            StackPanel lsp = new StackPanel();
            txtFpsLaunchTitle = new TextBlock { Text = "", FontFamily = SwissPalette.FontMono, FontSize = 10.5, FontWeight = FontWeights.Bold, Foreground = SwissPalette.BrushTextMuted };
            txtFpsLaunchVal = new TextBlock { Text = "", FontFamily = SwissPalette.FontMono, FontSize = 12, FontWeight = FontWeights.Bold, Foreground = SwissPalette.BrushAccent, TextWrapping = TextWrapping.Wrap, Margin = new Thickness(0, 4, 0, 4) };
            txtFpsLaunchNote = new TextBlock { Text = "", FontSize = 10.5, Foreground = SwissPalette.BrushTextSecondary, TextWrapping = TextWrapping.Wrap };
            lsp.Children.Add(txtFpsLaunchTitle);
            lsp.Children.Add(txtFpsLaunchVal);
            lsp.Children.Add(txtFpsLaunchNote);
            Grid.SetColumn(lsp, 0);
            lg.Children.Add(lsp);

            Button btnCopyFps = CreateSecondarySwissButton("COPIAR", 30, delegate {
                try { Clipboard.SetText(txtFpsLaunchVal.Text); ShowToast("Copiado", "Parâmetros copiados para a área de transferência.", true); } catch { }
            }, true);
            btnCopyFps.VerticalAlignment = VerticalAlignment.Center;
            btnCopyFps.Margin = new Thickness(12, 0, 0, 0);
            Grid.SetColumn(btnCopyFps, 1);
            lg.Children.Add(btnCopyFps);
            lCard.Child = lg;
            stack.Children.Add(lCard);

            // Competitive Video Checklist Card
            Border chkCard = CreateModernCard(false);
            chkCard.Padding = new Thickness(16, 13, 16, 13);
            StackPanel chkSp = new StackPanel();
            chkSp.Children.Add(CreateSectionHeader("M2 3h20v14H2z M8 21h8 M12 17v4", "CHECKLIST COMPETITIVO DE VÍDEO & BAIXA LATÊNCIA"));
            panelFpsChecklist = new StackPanel { Margin = new Thickness(0, 8, 0, 0) };
            chkSp.Children.Add(panelFpsChecklist);
            chkCard.Child = chkSp;
            stack.Children.Add(chkCard);

            sv.Content = stack;
            root.Children.Add(sv);
            SelectFpsPreset(0);
            return root;
        }

        private void SelectFpsPreset(int idx)
        {
            if (fpsPresets == null || fpsPresets.Count == 0) return;
            // Refresh dynamic CPU/GPU values while preserving any user-picked ExePath
            List<FpsGamePreset> fresh = SystemEngine.GetFpsGamePresets(hwProfile);
            for (int i = 0; i < Math.Min(fpsPresets.Count, fresh.Count); i++)
            {
                if (string.IsNullOrEmpty(fpsPresets[i].ExePath) && !string.IsNullOrEmpty(fresh[i].ExePath))
                {
                    fpsPresets[i].ExePath = fresh[i].ExePath;
                    fpsPresets[i].IsInstalled = fresh[i].IsInstalled;
                }
                fpsPresets[i].LaunchOrConfigTitle = fresh[i].LaunchOrConfigTitle;
                fpsPresets[i].LaunchOrConfigValue = fresh[i].LaunchOrConfigValue;
                fpsPresets[i].VideoChecklist = fresh[i].VideoChecklist;
            }

            selectedFpsIndex = Math.Max(0, Math.Min(fpsPresets.Count - 1, idx));
            for (int i = 0; i < fpsGameCards.Count; i++)
            {
                StackPanel sp = (StackPanel)fpsGameCards[i].Child;
                StackPanel top = (StackPanel)sp.Children[0];
                System.Windows.Shapes.Path ico = (System.Windows.Shapes.Path)top.Children[0];
                TextBlock tName = (TextBlock)top.Children[1];
                TextBlock tEng = (TextBlock)sp.Children[1];
                TextBlock tSt = (TextBlock)sp.Children[2];
                tSt.Text = fpsPresets[i].IsInstalled ? "■ INSTALADO" : "□ PRESET PRONTO";

                if (i == selectedFpsIndex)
                {
                    fpsGameCards[i].Background = SwissPalette.BrushAccent;
                    fpsGameCards[i].BorderBrush = SwissPalette.BrushAccent;
                    ico.Stroke = SwissPalette.BrushPrimaryBg;
                    tName.Foreground = SwissPalette.BrushPrimaryBg;
                    tEng.Foreground = SwissPalette.BrushPrimaryBg;
                    tSt.Foreground = SwissPalette.BrushPrimaryBg;
                }
                else
                {
                    fpsGameCards[i].Background = SwissPalette.BrushSurface;
                    fpsGameCards[i].BorderBrush = SwissPalette.BrushBorderHairline;
                    ico.Stroke = SwissPalette.BrushAccent;
                    tName.Foreground = SwissPalette.BrushTextPrimary;
                    tEng.Foreground = SwissPalette.BrushTextMuted;
                    tSt.Foreground = fpsPresets[i].IsInstalled ? SwissPalette.BrushAccent : SwissPalette.BrushTextSecondary;
                }
            }

            FpsGamePreset cur = fpsPresets[selectedFpsIndex];
            if (txtFpsSelectedTitle != null) txtFpsSelectedTitle.Text = cur.Name.ToUpper() + " // OTIMIZAÇÃO COMPETITIVA";
            if (txtFpsSelectedPath != null) txtFpsSelectedPath.Text = cur.IsInstalled ? ("Executável: " + cur.ExePath) : "Executável não localizado automaticamente — clique em 'VINCULAR .EXE' para ativar GPU Alta + FSO Off.";
            if (txtFpsLaunchTitle != null) txtFpsLaunchTitle.Text = cur.LaunchOrConfigTitle;
            if (txtFpsLaunchVal != null) txtFpsLaunchVal.Text = cur.LaunchOrConfigValue;
            if (txtFpsLaunchNote != null) txtFpsLaunchNote.Text = cur.LaunchOrConfigNote;

            if (panelFpsChecklist != null)
            {
                panelFpsChecklist.Children.Clear();
                foreach (string line in cur.VideoChecklist)
                    panelFpsChecklist.Children.Add(new TextBlock { Text = line, FontSize = 11, Foreground = SwissPalette.BrushTextSecondary, Margin = new Thickness(0, 2, 0, 3), TextWrapping = TextWrapping.Wrap });
            }
        }

        private Border CreateMiniStatusCard(string iconPath, string label, out TextBlock valTxt)
        {
            Border b = CreateModernCard(false);
            b.Padding = new Thickness(14, 11, 14, 11);
            StackPanel sp = new StackPanel();
            sp.Children.Add(CreateSectionHeader(iconPath, label));
            valTxt = new TextBlock { Text = "...", FontFamily = SwissPalette.FontMono, FontSize = 14, FontWeight = FontWeights.Bold, Foreground = SwissPalette.BrushAccent, Margin = new Thickness(0, 5, 0, 0) };
            sp.Children.Add(valTxt);
            b.Child = sp;
            return b;
        }

        private void LoadDetectedGamesList()
        {
            if (panelDetectedGames == null) return;
            panelDetectedGames.Children.Clear();

            List<DetectedGameItem> games = SystemEngine.DetectInstalledGames();
            if (games.Count == 0)
            {
                panelDetectedGames.Children.Add(new TextBlock { Text = "Nenhum jogo detectado automaticamente. Utilize '+ ADICIONAR .EXE' acima.", Foreground = SwissPalette.BrushTextMuted, FontSize = 11.5, Margin = new Thickness(0, 6, 0, 6) });
                return;
            }

            foreach (DetectedGameItem game in games)
            {
                DetectedGameItem gItem = game;
                string procName = System.IO.Path.GetFileNameWithoutExtension(gItem.ExePath);
                long savedMask = 0;
                bool hasCustomAffinity = appSettings != null && appSettings.GameCpuAffinities != null &&
                    appSettings.GameCpuAffinities.TryGetValue(procName, out savedMask) && savedMask > 0;
                string affinityLabel = hasCustomAffinity
                    ? "AFINIDADE CPU: " + SystemEngine.FormatCpuAffinityMask(savedMask) + (appSettings.ApplyGameAffinitiesOnStartup ? " • Salva p/ inicialização" : "")
                    : "AFINIDADE CPU: Padrão (Todos os núcleos)";

                Border rowB = CreateSwissRowBorder();
                rowB.Margin = new Thickness(0, 3, 0, 3);
                Grid g = new Grid();
                g.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });
                g.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });
                g.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });
                g.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(155) });

                Border gIco = CreateLucideIconBadge("M6 12h4 M8 10v4 M15 13h.01 M18 11h.01 M2 12a10 10 0 0 0 20 0c0-4.42-3-8-8-8H10c-5 0-8 3.58-8 8z", gItem.HighPerfGpuEnabled);
                Grid.SetColumn(gIco, 0);
                g.Children.Add(gIco);

                StackPanel info = new StackPanel { VerticalAlignment = VerticalAlignment.Center };
                info.Children.Add(new TextBlock { Text = gItem.Name, FontSize = 12, FontWeight = FontWeights.SemiBold, Foreground = SwissPalette.BrushTextPrimary });
                info.Children.Add(new TextBlock { Text = gItem.ExePath, FontFamily = SwissPalette.FontMono, FontSize = 9.5, Foreground = SwissPalette.BrushTextMuted, TextTrimming = TextTrimming.CharacterEllipsis });
                info.Children.Add(new TextBlock { Text = affinityLabel, FontFamily = SwissPalette.FontMono, FontSize = 9.5, Foreground = hasCustomAffinity ? SwissPalette.BrushAccent : SwissPalette.BrushTextSecondary, Margin = new Thickness(0, 2, 0, 0) });

                if (hasCustomAffinity)
                {
                    int totalThreads = Math.Min(64, Math.Max(1, Environment.ProcessorCount));
                    WrapPanel cpuPreview = new WrapPanel { Margin = new Thickness(0, 4, 0, 0) };
                    for (int ci = 0; ci < totalThreads; ci++)
                    {
                        bool isOn = (savedMask & (1L << ci)) != 0;
                        Border miniCpu = new Border
                        {
                            MinWidth = 17,
                            Height = 15,
                            Padding = new Thickness(3, 0, 3, 0),
                            Margin = new Thickness(0, 1, 3, 1),
                            CornerRadius = new CornerRadius(2),
                            Background = isOn ? SwissPalette.BrushAccent : SwissPalette.BrushPrimaryBg,
                            BorderBrush = isOn ? SwissPalette.BrushAccent : SwissPalette.BrushBorderHairline,
                            BorderThickness = new Thickness(1),
                            ToolTip = "CPU " + ci + (isOn ? " (Selecionada)" : " (Desativada)")
                        };
                        miniCpu.Child = new TextBlock
                        {
                            Text = ci.ToString(),
                            FontFamily = SwissPalette.FontMono,
                            FontSize = 8.5,
                            FontWeight = isOn ? FontWeights.Bold : FontWeights.Normal,
                            Foreground = isOn ? SwissPalette.BrushPrimaryBg : SwissPalette.BrushTextMuted,
                            HorizontalAlignment = HorizontalAlignment.Center,
                            VerticalAlignment = VerticalAlignment.Center
                        };
                        cpuPreview.Children.Add(miniCpu);
                    }
                    info.Children.Add(cpuPreview);
                }

                Grid.SetColumn(info, 1);
                g.Children.Add(info);

                Button btnAffinity = hasCustomAffinity
                    ? CreatePrimarySwissButton(SystemEngine.FormatCpuAffinityBadge(savedMask), 26, delegate { ShowGameAffinityDialog(gItem); })
                    : CreateSecondarySwissButton("AFINIDADE CPU", 26, delegate { ShowGameAffinityDialog(gItem); }, false);
                btnAffinity.Margin = new Thickness(8, 0, 8, 0);
                btnAffinity.VerticalAlignment = VerticalAlignment.Center;
                Grid.SetColumn(btnAffinity, 2);
                g.Children.Add(btnAffinity);

                Button btnToggle = gItem.HighPerfGpuEnabled
                    ? CreatePrimarySwissButton("GPU ALTA // ON", 26, delegate { SystemEngine.SetGameHighPerfGpu(gItem.ExePath, false); LoadDetectedGamesList(); })
                    : CreateSecondarySwissButton("ATIVAR GPU ALTA", 26, delegate { SystemEngine.SetGameHighPerfGpu(gItem.ExePath, true); LoadDetectedGamesList(); }, false);
                btnToggle.HorizontalAlignment = HorizontalAlignment.Right;
                Grid.SetColumn(btnToggle, 3);
                g.Children.Add(btnToggle);

                rowB.Child = g;
                panelDetectedGames.Children.Add(rowB);
            }
        }

        private void ShowGameAffinityDialog(DetectedGameItem game)
        {
            if (game == null || string.IsNullOrEmpty(game.ExePath)) return;
            string procName = System.IO.Path.GetFileNameWithoutExtension(game.ExePath);
            int totalThreads = Math.Min(64, Math.Max(1, Environment.ProcessorCount));
            long fullMask = SystemEngine.GetFullCpuAffinityMask();

            long initialMask = fullMask;
            if (appSettings != null && appSettings.GameCpuAffinities != null && appSettings.GameCpuAffinities.ContainsKey(procName))
            {
                long m = appSettings.GameCpuAffinities[procName] & fullMask;
                if (m > 0) initialMask = m;
            }

            Window dlg = new Window
            {
                Title = "Afinidade de CPU — " + game.Name,
                Width = 540,
                SizeToContent = SizeToContent.Height,
                WindowStartupLocation = WindowStartupLocation.CenterOwner,
                Owner = this,
                ResizeMode = ResizeMode.NoResize,
                Background = SwissPalette.BrushPrimaryBg,
                Foreground = SwissPalette.BrushTextPrimary,
                FontFamily = SwissPalette.FontDisplay
            };

            Border root = new Border
            {
                Padding = new Thickness(20),
                BorderBrush = SwissPalette.BrushBorderHairline,
                BorderThickness = new Thickness(1)
            };
            StackPanel sp = new StackPanel();

            sp.Children.Add(new TextBlock
            {
                Text = "AFINIDADE DE CPU POR JOGO",
                FontFamily = SwissPalette.FontMono,
                FontSize = 11,
                FontWeight = FontWeights.Bold,
                Foreground = SwissPalette.BrushAccent
            });
            sp.Children.Add(new TextBlock
            {
                Text = game.Name + "  (" + procName + ".exe)",
                FontSize = 16,
                FontWeight = FontWeights.Bold,
                Foreground = SwissPalette.BrushTextPrimary,
                Margin = new Thickness(0, 4, 0, 2)
            });
            sp.Children.Add(new TextBlock
            {
                Text = SystemEngine.GetCoreIsolationTopologyLabel(hwProfile),
                FontFamily = SwissPalette.FontMono,
                FontSize = 10,
                Foreground = SwissPalette.BrushTextMuted,
                TextWrapping = TextWrapping.Wrap,
                Margin = new Thickness(0, 0, 0, 12)
            });

            // Quick presets
            StackPanel presetRow = new StackPanel { Orientation = Orientation.Horizontal, Margin = new Thickness(0, 0, 0, 10) };
            bool[] coreStates = new bool[totalThreads];
            Border[] coreChips = new Border[totalThreads];
            TextBlock txtSummary = new TextBlock
            {
                FontFamily = SwissPalette.FontMono,
                FontSize = 10.5,
                Foreground = SwissPalette.BrushTextSecondary,
                Margin = new Thickness(0, 8, 0, 10)
            };

            Action refreshChips = delegate {
                long mask = 0;
                int count = 0;
                for (int i = 0; i < totalThreads; i++)
                {
                    bool on = coreStates[i];
                    if (on)
                    {
                        mask |= (1L << i);
                        count++;
                    }
                    Border chip = coreChips[i];
                    if (chip != null)
                    {
                        chip.Background = on ? SwissPalette.BrushAccent : SwissPalette.BrushSurface;
                        chip.BorderBrush = on ? SwissPalette.BrushAccent : SwissPalette.BrushBorderHairline;
                        TextBlock lbl = (TextBlock)chip.Child;
                        lbl.Foreground = on ? SwissPalette.BrushPrimaryBg : SwissPalette.BrushTextSecondary;
                        lbl.FontWeight = on ? FontWeights.Bold : FontWeights.Medium;
                    }
                }
                txtSummary.Text = count == 0
                    ? "Selecione pelo menos 1 núcleo lógico."
                    : string.Format("Selecionado: {0}/{1} threads • {2}", count, totalThreads, SystemEngine.FormatCpuAffinityMask(mask));
            };

            Action<long> applyMaskToChips = delegate(long m) {
                for (int i = 0; i < totalThreads; i++)
                    coreStates[i] = (m & (1L << i)) != 0;
                refreshChips();
            };

            Button btnPreAll = CreateSecondarySwissButton("TODOS", 26, delegate { applyMaskToChips(fullMask); }, false);
            btnPreAll.Margin = new Thickness(0, 0, 6, 0);
            presetRow.Children.Add(btnPreAll);

            SystemEngine.CpuTopologyInfo topo = SystemEngine.DetectCpuTopology(hwProfile);
            if (topo.Supported && topo.GameMask != 0)
            {
                Button btnPreGame = CreateSecondarySwissButton("P-CORES / JOGO", 26, delegate { applyMaskToChips(topo.GameMask); }, false);
                btnPreGame.Margin = new Thickness(0, 0, 6, 0);
                presetRow.Children.Add(btnPreGame);
            }

            Button btnPreEven = CreateSecondarySwissButton("NÚCLEOS PARES (SEM SMT)", 26, delegate {
                long evenMask = 0;
                for (int i = 0; i < totalThreads; i += 2) evenMask |= (1L << i);
                applyMaskToChips(evenMask);
            }, false);
            btnPreEven.Margin = new Thickness(0, 0, 6, 0);
            presetRow.Children.Add(btnPreEven);

            Button btnPreHalf = CreateSecondarySwissButton("1ª METADE", 26, delegate {
                long halfMask = 0;
                int half = Math.Max(1, totalThreads / 2);
                for (int i = 0; i < half; i++) halfMask |= (1L << i);
                applyMaskToChips(halfMask);
            }, false);
            presetRow.Children.Add(btnPreHalf);

            sp.Children.Add(presetRow);

            // CPU chips grid
            Border chipsCard = CreateModernCard(false);
            chipsCard.Padding = new Thickness(12);
            WrapPanel wrap = new WrapPanel();
            for (int i = 0; i < totalThreads; i++)
            {
                int idx = i;
                coreStates[idx] = (initialMask & (1L << idx)) != 0;
                Border chip = new Border
                {
                    Width = 66,
                    Height = 30,
                    Margin = new Thickness(3),
                    CornerRadius = new CornerRadius(2),
                    BorderThickness = new Thickness(1),
                    Cursor = Cursors.Hand
                };
                chip.Child = new TextBlock
                {
                    Text = "CPU " + idx,
                    FontFamily = SwissPalette.FontMono,
                    FontSize = 10.5,
                    HorizontalAlignment = HorizontalAlignment.Center,
                    VerticalAlignment = VerticalAlignment.Center
                };
                chip.MouseLeftButtonDown += delegate(object s, MouseButtonEventArgs e) {
                    e.Handled = true;
                    coreStates[idx] = !coreStates[idx];
                    refreshChips();
                };
                coreChips[idx] = chip;
                wrap.Children.Add(chip);
            }
            chipsCard.Child = wrap;
            sp.Children.Add(chipsCard);
            sp.Children.Add(txtSummary);
            refreshChips();

            CheckBox chkSaveStartup = CreateSettingsToggle(
                "M18.36 6.64a9 9 0 1 1-12.73 0 M12 2v10",
                "Salvar configuração e aplicar automaticamente na inicialização",
                appSettings == null || appSettings.ApplyGameAffinitiesOnStartup);
            chkSaveStartup.Margin = new Thickness(0, 0, 0, 14);
            sp.Children.Add(chkSaveStartup);

            Grid btnBar = new Grid();
            btnBar.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });
            btnBar.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });
            btnBar.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });

            Button btnReset = CreateSecondarySwissButton("RESTAURAR PADRÃO", 32, delegate {
                if (appSettings != null && appSettings.GameCpuAffinities != null)
                {
                    appSettings.GameCpuAffinities.Remove(procName);
                    appSettings.Save();
                }
                int updated = SystemEngine.ApplyProcessCpuAffinity(procName, fullMask);
                LoadDetectedGamesList();
                dlg.Close();
                string msg = updated > 0
                    ? string.Format("{0}: afinidade restaurada para todos os núcleos ({1} processo(s) atualizado(s)).", game.Name, updated)
                    : string.Format("{0}: afinidade restaurada para o padrão.", game.Name);
                ShowToast("Afinidade Restaurada", msg, true);
            }, false);
            Grid.SetColumn(btnReset, 0);
            btnBar.Children.Add(btnReset);

            StackPanel rightBtns = new StackPanel { Orientation = Orientation.Horizontal };
            Button btnCancel = CreateSecondarySwissButton("CANCELAR", 32, delegate { dlg.Close(); }, false);
            btnCancel.Margin = new Thickness(0, 0, 8, 0);
            Button btnSave = CreatePrimarySwissButton("SALVAR E APLICAR", 32, delegate {
                long mask = 0;
                for (int i = 0; i < totalThreads; i++)
                {
                    if (coreStates[i]) mask |= (1L << i);
                }
                if (mask == 0)
                {
                    ShowToast("Seleção Inválida", "Selecione pelo menos 1 núcleo lógico de CPU.", false);
                    return;
                }

                if (appSettings != null)
                {
                    if (appSettings.GameCpuAffinities == null)
                        appSettings.GameCpuAffinities = new Dictionary<string, long>(StringComparer.OrdinalIgnoreCase);

                    if ((mask & fullMask) == fullMask)
                        appSettings.GameCpuAffinities.Remove(procName);
                    else
                        appSettings.GameCpuAffinities[procName] = mask;

                    appSettings.ApplyGameAffinitiesOnStartup = chkSaveStartup.IsChecked == true;
                    if (chkSetGameAffinity != null) chkSetGameAffinity.IsChecked = appSettings.ApplyGameAffinitiesOnStartup;
                    appSettings.Save();
                }

                int applied = SystemEngine.ApplyProcessCpuAffinity(procName, mask);
                LoadDetectedGamesList();
                dlg.Close();

                string label = SystemEngine.FormatCpuAffinityMask(mask);
                string extra = applied > 0 ? string.Format(" • Aplicado agora em {0} processo(s)", applied) : " • Será aplicado ao iniciar o jogo";
                ShowToast("Afinidade Salva", game.Name + ": " + label + extra + ".", true);
            });
            rightBtns.Children.Add(btnCancel);
            rightBtns.Children.Add(btnSave);
            Grid.SetColumn(rightBtns, 2);
            btnBar.Children.Add(rightBtns);

            sp.Children.Add(btnBar);
            root.Child = sp;
            dlg.Content = root;
            dlg.ShowDialog();
        }

        // =========================================================================
        // VIEW 3: CS2 PRO CONFIG
        // =========================================================================
        private Grid BuildView3_Cs2ProConfig()
        {
            Grid view = new Grid();
            view.RowDefinitions.Add(new RowDefinition { Height = new GridLength(60) });
            view.RowDefinitions.Add(new RowDefinition { Height = new GridLength(1, GridUnitType.Star) });

            Grid head = new Grid();
            head.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });
            head.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });

            StackPanel spTitle = new StackPanel { VerticalAlignment = VerticalAlignment.Center };
            spTitle.Children.Add(new TextBlock { Text = "CS2 PRO CONFIG", FontSize = 18, FontWeight = FontWeights.Bold, Foreground = SwissPalette.BrushTextPrimary });
            txtCs2PathInfo = new TextBlock { Text = SystemEngine.FindCs2CfgDirectory(), FontFamily = SwissPalette.FontMono, FontSize = 10, Foreground = SwissPalette.BrushTextMuted, Margin = new Thickness(0, 2, 0, 0) };
            spTitle.Children.Add(txtCs2PathInfo);
            Grid.SetColumn(spTitle, 0);
            head.Children.Add(spTitle);

            StackPanel hBtns = new StackPanel { Orientation = Orientation.Horizontal, VerticalAlignment = VerticalAlignment.Center };
            Button btnOpenCfg = CreateSecondarySwissButton("ABRIR PASTA CFG", 32, delegate {
                try { Process.Start("explorer.exe", SystemEngine.FindCs2CfgDirectory()); } catch { }
            }, false);
            Button btnLaunchCs2 = CreatePrimarySwissButton("INICIAR CS2", 32, delegate {
                ExecuteFullBoost(true);
            });
            btnLaunchCs2.Margin = new Thickness(8, 0, 0, 0);
            hBtns.Children.Add(btnOpenCfg);
            hBtns.Children.Add(btnLaunchCs2);
            Grid.SetColumn(hBtns, 1);
            head.Children.Add(hBtns);

            Grid.SetRow(head, 0);
            view.Children.Add(head);

            ScrollViewer scroller = new ScrollViewer { VerticalScrollBarVisibility = ScrollBarVisibility.Auto };
            StackPanel stack = new StackPanel { Margin = new Thickness(0, 4, 8, 10) };

            // 3 Swiss Profile Selector Cards
            Grid profGrid = new Grid { Margin = new Thickness(0, 0, 0, 12) };
            profGrid.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });
            profGrid.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });
            profGrid.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });

            string[][] profDefs = new string[][] {
                new string[] { "Competitivo Max FPS", "fps_max 0 • Menor input lag possível adaptado à sua CPU e GPU.", "M13 2L3 14h9l-1 8 10-12h-9l1-8z" },
                new string[] { "Zero Stutter (1% Low)", "Trava FPS em 2x do monitor para máxima estabilidade de frametime.", "M12 22s8-4 8-10V5l-8-3-8 3v7c0 6 8 10 8 10z M9 12l2 2 4-4" },
                new string[] { "Equilibrado Pro", "Visibilidade competitiva com telemetria discreta e áudio natural.", "M4 21v-7 M4 10V3 M12 21v-9 M12 8V3 M20 21v-5 M20 12V3 M1 14h6 M9 8h6 M17 16h6" }
            };

            cs2ProfileCards.Clear();
            for (int i = 0; i < 3; i++)
            {
                int idx = i;
                Border pCard = CreateModernCard(false);
                pCard.Padding = new Thickness(14, 11, 14, 11);
                pCard.Margin = new Thickness(i == 0 ? 0 : 5, 0, i == 2 ? 0 : 5, 0);
                pCard.Cursor = Cursors.Hand;

                StackPanel psp = new StackPanel();
                StackPanel pHead = new StackPanel { Orientation = Orientation.Horizontal, VerticalAlignment = VerticalAlignment.Center };
                System.Windows.Shapes.Path pIco = CreateLucideIcon(profDefs[i][2], SwissPalette.Accent, 13, 1.9);
                pIco.Margin = new Thickness(0, 0, 7, 0);
                pHead.Children.Add(pIco);
                pHead.Children.Add(new TextBlock { Text = profDefs[i][0], FontSize = 12.5, FontWeight = FontWeights.Bold, Foreground = SwissPalette.BrushTextPrimary });
                psp.Children.Add(pHead);
                psp.Children.Add(new TextBlock { Text = profDefs[i][1], FontSize = 10, Foreground = SwissPalette.BrushTextSecondary, TextWrapping = TextWrapping.Wrap, Margin = new Thickness(0, 4, 0, 0) });
                pCard.Child = psp;

                pCard.MouseLeftButtonDown += delegate(object s, MouseButtonEventArgs e) {
                    e.Handled = true;
                    SelectCs2Profile(idx);
                };

                Grid.SetColumn(pCard, i);
                profGrid.Children.Add(pCard);
                cs2ProfileCards.Add(pCard);
            }
            stack.Children.Add(profGrid);

            // Launch Options Card
            Border launchCard = CreateModernCard(false);
            launchCard.Padding = new Thickness(16, 12, 16, 12);
            launchCard.Margin = new Thickness(0, 0, 0, 12);
            Grid lg = new Grid();
            lg.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });
            lg.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });

            StackPanel lsp = new StackPanel();
            txtCs2LaunchTitle = new TextBlock { Text = "Opções de Inicialização Steam (Calculadas para sua CPU)", FontFamily = SwissPalette.FontMono, FontSize = 11, FontWeight = FontWeights.Bold, Foreground = SwissPalette.BrushTextMuted };
            txtCs2LaunchCmd = new TextBlock { Text = SystemEngine.GetRecommendedCs2LaunchOptions(hwProfile), FontFamily = SwissPalette.FontMono, FontSize = 12.5, FontWeight = FontWeights.Bold, Foreground = SwissPalette.BrushAccent, Margin = new Thickness(0, 4, 0, 3) };
            txtCs2LaunchNote = new TextBlock { Text = "Calculado automaticamente com base nos núcleos físicos da sua CPU. Evite '-high' pois causa micro-stutters no Source 2.", FontSize = 10, Foreground = SwissPalette.BrushTextSecondary, TextWrapping = TextWrapping.Wrap };
            lsp.Children.Add(txtCs2LaunchTitle);
            lsp.Children.Add(txtCs2LaunchCmd);
            lsp.Children.Add(txtCs2LaunchNote);
            Grid.SetColumn(lsp, 0);
            lg.Children.Add(lsp);

            Button btnCopyLaunch = CreateSecondarySwissButton("COPIAR", 30, delegate {
                try { Clipboard.SetText(txtCs2LaunchCmd.Text); ShowToast("Copiado", "Cole nas Opções de Inicialização do CS2 na Steam.", true); } catch { }
            }, true);
            btnCopyLaunch.VerticalAlignment = VerticalAlignment.Center;
            btnCopyLaunch.Margin = new Thickness(12, 0, 0, 0);
            Grid.SetColumn(btnCopyLaunch, 1);
            lg.Children.Add(btnCopyLaunch);
            launchCard.Child = lg;
            stack.Children.Add(launchCard);

            // Autoexec Editor
            Border edCard = CreateModernCard(false);
            edCard.Padding = new Thickness(16);
            edCard.Margin = new Thickness(0, 0, 0, 12);
            StackPanel edSp = new StackPanel();

            Grid edHead = new Grid { Margin = new Thickness(0, 0, 0, 10) };
            edHead.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });
            edHead.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });
            edHead.Children.Add(new TextBlock { Text = "AUTOEXEC.CFG // BACKUP AUTOMÁTICO AO SALVAR", FontFamily = SwissPalette.FontMono, FontSize = 11, FontWeight = FontWeights.Bold, Foreground = SwissPalette.BrushTextMuted, VerticalAlignment = VerticalAlignment.Center });

            StackPanel edBtns = new StackPanel { Orientation = Orientation.Horizontal };
            Button btnClearShaders = CreateSecondarySwissButton("LIMPAR SHADERS", 30, delegate {
                List<CleanTargetItem> items = SystemEngine.ScanTempAndCacheTargets();
                foreach (CleanTargetItem it in items) it.Selected = (it.Id == "cache_gpu_amd");
                int df, di;
                long freed = SystemEngine.ExecuteCleanItems(items, out df, out di);
                ShowToast("Shaders Limpos", string.Format("{0} liberados ({1} arquivos).", SystemEngine.FormatBytes(freed), df), true);
            }, false);
            Button btnSaveAutoexec = CreatePrimarySwissButton("APLICAR AUTOEXEC.CFG", 30, delegate {
                string saved, backup;
                if (SystemEngine.SaveCs2Autoexec(txtCs2Preview.Text, out saved, out backup))
                    ShowToast("autoexec.cfg Aplicada", string.IsNullOrEmpty(backup) ? "Salvo com sucesso no CS2." : "Salvo com backup automático da anterior.", true);
                else
                    ShowToast("Erro ao Salvar", "Verifique permissões na pasta cfg do CS2.", false);
            });
            btnSaveAutoexec.Margin = new Thickness(8, 0, 0, 0);
            edBtns.Children.Add(btnClearShaders);
            edBtns.Children.Add(btnSaveAutoexec);
            Grid.SetColumn(edBtns, 1);
            edHead.Children.Add(edBtns);
            edSp.Children.Add(edHead);

            txtCs2Preview = new TextBox
            {
                Height = 190,
                AcceptsReturn = true,
                VerticalScrollBarVisibility = ScrollBarVisibility.Auto,
                HorizontalScrollBarVisibility = ScrollBarVisibility.Auto,
                FontFamily = SwissPalette.FontMono,
                FontSize = 11,
                Background = SwissPalette.BrushPrimaryBg,
                Foreground = SwissPalette.BrushTextPrimary,
                CaretBrush = SwissPalette.BrushAccent,
                BorderBrush = SwissPalette.BrushBorderStrong,
                BorderThickness = new Thickness(1),
                Padding = new Thickness(12)
            };
            edSp.Children.Add(txtCs2Preview);
            edCard.Child = edSp;
            stack.Children.Add(edCard);

            // Recommended In-Game Video Settings (Universal AMD / NVIDIA / Intel)
            Border vidCard = CreateModernCard(false);
            vidCard.Padding = new Thickness(16);
            StackPanel vidSp = new StackPanel();
            txtCs2VideoHeader = new TextBlock { Text = "AJUSTES DE VÍDEO RECOMENDADOS PARA SUA GPU", FontFamily = SwissPalette.FontMono, FontSize = 11, FontWeight = FontWeights.Bold, Foreground = SwissPalette.BrushTextMuted, Margin = new Thickness(0, 0, 0, 6) };
            panelCs2VideoTips = new StackPanel();
            vidSp.Children.Add(txtCs2VideoHeader);
            vidSp.Children.Add(panelCs2VideoTips);
            vidCard.Child = vidSp;
            stack.Children.Add(vidCard);

            scroller.Content = stack;
            Grid.SetRow(scroller, 1);
            view.Children.Add(scroller);

            SelectCs2Profile(0);
            RefreshCs2HardwareRecommendations();
            return view;
        }

        private void RefreshCs2HardwareRecommendations()
        {
            if (hwProfile == null) return;
            if (txtCs2LaunchTitle != null)
                txtCs2LaunchTitle.Text = string.Format("Opções de Inicialização Steam ({0} • {1}C/{2}T)", hwProfile.CpuVendorLabel, hwProfile.CpuCores, hwProfile.CpuThreads);
            if (txtCs2LaunchCmd != null)
                txtCs2LaunchCmd.Text = SystemEngine.GetRecommendedCs2LaunchOptions(hwProfile);
            if (txtCs2LaunchNote != null)
            {
                txtCs2LaunchNote.Text = hwProfile.IsAmdCpu
                    ? string.Format("Calculado para {0} núcleos físicos. Evite '-high' em processadores AMD Ryzen (causa micro-stutters no Source 2).", hwProfile.CpuCores)
                    : string.Format("Calculado automaticamente para {0} núcleos físicos ({1}). Evite '-high' para preservar estabilidade de áudio e rede.", hwProfile.CpuCores, hwProfile.CpuVendorLabel);
            }

            if (txtCs2VideoHeader != null)
                txtCs2VideoHeader.Text = string.Format("Ajustes de Vídeo & Driver ({0})", hwProfile.GpuName);

            if (panelCs2VideoTips != null)
            {
                panelCs2VideoTips.Children.Clear();
                List<string> vidTips = new List<string>();
                vidTips.Add("• Contraste dos Jogadores: Ativado  |  Qualidade Global de Sombras: Alto");
                vidTips.Add("• Modelos/Texturas: Baixo  |  Shaders & Partículas: Baixo  |  Oclusão de Ambiente: Desativado");
                vidTips.Add("• MSAA: 2x ou 4x  |  Filtragem Anisotrópica: 4x  |  HDR: Desempenho  |  FSR: Desativado");

                if (hwProfile.IsNvidiaGpu)
                {
                    vidTips.Add("• NVIDIA Reflex Baixa Latência (In-Game): Ativado + Boost (reduz drasticamente o input lag)");
                    vidTips.Add("• Painel NVIDIA: Gerenciamento de Energia = Preferência por desempenho máximo • Filtragem = Alto Desempenho • G-Sync + V-Sync Off");
                }
                else if (hwProfile.IsAmdGpu)
                {
                    vidTips.Add("• AMD Adrenalin: Radeon Anti-Lag Ativado  •  Radeon Chill Desativado  •  Enhanced Sync Desativado");
                    vidTips.Add("• Qualidade de Filtragem de Textura: Desempenho  •  Otimização de Formato de Superfície: Ativado");
                }
                else
                {
                    vidTips.Add("• Driver Gráfico: Modo de Baixa Latência Ativado  •  V-Sync Desativado  •  Energia em Alto Desempenho");
                }

                foreach (string vt in vidTips)
                    panelCs2VideoTips.Children.Add(new TextBlock { Text = vt, FontSize = 11, Foreground = SwissPalette.BrushTextSecondary, Margin = new Thickness(0, 2, 0, 2), TextWrapping = TextWrapping.Wrap });
            }
        }

        private void SelectCs2Profile(int idx)
        {
            selectedCs2Profile = idx;
            for (int i = 0; i < cs2ProfileCards.Count; i++)
            {
                StackPanel psp = (StackPanel)cs2ProfileCards[i].Child;
                StackPanel pHead = (StackPanel)psp.Children[0];
                System.Windows.Shapes.Path pIco = (System.Windows.Shapes.Path)pHead.Children[0];
                TextBlock t1 = (TextBlock)pHead.Children[1];
                TextBlock t2 = (TextBlock)psp.Children[1];
                if (i == idx)
                {
                    cs2ProfileCards[i].Background = SwissPalette.BrushAccent;
                    cs2ProfileCards[i].BorderBrush = SwissPalette.BrushAccent;
                    pIco.Stroke = SwissPalette.BrushPrimaryBg;
                    t1.Foreground = SwissPalette.BrushPrimaryBg;
                    t2.Foreground = SwissPalette.BrushPrimaryBg;
                }
                else
                {
                    cs2ProfileCards[i].Background = SwissPalette.BrushSurface;
                    cs2ProfileCards[i].BorderBrush = SwissPalette.BrushBorderHairline;
                    pIco.Stroke = SwissPalette.BrushAccent;
                    t1.Foreground = SwissPalette.BrushTextPrimary;
                    t2.Foreground = SwissPalette.BrushTextSecondary;
                }
            }
            if (txtCs2Preview != null) txtCs2Preview.Text = SystemEngine.GenerateCs2Autoexec(idx, hwProfile);
            RefreshCs2HardwareRecommendations();
        }

        // =========================================================================
        // VIEW 4: LIMPEZA PROFUNDA (TEMPORÁRIOS + CACHES + RESTOS DE APPS)
        // =========================================================================
        private Grid BuildView4_DeepClean()
        {
            Grid view = new Grid();
            view.RowDefinitions.Add(new RowDefinition { Height = new GridLength(58) });
            view.RowDefinitions.Add(new RowDefinition { Height = GridLength.Auto });
            view.RowDefinitions.Add(new RowDefinition { Height = new GridLength(44) });
            view.RowDefinitions.Add(new RowDefinition { Height = new GridLength(1, GridUnitType.Star) });

            Grid head = new Grid();
            head.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });
            head.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });

            StackPanel spTitle = new StackPanel { VerticalAlignment = VerticalAlignment.Center };
            spTitle.Children.Add(new TextBlock { Text = "LIMPEZA PROFUNDA", FontSize = 18, FontWeight = FontWeights.Bold, Foreground = SwissPalette.BrushTextPrimary });
            spTitle.Children.Add(new TextBlock { Text = "Temporários, caches de GPU/navegadores/launchers e resíduos de apps removidos.", FontSize = 11, Foreground = SwissPalette.BrushTextSecondary, Margin = new Thickness(0, 2, 0, 0) });
            Grid.SetColumn(spTitle, 0);
            head.Children.Add(spTitle);

            Button btnRescan = CreateSecondarySwissButton("REANALISAR ↻", 32, delegate { ScanAllCleanTargets(); }, false);
            btnRescan.VerticalAlignment = VerticalAlignment.Center;
            Grid.SetColumn(btnRescan, 1);
            head.Children.Add(btnRescan);
            Grid.SetRow(head, 0);
            view.Children.Add(head);

            // Summary Neon Pod
            Border sumBox = CreateModernCard(true);
            sumBox.BorderBrush = SwissPalette.BrushAccent;
            sumBox.BorderThickness = new Thickness(2, 1, 1, 1);
            sumBox.Padding = new Thickness(18, 15, 18, 15);
            sumBox.Margin = new Thickness(0, 4, 0, 12);
            Grid sumGrid = new Grid();
            sumGrid.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });
            sumGrid.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });

            StackPanel sumSp = new StackPanel { VerticalAlignment = VerticalAlignment.Center };
            txtDeepCleanTotal = new TextBlock { Text = "Analisando sistema...", FontFamily = SwissPalette.FontMono, FontSize = 19, FontWeight = FontWeights.Bold, Foreground = SwissPalette.BrushTextPrimary };
            txtDeepCleanSub = new TextBlock { Text = "Escaneando pastas temporárias, caches e resíduos órfãos...", FontSize = 11, Foreground = SwissPalette.BrushTextSecondary, Margin = new Thickness(0, 4, 0, 0) };
            pbDeepClean = new ProgressBar { Height = 5, Maximum = 100, Value = 0, Foreground = SwissPalette.BrushAccent, Background = SwissPalette.BrushBorderHairline, BorderThickness = new Thickness(0), Margin = new Thickness(0, 10, 18, 0), Visibility = Visibility.Collapsed };
            txtDeepCleanStatus = new TextBlock { Text = "", FontFamily = SwissPalette.FontMono, FontSize = 10.5, Foreground = SwissPalette.BrushAccent, Margin = new Thickness(0, 6, 0, 0), Visibility = Visibility.Collapsed };
            sumSp.Children.Add(txtDeepCleanTotal);
            sumSp.Children.Add(txtDeepCleanSub);
            sumSp.Children.Add(pbDeepClean);
            sumSp.Children.Add(txtDeepCleanStatus);
            Grid.SetColumn(sumSp, 0);
            sumGrid.Children.Add(sumSp);

            Button btnExecuteClean = CreatePrimarySwissButton("LIMPAR SELECIONADOS", 36, delegate { ExecuteDeepCleanSelected(); });
            btnExecuteClean.VerticalAlignment = VerticalAlignment.Center;
            Grid.SetColumn(btnExecuteClean, 1);
            sumGrid.Children.Add(btnExecuteClean);
            sumBox.Child = sumGrid;
            Grid.SetRow(sumBox, 1);
            view.Children.Add(sumBox);

            // Swiss Segmented Control Bar
            Border segOuter = new Border
            {
                Background = SwissPalette.BrushSurface,
                BorderBrush = SwissPalette.BrushBorderHairline,
                BorderThickness = new Thickness(1),
                CornerRadius = new CornerRadius(0),
                Padding = new Thickness(2),
                HorizontalAlignment = HorizontalAlignment.Left,
                VerticalAlignment = VerticalAlignment.Center,
                Margin = new Thickness(0, 0, 0, 8)
            };
            StackPanel tabRow = new StackPanel { Orientation = Orientation.Horizontal };
            cleanTabButtons.Clear();
            cleanTabPanels.Clear();

            string[] tabTitles = new string[] { "TEMPORÁRIOS", "CACHES", "RESTOS DE APPS" };
            for (int i = 0; i < 3; i++)
            {
                int tIdx = i;
                Border tb = new Border { CornerRadius = new CornerRadius(0), Padding = new Thickness(16, 6, 16, 6), Cursor = Cursors.Hand };
                tb.Child = new TextBlock { Text = tabTitles[i], FontFamily = SwissPalette.FontMono, FontSize = 10.5, FontWeight = FontWeights.Bold, Foreground = SwissPalette.BrushTextSecondary };
                tb.MouseLeftButtonDown += delegate(object s, MouseButtonEventArgs e) { e.Handled = true; SwitchCleanSubTab(tIdx); };
                cleanTabButtons.Add(tb);
                tabRow.Children.Add(tb);
            }
            segOuter.Child = tabRow;
            Grid.SetRow(segOuter, 2);
            view.Children.Add(segOuter);

            // List Container
            Border listCard = CreateModernCard(false);
            listCard.Padding = new Thickness(14);
            Grid tabsContainer = new Grid();

            ScrollViewer svTemp = new ScrollViewer { VerticalScrollBarVisibility = ScrollBarVisibility.Auto };
            panelTempItems = new StackPanel();
            svTemp.Content = panelTempItems;

            ScrollViewer svCache = new ScrollViewer { VerticalScrollBarVisibility = ScrollBarVisibility.Auto, Visibility = Visibility.Collapsed };
            panelCacheItems = new StackPanel();
            svCache.Content = panelCacheItems;

            ScrollViewer svLeft = new ScrollViewer { VerticalScrollBarVisibility = ScrollBarVisibility.Auto, Visibility = Visibility.Collapsed };
            StackPanel leftRoot = new StackPanel();
            txtLeftoverHeader = new TextBlock
            {
                Text = "Pastas órfãs em AppData/ProgramData, entradas quebradas de registro e atalhos inválidos. Por segurança, pastas órfãs iniciam desmarcadas para revisão.",
                FontSize = 10.5,
                Foreground = SwissPalette.BrushTextSecondary,
                TextWrapping = TextWrapping.Wrap,
                Margin = new Thickness(4, 2, 4, 10)
            };
            panelLeftoverItems = new StackPanel();
            leftRoot.Children.Add(txtLeftoverHeader);
            leftRoot.Children.Add(panelLeftoverItems);
            svLeft.Content = leftRoot;

            tabsContainer.Children.Add(svTemp);
            tabsContainer.Children.Add(svCache);
            tabsContainer.Children.Add(svLeft);
            cleanTabPanels.Add(svTemp);
            cleanTabPanels.Add(svCache);
            cleanTabPanels.Add(svLeft);

            listCard.Child = tabsContainer;
            Grid.SetRow(listCard, 3);
            view.Children.Add(listCard);

            SwitchCleanSubTab(0);
            viewPanels.Add(view);
            return view;
        }

        private void SwitchCleanSubTab(int idx)
        {
            cleanSubTab = idx;
            for (int i = 0; i < cleanTabButtons.Count; i++)
            {
                bool active = (i == idx);
                TextBlock txt = (TextBlock)cleanTabButtons[i].Child;
                cleanTabButtons[i].Background = active ? SwissPalette.BrushAccent : Brushes.Transparent;
                txt.Foreground = active ? SwissPalette.BrushPrimaryBg : SwissPalette.BrushTextSecondary;
                txt.FontWeight = active ? FontWeights.Bold : FontWeights.Medium;
                cleanTabPanels[i].Visibility = active ? Visibility.Visible : Visibility.Collapsed;
            }
        }

        private void ScanAllCleanTargets()
        {
            if (txtDeepCleanTotal != null) txtDeepCleanTotal.Text = "Escaneando sistema...";
            if (txtDeepCleanStatus != null) { txtDeepCleanStatus.Text = ""; txtDeepCleanStatus.Visibility = Visibility.Collapsed; }

            ThreadPool.QueueUserWorkItem(delegate {
                List<CleanTargetItem> tempCache = SystemEngine.ScanTempAndCacheTargets();
                List<CleanTargetItem> leftovers = SystemEngine.ScanUninstalledAppLeftovers();

                Dispatcher.Invoke((Action)delegate {
                    scannedTempCache = tempCache;
                    scannedLeftovers = leftovers;
                    PopulateCleanUI();
                });
            });
        }

        private void PopulateCleanUI()
        {
            cleanCheckBoxes.Clear();
            if (panelTempItems != null) panelTempItems.Children.Clear();
            if (panelCacheItems != null) panelCacheItems.Children.Clear();
            if (panelLeftoverItems != null) panelLeftoverItems.Children.Clear();

            long totalTemp = 0;
            long totalCache = 0;
            long totalLeft = 0;

            foreach (CleanTargetItem item in scannedTempCache)
            {
                if (item.Category == "Temp")
                {
                    totalTemp += item.SizeBytes;
                    if (panelTempItems != null) panelTempItems.Children.Add(CreateCleanItemRow(item));
                }
                else
                {
                    totalCache += item.SizeBytes;
                    if (panelCacheItems != null) panelCacheItems.Children.Add(CreateCleanItemRow(item));
                }
            }

            if (scannedLeftovers.Count == 0 && panelLeftoverItems != null)
            {
                panelLeftoverItems.Children.Add(new TextBlock { Text = "Nenhum resíduo órfão relevante encontrado.", Foreground = SwissPalette.BrushTextSecondary, FontSize = 12, Margin = new Thickness(6, 12, 6, 12) });
            }
            else
            {
                foreach (CleanTargetItem item in scannedLeftovers)
                {
                    totalLeft += item.SizeBytes;
                    if (panelLeftoverItems != null) panelLeftoverItems.Children.Add(CreateCleanItemRow(item));
                }
            }

            long grandTotal = totalTemp + totalCache + totalLeft;
            if (txtCleanSize != null) txtCleanSize.Text = SystemEngine.FormatBytes(totalTemp + totalCache);
            if (txtDeepCleanTotal != null) txtDeepCleanTotal.Text = SystemEngine.FormatBytes(grandTotal) + " encontrados";
            if (txtDeepCleanSub != null)
            {
                txtDeepCleanSub.Text = string.Format("Temporários: {0}  •  Caches: {1}  •  Restos de apps: {2} ({3} itens)",
                    SystemEngine.FormatBytes(totalTemp), SystemEngine.FormatBytes(totalCache), SystemEngine.FormatBytes(totalLeft), scannedLeftovers.Count);
            }
        }

        private Border CreateCleanItemRow(CleanTargetItem item)
        {
            CleanTargetItem target = item;
            Border b = CreateSwissRowBorder();

            Grid g = new Grid();
            g.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });
            g.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });
            g.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(95) });
            g.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(46) });

            string icoPath = target.Category == "Temp"
                ? "M14 2H6a2 2 0 0 0-2 2v16a2 2 0 0 0 2 2h12a2 2 0 0 0 2-2V8z M14 2v6h6 M9 15h6"
                : (target.Category == "Cache"
                    ? "M12 2C6.48 2 2 4.02 2 6.5S6.48 11 12 11s10-2.02 10-4.5S17.52 2 12 2z M2 12c0 2.48 4.48 4.5 10 4.5s10-2.02 10-4.5 M2 6.5v11C2 19.98 6.48 22 12 22s10-2.02 10-4.5v-11"
                    : "M3 6h18 M19 6v14a2 2 0 0 1-2 2H7a2 2 0 0 1-2-2V6 M8 6V4a2 2 0 0 1 2-2h4a2 2 0 0 1 2 2v2");
            Border icoBadge = CreateLucideIconBadge(icoPath, target.SizeBytes > 50 * 1024 * 1024);
            Grid.SetColumn(icoBadge, 0);
            g.Children.Add(icoBadge);

            StackPanel info = new StackPanel { VerticalAlignment = VerticalAlignment.Center };
            string titleText = target.Name + (target.RequiresAdmin ? " [Admin]" : "");
            info.Children.Add(new TextBlock { Text = titleText, FontSize = 12, FontWeight = FontWeights.SemiBold, Foreground = SwissPalette.BrushTextPrimary });
            info.Children.Add(new TextBlock { Text = target.Description, FontSize = 10, Foreground = SwissPalette.BrushTextSecondary, TextWrapping = TextWrapping.Wrap, Margin = new Thickness(0, 2, 0, 0) });
            Grid.SetColumn(info, 1);
            g.Children.Add(info);

            string rightText = target.IsSpecialAction && target.SizeBytes == 0 ? "Ação" : SystemEngine.FormatBytes(target.SizeBytes);
            TextBlock tbSz = new TextBlock
            {
                Text = rightText,
                FontFamily = SwissPalette.FontMono,
                FontSize = 11,
                FontWeight = FontWeights.Bold,
                Foreground = target.SizeBytes > 50 * 1024 * 1024 ? SwissPalette.BrushAccent : SwissPalette.BrushTextSecondary,
                HorizontalAlignment = HorizontalAlignment.Right,
                VerticalAlignment = VerticalAlignment.Center,
                Margin = new Thickness(0, 0, 12, 0)
            };
            Grid.SetColumn(tbSz, 2);
            g.Children.Add(tbSz);

            CheckBox cb = new CheckBox { IsChecked = target.Selected, VerticalAlignment = VerticalAlignment.Center, HorizontalAlignment = HorizontalAlignment.Right };
            cb.Checked += delegate { target.Selected = true; };
            cb.Unchecked += delegate { target.Selected = false; };
            cleanCheckBoxes[target.Id] = cb;
            Grid.SetColumn(cb, 3);
            g.Children.Add(cb);

            b.Child = g;
            return b;
        }

        private void ExecuteDeepCleanSelected()
        {
            List<CleanTargetItem> all = new List<CleanTargetItem>();
            all.AddRange(scannedTempCache);
            all.AddRange(scannedLeftovers);

            int selCount = 0;
            foreach (CleanTargetItem it in all) if (it.Selected) selCount++;
            if (selCount == 0)
            {
                ShowToast("Nada Selecionado", "Ative ao menos um item para limpar.", false);
                return;
            }

            if (pbDeepClean != null) { pbDeepClean.Visibility = Visibility.Visible; pbDeepClean.Value = 35; }
            if (txtDeepCleanStatus != null) { txtDeepCleanStatus.Text = "Executando limpeza profunda..."; txtDeepCleanStatus.Visibility = Visibility.Visible; }

            ThreadPool.QueueUserWorkItem(delegate {
                int delFiles, delItems;
                long freed = SystemEngine.ExecuteCleanItems(all, out delFiles, out delItems);
                List<CleanTargetItem> newTC = SystemEngine.ScanTempAndCacheTargets();
                List<CleanTargetItem> newLeft = SystemEngine.ScanUninstalledAppLeftovers();

                Dispatcher.Invoke((Action)delegate {
                    scannedTempCache = newTC;
                    scannedLeftovers = newLeft;
                    PopulateCleanUI();
                    if (pbDeepClean != null) pbDeepClean.Value = 100;
                    if (txtDeepCleanStatus != null) { txtDeepCleanStatus.Text = string.Format("Concluído • {0} liberados ({1} arquivos removidos).", SystemEngine.FormatBytes(freed), delFiles); txtDeepCleanStatus.Visibility = Visibility.Visible; }
                    if (btnCleanFiles != null) btnCleanFiles.Content = "Limpo";
                    ShowToast("Limpeza Concluída", string.Format("{0} liberados em {1} categorias.", SystemEngine.FormatBytes(freed), delItems), true);
                });
            });
        }

        // =========================================================================
        // VIEW 5: MEU HARDWARE (100% UNIVERSAL AMD / INTEL / NVIDIA + REAL TOGGLES)
        // =========================================================================
        private Grid BuildView5_HardwareBoost()
        {
            Grid view = new Grid();
            view.RowDefinitions.Add(new RowDefinition { Height = new GridLength(60) });
            view.RowDefinitions.Add(new RowDefinition { Height = new GridLength(1, GridUnitType.Star) });

            Grid head = new Grid();
            head.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });
            head.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });

            StackPanel spTitle = new StackPanel { VerticalAlignment = VerticalAlignment.Center };
            spTitle.Children.Add(new TextBlock { Text = "MEU HARDWARE", FontSize = 18, FontWeight = FontWeights.Bold, Foreground = SwissPalette.BrushTextPrimary });
            txtHwSubtitle = new TextBlock { Text = "Ajustes inteligentes em tempo real para CPUs AMD/Intel, GPUs NVIDIA/Radeon e SSDs.", FontSize = 11, Foreground = SwissPalette.BrushTextSecondary, Margin = new Thickness(0, 2, 0, 0) };
            spTitle.Children.Add(txtHwSubtitle);
            Grid.SetColumn(spTitle, 0);
            head.Children.Add(spTitle);

            Button btnOptimizeHw = CreatePrimarySwissButton("OTIMIZAR HARDWARE", 34, delegate {
                ThreadPool.QueueUserWorkItem(delegate {
                    string plan = SystemEngine.ActivateBestPowerPlan();
                    if (hwProfile == null || !hwProfile.IsHybridIntelCpu) SystemEngine.SetCoreParkingDisabled(true);
                    SystemEngine.SetPciePowerSavingOff(true);
                    if (SystemEngine.IsAdministrator())
                    {
                        SystemEngine.SetMpoDisabled(true);
                        SystemEngine.SetHagsEnabled(true);
                    }
                    HardwareProfile updated = SystemEngine.DetectHardware();
                    Dispatcher.Invoke((Action)delegate {
                        hwProfile = updated;
                        RefreshHardwareView();
                        RefreshWinOptimizerStatus();
                        ShowToast("Hardware Otimizado", "Ajustes recomendados aplicados para " + hwProfile.CpuVendorLabel + " & " + hwProfile.GpuVendorLabel + ".", true);
                    });
                });
            });
            btnOptimizeHw.VerticalAlignment = VerticalAlignment.Center;
            Grid.SetColumn(btnOptimizeHw, 1);
            head.Children.Add(btnOptimizeHw);

            Grid.SetRow(head, 0);
            view.Children.Add(head);

            ScrollViewer scroller = new ScrollViewer { VerticalScrollBarVisibility = ScrollBarVisibility.Auto };
            StackPanel stack = new StackPanel { Margin = new Thickness(0, 4, 8, 10) };

            // Smart Monitor Hz Alert Banner
            bannerMonitorAlert = new Border
            {
                Background = SwissPalette.BrushAccent,
                CornerRadius = new CornerRadius(0),
                Padding = new Thickness(16, 12, 16, 12),
                Margin = new Thickness(0, 0, 0, 12),
                Visibility = Visibility.Collapsed
            };
            Grid monG = new Grid();
            monG.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });
            monG.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });
            txtMonitorAlertDesc = new TextBlock { Text = "", Foreground = SwissPalette.BrushPrimaryBg, FontSize = 11.5, FontWeight = FontWeights.SemiBold, TextWrapping = TextWrapping.Wrap, VerticalAlignment = VerticalAlignment.Center };
            Grid.SetColumn(txtMonitorAlertDesc, 0);
            monG.Children.Add(txtMonitorAlertDesc);

            btnFixHzAlert = new Button
            {
                Content = "AJUSTAR HZ",
                Height = 30,
                Foreground = SwissPalette.BrushAccent,
                FontFamily = SwissPalette.FontMono,
                FontWeight = FontWeights.Bold,
                FontSize = 10.5,
                Cursor = Cursors.Hand,
                Margin = new Thickness(12, 0, 0, 0)
            };
            ControlTemplate blkTpl = new ControlTemplate(typeof(Button));
            FrameworkElementFactory blkBd = new FrameworkElementFactory(typeof(Border));
            blkBd.SetValue(Border.CornerRadiusProperty, new CornerRadius(0));
            blkBd.SetValue(Border.BackgroundProperty, SwissPalette.BrushPrimaryBg);
            blkBd.SetValue(Border.PaddingProperty, new Thickness(14, 0, 14, 0));
            FrameworkElementFactory blkCp = new FrameworkElementFactory(typeof(ContentPresenter));
            blkCp.SetValue(ContentPresenter.HorizontalAlignmentProperty, HorizontalAlignment.Center);
            blkCp.SetValue(ContentPresenter.VerticalAlignmentProperty, VerticalAlignment.Center);
            blkBd.AppendChild(blkCp);
            blkTpl.VisualTree = blkBd;
            btnFixHzAlert.Template = blkTpl;
            btnFixHzAlert.Click += delegate { try { Process.Start("ms-settings:display-advanced"); } catch { } };

            Grid.SetColumn(btnFixHzAlert, 1);
            monG.Children.Add(btnFixHzAlert);
            bannerMonitorAlert.Child = monG;
            stack.Children.Add(bannerMonitorAlert);

            // Interactive Dedicated Hardware Controls
            Border hwActionsCard = CreateModernCard(false);
            hwActionsCard.Padding = new Thickness(16);
            hwActionsCard.Margin = new Thickness(0, 0, 0, 12);
            StackPanel hwActSp = new StackPanel();

            Grid hwCardHead = new Grid { Margin = new Thickness(0, 0, 0, 8) };
            hwCardHead.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });
            hwCardHead.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });

            StackPanel hwCardTitles = new StackPanel();
            hwCardTitles.Children.Add(new TextBlock { Text = "CONTROLES DEDICADOS DE HARDWARE", FontFamily = SwissPalette.FontMono, FontSize = 11, FontWeight = FontWeights.Bold, Foreground = SwissPalette.BrushTextMuted });
            hwCardTitles.Children.Add(new TextBlock { Text = "Ative ou desative ajustes de baixo nível para CPU, GPU e SSD com leitura instantânea do Windows.", FontSize = 10.5, Foreground = SwissPalette.BrushTextSecondary, Margin = new Thickness(0, 2, 0, 0) });
            Grid.SetColumn(hwCardTitles, 0);
            hwCardHead.Children.Add(hwCardTitles);

            if (!SystemEngine.IsAdministrator())
            {
                Button btnHwAdmin = CreateSecondarySwissButton("MODO ADMIN (MPO/HAGS)", 28, delegate {
                    if (SystemEngine.RestartAsAdmin()) this.Close();
                }, true);
                btnHwAdmin.VerticalAlignment = VerticalAlignment.Center;
                btnHwAdmin.Margin = new Thickness(10, 0, 0, 0);
                Grid.SetColumn(btnHwAdmin, 1);
                hwCardHead.Children.Add(btnHwAdmin);
            }
            hwActSp.Children.Add(hwCardHead);

            txtHwActionFeedback = new TextBlock
            {
                Text = "",
                FontFamily = SwissPalette.FontMono,
                FontSize = 10.5,
                FontWeight = FontWeights.Bold,
                Foreground = SwissPalette.BrushAccent,
                Margin = new Thickness(2, 0, 0, 8),
                Visibility = Visibility.Collapsed
            };
            hwActSp.Children.Add(txtHwActionFeedback);

            // 1. Core Parking Toggle
            hwActSp.Children.Add(CreateHwToggleRow(
                "M4 4h16v16H4z M9 9h6v6H9z M9 1v3 M15 1v3 M9 20v3 M15 20v3 M20 9h3 M20 15h3 M1 9h3 M1 15h3",
                "CPU • Desativar Core Parking (100% Núcleos Ativos)",
                "Impede o Windows de pausar núcleos ociosos durante jogos, reduzindo quedas de 1% Low FPS.",
                out chkHwCoreParking, out badgeHwCoreParking, out descHwCoreParking,
                delegate(bool on) {
                    bool ok = SystemEngine.SetCoreParkingDisabled(on);
                    SyncHardwareControlStates();
                    string msg = ok
                        ? (on ? "● Core Parking desativado — 100% dos núcleos ativos no plano atual." : "○ Core Parking restaurado para o padrão (5% mínimo).")
                        : "Não foi possível alterar o plano de energia atual (tente em Modo Admin).";
                    SetHwInlineFeedback(msg);
                    ShowToast(ok ? "CPU Atualizada" : "Aviso", msg, ok);
                }
            ));

            // 2. PCIe Power Saving Off Toggle
            TextBlock dummyPcieDesc;
            hwActSp.Children.Add(CreateHwToggleRow(
                "M13 2L3 14h9l-1 8 10-12h-9l1-8z",
                "GPU • Desativar Economia de Energia PCI Express",
                "Evita quedas de clock e latência no barramento PCIe em placas AMD Radeon e NVIDIA GeForce.",
                out chkHwPcieOff, out badgeHwPcieOff, out dummyPcieDesc,
                delegate(bool on) {
                    bool ok = SystemEngine.SetPciePowerSavingOff(on);
                    SyncHardwareControlStates();
                    string msg = ok
                        ? (on ? "● Economia PCI Express desativada (ASPM Off — desempenho máximo)." : "○ Economia moderada PCI Express restaurada.")
                        : "Não foi possível alterar a política PCIe (tente em Modo Admin).";
                    SetHwInlineFeedback(msg);
                    ShowToast(ok ? "PCIe Atualizado" : "Aviso", msg, ok);
                }
            ));

            // 3. MPO Fix Toggle [Admin]
            TextBlock dummyMpoDesc;
            hwActSp.Children.Add(CreateHwToggleRow(
                "M2 3h20v14H2z M8 21h8 M12 17v4",
                "GPU/DWM • Desativar MPO (Multi-Plane Overlay) [Admin]",
                "Elimina travamentos em Alt+Tab, vídeos engasgando em 2º monitor e tela preta (AMD & NVIDIA).",
                out chkHwMpoOff, out badgeHwMpoOff, out dummyMpoDesc,
                delegate(bool on) {
                    if (!SystemEngine.IsAdministrator())
                    {
                        SyncHardwareControlStates();
                        string req = "Requer Modo Administrador — clique em 'Modo Admin' acima para alterar o MPO.";
                        SetHwInlineFeedback(req);
                        ShowToast("Requer Admin", req, false);
                        return;
                    }
                    bool ok = SystemEngine.SetMpoDisabled(on);
                    RefreshWinOptimizerStatus();
                    string msg = ok
                        ? (on ? "● MPO desativado no Registro (reinicie o PC para aplicar)." : "○ MPO restaurado para o padrão (reinicie o PC).")
                        : "Falha ao gravar MPO no Registro.";
                    SetHwInlineFeedback(msg);
                    ShowToast("MPO Atualizado", msg, ok);
                }
            ));

            // 4. HAGS Toggle [Admin]
            TextBlock dummyHagsDesc;
            hwActSp.Children.Add(CreateHwToggleRow(
                "M12 2L2 7l10 5 10-5-10-5z M2 17l10 5 10-5 M2 12l10 5 10-5",
                "GPU • HAGS (Agendamento Acelerado por Hardware) [Admin]",
                "Transfere gerenciamento de fila da VRAM para a GPU (recomendado para NVIDIA RTX/GTX e AMD recentes).",
                out chkHwHags, out badgeHwHags, out dummyHagsDesc,
                delegate(bool on) {
                    if (!SystemEngine.IsAdministrator())
                    {
                        SyncHardwareControlStates();
                        string req = "Requer Modo Administrador — clique em 'Modo Admin' acima para alterar o HAGS.";
                        SetHwInlineFeedback(req);
                        ShowToast("Requer Admin", req, false);
                        return;
                    }
                    bool ok = SystemEngine.SetHagsEnabled(on);
                    SyncHardwareControlStates();
                    string msg = ok
                        ? (on ? "● HAGS ativado no Registro (reinicie o PC para aplicar)." : "○ HAGS desativado no Registro (reinicie o PC).")
                        : "Falha ao gravar HAGS no Registro.";
                    SetHwInlineFeedback(msg);
                    ShowToast("HAGS Atualizado", msg, ok);
                }
            ));

            // 5. SSD ReTrim Action Row
            Border trimRow = CreateSwissRowBorder();
            trimRow.Margin = new Thickness(0, 4, 0, 0);
            Grid tg = new Grid();
            tg.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });
            tg.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });
            tg.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });

            Border trimIco = CreateLucideIconBadge("M22 12H2 M5.45 5.11L2 12v6a2 2 0 0 0 2 2h16a2 2 0 0 0 2-2v-6", false);
            Grid.SetColumn(trimIco, 0);
            tg.Children.Add(trimIco);

            StackPanel tsp = new StackPanel { VerticalAlignment = VerticalAlignment.Center };
            tsp.Children.Add(new TextBlock { Text = "SSD • Otimizar Blocos com ReTrim (C:)", FontSize = 12, FontWeight = FontWeights.SemiBold, Foreground = SwissPalette.BrushTextPrimary });
            tsp.Children.Add(new TextBlock { Text = "Mantém a velocidade de leitura/escrita do SSD NVMe ou SATA sem desgastar a memória flash.", FontSize = 10, Foreground = SwissPalette.BrushTextSecondary, TextWrapping = TextWrapping.Wrap, Margin = new Thickness(0, 2, 0, 0) });
            Grid.SetColumn(tsp, 1);
            tg.Children.Add(tsp);

            btnHwTrimAction = CreateSecondarySwissButton("EXECUTAR RETRIM", 28, delegate {
                btnHwTrimAction.Content = "EXECUTANDO...";
                btnHwTrimAction.IsEnabled = false;
                ThreadPool.QueueUserWorkItem(delegate {
                    bool ok = SystemEngine.RunSsdTrim("C");
                    Dispatcher.Invoke((Action)delegate {
                        btnHwTrimAction.IsEnabled = true;
                        btnHwTrimAction.Content = ok ? "■ CONCLUÍDO" : "REQUER ADMIN";
                        ShowToast(ok ? "SSD Otimizado" : "Aviso TRIM", ok ? "Comando ReTrim concluído no disco C:." : "Execute em Modo Admin para rodar TRIM no SSD.", ok);
                    });
                });
            }, true);
            btnHwTrimAction.VerticalAlignment = VerticalAlignment.Center;
            btnHwTrimAction.Margin = new Thickness(12, 0, 0, 0);
            Grid.SetColumn(btnHwTrimAction, 2);
            tg.Children.Add(btnHwTrimAction);
            trimRow.Child = tg;
            hwActSp.Children.Add(trimRow);

            // 6. Core Isolation (P-Cores vs Background) Row
            Border isoRow = CreateSwissRowBorder();
            isoRow.Margin = new Thickness(0, 6, 0, 0);
            Grid ig = new Grid();
            ig.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });
            ig.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });
            ig.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });

            Border isoIco = CreateLucideIconBadge("M4 4h16v16H4z M9 9h6v6H9z M9 1v3 M15 1v3 M9 20v3 M15 20v3", true);
            Grid.SetColumn(isoIco, 0);
            ig.Children.Add(isoIco);

            StackPanel isp = new StackPanel { VerticalAlignment = VerticalAlignment.Center };
            isp.Children.Add(new TextBlock { Text = "CPU • Isolamento de Núcleos (P-Cores vs. Fundo)", FontSize = 12, FontWeight = FontWeights.SemiBold, Foreground = SwissPalette.BrushTextPrimary });
            txtCoreIsoTopology = new TextBlock { Text = SystemEngine.GetCoreIsolationTopologyLabel(hwProfile), FontFamily = SwissPalette.FontMono, FontSize = 9.5, Foreground = SwissPalette.BrushAccent, TextWrapping = TextWrapping.Wrap, Margin = new Thickness(0, 2, 0, 0) };
            isp.Children.Add(txtCoreIsoTopology);
            Grid.SetColumn(isp, 1);
            ig.Children.Add(isp);

            StackPanel isoBtns = new StackPanel { Orientation = Orientation.Horizontal, VerticalAlignment = VerticalAlignment.Center, Margin = new Thickness(12, 0, 0, 0) };
            Button btnIsoNow = CreatePrimarySwissButton("ISOLAR AGORA", 28, delegate {
                CoreIsolationSummary res = SystemEngine.ApplyCoreIsolation(null, hwProfile);
                SetHwInlineFeedback(res.Description);
                ShowToast(res.Supported ? "Núcleos Isolados" : "Aviso", res.Description, res.Supported);
            });
            Button btnIsoRestore = CreateSecondarySwissButton("RESTAURAR", 28, delegate {
                int r = SystemEngine.RestoreAllCoreAffinities();
                string msg = string.Format("Afinidade restaurada em {0} processos de fundo.", r);
                SetHwInlineFeedback(msg);
                ShowToast("Núcleos Restaurados", msg, true);
            }, false);
            btnIsoRestore.Margin = new Thickness(6, 0, 0, 0);
            isoBtns.Children.Add(btnIsoNow);
            isoBtns.Children.Add(btnIsoRestore);
            Grid.SetColumn(isoBtns, 2);
            ig.Children.Add(isoBtns);
            isoRow.Child = ig;
            hwActSp.Children.Add(isoRow);

            hwActionsCard.Child = hwActSp;
            stack.Children.Add(hwActionsCard);

            // Power Plans Card
            Border ppCard = CreateModernCard(false);
            ppCard.Padding = new Thickness(16);
            ppCard.Margin = new Thickness(0, 0, 0, 12);
            StackPanel ppSp = new StackPanel();
            ppSp.Children.Add(new TextBlock { Text = "PLANOS DE ENERGIA DO WINDOWS // CLIQUE PARA ATIVAR", FontFamily = SwissPalette.FontMono, FontSize = 11, FontWeight = FontWeights.Bold, Foreground = SwissPalette.BrushTextMuted, Margin = new Thickness(0, 0, 0, 10) });
            panelPowerPlans = new StackPanel();
            ppSp.Children.Add(panelPowerPlans);
            ppCard.Child = ppSp;
            stack.Children.Add(ppCard);

            panelHardwareCards = new StackPanel();
            stack.Children.Add(panelHardwareCards);

            scroller.Content = stack;
            Grid.SetRow(scroller, 1);
            view.Children.Add(scroller);

            RefreshHardwareView();
            viewPanels.Add(view);
            return view;
        }

        private Border CreateHwToggleRow(string iconPath, string title, string desc, out CheckBox cb, out TextBlock badge, out TextBlock descBlock, Action<bool> onToggle)
        {
            Border row = CreateSwissRowBorder();
            row.Margin = new Thickness(0, 3, 0, 4);

            Grid g = new Grid();
            g.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });
            g.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });
            g.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(100) });
            g.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(46) });

            Border icoBadge = CreateLucideIconBadge(iconPath, false);
            Grid.SetColumn(icoBadge, 0);
            g.Children.Add(icoBadge);

            StackPanel sp = new StackPanel { VerticalAlignment = VerticalAlignment.Center };
            sp.Children.Add(new TextBlock { Text = title, FontSize = 12, FontWeight = FontWeights.SemiBold, Foreground = SwissPalette.BrushTextPrimary });
            descBlock = new TextBlock { Text = desc, FontSize = 10, Foreground = SwissPalette.BrushTextSecondary, TextWrapping = TextWrapping.Wrap, Margin = new Thickness(0, 2, 0, 0) };
            sp.Children.Add(descBlock);
            Grid.SetColumn(sp, 1);
            g.Children.Add(sp);

            badge = new TextBlock { Text = "□ PADRÃO", FontFamily = SwissPalette.FontMono, FontSize = 10, FontWeight = FontWeights.Bold, Foreground = SwissPalette.BrushTextMuted, HorizontalAlignment = HorizontalAlignment.Right, VerticalAlignment = VerticalAlignment.Center, Margin = new Thickness(0, 0, 10, 0) };
            Grid.SetColumn(badge, 2);
            g.Children.Add(badge);

            CheckBox localCb = new CheckBox { VerticalAlignment = VerticalAlignment.Center, HorizontalAlignment = HorizontalAlignment.Right };
            localCb.Click += delegate {
                if (isUpdatingHwToggles) return;
                onToggle(localCb.IsChecked == true);
            };
            cb = localCb;
            Grid.SetColumn(localCb, 3);
            g.Children.Add(localCb);

            row.Child = g;
            return row;
        }

        private void SetHwInlineFeedback(string msg)
        {
            if (txtHwActionFeedback == null) return;
            txtHwActionFeedback.Text = msg;
            txtHwActionFeedback.Visibility = string.IsNullOrEmpty(msg) ? Visibility.Collapsed : Visibility.Visible;
        }

        private void SyncHardwareControlStates()
        {
            if (chkHwCoreParking == null) return;
            // Native Win32 PowrProf + Registry reads take <1ms so we update synchronously and deterministically!
            bool cpOff = SystemEngine.IsCoreParkingDisabled();
            bool pcieOff = SystemEngine.IsPciePowerSavingOff();
            bool mpoOff = SystemEngine.IsMpoDisabled();
            bool hagsOn = SystemEngine.IsHagsEnabled();
            bool isAdmin = SystemEngine.IsAdministrator();

            isUpdatingHwToggles = true;
            SetHwToggleVisual(chkHwCoreParking, badgeHwCoreParking, cpOff, "■ ATIVO", "□ PADRÃO");
            SetHwToggleVisual(chkHwPcieOff, badgeHwPcieOff, pcieOff, "■ ATIVO", "□ PADRÃO");
            SetHwToggleVisual(chkHwMpoOff, badgeHwMpoOff, mpoOff, "■ ATIVO", isAdmin ? "□ PADRÃO" : "ADMIN");
            SetHwToggleVisual(chkHwHags, badgeHwHags, hagsOn, "■ ATIVO", isAdmin ? "□ PADRÃO" : "ADMIN");
            isUpdatingHwToggles = false;
        }

        private void SetHwToggleVisual(CheckBox cb, TextBlock badge, bool active, string onText, string offText)
        {
            if (cb != null) cb.IsChecked = active;
            if (badge != null)
            {
                badge.Text = active ? onText : offText;
                badge.Foreground = active ? SwissPalette.BrushAccent : SwissPalette.BrushTextMuted;
            }
        }

        private void RefreshHardwareView()
        {
            if (hwProfile == null || panelHardwareCards == null) return;

            if (txtHwSubtitle != null)
                txtHwSubtitle.Text = string.Format("Perfil detectado: {0} ({1}C/{2}T) • {3}", hwProfile.CpuVendorLabel, hwProfile.CpuCores, hwProfile.CpuThreads, hwProfile.GpuVendorLabel);
            if (txtCoreIsoTopology != null)
                txtCoreIsoTopology.Text = SystemEngine.GetCoreIsolationTopologyLabel(hwProfile);

            if (descHwCoreParking != null && hwProfile.IsHybridIntelCpu)
                descHwCoreParking.Text = "Atenção (Intel Híbrido): Em CPUs Intel 12ª–14ª gen com P-Cores/E-Cores, o padrão do Windows geralmente funciona melhor com o Intel Thread Director.";

            if (bannerMonitorAlert != null)
            {
                if (hwProfile.MonitorMaxSupportedHz > hwProfile.MonitorRefreshHz)
                {
                    bannerMonitorAlert.Visibility = Visibility.Visible;
                    txtMonitorAlertDesc.Text = string.Format("Monitor operando em {0} Hz ({1}), mas suporta até {2} Hz. Ajuste nas Configurações Avançadas de Tela para máxima fluidez.",
                        hwProfile.MonitorRefreshHz, hwProfile.MonitorResolution, hwProfile.MonitorMaxSupportedHz);
                    if (btnFixHzAlert != null) btnFixHzAlert.Content = string.Format("Ajustar {0} Hz", hwProfile.MonitorMaxSupportedHz);
                }
                else
                {
                    bannerMonitorAlert.Visibility = Visibility.Collapsed;
                }
            }

            if (panelPowerPlans != null)
            {
                panelPowerPlans.Children.Clear();
                WrapPanel wp = new WrapPanel();
                foreach (PowerPlanItem pp in hwProfile.PowerPlans)
                {
                    PowerPlanItem item = pp;
                    Button btnP = item.IsActive
                        ? CreatePrimarySwissButton("■ " + item.Name.ToUpper(), 30, delegate { })
                        : CreateSecondarySwissButton(item.Name, 30, delegate {
                            if (SystemEngine.SetActivePowerPlan(item.Guid))
                            {
                                hwProfile.PowerPlans = SystemEngine.GetPowerPlans();
                                RefreshHardwareView();
                                ShowToast("Energia Atualizada", "Plano ativo: " + item.Name, true);
                            }
                        }, false);
                    btnP.Margin = new Thickness(0, 0, 8, 6);
                    wp.Children.Add(btnP);
                }
                panelPowerPlans.Children.Add(wp);
            }

            panelHardwareCards.Children.Clear();
            string cpuDetail = string.Format("{0} Núcleos / {1} Threads • Clock Base {2:F2} GHz{3}",
                hwProfile.CpuCores, hwProfile.CpuThreads, hwProfile.CpuMaxMhz / 1000.0,
                hwProfile.IsLowThreadCpu ? " • Dica: feche navegadores ao jogar" : "");
            panelHardwareCards.Children.Add(CreateSpecCard("M4 4h16v16H4z M9 9h6v6H9z M9 1v3 M15 1v3 M9 20v3 M15 20v3", "PROCESSADOR (" + hwProfile.CpuVendorLabel.ToUpper() + ")", hwProfile.CpuName, cpuDetail));

            string gpuVramText = hwProfile.GpuVramMb >= 1024 ? string.Format("{0:F0} GB VRAM", hwProfile.GpuVramMb / 1024.0) : hwProfile.GpuVramMb + " MB";
            panelHardwareCards.Children.Add(CreateSpecCard("M2 3h20v14H2z M8 21h8 M12 17v4", "PLACA DE VÍDEO (" + hwProfile.GpuVendorLabel.ToUpper() + ") & TELA", hwProfile.GpuName,
                string.Format("{0} • Driver {1} • {2} @ {3} Hz (Máx: {4} Hz)", gpuVramText, hwProfile.GpuDriver, hwProfile.MonitorResolution, hwProfile.MonitorRefreshHz, hwProfile.MonitorMaxSupportedHz)));

            panelHardwareCards.Children.Add(CreateSpecCard("M6 2v20 M18 2v20 M2 6h20 M2 18h20", "MEMÓRIA RAM",
                string.Format("{0} GB ({1} módulos)", hwProfile.RamTotalGb, hwProfile.RamModules),
                hwProfile.RamSpeedMhz > 0 ? string.Format("Frequência {0} MHz", hwProfile.RamSpeedMhz) : "Memória principal do sistema"));

            StringBuilder diskSb = new StringBuilder();
            foreach (DiskInfoItem d in hwProfile.Disks)
            {
                if (diskSb.Length > 0) diskSb.Append("   •   ");
                diskSb.Append(string.Format("{0} ({1}) {2:F0}/{3:F0} GB livres ({4:F0}% usado)", d.DriveLetter, d.Label, d.FreeGb, d.TotalGb, d.UsedPercent));
            }
            panelHardwareCards.Children.Add(CreateSpecCard("M22 12H2 M5.45 5.11L2 12v6a2 2 0 0 0 2 2h16a2 2 0 0 0 2-2v-6", "ARMAZENAMENTO", string.Format("{0} volumes ativos", hwProfile.Disks.Count), diskSb.ToString()));
            panelHardwareCards.Children.Add(CreateSpecCard("M5 12.55a11 11 0 0 1 14.08 0 M1.42 9a16 16 0 0 1 21.16 0 M8.53 16.11a6 6 0 0 1 6.95 0 M12 20h.01", "SISTEMA & REDE", hwProfile.OsName + " (Build " + hwProfile.OsBuild + ")", hwProfile.NetworkAdapter));

            SyncHardwareControlStates();
            RefreshCs2HardwareRecommendations();
        }

        private Border CreateSpecCard(string iconPath, string category, string title, string detail)
        {
            Border b = CreateModernCard(false);
            b.Margin = new Thickness(0, 3, 0, 5);
            b.Padding = new Thickness(16, 11, 16, 11);

            Grid g = new Grid();
            g.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });
            g.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });

            Border ico = CreateLucideIconBadge(iconPath, true);
            Grid.SetColumn(ico, 0);
            g.Children.Add(ico);

            StackPanel sp = new StackPanel();
            sp.Children.Add(new TextBlock { Text = category, FontFamily = SwissPalette.FontMono, FontSize = 9.5, FontWeight = FontWeights.Bold, Foreground = SwissPalette.BrushAccent });
            sp.Children.Add(new TextBlock { Text = title, FontSize = 13.5, FontWeight = FontWeights.SemiBold, Foreground = SwissPalette.BrushTextPrimary, Margin = new Thickness(0, 2, 0, 2) });
            sp.Children.Add(new TextBlock { Text = detail, FontSize = 11, Foreground = SwissPalette.BrushTextSecondary, TextWrapping = TextWrapping.Wrap });
            Grid.SetColumn(sp, 1);
            g.Children.Add(sp);

            b.Child = g;
            return b;
        }

        // =========================================================================
        // VIEW 6: PROCESSOS & INICIALIZAÇÃO
        // =========================================================================
        private Grid BuildView6_ProcessesStartup()
        {
            Grid view = new Grid();
            view.RowDefinitions.Add(new RowDefinition { Height = new GridLength(56) });
            view.RowDefinitions.Add(new RowDefinition { Height = new GridLength(42) });
            view.RowDefinitions.Add(new RowDefinition { Height = new GridLength(1, GridUnitType.Star) });

            Grid head = new Grid();
            head.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });
            head.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });

            StackPanel spTitle = new StackPanel { VerticalAlignment = VerticalAlignment.Center };
            spTitle.Children.Add(new TextBlock { Text = "PROCESSOS & BOOT", FontSize = 18, FontWeight = FontWeights.Bold, Foreground = SwissPalette.BrushTextPrimary });
            spTitle.Children.Add(new TextBlock { Text = "Encerre aplicativos em segundo plano e gerencie a inicialização do sistema.", FontSize = 11, Foreground = SwissPalette.BrushTextSecondary, Margin = new Thickness(0, 2, 0, 0) });
            Grid.SetColumn(spTitle, 0);
            head.Children.Add(spTitle);

            StackPanel btnRow = new StackPanel { Orientation = Orientation.Horizontal, VerticalAlignment = VerticalAlignment.Center };
            Button btnRefresh = CreateSecondarySwissButton("ATUALIZAR ↻", 32, delegate {
                if (procSubTab == 0) LoadProcessesFullList(); else LoadStartupFullList();
            }, false);
            btnRefresh.Margin = new Thickness(0, 0, 8, 0);
            btnRow.Children.Add(btnRefresh);
            btnRow.Children.Add(CreatePrimarySwissButton("FECHAR NÃO-ESSENCIAIS", 32, delegate { KillNonEssentialApps(); }));
            Grid.SetColumn(btnRow, 1);
            head.Children.Add(btnRow);

            Grid.SetRow(head, 0);
            view.Children.Add(head);

            // Segmented Control + Swiss Search Input
            Grid subBar = new Grid { Margin = new Thickness(0, 0, 0, 8) };
            subBar.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });
            subBar.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });

            Border segOuter = new Border
            {
                Background = SwissPalette.BrushSurface,
                BorderBrush = SwissPalette.BrushBorderHairline,
                BorderThickness = new Thickness(1),
                CornerRadius = new CornerRadius(0),
                Padding = new Thickness(2),
                VerticalAlignment = VerticalAlignment.Center
            };
            StackPanel tStack = new StackPanel { Orientation = Orientation.Horizontal };
            tabBtnProcs = new Border { CornerRadius = new CornerRadius(0), Padding = new Thickness(14, 5, 14, 5), Cursor = Cursors.Hand };
            tabBtnProcs.Child = new TextBlock { Text = "PROCESSOS ATIVOS", FontFamily = SwissPalette.FontMono, FontSize = 10.5, FontWeight = FontWeights.Bold, Foreground = SwissPalette.BrushTextSecondary };
            tabBtnProcs.MouseLeftButtonDown += delegate(object s, MouseButtonEventArgs e) { e.Handled = true; SwitchProcSubTab(0); };

            tabBtnStartup = new Border { CornerRadius = new CornerRadius(0), Padding = new Thickness(14, 5, 14, 5), Cursor = Cursors.Hand };
            tabBtnStartup.Child = new TextBlock { Text = "INICIALIZAÇÃO", FontFamily = SwissPalette.FontMono, FontSize = 10.5, FontWeight = FontWeights.Bold, Foreground = SwissPalette.BrushTextSecondary };
            tabBtnStartup.MouseLeftButtonDown += delegate(object s, MouseButtonEventArgs e) { e.Handled = true; SwitchProcSubTab(1); };

            tStack.Children.Add(tabBtnProcs);
            tStack.Children.Add(tabBtnStartup);
            segOuter.Child = tStack;
            Grid.SetColumn(segOuter, 0);
            subBar.Children.Add(segOuter);

            Border searchGlass = new Border
            {
                Width = 230,
                Height = 32,
                CornerRadius = new CornerRadius(2),
                Background = SwissPalette.BrushSurface,
                BorderBrush = SwissPalette.BrushBorderStrong,
                BorderThickness = new Thickness(1),
                HorizontalAlignment = HorizontalAlignment.Right,
                VerticalAlignment = VerticalAlignment.Center,
                Padding = new Thickness(10, 0, 10, 0)
            };
            Grid searchInner = new Grid();
            searchInner.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });
            searchInner.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });
            System.Windows.Shapes.Path searchIco = CreateLucideIcon("M11 19a8 8 0 1 0 0-16 8 8 0 0 0 0 16z M21 21l-4.35-4.35", SwissPalette.Accent, 13, 1.8);
            searchIco.Margin = new Thickness(0, 0, 8, 0);
            Grid.SetColumn(searchIco, 0);
            searchInner.Children.Add(searchIco);

            txtProcSearch = new TextBox
            {
                VerticalContentAlignment = VerticalAlignment.Center,
                Background = Brushes.Transparent,
                Foreground = SwissPalette.BrushTextPrimary,
                CaretBrush = SwissPalette.BrushAccent,
                FontFamily = SwissPalette.FontMono,
                BorderThickness = new Thickness(0),
                FontSize = 11,
                ToolTip = "Buscar processo..."
            };
            txtProcSearch.TextChanged += delegate { if (procSubTab == 0) LoadProcessesFullList(); };
            Grid.SetColumn(txtProcSearch, 1);
            searchInner.Children.Add(txtProcSearch);
            searchGlass.Child = searchInner;
            Grid.SetColumn(searchGlass, 1);
            subBar.Children.Add(searchGlass);

            Grid.SetRow(subBar, 1);
            view.Children.Add(subBar);

            Border cardList = CreateModernCard(false);
            cardList.Padding = new Thickness(16);
            Grid wrap = new Grid();

            ScrollViewer svP = new ScrollViewer { VerticalScrollBarVisibility = ScrollBarVisibility.Auto };
            listProcessesFull = new StackPanel();
            svP.Content = listProcessesFull;
            panelProcsWrap = svP;

            ScrollViewer svS = new ScrollViewer { VerticalScrollBarVisibility = ScrollBarVisibility.Auto, Visibility = Visibility.Collapsed };
            listStartupFull = new StackPanel();
            svS.Content = listStartupFull;
            panelStartupWrap = svS;

            wrap.Children.Add(svP);
            wrap.Children.Add(svS);
            cardList.Child = wrap;

            Grid.SetRow(cardList, 2);
            view.Children.Add(cardList);

            SwitchProcSubTab(0);
            viewPanels.Add(view);
            return view;
        }

        private void SwitchProcSubTab(int idx)
        {
            procSubTab = idx;
            TextBlock t0 = (TextBlock)tabBtnProcs.Child;
            TextBlock t1 = (TextBlock)tabBtnStartup.Child;
            tabBtnProcs.Background = idx == 0 ? SwissPalette.BrushAccent : Brushes.Transparent;
            t0.Foreground = idx == 0 ? SwissPalette.BrushPrimaryBg : SwissPalette.BrushTextSecondary;
            t0.FontWeight = idx == 0 ? FontWeights.Bold : FontWeights.Medium;

            tabBtnStartup.Background = idx == 1 ? SwissPalette.BrushAccent : Brushes.Transparent;
            t1.Foreground = idx == 1 ? SwissPalette.BrushPrimaryBg : SwissPalette.BrushTextSecondary;
            t1.FontWeight = idx == 1 ? FontWeights.Bold : FontWeights.Medium;

            panelProcsWrap.Visibility = idx == 0 ? Visibility.Visible : Visibility.Collapsed;
            panelStartupWrap.Visibility = idx == 1 ? Visibility.Visible : Visibility.Collapsed;

            if (idx == 0) LoadProcessesFullList(); else LoadStartupFullList();
        }

        private void LoadProcessesFullList()
        {
            if (listProcessesFull == null) return;
            string filter = txtProcSearch != null ? txtProcSearch.Text.Trim() : "";
            listProcessesFull.Children.Clear();

            Grid header = new Grid { Margin = new Thickness(4, 0, 10, 8) };
            header.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(220) });
            header.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(80) });
            header.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(120) });
            header.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });

            TextBlock h1 = new TextBlock { Text = "PROCESSO", FontFamily = SwissPalette.FontMono, FontWeight = FontWeights.Bold, FontSize = 9.5, Foreground = SwissPalette.BrushTextMuted };
            TextBlock h2 = new TextBlock { Text = "PID", FontFamily = SwissPalette.FontMono, FontWeight = FontWeights.Bold, FontSize = 9.5, Foreground = SwissPalette.BrushTextMuted };
            TextBlock h3 = new TextBlock { Text = "MEMÓRIA", FontFamily = SwissPalette.FontMono, FontWeight = FontWeights.Bold, FontSize = 9.5, Foreground = SwissPalette.BrushTextMuted };
            TextBlock h4 = new TextBlock { Text = "AÇÃO", FontFamily = SwissPalette.FontMono, FontWeight = FontWeights.Bold, FontSize = 9.5, Foreground = SwissPalette.BrushTextMuted, HorizontalAlignment = HorizontalAlignment.Right };
            Grid.SetColumn(h1, 0); Grid.SetColumn(h2, 1); Grid.SetColumn(h3, 2); Grid.SetColumn(h4, 3);
            header.Children.Add(h1); header.Children.Add(h2); header.Children.Add(h3); header.Children.Add(h4);
            listProcessesFull.Children.Add(header);

            ThreadPool.QueueUserWorkItem(delegate {
                Process[] procs = Process.GetProcesses();
                Array.Sort(procs, delegate(Process a, Process b) {
                    try { return b.WorkingSet64.CompareTo(a.WorkingSet64); } catch { return 0; }
                });

                List<Tuple<int, string, long>> rows = new List<Tuple<int, string, long>>();
                int myPid = Process.GetCurrentProcess().Id;
                foreach (Process p in procs)
                {
                    try
                    {
                        if (p.Id == myPid) continue;
                        if (p.WorkingSet64 < 12 * 1024 * 1024 && string.IsNullOrEmpty(filter)) continue;
                        if (!string.IsNullOrEmpty(filter) && p.ProcessName.IndexOf(filter, StringComparison.OrdinalIgnoreCase) < 0) continue;
                        rows.Add(new Tuple<int, string, long>(p.Id, p.ProcessName, p.WorkingSet64 / (1024 * 1024)));
                        if (rows.Count >= 40) break;
                    }
                    catch { }
                }

                Dispatcher.Invoke((Action)delegate {
                    foreach (Tuple<int, string, long> item in rows)
                    {
                        int pid = item.Item1;
                        string name = item.Item2;
                        long mb = item.Item3;

                        Border rowWrap = CreateSwissRowBorder();
                        rowWrap.Padding = new Thickness(12, 7, 12, 7);
                        rowWrap.Margin = new Thickness(0, 2, 6, 3);

                        Grid row = new Grid();
                        row.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(24) });
                        row.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(195) });
                        row.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(80) });
                        row.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(110) });
                        row.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });

                        System.Windows.Shapes.Path pIco = CreateLucideIcon("M4 17l6-6-6-6 M12 19h8", SwissPalette.Accent, 12, 1.8);
                        pIco.HorizontalAlignment = HorizontalAlignment.Left;
                        Grid.SetColumn(pIco, 0);

                        TextBlock c1 = new TextBlock { Text = name, Foreground = SwissPalette.BrushTextPrimary, FontSize = 11.5, FontWeight = FontWeights.Medium, VerticalAlignment = VerticalAlignment.Center };
                        TextBlock c2 = new TextBlock { Text = pid.ToString(), FontFamily = SwissPalette.FontMono, Foreground = SwissPalette.BrushTextMuted, FontSize = 10.5, VerticalAlignment = VerticalAlignment.Center };
                        TextBlock c3 = new TextBlock { Text = string.Format("{0} MB", mb), FontFamily = SwissPalette.FontMono, Foreground = SwissPalette.BrushAccent, FontSize = 10.5, FontWeight = FontWeights.Bold, VerticalAlignment = VerticalAlignment.Center };

                        Button btnKill = CreateSecondarySwissButton("FINALIZAR", 24, delegate {
                            try
                            {
                                Process target = Process.GetProcessById(pid);
                                target.Kill();
                                listProcessesFull.Children.Remove(rowWrap);
                                ShowToast("Encerrado", name + " foi finalizado.", true);
                            }
                            catch { ShowToast("Protegido", "Processo exige Modo Administrador.", false); }
                        }, false);
                        btnKill.HorizontalAlignment = HorizontalAlignment.Right;

                        Grid.SetColumn(c1, 1); Grid.SetColumn(c2, 2); Grid.SetColumn(c3, 3); Grid.SetColumn(btnKill, 4);
                        row.Children.Add(pIco); row.Children.Add(c1); row.Children.Add(c2); row.Children.Add(c3); row.Children.Add(btnKill);
                        rowWrap.Child = row;
                        listProcessesFull.Children.Add(rowWrap);
                    }
                });
            });
        }

        private void LoadStartupFullList()
        {
            if (listStartupFull == null) return;
            listStartupFull.Children.Clear();
            List<StartupEntryItem> entries = SystemEngine.GetStartupEntries();

            if (entries.Count == 0)
            {
                listStartupFull.Children.Add(new TextBlock { Text = "Nenhum item de inicialização encontrado.", Foreground = SwissPalette.BrushTextMuted, FontSize = 12 });
                return;
            }

            foreach (StartupEntryItem e in entries)
            {
                StartupEntryItem item = e;
                Border b = CreateSwissRowBorder();
                Grid g = new Grid();
                g.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });
                g.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });
                g.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(110) });
                g.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(105) });

                Border stIco = CreateLucideIconBadge("M18.36 6.64a9 9 0 1 1-12.73 0 M12 2v10", false);
                Grid.SetColumn(stIco, 0);
                g.Children.Add(stIco);

                StackPanel info = new StackPanel { VerticalAlignment = VerticalAlignment.Center };
                info.Children.Add(new TextBlock { Text = item.Name, FontSize = 12, FontWeight = FontWeights.SemiBold, Foreground = SwissPalette.BrushTextPrimary });
                info.Children.Add(new TextBlock { Text = item.Command, FontFamily = SwissPalette.FontMono, FontSize = 9.5, Foreground = SwissPalette.BrushTextMuted, TextTrimming = TextTrimming.CharacterEllipsis });
                Grid.SetColumn(info, 1);
                g.Children.Add(info);

                TextBlock src = new TextBlock { Text = item.Source, FontFamily = SwissPalette.FontMono, FontSize = 9.5, Foreground = SwissPalette.BrushTextSecondary, HorizontalAlignment = HorizontalAlignment.Right, VerticalAlignment = VerticalAlignment.Center, Margin = new Thickness(0, 0, 10, 0) };
                Grid.SetColumn(src, 2);
                g.Children.Add(src);

                Button btnRem = CreateSecondarySwissButton(item.CanDelete ? "DESATIVAR" : "ADMIN", 24, delegate {
                    if (!item.CanDelete) { ShowToast("Requer Admin", "Entradas HKLM exigem Modo Administrador.", false); return; }
                    if (SystemEngine.RemoveStartupEntry(item))
                    {
                        LoadStartupFullList();
                        ShowToast("Removido", item.Name + " removido da inicialização.", true);
                    }
                }, false);
                btnRem.HorizontalAlignment = HorizontalAlignment.Right;
                Grid.SetColumn(btnRem, 3);
                g.Children.Add(btnRem);

                b.Child = g;
                listStartupFull.Children.Add(b);
            }
        }

        private void KillNonEssentialApps()
        {
            string[] targets = new string[] { "EpicGamesLauncher", "UnrealCEFSubProcess", "EADesktop", "EALocalHostSvc", "DubbingAI", "Spotify", "WhatsApp", "OneDrive", "Teams", "Cortana", "YourPhone" };
            int killed = 0;
            foreach (string t in targets)
            {
                try
                {
                    Process[] ps = Process.GetProcessesByName(t);
                    foreach (Process p in ps) { try { p.Kill(); killed++; } catch { } }
                }
                catch { }
            }
            LoadProcessesFullList();
            UpdateMetrics();
            ShowToast("Apps Encerrados", string.Format("{0} processos não-essenciais finalizados.", killed), true);
        }

        // =========================================================================
        // VIEW 7: MONITORAMENTO DE HARDWARE EM TEMPO REAL (CPU, RAM, GPU, DISCOS, REDE)
        // =========================================================================
        private Grid BuildView7_HardwareMonitor()
        {
            Grid view = new Grid();
            view.RowDefinitions.Add(new RowDefinition { Height = new GridLength(60) });
            view.RowDefinitions.Add(new RowDefinition { Height = new GridLength(1, GridUnitType.Star) });

            Grid head = new Grid();
            head.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });
            head.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });

            StackPanel spTitle = new StackPanel { VerticalAlignment = VerticalAlignment.Center };
            spTitle.Children.Add(new TextBlock { Text = "MONITORAMENTO DE HARDWARE", FontSize = 18, FontWeight = FontWeights.Bold, Foreground = SwissPalette.BrushTextPrimary });
            spTitle.Children.Add(new TextBlock { Text = "Sensores em tempo real de CPU, Memória RAM, GPU, Discos (I/O) e tráfego de Rede.", FontSize = 11, Foreground = SwissPalette.BrushTextSecondary, Margin = new Thickness(0, 2, 0, 0) });
            Grid.SetColumn(spTitle, 0);
            head.Children.Add(spTitle);

            StackPanel headRight = new StackPanel { Orientation = Orientation.Horizontal, VerticalAlignment = VerticalAlignment.Center };
            Button btnExportDiag = CreateSecondarySwissButton("EXPORTAR DIAGNÓSTICO", 30, delegate { ExportDiagnosticReport(); }, true);
            btnExportDiag.Margin = new Thickness(0, 0, 10, 0);
            headRight.Children.Add(btnExportDiag);

            Border livePill = new Border
            {
                Background = SwissPalette.BrushAccentTint,
                BorderBrush = SwissPalette.BrushAccentBorder,
                BorderThickness = new Thickness(1),
                CornerRadius = new CornerRadius(2),
                Padding = new Thickness(10, 5, 12, 5),
                VerticalAlignment = VerticalAlignment.Center
            };
            StackPanel liveSp = new StackPanel { Orientation = Orientation.Horizontal, VerticalAlignment = VerticalAlignment.Center };
            liveSp.Children.Add(new System.Windows.Shapes.Rectangle { Width = 6, Height = 6, Fill = SwissPalette.BrushAccent, Margin = new Thickness(0, 0, 7, 0) });
            liveSp.Children.Add(new TextBlock { Text = "AO VIVO // 2.0s", FontFamily = SwissPalette.FontMono, FontSize = 10, FontWeight = FontWeights.Bold, Foreground = SwissPalette.BrushAccent });
            livePill.Child = liveSp;
            headRight.Children.Add(livePill);

            Grid.SetColumn(headRight, 1);
            head.Children.Add(headRight);

            Grid.SetRow(head, 0);
            view.Children.Add(head);

            ScrollViewer scroller = new ScrollViewer { VerticalScrollBarVisibility = ScrollBarVisibility.Auto };
            StackPanel stack = new StackPanel { Margin = new Thickness(0, 4, 8, 10) };

            // 2x2 Live Sensor Cards Grid
            Grid sensorGrid = new Grid { Margin = new Thickness(0, 0, 0, 12) };
            sensorGrid.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });
            sensorGrid.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });
            sensorGrid.RowDefinitions.Add(new RowDefinition { Height = GridLength.Auto });
            sensorGrid.RowDefinitions.Add(new RowDefinition { Height = GridLength.Auto });

            Border cCpu = CreateMonitorSensorCard(
                "M4 4h16v16H4z M9 9h6v6H9z M9 1v3 M15 1v3 M9 20v3 M15 20v3 M20 9h3 M20 15h3 M1 9h3 M1 15h3",
                "PROCESSADOR (CPU)", out txtMonCpuName, "Detectando CPU...", out txtMonCpuPct, "0%", out pbMonCpu, out txtMonCpuDetail, "Carregando telemetria...", SwissPalette.Accent);
            cCpu.Margin = new Thickness(0, 0, 6, 10);
            Grid.SetRow(cCpu, 0); Grid.SetColumn(cCpu, 0);
            sensorGrid.Children.Add(cCpu);

            Border cRam = CreateMonitorSensorCard(
                "M6 2v20 M18 2v20 M2 6h20 M2 18h20",
                "MEMÓRIA RAM", out txtMonRamName, "Detectando RAM...", out txtMonRamPct, "0%", out pbMonRam, out txtMonRamDetail, "-- / -- GB", SwissPalette.TextPrimary);
            cRam.Margin = new Thickness(6, 0, 0, 10);
            Grid.SetRow(cRam, 0); Grid.SetColumn(cRam, 1);
            sensorGrid.Children.Add(cRam);

            Border cGpu = CreateMonitorSensorCard(
                "M2 3h20v14H2z M8 21h8 M12 17v4",
                "PLACA DE VÍDEO (GPU)", out txtMonGpuName, "Detectando GPU...", out txtMonGpuPct, "0%", out pbMonGpu, out txtMonGpuDetail, "VRAM -- / --", SwissPalette.Accent);
            cGpu.Margin = new Thickness(0, 0, 6, 0);
            Grid.SetRow(cGpu, 1); Grid.SetColumn(cGpu, 0);
            sensorGrid.Children.Add(cGpu);

            // Card 4: Disk I/O & Network Throughput
            Border cIo = CreateModernCard(false);
            cIo.Padding = new Thickness(16, 13, 16, 13);
            cIo.Margin = new Thickness(6, 0, 0, 0);
            StackPanel ioSp = new StackPanel();
            ioSp.Children.Add(CreateSectionHeader("M5 12.55a11 11 0 0 1 14.08 0 M1.42 9a16 16 0 0 1 21.16 0 M8.53 16.11a6 6 0 0 1 6.95 0 M12 20h.01", "DISCO I/O & REDE"));
            txtMonIoName = new TextBlock { Text = "Monitorando disco e adaptador de rede...", FontSize = 11, Foreground = SwissPalette.BrushTextSecondary, TextTrimming = TextTrimming.CharacterEllipsis, Margin = new Thickness(0, 4, 0, 8) };
            ioSp.Children.Add(txtMonIoName);

            txtMonDiskIo = new TextBlock { Text = "DISCO: 0% ativo • R: 0.0 MB/s • W: 0.0 MB/s", FontFamily = SwissPalette.FontMono, FontSize = 11, FontWeight = FontWeights.Bold, Foreground = SwissPalette.BrushTextPrimary };
            ioSp.Children.Add(txtMonDiskIo);

            pbMonDiskIo = new ProgressBar { Height = 5, Maximum = 100, Value = 0, Background = SwissPalette.BrushBorderHairline, Foreground = SwissPalette.BrushAccent, BorderThickness = new Thickness(0), Margin = new Thickness(0, 6, 0, 8) };
            ioSp.Children.Add(pbMonDiskIo);

            txtMonNetIo = new TextBlock { Text = "REDE: ↓ 0.0 KB/s  |  ↑ 0.0 KB/s", FontFamily = SwissPalette.FontMono, FontSize = 10.5, FontWeight = FontWeights.Bold, Foreground = SwissPalette.BrushAccent };
            ioSp.Children.Add(txtMonNetIo);
            cIo.Child = ioSp;
            Grid.SetRow(cIo, 1); Grid.SetColumn(cIo, 1);
            sensorGrid.Children.Add(cIo);

            stack.Children.Add(sensorGrid);

            // Dedicated Real-Time Temperature Sensors Card (CPU, GPU, Disk/SSD, System/Board)
            Border tempCard = CreateModernCard(false);
            tempCard.Padding = new Thickness(16, 13, 16, 13);
            tempCard.Margin = new Thickness(0, 0, 0, 12);
            StackPanel tempWrap = new StackPanel();
            tempWrap.Children.Add(CreateSectionHeader("M14 14.76V3.5a2.5 2.5 0 0 0-5 0v11.26a4.5 4.5 0 1 0 5 0z", "SENSORES DE TEMPERATURA EM TEMPO REAL (°C)"));

            Grid tempGrid = new Grid { Margin = new Thickness(0, 10, 0, 0) };
            tempGrid.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });
            tempGrid.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });
            tempGrid.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });
            tempGrid.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });

            Border tcCpu = CreateTempTile("CPU", "M4 4h16v16H4z M9 9h6v6H9z", out txtTempCpu, out pbTempCpu);
            tcCpu.Margin = new Thickness(0, 0, 6, 0);
            Grid.SetColumn(tcCpu, 0);
            tempGrid.Children.Add(tcCpu);

            Border tcGpu = CreateTempTile("GPU", "M2 3h20v14H2z M8 21h8 M12 17v4", out txtTempGpu, out pbTempGpu);
            tcGpu.Margin = new Thickness(3, 0, 3, 0);
            Grid.SetColumn(tcGpu, 1);
            tempGrid.Children.Add(tcGpu);

            Border tcDisk = CreateTempTile("DISCO / SSD", "M22 12H2 M5.45 5.11L2 12v6a2 2 0 0 0 2 2h16a2 2 0 0 0 2-2v-6", out txtTempDisk, out pbTempDisk);
            tcDisk.Margin = new Thickness(3, 0, 3, 0);
            Grid.SetColumn(tcDisk, 2);
            tempGrid.Children.Add(tcDisk);

            Border tcSys = CreateTempTile("SISTEMA / PLACA", "M12 2L2 7l10 5 10-5-10-5z M2 17l10 5 10-5 M2 12l10 5 10-5", out txtTempSys, out pbTempSys);
            tcSys.Margin = new Thickness(6, 0, 0, 0);
            Grid.SetColumn(tcSys, 3);
            tempGrid.Children.Add(tcSys);

            tempWrap.Children.Add(tempGrid);
            tempCard.Child = tempWrap;
            stack.Children.Add(tempCard);

            // DNS Benchmark & Gaming Latency Monitor Card
            Border dnsCard = CreateModernCard(false);
            dnsCard.Padding = new Thickness(16, 13, 16, 13);
            dnsCard.Margin = new Thickness(0, 0, 0, 12);
            StackPanel dnsWrap = new StackPanel();

            Grid dnsHead = new Grid { Margin = new Thickness(0, 0, 0, 10) };
            dnsHead.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });
            dnsHead.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });
            dnsHead.Children.Add(CreateSectionHeader("M5 12.55a11 11 0 0 1 14.08 0 M1.42 9a16 16 0 0 1 21.16 0 M8.53 16.11a6 6 0 0 1 6.95 0 M12 20h.01", "BENCHMARK DE DNS & LATÊNCIA GAMER (PING / JITTER)"));

            btnRunDnsBench = CreatePrimarySwissButton("TESTAR LATÊNCIA", 28, delegate { RunDnsBenchmarkAsync(); });
            Grid.SetColumn(btnRunDnsBench, 1);
            dnsHead.Children.Add(btnRunDnsBench);
            dnsWrap.Children.Add(dnsHead);

            panelDnsResults = new StackPanel();
            panelDnsResults.Children.Add(new TextBlock
            {
                Text = "Clique em 'TESTAR LATÊNCIA' para medir Ping, Jitter e perda de pacotes (Cloudflare, Google, Quad9, OpenDNS e Steam BR).",
                FontSize = 11,
                Foreground = SwissPalette.BrushTextSecondary,
                TextWrapping = TextWrapping.Wrap
            });
            dnsWrap.Children.Add(panelDnsResults);
            dnsCard.Child = dnsWrap;
            stack.Children.Add(dnsCard);

            // Stutter Watchdog Card (1% Low Culprit Detector)
            Border wdCard = CreateModernCard(false);
            wdCard.Padding = new Thickness(16, 13, 16, 13);
            wdCard.Margin = new Thickness(0, 0, 0, 12);
            StackPanel wdWrap = new StackPanel();

            Grid wdHead = new Grid { Margin = new Thickness(0, 0, 0, 8) };
            wdHead.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });
            wdHead.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });
            wdHead.Children.Add(CreateSectionHeader("M12 22s8-4 8-10V5l-8-3-8 3v7c0 6 8 10 8 10z M12 8v4 M12 16h.01", "STUTTER WATCHDOG // DETECTOR DE LADRÕES DE 1% LOW"));

            StackPanel wdBtns = new StackPanel { Orientation = Orientation.Horizontal };
            btnToggleWatchdog = CreateSecondarySwissButton("MONITORAR AGORA", 28, delegate {
                manualWatchdogActive = !manualWatchdogActive;
                if (manualWatchdogActive)
                {
                    SystemEngine.ResetStutterWatchdog();
                    lastWatchdogResults.Clear();
                    btnToggleWatchdog.Content = "PAUSAR WATCHDOG";
                    if (txtWatchdogStatus != null) txtWatchdogStatus.Text = "● ATIVO — rastreando processos em segundo plano que causam picos de CPU/RAM...";
                    ShowToast("Stutter Watchdog Ativo", "Monitorando picos de processos em segundo plano em tempo real.", true);
                }
                else
                {
                    btnToggleWatchdog.Content = "MONITORAR AGORA";
                    if (txtWatchdogStatus != null) txtWatchdogStatus.Text = "Watchdog em standby (ativa automaticamente ao abrir qualquer jogo competitivo).";
                }
                RefreshStutterWatchdogUI();
            }, true);

            Button btnClearWd = CreateSecondarySwissButton("LIMPAR", 28, delegate {
                SystemEngine.ResetStutterWatchdog();
                lastWatchdogResults.Clear();
                RefreshStutterWatchdogUI();
            }, false);
            btnClearWd.Margin = new Thickness(6, 0, 0, 0);
            wdBtns.Children.Add(btnToggleWatchdog);
            wdBtns.Children.Add(btnClearWd);
            Grid.SetColumn(wdBtns, 1);
            wdHead.Children.Add(wdBtns);
            wdWrap.Children.Add(wdHead);

            txtWatchdogStatus = new TextBlock
            {
                Text = "Ativa automaticamente durante partidas (ou clique em 'MONITORAR AGORA' para testar ao vivo).",
                FontFamily = SwissPalette.FontMono,
                FontSize = 9.5,
                Foreground = SwissPalette.BrushTextMuted,
                Margin = new Thickness(0, 0, 0, 8),
                TextWrapping = TextWrapping.Wrap
            };
            wdWrap.Children.Add(txtWatchdogStatus);

            panelWatchdogList = new StackPanel();
            wdWrap.Children.Add(panelWatchdogList);
            wdCard.Child = wdWrap;
            stack.Children.Add(wdCard);
            RefreshStutterWatchdogUI();

            // Live Multi-Series Waveform Chart (CPU + RAM + GPU)
            Border chartCard = CreateModernCard(false);
            chartCard.Padding = new Thickness(16, 13, 16, 13);
            chartCard.Margin = new Thickness(0, 0, 0, 12);
            Grid chartGrid = new Grid();
            chartGrid.RowDefinitions.Add(new RowDefinition { Height = new GridLength(24) });
            chartGrid.RowDefinitions.Add(new RowDefinition { Height = new GridLength(145) });

            Grid chHead = new Grid();
            chHead.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });
            chHead.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });
            chHead.Children.Add(CreateSectionHeader("M3 3v18h18 M7 14l4-4 3 3 5-6", "HISTÓRICO EM TEMPO REAL (CPU • RAM • GPU)"));

            StackPanel chLeg = new StackPanel { Orientation = Orientation.Horizontal, VerticalAlignment = VerticalAlignment.Center };
            chLeg.Children.Add(new System.Windows.Shapes.Rectangle { Width = 7, Height = 7, Fill = SwissPalette.BrushAccent, Margin = new Thickness(0, 0, 5, 0) });
            chLeg.Children.Add(new TextBlock { Text = "CPU", FontFamily = SwissPalette.FontMono, FontSize = 9.5, Foreground = SwissPalette.BrushTextPrimary, Margin = new Thickness(0, 0, 12, 0) });
            chLeg.Children.Add(new System.Windows.Shapes.Rectangle { Width = 7, Height = 7, Fill = SwissPalette.BrushTextPrimary, Margin = new Thickness(0, 0, 5, 0) });
            chLeg.Children.Add(new TextBlock { Text = "RAM", FontFamily = SwissPalette.FontMono, FontSize = 9.5, Foreground = SwissPalette.BrushTextSecondary, Margin = new Thickness(0, 0, 12, 0) });
            chLeg.Children.Add(new System.Windows.Shapes.Rectangle { Width = 7, Height = 7, Fill = SwissPalette.BrushAccentDim, Margin = new Thickness(0, 0, 5, 0) });
            chLeg.Children.Add(new TextBlock { Text = "GPU", FontFamily = SwissPalette.FontMono, FontSize = 9.5, Foreground = SwissPalette.BrushAccentDim });
            Grid.SetColumn(chLeg, 1);
            chHead.Children.Add(chLeg);
            Grid.SetRow(chHead, 0);
            chartGrid.Children.Add(chHead);

            canvasMonChart = new Canvas { ClipToBounds = true, Margin = new Thickness(0, 8, 0, 0), Background = SwissPalette.CreateGridBrush(28, 22, false) };
            pathMonCpuArea = new System.Windows.Shapes.Path { Fill = new LinearGradientBrush(Color.FromArgb(44, 0, 229, 153), Color.FromArgb(0, 0, 229, 153), 90.0) };
            pathMonRamLine = new System.Windows.Shapes.Path { Stroke = SwissPalette.BrushTextSecondary, StrokeThickness = 1.6 };
            pathMonGpuLine = new System.Windows.Shapes.Path { Stroke = SwissPalette.BrushAccentDim, StrokeThickness = 1.8, StrokeDashArray = new DoubleCollection { 4, 2 } };
            pathMonCpuLine = new System.Windows.Shapes.Path { Stroke = SwissPalette.BrushAccent, StrokeThickness = 2.1 };

            canvasMonChart.Children.Add(pathMonCpuArea);
            canvasMonChart.Children.Add(pathMonRamLine);
            canvasMonChart.Children.Add(pathMonGpuLine);
            canvasMonChart.Children.Add(pathMonCpuLine);
            canvasMonChart.SizeChanged += delegate { RedrawMonitorChart(); };

            Grid.SetRow(canvasMonChart, 1);
            chartGrid.Children.Add(canvasMonChart);
            chartCard.Child = chartGrid;
            stack.Children.Add(chartCard);

            // Live Storage Volumes Breakdown Card
            Border disksCard = CreateModernCard(false);
            disksCard.Padding = new Thickness(16, 13, 16, 13);
            StackPanel dkSp = new StackPanel();
            dkSp.Children.Add(CreateSectionHeader("M22 12H2 M5.45 5.11L2 12v6a2 2 0 0 0 2 2h16a2 2 0 0 0 2-2v-6", "VOLUMES DE ARMAZENAMENTO & USO DETALHADO"));
            panelMonDisks = new StackPanel { Margin = new Thickness(0, 10, 0, 0) };
            dkSp.Children.Add(panelMonDisks);
            disksCard.Child = dkSp;
            stack.Children.Add(disksCard);

            scroller.Content = stack;
            Grid.SetRow(scroller, 1);
            view.Children.Add(scroller);

            viewPanels.Add(view);
            return view;
        }

        private void RefreshStutterWatchdogUI()
        {
            if (panelWatchdogList == null) return;
            panelWatchdogList.Children.Clear();

            if (lastWatchdogResults == null || lastWatchdogResults.Count == 0)
            {
                panelWatchdogList.Children.Add(new TextBlock
                {
                    Text = "Nenhum vilão de 1% Low detectado até o momento.",
                    FontSize = 11,
                    Foreground = SwissPalette.BrushTextSecondary
                });
                return;
            }

            int shown = 0;
            foreach (StutterCulpritItem c in lastWatchdogResults)
            {
                StutterCulpritItem item = c;
                Border row = CreateSwissRowBorder();
                row.BorderBrush = item.PeakCpuPercent >= 18 ? new SolidColorBrush(Color.FromRgb(239, 68, 68)) : SwissPalette.BrushBorderStrong;
                row.Margin = new Thickness(0, 0, 0, 5);

                Grid g = new Grid();
                g.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });
                g.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });
                g.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });

                Border ico = CreateLucideIconBadge("M22 12h-4l-3 9L9 3l-3 9H2", item.PeakCpuPercent >= 18);
                Grid.SetColumn(ico, 0);
                g.Children.Add(ico);

                StackPanel info = new StackPanel { VerticalAlignment = VerticalAlignment.Center };
                info.Children.Add(new TextBlock { Text = item.ProcessName, FontSize = 11.5, FontWeight = FontWeights.SemiBold, Foreground = SwissPalette.BrushTextPrimary });
                info.Children.Add(new TextBlock
                {
                    Text = string.Format("{0} pico(s) • Pico CPU: {1:F1}% • RAM: {2} MB • Último: {3}", item.SpikeCount, item.PeakCpuPercent, item.PeakRamMb, item.LastSeenTime),
                    FontFamily = SwissPalette.FontMono,
                    FontSize = 9.5,
                    Foreground = SwissPalette.BrushAccent
                });
                Grid.SetColumn(info, 1);
                g.Children.Add(info);

                StackPanel act = new StackPanel { Orientation = Orientation.Horizontal, VerticalAlignment = VerticalAlignment.Center, Margin = new Thickness(10, 0, 0, 0) };
                bool alreadySilenced = appSettings.CustomKillOnBoost != null && appSettings.CustomKillOnBoost.Contains(item.ProcessName);
                Button btnSilence = CreateSecondarySwissButton(alreadySilenced ? "NA LISTA AUTO-KILL" : "SILENCIAR EM JOGOS", 24, delegate {
                    if (appSettings.CustomKillOnBoost == null) appSettings.CustomKillOnBoost = new List<string>();
                    if (!appSettings.CustomKillOnBoost.Contains(item.ProcessName))
                    {
                        appSettings.CustomKillOnBoost.Add(item.ProcessName);
                        appSettings.Save();
                        ShowToast("Adicionado ao Auto-Boost", item.ProcessName + " será encerrado automaticamente ao abrir jogos.", true);
                        RefreshStutterWatchdogUI();
                    }
                }, !alreadySilenced);
                Button btnKillNow = CreateSecondarySwissButton("ENCERRAR", 24, delegate {
                    try
                    {
                        foreach (Process p in Process.GetProcessesByName(item.ProcessName)) try { p.Kill(); } catch { }
                        ShowToast("Processo Encerrado", item.ProcessName + " foi finalizado.", true);
                    }
                    catch { ShowToast("Protegido", "Processo exige Modo Administrador.", false); }
                }, false);
                btnKillNow.Margin = new Thickness(6, 0, 0, 0);
                act.Children.Add(btnSilence);
                act.Children.Add(btnKillNow);
                Grid.SetColumn(act, 2);
                g.Children.Add(act);

                row.Child = g;
                panelWatchdogList.Children.Add(row);
                shown++;
                if (shown >= 6) break;
            }
        }

        private void ExportDiagnosticReport()
        {
            try
            {
                string report = SystemEngine.BuildDiagnosticReport(hwProfile, liveTelemetry);
                SaveFileDialog sfd = new SaveFileDialog
                {
                    Title = "Exportar Diagnóstico do Framex",
                    Filter = "Relatório de Texto (*.txt)|*.txt|Markdown (*.md)|*.md",
                    FileName = "Framex_Diagnostico_" + DateTime.Now.ToString("yyyyMMdd_HHmm") + ".txt"
                };
                if (sfd.ShowDialog() == true)
                {
                    File.WriteAllText(sfd.FileName, report, Encoding.UTF8);
                    try { Clipboard.SetText(report); } catch { }
                    ShowToast("Diagnóstico Exportado", "Salvo em " + System.IO.Path.GetFileName(sfd.FileName) + " e copiado para a área de transferência.", true);
                }
            }
            catch
            {
                ShowToast("Erro ao Exportar", "Não foi possível gravar o arquivo de diagnóstico.", false);
            }
        }

        private void RunDnsBenchmarkAsync()
        {
            if (btnRunDnsBench != null) { btnRunDnsBench.IsEnabled = false; btnRunDnsBench.Content = "TESTANDO..."; }
            if (panelDnsResults != null)
            {
                panelDnsResults.Children.Clear();
                panelDnsResults.Children.Add(new TextBlock { Text = "Enviando pacotes ICMP para servidores DNS e Valve BR...", FontFamily = SwissPalette.FontMono, FontSize = 10.5, Foreground = SwissPalette.BrushAccent });
            }

            ThreadPool.QueueUserWorkItem(delegate {
                List<DnsBenchmarkResult> results = SystemEngine.RunDnsBenchmark();
                Dispatcher.Invoke((Action)delegate {
                    if (btnRunDnsBench != null) { btnRunDnsBench.IsEnabled = true; btnRunDnsBench.Content = "TESTAR NOVAMENTE"; }
                    if (panelDnsResults == null) return;
                    panelDnsResults.Children.Clear();

                    bool markedFastest = false;
                    foreach (DnsBenchmarkResult r in results)
                    {
                        DnsBenchmarkResult item = r;
                        bool isBest = item.CanApplyDns && item.Success && !markedFastest;
                        if (isBest) markedFastest = true;

                        Border row = CreateSwissRowBorder();
                        if (isBest) { row.BorderBrush = SwissPalette.BrushAccent; row.BorderThickness = new Thickness(2, 1, 1, 1); }
                        row.Margin = new Thickness(0, 0, 0, 5);

                        Grid g = new Grid();
                        g.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });
                        g.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });
                        g.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(185) });
                        g.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(110) });

                        Border ico = CreateLucideIconBadge("M5 12.55a11 11 0 0 1 14.08 0 M1.42 9a16 16 0 0 1 21.16 0 M8.53 16.11a6 6 0 0 1 6.95 0 M12 20h.01", isBest);
                        Grid.SetColumn(ico, 0);
                        g.Children.Add(ico);

                        StackPanel info = new StackPanel { VerticalAlignment = VerticalAlignment.Center };
                        string title = item.Name + (isBest ? "  [MAIS RÁPIDO]" : "");
                        info.Children.Add(new TextBlock { Text = title, FontSize = 11.5, FontWeight = FontWeights.SemiBold, Foreground = isBest ? SwissPalette.BrushAccent : SwissPalette.BrushTextPrimary });
                        info.Children.Add(new TextBlock { Text = string.IsNullOrEmpty(item.SecondaryIp) ? item.PrimaryIp : item.PrimaryIp + " / " + item.SecondaryIp, FontFamily = SwissPalette.FontMono, FontSize = 9.5, Foreground = SwissPalette.BrushTextMuted });
                        Grid.SetColumn(info, 1);
                        g.Children.Add(info);

                        string metricText = item.Success
                            ? string.Format("{0:F0} ms • Jitter {1:F1}ms • {2}% loss", item.AvgPingMs, item.JitterMs, item.PacketLossPct)
                            : "Sem resposta (Timeout)";
                        TextBlock tbMetric = new TextBlock
                        {
                            Text = metricText,
                            FontFamily = SwissPalette.FontMono,
                            FontSize = 10,
                            FontWeight = FontWeights.Bold,
                            Foreground = item.Success ? (isBest ? SwissPalette.BrushAccent : SwissPalette.BrushTextPrimary) : SwissPalette.BrushTextMuted,
                            VerticalAlignment = VerticalAlignment.Center,
                            HorizontalAlignment = HorizontalAlignment.Right,
                            Margin = new Thickness(0, 0, 12, 0)
                        };
                        Grid.SetColumn(tbMetric, 2);
                        g.Children.Add(tbMetric);

                        if (item.CanApplyDns)
                        {
                            Button btnApply = isBest
                                ? CreatePrimarySwissButton("APLICAR DNS", 24, delegate { ApplySelectedDns(item); })
                                : CreateSecondarySwissButton("APLICAR DNS", 24, delegate { ApplySelectedDns(item); }, false);
                            btnApply.HorizontalAlignment = HorizontalAlignment.Right;
                            Grid.SetColumn(btnApply, 3);
                            g.Children.Add(btnApply);
                        }
                        else
                        {
                            TextBlock tag = new TextBlock { Text = "SERVIDOR JOGO", FontFamily = SwissPalette.FontMono, FontSize = 9, Foreground = SwissPalette.BrushTextMuted, HorizontalAlignment = HorizontalAlignment.Right, VerticalAlignment = VerticalAlignment.Center };
                            Grid.SetColumn(tag, 3);
                            g.Children.Add(tag);
                        }

                        row.Child = g;
                        panelDnsResults.Children.Add(row);
                    }
                });
            });
        }

        private void ApplySelectedDns(DnsBenchmarkResult item)
        {
            if (!SystemEngine.IsAdministrator())
            {
                ShowToast("Requer Admin", "Reinicie em Modo Admin para alterar o DNS da placa de rede.", false);
                return;
            }
            string iface;
            bool ok = SystemEngine.ApplyDnsServer(item.PrimaryIp, item.SecondaryIp, out iface);
            if (ok)
                ShowToast("DNS Aplicado", string.Format("{0} ({1}) configurado em {2}.", item.Name, item.PrimaryIp, iface), true);
            else
                ShowToast("Falha ao Aplicar DNS", "Não foi possível atualizar o adaptador de rede ativo.", false);
        }

        private Border CreateTempTile(string label, string iconPath, out TextBlock txtVal, out ProgressBar pb)
        {
            Border b = new Border
            {
                Background = SwissPalette.BrushPrimaryBg,
                BorderBrush = SwissPalette.BrushBorderHairline,
                BorderThickness = new Thickness(1),
                CornerRadius = new CornerRadius(2),
                Padding = new Thickness(12, 9, 12, 9)
            };

            StackPanel sp = new StackPanel();
            Grid head = new Grid();
            head.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });
            head.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });

            StackPanel left = new StackPanel { Orientation = Orientation.Horizontal, VerticalAlignment = VerticalAlignment.Center };
            System.Windows.Shapes.Path ico = CreateLucideIcon(iconPath, SwissPalette.Accent, 11, 1.8);
            ico.Margin = new Thickness(0, 0, 5, 0);
            left.Children.Add(ico);
            left.Children.Add(new TextBlock { Text = label, FontFamily = SwissPalette.FontMono, FontSize = 9, FontWeight = FontWeights.Bold, Foreground = SwissPalette.BrushTextMuted });
            Grid.SetColumn(left, 0);
            head.Children.Add(left);

            System.Windows.Shapes.Path therm = CreateLucideIcon("M14 14.76V3.5a2.5 2.5 0 0 0-5 0v11.26a4.5 4.5 0 1 0 5 0z", SwissPalette.TextMuted, 11, 1.7);
            Grid.SetColumn(therm, 1);
            head.Children.Add(therm);
            sp.Children.Add(head);

            txtVal = new TextBlock
            {
                Text = "N/D",
                FontFamily = SwissPalette.FontMono,
                FontSize = 18,
                FontWeight = FontWeights.Bold,
                Foreground = SwissPalette.BrushTextPrimary,
                Margin = new Thickness(0, 4, 0, 6)
            };
            sp.Children.Add(txtVal);

            pb = new ProgressBar
            {
                Height = 5,
                Maximum = 100,
                Value = 0,
                Background = SwissPalette.BrushBorderHairline,
                Foreground = SwissPalette.BrushAccent,
                BorderThickness = new Thickness(0)
            };
            sp.Children.Add(pb);

            b.Child = sp;
            return b;
        }

        private static void ApplyTempReading(TextBlock txt, ProgressBar pb, double tempC)
        {
            if (txt == null || pb == null) return;
            if (tempC <= 0)
            {
                txt.Text = "N/D";
                txt.Foreground = SwissPalette.BrushTextMuted;
                pb.Value = 0;
                pb.Foreground = SwissPalette.BrushBorderStrong;
                return;
            }
            txt.Text = string.Format("{0:F0}°C", tempC);
            pb.Value = Math.Min(100, Math.Max(0, tempC));
            SolidColorBrush col = tempC >= 83
                ? new SolidColorBrush(Color.FromRgb(239, 68, 68))
                : (tempC >= 70 ? new SolidColorBrush(Color.FromRgb(245, 158, 11)) : SwissPalette.BrushAccent);
            txt.Foreground = col;
            pb.Foreground = col;
        }

        private Border CreateMonitorSensorCard(string iconPath, string title, out TextBlock txtName, string defName, out TextBlock txtPct, string defPct, out ProgressBar pb, out TextBlock txtDetail, string defDetail, Color barColor)
        {
            Border b = CreateModernCard(false);
            b.Padding = new Thickness(16, 13, 16, 13);

            StackPanel sp = new StackPanel();
            Grid top = new Grid();
            top.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });
            top.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });

            StackPanel head = CreateSectionHeader(iconPath, title);
            Grid.SetColumn(head, 0);
            top.Children.Add(head);

            txtPct = new TextBlock { Text = defPct, FontFamily = SwissPalette.FontMono, FontSize = 20, FontWeight = FontWeights.Bold, Foreground = SwissPalette.BrushTextPrimary, VerticalAlignment = VerticalAlignment.Center };
            Grid.SetColumn(txtPct, 1);
            top.Children.Add(txtPct);
            sp.Children.Add(top);

            txtName = new TextBlock { Text = defName, FontSize = 11.5, FontWeight = FontWeights.SemiBold, Foreground = SwissPalette.BrushTextSecondary, TextTrimming = TextTrimming.CharacterEllipsis, Margin = new Thickness(0, 2, 0, 8) };
            sp.Children.Add(txtName);

            pb = new ProgressBar { Height = 5, Maximum = 100, Value = 0, Background = SwissPalette.BrushBorderHairline, Foreground = new SolidColorBrush(barColor), BorderThickness = new Thickness(0), Margin = new Thickness(0, 0, 0, 8) };
            sp.Children.Add(pb);

            txtDetail = new TextBlock { Text = defDetail, FontFamily = SwissPalette.FontMono, FontSize = 10, Foreground = SwissPalette.BrushAccent, TextTrimming = TextTrimming.CharacterEllipsis };
            sp.Children.Add(txtDetail);

            b.Child = sp;
            return b;
        }

        private void RedrawMonitorChart()
        {
            if (canvasMonChart == null || canvasMonChart.ActualWidth < 10 || canvasMonChart.ActualHeight < 10) return;
            double w = canvasMonChart.ActualWidth;
            double h = canvasMonChart.ActualHeight;
            pathMonCpuLine.Data = CreateSmoothWave(cpuHistory, w, h, false);
            pathMonCpuArea.Data = CreateSmoothWave(cpuHistory, w, h, true);
            pathMonRamLine.Data = CreateSmoothWave(ramHistory, w, h, false);
            pathMonGpuLine.Data = CreateSmoothWave(gpuHistory, w, h, false);
        }

        private void UpdateHardwareMonitorView(int cpuPct, int ramPct, double ramUsedGb, double ramTotalGb, double ramAvailGb, int diskPct, double diskUsedGb, double diskTotalGb, double diskFreeGb, int procCount, LiveTelemetrySample sample)
        {
            if (txtMonCpuPct == null) return;

            if (hwProfile != null)
            {
                txtMonCpuName.Text = hwProfile.CpuName;
                txtMonRamName.Text = hwProfile.RamSpeedMhz > 0
                    ? string.Format("{0} GB RAM • {1} MHz ({2} módulos)", hwProfile.RamTotalGb, hwProfile.RamSpeedMhz, Math.Max(1, hwProfile.RamModules))
                    : string.Format("{0:F1} GB Memória Física", ramTotalGb);
                txtMonGpuName.Text = hwProfile.GpuName;
                txtMonIoName.Text = hwProfile.PrimaryDiskModel + "  •  " + hwProfile.NetworkAdapter;
            }

            txtMonCpuPct.Text = string.Format("{0}%", cpuPct);
            pbMonCpu.Value = cpuPct;
            double ghz = hwProfile != null && hwProfile.CpuMaxMhz > 0 ? hwProfile.CpuMaxMhz / 1000.0 : 0;
            int cores = hwProfile != null ? hwProfile.CpuCores : Environment.ProcessorCount;
            int threads = hwProfile != null ? hwProfile.CpuThreads : Environment.ProcessorCount;
            txtMonCpuDetail.Text = ghz > 0
                ? string.Format("{0} Núcleos / {1} Threads • {2:F2} GHz • {3} processos ativos", cores, threads, ghz, procCount)
                : string.Format("{0} Núcleos / {1} Threads • {2} processos ativos", cores, threads, procCount);

            txtMonRamPct.Text = string.Format("{0}%", ramPct);
            pbMonRam.Value = ramPct;
            txtMonRamDetail.Text = string.Format("Em uso: {0:F2} GB • Disponível: {1:F2} GB • Total: {2:F1} GB", ramUsedGb, ramAvailGb, ramTotalGb);

            int gpuPct = sample != null ? sample.GpuPercent : 0;
            long vramUsed = sample != null ? sample.GpuVramUsedMb : 0;
            long vramTot = hwProfile != null ? hwProfile.GpuVramMb : 0;
            txtMonGpuPct.Text = string.Format("{0}%", gpuPct);
            pbMonGpu.Value = gpuPct;
            txtMonGpuDetail.Text = vramTot > 0
                ? string.Format("VRAM: {0:F2} / {1:F1} GB • {2} @ {3} Hz • Driver {4}", vramUsed / 1024.0, vramTot / 1024.0, hwProfile.MonitorResolution, hwProfile.MonitorRefreshHz, hwProfile.GpuDriver)
                : string.Format("VRAM em uso: {0} MB • {1} @ {2} Hz", vramUsed, hwProfile != null ? hwProfile.MonitorResolution : "", hwProfile != null ? hwProfile.MonitorRefreshHz : 60);

            int dAct = sample != null ? sample.DiskActivityPercent : 0;
            double dRead = sample != null ? sample.DiskReadMbPerSec : 0;
            double dWrite = sample != null ? sample.DiskWriteMbPerSec : 0;
            double nDown = sample != null ? sample.NetDownKbps : 0;
            double nUp = sample != null ? sample.NetUpKbps : 0;

            txtMonDiskIo.Text = string.Format("DISCO: {0}% ativo • R: {1:F1} MB/s • W: {2:F1} MB/s", dAct, dRead, dWrite);
            pbMonDiskIo.Value = dAct;
            string downStr = nDown >= 1024 ? string.Format("{0:F2} MB/s", nDown / 1024.0) : string.Format("{0:F0} KB/s", nDown);
            string upStr = nUp >= 1024 ? string.Format("{0:F2} MB/s", nUp / 1024.0) : string.Format("{0:F0} KB/s", nUp);
            txtMonNetIo.Text = string.Format("REDE: ↓ {0}  |  ↑ {1}", downStr, upStr);

            if (sample != null)
            {
                ApplyTempReading(txtTempCpu, pbTempCpu, sample.CpuTempC);
                ApplyTempReading(txtTempGpu, pbTempGpu, sample.GpuTempC);
                ApplyTempReading(txtTempDisk, pbTempDisk, sample.DiskTempC);
                ApplyTempReading(txtTempSys, pbTempSys, sample.SystemTempC);
            }

            if (currentViewIndex == 6)
            {
                RedrawMonitorChart();

                if (panelMonDisks != null)
                {
                    panelMonDisks.Children.Clear();
                    try
                    {
                        foreach (DriveInfo d in DriveInfo.GetDrives())
                        {
                            if (!d.IsReady || d.DriveType != DriveType.Fixed) continue;
                            double tot = (double)d.TotalSize / (1024.0 * 1024.0 * 1024.0);
                            double free = (double)d.AvailableFreeSpace / (1024.0 * 1024.0 * 1024.0);
                            double used = Math.Max(0, tot - free);
                            double pct = tot > 0 ? (used / tot) * 100.0 : 0;
                            string volName = string.IsNullOrEmpty(d.VolumeLabel) ? "Disco Local" : d.VolumeLabel;

                            Border row = CreateSwissRowBorder();
                            row.Margin = new Thickness(0, 0, 0, 6);
                            Grid dg = new Grid();
                            dg.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });
                            dg.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });
                            dg.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(80) });

                            Border ico = CreateLucideIconBadge("M22 12H2 M5.45 5.11L2 12v6a2 2 0 0 0 2 2h16a2 2 0 0 0 2-2v-6", pct >= 85);
                            Grid.SetColumn(ico, 0);
                            dg.Children.Add(ico);

                            StackPanel dsp = new StackPanel { VerticalAlignment = VerticalAlignment.Center };
                            dsp.Children.Add(new TextBlock { Text = string.Format("{0} ({1}) • {2}", d.Name.TrimEnd('\\'), volName, hwProfile != null ? hwProfile.PrimaryDiskModel : "Disco Fixo"), FontSize = 11.5, FontWeight = FontWeights.SemiBold, Foreground = SwissPalette.BrushTextPrimary });
                            dsp.Children.Add(new ProgressBar { Height = 4, Maximum = 100, Value = pct, Background = SwissPalette.BrushBorderHairline, Foreground = SwissPalette.BrushAccent, BorderThickness = new Thickness(0), Margin = new Thickness(0, 5, 16, 4) });
                            dsp.Children.Add(new TextBlock { Text = string.Format("Usado: {0:F1} GB / {1:F1} GB • Livre: {2:F1} GB ({3:F0}%)", used, tot, free, pct), FontFamily = SwissPalette.FontMono, FontSize = 9.5, Foreground = SwissPalette.BrushTextSecondary });
                            Grid.SetColumn(dsp, 1);
                            dg.Children.Add(dsp);

                            TextBlock pctTxt = new TextBlock { Text = string.Format("{0:F0}%", pct), FontFamily = SwissPalette.FontMono, FontSize = 16, FontWeight = FontWeights.Bold, Foreground = SwissPalette.BrushAccent, HorizontalAlignment = HorizontalAlignment.Right, VerticalAlignment = VerticalAlignment.Center };
                            Grid.SetColumn(pctTxt, 2);
                            dg.Children.Add(pctTxt);

                            row.Child = dg;
                            panelMonDisks.Children.Add(row);
                        }
                    }
                    catch { }
                }
            }
        }

        // =========================================================================
        // VIEW 8: AJUSTES & SOBRE
        // =========================================================================
        private Grid BuildView8_Settings()
        {
            Grid view = new Grid();
            view.RowDefinitions.Add(new RowDefinition { Height = new GridLength(60) });
            view.RowDefinitions.Add(new RowDefinition { Height = new GridLength(1, GridUnitType.Star) });

            StackPanel spTitle = new StackPanel { VerticalAlignment = VerticalAlignment.Center };
            spTitle.Children.Add(new TextBlock { Text = "AJUSTES", FontSize = 18, FontWeight = FontWeights.Bold, Foreground = SwissPalette.BrushTextPrimary });
            spTitle.Children.Add(new TextBlock { Text = "Preferências persistentes do Framex e atalhos do sistema.", FontSize = 11, Foreground = SwissPalette.BrushTextSecondary, Margin = new Thickness(0, 2, 0, 0) });
            Grid.SetRow(spTitle, 0);
            view.Children.Add(spTitle);

            ScrollViewer scroller = new ScrollViewer { VerticalScrollBarVisibility = ScrollBarVisibility.Auto };
            StackPanel stack = new StackPanel { Margin = new Thickness(0, 4, 8, 10) };

            Border card = CreateModernCard(false);
            card.Padding = new Thickness(18);
            card.Margin = new Thickness(0, 0, 0, 12);
            StackPanel content = new StackPanel();

            chkSetStartup = CreateSettingsToggle("M18.36 6.64a9 9 0 1 1-12.73 0 M12 2v10", "Iniciar automaticamente com o Windows", appSettings.StartWithWindows);
            chkSetTray = CreateSettingsToggle("M19 21H5a2 2 0 0 1-2-2V5a2 2 0 0 1 2-2h14a2 2 0 0 1 2 2v14a2 2 0 0 1-2 2z M9 15h6", "Minimizar para a bandeja do sistema (System Tray) ao fechar", appSettings.MinimizeToTray);
            chkSetAutoGame = CreateSettingsToggle("M6 12h4 M8 10v4 M15 13h.01 M18 11h.01 M2 12a10 10 0 0 0 20 0c0-4.42-3-8-8-8H10c-5 0-8 3.58-8 8z", "Auto-Boost automático ao detectar jogos (CS2, Valorant, Fortnite...)", appSettings.AutoBoostOnGameLaunch);
            chkSetCoreIso = CreateSettingsToggle("M4 4h16v16H4z M9 9h6v6H9z M9 1v3 M15 1v3 M9 20v3 M15 20v3", "Isolamento automático de núcleos (Jogo nos P-Cores • Fundo nos E-Cores)", appSettings.AutoIsolateGameCores);
            chkSetGameAffinity = CreateSettingsToggle("M4 4h16v16H4z M9 9h6v6H9z M2 12h2 M20 12h2 M12 2v2 M12 20v2", "Aplicar afinidade de CPU personalizada por jogo na inicialização", appSettings.ApplyGameAffinitiesOnStartup);
            chkSetWatchdog = CreateSettingsToggle("M12 22s8-4 8-10V5l-8-3-8 3v7c0 6 8 10 8 10z M12 8v4 M12 16h.01", "Stutter Watchdog — detectar processos ladrões de 1% Low durante partidas", appSettings.EnableStutterWatchdog);
            chkSetCs2Prio = CreateSettingsToggle("M12 22a10 10 0 1 0 0-20 10 10 0 0 0 0 20z M12 16a4 4 0 1 0 0-8 4 4 0 0 0 0 8z", "Elevar prioridade do Counter-Strike 2 (Acima do Normal)", appSettings.AutoBoostCs2Priority);
            chkSetPowerPlan = CreateSettingsToggle("M13 2L3 14h9l-1 8 10-12h-9l1-8z", "Ativar melhor plano de energia de Alto Desempenho durante o Boost", appSettings.ForceHighPerfPowerPlan);
            chkSetClearRam = CreateSettingsToggle("M6 2v20 M18 2v20 M2 6h20 M2 18h20", "Esvaziar RAM inativa ao executar Super Boost", appSettings.ClearRamOnBoost);
            chkSetFlushDns = CreateSettingsToggle("M5 12.55a11 11 0 0 1 14.08 0 M1.42 9a16 16 0 0 1 21.16 0 M8.53 16.11a6 6 0 0 1 6.95 0 M12 20h.01", "Renovar cache DNS durante o Super Boost", appSettings.FlushDnsOnBoost);
            chkSetKillBloat = CreateSettingsToggle("M18 6L6 18 M6 6l12 12", "Fechar launchers não-essenciais durante o Boost", appSettings.KillBloatOnBoost);

            content.Children.Add(chkSetStartup);
            content.Children.Add(chkSetTray);
            content.Children.Add(chkSetAutoGame);
            content.Children.Add(chkSetCoreIso);
            content.Children.Add(chkSetGameAffinity);
            content.Children.Add(chkSetWatchdog);
            content.Children.Add(chkSetCs2Prio);
            content.Children.Add(chkSetPowerPlan);
            content.Children.Add(chkSetClearRam);
            content.Children.Add(chkSetFlushDns);
            content.Children.Add(chkSetKillBloat);

            // Thermal Alert Threshold Selector
            selectedThermalLimit = appSettings.ThermalAlertThresholdC;
            StackPanel thermRow = new StackPanel { Orientation = Orientation.Horizontal, Margin = new Thickness(0, 12, 0, 4), VerticalAlignment = VerticalAlignment.Center };
            System.Windows.Shapes.Path tIco = CreateLucideIcon("M14 14.76V3.5a2.5 2.5 0 0 0-5 0v11.26a4.5 4.5 0 1 0 5 0z", SwissPalette.Accent, 13, 1.8);
            tIco.Margin = new Thickness(0, 0, 8, 0);
            thermRow.Children.Add(tIco);
            thermRow.Children.Add(new TextBlock { Text = "LIMITE DE ALERTA TÉRMICO (CPU / GPU):", FontFamily = SwissPalette.FontMono, FontSize = 10.5, FontWeight = FontWeights.Bold, Foreground = SwissPalette.BrushTextMuted, VerticalAlignment = VerticalAlignment.Center, Margin = new Thickness(0, 0, 12, 0) });

            int[] limits = new int[] { 75, 80, 85, 90, 0 };
            thermalLimitBtns.Clear();
            foreach (int lim in limits)
            {
                int val = lim;
                Border lb = new Border
                {
                    CornerRadius = new CornerRadius(2),
                    BorderThickness = new Thickness(1),
                    Padding = new Thickness(10, 4, 10, 4),
                    Margin = new Thickness(0, 0, 6, 0),
                    Cursor = Cursors.Hand,
                    Tag = val
                };
                lb.Child = new TextBlock { Text = val == 0 ? "OFF" : val + "°C", FontFamily = SwissPalette.FontMono, FontSize = 10, FontWeight = FontWeights.Bold };
                lb.MouseLeftButtonDown += delegate(object s, MouseButtonEventArgs e) {
                    e.Handled = true;
                    SelectThermalLimit(val);
                };
                thermalLimitBtns.Add(lb);
                thermRow.Children.Add(lb);
            }
            content.Children.Add(thermRow);
            SelectThermalLimit(selectedThermalLimit);

            Button btnSaveCfg = CreatePrimarySwissButton("SALVAR PREFERÊNCIAS", 34, delegate {
                appSettings.StartWithWindows = chkSetStartup.IsChecked == true;
                appSettings.MinimizeToTray = chkSetTray.IsChecked == true;
                appSettings.AutoBoostOnGameLaunch = chkSetAutoGame.IsChecked == true;
                appSettings.AutoIsolateGameCores = chkSetCoreIso.IsChecked == true;
                appSettings.ApplyGameAffinitiesOnStartup = chkSetGameAffinity.IsChecked == true;
                appSettings.EnableStutterWatchdog = chkSetWatchdog.IsChecked == true;
                appSettings.AutoBoostCs2Priority = chkSetCs2Prio.IsChecked == true;
                appSettings.ForceHighPerfPowerPlan = chkSetPowerPlan.IsChecked == true;
                appSettings.ClearRamOnBoost = chkSetClearRam.IsChecked == true;
                appSettings.FlushDnsOnBoost = chkSetFlushDns.IsChecked == true;
                appSettings.KillBloatOnBoost = chkSetKillBloat.IsChecked == true;
                appSettings.ThermalAlertThresholdC = selectedThermalLimit;
                appSettings.Save();
                ShowToast("Preferências Salvas", "Suas configurações foram gravadas.", true);
            });
            btnSaveCfg.HorizontalAlignment = HorizontalAlignment.Left;
            btnSaveCfg.Margin = new Thickness(0, 14, 0, 18);
            content.Children.Add(btnSaveCfg);

            content.Children.Add(new TextBlock { Text = "ATALHOS DO SISTEMA", FontFamily = SwissPalette.FontMono, FontSize = 11, FontWeight = FontWeights.Bold, Foreground = SwissPalette.BrushTextMuted, Margin = new Thickness(0, 0, 0, 10) });

            WrapPanel btnRow = new WrapPanel();
            Button b1 = CreateSecondarySwissButton("MODO DE JOGO", 30, delegate { try { Process.Start("ms-settings:gaming-gamemode"); } catch { } }, false);
            b1.Margin = new Thickness(0, 0, 8, 8);
            Button b2 = CreateSecondarySwissButton("TAXA DE ATUALIZAÇÃO (HZ)", 30, delegate { try { Process.Start("ms-settings:display-advanced"); } catch { } }, false);
            b2.Margin = new Thickness(0, 0, 8, 8);
            Button b3 = CreateSecondarySwissButton("ELEMENTOS GRÁFICOS", 30, delegate { try { Process.Start("ms-settings:display-advancedgraphics"); } catch { } }, false);
            b3.Margin = new Thickness(0, 0, 8, 8);
            Button b4 = CreateSecondarySwissButton("APPS DE INICIALIZAÇÃO", 30, delegate { try { Process.Start("ms-settings:startupapps"); } catch { } }, false);
            b4.Margin = new Thickness(0, 0, 8, 8);
            btnRow.Children.Add(b1); btnRow.Children.Add(b2); btnRow.Children.Add(b3); btnRow.Children.Add(b4);
            content.Children.Add(btnRow);

            card.Child = content;
            stack.Children.Add(card);

            Border aboutCard = CreateModernCard(true);
            aboutCard.BorderBrush = SwissPalette.BrushAccent;
            aboutCard.BorderThickness = new Thickness(2, 1, 1, 1);
            aboutCard.Padding = new Thickness(18);
            StackPanel abSp = new StackPanel();
            abSp.Children.Add(new TextBlock { Text = "FRAMEX v" + SystemEngine.CurrentAppVersion + " // NEON GRID EDITION", FontFamily = SwissPalette.FontMono, FontSize = 12.5, FontWeight = FontWeights.Bold, Foreground = SwissPalette.BrushAccent });
            abSp.Children.Add(new TextBlock { Text = "Privilégio: " + (SystemEngine.IsAdministrator() ? "Administrador" : "Usuário Padrão") + "  •  Repositório: github.com/jhonxtan/Framex", FontSize = 11, Foreground = SwissPalette.BrushTextPrimary, Margin = new Thickness(0, 4, 0, 6) });
            abSp.Children.Add(new TextBlock { Text = "Interface Dark-first Minimalism + Neon Grid (#000F0C • #00E599) com ícones Lucide e otimização real de Windows, jogos FPS, CS2, limpeza profunda e hardware.", FontSize = 11, Foreground = SwissPalette.BrushTextSecondary, TextWrapping = TextWrapping.Wrap });

            abSp.Children.Add(new TextBlock { Text = "Atalhos Globais:  Ctrl + Shift + H (Mostrar/Ocultar Mini HUD)  •  Ctrl + Shift + B (Super Boost Instantâneo)", FontFamily = SwissPalette.FontMono, FontSize = 10, FontWeight = FontWeights.Bold, Foreground = SwissPalette.BrushAccent, Margin = new Thickness(0, 8, 0, 0), TextWrapping = TextWrapping.Wrap });

            txtUpdateStatus = new TextBlock
            {
                Text = "Versão atual: v" + SystemEngine.CurrentAppVersion + " — clique abaixo para verificar atualizações no GitHub.",
                FontFamily = SwissPalette.FontMono,
                FontSize = 10,
                Foreground = SwissPalette.BrushTextMuted,
                TextWrapping = TextWrapping.Wrap,
                Margin = new Thickness(0, 10, 0, 10)
            };
            abSp.Children.Add(txtUpdateStatus);

            StackPanel updBtns = new StackPanel { Orientation = Orientation.Horizontal };
            btnCheckUpdate = CreatePrimarySwissButton("VERIFICAR ATUALIZAÇÕES", 30, delegate { CheckForUpdatesAsync(); });
            updBtns.Children.Add(btnCheckUpdate);

            btnDownloadUpdate = CreateSecondarySwissButton("BAIXAR NOVA VERSÃO", 30, delegate {
                try { Process.Start(pendingUpdateUrl); } catch { }
            }, true);
            btnDownloadUpdate.Margin = new Thickness(8, 0, 0, 0);
            btnDownloadUpdate.Visibility = Visibility.Collapsed;
            updBtns.Children.Add(btnDownloadUpdate);

            Button btnOpenGithub = CreateSecondarySwissButton("VER RELEASES NO GITHUB", 30, delegate {
                try { Process.Start(SystemEngine.RepoReleasesUrl); } catch { }
            }, false);
            btnOpenGithub.Margin = new Thickness(8, 0, 0, 0);
            updBtns.Children.Add(btnOpenGithub);

            abSp.Children.Add(updBtns);
            aboutCard.Child = abSp;
            stack.Children.Add(aboutCard);

            scroller.Content = stack;
            Grid.SetRow(scroller, 1);
            view.Children.Add(scroller);

            viewPanels.Add(view);
            return view;
        }

        private void CheckForUpdatesAsync()
        {
            if (btnCheckUpdate != null) { btnCheckUpdate.IsEnabled = false; btnCheckUpdate.Content = "VERIFICANDO..."; }
            if (txtUpdateStatus != null)
            {
                txtUpdateStatus.Text = "Consultando GitHub Releases...";
                txtUpdateStatus.Foreground = SwissPalette.BrushAccent;
            }

            ThreadPool.QueueUserWorkItem(delegate {
                UpdateCheckResult res = SystemEngine.CheckForAppUpdates();
                Dispatcher.Invoke((Action)delegate {
                    if (btnCheckUpdate != null) { btnCheckUpdate.IsEnabled = true; btnCheckUpdate.Content = "VERIFICAR ATUALIZAÇÕES"; }
                    if (txtUpdateStatus != null)
                    {
                        txtUpdateStatus.Text = res.Message;
                        txtUpdateStatus.Foreground = res.UpdateAvailable ? SwissPalette.BrushAccent : (res.Success ? SwissPalette.BrushTextPrimary : SwissPalette.BrushTextMuted);
                    }
                    if (res.UpdateAvailable)
                    {
                        pendingUpdateUrl = res.DownloadUrl;
                        if (btnDownloadUpdate != null)
                        {
                            btnDownloadUpdate.Content = "BAIXAR v" + res.LatestVersion;
                            btnDownloadUpdate.Visibility = Visibility.Visible;
                        }
                        ShowToast("Atualização Disponível", "Nova versão v" + res.LatestVersion + " pronta para download.", true);
                    }
                    else
                    {
                        if (btnDownloadUpdate != null) btnDownloadUpdate.Visibility = Visibility.Collapsed;
                        ShowToast(res.Success ? "Aplicativo Atualizado" : "Aviso de Atualização", res.Message, res.Success);
                    }
                });
            });
        }

        private void SelectThermalLimit(int limitC)
        {
            selectedThermalLimit = limitC;
            foreach (Border lb in thermalLimitBtns)
            {
                bool active = ((int)lb.Tag == limitC);
                TextBlock tb = (TextBlock)lb.Child;
                lb.Background = active ? SwissPalette.BrushAccent : SwissPalette.BrushPrimaryBg;
                lb.BorderBrush = active ? SwissPalette.BrushAccent : SwissPalette.BrushBorderStrong;
                tb.Foreground = active ? SwissPalette.BrushPrimaryBg : SwissPalette.BrushTextSecondary;
            }
        }

        private CheckBox CreateSettingsToggle(string iconPath, string label, bool defChecked)
        {
            StackPanel sp = new StackPanel { Orientation = Orientation.Horizontal, VerticalAlignment = VerticalAlignment.Center };
            System.Windows.Shapes.Path ico = CreateLucideIcon(iconPath, SwissPalette.Accent, 13, 1.8);
            ico.Margin = new Thickness(0, 0, 8, 0);
            sp.Children.Add(ico);
            sp.Children.Add(new TextBlock { Text = label, Foreground = SwissPalette.BrushTextPrimary, FontSize = 12, VerticalAlignment = VerticalAlignment.Center });

            return new CheckBox
            {
                Content = sp,
                IsChecked = defChecked,
                Foreground = SwissPalette.BrushTextPrimary,
                FontSize = 12,
                Margin = new Thickness(0, 7, 0, 7)
            };
        }
    }
}
