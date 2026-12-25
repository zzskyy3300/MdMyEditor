namespace MdMyEditor.Models;

public sealed class MarkdownDocument
{
    public string? FilePath { get; set; }
    public string Text { get; set; } = string.Empty;
    public bool IsDirty { get; set; }
    public DateTime LastSavedAt { get; set; }

    public string DisplayName => FilePath is null ? "未命名" : Path.GetFileName(FilePath);

    public int WordCount
    {
        get
        {
            if (string.IsNullOrWhiteSpace(Text)) return 0;
            return Text.Split(new[] { ' ', '\t', '\r', '\n' }, StringSplitOptions.RemoveEmptyEntries).Length;
        }
    }
}
