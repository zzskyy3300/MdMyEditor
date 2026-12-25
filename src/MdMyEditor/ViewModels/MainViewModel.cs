using System.Collections.ObjectModel;
using System.ComponentModel;
using CommunityToolkit.Mvvm.ComponentModel;
using MdMyEditor.Models;
using MdMyEditor.Services;

namespace MdMyEditor.ViewModels;

public sealed partial class MainViewModel : ObservableObject
{
    private readonly IFileService _fileService;
    private readonly IMarkdownService _markdownService;
    private readonly IThemeService _themeService;
    private readonly ISettingsService _settingsService;
    private CancellationTokenSource? _renderCts;
    private EditorMode _modeBeforeSplit = EditorMode.Reading;

    [ObservableProperty] private string text = string.Empty;
    [ObservableProperty] private bool isDirty;
    [ObservableProperty] private string statusText = "就绪";
    [ObservableProperty] private string currentTheme = "light";
    [ObservableProperty] private int fontSize = 16;
    [ObservableProperty] private EditorMode currentMode = EditorMode.Reading;
    [ObservableProperty] private HeadingItem? selectedHeading;

    public ObservableCollection<HeadingItem> Headings { get; } = new();

    public MarkdownDocument Document { get; } = new();

    public bool IsReadingMode => CurrentMode == EditorMode.Reading;
    public bool IsEditingMode => CurrentMode == EditorMode.Editing;
    public bool IsSplitMode => CurrentMode == EditorMode.Split;
    public string ModeLabel => CurrentMode switch
    {
        EditorMode.Reading => "阅读模式",
        EditorMode.Editing => "编辑模式",
        EditorMode.Split => "分屏模式",
        _ => string.Empty
    };

    public event EventHandler<RenderResult>? RenderUpdated;
    public event EventHandler? ThemeChanged;
    public event EventHandler? SaveRequested;
    public event EventHandler? ExitRequested;
    public event EventHandler<HeadingItem>? HeadingJumpRequested;

    public MainViewModel(
        IFileService fileService,
        IMarkdownService markdownService,
        IThemeService themeService,
        ISettingsService settingsService)
    {
        _fileService = fileService;
        _markdownService = markdownService;
        _themeService = themeService;
        _settingsService = settingsService;

        var settings = _settingsService.Load();
        CurrentTheme = _themeService.AvailableThemes.Contains(settings.Theme) ? settings.Theme : "light";
        FontSize = Math.Clamp(settings.FontSize, 12, 28);
        CurrentMode = settings.Mode;

        PropertyChanged += OnPropertyChanged;
    }

    private void OnPropertyChanged(object? sender, PropertyChangedEventArgs e)
    {
        if (e.PropertyName == nameof(Text))
        {
            Document.Text = Text;
            IsDirty = true;
            _ = DebouncedRenderAsync();
        }
        else if (e.PropertyName == nameof(CurrentMode))
        {
            OnPropertyChanged(nameof(IsReadingMode));
            OnPropertyChanged(nameof(IsEditingMode));
            OnPropertyChanged(nameof(IsSplitMode));
            OnPropertyChanged(nameof(ModeLabel));
        }
    }

    /// <summary>分屏按钮：进入分屏时记住原模式，再点一次回到原模式。</summary>
    public void ToggleSplitMode()
    {
        if (CurrentMode == EditorMode.Split)
        {
            SetMode(_modeBeforeSplit);
        }
        else
        {
            _modeBeforeSplit = CurrentMode;
            SetMode(EditorMode.Split);
        }
    }

    /// <summary>视图 → 默认配置：恢复阅读 + 浅色 + 字号 16，并持久化。</summary>
    public void ResetToDefault()
    {
        _modeBeforeSplit = EditorMode.Reading;
        CurrentMode = EditorMode.Reading;
        CurrentTheme = "light";
        FontSize = 16;

        var settings = _settingsService.Load();
        settings.Mode = EditorMode.Reading;
        settings.Theme = "light";
        settings.FontSize = 16;
        _settingsService.Save(settings);

        StatusText = "已恢复默认配置（阅读 · 浅色 · 字号 16）";
        ThemeChanged?.Invoke(this, EventArgs.Empty);
        RenderUpdated?.Invoke(this, _markdownService.Render(Text));
    }

    private async Task DebouncedRenderAsync()
    {
        _renderCts?.Cancel();
        _renderCts = new CancellationTokenSource();
        var token = _renderCts.Token;
        try
        {
            await Task.Delay(250, token);
            var result = await Task.Run(() => _markdownService.Render(Text), token);
            if (token.IsCancellationRequested) return;

            Headings.Clear();
            foreach (var h in result.Headings) Headings.Add(h);
            RenderUpdated?.Invoke(this, result);
            StatusText = $"{Document.DisplayName} · {Document.WordCount} 字 · {(IsDirty ? "未保存" : "已保存")}";
        }
        catch (OperationCanceledException)
        {
            // 预期：输入过程中被新输入取消
        }
    }

    public async Task NewDocumentAsync()
    {
        Document.FilePath = null;
        Document.Text = string.Empty;
        Document.IsDirty = false;
        Text = string.Empty;
        IsDirty = false;
        StatusText = "新建文档";
        await DebouncedRenderAsync();
    }

    public async Task OpenAsync(string path)
    {
        var doc = await _fileService.OpenAsync(path);
        Document.FilePath = doc.FilePath;
        Document.Text = doc.Text;
        Document.IsDirty = false;
        Text = doc.Text;
        IsDirty = false;
        StatusText = $"已打开 {doc.DisplayName}";
        await DebouncedRenderAsync();

        var settings = _settingsService.Load();
        settings.RecentFiles.Remove(path);
        settings.RecentFiles.Insert(0, path);
        if (settings.RecentFiles.Count > settings.RecentFileLimit)
            settings.RecentFiles.RemoveRange(settings.RecentFileLimit, settings.RecentFiles.Count - settings.RecentFileLimit);
        _settingsService.Save(settings);
    }

    public async Task SaveAsync(string? path = null)
    {
        if (string.IsNullOrEmpty(Document.FilePath) && string.IsNullOrEmpty(path))
        {
            SaveRequested?.Invoke(this, EventArgs.Empty);
            return;
        }

        await _fileService.SaveAsync(Document, path);
        IsDirty = false;
        StatusText = $"已保存 {Document.DisplayName}";
    }

    public void ToggleTheme()
    {
        CurrentTheme = CurrentTheme == "light" ? "dark" : "light";
        var settings = _settingsService.Load();
        settings.Theme = CurrentTheme;
        _settingsService.Save(settings);
        ThemeChanged?.Invoke(this, EventArgs.Empty);
    }

    public void IncreaseFont() => SetFontSize(FontSize + 1);
    public void DecreaseFont() => SetFontSize(FontSize - 1);

    private void SetFontSize(int value)
    {
        FontSize = Math.Clamp(value, 12, 28);
        var settings = _settingsService.Load();
        settings.FontSize = FontSize;
        _settingsService.Save(settings);
        RenderUpdated?.Invoke(this, _markdownService.Render(Text));
    }

    public void SetMode(EditorMode mode)
    {
        CurrentMode = mode;
        if (mode != EditorMode.Split) _modeBeforeSplit = mode;
        var settings = _settingsService.Load();
        settings.Mode = mode;
        _settingsService.Save(settings);
    }

    public void JumpToHeading(HeadingItem? heading)
    {
        if (heading is null) return;
        SelectedHeading = heading;
        HeadingJumpRequested?.Invoke(this, heading);
    }

    public void RequestExit() => ExitRequested?.Invoke(this, EventArgs.Empty);
}
