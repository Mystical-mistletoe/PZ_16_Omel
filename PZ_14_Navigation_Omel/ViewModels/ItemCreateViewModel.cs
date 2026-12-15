using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using PZ_14_Navigation_Omel.Models;
using PZ_14_Navigation_Omel.Services.Interfaces;

namespace PZ_14_Navigation_Omel.ViewModels
{
    /// <summary>
    /// создание говой записи
    /// команды сохранения и озврата
    /// </summary>
    public partial class ItemCreateViewModel : ObservableObject
    {
        private readonly IDataService _data;
        private readonly INavigationService _navigation;
        [ObservableProperty]
        private string title = "";
        [ObservableProperty]
        private string genre = "";
        [ObservableProperty]
        private string platform = "PC";
        [ObservableProperty]
        private double rating = 5;
        [ObservableProperty]
        private bool isCompleted;
        public ItemCreateViewModel(IDataService data, INavigationService navigation)
        {
            _data = data;
            _navigation = navigation;
        }

        [RelayCommand(CanExecute = nameof(CanSave))]
        private void Save()
        {
            var item = new MediaItem
            {
                Title = Title.Trim(),
                Genre = Genre.Trim(),
                Platform = Platform.Trim(),
                Rating = Math.Clamp((int)Math.Round(Rating), 1, 10),
                IsCompleted = IsCompleted
            };

            _data.Add(item);
            _navigation.GoBack();
        }
        private bool CanSave() => !string.IsNullOrWhiteSpace(Title);
        [RelayCommand]
        private void Back()
        {
            _navigation.GoBack();
        }
        partial void OnTitleChanged(string value)
        {
            SaveCommand.NotifyCanExecuteChanged();
        }
    }
}
