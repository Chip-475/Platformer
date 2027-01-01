using UnityEngine;
using System.Collections.Generic;
using UnityEngine.UI;
using System.Linq;

public class PlayerAttack : MonoBehaviour
{
    [SerializeField] Collider2D hitbox;

    public HashSet<IDamageable> hits = new();

    private void Awake()
    {
        hitbox = GetComponent<Collider2D>();
    }

    public void Enable() => hitbox.enabled = true;
    public void Disable() => hitbox.enabled = false;

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (!collision.gameObject.TryGetComponent(out IDamageable damageable))
            return;

        hits.Add(damageable);
    }
}
