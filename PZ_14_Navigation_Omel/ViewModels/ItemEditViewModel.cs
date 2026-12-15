using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using PZ_14_Navigation_Omel.Models;
using PZ_14_Navigation_Omel.Services.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Media;

namespace PZ_14_Navigation_Omel.ViewModels
{
    /// <summary>
    /// редактирование выбранной записи
    /// </summary>
    public partial class ItemEditViewModel : ObservableObject
    {
        private readonly MediaItem _item;
        private readonly IDataService _data;
        private readonly INavigationService _navigation;

        [ObservableProperty]
        private string title = "";
        [ObservableProperty]
        private string genre = "";
        [ObservableProperty]
        private string platform = "";
        [ObservableProperty]
        private double rating;
        [ObservableProperty]
        private bool isCompleted;

        public ItemEditViewModel(MediaItem item, IDataService data, INavigationService navigation)
        {
            _item = item;
            _data = data;
            _navigation = navigation;

            Title = item.Title;
            Genre = item.Genre;
            Platform = item.Platform;
            Rating = item.Rating;
            IsCompleted = item.IsCompleted;
        }

        [RelayCommand(CanExecute = nameof(CanSave))]
        private void Save()
        {
            _item.Title = Title.Trim();
            _item.Genre = Genre.Trim();
            _item.Platform = Platform.Trim();
            _item.Rating = Math.Clamp((int)Math.Round(Rating), 1, 10);
            _item.IsCompleted = IsCompleted;
            _data.Update(_item); //сохранение изменения через бд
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
