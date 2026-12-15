using Moq;
using PZ_14_Navigation_Omel.Models;
using PZ_14_Navigation_Omel.Services.Interfaces;
using PZ_14_Navigation_Omel.ViewModels;

namespace PZ_14_Navigation_Omel.Tests
{
    /// <summary>
    /// тесты создания записи
    /// Проверяются: границы оценки, пустое название,
    /// обрезка пробелов и необработанная ошибка сервиса.
    /// </summary>
    public class ItemCreateViewModel_Test
    {
        //создание ViewModel с подставными сервисами,
        // чтобы тест не обращался к реальной базе данных
        private static ItemCreateViewModel CreateViewModel(
           Mock<IDataService> data,
           Mock<INavigationService> navigation)
        {
            return new ItemCreateViewModel(data.Object, navigation.Object);
        }
        //1 уязвимость. проверка нижней границы, верхней и округления
        [Theory]
        [InlineData(-10, 1)]
        [InlineData(0, 1)]
        [InlineData(1, 1)]
        [InlineData(2.5, 2)]
        [InlineData(15, 10)]
        [InlineData(346, 10)]
        public void Save_WhenRatingOutOfRange_ClampsRating(double input, int expected)
        {
            //arrange
            var mockData = new Mock<IDataService>();
            var mockNavigation = new Mock<INavigationService>();
            MediaItem? saved = null;
            mockData.Setup(d => d.Add(It.IsAny<MediaItem>()))
                .Callback<MediaItem>(item => saved = item);
            var vm = CreateViewModel(mockData, mockNavigation);
            vm.Title = "Title";
            vm.Rating = input;
            //act
            vm.SaveCommand.Execute(null);
            //assert
            Assert.NotNull(saved);
            Assert.Equal(expected, saved.Rating);
        }
        //если название пустое или из пробелов, команда блокируется
        [Fact]
        public void SaveCommand_WhenTitleIsEmpty_CannotExecute()
        {
            // arrange
            var mockData = new Mock<IDataService>();
            var vm = CreateViewModel(mockData, new Mock<INavigationService>());
            Assert.False(vm.SaveCommand.CanExecute(null));
            vm.Title = " ";
            Assert.False(vm.SaveCommand.CanExecute(null));
            vm.Title = "title";
            Assert.True(vm.SaveCommand.CanExecute(null));
            mockData.Verify(d => d.Add(It.IsAny<MediaItem>()), Times.Never);
        }
        // Пробелы по краям не должны попадать в базу.
        [Fact]
        public void Save_WhenFieldsHaveSpaces_TrimsValues()
        {
            var mockData = new Mock<IDataService>();
            MediaItem saved = null;
            //перехват объекта 
            mockData.Setup(d => d.Add(It.IsAny<MediaItem>()))
                .Callback<MediaItem>(item => saved = item);
            var vm = CreateViewModel(mockData, new Mock<INavigationService>());
            vm.Title = "  Дюна  ";
            vm.Genre = "  Фантастика ";
            vm.Platform = " Кино ";
            vm.SaveCommand.Execute(null);

            Assert.Equal("Дюна", saved.Title);
            Assert.Equal("Фантастика", saved.Genre);
            Assert.Equal("Кино", saved.Platform);
        }
        //ошибки в базе без обработки, исключение в интерфейсе
        [Fact]
        public void Save_WhenServiceThrows_ExceptionLeavesViewModel()
        {
            // arrange: сервис имитирует недоступную базу
            var mockData = new Mock<IDataService>();
            var mockNavigation = new Mock<INavigationService>();
            mockData.Setup(d => d.Add(It.IsAny<MediaItem>()))
                    .Throws(new InvalidOperationException("База недоступна"));

            var vm = CreateViewModel(mockData, mockNavigation);
            vm.Title = "Тест";
            Assert.Throws<InvalidOperationException>(() => vm.SaveCommand.Execute(null));
            mockNavigation.Verify(n => n.GoBack(), Times.Never);
        }
    }
}
