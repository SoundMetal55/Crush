using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CombatSystem : MonoBehaviour
{
    public delegate void TurnStart();
    public static event TurnStart TopOfTurn;
    public delegate void TurnEnd();
    public static event TurnEnd BottomOfTurn;
    
    public bool inCombat;
    public bool isPlayerTurn;
    public bool enemyIsTakingTurn;
    public List<GameObject> enemies; // determine enemy order and actions, display intent and rolling init. also target

    private Board board;
    

    // combat needs to start for it to start
    public IEnumerator StartCombat()
    {
        if (inCombat)
        {
            yield return null;
        }

        isPlayerTurn = true;
        enemyIsTakingTurn = false;

        while (inCombat)
        {
            yield return new WaitForSeconds(0.2f);

            if (isPlayerTurn)
            {
                yield return new WaitForSeconds(0.2f);
            }
            else
            {
                
            }
        }

        EndCombat();
    }

    public void Reinforce()
    {

        //place enemies in queue on the board

    }
    public void EndCombat()
    {

    }

    public void EndTurn()
    {
        if (isPlayerTurn)
        {
            Debug.Log("end player");
            isPlayerTurn = false;
            
            StartCoroutine(EnemyTurn());
        }
        else
        {
            Debug.Log("end enemy");
            EventSystem.onEnemyRoundEnded();
            isPlayerTurn = true;
            enemyIsTakingTurn = false;
            enemies.Clear();

            
            EventSystem.onPlayerRoundStarted();
        }

        /*
        if (EndOfTurn != null)
        {
            EndOfTurn();
        }
        if (TopOfTurn != null)
        {
            TopOfTurn();
        }
        */

        
    }// enemy end turn flickers back on. find the cause

    // limit enemies/create new enemy list for just backup enemies on the queue
    public IEnumerator EnemyTurn()
    {
        enemyIsTakingTurn = false;
        List<Enemy> temp = new List<Enemy>(FindObjectsOfType<Enemy>());
        foreach (Enemy e in temp)
        {
            e.endTurn = false;
            enemies.Add(e.gameObject);
        }

        while (enemies.Count > 0f)
        {
            yield return new WaitForSeconds(0.2f);
            if (enemyIsTakingTurn)
            {
                yield return new WaitForSeconds(0.2f);
            }
            else
            {
                if (EnemiesFinishedTurn() && isPlayerTurn != true)
                {
                    break;
                }
                else
                {
                    if (enemyIsTakingTurn)
                    {

                    }
                    else
                    {
                        SelectEnemyToStartTurn();
                    }
                    
                }
            }
        }

        SetEnemyInitiative();
        EndTurn();
        yield return null;
    }

    public void SetEnemyInitiative()
    {
        List<GameObject> orderedEnemies = new List<GameObject>();
        for (int i = 0; i < enemies.Count; i++)
        {
            for (int j = 0; j < orderedEnemies.Count; j++)
            {
                if (enemies[i].GetComponent<Enemy>().initiative > orderedEnemies[j].GetComponent<Enemy>().initiative)
                {
                    orderedEnemies.Insert(j, enemies[i]);
                    break;
                }
            }
            if (orderedEnemies.Count <= i)
            {
                orderedEnemies.Add(enemies[i]);
            }
        }

        enemies = new List<GameObject>(orderedEnemies);
    }

    public void RemoveEnemyFromCurrentTurn(Enemy enemy)
    {
        if (enemy.takingTurn)
        {
            enemyIsTakingTurn = false;
        }
        enemies.Remove(enemy.gameObject);
    }

    public bool EnemiesFinishedTurn()
    {
        bool endTurnQuery = true;

        foreach (GameObject enemy in enemies)
        {
            if (enemy.GetComponent<Enemy>().endTurn == false)
            {
                endTurnQuery = false;
                return endTurnQuery;
            }
        }

        return endTurnQuery;
    }

    public void SelectEnemyToStartTurn()
    {
        GameObject enemyToStartTurn = null;
        foreach (GameObject enemy in enemies)
        {
            if (enemy.GetComponent<Enemy>().endTurn == false)
            {
                enemyToStartTurn = enemy;
            }
        }

        if (enemyToStartTurn != null)
        {
            enemyIsTakingTurn = true;
            StartCoroutine(enemyToStartTurn.GetComponent<Enemy>().StartTurn());
        }
    }

    // Update is called once per frame
    
    void Update()
    {
        if (Input.GetKeyDown("p"))
        {
            if (isPlayerTurn && board.PlayerCanInteract())
            {
                EndTurn();
            }
            
        }
        if (Input.GetKeyDown("l"))
        {
            StartCoroutine(StartCombat());
        }
    }

    void Start()
    {
        board = FindObjectOfType<Board>();
    }
}
