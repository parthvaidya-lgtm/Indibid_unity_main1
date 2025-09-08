using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.EventSystems;

public class PSButton : PSControl
{
    [SerializeField]
    protected KeyCode keyCode = KeyCode.None;

    protected bool m_Pressed;
    protected int m_Frame;

    public enum ControlState
    {
        Down,
        Up
    }

    protected override bool ValidTouch(Touch touch)
    {
        return true;
    }

    public override void OnPointerDown(PointerEventData eventData)
    {
        if (controlSystem != ControlSystem.Pointer)
            return;
        base.OnPointerDown(eventData);
        SetPressed(true);
    }

    public override void OnPointerUp(PointerEventData eventData)
    {
        if (controlSystem != ControlSystem.Pointer)
            return;
        base.OnPointerUp(eventData);
        SetPressed(false);
    }

    protected override void ProcessKeyboardInput()
    {
        base.ProcessKeyboardInput();
        if (Input.GetKeyDown(keyCode))
            SetPressed(true);
        if (Input.GetKeyUp(keyCode))
            SetPressed(false);

    }

    protected override void ResetKeyboardControls()
    {
        SetPressed(false);
    }

    protected virtual void SetPressed(bool pressed)
    {
        if (m_Pressed == pressed)
            return;
        m_Pressed = pressed;
        m_Frame = Time.frameCount;
    }

    #region UCC Controls Integration

    public override bool GetButton(ButtonAction action)
    {
        if (action == ButtonAction.GetButton)
            return m_Pressed;

        if (Time.frameCount - m_Frame > 0 && controlSystem == ControlSystem.Pointer)
            return false;

        return action == ButtonAction.GetButtonDown ? m_Pressed : !m_Pressed;
    }

    #endregion
}
