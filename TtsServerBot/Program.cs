using Microsoft.Extensions.Configuration;

namespace TtsServerBot
{
    internal class Program
    {
        static void Main(string[] args)
        {
            var config = new ConfigurationBuilder()
                .AddUserSecrets<Program>()
                .Build();

            var discordApiKey = config["DiscordApiKey"];
            Console.WriteLine("Hello, World!");
        }
    }
}
