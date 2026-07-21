using ColorPagesApp.Models;
using SQLite;
using System;
using System.Collections.Generic;
using System.Text;

namespace ColorPagesApp.Services
{
    public class ColoringPageService
    {
        private SQLiteAsyncConnection _database;

        public ColoringPageService()
        {
            var dbPath = Path.Combine(FileSystem.AppDataDirectory, "coloringpages.db");
            _database = new SQLiteAsyncConnection(dbPath);
            _database.CreateTableAsync<ColoringPage>().Wait();
        }

        public async Task<List<ColoringPage>> GetAllColoringPages()
        {
           return await _database.Table<ColoringPage>().OrderByDescending(c => c.CreatedAt).ToListAsync(); 
        }

        public Task<int> SaveAsync(ColoringPage page)
        {
            return page.Id == 0
                ? _database.InsertAsync(page)
                : _database.UpdateAsync(page);
        }




    }
}
