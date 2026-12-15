
using CommunityToolkit.Mvvm.ComponentModel;


namespace PZ_14_Navigation_Omel.Models
{
    /// <summary>
    /// запись в коллекции
    /// в таблице mediaItem в бд
    /// </summary>
    public partial class MediaItem : ObservableObject
    {
        public int Id { get; set; }
        [ObservableProperty]
        private string title = "";
        [ObservableProperty]
        private string genre = "";
        [ObservableProperty]
        private string platform = "";
        [ObservableProperty]
        private int rating = 5;
        [ObservableProperty]
        private bool isCompleted; //пройдено или просмотрено
    }
}
