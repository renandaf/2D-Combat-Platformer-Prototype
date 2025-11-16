using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class DeathTrap : MonoBehaviour
{
    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.transform.parent.TryGetComponent(out PlayerCollision player))
        {
            GameManager.Instance.TransferPlayer();
        }
    }
}
