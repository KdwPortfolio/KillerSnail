using UnityEngine;

public class SnailKill : MonoBehaviour
{
    [SerializeField] Timer focusTimer = new Timer { setTime = 2f };
    bool isFocusing;
    public bool IsFocusing => isFocusing;
    public bool CanUse(SnailState snailState, bool hasItem)
        => snailState == SnailState.Cracked && hasItem;

    void Update()
    {
        if (!isFocusing)
            return;

        focusTimer.Tick(Time.deltaTime);
        if (focusTimer.isTimerEnd())
        {
            GameManager.instance.KilledSnail();
            isFocusing = false;
        }
    }

    public void StartFocus()
    {
        isFocusing = true;
        focusTimer.Reset();
    }

    public void CancelFocus() => isFocusing = false;
}
