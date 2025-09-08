using UnityEngine;
using Dreamteck.Forever;
using System.Collections.Generic;
using System;
using com.indibid.runner.Events;
using static com.indibid.runner.GameMasterConfig;
using IndibidSdk.Runtime.Physics;
using com.indibid.runner.activity;
using IndibidSdk.Runtime.Core;
using IndibidSdk.Runtime.Events;
using System.Collections;
using UnityEngine.Rendering;
using System.Reflection;

namespace com.indibid.runner.Core
{
    public class GameManager : MonoBehaviour
    {
        // Singleton instance
        public static GameManager s_Instance;

        public GamePhysicsSettings gamePhysicsSettings;
        // Game configurations and settings
        public GameMasterConfig m_GameMasterConfig;
        public SceneSettings m_SceneSettings;
        public LevelGenerator m_levelGenerator;
        public LaneRunner m_LaneRunner;
        private Difficulty CurrentDifficulty = Difficulty.Easy;
        public Difficulty SelectedDifficulty = Difficulty.Easy;

        // Managers
        private InputSystem m_InputSystem;
        private UIManager m_UIManager;
        private PlayerGameStateManager m_PlayerGameStateManager;
        private GSEventHandler m_EventHandler;

        // Game data and state
        [SerializeField] private GameDataModel m_GameData;
        private float m_InitialSpeed = 20f;
        private float m_LastLoggedDistance = 0;
        public int m_CurrentActivatedTileIndex = 0;
        public List<Difficulty> m_ListOfDifficulty;
        private PlayerStateManager m_playerStateManager;
        private GameStateManager m_GameStateManager1;
        private Action OnRestart;
        public List<Types.ObstacleDetails> obstacleDetails = new();

        #region Unity Callbacks
        public ShaderVariantCollection shaderVariantCollection;
        public int variantsPerCall = 30; // Warm up one variant per call for detailed logging
        public GameObject m_DefaultUI;

        public GameStateManager m_GameStateManager => m_GameStateManager1;

        private void Awake()
        {
            if (s_Instance == null)
            {
                s_Instance = this;
                InstantiateScenePrefabs();
                InitializeManagers();
                ShowLoading(OnFadeInCompleteAtStart, OnFadeOutCompleteAtStart);
                IBPhysicsSettingsManager.SetLayersAndPhysicsStatic(gamePhysicsSettings);
            }
            else
            {
                Destroy(gameObject);
            }
        }

        private void Start()
        {

            PreLoadingShader();
            GameModeSetup();
            IndibidGameStart();
            GenerateTileSequence();
            StartLevel();
        }

        public void OnFadeInCompleteAtStart()
        {
            LevelGenerator.instance.StartGeneration(LevelGeneratingCompleted);
            Debug.Log("Fade-in Complete! Now perform additional game actions.");
        }

        public void OnFadeOutCompleteAtStart()
        {
            Debug.Log("Fade-out Complete!");
        }
        private void GameModeSetup()
        {
            CurrentDifficulty = SelectedDifficulty;
            if (IBSdk.GameData?.GameInfo?.Difficulty != null)
                CurrentDifficulty = (Difficulty)IBSdk.GameData.GameInfo.Difficulty;

            if (m_GameData.gameMode == GameMode.Practice)
            {
                CurrentDifficulty = Difficulty.Practice;
            }
        }

        /// <summary>
        /// Fired an Event that game has been started
        /// </summary>
        private void IndibidGameStart()
        {
            IBGameStartInfo iBGameStartInfo = new IBGameStartInfo();
            IBSdkEvents.ExecuteEvent<IBGameStartInfo>(IBEvents.k_OnGameStarted, iBGameStartInfo);
        }

        /// <summary>
        /// Initiates the shader pre-loading process by progressively warming up all tracked shaders and variants.
        /// Displays the loading screen and updates progress using the LoadingViewController.
        /// </summary>
        private void PreLoadingShader()
        {
            if (shaderVariantCollection == null)
            {
                Debug.LogError("ShaderVariantCollection is null. Ensure it is properly assigned.");
                return;
            }

            if (shaderVariantCollection.isWarmedUp)
            {
                Debug.Log("ShaderVariantCollection is already warmed up.");
                // return;
            }

            Debug.Log($"Shader Variant Count: {shaderVariantCollection.variantCount}");


            var loadingVC = UIManager.s_Instance.GetViewController("LoadingViewController");
            if (loadingVC == null)
            {
                Debug.LogError("LoadingViewController could not be found. Ensure it is registered in the UIManager.");
                return;
            }

            StartCoroutine(WarmUpShaders(loadingVC));
        }
        int GetActiveChildCount(GameObject parent)
        {
            int activeCount = 0;

            foreach (Transform child in parent.transform)
            {
                if (child.gameObject.activeSelf) // Check if the child GameObject is active
                {
                    activeCount++;
                }
            }

            return activeCount;
        }
        MethodInfo methodInfo;
        private IEnumerator WarmUpShaders(ViewController loadingVC)
        {
            Debug.Log("Starting shader warm-up...");
            float startTime = Time.time;
            methodInfo ??= loadingVC.GetType().GetMethod("FillLoader");

            if (methodInfo == null)
            {
                Debug.LogError("FillLoader method not found in LoadingViewController. Shader warm-up will proceed without UI updates.");
            }

            // Secondary progress values
            int secondaryMaxValue = 4; // Maximum value for secondary progress
            int secondaryCurrentValue = 0; // Initial value for secondary progress

            // Weights for combining progress
            float shaderProgressWeight = 0.6f; // Weight for shader progress
            float secondaryProgressWeight = 0.4f; // Weight for secondary progress

            while (!shaderVariantCollection.WarmUpProgressively(variantsPerCall) || secondaryCurrentValue < secondaryMaxValue)
            {
                // Calculate shader progress
                float shaderProgress = (float)shaderVariantCollection.warmedUpVariantCount / shaderVariantCollection.variantCount;

                // Calculate secondary progress
                float secondaryProgress = (float)secondaryCurrentValue / secondaryMaxValue;
                // Combined progress
                float combinedProgress = (shaderProgress * shaderProgressWeight) + (secondaryProgress * secondaryProgressWeight);

                // Update UI with progress
                float elapsedTime = Time.time - startTime;
                if (methodInfo != null)
                {
                    try
                    {
                        string progressText = $"{Mathf.CeilToInt(combinedProgress * 100)}%";
                        methodInfo.Invoke(loadingVC, new object[] { combinedProgress, progressText, elapsedTime.ToString("F2") });
                    }
                    catch (Exception ex)
                    {
                        Debug.LogError($"Failed to invoke FillLoader: {ex.Message}");
                    }
                }

                Debug.Log($"Combined Progress: {Mathf.CeilToInt(combinedProgress * 100)}% | Shader Progress: {Mathf.CeilToInt(shaderProgress * 100)}% | Secondary Progress: {Mathf.CeilToInt(secondaryProgress * 100)}%");

                // // Increment secondary progress (example logic, replace with actual logic if needed)
                if (shaderVariantCollection.isWarmedUp) // Ensure shader progress is complete before incrementing secondary progress
                {
                    secondaryCurrentValue = LevelGenerator.instance.segments.Count;
                    // secondaryCurrentValue = Mathf.Min(secondaryCurrentValue + 1, secondaryMaxValue);
                }


                yield return new WaitForSeconds(0.1f); // Add a small delay for better frame control
            }

            // Ensure progress reaches 100% once both tasks are complete
            if (secondaryCurrentValue == secondaryMaxValue && shaderVariantCollection.isWarmedUp)
            {
                Debug.Log("All progress complete.");
                float combinedProgress = 1.0f; // Force final progress to 100%
                methodInfo?.Invoke(loadingVC, new object[] { combinedProgress, "100%", (Time.time - startTime).ToString("F2") });
            }

            yield return new WaitUntil(() => isLevelGenerated);
            m_DefaultUI.gameObject.SetActive(false);

            Debug.Log("Shader warm-up and secondary progress complete.");

        }




        private void OnEnable()
        {
            GSEventHandler.RegisterEvent<int, int>(GameEvents.k_OnCharacterSelected, OnCharacterSelected);
            IBSdkEvents.RegisterEvent<IBGameStartInfo>(IBEvents.k_OnGameStarted, OnGameStarted);
        }
        private void OnDisable()
        {
            GSEventHandler.UnregisterEvent<int, int>(GameEvents.k_OnCharacterSelected, OnCharacterSelected);
            IBSdkEvents.UnregisterEvent<IBGameStartInfo>(IBEvents.k_OnGameStarted, OnGameStarted);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="info"></param>
        private void OnGameStarted(IBGameStartInfo info)
        {

        }

        private void OnDestroy()
        {
            if (s_Instance == this)
                s_Instance = null;
        }

        private void Update()
        {
            UpdateSpeedBasedOnDistance();


            // Detect when the 'R' key is pressed to restart the game
            if (Input.GetKeyDown(KeyCode.I))
            {
                m_LaneRunner.GetComponent<PlayerStateManager>().PlayerStateData.isImmortal = true;
            }

            // Detect when the 'R' key is pressed to restart the game
            if (Input.GetKeyDown(KeyCode.O))
            {
                m_LaneRunner.GetComponent<PlayerStateManager>().PlayerStateData.isImmortal = false;
            }
        }

        #endregion

        #region Initialization

        private void InitializeManagers()
        {
            m_UIManager = FindOrCreateManager<UIManager>();
            m_InputSystem = FindOrCreateManager<InputSystem>();
            m_PlayerGameStateManager = FindOrCreateManager<PlayerGameStateManager>();
            m_EventHandler = FindOrCreateManager<GSEventHandler>();
        }

        private T FindOrCreateManager<T>() where T : MonoBehaviour
        {
            T manager = FindObjectOfType<T>();
            if (manager == null)
            {
                GameObject managerObject = new GameObject(typeof(T).Name);
                manager = managerObject.AddComponent<T>();
                RegisterManager(manager);
            }
            return manager;
        }

        private void RegisterManager(MonoBehaviour manager)
        {
            if (manager is UIManager uiManager) m_UIManager = uiManager;
            else if (manager is InputSystem inputSystem) m_InputSystem = inputSystem;
            else if (manager is PlayerGameStateManager playerManager) m_PlayerGameStateManager = playerManager;
            else if (manager is GSEventHandler handler) m_EventHandler = handler;
        }

        private void InstantiateScenePrefabs()
        {
            if (m_SceneSettings == null)
            {
                Debug.LogWarning("SceneSettings is not assigned.");
                return;
            }

            foreach (var prefab in m_SceneSettings.PrefabsToInstantiate)
            {
                if (prefab != null)
                {
                    Instantiate(prefab).name = prefab.name;
                }
                else
                {
                    Debug.LogWarning("Prefab in SceneSettings is null.");
                }
            }
        }

        #endregion

        #region Game Flow

        private void GenerateTileSequence()
        {
            m_ListOfDifficulty.Clear();
            string seed = SetSeed();
            Generator tileSequenceGenerator = new Generator(seed);
            m_ListOfDifficulty = (List<Difficulty>)tileSequenceGenerator.GenerateSequence();
        }
        private string SetSeed()
        {
            DateTime currentDateTime = DateTime.Now;
            string seed = GetCurrentDifficultySettings().m_MasterSeedValue[0] + currentDateTime.ToString("dd/MM/yy").Replace("-", "").Replace("/", "");
            Debug.Log("Current Date###" + seed);
            return seed;
        }

        public void StartLevel()
        {
            // ShowLoading();

            GSEventHandler.ExecuteEvent(GameEvents.k_OnGameModeChanged, GetGameDataModel().gameMode);
            // LevelGenerator.instance.StartGeneration(LevelGeneratingCompleted);
        }



        public void Restart(Action onRestart)
        {
            OnRestart = onRestart;
            LevelGenerator.instance.Restart(OnRestartGame);
            GSEventHandler.ExecuteEvent(GameEvents.k_OnGameModeChanged, GetGameDataModel().gameMode);
            // GSEventHandler.ExecuteEvent(GameEvents.k_OnGameRestart);
            // m_CurrentActivatedTileIndex = 0;
            GameEnd();
            StartCoroutine(WaitForLevelReset());

        }
        private IEnumerator WaitForLevelReset()
        {
            yield return new WaitUntil(() => LevelGenerator.instance.segments.Count == 0);
            PreLoadingShader();
            Debug.Log("_______________  111111  ___________" + LevelGenerator.instance.segments.Count);
        }

        private void OnRestartGame()
        {
            GSEventHandler.ExecuteEvent(GameEvents.k_OnCharacterReady, m_LaneRunner);
            OnRestart?.Invoke();
            Debug.LogError("counter view controller opened______1111______");
            UIManager.s_Instance.OpenViewController(UIConstants.k_GameStartCounterViewController);
            GSEventHandler.ExecuteEvent<Action>(GameEvents.k_OnShowCountDown, OnCountDownFinished);
            GameSessionStarted();

        }

        public void GameEnd()
        {
            Debug.Log("Game End Called!");
            m_CurrentActivatedTileIndex = 0;
            m_LastLoggedDistance = 0;
            LevelGenerator.instance.Clear();
            GSEventHandler.ExecuteEvent(GameEvents.k_OnGameRestart);
        }

        #endregion

        #region Event Handlers

        private void OnCharacterSelected(int index, int gameMode)
        {
            string characterName = ((Character)index).ToString();
            if (Enum.TryParse(characterName, out Character selectedEnumCharacter))
            {
                // m_GameData.gameMode = (GameMode)gameMode;
                if (IBSdk.GameData?.GameInfo?.Mode != null)
                    m_GameData.gameMode = (GameMode)IBSdk.GameData.GameInfo.Mode;
                else
                    m_GameData.gameMode = (GameMode)gameMode;



                if (m_GameData.gameMode == GameMode.Practice)
                {
                    CurrentDifficulty = Difficulty.Practice;
                }
                else
                {
                    CurrentDifficulty = SelectedDifficulty;
                }
                m_GameData = new GameDataModel(m_GameData.gameMode, selectedEnumCharacter);
            }
            GenerateTileSequence();
            PrepareForGame(index);
        }

        private void PrepareForGame(int index)
        {
            m_playerStateManager = m_LaneRunner.GetComponent<PlayerStateManager>();
            m_GameStateManager1 = this.gameObject.GetComponent<GameStateManager>();
            m_playerStateManager.PlayerStateData.m_PlayerAnimator = m_LaneRunner.transform.GetChild(index).GetComponent<Animator>();
            m_playerStateManager.StartStateMachine();
            m_GameStateManager.StartStateMachine();

            GSEventHandler.ExecuteEvent(GameEvents.k_OnCharacterReady, m_LaneRunner);
//            Debug.LogError("counter view controller opened______2222______");

            UIManager.s_Instance.OpenViewController(UIConstants.k_GameStartCounterViewController);
            GSEventHandler.ExecuteEvent<Action>(GameEvents.k_OnShowCountDown, OnCountDownFinished);
            GSEventHandler.ExecuteEvent(GameEvents.k_OnGameStartView);
            GameSessionStarted();
        }

        /// <summary>
        /// Game Session Started  event fired
        /// </summary>
        private void GameSessionStarted()
        {
            IBGameSessionStartInfo iBGameSessionStartInfo = new IBGameSessionStartInfo();
            IBSdkEvents.ExecuteEvent<IBGameSessionStartInfo>(IBEvents.k_OnGameSessionStarted, iBGameSessionStartInfo);
        }

        private void OnCountDownFinished()
        {
            UIManager.s_Instance.OpenViewController(UIConstants.k_RootViewController);
            GSEventHandler.ExecuteEvent(GameEvents.k_OnCountDownFinished); // call this on first time start and restart
        }

        public void OnGameModeSelected(GameMode selectedMode)
        {
            if (m_GameData == null)
            {
                m_GameData = new GameDataModel(selectedMode, Character.Character1);
            }
            else
            {

                m_GameData.gameMode = selectedMode;
            }

        }

        #endregion

        #region Utilities

        public Difficulty IncrementCurrentTile()
        {
            if (m_CurrentActivatedTileIndex >= m_ListOfDifficulty.Count)
            {
                m_CurrentActivatedTileIndex = 0;
            }
            Difficulty difficulty = m_ListOfDifficulty[m_CurrentActivatedTileIndex];
            m_CurrentActivatedTileIndex++;
            return difficulty;
        }
        public int GetCurrentTileIndex()
        {
            return m_CurrentActivatedTileIndex;
        }
        private void UpdateSpeedBasedOnDistance()
        {
            float distanceTraveled = PlayerGameStateManager.s_Instance.m_CurrentGameState.m_DistanceTravelled;
            float currentSpeed = GetSpeed();
            var difficultySettings = GetCurrentDifficultySettings();
            float maxSpeed = difficultySettings.m_MaxSpeed;

            // Gradually update speed if distance threshold is reached and speed is below max
            if (distanceTraveled - m_LastLoggedDistance > difficultySettings.m_SectorSize && currentSpeed < maxSpeed)
            {
                m_LastLoggedDistance = distanceTraveled;
                float newSpeed = currentSpeed + difficultySettings.m_PlayerAccelerationEverySector;
                SetSpeed(newSpeed);

                // Gradually change the JogSpeed based on speed progression
                float progress = Mathf.InverseLerp(0f, maxSpeed, newSpeed); // Calculate the progress from 0 to maxSpeed
                float newJogSpeed = Mathf.Lerp(1f, 1.3f, progress); // Smoothly transition from 1 to 1.3 based on progress

                // Update the Animator's JogSpeed parameter with the calculated float value
                m_playerStateManager.PlayerStateData.m_PlayerAnimator.SetFloat("JogSpeed", newJogSpeed);
            }
        }

        public GameConfig GetCurrentDifficultySettings()
        {
            return m_GameMasterConfig.m_GameConfigMappings.Find(config => config.m_Difficulty == CurrentDifficulty).m_GameConfig;
        }

        public List<GameConfigInfo> GetAllDifficultySettings()
        {
            return m_GameMasterConfig.m_GameConfigMappings;
        }

        public T GetManager<T>() where T : MonoBehaviour
        {
            if (typeof(T) == typeof(UIManager)) return m_UIManager as T;
            if (typeof(T) == typeof(InputSystem)) return m_InputSystem as T;
            if (typeof(T) == typeof(PlayerGameStateManager)) return m_PlayerGameStateManager as T;
            if (typeof(T) == typeof(GSEventHandler)) return m_EventHandler as T;
            Debug.LogError($"No manager found of type: {typeof(T).Name}");
            return null;
        }

        public void GetCharacterSelectionReferences(ref GameObject[] characters, ref Transform centerPosition)
        {
            for (int i = 0; i < characters.Length; i++)
            {
                characters[i] = m_LaneRunner.transform.GetChild(i).gameObject;
            }
            centerPosition = m_LaneRunner.transform.GetChild(4);
        }

        public void SetSpeed(float speed)
        {
            m_LaneRunner.followSpeed = speed;
            Debug.Log("Setting speed  ________________" + m_LaneRunner.followSpeed);
        }

        public float GetSpeed()
        {
            return m_LaneRunner.followSpeed;
        }

        public GameDataModel GetGameDataModel()
        {
            return m_GameData;
        }


        public void GamePause()
        {
            UIManager.s_Instance.OpenViewController(UIConstants.k_PauseViewController);
            Time.timeScale = 0f;
        }

        #endregion


        // private void ShowLoading()
        // {
        //     // Open the LoadingViewController by string key
        //     var loadingVC = UIManager.s_Instance.GetViewController("LoadingViewController");

        //     if (loadingVC != null)
        //     {
        //         // Use reflection to access StartLoading method or cast as ViewController
        //         loadingVC.Open(); // You can call the Open method from ViewController

        //         // Invoke the loading process
        //         StartLoadingProcess(loadingVC);
        //     }
        // }

        // private void StartLoadingProcess(ViewController loadingVC)
        // {
        //     // Check if the ViewController has the specific method we want to invoke
        //     var methodInfo = loadingVC.GetType().GetMethod("StartLoading");

        //     if (methodInfo != null)
        //     {
        //         // Define the callback for fade-in complete
        //         Action onFadeInComplete = () =>
        //         {
        //             LevelGenerator.instance.StartGeneration(LevelGeneratingCompleted);
        //             Debug.Log("Fade-in Complete! Now perform additional game actions.");
        //             // Here you can decide when to call the fade-out
        //         };

        //         // Define the callback for fade-out complete
        //         Action onFadeOutComplete = () =>
        //         {
        //             Debug.Log("Fade-out Complete!");
        //         };

        //         // Call StartLoading via reflection with parameters
        //         methodInfo.Invoke(loadingVC, new object[] { 1f, onFadeInComplete, onFadeOutComplete, false });
        //     }
        // }

        public void ShowLoading(Action onFadeInComplete, Action onFadeOutComplete)
        {
            // Open the LoadingViewController by string key
            var loadingVC = UIManager.s_Instance.GetViewController("LoadingViewController");

            if (loadingVC != null)
            {
                // Use reflection to access StartLoading method or cast as ViewController
                loadingVC.Open(); // You can call the Open method from ViewController

                // Invoke the loading process
                StartLoadingProcess(loadingVC, onFadeInComplete, onFadeOutComplete);
            }
        }

        private void StartLoadingProcess(ViewController loadingVC, Action onFadeInComplete, Action onFadeOutComplete)
        {
            // Check if the ViewController has the specific method we want to invoke
            var methodInfo = loadingVC.GetType().GetMethod("StartLoading");

            if (methodInfo != null)
            {
                // Call StartLoading via reflection with parameters
                methodInfo.Invoke(loadingVC, new object[] { 1f, onFadeInComplete, onFadeOutComplete, true });
            }
        }

        // Method called when level generation completes
        bool isLevelGenerated = false;
        public void LevelGeneratingCompleted()
        {
            Debug.Log("Level Generation Completed");
            // Perform additional logic, like opening the character selection view or triggering game events
            GSEventHandler.ExecuteEvent(GameEvents.k_OnCharacterSelectionView);
            TriggersFadeOut();
            isLevelGenerated = true;
            UIManager.s_Instance.OpenViewController(UIConstants.k_CharacterSelectionViewController);
            GSEventHandler.ExecuteEvent(GameEvents.k_OnCharacterUIUpdate);
        }

        private void TriggersFadeOut()
        {
            // Get the LoadingViewController as a ViewController
            var loadingVC = UIManager.s_Instance.GetViewController("LoadingViewController");

            if (loadingVC != null)
            {
                // Use reflection to access TriggerFadeOut method
                var methodInfo = loadingVC.GetType().GetMethod("TriggerFadeOut");

                if (methodInfo != null)
                {
                    // Call TriggerFadeOut via reflection
                    methodInfo.Invoke(loadingVC, null);
                }
            }
        }

    }
}
