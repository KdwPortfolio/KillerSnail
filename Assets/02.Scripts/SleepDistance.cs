using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class SleepDistance : MonoBehaviour
{
    [SerializeField] KillerSnailController snailController;

    float snailSpeed = 0f;
    [SerializeField] float sleepTimeMultiplier = 5f;

    float distance = 999f;
    public float CurrentDistance => distance;

    public void OnSleepBegin(float currentDistance)
    {
        distance = currentDistance;
        snailSpeed = snailController.GetSnailSpeed();
    }

    public void Tick(float deltaTime)
    {
        float comingSpeed = snailSpeed * sleepTimeMultiplier;
        distance = Mathf.Max(0f, distance - comingSpeed * deltaTime);
    }

    public Vector3 OnWakeUp(Vector3 playerPos, Vector3 directionToPlayer)
    {
        return playerPos + directionToPlayer.normalized * distance;
    }
}
