using SteamWatcher.Services;
using System.Text.Json;

namespace SteamWatcher.SteamData;

public class SteamTestData
{
    /// <summary>
    /// Creates a mock of the matchmaking data normally a call of a <see cref="SteamService.RequestMatchMakingLobbiesAsync(bool)"/> would generate.
    /// </summary>
    /// <returns></returns>
    public static List<TtsSteamLobbyData> GetTestData()
    {
      return JsonSerializer.Deserialize<List<TtsSteamLobbyData>>(JsonData);
    }

    public const string JsonData = @"[ {
  ""Id"" : {
    ""AccountId"" : 1639525715,
    ""IsValid"" : true
  },
  ""HostName"" : ""Bible Camp Victim"",
  ""GameName"" : ""MTG EDH 4-player (π)"",
  ""MaxPlayers"" : ""4"",
  ""CurrentPlayer"" : ""4"",
  ""OwnerId"" : ""76561198004625317""
}, {
  ""Id"" : {
    ""AccountId"" : 1643703197,
    ""IsValid"" : true
  },
  ""HostName"" : ""c_oyler2003"",
  ""GameName"" : ""MTG EDH 4-player (π)"",
  ""MaxPlayers"" : ""4"",
  ""CurrentPlayer"" : ""3"",
  ""OwnerId"" : ""76561199031638734""
}, {
  ""Id"" : {
    ""AccountId"" : 1635895431,
    ""IsValid"" : true
  },
  ""HostName"" : ""Saucekay"",
  ""GameName"" : ""Lorcana Cards by @Cabled"",
  ""MaxPlayers"" : ""4"",
  ""CurrentPlayer"" : ""1"",
  ""OwnerId"" : ""76561198212715083""
}, {
  ""Id"" : {
    ""AccountId"" : 1642570116,
    ""IsValid"" : true
  },
  ""HostName"" : ""Xeries Dark"",
  ""GameName"" : ""MTG EDH 4-player (π)"",
  ""MaxPlayers"" : ""4"",
  ""CurrentPlayer"" : ""4"",
  ""OwnerId"" : ""76561198111575931""
}, {
  ""Id"" : {
    ""AccountId"" : 1641750922,
    ""IsValid"" : true
  },
  ""HostName"" : ""kimo"",
  ""GameName"" : ""MTG EDH 4-player (π)"",
  ""MaxPlayers"" : ""4"",
  ""CurrentPlayer"" : ""4"",
  ""OwnerId"" : ""76561199181864495""
}, {
  ""Id"" : {
    ""AccountId"" : 1643458479,
    ""IsValid"" : true
  },
  ""HostName"" : ""AngelOvMercy"",
  ""GameName"" : ""MTG EDH 4-player (π)"",
  ""MaxPlayers"" : ""4"",
  ""CurrentPlayer"" : ""4"",
  ""OwnerId"" : ""76561198150116485""
}, {
  ""Id"" : {
    ""AccountId"" : 1635755109,
    ""IsValid"" : true
  },
  ""HostName"" : ""♠ RageWynd ♠"",
  ""GameName"" : ""[008080][b]♠ RWC POKER ♠[/b]"",
  ""MaxPlayers"" : ""15"",
  ""CurrentPlayer"" : ""10"",
  ""OwnerId"" : ""76561198061056669""
}, {
  ""Id"" : {
    ""AccountId"" : 1538262896,
    ""IsValid"" : true
  },
  ""HostName"" : ""Mars"",
  ""GameName"" : ""TNS Texas Hold'em Poker 15.68m"",
  ""MaxPlayers"" : ""15"",
  ""CurrentPlayer"" : ""3"",
  ""OwnerId"" : """"
}, {
  ""Id"" : {
    ""AccountId"" : 1641335174,
    ""IsValid"" : true
  },
  ""HostName"" : ""Wodegga"",
  ""GameName"" : ""MTG EDH 4-player (π)"",
  ""MaxPlayers"" : ""4"",
  ""CurrentPlayer"" : ""4"",
  ""OwnerId"" : ""76561198237112936""
}, {
  ""Id"" : {
    ""AccountId"" : 1641334519,
    ""IsValid"" : true
  },
  ""HostName"" : ""Tx2"",
  ""GameName"" : ""Milky Way Background"",
  ""MaxPlayers"" : ""4"",
  ""CurrentPlayer"" : ""2"",
  ""OwnerId"" : ""76561198139890658""
}, {
  ""Id"" : {
    ""AccountId"" : 1643111854,
    ""IsValid"" : true
  },
  ""HostName"" : ""Mr. Meeni"",
  ""GameName"" : ""Star Wars Armada Community"",
  ""MaxPlayers"" : ""2"",
  ""CurrentPlayer"" : ""2"",
  ""OwnerId"" : ""76561198258485367""
}, {
  ""Id"" : {
    ""AccountId"" : 1642209724,
    ""IsValid"" : true
  },
  ""HostName"" : ""vicki"",
  ""GameName"" : ""We're Not Really Strangers"",
  ""MaxPlayers"" : ""8"",
  ""CurrentPlayer"" : ""2"",
  ""OwnerId"" : ""76561198204679000""
}, {
  ""Id"" : {
    ""AccountId"" : 1639940753,
    ""IsValid"" : true
  },
  ""HostName"" : ""Kaine"",
  ""GameName"" : ""MTG EDH 4-player (π)"",
  ""MaxPlayers"" : ""4"",
  ""CurrentPlayer"" : ""4"",
  ""OwnerId"" : ""76561198170200671""
}, {
  ""Id"" : {
    ""AccountId"" : 1630970202,
    ""IsValid"" : true
  },
  ""HostName"" : ""Bigfigz"",
  ""GameName"" : ""Axis and Allies Global 1940 2nd ed. [Scripted] v5.4.3"",
  ""MaxPlayers"" : ""6"",
  ""CurrentPlayer"" : ""2"",
  ""OwnerId"" : ""76561199161651490""
}, {
  ""Id"" : {
    ""AccountId"" : 1621715935,
    ""IsValid"" : true
  },
  ""HostName"" : ""xyzzy (BOT)"",
  ""GameName"" : ""[FF8000]xyzzy's Blackjack[-]\r\n[1E87FF]discord.gg/BUKnZEWb2w[-]"",
  ""MaxPlayers"" : ""12"",
  ""CurrentPlayer"" : ""2"",
  ""OwnerId"" : ""76561198132002679""
}, {
  ""Id"" : {
    ""AccountId"" : 1642776384,
    ""IsValid"" : true
  },
  ""HostName"" : ""Cleopaquiao"",
  ""GameName"" : ""Unmatched Tournament Table"",
  ""MaxPlayers"" : ""8"",
  ""CurrentPlayer"" : ""3"",
  ""OwnerId"" : ""76561198244754756""
}, {
  ""Id"" : {
    ""AccountId"" : 1636976687,
    ""IsValid"" : true
  },
  ""HostName"" : ""sweet"",
  ""GameName"" : ""[e7e52c]Jigsaw Join 2[-] [aaaaaa]Version 16.2[-]"",
  ""MaxPlayers"" : ""6"",
  ""CurrentPlayer"" : ""1"",
  ""OwnerId"" : ""76561198798084248""
}, {
  ""Id"" : {
    ""AccountId"" : 1638294921,
    ""IsValid"" : true
  },
  ""HostName"" : ""YURI MACABRON"",
  ""GameName"" : ""MTG EDH 4-player (π)"",
  ""MaxPlayers"" : ""8"",
  ""CurrentPlayer"" : ""4"",
  ""OwnerId"" : ""76561198151519726""
}, {
  ""Id"" : {
    ""AccountId"" : 1641630472,
    ""IsValid"" : true
  },
  ""HostName"" : ""PandasOnIce"",
  ""GameName"" : ""MTG EDH 4-player (π)"",
  ""MaxPlayers"" : ""4"",
  ""CurrentPlayer"" : ""4"",
  ""OwnerId"" : ""76561198120739986""
}, {
  ""Id"" : {
    ""AccountId"" : 1637534383,
    ""IsValid"" : true
  },
  ""HostName"" : ""Tneath96"",
  ""GameName"" : ""MTG EDH 4-player (π)"",
  ""MaxPlayers"" : ""4"",
  ""CurrentPlayer"" : ""3"",
  ""OwnerId"" : ""76561198244178944""
}, {
  ""Id"" : {
    ""AccountId"" : 1641999398,
    ""IsValid"" : true
  },
  ""HostName"" : ""EJ"",
  ""GameName"" : ""MTG EDH 4-player (π)"",
  ""MaxPlayers"" : ""4"",
  ""CurrentPlayer"" : ""4"",
  ""OwnerId"" : ""76561199435797911""
}, {
  ""Id"" : {
    ""AccountId"" : 1639673333,
    ""IsValid"" : true
  },
  ""HostName"" : ""Yoshy"",
  ""GameName"" : ""MTG EDH 4-player (π)"",
  ""MaxPlayers"" : ""4"",
  ""CurrentPlayer"" : ""4"",
  ""OwnerId"" : ""76561198268992533""
}, {
  ""Id"" : {
    ""AccountId"" : 1631161715,
    ""IsValid"" : true
  },
  ""HostName"" : ""Pondering Seeker"",
  ""GameName"" : ""Villainous"",
  ""MaxPlayers"" : ""6"",
  ""CurrentPlayer"" : ""5"",
  ""OwnerId"" : ""76561198849538241""
}, {
  ""Id"" : {
    ""AccountId"" : 1576296950,
    ""IsValid"" : true
  },
  ""HostName"" : ""NicNak"",
  ""GameName"" : ""[000000]Blackjack[-], [DA1A18]Slots[-],[0BFF00] Card Packs[-], [0076FF]etc[-]"",
  ""MaxPlayers"" : ""13"",
  ""CurrentPlayer"" : ""6"",
  ""OwnerId"" : ""76561198002640600""
}, {
  ""Id"" : {
    ""AccountId"" : 1641333310,
    ""IsValid"" : true
  },
  ""HostName"" : ""tanning korosu"",
  ""GameName"" : ""Sentinels of the Workshop"",
  ""MaxPlayers"" : ""3"",
  ""CurrentPlayer"" : ""2"",
  ""OwnerId"" : ""76561198199065153""
}, {
  ""Id"" : {
    ""AccountId"" : 1641951205,
    ""IsValid"" : true
  },
  ""HostName"" : ""Jeans.exe"",
  ""GameName"" : ""MTG EDH 4-player (π)"",
  ""MaxPlayers"" : ""4"",
  ""CurrentPlayer"" : ""4"",
  ""OwnerId"" : ""76561199128000584""
}, {
  ""Id"" : {
    ""AccountId"" : 1641066487,
    ""IsValid"" : true
  },
  ""HostName"" : ""Kai"",
  ""GameName"" : ""MTG EDH 4-player (π)"",
  ""MaxPlayers"" : ""4"",
  ""CurrentPlayer"" : ""4"",
  ""OwnerId"" : ""76561199058281380""
}, {
  ""Id"" : {
    ""AccountId"" : 1640826263,
    ""IsValid"" : true
  },
  ""HostName"" : ""ZANGETSU RAGE"",
  ""GameName"" : ""MTG EDH 4-player (π)"",
  ""MaxPlayers"" : ""4"",
  ""CurrentPlayer"" : ""4"",
  ""OwnerId"" : ""76561198073112593""
}, {
  ""Id"" : {
    ""AccountId"" : 1644060874,
    ""IsValid"" : true
  },
  ""HostName"" : ""SaintAuz"",
  ""GameName"" : ""Riftbound\n - 1v1"",
  ""MaxPlayers"" : ""2"",
  ""CurrentPlayer"" : ""1"",
  ""OwnerId"" : ""76561198069411439""
}, {
  ""Id"" : {
    ""AccountId"" : 1643941584,
    ""IsValid"" : true
  },
  ""HostName"" : ""Music"",
  ""GameName"" : ""Custom"",
  ""MaxPlayers"" : ""8"",
  ""CurrentPlayer"" : ""1"",
  ""OwnerId"" : ""76561198037311084""
}, {
  ""Id"" : {
    ""AccountId"" : 1636622470,
    ""IsValid"" : true
  },
  ""HostName"" : ""xEphon"",
  ""GameName"" : ""Orleans"",
  ""MaxPlayers"" : ""8"",
  ""CurrentPlayer"" : ""3"",
  ""OwnerId"" : ""76561198063587999""
} ]";
}