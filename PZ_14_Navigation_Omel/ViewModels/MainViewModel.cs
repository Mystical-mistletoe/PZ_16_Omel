using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using PZ_14_Navigation_Omel.Services.Interfaces;
using System.Collections.ObjectModel;
using System.ComponentModel;

namespace PZ_14_Navigation_Omel.ViewModels
{
    /// <summary>
    /// Главная ViewModel
    /// коллекция, поля формы и команды кнопок
    /// </summary>
    public partial class MainViewModel : ObservableObject
    {
        private readonly INavigationService _navigation;
        private readonly Func<HomeViewModel> _homeFactory;
        public ObservableObject? CurrentViewModel => _navigation.CurrentViewModel;

        public MainViewModel(INavigationService navigation, Func<HomeViewModel> homeFactory)
        {
            _navigation = navigation;
            _homeFactory = homeFactory;
            _navigation.PropertyChanged += OnNavigationChanged;
        }
        /// <summary>
        /// обновляет 
        /// </summary>

        private void OnNavigationChanged(object? sender, PropertyChangedEventArgs e)
        {
            if (e.PropertyName == nameof(INavigationService.CurrentViewModel) ||
                e.PropertyName == nameof(INavigationService.CanGoBack))
            {
                OnPropertyChanged(nameof(CurrentViewModel));
                GoBackCommand.NotifyCanExecuteChanged();
                GoHomeCommand.NotifyCanExecuteChanged();
            }
        }
        [RelayCommand]
        private void GoHome()
        {
            _navigation.NavigateToRoot(_homeFactory());
        }

        [RelayCommand(CanExecute = nameof(CanGoBack))]
        private void GoBack()
        {
            _navigation.GoBack();
        }
        private bool CanGoBack() => _navigation.CanGoBack;
    }
}
