using UnityEngine;

public class Observation
{
    public GameState gameState;
    public Dungeon dungeon;
    private int rowPly;
    private int colPly;

    public Observation(GameState gameState){
        this.gameState = gameState;
        dungeon = gameState.dungeon;
        int[] posPly = gameState.GetPlyPosition();
        rowPly = posPly[0];
        colPly = posPly[1];
    }

    public int[] GetPlyPosition(){
        return new int[] { rowPly, colPly };
    }

    public bool IsValid(int row, int col)
    {
        return dungeon.IsValidPosition(row, col);
    }

    public int[] GetMazeSize(){
        return new int[] { dungeon.numberRows, dungeon.numberCols };;
    }

    public Action[] GetListOfActions(){
        Action up = new Action();
        Action right = new Action();
        Action down = new Action();
        Action left = new Action();

        Action upArrow = new Action();
        Action rightArrow = new Action();
        Action downArrow = new Action();
        Action leftArrow = new Action();

        up.SetUp();
        right.SetRight();
        down.SetDown(); 
        left.SetLeft();

        upArrow.SetUpArrow();
        rightArrow.SetRightArrow();
        downArrow.SetDownArrow();
        leftArrow.SetLeftArrow();

        return new Action[] {up, right, down, left, upArrow, rightArrow, downArrow, leftArrow};
    }

    public int GetNumberActions(){
        return GetListOfActions().Length;
    }
}
