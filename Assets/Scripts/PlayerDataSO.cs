using UnityEngine;

[CreateAssetMenu(fileName = "Player Data", menuName = "Scriptable Objects/Player Data")]
public class PlayerDataSO : ScriptableObject
{
    public int health;
    public int maxHealth;
    public int attack;
    public float speed;
    public float jumpForce;

    public float basicAttackWindup;
    public float basicAttackDuration;
    public float basicAttackCooldown;

    public void CopyData(PlayerDataSO data)
    {
        health = data.health;
        maxHealth = data.maxHealth;
        attack = data.attack;
        speed = data.speed;
        jumpForce = data.jumpForce;

        basicAttackWindup = data.basicAttackWindup;
        basicAttackDuration = data.basicAttackDuration;
        basicAttackCooldown = data.basicAttackCooldown;
    }
}
