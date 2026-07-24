using UnityEngine;

public class PlayerController : MonoBehaviour
{
    [SerializeField] SleepDistance sleepDistance;
    [SerializeField] Transform snailTransform;
    [SerializeField] KillerSnailController snailController;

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

        if (isExhausted && !isSleeping)
        {
            Sleep();

            // 기상 조건
        }

        if (isSleeping)
        {
            Sleep();
            Debug.Log("F로 기상");

            if (Input.GetKeyDown(KeyCode.F))
            {
                WakeUp();
            }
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
        sleepDistance.Tick(Time.deltaTime);

        // 시간 배율 적용 코드

        if (sleepDistance.CurrentDistance <= 0)
        {
            GameManager.instance.GameOver();
        }
    }

    public void WakeUp()
    {
        if (currentSleepTime >= minSleepTimeForRecovery)
        {
            float recoverRatio = Mathf.Clamp01(currentSleepTime - minSleepTimeForRecovery) / (maxSleepTime - minSleepTimeForRecovery);
            fatigue = Mathf.Lerp(fatigue, 0f, recoverRatio);
        }

        isSleeping = false;
        currentSleepTime = 0f;
        sleepTimer.Reset();
    }
}
