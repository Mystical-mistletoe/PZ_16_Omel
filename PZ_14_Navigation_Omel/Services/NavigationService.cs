using CommunityToolkit.Mvvm.ComponentModel;
using PZ_14_Navigation_Omel.Services.Interfaces;

namespace PZ_14_Navigation_Omel.Services
{
    /// <summary>
    /// текущий экран и предыдущие экраны
    /// </summary>
    public partial class NavigationService : ObservableObject, INavigationService
    {
        private readonly Stack<ObservableObject> _backStack = new();
        [ObservableProperty]
        private ObservableObject? currentViewModel;
        public bool CanGoBack => _backStack.Count > 0;
        public void NavigateTo(ObservableObject viewModel)
        {
            if (CurrentViewModel != null)
                _backStack.Push(CurrentViewModel);

            CurrentViewModel = viewModel;
            OnPropertyChanged(nameof(CanGoBack));
        }
        /// <summary>
        /// на главную
        /// </summary>
        public void NavigateToRoot(ObservableObject viewModel)
        {
            _backStack.Clear();
            CurrentViewModel = viewModel;
            OnPropertyChanged(nameof(CanGoBack));
        }
        public bool GoBack()
        {
            if (!CanGoBack)
                return false;
            CurrentViewModel = _backStack.Pop();
            OnPropertyChanged(nameof(CanGoBack));
            return true;
        }
    }
}
