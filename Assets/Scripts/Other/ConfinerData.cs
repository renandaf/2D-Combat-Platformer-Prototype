using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ConfinerData : MonoBehaviour
{
    [SerializeField] private CompositeCollider2D _confiner;
    
    public CompositeCollider2D Confiner => _confiner;
    private void Awake()
    {
       _confiner = GetComponent<CompositeCollider2D>();
    }
}
