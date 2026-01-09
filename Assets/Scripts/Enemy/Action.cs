using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;

public class Action : MonoBehaviour
{

    public TMP_Text actionText;
    public GameObject player;
    public GameObject source;
    public Selector selector;

    public List<GameObject> targets;
    public int actionPointCost;

    public float startingWeight;
    public float currentWeight;

    // Start is called before the first frame update
    void Awake()
    {
        foreach (var textbox in gameObject.GetComponentsInChildren<TMP_Text>(true))
        {
            if (textbox.name == "actionText")
            {
                actionText = textbox;
            }
        }
        player = GameObject.Find("Player");
        selector = FindObjectOfType<Selector>();
        source = this.gameObject.transform.parent.gameObject;
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    public virtual IEnumerator PerformAction()
    {
        AcquireTargets();
        //do the action until finished
        FinishAction();
        yield return null;
    }

    public virtual void AcquireTargets()
    {
        targets.Clear();
        if (source.tag == "Enemy")
        {
            Debug.Log("Enemy activated ability: empty target selection");
        }
        if (source.tag == "Ally")
        {
            Debug.Log("Ally activated ability: empty target selection");
        }
        if (source.tag == "Player")
        {
            Debug.Log("Player activated ability: empty target selection");
        }
    }

    public virtual float ObtainActionWeight()
    {
        return 0f;
    }

    public void FinishAction()
    {
        gameObject.transform.parent.gameObject.GetComponent<Enemy>().performingIntendedAction = false;
        //GetComponent<Enemy>().intendedActions.RemoveAt(0);
        gameObject.transform.parent.gameObject.GetComponent<Enemy>().intendedActions.Remove(this);
    }
}
