using Microsoft.EntityFrameworkCore;
using PZ_14_Navigation_Omel.Data;
using PZ_14_Navigation_Omel.Models;
using PZ_14_Navigation_Omel.Services.Interfaces;
using System.Collections.ObjectModel;

namespace PZ_14_Navigation_Omel.Services
{
    //загружает записи из базы и сохраняет изменения
    public class DataService : IDataService
    {
        private readonly AppDbContext _context;
        public ObservableCollection<MediaItem> Items { get; } = new();
        
        //миграции, создание таблицы при первом запуске
        public DataService(AppDbContext context)
        {
            _context = context;
            _context.Database.Migrate();
            foreach (var item in _context.mediaItems.ToList())
                Items.Add(item);
            if (Items.Count == 0)
                FirstStart();

        }
        public void Add(MediaItem item)
        {
            _context.mediaItems.Add(item);
            _context.SaveChanges();
            Items.Add(item);
        }
        //удаление из бд и интерфейса
        public void Remove(MediaItem item)
        {
            _context.mediaItems.Remove(item);
            _context.SaveChanges();
            Items.Remove(item);
        }
        //при первом запуске стартовые записи
        private void FirstStart()
        {
            var items = new List<MediaItem>
            { 
                new MediaItem { Title = "Гарри Поттер", Genre = "Фэнтези", Platform = "Кино", Rating = 10, IsCompleted = true },
                new MediaItem { Title = "Назад в будущее", Genre = "Фантастика", Platform = "Кино", Rating = 9, IsCompleted = true },
                new MediaItem { Title = "Майнкрафт", Genre = "Песочница", Platform = "PC", Rating = 9 },
                new MediaItem { Title = "Дюна", Genre = "Фантастика", Platform = "Кино", Rating = 7 },
                new MediaItem { Title = "Человек-паук", Genre = "Экшен", Platform = "PlayStation", Rating = 9 }
            };
            _context.mediaItems.AddRange(items);
            _context.SaveChanges();
            //после сохранения добавление в интерфейс
            foreach (var item in items)
                Items.Add(item);
        }
        //сохранение изменения записи в бд
        public void Update(MediaItem item)
        {
            _context.mediaItems.Update(item);
            _context.SaveChanges();
        }
    }
}
