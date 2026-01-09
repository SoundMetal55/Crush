using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class SpawnTile : MonoBehaviour
{
    public Board board;
    public GameObject tile;
    public int mode;

    /*
    void Replace()
    {
        Vector3 tempPosition = new Vector3(row, column, 0);
        int tileType = Random.Range(0, board.tiles.Length);
        GameObject piece = Instantiate(board.tiles[tileType], tempPosition, Quaternion.identity);
        board.allTiles[i, j] = piece;
        piece.GetComponent<Tile>().row = j;
        piece.GetComponent<Tile>().column = i;
    }
    */

    // Start is called before the first frame update
    void Start()
    {
        board = FindObjectOfType<Board>();
    }

    // Update is called once per frame
    void Update()
    {
        if (Input.GetKeyDown("r"))
        {
            mode = 1;
        }

        if (mode == 1)
        {
            mode = 0;
            Vector3 position = Camera.main.ScreenToWorldPoint(Input.mousePosition);
            position.x += 0.5f;
            position.y += 0.5f;

            int column = (int)position.x;
            int row = (int)position.y;
            GameObject oldTile = board.allTiles[column, row];

            Destroy(board.allTiles[column, row]);

            // allow selection of a tile for replacement. allow changing of replacement
            int tileType = Random.Range(0, board.tiles.Length);
            GameObject newTile = Instantiate(board.tiles[tileType], new Vector3(column, row, 0f), Quaternion.identity);
            board.allTiles[column, row] = newTile;
            newTile.GetComponent<Tile>().row = row;
            newTile.GetComponent<Tile>().column = column;
            newTile.name = board.tiles[tileType].ToString();
            //newTile.board = FindObjectOfType<Board>();
            //newTile.findMatches = FindObjectOfType<FindMatches>();

            //add a wait after the object is spawned
            newTile.GetComponent<Tile>().UpdateBoard();
            //newTile.GetComponent<Tile>().findMatches.FindAllMatches(); // matches should only be found after all tiles are changed in a set!!! when changing three tiles, change all tiles then check for any matches
            //StartCoroutine(board.FillBoardCo());
            //Replace(oldTile, newTile)
        }
            
        if (mode == 2)
        {
        }
    }


}
