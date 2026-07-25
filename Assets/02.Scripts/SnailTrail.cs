using UnityEngine;

public class SnailTrail : MonoBehaviour
{
    Timer activeTimer = new Timer { setTime = 120f };
    bool isActive;

    void Update()
    {
        if (!isActive)
            return;

        activeTimer.Tick(Time.deltaTime);
        if (activeTimer.isTimerEnd())
        {
            gameObject.SetActive(false);
            isActive = false;
        }
    }

    public void Activate(Vector3 pos)
    {
        transform.position = pos;
        gameObject.SetActive(true);
        activeTimer.Reset();
        isActive = true;
    }

    void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            other.GetComponent<PlayerController>().SetIsSlowed(true);
        }
    }

    void OnTriggerExit(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            other.GetComponent<PlayerController>().SetIsSlowed(false);
        }
    }
}
