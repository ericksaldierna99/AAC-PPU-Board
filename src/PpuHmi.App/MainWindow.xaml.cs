using System.Windows;
using PpuHmi.Presentation.Shell;

namespace PpuHmi.App;

public partial class MainWindow : Window
{
    public MainWindow(MainViewModel viewModel)
    {
        InitializeComponent();
        DataContext = viewModel;
    }
}
