using MdMyEditor.Models;
using MdMyEditor.Services;
using MdMyEditor.ViewModels;
using Xunit;

namespace MdMyEditor.Tests;

public sealed class MainViewModelTests : IDisposable
{
    private readonly string _tempDir;
    private readonly SettingsService _settingsService;

    public MainViewModelTests()
    {
        _tempDir = Path.Combine(Path.GetTempPath(), "mdmyeditor-vm-" + Guid.NewGuid().ToString("N"));
        Directory.CreateDirectory(_tempDir);
        _settingsService = new SettingsService(Path.Combine(_tempDir, "settings.json"));
    }

    public void Dispose()
    {
        if (Directory.Exists(_tempDir)) Directory.Delete(_tempDir, true);
    }

    private MainViewModel CreateVm() =>
        new(new FileService(), new MarkdownService(), new ThemeService(), _settingsService);

    [Fact]
    public void DefaultMode_IsReading_AndStateFlagsMatch()
    {
        var vm = CreateVm();
        Assert.Equal(EditorMode.Reading, vm.CurrentMode);
        Assert.True(vm.IsReadingMode);
        Assert.False(vm.IsEditingMode);
        Assert.False(vm.IsSplitMode);
        Assert.Equal("阅读模式", vm.ModeLabel);
    }

    [Fact]
    public void SetMode_UpdatesStateFlags()
    {
        var vm = CreateVm();
        vm.SetMode(EditorMode.Editing);
        Assert.False(vm.IsReadingMode);
        Assert.True(vm.IsEditingMode);
        Assert.Equal("编辑模式", vm.ModeLabel);

        vm.SetMode(EditorMode.Split);
        Assert.True(vm.IsSplitMode);
        Assert.Equal("分屏模式", vm.ModeLabel);
    }

    [Fact]
    public void ToggleSplitMode_FromReading_ReturnsToReading()
    {
        var vm = CreateVm();
        vm.ToggleSplitMode();
        Assert.Equal(EditorMode.Split, vm.CurrentMode);
        vm.ToggleSplitMode();
        Assert.Equal(EditorMode.Reading, vm.CurrentMode);
    }

    [Fact]
    public void ToggleSplitMode_FromEditing_ReturnsToEditing()
    {
        var vm = CreateVm();
        vm.SetMode(EditorMode.Editing);
        vm.ToggleSplitMode();
        Assert.Equal(EditorMode.Split, vm.CurrentMode);
        vm.ToggleSplitMode();
        Assert.Equal(EditorMode.Editing, vm.CurrentMode);
    }

    [Fact]
    public void ResetToDefault_RestoresModeThemeFontSize_AndPersists()
    {
        var settings = _settingsService.Load();
        settings.Mode = EditorMode.Editing;
        settings.Theme = "dark";
        settings.FontSize = 22;
        settings.RecentFiles.Add("demo.md");
        _settingsService.Save(settings);

        var vm = CreateVm();
        Assert.Equal(EditorMode.Editing, vm.CurrentMode);
        Assert.Equal("dark", vm.CurrentTheme);
        Assert.Equal(22, vm.FontSize);

        vm.ResetToDefault();

        Assert.Equal(EditorMode.Reading, vm.CurrentMode);
        Assert.Equal("light", vm.CurrentTheme);
        Assert.Equal(16, vm.FontSize);
        Assert.True(vm.IsReadingMode);

        var saved = _settingsService.Load();
        Assert.Equal(EditorMode.Reading, saved.Mode);
        Assert.Equal("light", saved.Theme);
        Assert.Equal(16, saved.FontSize);
        Assert.Contains("demo.md", saved.RecentFiles);
    }

    [Fact]
    public void Version_DisplayIsV110()
    {
        Assert.Equal("v1.10", AppInfo.DisplayVersion);
        Assert.Contains("v1.10", AppInfo.UsageText);
        Assert.Contains("v1.10", AppInfo.AboutText);
    }
}
