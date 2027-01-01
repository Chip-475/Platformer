using UnityEngine;

[CreateAssetMenu(fileName = "EnemyDataSO", menuName = "Scriptable Objects/EnemyDataSO")]
public class EnemyDataSO : ScriptableObject
{
    public int health;
    public int maxHealth;
    public float speed;

    public void CopyData(EnemyDataSO data)
    {
        health = data.health;
        maxHealth = data.maxHealth;
        speed = data.speed;
    }
}
