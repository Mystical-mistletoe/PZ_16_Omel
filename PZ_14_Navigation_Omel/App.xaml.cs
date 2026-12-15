using PZ_14_Navigation_Omel.Services;
using PZ_14_Navigation_Omel.Services.Interfaces;
using PZ_14_Navigation_Omel.ViewModels;
using System.Windows;
using PZ_14_Navigation_Omel.Data;

namespace PZ_14_Navigation_Omel
{
    /// <summary>
    /// Interaction logic for App.xaml
    /// </summary>
    public partial class App : Application
    {
        protected override void OnStartup(StartupEventArgs e)
        {
            base.OnStartup(e);

            // создание сервисов один раз
            var context = new AppDbContext();

            IDataService data = new DataService(context);
            INavigationService navigation = new NavigationService();
            IDialogService dialogs = new WpfDialogService();

            //создание главного экрана
            var home = new HomeViewModel(
                data,
                navigation,
                dialogs,
                () => new ItemCreateViewModel(data, navigation),
                item => new ItemEditViewModel(item, data, navigation));

            //корень навигации 
            navigation.NavigateToRoot(home);
            
            var main = new MainViewModel(navigation, () => home);
            new MainWindow(main).Show();
        }
    }

}
