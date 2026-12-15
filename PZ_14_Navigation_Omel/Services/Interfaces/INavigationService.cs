using CommunityToolkit.Mvvm.ComponentModel;
using System.ComponentModel;


namespace PZ_14_Navigation_Omel.Services.Interfaces
{
    /// <summary>
    /// интерфейс сервиса навигации междуэкранами
    /// </summary>
    public interface INavigationService : INotifyPropertyChanged
    {
        ObservableObject? CurrentViewModel { get; }
        bool CanGoBack { get; }
        void NavigateTo(ObservableObject viewModel);
        void NavigateToRoot(ObservableObject viewModel);
        bool GoBack();
    }
}
