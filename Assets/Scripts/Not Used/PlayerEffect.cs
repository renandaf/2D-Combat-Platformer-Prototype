using System;
using UnityEngine;

public class PlayerEffect:MonoBehaviour
{
    [SerializeField] private ParticleSystem _wallSlideParticle;

    public void SetWallSlideParticle(bool value)
    {
        if (value)
        {
            _wallSlideParticle.gameObject.SetActive(true);
        }
        else
        {
            _wallSlideParticle.gameObject.SetActive(false);
        }
    }
}