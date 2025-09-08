using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;

public class DragDetector : PSControl, IPSVectorControl
{
    [SerializeField]
    protected string m_HorizontalAxisName;
    [SerializeField]
    protected string m_VerticalAxisName;

    public string HorizontalAxisName => m_HorizontalAxisName;
    public string VerticalAxisName => m_VerticalAxisName;

    protected Vector2 m_InputVector = Vector2.zero;

    protected bool _canDrag = false;
    

    protected override bool ValidTouch(Touch touch)
    {
        return true;
    }

    protected override bool IsPointerOverUIObject(Touch touch)
    {
        PointerEventData eventDataCurrentPosition = new PointerEventData(EventSystem.current);
        eventDataCurrentPosition.position = new Vector2(touch.position.x, touch.position.y);
        List<RaycastResult> results = new List<RaycastResult>();
        EventSystem.current.RaycastAll(eventDataCurrentPosition, results);
        return results.Count > 0;
    }

    protected override void TouchesEnded(params Touch[] touches)
    {
        ResetInputVector();
    }

    protected override void TouchesCanceled(params Touch[] touches)
    {
        ResetInputVector();
    }

    protected override void TouchesMoved(params Touch[] touches)
    {
        var touch = System.Array.Find(touches, t => t.fingerId == m_FingerID);
        UpdateInputVector(touch);
    }

    protected override void TouchesStationary(params Touch[] touches)
    {
        var touch = System.Array.Find(touches, t => t.fingerId == m_FingerID);
        UpdateInputVector(touch);
    }

    protected virtual void UpdateInputVector(Touch touch)
    {
        if(_canDrag)
        {
            m_InputVector = touch.deltaPosition;
            return;
        }
        m_InputVector = Vector2.zero;
    }

    protected override void TouchesBegan(params Touch[] touches)
    {
        foreach (Touch touch in touches)
        {
            if (ValidTouch(touch))
            {
                _canDrag = true;
                m_FingerID = touch.fingerId;
            }
        }
    }

    protected override void OnUpdate()
    {
        base.OnUpdate();
    }

    protected virtual void CalculateInputVector()
    {
        m_InputVector = new Vector2(Input.GetAxis(m_HorizontalAxisName), Input.GetAxis(m_VerticalAxisName));
    }

    protected virtual void ResetInputVector()
    {
        _canDrag = false;
        m_FingerID = -1;
        m_InputVector = Vector2.zero;
    }

    public Vector2 GetInputVector()
    {
        if (!_canDrag || !interactable)
            return Vector2.zero;

        return m_InputVector;
    }
}
