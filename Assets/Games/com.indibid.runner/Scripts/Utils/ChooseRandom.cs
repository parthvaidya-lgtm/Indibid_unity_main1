using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ChooseRandom : MonoBehaviour
{
    [SerializeField] private GameObject[] Cars;
    void OnEnable()
    {
        int Random = UnityEngine.Random.Range(0, Cars.Length);
        Cars[Random].SetActive(true);
    }
    void OnDisable()
    {
        foreach (GameObject Car in Cars)
        {
            Car.SetActive(false);
        }
    }
}
