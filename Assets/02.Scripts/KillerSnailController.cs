using UnityEngine;
using UnityEngine.AI;

public enum SnailState {Normal, Roll}

public class KillerSnailController : MonoBehaviour
{
    [SerializeField] SnailState snailState = SnailState.Normal;
    public SnailState CurrentState => snailState;  

    NavMeshAgent navMeshAgent;
    Animator anim;

    Transform playerTransform;

    Timer recoveryTimer = new Timer { setTime = 30f };

    [SerializeField] float normalSpeed = 1f;
    [SerializeField] float rollSpeed = 15f;
    [SerializeField] float sleepMultiplier = 5f;
    bool isPlayerSleeping;

    [SerializeField] float normalAcceleration = 0.2f;
    [SerializeField] float rollAcceleration = 5f;

    [SerializeField] float normalAngularSpeed = 15f;
    [SerializeField] float rollAngularSpeed = 90f;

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

        anim = GetComponent<Animator>();
    }

    void Start()
    {
        playerTransform = GameObject.FindGameObjectWithTag("Player").GetComponent<Transform>();
        SetSnailSpeed();
    }

    void Update()
    {
        if (snailState == SnailState.Roll)
        {
            recoveryTimer.Tick(Time.deltaTime);
            if (recoveryTimer.isTimerEnd())
            {

                SetState(SnailState.Normal);
            }
        }

        if (isStunned)
        {
            stunTimer.Tick(Time.deltaTime);
            if (stunTimer.isTimerEnd())
            {
                if (snailState == SnailState.Normal)
                {
                    anim.SetTrigger("Idle");
                    anim.SetTrigger("Slow");
                }
                else
                {
                    anim.SetTrigger("Idle2");
                    anim.SetTrigger("Front");
                }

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
    }

    public void OnTrapTriggered()
    {
        if (snailState == SnailState.Normal)
        {
            anim.SetTrigger("Hit");
            anim.SetTrigger("Enter");

            SetState(SnailState.Roll);
            recoveryTimer.Reset();
        }
    }
    

    public void StunSnail(float resistance)
    {
        if (snailState == SnailState.Normal)
        {
            anim.SetTrigger("Hit");
            anim.SetTrigger("Eat");
        }
        else
        {
            anim.SetTrigger("Idle3");
        }
       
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

        float baseSpeed = (snailState == SnailState.Normal) ? normalSpeed : rollSpeed; 
        float baseAccel = (snailState == SnailState.Normal) ? normalAcceleration : rollAcceleration;
        float baseAngular = (snailState == SnailState.Normal) ? normalAngularSpeed : rollAngularSpeed;

        navMeshAgent.speed = multiplier * baseSpeed;
        navMeshAgent.acceleration = multiplier * baseAccel;
        navMeshAgent.angularSpeed = multiplier * baseAngular;

        if (snailState == SnailState.Normal)
        {
            anim.SetTrigger("Slow");
        }
        else
        {
            anim.SetTrigger("Front");
        }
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
