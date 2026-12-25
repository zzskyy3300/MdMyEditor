using MdMyEditor.Models;

namespace MdMyEditor.Services;

public sealed record RenderResult(string Html, IReadOnlyList<HeadingItem> Headings);

public interface IMarkdownService
{
    RenderResult Render(string markdown);
    IReadOnlyList<HeadingItem> ExtractHeadings(string markdown);
}
