using UnityEngine;
using UnityEngine.AI;

public enum SnailState {Normal, Cracked}

public class KillerSnailController : MonoBehaviour
{
    [SerializeField] SnailState snailState = SnailState.Normal;
    Timer recoveryTimer = new Timer { setTime = 30f };

    NavMeshAgent navMeshAgent;
    Transform playerTransform;

    [SerializeField] float normalSpeed = 1f;
    [SerializeField] float crackSpeed = 8f;

    [SerializeField] float shortStun = 5f;
    [SerializeField] float longStun = 15f;
    public float currentStun;

    float destinationUpdateDelay = 0.2f;   
    float updateTimer = 0f;

    bool isWeaponEnabled = true;

    void Awake()
    {
        navMeshAgent = GetComponent<NavMeshAgent>();
        navMeshAgent.enabled = true;
    }

    void Start()
    {
        playerTransform = GameObject.FindGameObjectWithTag("Player").GetComponent<Transform>();
        navMeshAgent.speed = normalSpeed;
        currentStun = shortStun;
    }

    void Update()
    {
        updateTimer -= Time.deltaTime;
        if (updateTimer <= 0f)
        {
            navMeshAgent.SetDestination(playerTransform.position);
            updateTimer = destinationUpdateDelay;
        }

        if (snailState == SnailState.Cracked)
        {
            recoveryTimer.Tick(Time.deltaTime);
            if (recoveryTimer.isTimerEnd()) SetState(SnailState.Normal);
        }
    }

    public void OnSnailDamaged()
    {
        if (snailState == SnailState.Normal)
        {
            SetState(SnailState.Cracked);
            recoveryTimer.Reset();
        }
    }

    void SetState(SnailState state)
    {
        snailState = state;
        navMeshAgent.speed = (state == SnailState.Normal) ? normalSpeed : crackSpeed;
        isWeaponEnabled = (snailState == SnailState.Normal);
        currentStun = (snailState == SnailState.Normal) ? shortStun : longStun;
    }

    void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            GameManager.instance.GameOver();
        }
    }

    public float GetSnailSpeed()
    {
        return navMeshAgent.speed;
    }
}
