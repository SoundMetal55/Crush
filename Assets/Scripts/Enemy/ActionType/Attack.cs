using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;

public class Attack : Action
{
    public int numberOfAttacks;
    public int damageType;
    public float damage;

    // attack a single target for x damage of type y z times
    public override IEnumerator PerformAction()
    {
        AcquireTargets(); //
        
        for (int i = 0; i < numberOfAttacks; i++)
        {
            yield return new WaitForSeconds(0.2f);
            Debug.Log(source.name + " attacks " + targets[0].name);
            targets[0].GetComponent<Health>().TakeDamage(damageType, damage, source);
        }

        yield return new WaitForSeconds(0.2f);
        FinishAction(); //
        yield return null; //
    }

    public override void AcquireTargets()
    {
        targets.Clear(); //
        if (source.tag == "Enemy")
        {
            targets.Add(player);
        }
        if (source.tag == "Ally")
        {
            targets.Add(selector.targettedObject);
        }
        if (source.tag == "Player")
        {
            targets.Add(selector.targettedObject);
        }
    }

    //public override void UpdateIntentDisplay()
    //{
    //    UpdateIntentText();
    //}
    public override void UpdateIntentText()
    {
        intentText.GetComponent<TMP_Text>().text = damage.ToString() + "x" + numberOfAttacks.ToString();
        /*
        if (numberOfAttacks > 1)
        {
            intentText.GetComponent<TMP_Text>().text = damage.ToString() + "x" + numberOfAttacks.ToString();
        }
        else if (numberOfAttacks == 1)
        {
            intentText.GetComponent<TMP_Text>().text = damage.ToString();
        }
        else
        {
            intentText.GetComponent<TMP_Text>().text = "";
        }
        */
    }

    public void AttackTarget(GameObject target, float damage, int damageType)
    {
        Debug.Log(source.name + " attacks " + target.name);
    }
}
