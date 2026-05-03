using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class MatchOverhealthTileAbility : TileAbility
{
    public float overhealth;
    public int overhealthType;

    public override void ActivateAbility()
    {
        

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
                    target.GetComponent<Health>().AddOverhealth(overhealthType, overhealth, player);
                }
            }
        }

    }
}
