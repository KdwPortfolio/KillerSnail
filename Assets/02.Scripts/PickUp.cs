using UnityEngine;

public class PickUp : MonoBehaviour
{
    [SerializeField] ItemType item;
    [SerializeField] Timer holdTimer = new Timer { setTime = 1f };

    Inventory playerInventory;

    bool isPlayerNear;
    bool isHolding;

    void Update()
    {
        if (!isPlayerNear)
            return;

        if (Input.GetKey(KeyCode.E))
        {
            if (!isHolding)
            {
                holdTimer.Reset();
                isHolding = true;
            }

            holdTimer.Tick(Time.deltaTime);

            if (holdTimer.isTimerEnd())
            {
                TryPickUp();
            }
            
        }
        else
        {
            isHolding = false;
        }
    }

    void TryPickUp()
    {
        bool isSuccess = playerInventory.ItemAdd(item);
        if (isSuccess)
        {
            gameObject.SetActive(false);
        }
        isHolding = false;
    }

    void OnTriggerEnter(Collider other)
    {
        if (!other.CompareTag("Player")) return;

        isPlayerNear = true;
        playerInventory = other.GetComponent<Inventory>();
    }

    void OnTriggerExit(Collider other)
    {
        if (!other.CompareTag("Player")) return;

        isPlayerNear = false;
        isHolding = false;
    }
}
