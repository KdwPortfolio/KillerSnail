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
        navMeshAgent.speed = normalSpeed;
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

    public void OnSnailDamaged()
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
        isStunned = true;
    }

    void SetState(SnailState state)
    {
        snailState = state;

        navMeshAgent.speed = (state == SnailState.Normal) ? normalSpeed : crackSpeed;
        navMeshAgent.acceleration = (state == SnailState.Normal) ? normalAcceleration : crackAcceleration;
        navMeshAgent.angularSpeed = (state == SnailState.Normal) ? normalAngularSpeed : crackAngularSpeed;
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
