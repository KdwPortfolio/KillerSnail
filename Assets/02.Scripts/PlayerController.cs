using UnityEngine;

public class PlayerController : MonoBehaviour
{
    [SerializeField] SleepDistance sleepDistance;
    [SerializeField] Item itemPrefab;
    [SerializeField] KillerSnailController snailController;

    SnailKill snailKill;
    Inventory inventory;

    [SerializeField] Transform throwTransform;
    [SerializeField] Transform snailTransform;
    Vector3 lastMoveDirection = Vector3.forward;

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
        snailKill = GetComponent<SnailKill>();
        inventory = GetComponent<Inventory>();
    }

    void Update()
    {
        if (isSleeping)
        {
            Sleep();
            Debug.Log("F로 기상");

            if (Input.GetKeyDown(KeyCode.F))
            {
                WakeUp();
            }
        }
        else
        {
            Move();

            if (isExhausted)
            {
                StartSleep();
            }
        }
    }

    void Move()
    {
        if (isExhausted || isSleeping)
            return;

        x = Input.GetAxis("Horizontal");
        z = Input.GetAxis("Vertical");

        Vector3 inputDir = new Vector3(x, 0, z);
        if (inputDir.sqrMagnitude > 0.01f)
        {
            lastMoveDirection = inputDir.normalized;
            transform.forward = lastMoveDirection;
        }

        float speed = isSlowed ? moveSpeed * slowMultiplier : moveSpeed;
        rb.velocity = inputDir * speed;

        if (Input.GetKeyDown(KeyCode.Mouse0))
        {
            ThrowItem(ItemType.Salt); // 타입은 임시
        }
    }

    void StartSleep()
    {
        isSleeping = true;
        currentSleepTime = 0f;
        rb.velocity = Vector3.zero;

        float distance = Vector3.Distance(transform.position, snailTransform.position);
        sleepDistance.OnSleepBegin(distance);
    }

    void Sleep()
    {
        currentSleepTime += Time.deltaTime;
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
            float recoverRatio = Mathf.Clamp01((currentSleepTime - minSleepTimeForRecovery) / (maxSleepTime - minSleepTimeForRecovery));
            fatigue = Mathf.Lerp(fatigue, 0f, recoverRatio);
        }

        isSleeping = false;
        currentSleepTime = 0f;
        sleepTimer.Reset();
    }

    void ThrowItem(ItemType item)
    {
        if (!inventory.isHaving(item))
            return;

        Item selectedItem = Instantiate(itemPrefab, throwTransform.position, Quaternion.identity);
        selectedItem.Throw(lastMoveDirection, item);
        inventory.ItemUse(item);
    }
}
