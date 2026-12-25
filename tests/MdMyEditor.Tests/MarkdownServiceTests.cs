using MdMyEditor.Services;
using Xunit;

namespace MdMyEditor.Tests;

public sealed class MarkdownServiceTests
{
    private readonly MarkdownService _service = new();

    [Fact]
    public void Render_EmptyText_ReturnsEmpty()
    {
        var result = _service.Render(string.Empty);
        Assert.Empty(result.Html);
        Assert.Empty(result.Headings);
    }

    [Fact]
    public void ExtractHeadings_LevelsAndText()
    {
        var md = "# 一级标题\n\n## 二级标题\n\n### 三级标题\n";
        var headings = _service.ExtractHeadings(md);
        Assert.Equal(3, headings.Count);
        Assert.Equal(1, headings[0].Level);
        Assert.Equal("一级标题", headings[0].Text);
        Assert.Equal(2, headings[1].Level);
        Assert.Equal("二级标题", headings[1].Text);
        Assert.Equal(3, headings[2].Level);
    }

    [Fact]
    public void ExtractHeadings_AnchorGenerated()
    {
        var md = "# Hello World\n\n## 中文标题\n";
        var headings = _service.ExtractHeadings(md);
        Assert.False(string.IsNullOrEmpty(headings[0].Anchor));
        Assert.False(string.IsNullOrEmpty(headings[1].Anchor));
    }

    [Fact]
    public void ExtractHeadings_DuplicateTitles_GetUniqueAnchors()
    {
        var md = "# Same\n\n# Same\n";
        var headings = _service.ExtractHeadings(md);
        Assert.Equal(2, headings.Count);
        Assert.NotEqual(headings[0].Anchor, headings[1].Anchor);
    }

    [Fact]
    public void Render_Table_ProducesTableTag()
    {
        var md = "| A | B |\n| --- | --- |\n| 1 | 2 |\n";
        var html = _service.Render(md).Html;
        Assert.Contains("<table>", html);
        Assert.Contains("<th>", html);
    }

    [Fact]
    public void Render_CodeBlock_ProducesPreTag()
    {
        var md = "```csharp\nvar x = 1;\n```\n";
        var html = _service.Render(md).Html;
        Assert.Contains("<pre>", html);
        Assert.Contains("<code", html);
    }

    [Fact]
    public void Render_TaskList_ProducesCheckbox()
    {
        var md = "- [x] 完成\n- [ ] 未完成\n";
        var html = _service.Render(md).Html;
        Assert.Contains("checkbox", html);
    }

    [Fact]
    public void Render_Blockquote_ProducesBlockquoteTag()
    {
        var html = _service.Render("> 引用内容\n").Html;
        Assert.Contains("<blockquote>", html);
    }

    [Fact]
    public void Render_Link_ProducesAnchor()
    {
        var html = _service.Render("[链接](https://example.com)\n").Html;
        Assert.Contains("<a href=", html);
    }
}
