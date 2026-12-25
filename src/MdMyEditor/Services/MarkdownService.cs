using Markdig;
using Markdig.Renderers.Html;
using Markdig.Syntax;
using MdMyEditor.Models;

namespace MdMyEditor.Services;

public sealed class MarkdownService : IMarkdownService
{
    private readonly MarkdownPipeline _pipeline;

    public MarkdownService()
    {
        // UseAdvancedExtensions 已内含 UseAutoIdentifiers，不要重复调用
        _pipeline = new MarkdownPipelineBuilder()
            .UseAdvancedExtensions()
            .UseSmartyPants()
            .Build();
    }

    public RenderResult Render(string markdown)
    {
        if (string.IsNullOrEmpty(markdown))
            return new RenderResult(string.Empty, Array.Empty<HeadingItem>());

        var html = Markdown.ToHtml(markdown, _pipeline);
        var headings = ExtractHeadings(markdown);
        return new RenderResult(html, headings);
    }

    public IReadOnlyList<HeadingItem> ExtractHeadings(string markdown)
    {
        if (string.IsNullOrEmpty(markdown))
            return Array.Empty<HeadingItem>();

        var document = Markdown.Parse(markdown, _pipeline);
        var result = new List<HeadingItem>();

        foreach (var block in document.Descendants<HeadingBlock>())
        {
            var text = GetPlainText(block);
            var attributes = block.GetAttributes();
            var anchor = attributes.Id ?? string.Empty;
            result.Add(new HeadingItem(block.Level, text, anchor));
        }

        return result;
    }

    private static string GetPlainText(HeadingBlock block)
    {
        if (block.Inline is null) return string.Empty;
        var writer = new System.IO.StringWriter();
        var renderer = new Markdig.Renderers.HtmlRenderer(writer)
        {
            EnableHtmlForInline = false,
            EnableHtmlEscape = false
        };
        renderer.Render(block.Inline);
        return writer.ToString().Trim();
    }
}
