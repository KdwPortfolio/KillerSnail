using UnityEngine;

[System.Serializable]
public class Timer
{
    public float setTime;
    float currentTime;

    public void Reset() => currentTime = 0f;
    public void Tick(float deltaTime) => currentTime += deltaTime;
    public bool isTimerEnd() => currentTime >= setTime;
    public float Progress01() => Mathf.Clamp01(currentTime / setTime);
}
