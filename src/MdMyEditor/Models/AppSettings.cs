namespace MdMyEditor.Models;

public sealed class AppSettings
{
    public string Theme { get; set; } = "light";
    public int FontSize { get; set; } = 16;
    public EditorMode Mode { get; set; } = EditorMode.Reading;
    public int RecentFileLimit { get; set; } = 10;
    public List<string> RecentFiles { get; set; } = new();
    public bool AutoSave { get; set; } = true;
    public int AutoSaveDelayMs { get; set; } = 2000;
}
