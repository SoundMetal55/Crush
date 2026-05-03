using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using System.Linq;

public enum GameState
{
    wait,
    move
}

public class Board : MonoBehaviour
{
    public GameState currentState = GameState.move;
    public int width;
    public int height;
    public float tileScale;
    public int offscreenOffset = 20;
    public GameObject tilePrefab;
    public GameObject[] tiles;
    public GameObject[,] allTiles;
    //private BackgroundTile[,] allTiles;

    public Player player;

    public bool playerMoving;

    private FindMatches findMatches;
    private ResolveMatchEffects resolveMatchEffects;
    private CombatSystem combatSystem;

    void Start()
    {
        //allTiles = new BackgroundTile[width,height];
        SetBoardDimensions(7, 7);
        
        findMatches = FindObjectOfType<FindMatches>();
        player = FindObjectOfType<Player>();
        resolveMatchEffects = FindObjectOfType<ResolveMatchEffects>();
        combatSystem = GameObject.Find("CombatSystem").GetComponent<CombatSystem>();
        allTiles = new GameObject[width, height];
        RefillBoard(false);
    }

    void Update()
    {
        
    }

    public void SetBoardDimensions(int w, int h)
    {
        width = w;
        height = h;


        if (width > height)
        {
            tileScale = width/2f;
        }
        else
        {
            tileScale = height/2f;
        }
        tileScale = 5f/width;
        tileScale = tileScale;

        this.gameObject.transform.position = new Vector3((int)(width/2)* -tileScale, (int)(height/2)* -tileScale, 0f);
        //this.gameObject.transform.position = new Vector3(-width / 2, -height / 2, 0f);
    }

    public bool PlayerCanInteract()
    {
        foreach (GameObject enemy in combatSystem.enemies)
        {
            if (enemy.GetComponent<Enemy>().takingTurn == true || enemy.GetComponent<Enemy>().performingIntendedAction == true)
            {
                return false;
            }
        }
        if (currentState == GameState.wait)
        {
            return false;
        }
        return true;
    }

    public void UpdateBoardDimensions()
    {

    }

    private void Setup()
    {
        for (int i=0; i<width; i++)
        {
            for (int j=0; j<height; j++)
            {
                //-width/2 -height/2
                Vector3 tempPosition = new Vector3(i * tileScale, j * tileScale + offscreenOffset, 0);
                //GameObject backgroundTile = Instantiate(tilePrefab, tempPosition, Quaternion.identity) as GameObject;
                //backgroundTile.transform.parent = this.transform;
                //backgroundTile.name = "(" + i + "," + j + ")";
                int tileType = Random.Range(0, tiles.Length);

                int generations = 0;
                while (MatchesAt(i, j, tiles[tileType]) == true && generations < 100)
                {
                    tileType = Random.Range(0, tiles.Length);
                    generations++;
                }

                GameObject tile = Instantiate(tiles[tileType], tempPosition, Quaternion.identity);
                tile.GetComponent<Tile>().row = j;
                tile.GetComponent<Tile>().column = i;
                tile.transform.parent = this.transform;
                tile.transform.position = tempPosition;
                tile.name = "(" + i + "," + j + ")";
                tile.name = tiles[tileType].ToString();
                allTiles[i, j] = tile;
            }
        }
    }

    private bool CheckMatch(List<GameObject> t)
    {
        // centralize all checs for matching in both tile and board here.
        // remove system.linq here and in tile
        return false;
    }

    //work this out for multimatch
    //can change tag matching to tile type matching
    private bool MatchesAt(int c, int r, GameObject piece)
    {
        if (c > 1 && r > 1)
        {
            // check pieces below
            if (allTiles[c - 1, r].GetComponent<Tile>().tileType.Intersect(piece.GetComponent<Tile>().tileType).Any() && allTiles[c - 2, r].GetComponent<Tile>().tileType.Intersect(piece.GetComponent<Tile>().tileType).Any())
            {
                return true;
            }
            // check pieces left
            if (allTiles[c, r - 1].GetComponent<Tile>().tileType.Intersect(piece.GetComponent<Tile>().tileType).Any() && allTiles[c, r - 2].GetComponent<Tile>().tileType.Intersect(piece.GetComponent<Tile>().tileType).Any())
            {
                return true;
            }
        }
        else if (c <= 1 || r <= 1)
        {
            if (r > 1)
            {
                if (allTiles[c, r - 1].GetComponent<Tile>().tileType.Intersect(piece.GetComponent<Tile>().tileType).Any() && allTiles[c, r - 2].GetComponent<Tile>().tileType.Intersect(piece.GetComponent<Tile>().tileType).Any())
                {
                    return true;
                }
            }
            if (c > 1)
            {
                if (allTiles[c - 1, r].GetComponent<Tile>().tileType.Intersect(piece.GetComponent<Tile>().tileType).Any() && allTiles[c - 2, r].GetComponent<Tile>().tileType.Intersect(piece.GetComponent<Tile>().tileType).Any())
                {
                    return true;
                }
            }
        }
        return false;
    }

    public IEnumerator ResolvePlayerMove()
    {
        //EventSystem.onPlayerStartedMove();
        
        StartCoroutine(ResolveMatches());
        EventSystem.onPlayerFinishedMove();

        /*
        resolvingMatches = true;
        while (resolvingMatches)
        {
            yield return new WaitForSeconds(0.1f);
            //resolvingMatches = false;
        }

        Debug.Log("fin");
        EventSystem.onPlayerFinishedMove();
        */
        yield return null;
    }

    public bool resolvingMatches = false;

    public IEnumerator ResolveMatches()
    {

        Debug.Log("Resolve Matches!");
        //yield return new WaitForSeconds(1f);
        //findMatches.FindAllMatches();
        //resolveMatchEffects.ApplyEffects();

        //yield return new WaitForSeconds(1f);

        EventSystem.resolveMatchEffects();

        yield return new WaitForSeconds(0.1f);


        EventSystem.resolveTileDestruction();

        yield return new WaitForSeconds(0.1f);

        findMatches.ClearMatches();

        yield return new WaitForSeconds(0.1f);

        StartCoroutine(DecreaseRowCo());

        yield return new WaitForSeconds(0.1f);

        resolvingMatches = false;

        yield return null;
    }

    private IEnumerator DecreaseRowCo()
    {
        int nullCount = 0;
        for (int i = 0; i < width; i++)
        {
            for (int j = 0; j < height; j++)
            {
                if (allTiles[i, j] == null)
                {
                    nullCount++;
                }
                else if (nullCount > 0)
                {
                    allTiles[i, j].GetComponent<Tile>().row -= nullCount;
                    allTiles[i, j] = null;
                }
            }
            nullCount = 0;
        }
        yield return new WaitForSeconds(0.2f);
        StartCoroutine(FillBoardCo());
    }

    //test this. may need info on tile in inventory
    //before spawning, need to decide whether to delete or consume tile at the prior location
    public void SpawnTiles(List<GameObject> tiles, List<Vector3> locations)
    {
        for (int i = 0; i < tiles.Count; i++)
        {
            GameObject piece = Instantiate(tiles[i], locations[i], Quaternion.identity);
            piece.transform.localScale = new Vector3(tileScale, tileScale, tileScale);
            Vector3 targetTilePosition = new Vector3(locations[i].x * tileScale + this.gameObject.transform.position.x, locations[i].y * tileScale + this.gameObject.transform.position.x, 0f);
            piece.transform.position = targetTilePosition;
            allTiles[(int)locations[i].x, (int)locations[i].y] = piece;
            piece.GetComponent<Tile>().row = (int)locations[i].x;
            piece.GetComponent<Tile>().column = (int)locations[i].y;
        }
        
        findMatches.FindAllMatches(); 
    }

    private void RefillBoard(bool allowSpawnedMatches = true)
    {
        for (int i = 0; i < width; i++)
        {
            for (int j = 0; j < height; j++)
            {
                if (allTiles[i, j] == null)
                {
                    Vector3 targetTilePosition = new Vector3(i * tileScale + this.gameObject.transform.position.x, j * tileScale + this.gameObject.transform.position.x, 0);
                    targetTilePosition.y += offscreenOffset;
                    int tileType = Random.Range(0, player.tiles.Count);

                    if (allowSpawnedMatches == false)
                    {
                        int generations = 0;
                        while (MatchesAt(i, j, tiles[tileType]) == true && generations < 100)
                        {
                            tileType = Random.Range(0, player.tiles.Count);
                            generations++;
                        }
                    }
                    

                    GameObject piece = Instantiate(tiles[tileType], targetTilePosition, Quaternion.identity);
                    piece.transform.localScale = new Vector3(tileScale, tileScale, tileScale);
                    piece.transform.position = targetTilePosition;
                    allTiles[i, j] = piece;
                    piece.GetComponent<Tile>().row = j;
                    piece.GetComponent<Tile>().column = i;
                }
            }
        }
        findMatches.FindAllMatches();
    }

    // may be used in Tile script checkmoveco
    private bool MatchesOnBoard()
    {
        for (int i = 0; i < width; i++)
        { 
            for (int j = 0; j < height; j++)
            {
                if (allTiles[i, j] != null)
                {
                    if (allTiles[i, j].GetComponent<Tile>().isMatched)
                    {
                        return true;
                    }
                }
            }
        }
        return false;
    }

    public IEnumerator FillBoardCo()
    {
        RefillBoard();
        yield return new WaitForSeconds(0.1f);
        while (MatchesOnBoard())
        {
            yield return new WaitForSeconds(0.3f);
            StartCoroutine(ResolveMatches());
        }
        yield return new WaitForSeconds(0.1f);
        currentState = GameState.move;
    }

    /// <summary>
    /// add a check for the movement and activating of objects for interaction. only act on empty state
    /// </summary>
    /// <returns></returns>
    /*
    public bool CheckForActivatingEnemies()
    {
        bool pucksActivating = false;

        int checks = 0;
        int maxChecks = 10;

        //find all pucks
        var items = FindObjectsOfType<Puck>().ToList();

        // perform checks over time to make sure no pucks are falsely identified as moving;
        while (checks < maxChecks)
        {
            WaitForSeconds(0.01f);
            foreach (Puck item in items)
            {
                if (item.isActivatingAbility)
                {
                    pucksActivating = true;
                    return pucksActivating;
                }
            }
            checks++;
        }
        return pucksActivating;
    }

    public bool CheckForMovingTiles()
    {
        var items = FindObjectsOfType<Tile>().ToList();
        foreach (Tile item in items)
        {
            if (item.transform.GetComponent<MovementComponent>().velocity.magnitude > 0f)
            {
                return true;
            }
        }
    }
    */

    public IEnumerator UpdateBoard()
    {
        findMatches.FindAllMatches();
        yield return new WaitForSeconds(0.2f);
        StartCoroutine(FillBoardCo());
    }
}
