using UnityEngine;

public class PlayerAnimationController : MonoBehaviour
{
    [SerializeField] Player player;
    [SerializeField] Animator animator;

    [Header("Animator Parameters")]
    readonly int HorizontalSpeedHash = Animator.StringToHash("Horizontal Speed");
    readonly int VerticalSpeedHash = Animator.StringToHash("Vertical Speed");
    readonly int GroundedHash = Animator.StringToHash("Grounded");
    readonly int WalkingHash = Animator.StringToHash("Walking");
    readonly int JumpingHash = Animator.StringToHash("Jumping");

    void Update()
    {
        float horizontalSpeed = Mathf.Abs(player.rb.linearVelocityX);
        float verticalSpeed = Mathf.Sign(player.rb.linearVelocityY);
        bool grounded = player.IsGrounded();
        bool walking = player.PlayerInputs.Movement.Walk.ReadValue<Vector2>().x != 0;

        
        animator.SetFloat(HorizontalSpeedHash, horizontalSpeed, 0.08f, Time.deltaTime);
        animator.SetFloat(VerticalSpeedHash, verticalSpeed, 0.08f, Time.deltaTime);
        animator.SetBool(GroundedHash, player.isGrounded);
        animator.SetBool(WalkingHash, player.isWalking);
        animator.SetBool(JumpingHash, player.isJumping);
    }
}
