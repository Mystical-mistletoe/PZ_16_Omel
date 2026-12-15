using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using PZ_14_Navigation_Omel.Models;
using PZ_14_Navigation_Omel.Services.Interfaces;
using System.Collections.ObjectModel;
using System.Collections.Specialized;
using System.ComponentModel;


namespace PZ_14_Navigation_Omel.ViewModels
{
    /// <summary>
    /// главный жкран. Список, статистика, переход
    /// к удалению и редактированию, добавлению
    /// </summary>
    public partial class HomeViewModel : ObservableObject
    {
        private readonly IDataService _data;
        private readonly INavigationService _navigation;
        private readonly IDialogService _dialogs;
        private readonly Func<ItemCreateViewModel> _createFactory;
        private readonly Func<MediaItem, ItemEditViewModel> _editFactory;

        public ObservableCollection<MediaItem> Items => _data.Items;
        [ObservableProperty]
        private MediaItem? selectedItem;
        public double AverageRating =>
            Items.Count == 0 ? 0 : Math.Round(Items.Average(x => x.Rating), 1);

        public int UnFinishCount =>
            Items.Count(x => !x.IsCompleted);

        public HomeViewModel(
            IDataService data,
            INavigationService navigation,
            IDialogService dialogs,
            Func<ItemCreateViewModel> createFactory,
            Func<MediaItem, ItemEditViewModel> editFactory)
        {
            _data = data;
            _navigation = navigation;
            _dialogs = dialogs;
            _createFactory = createFactory;
            _editFactory = editFactory;
            _data.Items.CollectionChanged += OnItemsChanged;
            foreach (var item in _data.Items)
                item.PropertyChanged += OnItemChanged;
        }

        [RelayCommand]
        private void AddNew()
        {
            _navigation.NavigateTo(_createFactory());
        }

        [RelayCommand(CanExecute = nameof(CanEditOrDelete))]
        private void EditSelected()
        {
            if (SelectedItem == null)
                return;

            _navigation.NavigateTo(_editFactory(SelectedItem));
        }

        [RelayCommand(CanExecute = nameof(CanEditOrDelete))]
        private void DeleteSelected()
        {
            if (SelectedItem == null)
                return;

            bool confirmed = _dialogs.ShowConfirmation(
                "Удаление",
                $"Удалить \"{SelectedItem.Title}\"?");

            if (!confirmed)
                return;

            _data.Remove(SelectedItem);
            SelectedItem = null;
        }
        private bool CanEditOrDelete() => SelectedItem != null;

        partial void OnSelectedItemChanged(MediaItem? value)
        {
            EditSelectedCommand.NotifyCanExecuteChanged();
            DeleteSelectedCommand.NotifyCanExecuteChanged();
        }
        private void OnItemsChanged(object? sender, NotifyCollectionChangedEventArgs e)
        {
            if (e.OldItems != null)
            {
                foreach (MediaItem item in e.OldItems)
                    item.PropertyChanged -= OnItemChanged;
            }

            if (e.NewItems != null)
            {
                foreach (MediaItem item in e.NewItems)
                    item.PropertyChanged += OnItemChanged;
            }

            RefreshStats();
        }
        private void OnItemChanged(object? sender, PropertyChangedEventArgs e)
        {
            if (e.PropertyName == nameof(MediaItem.Rating) ||
                e.PropertyName == nameof(MediaItem.IsCompleted))
            {
                RefreshStats();
            }
        }
        private void RefreshStats()
        {
            OnPropertyChanged(nameof(AverageRating));
            OnPropertyChanged(nameof(UnFinishCount));
        }
    }
}
