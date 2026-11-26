using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Net.Sockets;
using System.Reflection;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading.Tasks;
using System.Web.Script.Serialization;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Controls.Primitives;
using System.Windows.Input;
using System.Windows.Markup;
using System.Windows.Media;
using System.Windows.Shapes;
using Microsoft.Win32;

namespace AntigravityLauncher
{
    public class LauncherConfig
    {
        public bool Enabled { get; set; }
        public string Protocol { get; set; }
        public string Host { get; set; }
        public string Port { get; set; }
        public string NoProxy { get; set; }
        public string ExePath { get; set; }

        public LauncherConfig()
        {
            Enabled = true;
            Protocol = "http";
            Host = "127.0.0.1";
            Port = "7890";
            NoProxy = "localhost,127.0.0.1";
            ExePath = "";
        }
    }

    public class Program
    {
        private static readonly string ConfigDir = System.IO.Path.Combine(
            Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),
            "AntigravityLauncher");
        private static readonly string ConfigFile = System.IO.Path.Combine(ConfigDir, "config.json");
        private static readonly int[] CommonPorts = new[] { 7890, 7897, 10809, 10808, 7891, 1080 };

        [STAThread]
        public static void Main()
        {
            var app = new Application();
            var win = BuildWindow();
            app.Run(win);
        }

        private static Window BuildWindow()
        {
            string xaml = @"
<Window xmlns='http://schemas.microsoft.com/winfx/2006/xaml/presentation'
        xmlns:x='http://schemas.microsoft.com/winfx/2006/xaml'
        Title='Antigravity 启动器'
        Width='460' SizeToContent='Height'
        WindowStartupLocation='CenterScreen'
        WindowStyle='None' AllowsTransparency='True' Background='Transparent'
        ResizeMode='NoResize' FontFamily='Microsoft YaHei UI, Segoe UI'>
    <Window.Resources>
        <!-- 圆角输入框 -->
        <Style x:Key='ModernTextBox' TargetType='TextBox'>
            <Setter Property='Height' Value='36'/>
            <Setter Property='Padding' Value='10,0'/>
            <Setter Property='VerticalContentAlignment' Value='Center'/>
            <Setter Property='FontSize' Value='13'/>
            <Setter Property='Foreground' Value='#1E293B'/>
            <Setter Property='Background' Value='#F8FAFC'/>
            <Setter Property='BorderBrush' Value='#E2E8F0'/>
            <Setter Property='BorderThickness' Value='1'/>
            <Setter Property='Template'>
                <Setter.Value>
                    <ControlTemplate TargetType='TextBox'>
                        <Border x:Name='Bd' Background='{TemplateBinding Background}'
                                BorderBrush='{TemplateBinding BorderBrush}'
                                BorderThickness='{TemplateBinding BorderThickness}'
                                CornerRadius='8'>
                            <ScrollViewer x:Name='PART_ContentHost' Margin='2,0' VerticalAlignment='Center'/>
                        </Border>
                        <ControlTemplate.Triggers>
                            <Trigger Property='IsKeyboardFocused' Value='True'>
                                <Setter TargetName='Bd' Property='BorderBrush' Value='#3B82F6'/>
                                <Setter TargetName='Bd' Property='Background' Value='#FFFFFF'/>
                            </Trigger>
                            <Trigger Property='IsEnabled' Value='False'>
                                <Setter TargetName='Bd' Property='Background' Value='#F1F5F9'/>
                                <Setter Property='Foreground' Value='#94A3B8'/>
                            </Trigger>
                        </ControlTemplate.Triggers>
                    </ControlTemplate>
                </Setter.Value>
            </Setter>
        </Style>

        <!-- 胶囊开关 ToggleSwitch -->
        <Style x:Key='ToggleSwitch' TargetType='CheckBox'>
            <Setter Property='Cursor' Value='Hand'/>
            <Setter Property='Template'>
                <Setter.Value>
                    <ControlTemplate TargetType='CheckBox'>
                        <Border x:Name='Track' Width='42' Height='24' CornerRadius='12' Background='#CBD5E1'>
                            <Ellipse x:Name='Thumb' Width='18' Height='18' Fill='White'
                                     HorizontalAlignment='Left' Margin='3,0,0,0'>
                                <Ellipse.Effect>
                                    <DropShadowEffect BlurRadius='4' ShadowDepth='1' Opacity='0.2'/>
                                </Ellipse.Effect>
                            </Ellipse>
                        </Border>
                        <ControlTemplate.Triggers>
                            <Trigger Property='IsChecked' Value='True'>
                                <Setter TargetName='Track' Property='Background' Value='#2563EB'/>
                                <Setter TargetName='Thumb' Property='HorizontalAlignment' Value='Right'/>
                                <Setter TargetName='Thumb' Property='Margin' Value='0,0,3,0'/>
                            </Trigger>
                        </ControlTemplate.Triggers>
                    </ControlTemplate>
                </Setter.Value>
            </Setter>
        </Style>

        <!-- 次级按钮 -->
        <Style x:Key='SecondaryButton' TargetType='Button'>
            <Setter Property='Height' Value='34'/>
            <Setter Property='Padding' Value='12,0'/>
            <Setter Property='FontSize' Value='12.5'/>
            <Setter Property='Foreground' Value='#334155'/>
            <Setter Property='Background' Value='#F1F5F9'/>
            <Setter Property='Cursor' Value='Hand'/>
            <Setter Property='Template'>
                <Setter.Value>
                    <ControlTemplate TargetType='Button'>
                        <Border x:Name='Bd' Background='{TemplateBinding Background}' CornerRadius='8'
                                BorderBrush='#E2E8F0' BorderThickness='1' Padding='{TemplateBinding Padding}'>
                            <ContentPresenter HorizontalAlignment='Center' VerticalAlignment='Center'/>
                        </Border>
                        <ControlTemplate.Triggers>
                            <Trigger Property='IsMouseOver' Value='True'>
                                <Setter TargetName='Bd' Property='Background' Value='#E2E8F0'/>
                            </Trigger>
                            <Trigger Property='IsEnabled' Value='False'>
                                <Setter Property='Opacity' Value='0.5'/>
                            </Trigger>
                        </ControlTemplate.Triggers>
                    </ControlTemplate>
                </Setter.Value>
            </Setter>
        </Style>

        <!-- 主启动按钮 -->
        <Style x:Key='PrimaryButton' TargetType='Button'>
            <Setter Property='Height' Value='42'/>
            <Setter Property='FontSize' Value='14'/>
            <Setter Property='FontWeight' Value='SemiBold'/>
            <Setter Property='Foreground' Value='White'/>
            <Setter Property='Cursor' Value='Hand'/>
            <Setter Property='Template'>
                <Setter.Value>
                    <ControlTemplate TargetType='Button'>
                        <Border x:Name='Bd' CornerRadius='10'>
                            <Border.Background>
                                <LinearGradientBrush StartPoint='0,0' EndPoint='1,0'>
                                    <GradientStop Color='#2563EB' Offset='0'/>
                                    <GradientStop Color='#3B82F6' Offset='1'/>
                                </LinearGradientBrush>
                            </Border.Background>
                            <ContentPresenter HorizontalAlignment='Center' VerticalAlignment='Center'/>
                        </Border>
                        <ControlTemplate.Triggers>
                            <Trigger Property='IsMouseOver' Value='True'>
                                <Setter TargetName='Bd' Property='Opacity' Value='0.92'/>
                            </Trigger>
                            <Trigger Property='IsPressed' Value='True'>
                                <Setter TargetName='Bd' Property='Opacity' Value='0.82'/>
                            </Trigger>
                        </ControlTemplate.Triggers>
                    </ControlTemplate>
                </Setter.Value>
            </Setter>
        </Style>

        <!-- 关闭按钮 -->
        <Style x:Key='CloseButton' TargetType='Button'>
            <Setter Property='Width' Value='28'/>
            <Setter Property='Height' Value='28'/>
            <Setter Property='FontSize' Value='13'/>
            <Setter Property='Foreground' Value='#64748B'/>
            <Setter Property='Background' Value='Transparent'/>
            <Setter Property='Cursor' Value='Hand'/>
            <Setter Property='Template'>
                <Setter.Value>
                    <ControlTemplate TargetType='Button'>
                        <Border x:Name='Bd' Background='{TemplateBinding Background}' CornerRadius='7'>
                            <ContentPresenter HorizontalAlignment='Center' VerticalAlignment='Center'/>
                        </Border>
                        <ControlTemplate.Triggers>
                            <Trigger Property='IsMouseOver' Value='True'>
                                <Setter TargetName='Bd' Property='Background' Value='#FEE2E2'/>
                                <Setter Property='Foreground' Value='#DC2626'/>
                            </Trigger>
                        </ControlTemplate.Triggers>
                    </ControlTemplate>
                </Setter.Value>
            </Setter>
        </Style>
    </Window.Resources>

    <!-- 外层阴影容器 -->
    <Border Margin='14' Background='#FFFFFF' CornerRadius='16' BorderBrush='#E2E8F0' BorderThickness='1'>
        <Border.Effect>
            <DropShadowEffect BlurRadius='22' ShadowDepth='4' Direction='270' Color='#0F172A' Opacity='0.12'/>
        </Border.Effect>

        <StackPanel Margin='22,18,22,22'>
            <!-- 顶部标题栏（可拖动） -->
            <Grid x:Name='TitleBar' Background='Transparent' Margin='0,0,0,14'>
                <StackPanel Orientation='Horizontal' VerticalAlignment='Center'>
                    <Border Width='26' Height='26' CornerRadius='7' Margin='0,0,10,0'>
                        <Border.Background>
                            <LinearGradientBrush StartPoint='0,0' EndPoint='1,1'>
                                <GradientStop Color='#2563EB' Offset='0'/>
                                <GradientStop Color='#60A5FA' Offset='1'/>
                            </LinearGradientBrush>
                        </Border.Background>
                        <TextBlock Text='A' Foreground='White' FontWeight='Bold' FontSize='14'
                                   HorizontalAlignment='Center' VerticalAlignment='Center'/>
                    </Border>
                    <StackPanel VerticalAlignment='Center'>
                        <TextBlock Text='Antigravity 启动器' FontSize='15' FontWeight='SemiBold' Foreground='#0F172A'/>
                        <TextBlock Text='独立代理注入 · 免开全局 TUN' FontSize='11' Foreground='#64748B'/>
                    </StackPanel>
                </StackPanel>
                <Button x:Name='BtnClose' Content='✕' Style='{StaticResource CloseButton}' HorizontalAlignment='Right' VerticalAlignment='Top'/>
            </Grid>

            <!-- 状态胶囊 -->
            <Border x:Name='StatusBadge' Background='#F0FDF4' BorderBrush='#BBF7D0' BorderThickness='1'
                    CornerRadius='10' Padding='12,8' Margin='0,0,0,14'>
                <StackPanel Orientation='Horizontal'>
                    <Ellipse x:Name='StatusDot' Width='8' Height='8' Fill='#16A34A' Margin='0,0,8,0' VerticalAlignment='Center'/>
                    <TextBlock x:Name='StatusText' Text='正在检测本地代理端口...' FontSize='12.5' Foreground='#166534' VerticalAlignment='Center'/>
                </StackPanel>
            </Border>

            <!-- 主设置卡片 -->
            <Border Background='#F8FAFC' BorderBrush='#E2E8F0' BorderThickness='1' CornerRadius='12' Padding='16,14'>
                <StackPanel>
                    <!-- 开关行 -->
                    <Grid Margin='0,0,0,14'>
                        <StackPanel VerticalAlignment='Center'>
                            <TextBlock Text='启用独立代理启动' FontSize='13.5' FontWeight='SemiBold' Foreground='#1E293B'/>
                            <TextBlock Text='仅对 Antigravity 生效，不影响电脑其他软件' FontSize='11.5' Foreground='#64748B' Margin='0,2,0,0'/>
                        </StackPanel>
                        <CheckBox x:Name='ChkEnable' Style='{StaticResource ToggleSwitch}' HorizontalAlignment='Right' VerticalAlignment='Center' IsChecked='True'/>
                    </Grid>

                    <!-- 代理地址行 -->
                    <TextBlock Text='代理协议与端口' FontSize='12' Foreground='#475569' Margin='0,0,0,6'/>
                    <Grid>
                        <Grid.ColumnDefinitions>
                            <ColumnDefinition Width='84'/>
                            <ColumnDefinition Width='8'/>
                            <ColumnDefinition Width='*'/>
                            <ColumnDefinition Width='8'/>
                            <ColumnDefinition Width='88'/>
                            <ColumnDefinition Width='8'/>
                            <ColumnDefinition Width='Auto'/>
                        </Grid.ColumnDefinitions>

                        <ComboBox x:Name='CmbProto' Grid.Column='0' Height='36' FontSize='13' VerticalContentAlignment='Center'>
                            <ComboBoxItem Content='http' IsSelected='True'/>
                            <ComboBoxItem Content='socks5'/>
                        </ComboBox>

                        <TextBox x:Name='TxtHost' Grid.Column='2' Style='{StaticResource ModernTextBox}' Text='127.0.0.1'/>
                        <TextBox x:Name='TxtPort' Grid.Column='4' Style='{StaticResource ModernTextBox}' Text='7890'/>
                        <Button x:Name='BtnAutoDetect' Grid.Column='6' Content='自动探测' Style='{StaticResource SecondaryButton}' Height='36'/>
                    </Grid>
                </StackPanel>
            </Border>

            <!-- 高级设置折叠区 -->
            <Expander x:Name='ExpAdvanced' Header='高级设置（程序路径 / 排除地址）' Foreground='#64748B'
                      FontSize='12' Margin='0,12,0,0' IsExpanded='False'>
                <Border Background='#F8FAFC' BorderBrush='#E2E8F0' BorderThickness='1' CornerRadius='10' Padding='12' Margin='0,6,0,0'>
                    <StackPanel>
                        <TextBlock Text='程序路径 (Antigravity.exe)' FontSize='11.5' Foreground='#475569' Margin='0,0,0,4'/>
                        <Grid Margin='0,0,0,10'>
                            <Grid.ColumnDefinitions>
                                <ColumnDefinition Width='*'/>
                                <ColumnDefinition Width='8'/>
                                <ColumnDefinition Width='Auto'/>
                            </Grid.ColumnDefinitions>
                            <TextBox x:Name='TxtExe' Grid.Column='0' Style='{StaticResource ModernTextBox}' Height='32' FontSize='12'/>
                            <Button x:Name='BtnBrowse' Grid.Column='2' Content='浏览...' Style='{StaticResource SecondaryButton}' Height='32'/>
                        </Grid>

                        <TextBlock Text='排除地址 (NO_PROXY)' FontSize='11.5' Foreground='#475569' Margin='0,0,0,4'/>
                        <TextBox x:Name='TxtNoProxy' Style='{StaticResource ModernTextBox}' Height='32' FontSize='12' Text='localhost,127.0.0.1' Margin='0,0,0,10'/>

                        <Button x:Name='BtnShortcut' Content='创建桌面快捷方式' Style='{StaticResource SecondaryButton}' HorizontalAlignment='Left'/>
                    </StackPanel>
                </Border>
            </Expander>

            <!-- 底部主按钮 -->
            <Button x:Name='BtnStart' Content='立即启动 Antigravity' Style='{StaticResource PrimaryButton}' Margin='0,16,0,0'/>
        </StackPanel>
    </Border>
</Window>";

            var win = (Window)XamlReader.Parse(xaml);

            // 查找控件
            var titleBar = (Grid)win.FindName("TitleBar");
            var btnClose = (Button)win.FindName("BtnClose");
            var statusBadge = (Border)win.FindName("StatusBadge");
            var statusDot = (Ellipse)win.FindName("StatusDot");
            var statusText = (TextBlock)win.FindName("StatusText");
            var chkEnable = (CheckBox)win.FindName("ChkEnable");
            var cmbProto = (ComboBox)win.FindName("CmbProto");
            var txtHost = (TextBox)win.FindName("TxtHost");
            var txtPort = (TextBox)win.FindName("TxtPort");
            var btnAutoDetect = (Button)win.FindName("BtnAutoDetect");
            var txtExe = (TextBox)win.FindName("TxtExe");
            var btnBrowse = (Button)win.FindName("BtnBrowse");
            var txtNoProxy = (TextBox)win.FindName("TxtNoProxy");
            var btnShortcut = (Button)win.FindName("BtnShortcut");
            var btnStart = (Button)win.FindName("BtnStart");
            var expAdvanced = (Expander)win.FindName("ExpAdvanced");

            // 读取配置并自动识别程序路径
            var cfg = LoadConfig();
            if (string.IsNullOrWhiteSpace(cfg.ExePath) || !File.Exists(cfg.ExePath))
            {
                string foundExe = FindAntigravityExe();
                if (!string.IsNullOrEmpty(foundExe))
                {
                    cfg.ExePath = foundExe;
                }
            }

            chkEnable.IsChecked = cfg.Enabled;
            cmbProto.SelectedIndex = cfg.Protocol == "socks5" ? 1 : 0;
            txtHost.Text = string.IsNullOrWhiteSpace(cfg.Host) ? "127.0.0.1" : cfg.Host;
            txtPort.Text = string.IsNullOrWhiteSpace(cfg.Port) ? "7890" : cfg.Port;
            txtNoProxy.Text = string.IsNullOrWhiteSpace(cfg.NoProxy) ? "localhost,127.0.0.1" : cfg.NoProxy;
            txtExe.Text = cfg.ExePath ?? "";

            // 辅助更新状态栏
            Action<string, string, string, string> setStatus = (msg, bg, border, fg) =>
            {
                statusText.Text = msg;
                statusBadge.Background = new SolidColorBrush((Color)ColorConverter.ConvertFromString(bg));
                statusBadge.BorderBrush = new SolidColorBrush((Color)ColorConverter.ConvertFromString(border));
                var fgBrush = new SolidColorBrush((Color)ColorConverter.ConvertFromString(fg));
                statusText.Foreground = fgBrush;
                statusDot.Fill = fgBrush;
            };

            // 异步检测指定端口或自动探测
            Func<bool, Task> checkProxyAsync = async (autoFallback) =>
            {
                if (chkEnable.IsChecked != true)
                {
                    setStatus("当前为直连模式，不使用代理", "#F1F5F9", "#E2E8F0", "#475569");
                    return;
                }

                string h = txtHost.Text.Trim();
                int p;
                if (int.TryParse(txtPort.Text.Trim(), out p) && p > 0 && p <= 65535)
                {
                    if (await TestTcpPortAsync(h, p, 250))
                    {
                        setStatus(string.Format("代理已就绪 ({0}:{1})", h, p), "#F0FDF4", "#BBF7D0", "#166534");
                        return;
                    }
                }

                if (autoFallback)
                {
                    var detected = await AutoDetectProxyAsync();
                    if (detected != null)
                    {
                        txtHost.Text = detected.Item1;
                        txtPort.Text = detected.Item2.ToString();
                        setStatus(string.Format("已自动识别本地代理 ({0}:{1})", detected.Item1, detected.Item2), "#F0FDF4", "#BBF7D0", "#166534");
                        return;
                    }
                }

                setStatus("未检测到代理端口，请确认代理软件已开启", "#FFFBEB", "#FDE68A", "#B45309");
            };

            Action updateEnabledState = () =>
            {
                bool on = chkEnable.IsChecked == true;
                cmbProto.IsEnabled = on;
                txtHost.IsEnabled = on;
                txtPort.IsEnabled = on;
                btnAutoDetect.IsEnabled = on;
                txtNoProxy.IsEnabled = on;
            };

            // 事件绑定
            titleBar.MouseLeftButtonDown += (s, e) => { if (e.ButtonState == MouseButtonState.Pressed) win.DragMove(); };
            btnClose.Click += (s, e) => win.Close();

            chkEnable.Checked += async (s, e) => { updateEnabledState(); await checkProxyAsync(false); };
            chkEnable.Unchecked += async (s, e) => { updateEnabledState(); await checkProxyAsync(false); };

            txtPort.TextChanged += async (s, e) => { await checkProxyAsync(false); };
            btnAutoDetect.Click += async (s, e) => { await checkProxyAsync(true); };

            btnBrowse.Click += (s, e) =>
            {
                var dlg = new OpenFileDialog
                {
                    Filter = "Antigravity.exe|*.exe|所有文件|*.*"
                };
                if (!string.IsNullOrWhiteSpace(txtExe.Text) && File.Exists(txtExe.Text))
                {
                    dlg.InitialDirectory = System.IO.Path.GetDirectoryName(txtExe.Text);
                }
                if (dlg.ShowDialog() == true)
                {
                    txtExe.Text = dlg.FileName;
                }
            };

            btnShortcut.Click += (s, e) =>
            {
                try
                {
                    string selfExe = Process.GetCurrentProcess().MainModule.FileName;
                    string desktop = Environment.GetFolderPath(Environment.SpecialFolder.DesktopDirectory);
                    string lnkPath = System.IO.Path.Combine(desktop, "Antigravity (代理启动).lnk");
                    string iconPath = File.Exists(txtExe.Text.Trim()) ? txtExe.Text.Trim() : selfExe;
                    CreateShortcut(lnkPath, selfExe, iconPath);
                    MessageBox.Show("已在桌面创建快捷方式！", "成功", MessageBoxButton.OK, MessageBoxImage.Information);
                }
                catch (Exception ex)
                {
                    MessageBox.Show("创建失败：" + ex.Message, "错误", MessageBoxButton.OK, MessageBoxImage.Error);
                }
            };

            Action launchAction = () =>
            {
                string exe = txtExe.Text.Trim();
                if (string.IsNullOrEmpty(exe) || !File.Exists(exe))
                {
                    expAdvanced.IsExpanded = true;
                    MessageBox.Show("未找到 Antigravity.exe，请在高级设置中手动选择程序路径。", "提示", MessageBoxButton.OK, MessageBoxImage.Warning);
                    return;
                }

                string proto = ((ComboBoxItem)cmbProto.SelectedItem).Content.ToString();
                string host = txtHost.Text.Trim();
                string portStr = txtPort.Text.Trim();
                string noProxy = txtNoProxy.Text.Trim();
                bool enabled = chkEnable.IsChecked == true;

                if (enabled)
                {
                    int portNum;
                    if (!int.TryParse(portStr, out portNum) || portNum < 1 || portNum > 65535)
                    {
                        MessageBox.Show("请输入有效的端口号（1-65535）。", "端口错误", MessageBoxButton.OK, MessageBoxImage.Warning);
                        return;
                    }
                    if (string.IsNullOrWhiteSpace(host))
                    {
                        MessageBox.Show("代理主机地址不能为空。", "地址错误", MessageBoxButton.OK, MessageBoxImage.Warning);
                        return;
                    }
                }

                // 保存配置
                SaveConfig(new LauncherConfig
                {
                    Enabled = enabled,
                    Protocol = proto,
                    Host = host,
                    Port = portStr,
                    NoProxy = noProxy,
                    ExePath = exe
                });

                // 仅对子进程注入环境变量
                var psi = new ProcessStartInfo
                {
                    FileName = exe,
                    WorkingDirectory = System.IO.Path.GetDirectoryName(exe),
                    UseShellExecute = false
                };

                if (enabled)
                {
                    string proxyUrl = string.Format("{0}://{1}:{2}", proto, host, portStr);
                    psi.EnvironmentVariables["HTTP_PROXY"] = proxyUrl;
                    psi.EnvironmentVariables["HTTPS_PROXY"] = proxyUrl;
                    psi.EnvironmentVariables["http_proxy"] = proxyUrl;
                    psi.EnvironmentVariables["https_proxy"] = proxyUrl;
                    psi.EnvironmentVariables["NO_PROXY"] = noProxy;
                    psi.EnvironmentVariables["no_proxy"] = noProxy;
                }
                else
                {
                    psi.EnvironmentVariables.Remove("HTTP_PROXY");
                    psi.EnvironmentVariables.Remove("HTTPS_PROXY");
                    psi.EnvironmentVariables.Remove("http_proxy");
                    psi.EnvironmentVariables.Remove("https_proxy");
                    psi.EnvironmentVariables.Remove("NO_PROXY");
                    psi.EnvironmentVariables.Remove("no_proxy");
                }

                Process.Start(psi);
                win.Close();
            };

            btnStart.Click += (s, e) => launchAction();
            win.KeyDown += (s, e) => { if (e.Key == Key.Enter) launchAction(); };

            win.Loaded += async (s, e) =>
            {
                updateEnabledState();
                await checkProxyAsync(true);
            };

            return win;
        }

        private static LauncherConfig LoadConfig()
        {
            try
            {
                if (File.Exists(ConfigFile))
                {
                    string json = File.ReadAllText(ConfigFile, Encoding.UTF8);
                    return new JavaScriptSerializer().Deserialize<LauncherConfig>(json) ?? new LauncherConfig();
                }
            }
            catch { }
            return new LauncherConfig();
        }

        private static void SaveConfig(LauncherConfig cfg)
        {
            try
            {
                Directory.CreateDirectory(ConfigDir);
                string json = new JavaScriptSerializer().Serialize(cfg);
                File.WriteAllText(ConfigFile, json, Encoding.UTF8);
            }
            catch { }
        }

        private static async Task<bool> TestTcpPortAsync(string host, int port, int timeoutMs)
        {
            try
            {
                using (var client = new TcpClient())
                {
                    var connectTask = client.ConnectAsync(host, port);
                    var completed = await Task.WhenAny(connectTask, Task.Delay(timeoutMs));
                    return completed == connectTask && client.Connected;
                }
            }
            catch
            {
                return false;
            }
        }

        private static async Task<Tuple<string, int>> AutoDetectProxyAsync()
        {
            // 1. 优先读取 Windows 系统代理
            try
            {
                using (var key = Registry.CurrentUser.OpenSubKey(@"Software\Microsoft\Windows\CurrentVersion\Internet Settings"))
                {
                    if (key != null)
                    {
                        object enabledObj = key.GetValue("ProxyEnable");
                        object serverObj = key.GetValue("ProxyServer");
                        if (enabledObj != null && Convert.ToInt32(enabledObj) == 1 && serverObj != null)
                        {
                            string server = serverObj.ToString().Trim();
                            if (server.Contains("="))
                            {
                                // 处理如 "http=127.0.0.1:7890;https=127.0.0.1:7890"
                                foreach (var part in server.Split(';'))
                                {
                                    if (part.StartsWith("http=", StringComparison.OrdinalIgnoreCase) ||
                                        part.StartsWith("https=", StringComparison.OrdinalIgnoreCase))
                                    {
                                        server = part.Split('=')[1];
                                        break;
                                    }
                                }
                            }
                            string[] hp = server.Split(':');
                            int p;
                            if (hp.Length == 2 && int.TryParse(hp[1], out p))
                            {
                                if (await TestTcpPortAsync(hp[0], p, 250))
                                    return Tuple.Create(hp[0], p);
                            }
                        }
                    }
                }
            }
            catch { }

            // 2. 并发探测常见本地代理端口
            foreach (int p in CommonPorts)
            {
                if (await TestTcpPortAsync("127.0.0.1", p, 180))
                {
                    return Tuple.Create("127.0.0.1", p);
                }
            }
            return null;
        }

        private static string FindAntigravityExe()
        {
            var candidates = new List<string>
            {
                System.IO.Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), @"Programs\antigravity\Antigravity.exe"),
                System.IO.Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.ProgramFiles), @"Antigravity\Antigravity.exe"),
                System.IO.Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.ProgramFilesX86), @"Antigravity\Antigravity.exe")
            };

            foreach (var c in candidates)
            {
                if (File.Exists(c)) return c;
            }

            // 从卸载注册表检索
            string[] regRoots = new[]
            {
                @"Software\Microsoft\Windows\CurrentVersion\Uninstall",
                @"Software\WOW6432Node\Microsoft\Windows\CurrentVersion\Uninstall"
            };
            RegistryKey[] hives = new[] { Registry.CurrentUser, Registry.LocalMachine };

            foreach (var hive in hives)
            {
                foreach (var root in regRoots)
                {
                    try
                    {
                        using (var rk = hive.OpenSubKey(root))
                        {
                            if (rk == null) continue;
                            foreach (var sub in rk.GetSubKeyNames())
                            {
                                using (var sk = rk.OpenSubKey(sub))
                                {
                                    if (sk == null) continue;
                                    string name = sk.GetValue("DisplayName") as string ?? "";
                                    if (name.IndexOf("Antigravity", StringComparison.OrdinalIgnoreCase) >= 0)
                                    {
                                        string icon = sk.GetValue("DisplayIcon") as string ?? "";
                                        icon = icon.Trim('"').Split(',')[0];
                                        if (File.Exists(icon) && icon.EndsWith(".exe", StringComparison.OrdinalIgnoreCase))
                                            return icon;

                                        string loc = sk.GetValue("InstallLocation") as string ?? "";
                                        if (!string.IsNullOrEmpty(loc))
                                        {
                                            string exe = System.IO.Path.Combine(loc.Trim('"'), "Antigravity.exe");
                                            if (File.Exists(exe)) return exe;
                                        }
                                    }
                                }
                            }
                        }
                    }
                    catch { }
                }
            }
            return "";
        }

        private static void CreateShortcut(string lnkPath, string targetExe, string iconPath)
        {
            Type t = Type.GetTypeFromProgID("WScript.Shell");
            dynamic shell = Activator.CreateInstance(t);
            var sc = shell.CreateShortcut(lnkPath);
            sc.TargetPath = targetExe;
            sc.WorkingDirectory = System.IO.Path.GetDirectoryName(targetExe);
            sc.IconLocation = iconPath + ",0";
            sc.Save();
        }
    }
}
