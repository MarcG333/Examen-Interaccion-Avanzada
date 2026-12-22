using UnityEngine;
using System.Collections;

public class EnemyManager : MonoBehaviour
{
    public float enemyDelay;
    private GameState gameState;
    private ForwardModel forwardModel;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    public void StartEnemyManager(GameState gameState, ForwardModel forwardModel)
    {
        this.gameState = gameState;
        this.forwardModel = forwardModel;
        StartCoroutine(EnemyMovement());
    }

    private IEnumerator EnemyMovement()
    {
        while (true)
        {
            foreach(Enemy enemy in gameState.dungeon.enemies)
            {
                if(enemy != null)
                {
                    Observation obs = gameState.GetObservation();
                    Action action = enemy.Think(obs);

                    if (action != null)
                    {
                        forwardModel.EnemyPlay(gameState, action, enemy);    
                        UpdateVisuals(enemy);
                    }
                }
            }

            yield return new WaitForSeconds(enemyDelay);
        }
    }

    //================================================
    //UPDATE VISUALS
    //================================================
    public void UpdateVisuals(Enemy enemy){
        Transform enemyTransform = enemy.GetComponent<Transform>();

        int[] pos = enemy.GetPosition();
        int row = pos[0];
        int col = pos[1];

        enemyTransform.position = gameState.dungeon.GetWorldPosition(row, col);
        enemyTransform.position = new Vector3(enemyTransform.position.x, enemyTransform.position.y, -1);
    }
}
