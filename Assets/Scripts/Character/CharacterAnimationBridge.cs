using UnityEngine;

[DefaultExecutionOrder(100)]
public sealed class CharacterAnimationBridge : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private CharacterMotor motor;
    [SerializeField] private CharacterJumpController jumpController;
    [SerializeField] private Animator animator;
    [SerializeField] private SpriteRenderer spriteRenderer;

    [Header("Settings")]
    [SerializeField] private bool spritesFaceRight = true;

    [SerializeField, Min(0f)]
    private float movementThreshold = 0.01f;

    private static readonly int IsMovingHash = Animator.StringToHash("IsMoving");

    private static readonly int IsGroundedHash = Animator.StringToHash("IsGrounded");

    private static readonly int AirJumpHash = Animator.StringToHash("AirJump");

    private void Awake()
    {
        if (motor == null || jumpController == null || animator == null || spriteRenderer == null)
        {
            Debug.LogError(
               "CharacterAnimationBridge has missing references.",
               this
           );
            enabled = false;
        }
    }
    private void OnEnable()
    {
        jumpController.JumpPerformed += OnJumpPerformed;
    }

    private void OnDisable()
    {
        if (jumpController != null)
            jumpController.JumpPerformed -= OnJumpPerformed;
    }
    private void Update()
    {
        if (motor.Mode != CharacterMotorMode.Platforming)
            return;
        UpdateFacingDirection();
        UpdateAnimatorParameters();
    }

    private void UpdateFacingDirection()
    {
        float horizontal = motor.MoveDirection.x;

        if (horizontal > movementThreshold)
        {
            spriteRenderer.flipX = !spritesFaceRight;
        }
        else if (horizontal < -movementThreshold)
        {
            spriteRenderer.flipX = spritesFaceRight;
        }
    }

    private void UpdateAnimatorParameters()
    {
        bool isMoving = Mathf.Abs(motor.MoveDirection.x) > movementThreshold;
        animator.SetBool(IsMovingHash, isMoving);
        animator.SetBool(IsGroundedHash, jumpController.isGrounded);
        //animator.SetFloat(VerticalSpeedHash, motor.VerticalVelocity);
    }

    private void OnJumpPerformed(CharacterJumpType jumpType)
    {
        //ResetTriggers
        switch (jumpType)
        {
            case CharacterJumpType.Ground:
                animator.SetTrigger(AirJumpHash);
                break;
            case CharacterJumpType.Air:
                animator.SetTrigger(AirJumpHash);
                break;
        }
    }
}
