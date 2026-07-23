using System.Collections;
using UnityEngine;
using UnityEngine.AI;

public class KillerController : MonoBehaviour
{
    Transform playerTransform;

    NavMeshAgent navMeshAgent;

    [SerializeField] bool debugMode = false;
    [SerializeField] [Range(0f, 360f)] float viewAngle = 0f;
    [SerializeField] float viewRadius = 2f;

    bool isShellBroken;
    bool isMoving;

    void Awake()
    {
        navMeshAgent = GetComponent<NavMeshAgent>();
        navMeshAgent.enabled = true;
    }

    void Start()
    {
        playerTransform = GameObject.FindGameObjectWithTag("Player").GetComponent<Transform>();
    }

    void Update()
    {
        Move();
    }
    void DrawAngle()
    {
        if (!debugMode)
            return;

        Vector3 drawPos = transform.position;
        Gizmos.DrawSphere(transform.position, viewRadius);
    }

    void Move()
    {
        navMeshAgent.destination = playerTransform.position;

        if (!isMoving)
        {
            navMeshAgent.speed = 0f;
        }

        if (isShellBroken)
        {
            navMeshAgent.speed = 8f;
            navMeshAgent.angularSpeed = 60f;
            navMeshAgent.acceleration = 1f;
        }
        else
        {
            navMeshAgent.speed = 1f;
            navMeshAgent.angularSpeed = 15f;
            navMeshAgent.acceleration = 0.1f;
        }
    }
}
