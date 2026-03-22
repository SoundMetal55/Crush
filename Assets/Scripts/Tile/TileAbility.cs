using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class TileAbility : MonoBehaviour
{

    public Tile tile;
    public int abilityType;
    // 0 = passive ability
    // 1 = after match. EventSystem.resolveMatchEffects();
    // 2 = destruction. EventSystem.resolveTileDestruction();


    public void OnEnable()
    {
        tile = this.GetComponent<Tile>();

        if (abilityType == 1)
        {
            EventSystem.resolveMatchEffects += ActivateAbility;
        }
        if (abilityType == 2)
        {
            EventSystem.resolveTileDestruction += ActivateAbility;
        }
    }

    public void OnDisable()
    {
        if (abilityType == 1)
        {
            EventSystem.resolveMatchEffects -= ActivateAbility;
        }
        if (abilityType == 2)
        {
            EventSystem.resolveTileDestruction -= ActivateAbility;
        }
    }

    public virtual void ActivateAbility()
    {

    }
}
