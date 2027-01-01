using UnityEngine;

public class PlayerAnimations : MonoBehaviour
{
    [SerializeField] Player player;
    [SerializeField] Animator animator;

    [Header("Animator Parameters")]
    readonly int HorizontalSpeedHash = Animator.StringToHash("Horizontal Speed");
    readonly int VerticalSpeedHash = Animator.StringToHash("Vertical Speed");

    readonly int GroundedHash = Animator.StringToHash("Grounded");
    readonly int WalkingHash = Animator.StringToHash("Walking");

    readonly int BasicAttackHash = Animator.StringToHash("Basic Attack");

    void Update()
    {
        float horizontalSpeed = Mathf.Abs(player.rb.linearVelocityX);
        float verticalSpeed = Mathf.Sign(player.rb.linearVelocityY);
        bool grounded = player.IsGrounded();
        bool walking = player.playerInputs.Movement.Walk.ReadValue<Vector2>().x != 0;

        animator.SetFloat(HorizontalSpeedHash, horizontalSpeed, 0.08f, Time.deltaTime);
        animator.SetFloat(VerticalSpeedHash, verticalSpeed, 0.08f, Time.deltaTime);
        animator.SetBool(GroundedHash, grounded);
        animator.SetBool(WalkingHash, walking);
    }

    public void PlayBasicAttack()
    {
        animator.SetTrigger(BasicAttackHash);
    }
}
