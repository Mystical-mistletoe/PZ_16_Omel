
using System.Collections.ObjectModel;
using PZ_14_Navigation_Omel.Models;

namespace PZ_14_Navigation_Omel.Services.Interfaces
{
    /// <summary>
    /// общий интерфейс для всех экранов
    /// </summary>
    public interface IDataService
    {
        //список записей для отображения в списке
        ObservableCollection<MediaItem> Items { get; }
        void Add(MediaItem item);
        void Update(MediaItem item);
        void Remove(MediaItem item);
    }
}
