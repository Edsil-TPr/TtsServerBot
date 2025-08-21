using TtsWatcherDiscordBot.Database;
using TtsWatcherDiscordBot.Database.DbModels;
using TtsWatcherDiscordBot.Services.Interfaces;

namespace TtsWatcherDiscordBot.Services;

public class DbService
{
    private readonly TtsDbContext _context;

    public DbService(TtsDbContext context)
    {
        _context = context;
        // _context.Database.EnsureCreated();
    }

    public List<DiscordServerModel> GetAllServers()
    {
        // _context.Model<DiscordServerModel>.
        return null;
    }
}