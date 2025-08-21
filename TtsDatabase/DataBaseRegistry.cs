using Microsoft.Extensions.DependencyInjection;
using TtsDatabase.Database;
using TtsDatabase.Services;

namespace TtsDatabase
{
    public static class DataBaseRegistry
    {
        public static void Register(ServiceCollection collection)
        {
            collection.AddSingleton<DbService>();
            collection.AddDbContext<TtsDbContext>();
            collection.AddEntityFrameworkSqlite();
        }
    }
}
