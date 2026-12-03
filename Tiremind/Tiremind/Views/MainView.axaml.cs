
using Avalonia;
using Avalonia.Controls;
using Avalonia.Interactivity;

namespace Tiremind.Views;

public partial class MainView : UserControl
{
    public MainView()
    {
        InitializeComponent();
    }

    private void TiremindHomeButton_Click(object? sender, RoutedEventArgs e)
    {
        if (VisualRoot is Window window)
        {
            window.Content = new MainView();
        }
    }

    private void OpenCalendarPage_Click(object? sender, RoutedEventArgs e)
    {
        if (VisualRoot is Window window)
        {
            window.Content = new CalendarPage();
        }
    }
}