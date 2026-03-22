using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;

public class Enemy : MonoBehaviour
{
    public CombatSystem cs;
    public GameObject actionsContainer;
    public GameObject intentDisplayContainer;

    public int actionPoints;
    public int actionPointsMax;
    public bool takingTurn;
    public bool endTurn;

    public int queuePosition;

    [field: SerializeField]
    public List<Action> actions;
    
    public List<Action> intendedActions;
    public bool performingIntendedAction;
    public Health health;

    public float initiative;

    public void OnEnable()
    {
        EventSystem.onEnemyRoundEnded += UpdateIntentDisplay;
    }

    public void OnDisable()
    {
        EventSystem.onEnemyRoundEnded -= UpdateIntentDisplay;
    }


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

        intentDisplayContainer = gameObject.transform.Find("Canvas").transform.Find("intentDisplayContainer").gameObject;
        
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

        UpdateInitiative();

        RefreshActionPoints();

        EndTurn();

        yield return null;
    }

    public void ClearIntentDisplay()
    {
        for (int i = 0; i < actions.Count; i++)
        {
            actions[i].DisableIntentDisplay();
        }
    }

    public void UpdateIntentDisplay()
    {
        ClearIntentDisplay();

        for (int i = 0; i < intendedActions.Count; i++)
        {
            intendedActions[i].EnableIntentDisplay();
        }

        float offsetY = 0f;
        float offsetX = 0f;

        for (int i = 0; i < intendedActions.Count; i++)
        {
            Debug.Log(intendedActions.Count);
            offsetY = ((this.GetComponent<MeshFilter>().mesh.bounds.size.y / 2f) + intendedActions[i].intentDisplay.GetComponent<MeshFilter>().sharedMesh.bounds.size.y / 2f) * -1f;
            intendedActions[i].EnableIntentDisplay();
            intendedActions[i].intentDisplay.transform.parent = intentDisplayContainer.transform;
            intendedActions[i].intentDisplay.transform.position = new Vector3(this.transform.position.x + offsetX, this.transform.position.y + offsetY, 0f);
            intendedActions[i].intentText.transform.position = Camera.main.WorldToScreenPoint(actions[i].intentDisplay.transform.position);
            
            offsetX += intendedActions[i].intentDisplay.transform.localScale.x;
            intendedActions[i].UpdateIntentDisplay();
        }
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
                //intendedActions[0].intended = false;
                //UpdateIntentDisplay();
                performingIntendedAction = true;
                StartCoroutine(intendedActions[0].PerformAction());
                //UpdateIntentDisplay();
            }
        }

        takingTurn = false;
        yield return null;
    }

    // enemy innitiative is currently equal to highest prepared ability usage
    public void UpdateInitiative()
    {
        initiative = 0f;
        for (int i = 0; i < intendedActions.Count; i++)
        {
            if (intendedActions[i].initiative > initiative)
            {
                initiative = intendedActions[i].initiative;
            }
        }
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
        intendedActions.Clear();

        // abilities are sorted by their initiative. those with higher initiative will be included in the enemy's intent first.
        List<Action> orderedActions = new List<Action>();
        for (int i = 0; i < actions.Count; i++)
        {
            actions[i].UpdateActionInitiative();
            for (int j = 0; j < orderedActions.Count; j++)
            {
                if (actions[i].initiative > orderedActions[j].initiative)
                {
                    orderedActions.Insert(j, actions[i]);
                    break;
                }
            }
            if (orderedActions.Count <= i)
            {
                orderedActions.Add(actions[i]);
            }
        }

        // intended actions need to be cut down based on available actions
        for (int i = 0; i < orderedActions.Count; i++)
        {
            
            if (actionPoints - orderedActions[i].actionPointCost < 0)
            {
                
            }
            else
            {
                actionPoints = actionPoints - orderedActions[i].actionPointCost;
                intendedActions.Add(orderedActions[i]);
            }
            
        }

        // intent is sorted by ability speed which determines the order intended abilities are used in
        orderedActions.Clear();

        for (int i = 0; i < intendedActions.Count; i++)
        {
            for (int j = 0; j < orderedActions.Count; j++)
            {
                if (intendedActions[i].speed > orderedActions[j].speed)
                {
                    orderedActions.Insert(j, intendedActions[i]);
                    break;
                }
            }
            if (orderedActions.Count <= i)
            {
                orderedActions.Add(intendedActions[i]);
            }
        }

        intendedActions = new List<Action>(orderedActions);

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
        /*
        for (int i = 0; i < actions.Count; i++)
    {
        //intendedActions.Add(actions[i]);
    }
        */
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
