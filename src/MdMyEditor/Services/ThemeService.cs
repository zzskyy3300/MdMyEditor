using System.Reflection;

namespace MdMyEditor.Services;

public sealed class ThemeService : IThemeService
{
    private static readonly string[] Themes = { "light", "dark" };

    public IReadOnlyList<string> AvailableThemes => Themes;

    public string GetCss(string themeName)
    {
        var name = Themes.Contains(themeName) ? themeName : "light";
        var resourceName = $"MdMyEditor.Resources.Themes.{name}.css";
        var assembly = Assembly.GetExecutingAssembly();

        using var stream = assembly.GetManifestResourceStream(resourceName)
            ?? throw new InvalidOperationException($"找不到主题资源：{resourceName}");
        using var reader = new StreamReader(stream);
        return reader.ReadToEnd();
    }

    /// <summary>
    /// 拼接全部主题样式。变量定义已挂在 body[data-theme] 上，
    /// 必须一次性注入，切换 data-theme 时变量才会跟着切换。
    /// 组件样式（.markdown-body 等）两份完全相同，重复声明无副作用。
    /// </summary>
    public string GetAllCss() => string.Join("\n", Themes.Select(GetCss));
}
