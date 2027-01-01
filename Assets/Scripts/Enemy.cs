using System.Collections;
using UnityEngine;

public class Enemy : MonoBehaviour, IDamageable
{
    [SerializeField] EnemyDataSO baseData;
    EnemyDataSO data;
    [Space]
    Rigidbody2D rb;
    BoxCollider2D hitboxCollider;

    private void Awake()
    {
        data = ScriptableObject.CreateInstance<EnemyDataSO>();
        data.CopyData(baseData);

        rb = GetComponent<Rigidbody2D>();
        hitboxCollider = GetComponent<BoxCollider2D>();
    }

    public void TakeDamage(int dmg)
    {
        data.health -= dmg;
        data.health = Mathf.Clamp(data.health, 0, data.maxHealth);

        if (data.health <= 0)
            StartCoroutine(Die());
    }
    public IEnumerator Die()
    {
        Destroy(gameObject);
        yield break;
    }
}
