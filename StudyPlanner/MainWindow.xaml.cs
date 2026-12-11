using System.Windows;
using StudyPlanner.ViewModels;

namespace StudyPlanner;

public partial class MainWindow : Window
{
    public MainWindow()
    {
        InitializeComponent();
        DataContext = new MainViewModel();
    }
}
