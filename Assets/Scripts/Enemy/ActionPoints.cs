using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;

public class ActionPoints : MonoBehaviour
{
    public float actionPoints;
    public float maxActionPoints;

    public TMP_Text actionPointsText;

    private void OnEnable()
    {
        EventSystem.onPlayerFinishedMove += UseAction;
        EventSystem.onPlayerRoundStarted += RefreshActionPoints;
    }

    private void OnDisable()
    {
        EventSystem.onPlayerFinishedMove -= UseAction;
        EventSystem.onPlayerRoundStarted -= RefreshActionPoints;
    }

    // Start is called before the first frame update
    void Awake()
    {
        foreach (var textbox in gameObject.GetComponentsInChildren<TMP_Text>(true))
        {
            if (textbox.name == "actionPointText")
            {
                actionPointsText = textbox;
            }
        }
        actionPoints = maxActionPoints;
    }

    // Update is called once per frame
    void Update()
    {
        actionPointsText.text = actionPoints.ToString();
        actionPointsText.transform.position = Camera.main.WorldToScreenPoint(transform.position + new Vector3(0f, -1f, 0f));

        if (actionPoints < 0f)
        {
            actionPoints = 0f;
        }

        if (actionPoints == 0f)
        {
            //ApplyDeathBehavior();
        }
    }

    public int ModifyActionPoints(int actionPointChange, GameObject source)// , GameObject source) // add damage type, source of damage
    {
        actionPoints += actionPointChange;
        return actionPointChange;
        //Debug.Log(this.transform.GetComponent<Puck>().puckType.ToString() + " took " + damage + " damage from " + source.transform.GetComponent<Puck>().puckType.ToString() + "! (" + health + "/" + maxHealth + ")");
        //Debug.Log(this.transform.gameObject.name + " took " + damage + "! (" + health + "/" + maxHealth + ")");

    }

    public void RefreshActionPoints()// , GameObject source) // add damage type, source of damage
    {
        if (actionPoints < maxActionPoints)
        {
            actionPoints = maxActionPoints;
        }
        
    }

    public void UseAction()// , GameObject source) // add damage type, source of damage
    {
        actionPoints -= 1;
    }
}
