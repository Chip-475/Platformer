using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Player : MonoBehaviour
{
    public PlayerInputs PlayerInputs { get; private set; }

    [SerializeField] PlayerDataSO baseData;
    PlayerDataSO data;
    [Space]
    [SerializeField] Transform groundCheckOrigin;
    [SerializeField] PlayerAttack basicAttack;

    public Rigidbody2D rb;

    [Header("States")]
    public bool isGrounded;
    [Space]
    public bool isWalking;
    public bool isJumping;
    public bool isAttacking;

    private void Awake()
    {
        PlayerInputs = new();
        PlayerInputs.Enable();

        PlayerInputs.Movement.Jump.performed += (_) => Jump();
        PlayerInputs.Combat.BasicAttack.performed += (_) => StartCoroutine(BasicAttack());

        data = ScriptableObject.CreateInstance<PlayerDataSO>();
        data.CopyData(baseData);

        rb = GetComponent<Rigidbody2D>();

        basicAttack.Disable();
    }
    private void Update()
    {
        Walk();

        isGrounded = IsGrounded();
        if (!isGrounded && rb.linearVelocityY < 0)
            isJumping = false;
    }

    public bool IsGrounded()
    {
        float rayLength = 0.075f;
        int mask = 1 << LayerMask.NameToLayer("Floor");
        RaycastHit2D hit = Physics2D.Raycast(groundCheckOrigin.position, -groundCheckOrigin.up, rayLength, mask);

        Debug.DrawRay(groundCheckOrigin.position, -groundCheckOrigin.up * rayLength, Color.green);
        return hit.collider != null;
    }

    #region Movement
    public void Walk()
    {
        Vector2 movementVector = PlayerInputs.Movement.Walk.ReadValue<Vector2>();
        movementVector *= data.speed;
        rb.linearVelocity = new(movementVector.x, rb.linearVelocityY);

        if (movementVector.x != 0)
            transform.localScale = new(Mathf.Sign(movementVector.x), 1f, 1f);

        isWalking = movementVector.x != 0;
    }
    public void Jump()
    {
        if (!IsGrounded())
            return;

        Vector2 jumpVector = transform.up * data.jumpForce;
        rb.AddForce(jumpVector, ForceMode2D.Impulse);

        isJumping = true;
    }
    #endregion

    #region Combat
    public IEnumerator BasicAttack()
    {
        if (isAttacking)
            yield break;

        isAttacking = true;
        yield return new WaitForSeconds(data.basicAttackWindup);
        basicAttack.Enable();

        float t = data.basicAttackDuration;
        HashSet<IDamageable> hits = new();
        while (t > 0)
        {
            foreach (var hit in basicAttack.hits)
            {
                if (hits.Contains(hit))
                    continue;

                hit.TakeDamage(data.attack);
                hits.Add(hit);
            }

            t -= Time.deltaTime;
            yield return null;
        }

        basicAttack.Disable();
        basicAttack.hits.Clear();

        yield return new WaitForSeconds(data.basicAttackCooldown);
        isAttacking = false;
    }
    #endregion
}
