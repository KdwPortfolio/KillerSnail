using UnityEngine;

public class PlayerController : MonoBehaviour
{
    [SerializeField] SleepDistance sleepDistance;
    [SerializeField] Transform snailTransform;
    [SerializeField] KillerSnailController snailController;

    Timer sleepTimer = new Timer { setTime = 5f };

    [SerializeField] float fatigue;
    float maxFatigue = 100f;
    float minSleepTimeForRecovery = 3f;
    float maxSleepTime = 15f; 

    Rigidbody rb;

    float moveSpeed = 5f;
    float x, z;

    [SerializeField] float slowMultiplier = 0.3f;
    bool isSlowed;
    public void SetIsSlowed(bool tf) => isSlowed = tf;

    float currentSleepTime = 0f;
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

        float speed = isSlowed ? moveSpeed * slowMultiplier : moveSpeed;
        Vector3 velocity = new Vector3(x, 0, z) * speed;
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
