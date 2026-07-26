using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Item : MonoBehaviour
{
    [SerializeField] float speed = 15f;
    [SerializeField] float maxDistance = 12f;

    ItemType itemType;

    Vector3 startPos;
    Vector3 direction;

    void Update()
    {
        transform.position = direction * speed * Time.deltaTime;

        if (Vector3.Distance(startPos, transform.position) >= maxDistance)
        {
            Destroy(gameObject);
        }
    }

    public void Throw(Vector3 dir, ItemType item)
    {
        direction = dir.normalized;
        itemType = item;
        startPos = transform.position;
    }

    void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("KillerSnail"))
        {
            float multiplier = ItemManager.instance.GetResistance(itemType);
            other.GetComponent<KillerSnailController>().StunSnail(multiplier);
            ItemManager.instance.AddResistance(itemType);
            Destroy(gameObject);
        }
        else
        {
            Destroy(gameObject);
        }      
    }
}
