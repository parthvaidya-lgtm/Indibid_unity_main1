using UnityEngine;

[CreateAssetMenu(fileName = "PriorityArray", menuName = "ScriptableObjects/PriorityArray", order = 1)]
public class PriorityPattern : ScriptableObject
{
    // Array to store priorities (can hold 15 elements, for example)
    public int[] priorityArray = new int[15];
}