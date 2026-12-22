using UnityEngine;

public class DataNode
{
    public float time;
    public float enemyPercentage;
    public bool victory;

    public DataNode(float time, float enemyPercentage, bool victory)
    {
        this.time = time;
        this.enemyPercentage = enemyPercentage;
        this.victory = victory;
    }
}
