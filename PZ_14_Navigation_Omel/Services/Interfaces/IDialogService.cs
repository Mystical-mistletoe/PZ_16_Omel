
namespace PZ_14_Navigation_Omel.Services.Interfaces
{
    /// <summary>
    /// абстракция диалоговых окон
    /// </summary>
    public interface IDialogService
    {
        bool ShowConfirmation(string title, string message);
    }
}
