using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;

public class SummonAction : Action
{
    public GameObject summon;

    public int maxSummons;

    public List<GameObject> currentSummons;
    public List<Vector3> summonLocation;

    public bool LocationFound()
    {
        if (summonLocation.Count <= currentSummons.Count)
        {
            return false;
        }
        return true;
    }

    public override IEnumerator PerformAction()
    {
        
        if (currentSummons.Count < maxSummons)
        {
            if (!LocationFound())
            {
                summonLocation.Add(new Vector3(source.transform.position.x + currentSummons.Count + 1f, source.transform.position.y, source.transform.position.z));
            }
            Summon();
        }
        else
        {
            //no room to summon
        }
        yield return new WaitForSeconds(0.2f);
        FinishAction(); //
        yield return null;
    }

    public override void AcquireTargets()
    {
        targets.Clear(); //
        if (source.tag == "Enemy")
        {
            //
        }
        if (source.tag == "Ally")
        {
            //
        }
        if (source.tag == "Player")
        {
            //
        }
    }

    public override void UpdateIntentText()
    {
        intentText.GetComponent<TMP_Text>().text = "summoning " + summon.name;
    }

    public void Summon()
    {
        GameObject s = Instantiate(summon, summonLocation[currentSummons.Count], Quaternion.identity);
        currentSummons.Add(s);

    }
}
