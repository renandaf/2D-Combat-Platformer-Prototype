using UnityEngine;

[CreateAssetMenu(menuName = "Player Stats")]
public class PlayerStats : ScriptableObject
{
    [Header("Move Variables")]
    public float _maxSpeed = 10;
    public float _accelerationSpeed = 90;
    public float _groundDecelerationSpeed = 70;
    public float _airDecelerationSpeed = 40;
    
    [Header("Jump Variables")]
    public float _jumpPower = 20;

    public float _groundForce = 2;
    public float _fallDownForce = 60;
    
    [Header("Falling Variables")]
    public float _fastFallingModifier = 2;
    public float _maxFallSpeed = 20;
    
    [Header("Coyote Time")]
    public float _coyoteTimeThreshold = 0.1f;

    [Header("Jump Buffer")] 
    public float _jumpBufferThreshold = 0.1f;
    
    [Header("Apex Modifier")]
    public float _apexTimeThreshold = 0.05f ;
    public float _apexSpeedModifier = 1.1f;
    
    [Header("Double Jump")]
    public bool _doubleJumpEnable = true;
    public float _secondJumpPower = 20;
    
    [Header("Dash")]
    public bool _dashEnable = true;
    public float _dashPower = 25;
    public float _dashTime = 0.1f;
    public float _dashGroundCooldown = 0.5f;
    public float _dashDecelerationThreshold = 0.3f;
    
    [Header("Wall Jumping")]
    public bool _wallSlideEnable = true;
    public float _wallMaxFallSpeed = 5;
    public float _wallJumpHorizontalPower = 15;
    public float _wallJumpVerticalPower = 25;
    public float _wallJumpBufferThreshold = 0.2f;
}
