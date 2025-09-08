using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class DisableOnStart : MonoBehaviour
{
    private void Awake()
    {
        Camera.main.Render(); // Force GPU rendering
        this.gameObject.SetActive(false);
    }
    private void OnDisable()
    {
        Debug.Log(this.gameObject.name);
    }
}
