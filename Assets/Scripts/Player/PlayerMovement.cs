using Unity.VisualScripting;
using UnityEngine;

public class PlayerMovement : MonoBehaviour
{
    [SerializeField] Player player;

    public void Init()
    {
        player.playerInputs.Movement.Jump.performed += (_) => Jump();
    }
    private void Update()
    {
        Walk();
    }

    public void Walk()
    {
        Vector2 movementVector = player.playerInputs.Movement.Walk.ReadValue<Vector2>();
        movementVector *= player.data.speed;
        player.rb.linearVelocity = new(movementVector.x, player.rb.linearVelocityY);

        if (movementVector.x != 0)
            player.transform.localScale = new(Mathf.Sign(movementVector.x), 1f, 1f);
    }
    public void Jump()
    {
        if (!player.IsGrounded())
            return;

        Vector2 jumpVector = Vector2.up * player.data.jumpForce;
        player.rb.AddForce(jumpVector, ForceMode2D.Impulse);
    }
}
