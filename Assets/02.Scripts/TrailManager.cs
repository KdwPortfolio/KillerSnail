using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class TrailManager : MonoBehaviour
{
    KillerSnailController snailController;

    [SerializeField] SnailTrail trailPrefab;

    [SerializeField] int poolSize = 65;
    float spawnDelay = 2f;
    float spawnTimer = 0f;

    Queue<SnailTrail> trailPool = new Queue<SnailTrail>();

    void Start()
    {
        snailController = gameObject.GetComponentInParent<KillerSnailController>();

        for (int i = 0; i < poolSize; i++)
        {
            SnailTrail trail = Instantiate(trailPrefab);
            trail.gameObject.SetActive(false);
            trailPool.Enqueue(trail);
        }
    }

    void Update()
    {
        if (snailController.CurrentState != SnailState.Normal)
            return;

        spawnTimer += Time.deltaTime;
        if (spawnTimer >= spawnDelay)
        {
            SnailTrail trail = trailPool.Dequeue();
            trail.Activate(transform.position);
            trailPool.Enqueue(trail);
            spawnTimer = 0f;
        }
    }
}
