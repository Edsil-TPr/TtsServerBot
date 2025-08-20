using TtsServerBot.Database;
using TtsServerBot.Database.DbModels;
using TtsServerBot.Services.Interfaces;

namespace TtsServerBot.Services;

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