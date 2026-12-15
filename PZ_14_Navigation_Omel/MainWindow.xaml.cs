using PZ_14_Navigation_Omel.ViewModels;
using System.Windows;


namespace PZ_14_Navigation_Omel
{
    /// <summary>
    /// меню и контейнер
    /// </summary>
    public partial class MainWindow : Window
    {
        public MainWindow(MainViewModel vm)
        {
            InitializeComponent();
            DataContext = vm;
        }
    }
}