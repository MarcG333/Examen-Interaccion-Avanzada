using UnityEngine;

public class ForwardModel
{
    public void Play(GameState gameState, Action action){
        //Para goal es cambiar la creacion del pos y seleccionar el set
        int[] pos = gameState.GetPlyPosition();
        int row = pos[0];
        int col = pos[1];

        if(action.IsUp()){
            row--;
        }else if(action.IsRight()){
            col++;
        }else if(action.IsDown()){
            row++;
        }else if(action.IsLeft()){
            col--;
        }

        if(gameState.IsIntoDungeon(row,col) && !gameState.IsWall(row,col)){
            gameState.SetPlyPos(row,col);
        }
    }
}
