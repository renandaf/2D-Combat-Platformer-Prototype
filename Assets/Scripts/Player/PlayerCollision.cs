using System;
using UnityEngine;

public class PlayerCollision : MonoBehaviour
{
    [SerializeField] private Rigidbody2D _rigidbody;
    
    public Rigidbody2D Rigidbody => _rigidbody;
    private void OnTriggerEnter2D(Collider2D other)
    {
       
    }
}
