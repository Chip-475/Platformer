using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerCombat : MonoBehaviour
{
    [SerializeField] Player player;

    [SerializeField] PlayerAttack basicAttack;

    public void Init()
    {
        player.playerInputs.Combat.BasicAttack.performed += (_) => StartCoroutine(BasicAttack());

        basicAttack.Disable();
    }

    public IEnumerator BasicAttack()
    {
        if (!player.canAttack)
            yield break;

        player.animations.PlayBasicAttack();
        player.canAttack = false;
        yield return new WaitForSeconds(player.data.basicAttackWindup);
        basicAttack.Enable();

        float t = player.data.basicAttackDuration;
        HashSet<IHittable> hits = new();
        while (t > 0)
        {
            foreach (var hit in basicAttack.hits)
            {
                if (hits.Contains(hit))
                    continue;

                hit.GetHit(player.data.attack);
                hits.Add(hit);
            }

            t -= Time.deltaTime;
            yield return null;
        }

        basicAttack.Disable();
        basicAttack.hits.Clear();

        yield return new WaitForSeconds(player.data.basicAttackCooldown);
        player.canAttack = true;
    }
}
