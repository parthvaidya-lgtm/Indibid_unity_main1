namespace IndibidSdk.Runtime.Events
{
    public static class IBEvents
    {
        public const string k_OnGameBundleWillLoad = "OnGameBundleWillLoad";
        public const string k_OnGameBundleDidLoad = "OnGameBundleDidLoad";
        public const string k_OnWillEnterGame = "OnWillEnterGame";
        public const string k_OnDidEnterGame = "OnDidEnterGame";
        
        /// <summary>
        /// Event fired when a game's core loop starts for the first time (i.e. NOT to be fired on replays)
        /// </summary>
        public const string k_OnGameStarted = "OnGameStarted";
        
        /// <summary>
        /// Event fired once an individual session of a game starts (i.e. to be fired even on replay)
        /// </summary>
        public const string k_OnGameSessionStarted = "OnGameSessionStarted";
        
        /// <summary>
        /// Event fired when a game completes an individual session (eg: time up, death, etc.)
        /// </summary>
        public const string k_OnGameSessionEnded = "OnGameSessionEnded";
        
        /// <summary>
        /// Event fired when a user presses a button to navigate back to main app
        /// </summary>
        public const string k_OnQuitButtonPressed = "OnQuitButtonPressed";
        
        /// <summary>
        /// Event fired when a user presses a button to replay a game (only in practice mode)
        /// </summary>
        public const string k_OnReplayButtonPressed = "OnReplayPressed";

        
    }
}