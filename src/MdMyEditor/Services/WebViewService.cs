using System.Reflection;
using System.Text.Json;
using Microsoft.Web.WebView2.Core;
using Microsoft.Web.WebView2.Wpf;
using MdMyEditor.Models;

namespace MdMyEditor.Services;

public sealed class WebViewService : IWebViewService
{
    private WebView2? _webView;
    private readonly IThemeService _themeService;

    public string? BrowserVersion { get; private set; }
    public bool UsedBundledRuntime { get; private set; }

    public WebViewService(IThemeService themeService)
    {
        _themeService = themeService;
    }

    public async Task InitializeAsync(WebView2 webView, string? bundledRuntimePath)
    {
        _webView = webView;

        var userData = Path.Combine(
            Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),
            "MdMyEditor", "WebView2Data");
        Directory.CreateDirectory(userData);

        CoreWebView2Environment env;
        var exePath = bundledRuntimePath is null
            ? null
            : Path.Combine(bundledRuntimePath, "msedgewebview2.exe");

        if (exePath is not null && File.Exists(exePath))
        {
            // 固定版本：browserExecutableFolder 必须指向含 msedgewebview2.exe 的目录
            env = await CoreWebView2Environment.CreateAsync(
                browserExecutableFolder: bundledRuntimePath,
                userDataFolder: userData);
            UsedBundledRuntime = true;
        }
        else
        {
            // 系统 Evergreen 运行时
            env = await CoreWebView2Environment.CreateAsync(
                browserExecutableFolder: null,
                userDataFolder: userData);
            UsedBundledRuntime = false;
        }

        // 必须先于 Source / NavigateToString
        await webView.EnsureCoreWebView2Async(env);
        // 正确 API：GetAvailableBrowserVersionString 在 CoreWebView2Environment 上，
        // CoreWebView2 实例没有 BrowserVersion 属性（已核验 1.0.4402.50）
        BrowserVersion = CoreWebView2Environment.GetAvailableBrowserVersionString(bundledRuntimePath);
    }

    public async Task SetHtmlAsync(string html, string themeName, int fontSize)
    {
        if (_webView?.CoreWebView2 is null) return;

        // 注入全部主题：变量定义挂在 body[data-theme] 上，
        // 切换 data-theme 时才能同步切换配色。
        var css = _themeService.GetAllCss();
        var template = LoadTemplate();
        var body = string.IsNullOrEmpty(html)
            ? "<p class=\"empty-hint\">开始输入，或打开一个 Markdown 文件。</p>"
            : html;

        var page = template
            .Replace("{CSS}", css + $"\nhtml {{ font-size: {fontSize}px; }}")
            .Replace("{THEME}", EscapeJs(themeName))
            .Replace("{BODY}", body);

        _webView.NavigateToString(page);
        await Task.CompletedTask;
    }

    public async Task SetThemeAsync(string themeName)
    {
        if (_webView?.CoreWebView2 is null) return;
        var script = $"document.body.dataset.theme = {JsonSerializer.Serialize(themeName)};";
        await _webView.ExecuteScriptAsync(script);
    }

    public async Task ScrollToAnchorAsync(string anchor)
    {
        if (_webView?.CoreWebView2 is null || string.IsNullOrEmpty(anchor)) return;
        var script = $"document.getElementById({JsonSerializer.Serialize(anchor)})?.scrollIntoView({{behavior:'smooth'}});";
        await _webView.ExecuteScriptAsync(script);
    }

    private static string LoadTemplate()
    {
        var resourceName = "MdMyEditor.Assets.template.html";
        var assembly = Assembly.GetExecutingAssembly();
        using var stream = assembly.GetManifestResourceStream(resourceName)
            ?? throw new InvalidOperationException($"找不到模板资源：{resourceName}");
        using var reader = new StreamReader(stream);
        return reader.ReadToEnd();
    }

    private static string EscapeJs(string value) => JsonSerializer.Serialize(value).Trim('"');
}
