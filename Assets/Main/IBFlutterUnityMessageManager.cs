using System;
using FlutterUnityIntegration;
using Indibid.Main.Constants;
using Indibid.Main.Data;
using Indibid.Main.Events;
using IndibidSdk.Runtime.Core;
using IndibidSdk.Runtime.Utilities;
using Newtonsoft.Json;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace Indibid.Main
{
    public enum F2UMessageIds
    {
        SetData = 100,
    }

    public enum U2FMessageIds
    {
        GameManagerInit = 200,
        GameStarted = 201,  
        SubmitScore = 202,
        RunnerLogData = 400, //added by parth
        QuizLogData = 402 //added by parth

    }

    [Serializable]
    public abstract class UFMessage
    {
        public int id { get; set; }
    }
    
    [Serializable]
    public class UFMessageResponse : UFMessage
    {
        public object data { get; set; }
    }

    [Serializable]
    public class UFMessageRequest : UFMessage
    {
        public object data { get; set; }

        public object activityData { get; set; }
    }

    public interface IFlutterUnityMessageManager : IIndibidUnityModule
    {
        public void SendFlutterMessage(UFMessageRequest message);
        public void ReceiveSetDataEvent();
    }
    
    public class IBFlutterUnityMessageManager : IBStaticObjectSingleton<IBFlutterUnityMessageManager>, IFlutterUnityMessageManager
    {
        [SerializeField] private string m_DebugGameBundleName = "runner";
        [SerializeField] private IBGameMode m_DebugGameMode = IBGameMode.Practice;
        [SerializeField] private IBGameDifficulty m_DebugDifficulty = IBGameDifficulty.Easy;
        
        public static void Initialize()
        {
            GetInstance("IBFlutterUnityMessenger");
            SceneManager.sceneLoaded += Instance.OnSceneLoaded;
            SceneManager.sceneUnloaded += Instance.OnSceneUnloaded;
        }

        private void OnSceneLoaded(Scene scene, LoadSceneMode mode)
        {
            IBDebug.LogCtx($"Scene {scene.name} loaded", this);
            switch (scene.name)
            {
                case IBSceneNames.GAME_SCENE:
                    NativeAPI.OnSceneLoaded(scene, mode);
                    break;
            }
        }

        private void OnSceneUnloaded(Scene scene)
        {
            IBDebug.LogCtx($"Scene {scene.name} unloaded.", this);
        }

        protected override void OnAwake()
        {
            base.OnAwake();
            IBUnity.RegisterManager<IFlutterUnityMessageManager>(this);
        }

        public void OnFlutterGenericJsonMessage(string jsonStr)
        {
            IBDebug.LogCtx("Generic json message " + jsonStr, this);
        }

        public void OnFlutterJsonMessage(string jsonStr)
        {
            IBDebug.LogCtx(jsonStr, this);
            try
            {
                var message = JsonConvert.DeserializeObject<UFMessageResponse>(jsonStr);
                IBEventHandler.ExecuteEvent<UFMessageResponse>(IBMainEvents.k_OnFlutterMessageReceived, message);
            }
            catch (Exception e)
            {
                IBDebug.LogErrorCtx(e.ToString(), this);
            }
        }

        public void SendFlutterMessage(UFMessageRequest message)
        {
            var jsonStr = JsonConvert.SerializeObject(message);
            NativeAPI.SendMessageToFlutter(jsonStr);
            IBEventHandler.ExecuteEvent<UFMessageRequest>(IBMainEvents.k_OnFlutterMessageSent, message);
        }

        #region Message Simulation

        [ContextMenu("Receive Set Data Event")]
        public void ReceiveSetDataEvent()
        {
            string dummyJson = @"
            {
              ""questions"": [
                { ""question_id"": 1,  ""category"": ""general"",    ""difficulty_level"": ""Easy"",   ""question_text"": ""2 + 2 = ?"",""options"": { ""A"": ""3"", ""B"": ""4"", ""C"": ""5"", ""D"": ""6"" }, ""correct_answer"": ""B"", ""hint"": ""Think simple addition"" },
                { ""question_id"": 2,  ""category"": ""geography"",  ""difficulty_level"": ""Easy"",   ""question_text"": ""Capital of France?"",""options"": { ""A"": ""Paris"", ""B"": ""Berlin"", ""C"": ""Rome"", ""D"": ""Madrid"" }, ""correct_answer"": ""A"", ""hint"": ""City of love"" },
                { ""question_id"": 3,  ""category"": ""math"",       ""difficulty_level"": ""Easy"",   ""question_text"": ""5 x 5 = ?"",""options"": { ""A"": ""20"", ""B"": ""25"", ""C"": ""15"", ""D"": ""30"" }, ""correct_answer"": ""B"", ""hint"": ""Square of 5"" },
                { ""question_id"": 4,  ""category"": ""science"",    ""difficulty_level"": ""Easy"",   ""question_text"": ""H2O is the chemical formula for?"",""options"": { ""A"": ""Water"", ""B"": ""Oxygen"", ""C"": ""Hydrogen"", ""D"": ""Salt"" }, ""correct_answer"": ""A"", ""hint"": ""You drink it daily"" },
                { ""question_id"": 5,  ""category"": ""general"",    ""difficulty_level"": ""Easy"",   ""question_text"": ""Which day comes after Monday?"",""options"": { ""A"": ""Sunday"", ""B"": ""Tuesday"", ""C"": ""Friday"", ""D"": ""Saturday"" }, ""correct_answer"": ""B"", ""hint"": ""Second weekday"" },

                { ""question_id"": 6,  ""category"": ""geography"",  ""difficulty_level"": ""Medium"", ""question_text"": ""Capital of Japan?"",""options"": { ""A"": ""Beijing"", ""B"": ""Seoul"", ""C"": ""Tokyo"", ""D"": ""Kyoto"" }, ""correct_answer"": ""C"", ""hint"": ""Land of the Rising Sun"" },
                { ""question_id"": 7,  ""category"": ""science"",    ""difficulty_level"": ""Medium"", ""question_text"": ""Which planet is known as the Red Planet?"",""options"": { ""A"": ""Mars"", ""B"": ""Venus"", ""C"": ""Jupiter"", ""D"": ""Mercury"" }, ""correct_answer"": ""A"", ""hint"": ""Named after the Roman god of war"" },
                { ""question_id"": 8,  ""category"": ""history"",    ""difficulty_level"": ""Medium"", ""question_text"": ""Who was the first President of the USA?"",""options"": { ""A"": ""Abraham Lincoln"", ""B"": ""George Washington"", ""C"": ""Thomas Jefferson"", ""D"": ""John Adams"" }, ""correct_answer"": ""B"", ""hint"": ""Appears on the $1 bill"" },
                { ""question_id"": 9,  ""category"": ""math"",       ""difficulty_level"": ""Medium"", ""question_text"": ""Square root of 81?"",""options"": { ""A"": ""7"", ""B"": ""8"", ""C"": ""9"", ""D"": ""10"" }, ""correct_answer"": ""C"", ""hint"": ""Between 8 and 10"" },
                { ""question_id"": 10, ""category"": ""general"",    ""difficulty_level"": ""Medium"", ""question_text"": ""Which shape has 3 sides?"",""options"": { ""A"": ""Triangle"", ""B"": ""Square"", ""C"": ""Pentagon"", ""D"": ""Hexagon"" }, ""correct_answer"": ""A"", ""hint"": ""Think of pizza slice"" },

                { ""question_id"": 11, ""category"": ""geography"",  ""difficulty_level"": ""Hard"",   ""question_text"": ""Which is the largest ocean?"",""options"": { ""A"": ""Atlantic"", ""B"": ""Pacific"", ""C"": ""Indian"", ""D"": ""Arctic"" }, ""correct_answer"": ""B"", ""hint"": ""Covers one-third of Earth"" },
                { ""question_id"": 12, ""category"": ""science"",    ""difficulty_level"": ""Hard"",   ""question_text"": ""Speed of light is approx?"",""options"": { ""A"": ""3,000 km/s"", ""B"": ""300,000 km/s"", ""C"": ""30,000 km/s"", ""D"": ""3,000,000 km/s"" }, ""correct_answer"": ""B"", ""hint"": ""3 x 10^5 km/s"" },
                { ""question_id"": 13, ""category"": ""history"",    ""difficulty_level"": ""Hard"",   ""question_text"": ""In which year did World War II end?"",""options"": { ""A"": ""1940"", ""B"": ""1942"", ""C"": ""1945"", ""D"": ""1950"" }, ""correct_answer"": ""C"", ""hint"": ""Same year as Hiroshima/Nagasaki"" },
                { ""question_id"": 14, ""category"": ""literature"", ""difficulty_level"": ""Hard"",   ""question_text"": ""Who wrote 'Hamlet'?"",""options"": { ""A"": ""Charles Dickens"", ""B"": ""Mark Twain"", ""C"": ""William Shakespeare"", ""D"": ""Jane Austen"" }, ""correct_answer"": ""C"", ""hint"": ""Famous English playwright"" },
                { ""question_id"": 15, ""category"": ""science"",    ""difficulty_level"": ""Hard"",   ""question_text"": ""What is the powerhouse of the cell?"",""options"": { ""A"": ""Nucleus"", ""B"": ""Mitochondria"", ""C"": ""Ribosome"", ""D"": ""Chloroplast"" }, ""correct_answer"": ""B"", ""hint"": ""Produces ATP"" },

                { ""question_id"": 16, ""category"": ""sports"",     ""difficulty_level"": ""Easy"",   ""question_text"": ""How many players in a football (soccer) team?"",""options"": { ""A"": ""9"", ""B"": ""10"", ""C"": ""11"", ""D"": ""12"" }, ""correct_answer"": ""C"", ""hint"": ""Think of jersey numbers"" },
                { ""question_id"": 17, ""category"": ""general"",    ""difficulty_level"": ""Easy"",   ""question_text"": ""What color is the sky on a clear day?"",""options"": { ""A"": ""Blue"", ""B"": ""Green"", ""C"": ""Yellow"", ""D"": ""Red"" }, ""correct_answer"": ""A"", ""hint"": ""Look up"" },
                { ""question_id"": 18, ""category"": ""geography"",  ""difficulty_level"": ""Medium"", ""question_text"": ""Which continent is Egypt in?"",""options"": { ""A"": ""Asia"", ""B"": ""Europe"", ""C"": ""Africa"", ""D"": ""Australia"" }, ""correct_answer"": ""C"", ""hint"": ""Same as Nigeria"" },
                { ""question_id"": 19, ""category"": ""science"",    ""difficulty_level"": ""Medium"", ""question_text"": ""Which gas do humans exhale?"",""options"": { ""A"": ""Oxygen"", ""B"": ""Carbon Dioxide"", ""C"": ""Nitrogen"", ""D"": ""Hydrogen"" }, ""correct_answer"": ""B"", ""hint"": ""CO2"" },
                { ""question_id"": 20, ""category"": ""general"",    ""difficulty_level"": ""Medium"", ""question_text"": ""How many days are in a leap year?"",""options"": { ""A"": ""364"", ""B"": ""365"", ""C"": ""366"", ""D"": ""367"" }, ""correct_answer"": ""C"", ""hint"": ""One extra in February"" }
              ]
            }";

            var message = new UFMessageResponse
            {
                id = (int)F2UMessageIds.SetData,
                data = new UFGameSessionData
                {
                    assetBundlePath = $"{m_DebugGameBundleName}",
                    difficulty = m_DebugDifficulty,
                    mode = m_DebugGameMode,
                    userData = new UFUserData
                    {
                        user_id = "test_user_id",
                        username = "indibid_user",
                        avatarUrl = "https://static.vecteezy.com/system/resources/previews/048/216/761/non_2x/modern-male-avatar-with-black-hair-and-hoodie-illustration-free-png.png"
                    },
                    //  question bank json
                    questionBankJson = dummyJson
                }
            };

            OnFlutterJsonMessage(JsonConvert.SerializeObject(message));
        }

        #endregion
    }
}