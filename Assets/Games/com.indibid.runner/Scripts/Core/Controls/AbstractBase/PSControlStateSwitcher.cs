using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.EventSystems;

public class PSControlStateSwitcher : MonoBehaviour, IPointerDownHandler, IPointerExitHandler, IPointerUpHandler
{
    [SerializeField]
    protected Image m_ManagedImage;
    [SerializeField]
    protected Sprite m_InactiveSprite;
    [SerializeField]
    protected Sprite m_ActiveSprite;

    [SerializeField]
    protected bool m_DeactivateOnPointerExit = true;

    private void Start()
    {
        if (m_ManagedImage == null)
            m_ManagedImage = GetComponent<Image>();
    }

    public void OnPointerDown(PointerEventData eventData)
    {
        if (eventData == null)
            return;
        SetState(true);
    }

    public void OnPointerExit(PointerEventData eventData)
    {
        if (eventData == null || !m_DeactivateOnPointerExit)
            return;
        SetState(false);
    }

    public void OnPointerUp(PointerEventData eventData)
    {
        if (eventData == null)
            return;
        SetState(false);
    }

    private void SetState(bool active)
    {
        if (m_ManagedImage == null)
            return;

        switch (active)
        {
            case true:
                m_ManagedImage.sprite = m_ActiveSprite != null ? m_ActiveSprite : m_ManagedImage.sprite;
                break;
            case false:
                m_ManagedImage.sprite = m_InactiveSprite != null ? m_InactiveSprite : m_ManagedImage.sprite;
                break;
        }
    }
}
