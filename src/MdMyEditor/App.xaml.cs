using System.Windows;
using MdMyEditor.Services;
using MdMyEditor.ViewModels;

namespace MdMyEditor;

public partial class App : Application
{
    protected override void OnStartup(StartupEventArgs e)
    {
        base.OnStartup(e);

        var fileService = new FileService();
        var markdownService = new MarkdownService();
        var themeService = new ThemeService();
        var settingsService = new SettingsService();
        var webViewService = new WebViewService(themeService);

        var vm = new MainViewModel(fileService, markdownService, themeService, settingsService);
        var initialFile = e.Args.FirstOrDefault(a => !a.StartsWith('-') && File.Exists(a));
        var window = new MainWindow(vm, webViewService, initialFile);
        MainWindow = window;
        window.Show();
    }
}
