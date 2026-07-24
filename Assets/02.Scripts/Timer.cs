using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[System.Serializable]
public class Timer : MonoBehaviour
{
    public float setTime;
    float currentTime;

    public void Reset() => currentTime = 0f;
    public void Tick(float time) => currentTime += time;
    public bool isTimerEnd() => currentTime >= setTime;
    public float Progress01() => Mathf.Clamp01(currentTime / setTime);
}
