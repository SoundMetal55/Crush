using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class EventSystem : MonoBehaviour
{

    public delegate void OnPlayerStartedMove();
    public static OnPlayerStartedMove onPlayerStartedMove;

    public delegate void OnPlayerFinishedMove();
    public static OnPlayerFinishedMove onPlayerFinishedMove;

    public delegate void OnPlayerRoundStarted();
    public static OnPlayerRoundStarted onPlayerRoundStarted;

    public delegate void ResolveMatchEffects();
    public static ResolveMatchEffects resolveMatchEffects;

    public delegate void ResolveTileDestruction();
    public static ResolveTileDestruction resolveTileDestruction;

    public delegate void OnEnemyRoundEnded();
    public static OnEnemyRoundEnded onEnemyRoundEnded;

    /*
    eventSystem = FindObjectOfType<EventSystem>();

    private void OnEnable()
    {
        //PlayerHealth.onGameOver += RestartGame;
    }

    private void OnDisable()
    {
        //PlayerHealth.onGameOver -= RestartGame;
    }
    */
}
