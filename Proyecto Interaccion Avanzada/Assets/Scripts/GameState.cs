using UnityEngine;

public class GameState
{
    public Dungeon dungeon;
    
    private int rowPly;
    private int colPly;

    public GameState(Dungeon dungeon){
        this.dungeon = dungeon;
        SetInitialPlyPos();
    }

    public void Reset(){
        SetInitialPlyPos();
    }

    //Setea las posiciones del goal y player a las iniciales
    private void SetInitialPlyPos(){
        for(int row = 0; row < dungeon.numberRows; row++){
            for(int col = 0; col < dungeon.numberCols; col++){
                if(dungeon.IsStart(row,col)){
                    rowPly = row;
                    colPly = col;
                    break;
                }
            }
        }
    }

    public int[] GetPlyPosition(){
        return new int[] { rowPly, colPly };
    }

    public void SetPlyPos(int row, int col){
        rowPly = row;
        colPly = col;
    }

    public bool IsTerminal(){
        return (Win() || Dead());
    }

    public bool Win(){
        return false;
    }

    public bool Dead(){
        return false;
    }

    public bool IsWall(int row, int col){
        if(IsIntoDungeon(row,col)){
            return dungeon.IsWall(row,col);
        }
        return true;
    }

    public bool IsIntoDungeon(int row, int col){
        return dungeon.IsIntoDungeon(row,col);
    }

    public int GetNumberStates(){
        return dungeon.numberCols * dungeon.numberRows;
    }

    public Observation GetObservation(){
        Observation obs = new Observation(this);
        return obs;
    }
}
