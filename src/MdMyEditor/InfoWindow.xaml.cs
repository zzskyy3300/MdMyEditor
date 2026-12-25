using System.Windows;

namespace MdMyEditor;

public partial class InfoWindow : Window
{
    public InfoWindow(string title, string content)
    {
        InitializeComponent();
        Title = title;
        ContentBox.Text = content;
    }

    private void OnClose(object sender, RoutedEventArgs e) => Close();
}
