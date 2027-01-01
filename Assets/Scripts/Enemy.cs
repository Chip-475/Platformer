using System.Collections;
using UnityEngine;

public class Enemy : MonoBehaviour, IHittable
{
    [SerializeField] EnemyDataSO baseData;
    EnemyDataSO data;
    [Space]
    Rigidbody2D rb;
    BoxCollider2D hitboxCollider;

    public int hp;

    private void Awake()
    {
        data = ScriptableObject.CreateInstance<EnemyDataSO>();
        data.CopyData(baseData);

        rb = GetComponent<Rigidbody2D>();
        hitboxCollider = GetComponent<BoxCollider2D>();
    }
    private void Update()
    {
        hp = data.health;
    }

    public void GetHit(int dmg)
    {
        Debug.Log("HIT");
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
