using System.Collections;
using System.Collections.Generic;
using System.Linq;
using com.indibid.runner.Core;
using UnityEngine;
using UnityEngine.Events;

public sealed class PSControlSystemManager : MonoBehaviour
{
    private static PSControlSystemManager m_Instance;

#if UNITY_EDITOR
    public bool m_ForceControls;
    public PSControl.ControlSystem m_ForcedControlSystem = PSControl.ControlSystem.Keyboard;
#endif

    [SerializeField]
    private PSControlScheme m_LaunchWithControlScheme;

    private HashSet<PSControl> m_AllControls;
    private Dictionary<string, PSControl> m_ControlsMap = new Dictionary<string, PSControl>();

    private PSControlScheme m_CurrentControlScheme;
    private static PSControlScheme CurrentControlScheme
    {
        get => m_Instance.m_CurrentControlScheme;
        set => m_Instance.m_CurrentControlScheme = value;
    }

    #region Actions

    public static UnityAction<PSControlScheme> OnControlSchemeChanged;

    #endregion

    private void Awake()
    {
        InitAsSingleton();
        UCCAwake();
    }

    private void Start()
    {
        InitializeControls();
    }

    private void InitAsSingleton()
    {
        if (m_Instance == null)
        {
            m_Instance = this;
            // RegisterForTutorialEvents();
        }
        else
        {
            Destroy(gameObject);
        }
    }

    private void InitializeControls()
    {
        m_CurrentControlScheme = m_LaunchWithControlScheme;

        var controls = FindObjectsOfType<PSControl>(true);
        m_AllControls = new HashSet<PSControl>();

        foreach (PSControl control in controls)
        {
            #region UCC Control Registration
            if (control.IncludeInMap)
            {
                if (control is IPSVirtualAxis)
                {
                    RegisterPSControl(((IPSVirtualAxis)control).HorizontalAxisName, control);
                    RegisterPSControl(((IPSVirtualAxis)control).VerticalAxisName, control);
                }
                else
                    RegisterPSControl(control.ControlName, control);
            }

            #endregion

            if (!m_AllControls.Contains(control))
                m_AllControls.Add(control);
            m_LaunchWithControlScheme?.InitControl(control);

#if UNITY_EDITOR
            if (m_Instance.m_ForceControls)
                control.ForceControlSystem(m_ForcedControlSystem);
#endif
        }

        OnControlSchemeChanged?.Invoke(m_CurrentControlScheme);
    }

    private void RegisterForTutorialEvents()
    {
#if PLAYSTARZ_UNITY_MAIN
        PSGameEvents.Tutorial.OnTutorialWillStart += OnTutorialWillStart;
        PSGameEvents.Tutorial.OnTutorialStarted += OnTutorialStarted;
        PSGameEvents.Tutorial.OnTutorialStepCompleted += OnTutorialStepCompleted;
        PSGameEvents.Tutorial.OnTutorialCompleted += OnTutorialCompleted;
#endif
    }

    private static void OnTutorialWillStart(string tutorialName, bool completed)
    {
#if PLAYSTARZ_UNITY_MAIN
        if (tutorialName != PSGameEvents.Tutorial.k_MainTutorial)
            return;

        if (!completed)
            SetAllControlsActive(false, false);
        else
            m_Instance.UnregisterForTutorialEvents();
#endif
    }

    private static void OnTutorialStarted(string tutorialName)
    {

    }

    private static void OnTutorialStepCompleted(string tutorialName, int stepIndex, int nextStepIndex, Dictionary<string, int> stepMetadata, Dictionary<string, int> nextStepMetadata)
    {
#if PLAYSTARZ_UNITY_MAIN
        if (tutorialName != PSGameEvents.Tutorial.k_MainTutorial)
            return;

        if (nextStepMetadata != null && nextStepMetadata.TryGetValue("enable_control", out int index))
        {
            switch(index)
            {
                case 0:
                    SetAxisActive("Mouse X", "Mouse Y", true, false);
                    break;
                case 1:
                    SetControlActive("Jump", true, false);
                    break;
                case 2:
                    SetAxisActive("Horizontal", "Vertical", true, false);
                    break;
                default:
                    break;
            }
        }
#endif
    }

    private static void OnTutorialCompleted(string tutorialName)
    {
#if PLAYSTARZ_UNITY_MAIN
        if (tutorialName != PSGameEvents.Tutorial.k_MainTutorial)
            return;
        SetAllControlsActive(true, false);
        m_Instance.UnregisterForTutorialEvents();
#endif
    }

    private void UnregisterForTutorialEvents()
    {
#if PLAYSTARZ_UNITY_MAIN
        PSGameEvents.Tutorial.OnTutorialWillStart -= OnTutorialWillStart;
        PSGameEvents.Tutorial.OnTutorialStarted -= OnTutorialStarted;
        PSGameEvents.Tutorial.OnTutorialStepCompleted -= OnTutorialStepCompleted;
        PSGameEvents.Tutorial.OnTutorialCompleted -= OnTutorialCompleted;
#endif
    }

    public static void SetAllControlsActive(bool active, bool onlyInteractions = true)
    {
        SetControlsActive(m_Instance?.m_ControlsMap?.Keys?.ToArray(), active, onlyInteractions);
    }

    public static void SetControlActive(string controlName, bool active, bool onlyInteractions = true)
    {
        SetControlsActive(new string[] { controlName }, active, onlyInteractions);
    }

    public static void SetAxisActive(string horzAxisName, string vertAxisName, bool active, bool onlyInteractions = true)
    {
        SetControlsActive(new string[] { horzAxisName, vertAxisName }, active, onlyInteractions);
    }

    public static void SetControlsActive(string[] controlNames, bool active, bool onlyInteractions = true)
    {
        if (m_Instance == null || m_Instance.m_ControlsMap == null)
        {
            Debug.LogError($"Control System Manager: Instance {m_Instance?.gameObject?.name} is null, or ControlsMap {m_Instance?.m_ControlsMap?.ToString()} is null");
            return;
        }

        if (controlNames == null)
            throw new System.ArgumentException("Control names cannot be null");

        foreach (string controlName in controlNames)
        {
            if (m_Instance.m_ControlsMap.TryGetValue(controlName, out PSControl control))
                control?.SetActive(active, onlyInteractions);
            else
                Debug.LogError($"Could not enable/disable control \"{controlName}\" as it does not exist in controls map.");
        }
    }

    public static void SwitchControlScheme(PSControlScheme controlScheme)
    {
        if (m_Instance == null)
        {
            Debug.LogError("Control System Manager is null. Cannot switch control scheme");
            return;
        }

        m_Instance.m_CurrentControlScheme = controlScheme;

        foreach (PSControl control in m_Instance.m_AllControls)
        {
            controlScheme.InitControl(control);
        }

        OnControlSchemeChanged?.Invoke(m_Instance.m_CurrentControlScheme);
    }

    #region UCC Controls Integration

    [SerializeField] private GameObject m_Character;

    public GameObject Character { get { return m_Character; } set { OnAttachCharacter(value); } }

    private GameObject m_GameObject;
    [SerializeField] private GameObject m_CameraGameObject;

    public void UCCAwake()
    {
#if FIRST_PERSON_CONTROLLER || THIRD_PERSON_CONTROLLER || ULTIMATE_CHARACTER_CONTROLLER_MELEE || ULTIMATE_CHARACTER_CONTROLLER_SHOOTER
        m_GameObject = gameObject;
        if (m_Character == null)
        {
            var camera = Opsive.Shared.Camera.CameraUtility.FindCamera(null);
            if (camera != null)
            {
                m_CameraGameObject = camera.gameObject;
                Opsive.Shared.Events.EventHandler.RegisterEvent<GameObject>(m_CameraGameObject, "OnCameraAttachCharacter", OnAttachCharacter);
            }
        }
        else
        {
            var character = m_Character;
            m_Character = null; // Set the character to null so the assignment will occur.
            OnAttachCharacter(character);
        }
#endif
    }

    private void OnAttachCharacter(GameObject character)
    {
#if FIRST_PERSON_CONTROLLER || THIRD_PERSON_CONTROLLER || ULTIMATE_CHARACTER_CONTROLLER_MELEE || ULTIMATE_CHARACTER_CONTROLLER_SHOOTER
        if (character == m_Character)
        {
            return;
        }

        if (m_Character != null)
        {
            var unityInput = m_Character.GetComponent<PSUCCInputHandler>();
            if (unityInput == null)
            {
                m_GameObject.SetActive(false);
                return;
            }

            unityInput.UnregisterVirtualControlsManager();
        }

        m_Character = character;

        var activateGameObject = false;
        if (character != null)
        {
            var unityInput = m_Character.GetComponent<PSUCCInputHandler>();
            if (unityInput == null)
            {
                Debug.LogError($"Error: The character {m_Character.name} has no UnityInput component.");
                m_GameObject.SetActive(false);
                return;
            }

            // If the virtual controls weren't registered then the virtual input type isn't selected.
            activateGameObject = unityInput.RegisterVirtualControlsManager(this);
        }

        m_GameObject.SetActive(activateGameObject);
#endif
    }

    public void RegisterPSControl(string controlName, PSControl control)
    {
        m_ControlsMap.Add(controlName, control);
    }

    public void UnregisterPSControl(string controlName)
    {
        m_ControlsMap.Remove(controlName);
    }

    public float GetAxis(string axisName)
    {
        PSControl control;
        if (!m_ControlsMap.TryGetValue(axisName, out control))
            return 0;

        if (!control.interactable)
            return 0f;

        return control.GetAxis(axisName);
    }

    public static float GetAxis_S(string axis)
    {
        if (m_Instance == null)
        {
            Debug.LogError("No instance of PSControlsManager found in Scene. Cannot retrieve input without an instance.");
            return 0;
        }

        PSControl control;

        if (m_Instance.m_ControlsMap.TryGetValue(axis, out control))
        {
            if (!control.interactable)
                return 0f;

            return control.GetAxis(axis);
        }

        return 0f;
    }

    //public static Vector2 GetVector(string controlName)

    public static void DisableControlsCanvas()
    {
        m_Instance.transform.root.gameObject.SetActive(false);
    }
    public static void EnableControlsCanvas()
    {
        m_Instance.transform.root.gameObject.SetActive(true);
    }
#if FIRST_PERSON_CONTROLLER || THIRD_PERSON_CONTROLLER || ULTIMATE_CHARACTER_CONTROLLER_MELEE || ULTIMATE_CHARACTER_CONTROLLER_SHOOTER
    public bool GetButton(string buttonName, Opsive.Shared.Input.InputBase.ButtonAction action)
    {
        PSControl control;
        if (!m_ControlsMap.TryGetValue(buttonName, out control))
            return false;

        if (!control.interactable)
            return false;

        return control.GetButton(action);
    }
#endif

    public static bool GetButton(string buttonName, PSControl.ButtonAction action)
    {
        if (m_Instance == null)
        {
            Debug.LogError("No instance of PSControlsManager found in Scene. Cannot retrieve input without an instance.");
            return false;
        }
        PSControl control;
        if (!m_Instance.m_ControlsMap.TryGetValue(buttonName, out control))
            return false;

        if (!control.interactable)
            return false;

        return control.GetButton(action);
    }

    public static Vector2 GetInputVector(string controlName)
    {
        if (m_Instance.m_ControlsMap.TryGetValue(controlName, out PSControl control))
        {
            if (control is IPSVectorControl)
                return (control as IPSVectorControl).GetInputVector();

            Debug.LogError($"Control {controlName} is not an IPSVectorControl!");
            return Vector2.zero;
        }
        Debug.LogError($"Control {controlName} not found!");
        return Vector2.zero;
    }

    private void OnDisable()
    {
        //m_ControlsMap.Clear();
    }

    private void OnDestroy()
    {
#if FIRST_PERSON_CONTROLLER || THIRD_PERSON_CONTROLLER || ULTIMATE_CHARACTER_CONTROLLER_MELEE || ULTIMATE_CHARACTER_CONTROLLER_SHOOTER
        if (m_CameraGameObject != null)
        {
            Opsive.Shared.Events.EventHandler.UnregisterEvent<GameObject>(m_CameraGameObject, "OnCameraAttachCharacter", OnAttachCharacter);
        }
#endif
    }

    #endregion
}
