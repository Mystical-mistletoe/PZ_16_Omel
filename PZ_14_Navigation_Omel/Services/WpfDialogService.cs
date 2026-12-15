using PZ_14_Navigation_Omel.Services.Interfaces;

using System.Windows;

namespace PZ_14_Navigation_Omel.Services
{
    internal class WpfDialogService : IDialogService
    {
        /// <summary>
        /// вопрос с да нет
        /// </summary>
        public bool ShowConfirmation(string title, string message)
        {
            return MessageBox.Show(
                Application.Current.MainWindow,
                message,
                title,
                MessageBoxButton.YesNo,
                MessageBoxImage.Question) == MessageBoxResult.Yes;
        }
    }
}
