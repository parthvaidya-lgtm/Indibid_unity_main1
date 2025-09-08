namespace IndibidSdk.Runtime.Events
{
    /// <summary>
    /// Data to be passed when a game's core loop starts for the first time (i.e. NOT to be fired on replays)
    /// </summary>
    public class IBGameStartInfo { }
    
    /// <summary>
    /// Data to be passed once an individual session of a game starts (i.e. to be fired even on replay)
    /// </summary>
    public class IBGameSessionStartInfo { }
    
    /// <summary>
    /// Data to be passed when a game completes (eg: time up, death, etc.)
    /// </summary>
    public class IBGameEndedInfo { }

    /// <summary>
    /// Base class for data to be passed when a user takes an action to
    /// leave/restart a game session
    /// </summary>
    public abstract class IBGameSessionEndBase
    {
        public double Score { get; set; }
    }
    
    /// <summary>
    /// Data to be passed when a user presses a button to navigate back to main app
    /// </summary>
    public class IBGameSessionQuitInfo : IBGameSessionEndBase { }

    /// <summary>
    /// Data to be passed when a user presses a button to replay a game (only in practice mode)
    /// </summary>
    public class IBGameSessionReplayInfo : IBGameSessionEndBase { }
}