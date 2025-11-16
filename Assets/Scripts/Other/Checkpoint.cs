using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Checkpoint : MonoBehaviour
{
    private bool IsActive;
    
    private Vector2 _position;
    private Animator _animator;
    private BoxCollider2D _collider;
    
    public Vector2 Position => _position;

    private void Awake()
    {
        _position = transform.position;
        _animator = GetComponent<Animator>();
        _collider = GetComponent<BoxCollider2D>();
    }

    private void Update()
    {
        if (IsActive)
        {
            _animator.Play("Active");
        }
        else
        {
            _animator.Play("Default");
        }
    }
    
    public void SetActive(bool active)
    {
        IsActive = active;
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.transform.parent.TryGetComponent(out PlayerCollision player))
        {
            GameManager.Instance.SetActiveCheckpoint(this);
            _collider.enabled = false;
        }
    }
}
