using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Trap : MonoBehaviour
{
    [SerializeField] KillerSnailController snailController;

    void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("KillerSnail"))
        {
            snailController.OnSnailDamaged();
        }
    }
}
