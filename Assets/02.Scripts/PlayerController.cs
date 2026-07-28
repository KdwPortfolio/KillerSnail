using UnityEngine;

public class PlayerController : MonoBehaviour
{
    [SerializeField] Item itemPrefab;
    [SerializeField] KillerSnailController snailController;
    SnailKill snailKill;
    Inventory inventory;

    ItemType selectedItem = ItemType.Salt;

    [SerializeField] Transform throwTransform;
    [SerializeField] Transform snailTransform;
    Vector3 lastMoveDirection = Vector3.forward;

    [SerializeField] float fatigue;
    [SerializeField] float fatigueIncreaseRate = 2f;
    float maxFatigue = 100f;
    float minFatigueToSleep = 50f;

    Rigidbody rb;

    float moveSpeed = 5f;
    float x, z;

    [SerializeField] float slowMultiplier = 0.3f;
    bool isSlowed;
    public void SetIsSlowed(bool tf) => isSlowed = tf;

    [SerializeField] float wakeUpCooldown = 5f;
    float wakeUpCooldownTimer = 0f;

    float currentSleepTime = 0f;
    float fullSleepTime = 10f;
    bool isSleeping;

    float killItemRange = 3f;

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
            Debug.Log("F·Î ±â»ó");

            if (Input.GetKeyDown(KeyCode.F))
            {
                WakeUp();
            }
        }
        else
        {
            SelectItem();
            Move();
            AddFatigue();
            KillItem();

            if (snailKill.IsFocusing) return;

            if (wakeUpCooldownTimer > 0f)
            {
                wakeUpCooldownTimer -= Time.deltaTime;
                return;
            }    

            if (isExhausted)
            {
                StartSleep();
            }
            else if (fatigue >= minFatigueToSleep && Input.GetKeyDown(KeyCode.F))
            {
                StartSleep();
            }
        }
    }

    void Move()
    {
        if (isExhausted || isSleeping || snailKill.IsFocusing)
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
            ThrowItem(selectedItem);
        }
    }

    void AddFatigue()
    {
        fatigue += fatigueIncreaseRate * Time.deltaTime;
        fatigue = Mathf.Min(fatigue, maxFatigue);
    }

    void StartSleep()
    {
        isSleeping = true;
        currentSleepTime = 0f;
        rb.velocity = Vector3.zero;
        snailController.SetSleepMultiplier(true);
    }

    void Sleep()
    {
        currentSleepTime += Time.deltaTime;
    }

    public void WakeUp()
    {
        float recoverRatio = Mathf.Clamp01(currentSleepTime / fullSleepTime);
        fatigue = Mathf.Lerp(fatigue, 0f, recoverRatio);

        snailController.SetSleepMultiplier(false);
        isSleeping = false;
        currentSleepTime = 0f;
        wakeUpCooldownTimer = wakeUpCooldown;
    }

    void SelectItem()
    {
        if (Input.GetKeyDown(KeyCode.Alpha1)) selectedItem = ItemType.Salt;
        if (Input.GetKeyDown(KeyCode.Alpha2)) selectedItem = ItemType.Coffee;
        if (Input.GetKeyDown(KeyCode.Alpha3)) selectedItem = ItemType.Alcohol;
    }

    void ThrowItem(ItemType item)
    {
        if (!inventory.isHaving(item))
            return;

        Item selectedItem = Instantiate(itemPrefab, throwTransform.position, Quaternion.identity);
        selectedItem.Throw(lastMoveDirection, item);
        inventory.ItemUse(item);
    }

    void KillItem()
    {
        if (isExhausted || isSleeping || snailKill.IsFocusing)
            return;

        if (Input.GetKeyDown(KeyCode.Return))
        {
            float distance = Vector3.Distance(transform.position, snailTransform.position);
            bool isInRange = distance <= killItemRange;
            bool isHavingItem = inventory.isHaving(ItemType.Kill);

            if (isInRange && snailKill.CanUse(snailController.CurrentState, isHavingItem))
            {
                inventory.ItemUse(ItemType.Kill);
                snailKill.StartFocus();
            }
        }
    }
}
