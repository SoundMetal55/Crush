using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Damage : Tile
{
    private GameObject target;
    private List<List<GameObject>> matches;
    public List<List<float>> matchDamage;
    public GameObject player;

    public void start()
    {
        player = FindObjectOfType<Player>().gameObject;
        target = FindObjectOfType<Selector>().targettedObject;
        matches = FindObjectOfType<FindMatches>().matches;
        matchDamage = new List<List<float>>();
    }

    //make this a diffy area in each tile that can do its own effgtsaaa
    private void AddDamage()
    {
        //this.GetComponent<Tile>().match.damage += damage;
    }

    public override void OnMatched()
    {
        ///putresolve match effect hereeee like dmg
        AddDamage();
        isDestroyed = true;
    }

}
