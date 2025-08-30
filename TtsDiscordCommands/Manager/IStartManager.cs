using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TtsDiscordCommands.Manager
{
    public interface IStartManager
    {
        Task StartAsync(object);
    }
}
