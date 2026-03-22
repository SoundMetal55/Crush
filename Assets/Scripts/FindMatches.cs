using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using System.Linq;

public class FindMatches : MonoBehaviour
{

    private Board board;
    // all tiles with "ismatched" that are part of any legal match3+
    public List<GameObject> currentMatches = new List<GameObject>();
    // all sets of tiles that are part of a legal match

    public List<List<GameObject>> groupedMatches = new List<List<GameObject>>();
    public List<GameObject> match = new List<GameObject>();
    public List<List<GameObject>> matches = new List<List<GameObject>>();

    // temporary variables used when finding matches
    public List<GameObject> currentMatch = new List<GameObject>();
    private GameObject currentTile;
    private int combo;

    private int qq = 0;

    public GameObject matchPrefab;

    // Start is called before the first frame update
    void Start()
    {
        board = FindObjectOfType<Board>();
    }

    void Update()
    {
        
    }

    // needs optimization
    public void FindAllGroupedMatches()
    {
        //match groups
        matches.Clear();
        while (groupedMatches.Count > 0)
        {
            int index = -1;
            int indexGrouped = -1;
            for (int i = 0; i < matches.Count; i++)
            {
                for (int j = 0; j < matches[i].Count; j++)
                {
                    for (int x = 0; x < groupedMatches.Count; x++)
                    {
                        for (int y = 0; y < groupedMatches[x].Count; y++)
                        {
                            if (groupedMatches[x][y] == matches[i][j])
                            {
                                index = i;
                                indexGrouped = x;
                            }
                        }
                    }
                }
            }

            if (index != -1 || indexGrouped != -1)
            {
                matches[index] = matches[index].Union(groupedMatches[indexGrouped]).ToList();
                groupedMatches.RemoveAt(indexGrouped);
            }
            else
            {
                matches.Add(new List<GameObject>(groupedMatches[0]));
                groupedMatches.RemoveAt(0);
            }
        }

        // for seeing the matched tile locations
        for (int i = 0; i < matches.Count; i++)
        {
            qq++;
            string matchText = qq.ToString();
            matchText += " match #" + i.ToString();
            for (int j = 0; j < matches[i].Count; j++)
            {
                matchText += " (" + matches[i][j].GetComponent<Tile>().row.ToString() + "," + matches[i][j].GetComponent<Tile>().column.ToString() + ")";
                
            }
            //Debug.Log(matchText);
        }

        for (int i = 0; i < matches.Count; i++)
        {
            GameObject m = Instantiate(matchPrefab, new Vector3(0f, 0f, 0f), Quaternion.identity);
            m.transform.parent = this.gameObject.transform;
            m.GetComponent<Match>().tiles = matches[i];
            for (int j = 0; j < matches[i].Count; j++)
            {
                matches[i][j].GetComponent<Tile>().match = m.GetComponent<Match>();
                Debug.Log(m.transform.gameObject.GetComponent<Match>().tiles[j]);
            }
        }
        
    }


    public void ClearMatches()
    {
        foreach (Transform child in this.transform)
        {
            Destroy(child.gameObject);
        }
    }

    // default match. 3+ in any one direction, may share constituents. score based on total length of like match
    public void FindAllMatches()
    {
        StartCoroutine(FindAllMatchesCo());
    }

    // grouping only needs to occur one time before destruction. results in a list of all matches

    // refactor code to reduce redundancy
    private IEnumerator FindAllMatchesCo()
    {
        currentMatches.Clear();
        groupedMatches.Clear();
        yield return new WaitForSeconds(0.1f);
        for (int i = 0; i < board.width; i++)
        {
            for (int j = 0; j < board.height; j++)
            {
                currentMatch.Clear();
                currentTile = board.allTiles[i, j];
                currentMatch.Add(currentTile);
                combo = 0;
                while (currentTile != null && i + combo < board.width - 1)
                {
                    combo++;
                    currentTile = board.allTiles[i + combo, j];
                    if (currentTile == null)
                    {
                        break;
                    }
                    if (currentTile.tag == currentMatch[0].tag)
                    {
                        currentMatch.Add(currentTile);
                    }
                    else
                    {
                        break;
                    }
                }
                if (currentMatch.Count > 2)
                {
                    groupedMatches.Add(new List<GameObject>(currentMatch));
                    for (int k = 0; k < currentMatch.Count; k++)
                    {
                        if (!currentMatches.Contains(currentMatch[k]))
                        {
                            
                            currentMatch[k].GetComponent<Tile>().isMatched = true;
                            currentMatches.Add(currentMatch[k]);
                        }
                        
                    }
                }


                
                currentMatch.Clear();
                currentTile = board.allTiles[i, j];
                currentMatch.Add(currentTile);
                combo = 0;
                while (currentTile != null && j + combo < board.height - 1)
                {
                    combo++;
                    currentTile = board.allTiles[i, j + combo];
                    if (currentTile == null)
                    {
                        break;
                    }
                    if (currentTile.tag == currentMatch[0].tag)
                    {
                        currentMatch.Add(currentTile);
                    }
                    else
                    {
                        break;
                    }
                }
                if (currentMatch.Count > 2)
                {
                    groupedMatches.Add(new List<GameObject>(currentMatch));
                    for (int k = 0; k < currentMatch.Count; k++)
                    {
                        if (!currentMatches.Contains(currentMatch[k]))
                        {
                            
                            currentMatch[k].GetComponent<Tile>().isMatched = true;
                            currentMatches.Add(currentMatch[k]);
                        }
                    }
                }
            }
        }

        FindAllGroupedMatches();

        

        //GroupMatches();
    }
        /*
        private IEnumerator FindAllMatchesCo()
        {
            yield return new WaitForSeconds(0.2f);
            for (int i = 0; i < board.width; i++)
            {
                for (int j = 0; j < board.height; j++)
                {
                    GameObject currentTile = board.allTiles[i, j];
                    if (currentTile != null)
                    {
                        if (i > 0 && i < board.width - 1)
                        {
                            GameObject leftTile = board.allTiles[i - 1, j];
                            GameObject rightTile = board.allTiles[i + 1, j];
                            if (leftTile != null && rightTile != null)
                            {
                                if (leftTile.tag == currentTile.tag && rightTile.tag == currentTile.tag)
                                {
                                    if (currentMatches.Contains(leftTile) == false)
                                    {
                                        currentMatches.Add(leftTile);
                                    }
                                    leftTile.GetComponent<Tile>().isMatched = true;
                                    if (currentMatches.Contains(rightTile) == false)
                                    {
                                        currentMatches.Add(rightTile);
                                    }
                                    rightTile.GetComponent<Tile>().isMatched = true;
                                    if (currentMatches.Contains(currentTile) == false)
                                    {
                                        currentMatches.Add(currentTile);
                                    }
                                    currentTile.GetComponent<Tile>().isMatched = true;
                                }
                            }
                        }
                        if (j > 0 && j < board.height - 1)
                        {
                            GameObject upTile = board.allTiles[i, j + 1];
                            GameObject downTile = board.allTiles[i, j - 1];
                            if (upTile != null && downTile != null)
                            {
                                if (upTile.tag == currentTile.tag && downTile.tag == currentTile.tag)
                                {
                                    if (currentMatches.Contains(upTile) == false)
                                    {
                                        currentMatches.Add(upTile);
                                    }
                                    upTile.GetComponent<Tile>().isMatched = true;
                                    if (currentMatches.Contains(downTile) == false)
                                    {
                                        currentMatches.Add(downTile);
                                    }
                                    downTile.GetComponent<Tile>().isMatched = true;
                                    if (currentMatches.Contains(currentTile) == false)
                                    {
                                        currentMatches.Add(currentTile);
                                    }
                                    currentTile.GetComponent<Tile>().isMatched = true;
                                }
                            }
                        }
                    }
                }
            }
            GroupMatches();
        }
            */
    
}
