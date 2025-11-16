using Animancer;
using UnityEngine;

public class PlayerStateAnimation : MonoBehaviour
{
    [SerializeField] private PlayerEffect _playerEffect;
    [SerializeField] private PlayerMovement _playerMovement;
    [SerializeField] private AnimancerComponent _animancer;
    [SerializeField] private ClipTransition _idleAnimation;
    [SerializeField] private ClipTransition _runAnimation;
    [SerializeField] private ClipTransition _jumpAnimation;
    [SerializeField] private ClipTransition _fallAnimation;
    [SerializeField] private ClipTransition _dashAnimation;
    [SerializeField] private ClipTransition _wallSlideAnimation;
    private void Start()
    {
        _animancer.Play(_idleAnimation);
    }
    
    private void Update()
    {
        if (_playerMovement.IsWallSliding)
        {
            _animancer.Play(_wallSlideAnimation);
            _playerEffect.SetWallSlideParticle(true);
            return;
        }
        _playerEffect.SetWallSlideParticle(false);
        
        if (_playerMovement.IsDashing)
        {
            _animancer.Play(_dashAnimation);
            return;
        }
        
        if (_playerMovement.IsJumping)
        {
            _animancer.Play(_jumpAnimation);
            return;
        }

        if (!_playerMovement.IsGrounded)
        {
            _animancer.Play(_fallAnimation);
            return;
        }

        if (_playerMovement.IsMoving)
        {
            _animancer.Play(_runAnimation);
            return;
        }
        
        _animancer.Play(_idleAnimation);
    }
}
