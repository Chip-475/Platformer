using UnityEngine;

public class PlayerAnimationController : MonoBehaviour
{
    [SerializeField] Player player;

    [Header("Animator")]
    [SerializeField] Animator animator;
    readonly int GroundedHash = Animator.StringToHash("Grounded");
    readonly int WalkingHash = Animator.StringToHash("Walking");

    void Update()
    {
        float speed = Mathf.Abs(player.rb.linearVelocityX);

        animator.SetFloat(
            "speed",
            speed,
            0.08f,
            Time.deltaTime
        );
    }
}
