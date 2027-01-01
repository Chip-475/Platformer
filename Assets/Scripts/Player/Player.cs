using UnityEngine;

public class Player : MonoBehaviour
{
    public PlayerInputs playerInputs;

    [SerializeField] PlayerDataSO baseData;
    public PlayerDataSO data;
    [Space]
    [SerializeField] Transform groundCheckOrigin;

    public Rigidbody2D rb;

    [Header("Components")]
    public PlayerMovement movement;
    public PlayerCombat combat;
    public PlayerAnimations animations;

    [Header("State")]
    public bool canAttack = true;

    private void Awake()
    {
        playerInputs = new();
        playerInputs.Enable();

        data = ScriptableObject.CreateInstance<PlayerDataSO>();
        data.CopyData(baseData);

        rb = GetComponent<Rigidbody2D>();

        movement.Init();
        combat.Init();

    }

    public bool IsGrounded()
    {
        float rayLength = 0.075f;
        int mask = 1 << LayerMask.NameToLayer("Floor");
        RaycastHit2D hit = Physics2D.Raycast(groundCheckOrigin.position, -groundCheckOrigin.up, rayLength, mask);

        Debug.DrawRay(groundCheckOrigin.position, -groundCheckOrigin.up * rayLength, Color.green);
        return hit.collider != null;
    }
}
