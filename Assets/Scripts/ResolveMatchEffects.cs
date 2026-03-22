using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ResolveMatchEffects : MonoBehaviour
{
    private GameObject target;
    private List<List<GameObject>> matches;
    public List<List<float>> matchDamage;
    public GameObject player;

    public void Awake()
    {
        player = FindObjectOfType<Player>().gameObject;
    }

    public void ApplyEffects()
    {
        target = FindObjectOfType<Selector>().targettedObject;
        matches = FindObjectOfType<FindMatches>().matches;
        matchDamage = new List<List< float >>();
        DealDamage();
    }
    //make this a diffy area in each tile that can do its own effgtsaaa
    private void DealDamage()
    {
        // allow turns, only deal damage on appropriate turn
        // allow damage types

        // the damage array is formatted according to, and calculated in this order...
        //
        // 0. damage type
        // 1. damage
        // 2. damage multiplier
        //
        // damage is calculated per instance of damage, appied in order of match finds
        // 


        matchDamage.Clear();
        int damageType = 0;
        float damageAdditive = 1;
        float damageMultiplicative = 1;

        for (int i = 0; i < matches.Count; i++)
        {
            for (int j = 0; j < matches[i].Count; j++)
            {
                List<float> damage = new List<float>();
                damage.Add(damageType);
                damage.Add(damageAdditive);
                damage.Add(damageMultiplicative);
                matchDamage.Add(damage);
            }
        }

        float totalDamage = 0f;
        for (int i = 0; i < matchDamage.Count; i++)
        {
            totalDamage += matchDamage[i][1] * matchDamage[i][2];
        }

        if (target != null)
        {
            if (target.GetComponent<Health>() != null) // change this so target can be a mana pool or an item, not just enemy
            {
                //target.GetComponent<Health>().TakeDamage(damageType, totalDamage, player);

            }
        }
        

    }

    // Start is called before the first frame update
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
