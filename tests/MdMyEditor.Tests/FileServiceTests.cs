using System.Text;
using MdMyEditor.Services;
using Xunit;

namespace MdMyEditor.Tests;

public sealed class FileServiceTests : IDisposable
{
    private readonly string _tempDir;
    private readonly FileService _service = new();

    public FileServiceTests()
    {
        _tempDir = Path.Combine(Path.GetTempPath(), "mdmyeditor-tests-" + Guid.NewGuid().ToString("N"));
        Directory.CreateDirectory(_tempDir);
    }

    public void Dispose()
    {
        if (Directory.Exists(_tempDir)) Directory.Delete(_tempDir, true);
    }

    [Fact]
    public async Task Utf8NoBom_RoundTrip()
    {
        var path = Path.Combine(_tempDir, "utf8.md");
        var text = "# 标题\n\n中文内容 with English.\n";
        await _service.WriteAllTextAsync(path, text);
        var read = await _service.ReadAllTextAsync(path);
        Assert.Equal(text, read);
    }

    [Fact]
    public async Task Utf8WithBom_ReadCorrectly()
    {
        var path = Path.Combine(_tempDir, "bom.md");
        var text = "# BOM 文件\n中文";
        var bom = new byte[] { 0xEF, 0xBB, 0xBF };
        var content = new UTF8Encoding(false).GetBytes(text);
        await File.WriteAllBytesAsync(path, bom.Concat(content).ToArray());

        var read = await _service.ReadAllTextAsync(path);
        Assert.Equal(text, read);
    }

    [Fact]
    public async Task Gb18030_ReadCorrectly()
    {
        var path = Path.Combine(_tempDir, "gbk.md");
        Encoding.RegisterProvider(CodePagesEncodingProvider.Instance);
        var gbk = Encoding.GetEncoding("GB18030");
        var text = "# 中文标题\n这是 GB18030 编码的内容。";
        await File.WriteAllBytesAsync(path, gbk.GetBytes(text));

        var read = await _service.ReadAllTextAsync(path);
        Assert.Equal(text, read);
    }

    [Fact]
    public async Task Save_WritesUtf8NoBom()
    {
        var path = Path.Combine(_tempDir, "save.md");
        await _service.WriteAllTextAsync(path, "中文测试");
        var bytes = await File.ReadAllBytesAsync(path);
        Assert.False(bytes.Length >= 3 && bytes[0] == 0xEF && bytes[1] == 0xBB && bytes[2] == 0xBF);
        Assert.Equal("中文测试", new UTF8Encoding(false).GetString(bytes));
    }

    [Fact]
    public async Task Save_OverwritesExistingFile()
    {
        var path = Path.Combine(_tempDir, "overwrite.md");
        await File.WriteAllTextAsync(path, "old");
        await _service.WriteAllTextAsync(path, "new");
        Assert.Equal("new", await File.ReadAllTextAsync(path));
    }

    [Theory]
    [InlineData("a.md", true)]
    [InlineData("a.MD", true)]
    [InlineData("a.markdown", true)]
    [InlineData("a.txt", true)]
    [InlineData("a.pdf", false)]
    [InlineData("", false)]
    public void IsValidMarkdownPath_VariousExtensions(string path, bool expected)
    {
        Assert.Equal(expected, _service.IsValidMarkdownPath(path));
    }
}
