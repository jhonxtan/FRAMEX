using System;
using System.Diagnostics;
using System.IO;
using System.Reflection;
using System.Runtime.InteropServices;
using System.Threading;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Controls.Primitives;
using System.Windows.Input;
using System.Windows.Markup;
using System.Windows.Media;
using System.Windows.Shapes;
using Microsoft.Win32;

namespace PCBoosterSetup
{
    public class SetupWindow : Window
    {
        private bool isUninstallMode;
        private bool isSilent;
        private string installDir;
        private string exePath;
        private string icoPath;
        private string uninstPath;

        private CheckBox chkDesktop;
        private CheckBox chkStartMenu;
        private CheckBox chkStartup;
        private ProgressBar pbStatus;
        private TextBlock txtStatus;
        private Button btnPrimary;
        private Button btnSecondary;
        private StackPanel panelOptions;
        private bool completed = false;

        public SetupWindow(bool uninstallMode, bool silentMode)
        {
            isUninstallMode = uninstallMode;
            isSilent = silentMode;
            installDir = System.IO.Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), "Framex");
            exePath = System.IO.Path.Combine(installDir, "Framex.exe");
            icoPath = System.IO.Path.Combine(installDir, "app.ico");
            uninstPath = System.IO.Path.Combine(installDir, "Uninstall.exe");

            ApplyStyles();
            BuildUI();
        }

        private void ApplyStyles()
        {
            try
            {
                string xaml = "<ResourceDictionary xmlns=\"http://schemas.microsoft.com/winfx/2006/xaml/presentation\" xmlns:x=\"http://schemas.microsoft.com/winfx/2006/xaml\">"
                    + "<Style TargetType=\"CheckBox\">"
                    + "  <Setter Property=\"Cursor\" Value=\"Hand\"/>"
                    + "  <Setter Property=\"Foreground\" Value=\"#EDF5F2\"/>"
                    + "  <Setter Property=\"Template\">"
                    + "    <Setter.Value>"
                    + "      <ControlTemplate TargetType=\"CheckBox\">"
                    + "        <StackPanel Orientation=\"Horizontal\" VerticalAlignment=\"Center\" Background=\"Transparent\">"
                    + "          <Border Name=\"track\" Width=\"34\" Height=\"18\" CornerRadius=\"0\" Background=\"#041814\" BorderBrush=\"#1E4D41\" BorderThickness=\"1\" VerticalAlignment=\"Center\">"
                    + "            <Border Name=\"knob\" Width=\"12\" Height=\"12\" CornerRadius=\"0\" Background=\"#62857A\" HorizontalAlignment=\"Left\" VerticalAlignment=\"Center\" Margin=\"2,0,2,0\"/>"
                    + "          </Border>"
                    + "          <ContentPresenter Margin=\"10,0,0,0\" VerticalAlignment=\"Center\"/>"
                    + "        </StackPanel>"
                    + "        <ControlTemplate.Triggers>"
                    + "          <Trigger Property=\"IsChecked\" Value=\"true\">"
                    + "            <Setter TargetName=\"track\" Property=\"Background\" Value=\"#00E599\"/>"
                    + "            <Setter TargetName=\"track\" Property=\"BorderBrush\" Value=\"#00E599\"/>"
                    + "            <Setter TargetName=\"knob\" Property=\"Background\" Value=\"#000F0C\"/>"
                    + "            <Setter TargetName=\"knob\" Property=\"HorizontalAlignment\" Value=\"Right\"/>"
                    + "          </Trigger>"
                    + "        </ControlTemplate.Triggers>"
                    + "      </ControlTemplate>"
                    + "    </Setter.Value>"
                    + "  </Setter>"
                    + "</Style>"
                    + "<Style TargetType=\"ProgressBar\">"
                    + "  <Setter Property=\"Template\">"
                    + "    <Setter.Value>"
                    + "      <ControlTemplate TargetType=\"ProgressBar\">"
                    + "        <Grid>"
                    + "          <Border Name=\"PART_Track\" Background=\"#132C26\" CornerRadius=\"0\"/>"
                    + "          <Border Name=\"PART_Indicator\" Background=\"#00E599\" CornerRadius=\"0\" HorizontalAlignment=\"Left\"/>"
                    + "        </Grid>"
                    + "      </ControlTemplate>"
                    + "    </Setter.Value>"
                    + "  </Setter>"
                    + "</Style>"
                    + "</ResourceDictionary>";
                this.Resources.MergedDictionaries.Add((ResourceDictionary)XamlReader.Parse(xaml));
            }
            catch { }
        }

        private void BuildUI()
        {
            this.Title = isUninstallMode ? "Desinstalar Framex" : "Instalar Framex 2.1";
            this.Width = 520;
            this.Height = isUninstallMode ? 330 : 410;
            this.WindowStartupLocation = WindowStartupLocation.CenterScreen;
            this.WindowStyle = WindowStyle.None;
            this.AllowsTransparency = true;
            this.ResizeMode = ResizeMode.NoResize;
            this.Background = Brushes.Transparent;
            this.FontFamily = new FontFamily("Segoe UI");

            DrawingGroup gridGroup = new DrawingGroup();
            GeometryGroup gridLines = new GeometryGroup();
            gridLines.Children.Add(new LineGeometry(new Point(0, 0), new Point(28, 0)));
            gridLines.Children.Add(new LineGeometry(new Point(0, 0), new Point(0, 28)));
            gridGroup.Children.Add(new GeometryDrawing(null, new Pen(new SolidColorBrush(Color.FromArgb(20, 0, 229, 153)), 0.7), gridLines));
            DrawingBrush gridBg = new DrawingBrush(gridGroup) { TileMode = TileMode.Tile, Viewport = new Rect(0, 0, 28, 28), ViewportUnits = BrushMappingMode.Absolute };

            Border root = new Border
            {
                Background = new SolidColorBrush(Color.FromRgb(0, 15, 12)),
                BorderBrush = new SolidColorBrush(Color.FromRgb(29, 66, 57)),
                BorderThickness = new Thickness(1),
                CornerRadius = new CornerRadius(2)
            };

            Border gridLayer = new Border
            {
                Background = gridBg,
                Padding = new Thickness(24, 18, 24, 22)
            };

            root.MouseLeftButtonDown += delegate(object s, MouseButtonEventArgs e) {
                DependencyObject src = e.OriginalSource as DependencyObject;
                while (src != null)
                {
                    if (src is ButtonBase) return;
                    src = VisualTreeHelper.GetParent(src);
                }
                if (e.ButtonState == MouseButtonState.Pressed)
                {
                    try { this.DragMove(); } catch { }
                }
            };

            Grid g = new Grid();
            g.RowDefinitions.Add(new RowDefinition { Height = new GridLength(36) });
            g.RowDefinitions.Add(new RowDefinition { Height = new GridLength(76) });
            g.RowDefinitions.Add(new RowDefinition { Height = new GridLength(1, GridUnitType.Star) });
            g.RowDefinitions.Add(new RowDefinition { Height = new GridLength(56) });

            // Top bar
            Grid topBar = new Grid { Background = Brushes.Transparent };
            topBar.Children.Add(new TextBlock
            {
                Text = isUninstallMode ? "DESINSTALADOR OFICIAL // NEON GRID" : "INSTALADOR OFICIAL // v2.1.0",
                FontFamily = new FontFamily("Consolas"),
                FontSize = 10,
                FontWeight = FontWeights.Bold,
                Foreground = new SolidColorBrush(Color.FromRgb(0, 229, 153)),
                VerticalAlignment = VerticalAlignment.Center
            });
            Button btnClose = CreateSecondaryBtn("✕", 26, delegate { this.Close(); });
            btnClose.HorizontalAlignment = HorizontalAlignment.Right;
            topBar.Children.Add(btnClose);
            Grid.SetRow(topBar, 0);
            g.Children.Add(topBar);

            // Brand header
            StackPanel headRow = new StackPanel { Orientation = Orientation.Horizontal, VerticalAlignment = VerticalAlignment.Center };
            Border badge = new Border
            {
                Width = 44,
                Height = 44,
                CornerRadius = new CornerRadius(2),
                Background = new SolidColorBrush(Color.FromRgb(0, 229, 153)),
                Margin = new Thickness(0, 0, 14, 0)
            };
            badge.Child = new System.Windows.Shapes.Path
            {
                Data = Geometry.Parse("M13 2L3 14h9l-1 8 10-12h-9l1-8z"),
                Stroke = new SolidColorBrush(Color.FromRgb(0, 15, 12)),
                StrokeThickness = 2.2,
                Width = 22,
                Height = 22,
                Stretch = Stretch.Uniform
            };

            StackPanel titles = new StackPanel { VerticalAlignment = VerticalAlignment.Center };
            titles.Children.Add(new TextBlock
            {
                Text = isUninstallMode ? "DESINSTALAR FRAMEX" : "FRAMEX 2.1",
                FontSize = 19,
                FontWeight = FontWeights.Bold,
                Foreground = new SolidColorBrush(Color.FromRgb(238, 246, 243))
            });
            titles.Children.Add(new TextBlock
            {
                Text = isUninstallMode
                    ? "Remove o aplicativo, atalhos e registro do Painel de Controle."
                    : "Otimizador de FPS, Windows, Telemetria & Hardware (Neon Grid)",
                FontSize = 11,
                Foreground = new SolidColorBrush(Color.FromRgb(143, 168, 160)),
                Margin = new Thickness(0, 2, 0, 0)
            });
            headRow.Children.Add(badge);
            headRow.Children.Add(titles);
            Grid.SetRow(headRow, 1);
            g.Children.Add(headRow);

            // Body Swiss Card
            Border bodyCard = new Border
            {
                Background = new SolidColorBrush(Color.FromRgb(4, 24, 20)),
                BorderBrush = new SolidColorBrush(Color.FromRgb(18, 51, 43)),
                BorderThickness = new Thickness(1),
                CornerRadius = new CornerRadius(0),
                Padding = new Thickness(16, 14, 16, 14),
                Margin = new Thickness(0, 8, 0, 12)
            };

            StackPanel bodyStack = new StackPanel { VerticalAlignment = VerticalAlignment.Center };
            panelOptions = new StackPanel();

            if (isUninstallMode)
            {
                panelOptions.Children.Add(new TextBlock
                {
                    Text = "Tem certeza que deseja desinstalar o Framex?",
                    FontSize = 13,
                    FontWeight = FontWeights.SemiBold,
                    Foreground = new SolidColorBrush(Color.FromRgb(237, 245, 242))
                });
                panelOptions.Children.Add(new TextBlock
                {
                    Text = "Os atalhos da Área de Trabalho e Menu Iniciar, inicialização automática e a entrada em Programas e Recursos serão removidos.",
                    FontSize = 11,
                    Foreground = new SolidColorBrush(Color.FromRgb(138, 163, 155)),
                    TextWrapping = TextWrapping.Wrap,
                    Margin = new Thickness(0, 6, 0, 4)
                });
            }
            else
            {
                chkDesktop = new CheckBox { Content = "Criar atalho na Área de Trabalho", IsChecked = true, FontSize = 12, Margin = new Thickness(0, 4, 0, 6) };
                chkStartMenu = new CheckBox { Content = "Criar atalho no Menu Iniciar", IsChecked = true, FontSize = 12, Margin = new Thickness(0, 4, 0, 6) };
                chkStartup = new CheckBox { Content = "Iniciar automaticamente com o Windows", IsChecked = false, FontSize = 12, Margin = new Thickness(0, 4, 0, 8) };
                panelOptions.Children.Add(chkDesktop);
                panelOptions.Children.Add(chkStartMenu);
                panelOptions.Children.Add(chkStartup);
                panelOptions.Children.Add(new TextBlock
                {
                    Text = "PASTA: " + installDir + "  //  PAINEL DE CONTROLE",
                    FontFamily = new FontFamily("Consolas"),
                    FontSize = 9.5,
                    Foreground = new SolidColorBrush(Color.FromRgb(98, 133, 122)),
                    TextTrimming = TextTrimming.CharacterEllipsis,
                    Margin = new Thickness(0, 6, 0, 0)
                });
            }

            bodyStack.Children.Add(panelOptions);

            pbStatus = new ProgressBar { Height = 5, Maximum = 100, Value = 0, Margin = new Thickness(0, 10, 0, 6), Visibility = Visibility.Collapsed };
            txtStatus = new TextBlock { Text = "", FontSize = 11.5, Foreground = new SolidColorBrush(Color.FromRgb(237, 245, 242)), TextWrapping = TextWrapping.Wrap, Visibility = Visibility.Collapsed };
            bodyStack.Children.Add(pbStatus);
            bodyStack.Children.Add(txtStatus);

            bodyCard.Child = bodyStack;
            Grid.SetRow(bodyCard, 2);
            g.Children.Add(bodyCard);

            // Footer buttons
            Grid foot = new Grid { VerticalAlignment = VerticalAlignment.Bottom };
            btnSecondary = CreateSecondaryBtn("CANCELAR", 36, delegate { this.Close(); });
            btnSecondary.HorizontalAlignment = HorizontalAlignment.Left;

            btnPrimary = CreatePrimaryBtn(isUninstallMode ? "DESINSTALAR AGORA" : "INSTALAR AGORA", 36, delegate {
                if (completed)
                {
                    if (!isUninstallMode && File.Exists(exePath))
                    {
                        try { Process.Start(exePath); } catch { }
                    }
                    this.Close();
                    return;
                }
                if (isUninstallMode) RunUninstallAsync();
                else RunInstallAsync();
            });
            btnPrimary.HorizontalAlignment = HorizontalAlignment.Right;

            foot.Children.Add(btnSecondary);
            foot.Children.Add(btnPrimary);
            Grid.SetRow(foot, 3);
            g.Children.Add(foot);

            gridLayer.Child = g;
            root.Child = gridLayer;
            this.Content = root;
        }

        private Button CreatePrimaryBtn(string text, int h, RoutedEventHandler handler)
        {
            Button btn = new Button
            {
                Content = text,
                Height = h,
                Foreground = new SolidColorBrush(Color.FromRgb(0, 15, 12)),
                FontFamily = new FontFamily("Consolas"),
                FontWeight = FontWeights.Bold,
                FontSize = 11.5,
                Cursor = Cursors.Hand,
                Background = Brushes.Transparent,
                BorderThickness = new Thickness(0)
            };
            ControlTemplate tpl = new ControlTemplate(typeof(Button));
            FrameworkElementFactory bd = new FrameworkElementFactory(typeof(Border));
            bd.Name = "bd";
            bd.SetValue(Border.CornerRadiusProperty, new CornerRadius(2));
            bd.SetValue(Border.BackgroundProperty, new SolidColorBrush(Color.FromRgb(0, 229, 153)));
            bd.SetValue(Border.PaddingProperty, new Thickness(20, 0, 20, 0));
            FrameworkElementFactory cp = new FrameworkElementFactory(typeof(ContentPresenter));
            cp.SetValue(ContentPresenter.HorizontalAlignmentProperty, HorizontalAlignment.Center);
            cp.SetValue(ContentPresenter.VerticalAlignmentProperty, VerticalAlignment.Center);
            bd.AppendChild(cp);
            tpl.VisualTree = bd;

            Trigger over = new Trigger { Property = Button.IsMouseOverProperty, Value = true };
            over.Setters.Add(new Setter(Border.BackgroundProperty, new SolidColorBrush(Color.FromRgb(51, 236, 176)), "bd"));
            tpl.Triggers.Add(over);

            btn.Template = tpl;
            btn.Click += handler;
            return btn;
        }

        private Button CreateSecondaryBtn(string text, int h, RoutedEventHandler handler)
        {
            Button btn = new Button
            {
                Content = text,
                Height = h,
                Foreground = new SolidColorBrush(Color.FromRgb(238, 246, 243)),
                FontFamily = new FontFamily("Consolas"),
                FontWeight = FontWeights.Bold,
                FontSize = 11,
                Cursor = Cursors.Hand,
                Background = Brushes.Transparent,
                BorderThickness = new Thickness(0)
            };
            ControlTemplate tpl = new ControlTemplate(typeof(Button));
            FrameworkElementFactory bd = new FrameworkElementFactory(typeof(Border));
            bd.Name = "bd";
            bd.SetValue(Border.CornerRadiusProperty, new CornerRadius(2));
            bd.SetValue(Border.BackgroundProperty, new SolidColorBrush(Color.FromRgb(5, 22, 18)));
            bd.SetValue(Border.BorderBrushProperty, new SolidColorBrush(Color.FromRgb(29, 66, 57)));
            bd.SetValue(Border.BorderThicknessProperty, new Thickness(1));
            bd.SetValue(Border.PaddingProperty, new Thickness(16, 0, 16, 0));
            FrameworkElementFactory cp = new FrameworkElementFactory(typeof(ContentPresenter));
            cp.SetValue(ContentPresenter.HorizontalAlignmentProperty, HorizontalAlignment.Center);
            cp.SetValue(ContentPresenter.VerticalAlignmentProperty, VerticalAlignment.Center);
            bd.AppendChild(cp);
            tpl.VisualTree = bd;

            Trigger over = new Trigger { Property = Button.IsMouseOverProperty, Value = true };
            over.Setters.Add(new Setter(Border.BorderBrushProperty, new SolidColorBrush(Color.FromRgb(0, 229, 153)), "bd"));
            tpl.Triggers.Add(over);

            btn.Template = tpl;
            btn.Click += handler;
            return btn;
        }

        private void RunInstallAsync()
        {
            bool createDesktop = chkDesktop.IsChecked == true;
            bool createStart = chkStartMenu.IsChecked == true;
            bool runAtStartup = chkStartup.IsChecked == true;

            btnPrimary.IsEnabled = false;
            btnSecondary.IsEnabled = false;
            panelOptions.Visibility = Visibility.Collapsed;
            pbStatus.Visibility = Visibility.Visible;
            txtStatus.Visibility = Visibility.Visible;
            txtStatus.Text = "Preparando instalação...";
            pbStatus.Value = 15;

            ThreadPool.QueueUserWorkItem(delegate {
                try
                {
                    PerformInstall(ref installDir, ref exePath, ref icoPath, ref uninstPath, createDesktop, createStart, runAtStartup, delegate(int pct, string msg) {
                        Dispatcher.Invoke((Action)delegate {
                            pbStatus.Value = pct;
                            txtStatus.Text = msg;
                        });
                    });

                    Dispatcher.Invoke((Action)delegate {
                        completed = true;
                        pbStatus.Value = 100;
                        txtStatus.Text = "Instalação concluída com sucesso! O Framex já aparece no Painel de Controle (Programas e Recursos) e no Menu Iniciar.";
                        btnPrimary.Content = "ABRIR FRAMEX";
                        btnPrimary.IsEnabled = true;
                        btnSecondary.Content = "Fechar";
                        btnSecondary.IsEnabled = true;
                    });
                }
                catch (Exception ex)
                {
                    Dispatcher.Invoke((Action)delegate {
                        bool isLocked = (ex is UnauthorizedAccessException || ex is IOException);
                        txtStatus.Text = isLocked
                            ? "O Framex está em execução (ou aberto como Administrador). Feche o aplicativo na barra de tarefas / bandeja do sistema e clique em 'TENTAR NOVAMENTE'."
                            : ("Erro na instalação: " + ex.Message);
                        btnPrimary.Content = "TENTAR NOVAMENTE";
                        btnPrimary.IsEnabled = true;
                        btnSecondary.Content = "FECHAR";
                        btnSecondary.IsEnabled = true;
                    });
                }
            });
        }

        private void RunUninstallAsync()
        {
            btnPrimary.IsEnabled = false;
            btnSecondary.IsEnabled = false;
            panelOptions.Visibility = Visibility.Collapsed;
            pbStatus.Visibility = Visibility.Visible;
            txtStatus.Visibility = Visibility.Visible;
            txtStatus.Text = "Removendo Framex...";
            pbStatus.Value = 30;

            ThreadPool.QueueUserWorkItem(delegate {
                bool keptDevRepo = PerformUninstall(installDir, exePath, uninstPath);
                Dispatcher.Invoke((Action)delegate {
                    completed = true;
                    pbStatus.Value = 100;
                    txtStatus.Text = keptDevRepo
                        ? "Framex removido do Painel de Controle, Menu Iniciar e Área de Trabalho (arquivos-fonte .git preservados)."
                        : "Framex foi desinstalado completamente do seu computador.";
                    btnPrimary.Content = "Concluir";
                    btnPrimary.IsEnabled = true;
                    btnSecondary.Visibility = Visibility.Collapsed;
                });
            });
        }

        public static void PerformInstall(ref string installDir, ref string exePath, ref string icoPath, ref string uninstPath, bool createDesktop, bool createStart, bool runAtStartup, Action<int, string> progress)
        {
            if (progress != null) progress(20, "Encerrando instâncias em execução...");
            KillRunningApp();

            if (!Directory.Exists(installDir)) Directory.CreateDirectory(installDir);

            if (progress != null) progress(40, "Extraindo arquivos do aplicativo...");
            Assembly asm = Assembly.GetExecutingAssembly();
            try
            {
                ExtractResourceIfPresent(asm, "Framex.exe", exePath);
                ExtractResourceIfPresent(asm, "app.ico", icoPath);
            }
            catch (Exception ex)
            {
                if (ex is UnauthorizedAccessException || ex is IOException)
                {
                    installDir = System.IO.Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), "FramexApp");
                    if (!Directory.Exists(installDir)) Directory.CreateDirectory(installDir);
                    exePath = System.IO.Path.Combine(installDir, "Framex.exe");
                    icoPath = System.IO.Path.Combine(installDir, "app.ico");
                    uninstPath = System.IO.Path.Combine(installDir, "Uninstall.exe");
                    ExtractResourceIfPresent(asm, "Framex.exe", exePath);
                    ExtractResourceIfPresent(asm, "app.ico", icoPath);
                }
                else throw;
            }

            // Copy self as Uninstall.exe so Control Panel has a native uninstaller
            string selfPath = Process.GetCurrentProcess().MainModule.FileName;
            if (!string.Equals(selfPath, uninstPath, StringComparison.OrdinalIgnoreCase))
            {
                try { File.Copy(selfPath, uninstPath, true); } catch { }
            }

            if (progress != null) progress(65, "Criando atalhos no Windows...");
            string desktopLnk = System.IO.Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.DesktopDirectory), "Framex.lnk");
            string startLnk = System.IO.Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData), @"Microsoft\Windows\Start Menu\Programs\Framex.lnk");

            if (createDesktop) CreateShortcut(desktopLnk, exePath, installDir, icoPath, "Framex - Otimizador de FPS, Windows & Hardware");
            if (createStart) CreateShortcut(startLnk, exePath, installDir, icoPath, "Framex - Otimizador de FPS, Windows & Hardware");

            if (progress != null) progress(85, "Registrando no Painel de Controle (Programas e Recursos)...");
            RegisterInControlPanel(installDir, exePath, icoPath, uninstPath);

            // Base Windows Game Mode + optional Startup
            try
            {
                using (RegistryKey gb = Registry.CurrentUser.CreateSubKey(@"Software\Microsoft\GameBar"))
                {
                    if (gb != null)
                    {
                        gb.SetValue("AllowAutoGameMode", 1, RegistryValueKind.DWord);
                        gb.SetValue("AutoGameModeEnabled", 1, RegistryValueKind.DWord);
                    }
                }
                using (RegistryKey run = Registry.CurrentUser.OpenSubKey(@"Software\Microsoft\Windows\CurrentVersion\Run", true))
                {
                    if (run != null)
                    {
                        if (runAtStartup) run.SetValue("Framex", "\"" + exePath + "\"");
                        else if (run.GetValue("Framex") != null) run.DeleteValue("Framex", false);
                        if (run.GetValue("PCBoosterPro") != null) run.DeleteValue("PCBoosterPro", false);
                    }
                }
            }
            catch { }

            if (progress != null) progress(100, "Concluído!");
        }

        public static void RegisterInControlPanel(string installDir, string exePath, string icoPath, string uninstPath)
        {
            long totalBytes = 0;
            try
            {
                if (File.Exists(exePath)) totalBytes += new FileInfo(exePath).Length;
                if (File.Exists(icoPath)) totalBytes += new FileInfo(icoPath).Length;
                if (File.Exists(uninstPath)) totalBytes += new FileInfo(uninstPath).Length;
            }
            catch { }
            int sizeKb = Math.Max(350, (int)(totalBytes / 1024));

            // Register ONLY in HKCU (per-user %LOCALAPPDATA% install) and remove any duplicate HKLM entry
            WriteUninstallKey(Registry.CurrentUser, installDir, exePath, icoPath, uninstPath, sizeKb);
            try
            {
                using (RegistryKey unLm = Registry.LocalMachine.OpenSubKey(@"Software\Microsoft\Windows\CurrentVersion\Uninstall", true))
                {
                    if (unLm != null) unLm.DeleteSubKeyTree("Framex", false);
                }
            }
            catch { }
            NotifyShellRefresh();
        }

        private static void WriteUninstallKey(RegistryKey rootHive, string installDir, string exePath, string icoPath, string uninstPath, int sizeKb)
        {
            using (RegistryKey rk = rootHive.CreateSubKey(@"Software\Microsoft\Windows\CurrentVersion\Uninstall\Framex"))
            {
                if (rk != null)
                {
                    rk.SetValue("DisplayName", "Framex", RegistryValueKind.String);
                    rk.SetValue("DisplayVersion", "2.1.0", RegistryValueKind.String);
                    rk.SetValue("Publisher", "Framex Studio", RegistryValueKind.String);
                    rk.SetValue("DisplayIcon", File.Exists(exePath) ? (exePath + ",0") : icoPath, RegistryValueKind.String);
                    rk.SetValue("InstallLocation", installDir, RegistryValueKind.String);
                    rk.SetValue("InstallDate", DateTime.Now.ToString("yyyyMMdd"), RegistryValueKind.String);
                    rk.SetValue("EstimatedSize", sizeKb, RegistryValueKind.DWord);
                    rk.SetValue("UninstallString", "\"" + uninstPath + "\" --uninstall", RegistryValueKind.String);
                    rk.SetValue("QuietUninstallString", "\"" + uninstPath + "\" --uninstall --silent", RegistryValueKind.String);
                    rk.SetValue("SystemComponent", 0, RegistryValueKind.DWord);
                    rk.SetValue("NoModify", 1, RegistryValueKind.DWord);
                    rk.SetValue("NoRepair", 1, RegistryValueKind.DWord);
                    rk.SetValue("URLInfoAbout", "https://github.com/jhonxtan/FRAMEX", RegistryValueKind.String);
                }
            }
        }

        [DllImport("shell32.dll")]
        private static extern void SHChangeNotify(int wEventId, uint uFlags, IntPtr dwItem1, IntPtr dwItem2);

        private static void NotifyShellRefresh()
        {
            try { SHChangeNotify(0x08000000, 0x0000, IntPtr.Zero, IntPtr.Zero); } catch { }
        }

        public static bool PerformUninstall(string installDir, string exePath, string uninstPath)
        {
            KillRunningApp();

            // Remove shortcuts
            string[] shortcuts = new string[] {
                System.IO.Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.DesktopDirectory), "Framex.lnk"),
                System.IO.Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.DesktopDirectory), "PC Booster Pro.lnk"),
                System.IO.Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.DesktopDirectory), "PC Booster.lnk"),
                System.IO.Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.DesktopDirectory), "Game Booster Pro.lnk"),
                System.IO.Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData), @"Microsoft\Windows\Start Menu\Programs\Framex.lnk"),
                System.IO.Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData), @"Microsoft\Windows\Start Menu\Programs\PC Booster Pro.lnk")
            };
            foreach (string s in shortcuts) try { if (File.Exists(s)) File.Delete(s); } catch { }

            // Remove Startup & Uninstall Registry keys
            try
            {
                using (RegistryKey run = Registry.CurrentUser.OpenSubKey(@"Software\Microsoft\Windows\CurrentVersion\Run", true))
                {
                    if (run != null)
                    {
                        if (run.GetValue("Framex") != null) run.DeleteValue("Framex", false);
                        if (run.GetValue("PCBoosterPro") != null) run.DeleteValue("PCBoosterPro", false);
                    }
                }
            }
            catch { }
            try
            {
                using (RegistryKey un = Registry.CurrentUser.OpenSubKey(@"Software\Microsoft\Windows\CurrentVersion\Uninstall", true))
                {
                    if (un != null)
                    {
                        un.DeleteSubKeyTree("Framex", false);
                        un.DeleteSubKeyTree("PCBoosterPro", false);
                    }
                }
            }
            catch { }
            try
            {
                using (RegistryKey unLm = Registry.LocalMachine.OpenSubKey(@"Software\Microsoft\Windows\CurrentVersion\Uninstall", true))
                {
                    if (unLm != null)
                    {
                        unLm.DeleteSubKeyTree("Framex", false);
                        unLm.DeleteSubKeyTree("PCBoosterPro", false);
                    }
                }
            }
            catch { }
            NotifyShellRefresh();

            // Protect developer repo if .git exists; otherwise schedule full folder cleanup
            bool hasGitRepo = Directory.Exists(System.IO.Path.Combine(installDir, ".git"));
            if (!hasGitRepo && Directory.Exists(installDir))
            {
                try
                {
                    ProcessStartInfo psi = new ProcessStartInfo("cmd.exe", "/c ping 127.0.0.1 -n 3 > nul & rd /s /q \"" + installDir + "\"");
                    psi.CreateNoWindow = true;
                    psi.WindowStyle = ProcessWindowStyle.Hidden;
                    Process.Start(psi);
                }
                catch { }
            }
            return hasGitRepo;
        }

        private static void KillRunningApp()
        {
            try
            {
                string[] names = new string[] { "Framex", "GameBoosterPro", "PCBoosterPro" };
                foreach (string n in names)
                {
                    foreach (Process p in Process.GetProcessesByName(n))
                    {
                        try { p.Kill(); p.WaitForExit(2000); } catch { }
                    }
                }
                Thread.Sleep(300);
            }
            catch { }
        }

        private static void ExtractResourceIfPresent(Assembly asm, string resName, string destPath)
        {
            using (Stream s = asm.GetManifestResourceStream(resName))
            {
                if (s == null) return;

                // Clean up any previous .old file
                string oldPath = destPath + ".old";
                try { if (File.Exists(oldPath)) File.Delete(oldPath); } catch { }

                // Retry loop + Windows rename-aside fallback if executable is still locked
                for (int attempt = 0; attempt < 3; attempt++)
                {
                    try
                    {
                        if (attempt > 0 && File.Exists(destPath))
                        {
                            try { File.Move(destPath, oldPath); } catch { }
                        }
                        s.Position = 0;
                        using (FileStream fs = new FileStream(destPath, FileMode.Create, FileAccess.Write, FileShare.None))
                        {
                            s.CopyTo(fs);
                        }
                        return;
                    }
                    catch (Exception)
                    {
                        if (attempt == 2) throw;
                        KillRunningApp();
                        Thread.Sleep(400);
                    }
                }
            }
        }

        private static void CreateShortcut(string lnkPath, string targetPath, string workDir, string iconPath, string desc)
        {
            try
            {
                Type t = Type.GetTypeFromProgID("WScript.Shell");
                object shell = Activator.CreateInstance(t);
                object sc = t.InvokeMember("CreateShortcut", BindingFlags.InvokeMethod, null, shell, new object[] { lnkPath });
                Type st = sc.GetType();
                st.InvokeMember("TargetPath", BindingFlags.SetProperty, null, sc, new object[] { targetPath });
                st.InvokeMember("WorkingDirectory", BindingFlags.SetProperty, null, sc, new object[] { workDir });
                if (File.Exists(iconPath))
                    st.InvokeMember("IconLocation", BindingFlags.SetProperty, null, sc, new object[] { iconPath + ",0" });
                st.InvokeMember("Description", BindingFlags.SetProperty, null, sc, new object[] { desc });
                st.InvokeMember("Save", BindingFlags.InvokeMethod, null, sc, null);
            }
            catch { }
        }

        [STAThread]
        public static void Main(string[] args)
        {
            bool uninstall = false;
            bool silent = false;
            if (args != null)
            {
                foreach (string a in args)
                {
                    if (a.Equals("--uninstall", StringComparison.OrdinalIgnoreCase) || a.Equals("/uninstall", StringComparison.OrdinalIgnoreCase)) uninstall = true;
                    if (a.Equals("--silent", StringComparison.OrdinalIgnoreCase) || a.Equals("/S", StringComparison.OrdinalIgnoreCase)) silent = true;
                }
            }

            string dir = System.IO.Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), "Framex");
            string exe = System.IO.Path.Combine(dir, "Framex.exe");
            string ico = System.IO.Path.Combine(dir, "app.ico");
            string uninst = System.IO.Path.Combine(dir, "Uninstall.exe");

            if (silent)
            {
                if (uninstall) PerformUninstall(dir, exe, uninst);
                else PerformInstall(ref dir, ref exe, ref ico, ref uninst, true, true, false, null);
                return;
            }

            Application app = new Application();
            SetupWindow win = new SetupWindow(uninstall, false);
            app.Run(win);
        }
    }
}
