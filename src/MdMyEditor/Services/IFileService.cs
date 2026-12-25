using MdMyEditor.Models;

namespace MdMyEditor.Services;

public interface IFileService
{
    Task<MarkdownDocument> OpenAsync(string path);
    Task SaveAsync(MarkdownDocument doc, string? path = null);
    Task<string> ReadAllTextAsync(string path);
    Task WriteAllTextAsync(string path, string text);
    bool IsValidMarkdownPath(string path);
}
