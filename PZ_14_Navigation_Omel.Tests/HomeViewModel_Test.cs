using Moq;
using PZ_14_Navigation_Omel.Models;
using PZ_14_Navigation_Omel.Services.Interfaces;
using PZ_14_Navigation_Omel.ViewModels;
using System.Collections.ObjectModel;

namespace PZ_14_Navigation_Omel.Tests
{
    public class HomeViewModel_Test
    {
        [Fact]
        public void AverageRating_WhenItemsIsEmpty_ReturnsZero()
        {
            // arrange
            var items = new ObservableCollection<MediaItem>();
            var mockData = new Mock<IDataService>();
            mockData.SetupGet(d => d.Items).Returns(items);

            var mockNavigation = Mock.Of<INavigationService>();

            var vm = new HomeViewModel(
                mockData.Object,
                mockNavigation,
                Mock.Of<IDialogService>(),
                () => new ItemCreateViewModel(mockData.Object, mockNavigation),
                item => new ItemEditViewModel(item, mockData.Object, mockNavigation));

            // assert
            Assert.Equal(0.0, vm.AverageRating);
        }
        [Fact]
        public void AverageRating_WhenThreeItems_ReturnsAverage()
        {
            // arrange
            var items = new ObservableCollection<MediaItem>
            {
                new MediaItem { Title = "A", Rating = 7 },
                new MediaItem { Title = "B", Rating = 8 },
                new MediaItem { Title = "C", Rating = 10 }
            };

            var mockData = new Mock<IDataService>();
            mockData.SetupGet(d => d.Items).Returns(items);

            var mockNavigation = Mock.Of<INavigationService>();

            var vm = new HomeViewModel(
                mockData.Object,
                mockNavigation,
                Mock.Of<IDialogService>(),
                () => new ItemCreateViewModel(mockData.Object, mockNavigation),
                item => new ItemEditViewModel(item, mockData.Object, mockNavigation));

            // assert
            Assert.Equal(8.3, vm.AverageRating);
        }
        [Fact]
        public void UnFinishCount_WhenSomeItemsNotCompleted()
        {
            // arrange
            var items = new ObservableCollection<MediaItem>
            {
                new MediaItem { Title = "A", IsCompleted = true },
                new MediaItem { Title = "B", IsCompleted = false },
                new MediaItem { Title = "C", IsCompleted = false }
            };

            var mockData = new Mock<IDataService>();
            mockData.SetupGet(d => d.Items).Returns(items);

            var mockNavigation = Mock.Of<INavigationService>();

            var vm = new HomeViewModel(
                mockData.Object,
                mockNavigation,
                Mock.Of<IDialogService>(),
                () => new ItemCreateViewModel(mockData.Object, mockNavigation),
                item => new ItemEditViewModel(item, mockData.Object, mockNavigation));

            // assert
            Assert.Equal(2, vm.UnFinishCount);
        }
        //отказ в изменении не должен удалять запись
        [Fact]
        public void DeleteSelected_WhenDialogReturnsFalse_DoesNotRemove()
        {
            // arrange
            var items = new ObservableCollection<MediaItem>();
            var mockData = new Mock<IDataService>();
            mockData.SetupGet(d => d.Items).Returns(items);

            var mockDialogs = new Mock<IDialogService>();
            mockDialogs.Setup(d => d.ShowConfirmation(It.IsAny<string>(), It.IsAny<string>()))
                .Returns(false);

            var mockNavigation = Mock.Of<INavigationService>();

            var vm = new HomeViewModel(
                mockData.Object,
                mockNavigation,
                mockDialogs.Object,
                () => new ItemCreateViewModel(mockData.Object, mockNavigation),
                item => new ItemEditViewModel(item, mockData.Object, mockNavigation));

            var mediaItem = new MediaItem { Title = "Дюна" };
            items.Add(mediaItem);
            vm.SelectedItem = mediaItem;

            // act
            vm.DeleteSelectedCommand.Execute(null);

            // assert
            mockData.Verify(d => d.Remove(It.IsAny<MediaItem>()), Times.Never);
            Assert.Contains(mediaItem, vm.Items);
        }
        // Удаление подтверждено: запись удаляется, выбор сбрасывается
        [Fact]
        public void DeleteSelected_WhenDialogReturnsTrue()
        {
            // arrange
            var items = new ObservableCollection<MediaItem>();
            var mockData = new Mock<IDataService>();
            mockData.SetupGet(d => d.Items).Returns(items);

            var mockDialogs = new Mock<IDialogService>();
            mockDialogs.Setup(d => d.ShowConfirmation(It.IsAny<string>(), It.IsAny<string>()))
                .Returns(true);

            mockData.Setup(d => d.Remove(It.IsAny<MediaItem>()))
                .Callback<MediaItem>(item => items.Remove(item));

            var mockNavigation = Mock.Of<INavigationService>();

            var vm = new HomeViewModel(
                mockData.Object,
                mockNavigation,
                mockDialogs.Object,
                () => new ItemCreateViewModel(mockData.Object, mockNavigation),
                item => new ItemEditViewModel(item, mockData.Object, mockNavigation));

            var mediaItem = new MediaItem { Title = "Дюна" };
            items.Add(mediaItem);
            vm.SelectedItem = mediaItem;

            // act
            vm.DeleteSelectedCommand.Execute(null);

            // assert
            mockData.Verify(d => d.Remove(mediaItem), Times.Once);
            Assert.DoesNotContain(mediaItem, vm.Items);
            Assert.Null(vm.SelectedItem);
        }

        [Fact]
        public void EditSelectedCommand_WhenNothingSelected()
        {
            // arrange
            var items = new ObservableCollection<MediaItem>();
            var mockData = new Mock<IDataService>();
            mockData.SetupGet(d => d.Items).Returns(items);

            var mockNavigation = Mock.Of<INavigationService>();

            var vm = new HomeViewModel(
                mockData.Object,
                mockNavigation,
                Mock.Of<IDialogService>(),
                () => new ItemCreateViewModel(mockData.Object, mockNavigation),
                item => new ItemEditViewModel(item, mockData.Object, mockNavigation));

            // assert
            Assert.False(vm.EditSelectedCommand.CanExecute(null));
            Assert.False(vm.DeleteSelectedCommand.CanExecute(null));

            vm.SelectedItem = new MediaItem { Title = "Дюна" };

            Assert.True(vm.EditSelectedCommand.CanExecute(null));
            Assert.True(vm.DeleteSelectedCommand.CanExecute(null));
        }
        //пересчет статистики при изменении оценки элемента
        [Fact]
        public void AverageRating_WhenRatingChanged_RaisesPropertyChanged()
        {
            // arrange
            var items = new ObservableCollection<MediaItem>();
            var mockData = new Mock<IDataService>();
            mockData.SetupGet(d => d.Items).Returns(items);

            var mockNavigation = Mock.Of<INavigationService>();

            var vm = new HomeViewModel(
                mockData.Object,
                mockNavigation,
                Mock.Of<IDialogService>(),
                () => new ItemCreateViewModel(mockData.Object, mockNavigation),
                item => new ItemEditViewModel(item, mockData.Object, mockNavigation));

            var mediaItem = new MediaItem { Title = "Дюна", Rating = 5 };
            items.Add(mediaItem);

            // act + assert
            Assert.PropertyChanged(
                vm,
                nameof(HomeViewModel.AverageRating),
                () => mediaItem.Rating = 10);
        }
    }
}
