using System;
using IndibidSdk.Runtime.Core;

namespace Indibid.Main.Data
{
    /// <summary>
    /// Data received from Flutter required to start a game.
    /// </summary>
    [Serializable]
    public class UFGameSessionData
    {
        public string assetBundlePath { get; set; }
        public IBGameDifficulty difficulty { get; set; }
        public IBGameMode mode { get; set; }
        public UFUserData userData { get; set; }

        //added by parth
        public string questionBankJson { get; set; }
    }

    [Serializable]
    public class UFGameScoreData
    {
        public double score { get; set; }


        public UFUserData userData { get; set; }

        public string metadata { get; set; }


    }

    [Serializable]
    public class UFUserData
    {
        public string user_id { get; set; }
        public string username { get; set; }
        public string avatarUrl { get; set; }
    }
}