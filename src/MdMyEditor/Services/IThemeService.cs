namespace MdMyEditor.Services;

public interface IThemeService
{
    string GetCss(string themeName);
    string GetAllCss();
    IReadOnlyList<string> AvailableThemes { get; }
}
