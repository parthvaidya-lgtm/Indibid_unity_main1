using System;
using IndibidSdk.Runtime.Utilities;
using UnityEngine;

namespace IndibidSdk.Runtime.Core
{
    public enum IBGameMode
    {
        Practice = 0,
        Entry = 1
    }

    public enum IBGameDifficulty
    {
        Easy = 1,
        Medium = 2,
        Hard = 3
    }
    
    public class IBGameInfo
    {
        public IBUserInfo User { get; set; }
        public IBGameDifficulty Difficulty { get; set; }
        public IBGameMode Mode { get; set; }

        //  Add this
        public string AssetBundlePath { get; set; }

        public IBGameInfo() { }
    }

    public class IBUserInfo
    {
        public string UserId { get; set; }
        public string Username { get; set; }
        public string AvatarUrl { get; set; }
    }
    
    public interface IGameDataManager : IBSdkModule
    {
        public IBGameInfo GameInfo { get; }
        public void SetData(IBGameInfo info);
    }
    
    public class IBGameDataManager : IBStaticObjectSingleton<IBGameDataManager>, IGameDataManager
    {
        public IBGameInfo GameInfo { get; private set; }
        
        protected override void OnAwake()
        {
            base.OnAwake();
            IBSdk.RegisterManager<IGameDataManager>(this);
        }

        public void SetData(IBGameInfo info)
        {
            GameInfo = info;
        }
    }
}