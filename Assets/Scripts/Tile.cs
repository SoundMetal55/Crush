using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Tile : MonoBehaviour
{
    [Header("Board Variables")]
    public bool moveable; //can not be moved unless player has initiative
    public bool locked; //can not be moved

    public List<string> tileType;
    public PowerTile powerTile;
    public int tileLevel;

    public int column;
    public int row;
    public int previousColumn;
    public int previousRow;
    public float targetX;
    public float targetY;
    public bool isMatched;

    public bool boardHasMatch;

    public FindMatches findMatches;

    private Board board;
    private GameObject otherTile;

    private int swipeDirection; // right, up, left, down

    private Vector2 firstTouchPosition;
    private Vector2 secondTouchPosition;
    private Vector3 targetTilePosition;
    private float swipeAngle = 0;

    

    // Start is called before the first frame update
    void Awake()
    {
        board = FindObjectOfType<Board>();
        findMatches = FindObjectOfType<FindMatches>();
        
        //targetX = (int)transform.position.x;
        //targetY = (int)transform.position.y;
        //row = targetY;
        //column = targetX;
        //previousRow = row;
        //previousColumn = column;

    }

    

    // Update is called once per frame
    void Update()
    {

        //FindMatches();
        moveable = board.PlayerCanInteract();

        if (isMatched == true && Input.GetKeyDown("space"))
        {
            //Debug.Log(column + "," + row);
        }

        //tile location
        targetY = row * board.tileScale + board.gameObject.transform.position.y;
        targetX = column * board.tileScale + board.gameObject.transform.position.x;
        if (Mathf.Abs(targetX - transform.position.x) > 0.1)
        {
            //move towards the target
            targetTilePosition = new Vector3(targetX, transform.position.y, 0);
            transform.position = Vector3.Lerp(transform.position, targetTilePosition, 0.6f);
            if (board.allTiles[column, row] != this.gameObject)
            {
                board.allTiles[column, row] = this.gameObject;
            }
            //findMatches.FindAllMatches();
        }
        else
        {
            //directly set the position
            targetTilePosition = new Vector3(targetX, transform.position.y, 0);
            transform.position = targetTilePosition; ;
        }
        if (Mathf.Abs(targetY - transform.position.y) > 0.1)
        {
            //move towards the target
            targetTilePosition = new Vector3(transform.position.x, targetY, 0);
            transform.position = Vector3.Lerp(transform.position, targetTilePosition, 0.6f);
            if (board.allTiles[column, row] != this.gameObject)
            {
                board.allTiles[column, row] = this.gameObject;
            }
            //findMatches.FindAllMatches();
        }
        else
        {
            //directly set the position
            targetTilePosition = new Vector3(transform.position.x, targetY, 0);
            transform.position = targetTilePosition;
        }
    }

    public void UpdateBoard()
    {
        findMatches.FindAllMatches(); // matches should only be found after all tiles are changed in a set!!! when changing three tiles, change all tiles then check for any matches
        StartCoroutine(board.FillBoardCo());
    }

    public IEnumerator CheckMoveCo()
    {
        boardHasMatch = false;
        findMatches.FindAllMatches();
        yield return new WaitForSeconds(0.3f);
        for (int i = 0; i < board.width; i++)
        {
            for (int j = 0; j < board.height; j++)
            {
                if (board.allTiles[i, j] != null)
                {
                    if (board.allTiles[i, j].GetComponent<Tile>().isMatched == true)
                    {
                        boardHasMatch = true;
                        //Debug.Log(board.allTiles[i, j].GetComponent<Tile>().column + "," + board.allTiles[i, j].GetComponent<Tile>().row);
                    }
                }
                else
                {
                    board.allTiles[i, j] = null;
                }
            }
        }

        if (boardHasMatch == true)
        {
            board.DestroyMatches();
        }
        else
        {
            RevertMove();
            yield return new WaitForSeconds(0.1f);
            board.currentState = GameState.move;
        }
    }

    private void RevertMove()
    {
        if (swipeDirection == 0) // right swipe
        {
            for (int i = (int)((firstTouchPosition.x - board.transform.position.x) / board.tileScale + 0.000001f); i < (int)((secondTouchPosition.x - board.transform.position.y) / board.tileScale + 0.000001f); i++)
            {
                // move each shifted piece one to the left
                board.allTiles[i, row].GetComponent<Tile>().column += 1;
                column -= 1;
            }
        }
        else if (swipeDirection == 1) // up swipe
        {
            for (int i = (int)((firstTouchPosition.y - board.transform.position.y) / board.tileScale + 0.000001f); i < (int)((secondTouchPosition.y - board.transform.position.y) / board.tileScale + 0.000001f); i++)
            {
                board.allTiles[column, i].GetComponent<Tile>().row += 1;
                row -= 1;
            }
        }
        else if (swipeDirection == 2) // left swipe
        {
            for (int i = (int)((firstTouchPosition.x - board.transform.position.x) / board.tileScale + 0.000001f); i > (int)((secondTouchPosition.x - board.transform.position.y) / board.tileScale + 0.000001f); i--)
            {
                board.allTiles[i, row].GetComponent<Tile>().column -= 1;
                column += 1;
            }
        }
        else if (swipeDirection == 3) // down swipe
        {
            for (int i = (int)((firstTouchPosition.y - board.transform.position.y) / board.tileScale + 0.000001f); i > (int)((secondTouchPosition.y - board.transform.position.y) / board.tileScale + 0.000001f); i--)
            {
                board.allTiles[column, i].GetComponent<Tile>().row -= 1;
                row += 1;
            }
        }
    }

    private void OnMouseDown()
    {
        if (locked == false && moveable == true)
        {
            firstTouchPosition = Camera.main.ScreenToWorldPoint(Input.mousePosition);
        }
    }
      int qq =0;
    private void OnMouseUp()
    {
        if (locked == false && moveable == true)
        {

            secondTouchPosition = Camera.main.ScreenToWorldPoint(Input.mousePosition);
            CorrectTouchPosition();
            // first and second touch location are on the board and not the same position
            //firstTouchPosition.x >= 0 && secondTouchPosition.x >= 0 && firstTouchPosition.y >= 0 && secondTouchPosition.y >= 0
            Vector2 boundsMax = new Vector2(board.width * board.tileScale + board.gameObject.transform.position.x, board.height * board.tileScale + board.gameObject.transform.position.y);
            Vector2 boundsMin = new Vector2(board.gameObject.transform.position.x, board.gameObject.transform.position.y);
            // oddity on right check added to combat floating point correction
            if (firstTouchPosition.x >= boundsMin.x && firstTouchPosition.y >= boundsMin.y && firstTouchPosition.x <= boundsMax.x && firstTouchPosition.y <= boundsMax.y)
            {
                if (secondTouchPosition.x >= boundsMin.x && secondTouchPosition.y >= boundsMin.y && secondTouchPosition.x <= boundsMax.x && secondTouchPosition.y <= boundsMax.y)
                {
                    qq++;
                    Debug.Log(firstTouchPosition + " " + qq);
                    Debug.Log(secondTouchPosition + " " + qq);
                    if ((firstTouchPosition.x != secondTouchPosition.x && firstTouchPosition.y == secondTouchPosition.y) || (firstTouchPosition.x == secondTouchPosition.x && firstTouchPosition.y != secondTouchPosition.y))
                    {
                        //Debug.Log("Swap Made");
                        board.currentState = GameState.wait;

                        

                        CalculateAngle();
                    }
                }
                else
                {
                    board.currentState = GameState.move;
                }
            }
            else
            {
                board.currentState = GameState.move;
            }
        }
    }

    private void CorrectTouchPosition()
    {
        //the center of each tile onwards is where its coordinates change. this function moves that location to the bottom left of the tile, neglecting negative values.
        firstTouchPosition.x = (board.tileScale) * (Mathf.Round(firstTouchPosition.x / board.tileScale));
        firstTouchPosition.y = (board.tileScale) * (Mathf.Round(firstTouchPosition.y / board.tileScale));
        secondTouchPosition.x = (board.tileScale) * (Mathf.Round(secondTouchPosition.x / board.tileScale));
        secondTouchPosition.y = (board.tileScale) * (Mathf.Round(secondTouchPosition.y / board.tileScale));
    }

    void CalculateAngle()
    {
        swipeAngle = Mathf.Rad2Deg * Mathf.Atan2(secondTouchPosition.y - firstTouchPosition.y, secondTouchPosition.x - firstTouchPosition.x);
        MovePieces();
    }

    void MovePieces()
    {
        int distanceX = (int)((Mathf.Abs(firstTouchPosition.x - secondTouchPosition.x) / board.tileScale) + 0.000001f);
        int distanceY = (int)((Mathf.Abs(firstTouchPosition.y - secondTouchPosition.y) / board.tileScale) + 0.000001f);
        Debug.Log(distanceX + " " + qq);
        //Debug.Log(distanceX + "," + distanceY);
        if (swipeAngle > -45 && swipeAngle <= 45 && column < board.width - distanceX)
        {
            //rightswipe
            //move a number of spaces to the right equal to the distance of the first tile from the second tile. shift all tiles between these points to the left.
            for (int i = 0; i < distanceX; i++)
            {
                //Debug.Log(previousRow + " " + previousColumn);
                otherTile = board.allTiles[column + 1, row];
                otherTile.GetComponent<Tile>().column -= 1;
                column += 1;
            }
            swipeDirection = 0;
        }
        else if (swipeAngle > 45 && swipeAngle <= 135 && row < board.height - distanceY)
        {
            //upswipe
            for (int i = 0; i < distanceY; i++)
            {
                otherTile = board.allTiles[column, row + 1];
                otherTile.GetComponent<Tile>().row -= 1;
                row += 1;
            }
            swipeDirection = 1;
        }
        else if ((swipeAngle > 135 || swipeAngle <= -135) && column > distanceX - 1)
        {
            //leftswipe
            for (int i = 0; i < distanceX; i++)
            {
                otherTile = board.allTiles[column - 1, row];
                otherTile.GetComponent<Tile>().column += 1;
                column -= 1;
            }
            swipeDirection = 2;
        }
        else if (swipeAngle < -45 && swipeAngle >= -135 && row > distanceY - 1)
        {
            //downswipe
            for (int i = 0; i < distanceY; i++)
            {
                otherTile = board.allTiles[column, row - 1];
                otherTile.GetComponent<Tile>().row += 1;
                row -= 1;
            }
            swipeDirection = 3;
        }
        StartCoroutine(CheckMoveCo());
    }

    /*
    public void FindMatches()
    {
        if (column > 0 && column < board.width - 1)
        {
            GameObject leftTile1 = board.allTiles[column - 1, row];
            GameObject rightTile1 = board.allTiles[column + 1, row];
            if (leftTile1 != null && rightTile1 != null)
            {
                if (leftTile1.GetComponent<Tile>().tileType.Intersect(this.gameObject.GetComponent<Tile>().tileType).Any() && rightTile1.GetComponent<Tile>().tileType.Intersect(this.gameObject.GetComponent<Tile>().tileType).Any())
                {
                    leftTile1.GetComponent<Tile>().isMatched = true;
                    rightTile1.GetComponent<Tile>().isMatched = true;
                    isMatched = true;
                }
            }
        }

        if (row > 0 && row < board.height - 1)
        {
            GameObject upTile1 = board.allTiles[column, row + 1];
            GameObject downTile1 = board.allTiles[column, row - 1];
            if (upTile1 != null && downTile1 != null)
            {
                if (upTile1.GetComponent<Tile>().tileType.Intersect(this.gameObject.GetComponent<Tile>().tileType).Any() && downTile1.GetComponent<Tile>().tileType.Intersect(this.gameObject.GetComponent<Tile>().tileType).Any())
                {
                    upTile1.GetComponent<Tile>().isMatched = true;
                    downTile1.GetComponent<Tile>().isMatched = true;
                    isMatched = true;
                }
            }
        }
    }
    */
}