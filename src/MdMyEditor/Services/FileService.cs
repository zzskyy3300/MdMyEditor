using System.Text;
using MdMyEditor.Models;

namespace MdMyEditor.Services;

public sealed class FileService : IFileService
{
    private static readonly UTF8Encoding StrictUtf8 = new(false, true);
    private static readonly UTF8Encoding Utf8NoBom = new(false);
    private static readonly Encoding Gb18030;

    static FileService()
    {
        // 注册必须在 GetEncoding 之前：静态字段初始化器先于静态构造函数体执行，
        // 因此 GB18030 的赋值放在此构造函数体内，而非字段初始化器。
        Encoding.RegisterProvider(CodePagesEncodingProvider.Instance);
        Gb18030 = Encoding.GetEncoding("GB18030");
    }

    public async Task<MarkdownDocument> OpenAsync(string path)
    {
        var text = await ReadAllTextAsync(path);
        return new MarkdownDocument
        {
            FilePath = path,
            Text = text,
            IsDirty = false,
            LastSavedAt = File.GetLastWriteTime(path)
        };
    }

    public async Task SaveAsync(MarkdownDocument doc, string? path = null)
    {
        var target = path ?? doc.FilePath;
        if (string.IsNullOrWhiteSpace(target))
            throw new ArgumentException("保存路径不能为空", nameof(path));

        await WriteAllTextAsync(target, doc.Text);
        doc.FilePath = target;
        doc.IsDirty = false;
        doc.LastSavedAt = DateTime.Now;
    }

    public async Task<string> ReadAllTextAsync(string path)
    {
        var bytes = await File.ReadAllBytesAsync(path);

        // UTF-8 with BOM
        if (bytes.Length >= 3 && bytes[0] == 0xEF && bytes[1] == 0xBB && bytes[2] == 0xBF)
            return StrictUtf8.GetString(bytes, 3, bytes.Length - 3);

        // Strict UTF-8 first
        try
        {
            return StrictUtf8.GetString(bytes);
        }
        catch (DecoderFallbackException)
        {
            // Fall back to GB18030 for legacy Chinese files (superset of GBK/GB2312)
            return Gb18030.GetString(bytes);
        }
    }

    public async Task WriteAllTextAsync(string path, string text)
    {
        var dir = Path.GetDirectoryName(path);
        if (!string.IsNullOrEmpty(dir))
            Directory.CreateDirectory(dir);

        var tmp = path + ".tmp-" + Guid.NewGuid().ToString("N");
        try
        {
            await File.WriteAllTextAsync(tmp, text, Utf8NoBom);
            File.Move(tmp, path, true);
        }
        finally
        {
            if (File.Exists(tmp)) File.Delete(tmp);
        }
    }

    public bool IsValidMarkdownPath(string path)
    {
        if (string.IsNullOrWhiteSpace(path)) return false;
        var ext = Path.GetExtension(path);
        return ext.Equals(".md", StringComparison.OrdinalIgnoreCase)
            || ext.Equals(".markdown", StringComparison.OrdinalIgnoreCase)
            || ext.Equals(".txt", StringComparison.OrdinalIgnoreCase);
    }
}
