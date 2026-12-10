using SQLite;
using Lab1_Turcheniuk_FIT_4_14.Models;

namespace Lab1_Turcheniuk_FIT_4_14.Services
{
    public class SyncService
    {
        private readonly SQLiteAsyncConnection _db;

        public SyncService(string dbPath)
        {
            _db = new SQLiteAsyncConnection(dbPath);

            _db.CreateTableAsync<SyncQueueItem>().Wait();
        }

        public async Task AddToQueueAsync(
            string entityType,
            string operation,
            string payload)
        {
            await _db.InsertAsync(new SyncQueueItem
            {
                EntityType = entityType,
                Operation = operation,
                PayloadJson = payload,
                CreatedAt = DateTime.Now
            });
        }

        public async Task<List<SyncQueueItem>> GetQueueAsync()
        {
            return await _db.Table<SyncQueueItem>().ToListAsync();
        }
    }
}
