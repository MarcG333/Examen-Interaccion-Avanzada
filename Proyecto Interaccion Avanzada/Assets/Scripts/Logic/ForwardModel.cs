using UnityEngine;

public class ForwardModel
{
    public void Play(GameState gameState, Action action){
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

    public void EnemyPlay(GameState gameState, Action action, Enemy enemy)
    {
        int[] pos = enemy.GetPosition();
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
            enemy.SetPosition(row,col);
        }
    }
}
