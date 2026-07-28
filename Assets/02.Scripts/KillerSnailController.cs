using UnityEngine;
using UnityEngine.AI;

public enum SnailState {Normal, Cracked}

public class KillerSnailController : MonoBehaviour
{
    [SerializeField] SnailState snailState = SnailState.Normal;
    public SnailState CurrentState => snailState;  

    NavMeshAgent navMeshAgent;
    Transform playerTransform;

    Timer recoveryTimer = new Timer { setTime = 30f };

    [SerializeField] float normalSpeed = 1f;
    [SerializeField] float crackSpeed = 15f;
    [SerializeField] float sleepMultiplier = 5f;
    bool isPlayerSleeping;

    [SerializeField] float normalAcceleration = 0.2f;
    [SerializeField] float crackAcceleration = 5f;

    [SerializeField] float normalAngularSpeed = 15f;
    [SerializeField] float crackAngularSpeed = 90f;

    Timer stunTimer = new Timer { setTime = 0f };
    [SerializeField] float shortStun = 5f;
    [SerializeField] float longStun = 15f;
    bool isStunned;

    float destinationUpdateDelay = 0.2f;   
    float updateTimer = 0f;


    void Awake()
    {
        navMeshAgent = GetComponent<NavMeshAgent>();
        navMeshAgent.enabled = true;
    }

    void Start()
    {
        playerTransform = GameObject.FindGameObjectWithTag("Player").GetComponent<Transform>();
        SetSnailSpeed();
    }

    void Update()
    {
        if (isStunned)
        {
            stunTimer.Tick(Time.deltaTime);
            if (stunTimer.isTimerEnd())
            {
                navMeshAgent.isStopped = false;
                isStunned = false;
            }
            return;
        }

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

    public void OnShellDamaged()
    {
        if (snailState == SnailState.Normal)
        {
            SetState(SnailState.Cracked);
            recoveryTimer.Reset();
        }
    }
    

    public void StunSnail(float resistance)
    {
        float duration = (snailState == SnailState.Normal ? shortStun : longStun);
        stunTimer.setTime = duration * resistance;
        stunTimer.Reset();
        
        navMeshAgent.isStopped = true;
        navMeshAgent.velocity = Vector3.zero;
        isStunned = true;
    }

    public void SetSleepMultiplier(bool tf)
    {
        isPlayerSleeping = tf;
        SetSnailSpeed();
    }

    void SetState(SnailState state)
    {
        snailState = state;
        SetSnailSpeed();
    }

    void SetSnailSpeed()
    {
        float multiplier = isPlayerSleeping ? sleepMultiplier : 1f;

        float baseSpeed = (snailState == SnailState.Normal) ? normalSpeed : crackSpeed; 
        float baseAccel = (snailState == SnailState.Normal) ? normalAcceleration : crackAcceleration;
        float baseAngular = (snailState == SnailState.Normal) ? normalAngularSpeed : crackAngularSpeed;

        navMeshAgent.speed = multiplier * baseSpeed;
        navMeshAgent.acceleration = multiplier * baseAccel;
        navMeshAgent.angularSpeed = multiplier * baseAngular;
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
