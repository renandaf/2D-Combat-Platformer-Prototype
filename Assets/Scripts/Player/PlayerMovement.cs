using System;
using UnityEngine;
using UnityEngine.Events;

public class PlayerMovement : MonoBehaviour
{
    [Header("Player Reference")]
    [SerializeField] private PlayerInput _playerInput;
    [SerializeField] private Rigidbody2D _rigidBody;
    [SerializeField] private PlayerStats _playerStats;

    [SerializeField] private BoxCollider2D _feetCollider;
    [SerializeField] private CapsuleCollider2D _bodyCollider;

    [Tooltip("Distance between player visual with collider detection")] 
    [SerializeField, Range(0f, 1f)] private float _groundSensorDistance = 0.05f;
    [SerializeField, Range(0f, 1f)] private float _wallSensorDistance = 0.6f;

    [SerializeField] private LayerMask _collisionLayer;
    
    private bool _isMoving;
    private float _horizontalVelocity;
    private float _verticalVelocity;
    private bool _isGrounded;
    private bool _isNearWall;
    
    
    private bool _isJumpAvailable;
    private bool _isJumping;
    private float _leftGroundTime;
    private float _jumpPressedTime;
    private bool _isFastFalling;
    private bool _isCoyoteAvailable;
    private bool _isJumpBufferAvailable;
    
    private bool _isDashAvailable;
    private float _dashPressedTime;
    private Vector2 _dashDirection;
    private bool _isDashing;
    private bool _dashing;
    private bool _isDashStoping;
    private float _dashStopingTime;
    
    private bool _isWallSliding;
    private float _wallSlidingTime;
    private bool _isWallJumpingBufferAvailable;
    private float _isWallJumpingDirection;

    private float _apexPoint;
    private float _apexModifierStartTime;
    private bool _isApex;
    private bool _isApexAvailable;
    
    private float _jumpCounter;

    private Timer _timer;
    
    public bool IsMoving => _isMoving;
    public bool IsGrounded => _isGrounded;
    public bool IsJumping => _isJumping;
    public bool IsDashing => _isDashing;
    public bool IsWallSliding => _isWallSliding;
    
    private void Start()
    {
        _timer = new StopWatchTimer(0);
        _timer.StartTimer();
        _rigidBody.gravityScale = 0;
    }
    
    private void Update()
    {
        _timer.Tick(Time.deltaTime);
        CheckMoveInput();
        CheckCoyote();
        CheckJumpInput();
        CheckWallJumpingInput();
        CheckDashInput();
        CheckWallSlidingInput();
        CheckApex();
    }

    private void FixedUpdate()
    {
        CheckCollision();
        CheckWall();
        
        HandleMove();
        HandleDash();
        HandleApex();
        HandleJump();
        HandleGravity();
        
        ApplyVelocity();
    }

    private void CheckCollision()
    {
        bool groundHit = Physics2D.BoxCast(_feetCollider.bounds.center, _feetCollider.size, 0, Vector2.down, _groundSensorDistance, _collisionLayer);
        bool ceilingHit = Physics2D.CapsuleCast(_bodyCollider.bounds.center, _bodyCollider.size, _bodyCollider.direction, 0, Vector2.up, _groundSensorDistance, _collisionLayer);

        if (ceilingHit)
        {
            _isFastFalling =  true;
            _isApexAvailable = false;
        }

        if (!_isGrounded && groundHit)
        {
            _isGrounded = true;
            _isFastFalling = false;
            _isJumpAvailable = true;
            _isWallJumpingBufferAvailable = false;
            _isApex = false;
            _isApexAvailable = true;
            _isDashAvailable = true;
            _jumpCounter = 0;
            _isJumping = false;
        }
        else if (_isGrounded && !groundHit)
        {
            _isGrounded = false;
            _isCoyoteAvailable = true;
            _leftGroundTime = _timer.GetCurrentTime();
        }
    }

    private void CheckWall()
    {
        float sizePercentage = 0.5f;
        Vector2 castSize = new Vector2(_wallSensorDistance, _bodyCollider.bounds.size.y * sizePercentage);
        bool wallHit = Physics2D.BoxCast(new Vector2(_bodyCollider.bounds.center.x,_bodyCollider.bounds.center.y),castSize, 0, transform.right, _wallSensorDistance, _collisionLayer);
        
        bool wallRight = Physics2D.BoxCast(new Vector2(_bodyCollider.bounds.center.x,_bodyCollider.bounds.center.y),castSize, 0, Vector2.right, _wallSensorDistance, _collisionLayer);
        bool wallLeft= Physics2D.BoxCast(new Vector2(_bodyCollider.bounds.center.x,_bodyCollider.bounds.center.y),castSize, 0, -Vector2.right, _wallSensorDistance, _collisionLayer);
        
        
        if (!_isNearWall && wallHit)
        {
            _isNearWall = true;
            _isDashing = false;
            _dashing = false;
            _isDashStoping = false;
        }
        else if (_isNearWall && !wallHit)
        {
            _isNearWall = false;
        }
        
        _isWallJumpingDirection = CheckWallJumpDirection(wallRight, wallLeft);
    }
    
    private float CheckWallJumpDirection(bool wallRight, bool wallLeft)
    {
        if (wallRight && wallLeft)
        {
            return Vector2.zero.x;
        }
        if (wallRight)
        {
            return -Vector2.right.x;
        }
        if (wallLeft)
        {
            return Vector2.right.x;
        }
        return Vector2.zero.x;
    }

    private void CheckMoveInput()
    {
        _isMoving = _playerInput.MoveDirection.x != 0;
    }

    private void CheckWallSlidingInput()
    {
        if (_playerStats._wallSlideEnable)
        {
            if (_isMoving && _isNearWall && !_isGrounded && _verticalVelocity < 0)
            {
                _isJumping = false;
                _isWallSliding = true;
                _isFastFalling = false;
                _isJumpAvailable = true;
                _isDashAvailable = true;
                _isWallJumpingBufferAvailable = true;
                _wallSlidingTime =  _timer.GetCurrentTime();
            }
            else
            {
                _isWallSliding = false;
            }
        }
    }

    private void CheckWallJumpingInput()
    {
        if (_timer.GetCurrentTime() >= _wallSlidingTime + _playerStats._wallJumpBufferThreshold && _isWallJumpingBufferAvailable)
        {
            _isWallJumpingBufferAvailable = false;
        }
    }
    
    private void CheckJumpInput()
    {
        if (_playerInput.IsJumpPressed)
        {
            _jumpPressedTime = _timer.GetCurrentTime();
            _isJumpBufferAvailable = true;
        }
        
        if (_timer.GetCurrentTime() >= _jumpPressedTime + _playerStats._jumpBufferThreshold && _isJumpBufferAvailable)
        {
            _isJumpBufferAvailable = false;
        }
    }

    private void CheckDashInput()
    {
        if (_playerStats._dashEnable)
        {
            if (_playerInput.IsDashPressed && _isDashAvailable && !_isWallSliding)
            {
                _isNearWall = false;
                _isDashing = true;
                _dashPressedTime = _timer.GetCurrentTime();
                _isWallJumpingBufferAvailable = false;
                _dashing = true;
                _isDashAvailable = false;
                _dashDirection.x = _isMoving ? _playerInput.MoveDirection.x : transform.right.normalized.x;
            }

            if (_timer.GetCurrentTime() >= _dashPressedTime + _playerStats._dashTime && _dashing)
            {
                _dashing = false;
                _isDashStoping = true;
                _dashStopingTime = _timer.GetCurrentTime();
            }

            if (_timer.GetCurrentTime() >= _dashPressedTime + _playerStats._dashGroundCooldown && !_isDashAvailable && _isGrounded)
            {
                _isDashAvailable = true;
            }
            
            if (_timer.GetCurrentTime() >= _dashStopingTime + _playerStats._dashDecelerationThreshold && _isDashStoping)
            {
                _isDashStoping = false;
                _isDashing = false;
            }
        }
    }

    private void CheckCoyote()
    {
        if (_timer.GetCurrentTime() >= _leftGroundTime + _playerStats._coyoteTimeThreshold && _isCoyoteAvailable)
        {
            _isCoyoteAvailable = false;
        }
    }

    private void CheckApex()
    {
        if (!_isGrounded)
        {
            _apexPoint = Mathf.InverseLerp(_playerStats._jumpPower,-_playerStats._maxFallSpeed,_verticalVelocity);
            if (_apexPoint >= 0.45 && _apexPoint <= 0.55 && !_isApex && _isApexAvailable && _playerInput.IsJumpHeld)
            {
                _isJumping = false;
                _isApex = true;
                _isApexAvailable = false;
                _apexModifierStartTime = _timer.GetCurrentTime();
            }

            if (_timer.GetCurrentTime() >= _apexModifierStartTime + _playerStats._apexTimeThreshold)
            {
                _isApex = false;
            }
        }
    }

    private void HandleApex()
    {
        if (_isApex)
        {
            _horizontalVelocity *= _playerStats._apexSpeedModifier ;
        }
    }

    private void HandleMove()
    {
        if (!_dashing)
        {
            if(_isMoving)
            {
                TurnPlayerVisual(_playerInput.MoveDirection.x);
                _horizontalVelocity = Mathf.MoveTowards(_horizontalVelocity, _playerInput.MoveDirection.x * _playerStats._maxSpeed, _playerStats._accelerationSpeed * Time.fixedDeltaTime);
            }
            else
            {
                var deceleration = _isGrounded ? _playerStats._groundDecelerationSpeed : _playerStats._airDecelerationSpeed;
                deceleration = _isDashStoping ? deceleration * 2 : deceleration;
                _horizontalVelocity = Mathf.MoveTowards(_horizontalVelocity, 0, deceleration * Time.fixedDeltaTime);
            }   
        }
    }

    private void HandleDash()
    {
        if (_dashing)
        {
            _horizontalVelocity = _playerStats._dashPower * _dashDirection.x;
            _verticalVelocity = _playerStats._dashPower * _dashDirection.y;
        }
    }
    
    private void HandleJump()
    {
        if (!_isFastFalling && !_isJumpAvailable && !_isGrounded && !_playerInput.IsJumpHeld)
        {
            _isFastFalling = true;
            _isApex = false;
            _isApexAvailable = false;
            _isJumping = false;
        }

        if (!_dashing)
            if (_isJumpBufferAvailable && _isJumpAvailable && (_isGrounded || _isCoyoteAvailable || _isWallJumpingBufferAvailable))
            {
                if (!_isWallJumpingBufferAvailable)
                {
                    ExecuteJump();
                }
                else
                {
                    ExecuteWallJump();
                }
            }

        if (_isJumpBufferAvailable && _jumpCounter <= 1 && !_isGrounded)
        {
            ExecuteSecondJump();
        }
    }
    private void ExecuteJump()
    {
        _isJumping = true;
        _jumpCounter = 1;
        _verticalVelocity = _playerStats._jumpPower;
        _isJumpBufferAvailable = false;
        _isJumpAvailable = false;
    }
    
    private void ExecuteWallJump()
    {
        _isJumping = true;
        _jumpCounter = 2;
        _verticalVelocity = _playerStats._wallJumpVerticalPower;
        _horizontalVelocity =_playerStats._wallJumpHorizontalPower * _isWallJumpingDirection;
        _isJumpBufferAvailable = false;
        _isJumpAvailable = false;
        _isWallJumpingBufferAvailable = false;
        _isApexAvailable = true;
        TurnPlayerVisual(_isWallJumpingDirection);
    }
    
    private void ExecuteSecondJump()
    {
        if (_playerStats._doubleJumpEnable)
        {
            _isJumping = true;
            _jumpCounter = 2;
            _verticalVelocity = _playerStats._secondJumpPower;
            _isJumpAvailable = false;
            _isJumpBufferAvailable = false;
            _isFastFalling = false;
            _isApexAvailable = true;
        }
    }

    private void HandleGravity()
    {
        if (_isGrounded && _verticalVelocity <= 0f)
        {
            _verticalVelocity = _playerStats._groundForce * -1;
        }
        else
        {
            var force = _playerStats._fallDownForce;
            var speed = _playerStats._maxFallSpeed;
            
            if (_isFastFalling && _verticalVelocity > 0f)
            {
                force  = _playerStats._fallDownForce * _playerStats._fastFallingModifier;
            }

            if (_isWallSliding)
            {
                speed = _playerStats._wallMaxFallSpeed;
            }
            
            if (_dashing || _isApex)
            {
                _verticalVelocity  = 0;
            }
            else
            {
                _verticalVelocity = Mathf.MoveTowards(_verticalVelocity, speed * -1, force * Time.fixedDeltaTime);
            }
        }
    }

    private void TurnPlayerVisual(float direction)
    {
        if (direction != 0)
        {
            if (transform.right.x != direction)
            {
                transform.right = new Vector2(direction,0);
            }
        }
    }
    private void ApplyVelocity()
    {
        _rigidBody.velocity = new Vector2(_horizontalVelocity, _verticalVelocity);
    }
}
