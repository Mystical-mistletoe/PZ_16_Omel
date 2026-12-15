using CommunityToolkit.Mvvm.ComponentModel;
using PZ_14_Navigation_Omel.Services;

namespace PZ_14_Navigation_Omel.Tests
{
    public class NavigationService_Test
    {
        private class TestScreen : ObservableObject
        {
        }
        [Fact]
        public void GoBack_WhenStackIsEmpty()
        {
            var navigation = new NavigationService();

            Assert.False(navigation.GoBack());
        }
        [Fact]
        public void NavigateTo_WhenTwoScreens_GoBackReturnsPrevious()
        {
            var navigation = new NavigationService();
            var first = new TestScreen();
            var second = new TestScreen();

            navigation.NavigateToRoot(first);
            navigation.NavigateTo(second);

            Assert.True(navigation.CanGoBack);

            Assert.True(navigation.GoBack());
            Assert.Same(first, navigation.CurrentViewModel);
            Assert.False(navigation.CanGoBack);
        }
        [Fact]
        public void NavigateToRoot_WhenStackHasScreens_ClearsBackStack()
        {
            var navigation = new NavigationService();
            var first = new TestScreen();
            var second = new TestScreen();

            navigation.NavigateTo(first);
            navigation.NavigateTo(second);
            navigation.NavigateToRoot(first);

            Assert.False(navigation.CanGoBack);
            Assert.Same(first, navigation.CurrentViewModel);
        }
    }
}
