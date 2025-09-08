using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.SceneManagement;

public abstract class PSControl : MonoBehaviour, IPointerDownHandler, IPointerUpHandler, IPointerClickHandler, IBeginDragHandler, IDragHandler, IEndDragHandler
{
    public bool interactable = true;

    [SerializeField]
    protected string m_ControlName;
    public virtual string ControlName => m_ControlName;

    public enum ControlSystem
    {
        Input,
        Pointer,
        Keyboard
    }

    /// <summary>
    /// Enum Button Action is ONLY for use when not using
    /// Opsive UCC Control Systems
    /// </summary>
    public enum ButtonAction
    {
        GetButton,
        GetButtonDown,
        GetButtonUp
    }

    [SerializeField]
    protected ControlSystem controlSystem = ControlSystem.Input;
    protected virtual bool CanOverrideControlSystem => true;

    [SerializeField]
    protected bool m_IncludeInMap = true;
    public virtual bool IncludeInMap => m_IncludeInMap;

    protected int m_FingerID = -1;
    protected Vector2 _lastMousePos;

    public Vector2 deltaMouse => new Vector2(Input.mousePosition.x - _lastMousePos.x, Input.mousePosition.y - _lastMousePos.y);

    protected virtual bool IsPointerOverUIObject(Touch touch)
    {
        return IsPointerOverUIObject(touch.position);
    }

    protected virtual bool IsPointerOverUIObject(Vector2 pos)
    {
        PointerEventData eventDataCurrentPosition = new PointerEventData(EventSystem.current);
        eventDataCurrentPosition.position = new Vector2(pos.x, pos.y);
        List<RaycastResult> results = new List<RaycastResult>();
        EventSystem.current.RaycastAll(eventDataCurrentPosition, results);
        return results.Count > 0 && System.Array.FindAll(results.ToArray(), item => item.gameObject == gameObject).Length == 0;
    }

    protected virtual Touch SimulatedTouch(Vector2 position, TouchPhase phase, int fingerId = 0, float deltaTime = 0)
    {
        Touch touch = new Touch();
        touch.position = position;
        touch.phase = phase;
        touch.fingerId = fingerId;
        touch.deltaPosition = phase == TouchPhase.Began ? Vector2.zero : deltaMouse;
        touch.deltaTime = phase == TouchPhase.Began ? 0 : deltaTime;

        return touch;
    }

    private void Awake()
    {
        OnAwake();
    }

    private void OnEnable()
    {
        OnOnEnable();
    }

    private void OnDisable()
    {
        OnOnDisable();
    }

    private void Start()
    {
        OnStart();
        SceneManager.sceneUnloaded += OnSceneUnloaded;
    }

    private void OnSceneUnloaded(Scene unloadedScene)
    {
        ResetControls();
    }

    protected void ResetControls()
    {
        switch (controlSystem)
        {
            case ControlSystem.Input:
                ResetInputControls();
                break;
            case ControlSystem.Pointer:
                ResetPointerControls();
                break;
            case ControlSystem.Keyboard:
                ResetKeyboardControls();
                break;
        }

    }

    protected void ResetInputControls()
    {
        Touch touch = new Touch();
        touch = SimulatedTouch(Input.mousePosition, TouchPhase.Ended, deltaTime: Time.deltaTime);
        ProcessTouchesFor(touch.phase, touch);
    }

    protected void ResetPointerControls()
    {
        OnPointerUp(new PointerEventData(EventSystem.current));
    }

    protected virtual void ResetKeyboardControls()
    {

    }


    private void Update()
    {
        OnUpdate();
    }

    private void FixedUpdate()
    {
        OnFixedUpdate();
    }

    private void LateUpdate()
    {
        OnLateUpdate();
    }

    private void OnDestroy()
    {
        OnOnDestroy();
    }

    protected Vector2 GetKeyInput()
    {
        float X = Input.GetAxisRaw("Horizontal");
        float Y = Input.GetAxisRaw("Vertical");

        return new Vector2(X, Y);
    }

    protected virtual void ProcessKeyboardInput() { }

    protected void ProcessInputs()
    {
        Touch touch = new Touch();

#if UNITY_EDITOR || UNITY_STANDALONE
        if (Input.GetMouseButtonDown(0))
        {
            touch = SimulatedTouch(Input.mousePosition, TouchPhase.Began);
            ProcessTouchesFor(touch.phase, touch);
        }
        else if (Input.GetMouseButton(0))
        {
            touch = SimulatedTouch(Input.mousePosition, TouchPhase.Moved, deltaTime: Time.deltaTime);
            ProcessTouchesFor(touch.phase, touch);
        }
        else if (Input.GetMouseButtonUp(0))
        {
            touch = SimulatedTouch(Input.mousePosition, TouchPhase.Ended, deltaTime: Time.deltaTime);
            ProcessTouchesFor(touch.phase, touch);
        }

        _lastMousePos = Input.mousePosition;

#elif UNITY_ANDROID || UNITY_IOS || UNITY_IPHONE
        if (m_FingerID == -1)
        {
            var touches = System.Array.FindAll(Input.touches, t => t.phase == TouchPhase.Began);
            ProcessTouchesFor(TouchPhase.Began, touches);
        }
        else
        {
            touch = System.Array.Find(Input.touches, t => t.fingerId == m_FingerID);
            ProcessTouchesFor(touch.phase, touch);
        }
#endif
    }

    protected void ProcessTouchesFor(TouchPhase phase, params Touch[] touches)
    {
        if (touches.Length == 0)
            return;

        switch (phase)
        {
            case TouchPhase.Began:
                TouchesBegan(touches);
                break;
            case TouchPhase.Moved:
                TouchesMoved(touches);
                break;
            case TouchPhase.Ended:
                TouchesEnded(touches);
                break;
            case TouchPhase.Canceled:
                TouchesCanceled(touches);
                break;
            case TouchPhase.Stationary:
                TouchesStationary(touches);
                break;
            default:
                Debug.LogError("No handler for touch phase " + phase + " implemented.");
                break;
        }
    }

    protected abstract bool ValidTouch(Touch touch);

    protected virtual void TouchesBegan(params Touch[] touches)
    {

    }

    protected virtual void TouchesMoved(params Touch[] touches)
    {

    }

    protected virtual void TouchesEnded(params Touch[] touches)
    {
        m_FingerID = -1;
    }

    protected virtual void TouchesCanceled(params Touch[] touches)
    {
        m_FingerID = -1;
    }

    protected virtual void TouchesStationary(params Touch[] touches)
    {

    }

    public void ForceControlSystem(ControlSystem forcedControlSystem)
    {
#if UNITY_EDITOR
        if (CanOverrideControlSystem)
            this.controlSystem = forcedControlSystem;
#endif
    }

    #region Pointer Events

    public virtual void OnPointerDown(PointerEventData eventData)
    {
        if (eventData == null)
            throw new System.ArgumentNullException(nameof(eventData));
    }

    public virtual void OnPointerUp(PointerEventData eventData)
    {
        if (eventData == null)
            throw new System.ArgumentNullException(nameof(eventData));
    }

    public virtual void OnPointerClick(PointerEventData eventData)
    {
        if (eventData == null)
            throw new System.ArgumentNullException(nameof(eventData));
    }

    public virtual void OnBeginDrag(PointerEventData eventData)
    {
        if (eventData == null)
            throw new System.ArgumentNullException(nameof(eventData));
    }

    public virtual void OnEndDrag(PointerEventData eventData)
    {
        if (eventData == null)
            throw new System.ArgumentNullException(nameof(eventData));
    }

    public virtual void OnDrag(PointerEventData eventData)
    {
        if (eventData == null)
            throw new System.ArgumentNullException(nameof(eventData));
    }

    #endregion

    #region Lifecycle Events

    protected virtual void OnAwake() { }

    protected virtual void OnStart() { }

    protected virtual void OnOnEnable() { }

    protected virtual void OnOnDisable() { }

    protected virtual void OnUpdate()
    {
        if (!interactable)
            return;
        if (controlSystem == ControlSystem.Input)
            ProcessInputs();
        else if (controlSystem == ControlSystem.Keyboard)
            ProcessKeyboardInput();
    }

    protected virtual void OnFixedUpdate() { }

    protected virtual void OnLateUpdate() { }

    protected virtual void OnOnDestroy() { }

    #endregion

    #region Control Management

    public virtual void Enable()
    {
        enabled = true;
        interactable = true;
    }

    protected virtual void Disable()
    {
        enabled = false;
        interactable = false;
    }

    protected virtual void EnableCompletely(int mode = 0)
    {
        gameObject.SetActive(true);
        enabled = true;
        interactable = true;
    }

    public virtual void DisableCompletely(int mode = 0)
    {
        enabled = false;
        interactable = false;
        gameObject.SetActive(false);
    }

    public void SetActive(bool active, bool onlyInteractions)
    {
        if (active)
        {
            if (onlyInteractions)
                Enable();
            else
                EnableCompletely();
        }
        else
        {
            if (onlyInteractions)
                Disable();
            else
                DisableCompletely();
        }

        ResetControls();
    }

    #endregion

    #region UCC Control Integration

    public virtual bool GetButton(ButtonAction action) { return false; }

    public virtual float GetAxis(string axisName) { return 0; }

    #endregion

#if FIRST_PERSON_CONTROLLER || THIRD_PERSON_CONTROLLER

    #region UCC Control Integration

    public virtual bool GetButton(Opsive.Shared.Input.InputBase.ButtonAction action)
    {
        switch (action)
        {
            case Opsive.Shared.Input.InputBase.ButtonAction.GetButtonDown:
                return GetButton(ButtonAction.GetButtonDown);
            case Opsive.Shared.Input.InputBase.ButtonAction.GetButton:
                return GetButton(ButtonAction.GetButton);
            case Opsive.Shared.Input.InputBase.ButtonAction.GetButtonUp:
                return GetButton(ButtonAction.GetButtonUp);
            default:
                return false;
        }
    }

    #endregion

#endif
}
