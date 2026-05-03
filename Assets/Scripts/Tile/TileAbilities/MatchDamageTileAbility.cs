using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class MatchDamageTileAbility : TileAbility
{
    public float damage;

    public override void ActivateAbility()
    {

        float totalDamage = damage;
        int damageType = 0;

        if (tile.isMatched)
        {

            GameObject player;
            GameObject target;
            player = FindObjectOfType<Player>().gameObject;
            target = FindObjectOfType<Selector>().targettedObject;

            if (target != null)
            {
                if (target.GetComponent<Health>() != null) // change this so target can be a mana pool or an item, not just enemy
                {
                    target.GetComponent<Health>().TakeDamage(damageType, totalDamage, player);
                }
            }
        }
        
    }
}
