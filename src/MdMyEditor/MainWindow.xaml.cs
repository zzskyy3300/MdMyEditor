using System.ComponentModel;
using System.Windows;
using System.Windows.Controls;
using MdMyEditor.Models;
using MdMyEditor.Services;
using MdMyEditor.ViewModels;
using Microsoft.Win32;

namespace MdMyEditor;

public partial class MainWindow : Window
{
    private readonly MainViewModel _vm;
    private readonly IWebViewService _webViewService;
    private readonly string? _initialFile;
    private bool _webAvailable = true;

    public MainWindow(MainViewModel vm, IWebViewService webViewService, string? initialFile = null)
    {
        InitializeComponent();
        Title = $"{AppInfo.AppName} {AppInfo.DisplayVersion}";
        _vm = vm;
        _webViewService = webViewService;
        _initialFile = initialFile;
        DataContext = _vm;

        ApplyShellTheme(_vm.CurrentTheme);
        _vm.RenderUpdated += OnRenderUpdated;
        _vm.ThemeChanged += OnThemeChanged;
        _vm.SaveRequested += OnSaveAs;
        _vm.HeadingJumpRequested += OnHeadingJump;
        _vm.ExitRequested += (_, _) => Close();

        Loaded += OnLoaded;
        Closing += OnClosing;
        ApplyMode(_vm.CurrentMode);
        _vm.PropertyChanged += OnVmPropertyChanged;
    }

    private void OnVmPropertyChanged(object? sender, PropertyChangedEventArgs e)
    {
        if (e.PropertyName == nameof(MainViewModel.CurrentMode))
            ApplyMode(_vm.CurrentMode);
    }

    /// <summary>替换外壳主题资源字典，让 WPF 窗口随预览区一起切换浅色/深色。</summary>
    private void ApplyShellTheme(string theme)
    {
        var uri = new Uri(theme == "dark"
            ? "Resources/Themes/ShellDark.xaml"
            : "Resources/Themes/ShellLight.xaml", UriKind.Relative);
        var dict = new ResourceDictionary { Source = uri };
        var merged = Application.Current.Resources.MergedDictionaries;
        for (var i = 0; i < merged.Count; i++)
        {
            if (merged[i].Source is not null &&
                merged[i].Source.OriginalString.Contains("Themes/Shell", StringComparison.OrdinalIgnoreCase))
            {
                merged[i] = dict;
                return;
            }
        }
        merged.Insert(0, dict);
    }

    private async void OnLoaded(object sender, RoutedEventArgs e)
    {
        try
        {
            var bundledPath = FindBundledWebView2Runtime();
            await _webViewService.InitializeAsync(PreviewView, bundledPath);

            var runtimeInfo = _webViewService.UsedBundledRuntime
                ? $"内置 WebView2 {_webViewService.BrowserVersion}"
                : $"系统 WebView2 {_webViewService.BrowserVersion}";
            _vm.StatusText = $"就绪 · {runtimeInfo}";

            await _webViewService.SetHtmlAsync(string.Empty, _vm.CurrentTheme, _vm.FontSize);
            await _vm.NewDocumentAsync();
        }
        catch (Exception ex)
        {
            // 渲染引擎不可用时降级为纯编辑模式：程序仍可新建/打开/保存文件。
            _webAvailable = false;
            ApplyMode(EditorMode.Editing);
            _vm.StatusText = $"渲染引擎不可用（{ex.Message}）· 已切换为纯编辑模式";
            await _vm.NewDocumentAsync();
            MessageBox.Show(
                $"无法初始化渲染引擎：\n{ex.Message}\n\n程序已切换为纯编辑模式，仍可新建/打开/保存 Markdown 文件。\n如需阅读预览，请安装 WebView2 运行时后重启。",
                "渲染引擎不可用", MessageBoxButton.OK, MessageBoxImage.Warning);
        }

        if (!string.IsNullOrWhiteSpace(_initialFile) && File.Exists(_initialFile))
            await _vm.OpenAsync(_initialFile);
    }

    /// <summary>
    /// 查找内置的 WebView2 固定版本运行时目录（直接含 msedgewebview2.exe 的那一层）。
    /// </summary>
    private static string? FindBundledWebView2Runtime()
    {
        var baseDir = AppContext.BaseDirectory;
        var runtimeRoot = Path.Combine(baseDir, "WebView2Runtime");
        if (!Directory.Exists(runtimeRoot)) return null;

        foreach (var dir in Directory.GetDirectories(runtimeRoot, "Microsoft.WebView2.FixedVersionRuntime.*"))
        {
            if (File.Exists(Path.Combine(dir, "msedgewebview2.exe")))
                return dir;
        }
        return null;
    }

    private async void OnRenderUpdated(object? sender, RenderResult result)
    {
        if (!_webAvailable) return;
        await _webViewService.SetHtmlAsync(result.Html, _vm.CurrentTheme, _vm.FontSize);
    }

    private async void OnThemeChanged(object? sender, EventArgs e)
    {
        // 先切 WPF 外壳资源，再切预览区，避免视觉不同步
        ApplyShellTheme(_vm.CurrentTheme);
        if (!_webAvailable) return;

        PreviewView.DefaultBackgroundColor = _vm.CurrentTheme == "dark"
            ? System.Drawing.Color.FromArgb(0x0D, 0x11, 0x17)
            : System.Drawing.Color.White;
        await _webViewService.SetThemeAsync(_vm.CurrentTheme);
    }

    private async void OnHeadingJump(object? sender, HeadingItem heading)
    {
        if (!_webAvailable) return;
        await _webViewService.ScrollToAnchorAsync(heading.Anchor);
    }

    private void OnNew(object sender, RoutedEventArgs e) => _ = _vm.NewDocumentAsync();

    private void OnOpen(object sender, RoutedEventArgs e)
    {
        var dlg = new OpenFileDialog
        {
            Filter = "Markdown 文件 (*.md;*.markdown;*.txt)|*.md;*.markdown;*.txt|所有文件 (*.*)|*.*",
            CheckFileExists = true
        };
        if (dlg.ShowDialog() == true)
            _ = _vm.OpenAsync(dlg.FileName);
    }

    private void OnSave(object sender, RoutedEventArgs e) => _ = _vm.SaveAsync();

    private void OnSaveAs(object? sender, EventArgs e)
    {
        var dlg = new SaveFileDialog
        {
            Filter = "Markdown 文件 (*.md)|*.md|所有文件 (*.*)|*.*",
            FileName = string.IsNullOrEmpty(_vm.Document.FilePath) ? "未命名.md" : _vm.Document.DisplayName,
            DefaultExt = ".md",
            AddExtension = true
        };
        if (dlg.ShowDialog() == true)
            _ = _vm.SaveAsync(dlg.FileName);
    }

    private void OnExit(object sender, RoutedEventArgs e) => Close();

    private void OnReadingMode(object sender, RoutedEventArgs e) => _vm.SetMode(EditorMode.Reading);
    private void OnEditingMode(object sender, RoutedEventArgs e) => _vm.SetMode(EditorMode.Editing);
    private void OnSplitMode(object sender, RoutedEventArgs e) => _vm.ToggleSplitMode();

    private void ApplyMode(EditorMode mode)
    {
        // 渲染引擎不可用时强制纯编辑模式
        if (!_webAvailable && mode != EditorMode.Editing)
            mode = EditorMode.Editing;
        if (_vm.CurrentMode != mode)
            _vm.SetMode(mode);

        EditorCol.Width = mode == EditorMode.Reading ? new GridLength(0) : new GridLength(1, GridUnitType.Star);
        PreviewCol.Width = mode == EditorMode.Editing ? new GridLength(0) : new GridLength(1, GridUnitType.Star);
        EditorSplitter.Visibility = mode == EditorMode.Split ? Visibility.Visible : Visibility.Collapsed;
        SplitterCol.Width = mode == EditorMode.Split ? new GridLength(6) : new GridLength(0);
        EditorCard.Visibility = mode == EditorMode.Reading ? Visibility.Collapsed : Visibility.Visible;
        PreviewCard.Visibility = mode == EditorMode.Editing ? Visibility.Collapsed : Visibility.Visible;
    }

    private void OnResetToDefault(object sender, RoutedEventArgs e) => _vm.ResetToDefault();
    private void OnToggleTheme(object sender, RoutedEventArgs e) => _vm.ToggleTheme();
    private void OnIncreaseFont(object sender, RoutedEventArgs e) => _vm.IncreaseFont();
    private void OnDecreaseFont(object sender, RoutedEventArgs e) => _vm.DecreaseFont();

    private void OnOutlineSelectionChanged(object sender, RoutedPropertyChangedEventArgs<object> e)
    {
        if (e.NewValue is HeadingItem heading)
            _vm.JumpToHeading(heading);
    }

    private void OnUsage(object sender, RoutedEventArgs e)
    {
        new InfoWindow($"使用说明 · {AppInfo.AppName} {AppInfo.DisplayVersion}", AppInfo.UsageText)
        {
            Owner = this
        }.ShowDialog();
    }

    private void OnAbout(object sender, RoutedEventArgs e)
    {
        var runtime = _webViewService.BrowserVersion ?? "未初始化";
        var content = $"{AppInfo.AppName} {AppInfo.DisplayVersion}\n"
            + $"以阅读为核心的本地 Markdown 编辑器\n"
            + $"渲染引擎：{runtime}\n\n"
            + new string('─', 40) + "\n\n"
            + AppInfo.AboutText;
        new InfoWindow($"关于 · {AppInfo.AppName} {AppInfo.DisplayVersion}", content)
        {
            Owner = this
        }.ShowDialog();
    }

    private void OnClosing(object? sender, CancelEventArgs e)
    {
        if (!_vm.IsDirty) return;
        var result = MessageBox.Show(
            "当前文档有未保存的修改，是否保存？", "退出",
            MessageBoxButton.YesNoCancel, MessageBoxImage.Question);
        if (result == MessageBoxResult.Cancel)
        {
            e.Cancel = true;
        }
        else if (result == MessageBoxResult.Yes)
        {
            if (string.IsNullOrEmpty(_vm.Document.FilePath))
            {
                e.Cancel = true;
                OnSaveAs(this, EventArgs.Empty);
            }
            else
            {
                _vm.SaveAsync().GetAwaiter().GetResult();
            }
        }
    }
}
