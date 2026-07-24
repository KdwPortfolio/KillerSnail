using UnityEngine;

public class PlayerController : MonoBehaviour
{
    [SerializeField] float fatigue;
    float maxFatigue = 100f;
    float minSleepTimeForRecovery = 3f;
    float maxSleepTime = 15f;

    Timer sleepTimer = new Timer { setTime = 5f };

    Rigidbody rb;

    float currentSleepTime = 0f;
    float moveSpeed = 10f;
    float x, z;

    bool isSleeping;
    public bool isExhausted => fatigue >= maxFatigue;

    void Start()
    {
        rb = GetComponent<Rigidbody>();
    }

    void Update()
    {
        Move();

        if (isSleeping)
        {
            Sleep();
        }
    }

    void Move()
    {
        if (isExhausted || isSleeping)
            return;

        x = Input.GetAxis("Horizontal");
        z = Input.GetAxis("Vertical");

        Vector3 velocity = new Vector3(x, 0, z) * moveSpeed;
        rb.velocity = velocity;
    }

    void Sleep()
    {
        currentSleepTime += Time.deltaTime;
        sleepTimer.Tick(Time.deltaTime);
        // 시간 배율 적용 코드
    }

    void WakeUp()
    {
        if (currentSleepTime >= minSleepTimeForRecovery)
        {
            float recoverRatio = Mathf.Clamp01(currentSleepTime - minSleepTimeForRecovery) / (maxSleepTime / minSleepTimeForRecovery);
            fatigue = Mathf.Lerp(fatigue, 0f, recoverRatio);
        }

        isSleeping = false;
        sleepTimer.Reset();
    }
}
