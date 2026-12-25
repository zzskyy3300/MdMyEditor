using Microsoft.Web.WebView2.Wpf;

namespace MdMyEditor.Services;

public interface IWebViewService
{
    // bundledRuntimePath 为内置固定版本目录；null 表示用系统 Evergreen
    Task InitializeAsync(WebView2 webView, string? bundledRuntimePath);
    Task SetHtmlAsync(string html, string themeName, int fontSize);
    Task ScrollToAnchorAsync(string anchor);
    Task SetThemeAsync(string themeName);
    string? BrowserVersion { get; }
    bool UsedBundledRuntime { get; }
}
