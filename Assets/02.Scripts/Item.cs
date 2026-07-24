using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Item : MonoBehaviour
{
    int useCount = 0;
    static readonly float[] resistance = { 1f, 0.6f, 0.3f, 0.1f };

    public float AddResistance()
    {
        int idx = Mathf.Min(useCount, resistance.Length - 1);
        return resistance[idx];
    }

    public void OnUsed() => useCount++;
}
