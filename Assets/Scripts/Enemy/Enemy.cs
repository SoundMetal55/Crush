using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Enemy : MonoBehaviour
{
    public CombatSystem cs;
    public GameObject actionsContainer;

    public int actionPoints;
    public int actionPointsMax;
    public bool takingTurn;
    public bool endTurn;

    public int queuePosition;

    [field: SerializeField]
    public List<Action> actions;
    public List<Action> orderedActions;
    public List<Action> intendedActions;
    public bool performingIntendedAction;
    public Health health;

    // Start is called before the first frame update
    void Awake()
    {
        InitializeEnemy();
    }

    public void InitializeEnemy()
    {
        health = GetComponent<Health>();
        cs = FindObjectOfType<CombatSystem>();
        actionPoints = actionPointsMax;
        UpdateAvailableActions();
        RefreshActionPoints();
    }

    public void UpdateAvailableActions()
    {
        actionsContainer = gameObject.transform.Find("actionsContainer").gameObject;
        List<Action> temp = new List<Action>(actionsContainer.GetComponents<Action>());
        foreach (Action a in temp)
        {
            actions.Add(a);
        }
    }

    public void RefreshActionPoints()
    {
        actionPoints = actionPointsMax;
    }

    public IEnumerator StartTurn()
    {
        takingTurn = true;
        endTurn = false;

        StartCoroutine(UseIntendedActions());

        while (takingTurn == true)
        {
            yield return new WaitForSeconds(0.2f);
        }

        DeclareIntent();

        RefreshActionPoints();

        EndTurn();

        yield return null;
    }

    public IEnumerator UseIntendedActions()
    {
        while (intendedActions.Count > 0f)
        {
            if (performingIntendedAction == true)
            {
                yield return new WaitForSeconds(0.2f);
            }
            else
            {
                performingIntendedAction = true;
                StartCoroutine(intendedActions[0].PerformAction());
            }
        }

        takingTurn = false;
        yield return null;
    }

    public void EndTurn()
    {
        takingTurn = false;
        endTurn = true;
        cs.enemyIsTakingTurn = false;
    }

    // currently all actions are perfomed once
    //weight actions by priority of usage
    //remove actins points upon intending an action
    public void DeclareIntent()
    {

        /*
        intendedActions.Clear();
        orderedActions.Clear();
        // redo all this
        for (int i = 0; i < actions.Count; i++)
        {
            bool added = false;
            for (int j = 0; j < orderedActions.Count; j++)
            {
                if (actions[i].ObtainActionWeight() > orderedActions[j].ObtainActionWeight())
                {
                    added = true;
                    orderedActions.Insert(j, actions[i]);
                    break;
                }
            }
            if (added == false)
            {
                added = true;
                orderedActions.Add(actions[i]);
            }
        }

        for (int i = 0; i < orderedActions.Count, i++)
        {
            actionPoints -= orderedActions[i].orderedActions;
            if (actionPoints >= 0)
            {
                intendedActions.Add(orderedActions[i]);
            }
        }
        */

        for (int i = 0; i < actions.Count; i++)
        {
            intendedActions.Add(actions[i]);
        }
        Debug.Log(this.transform.name + " has declared intent.");
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
