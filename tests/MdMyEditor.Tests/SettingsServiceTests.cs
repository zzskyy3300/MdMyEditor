using MdMyEditor.Models;
using MdMyEditor.Services;
using Xunit;

namespace MdMyEditor.Tests;

public sealed class SettingsServiceTests : IDisposable
{
    private readonly string _tempDir;
    private readonly string _settingsPath;

    public SettingsServiceTests()
    {
        _tempDir = Path.Combine(Path.GetTempPath(), "mdmyeditor-settings-" + Guid.NewGuid().ToString("N"));
        Directory.CreateDirectory(_tempDir);
        _settingsPath = Path.Combine(_tempDir, "settings.json");
    }

    public void Dispose()
    {
        if (Directory.Exists(_tempDir)) Directory.Delete(_tempDir, true);
    }

    [Fact]
    public void Load_WhenNoFile_ReturnsDefaults()
    {
        var service = new SettingsService(_settingsPath);
        var settings = service.Load();
        Assert.Equal("light", settings.Theme);
        Assert.Equal(16, settings.FontSize);
        Assert.Equal(EditorMode.Reading, settings.Mode);
    }

    [Fact]
    public void SaveAndLoad_RoundTrip()
    {
        var service = new SettingsService(_settingsPath);
        var settings = new AppSettings
        {
            Theme = "dark",
            FontSize = 20,
            Mode = EditorMode.Split,
            RecentFiles = new List<string> { "a.md", "b.md" }
        };
        service.Save(settings);
        var loaded = service.Load();

        Assert.Equal("dark", loaded.Theme);
        Assert.Equal(20, loaded.FontSize);
        Assert.Equal(EditorMode.Split, loaded.Mode);
        Assert.Equal(new[] { "a.md", "b.md" }, loaded.RecentFiles);
    }

    [Fact]
    public void Load_CorruptedJson_ReturnsDefaults()
    {
        File.WriteAllText(_settingsPath, "{ this is not json");
        var service = new SettingsService(_settingsPath);
        var settings = service.Load();
        Assert.Equal("light", settings.Theme);
    }
}
