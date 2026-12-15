using Moq;
using PZ_14_Navigation_Omel.Models;
using PZ_14_Navigation_Omel.Services.Interfaces;
using PZ_14_Navigation_Omel.ViewModels;


namespace PZ_14_Navigation_Omel.Tests
{
    /// <summary>
    /// окно редактирования, тесты
    /// </summary>
    public class ItemEditViewModel_Test
    {
        [Fact]
        public void Constructor_WhenItemPassed_CopiesFields()
        {
            var item = new MediaItem
            {
                Title = "Дюна",
                Genre = "Фантастика",
                Platform = "Кино",
                Rating = 7,
                IsCompleted = true
            };
            var vm = new ItemEditViewModel(
                item, Mock.Of<IDataService>(), Mock.Of<INavigationService>());
            Assert.Equal("Дюна", vm.Title);
            Assert.Equal("Фантастика", vm.Genre);
            Assert.Equal("Кино", vm.Platform);
            Assert.Equal(7, vm.Rating);
            Assert.True(vm.IsCompleted);
        }

        [Fact]
        public void Save_WhenDataChanged_UpdatesItem()
        {
            var item = new MediaItem { Title = "Старый вариант", Rating = 10 };
            var mockData = new Mock<IDataService>();
            var mockNavigation = new Mock<INavigationService>();
            var vm = new ItemEditViewModel(item, mockData.Object, mockNavigation.Object)
            {
                Title = " Новый вариант ",
                Rating = 11
            };

            vm.SaveCommand.Execute(null);

            Assert.Equal("Новый вариант", item.Title);
            Assert.Equal(10, item.Rating);
            mockData.Verify(d => d.Update(item), Times.Once);
            mockNavigation.Verify(n => n.GoBack(), Times.Once);
        }

        [Theory]
        [InlineData(0, 1)]
        [InlineData(5.6, 6)]
        [InlineData(11, 10)]
        public void Save_WhenRatingOutOfRange(double input, int expected)
        {
            var item = new MediaItem { Title = "Дюна", Rating = 8 };
            var vm = new ItemEditViewModel(
                item, Mock.Of<IDataService>(), Mock.Of<INavigationService>());

            vm.Rating = input;
            vm.SaveCommand.Execute(null);

            Assert.Equal(expected, item.Rating);
        }



        [Fact]
        public void Back_WhenPressed_DoesNotSave()
        {
            var item = new MediaItem { Title = "Дюна" };
            var mockData = new Mock<IDataService>();
            var mockNavigation = new Mock<INavigationService>();

            var vm = new ItemEditViewModel(item, mockData.Object, mockNavigation.Object);

            vm.BackCommand.Execute(null);

            mockNavigation.Verify(n => n.GoBack(), Times.Once);
            mockData.Verify(d => d.Update(It.IsAny<MediaItem>()), Times.Never);
        }
        //изменился в приложении, а в бд остался старый вариант
        [Fact]
        public void Save_WhenServiceThrows()
        {
            var item = new MediaItem { Title = "Старый вариант", Rating = 5 };
            var mockData = new Mock<IDataService>();
            var mockNavigation = new Mock<INavigationService>();

            mockData.Setup(d => d.Update(It.IsAny<MediaItem>()))
                    .Throws(new InvalidOperationException("База недоступна"));

            var vm = new ItemEditViewModel(item, mockData.Object, mockNavigation.Object)
            {
                Title = "Новый"
            };

            Assert.Throws<InvalidOperationException>(
                () => vm.SaveCommand.Execute(null));
            Assert.Equal("Новый", item.Title);
            mockNavigation.Verify(n => n.GoBack(), Times.Never);
        }
    }
}
