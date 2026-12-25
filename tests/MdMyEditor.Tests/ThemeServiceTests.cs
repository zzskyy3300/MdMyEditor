using MdMyEditor.Services;
using Xunit;

namespace MdMyEditor.Tests;

public class ThemeServiceTests
{
    private readonly ThemeService _service = new();

    [Fact]
    public void GetAllCss_包含两套主题的变量定义()
    {
        var css = _service.GetAllCss();

        Assert.Contains("body[data-theme=\"light\"]", css);
        Assert.Contains("body[data-theme=\"dark\"]", css);
        Assert.Contains("--bg: #ffffff", css);
        Assert.Contains("--bg: #0d1117", css);
    }

    [Fact]
    public void 两份CSS都不再使用根变量选择器()
    {
        var css = _service.GetAllCss();

        Assert.DoesNotContain(":root", css);
    }

    [Fact]
    public void GetCss_按主题名返回对应背景色()
    {
        Assert.Contains("--bg: #ffffff", _service.GetCss("light"));
        Assert.Contains("--bg: #0d1117", _service.GetCss("dark"));
    }

    [Fact]
    public void GetCss_未知主题名回退到浅色()
    {
        Assert.Contains("--bg: #ffffff", _service.GetCss("unknown"));
    }
}
