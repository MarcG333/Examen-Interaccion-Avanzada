using UnityEngine;

public class Heuristic
{
    public float GetScore(Observation obs, int[] enemyPos){
        float score = 0;
        int[] plyPos = obs.GetPlyPosition();

        if(plyPos == enemyPos){
            score += 9999;
        }else{
            score += 100 - (Mathf.Abs(plyPos[0] - enemyPos[0]) + Mathf.Abs(plyPos[1] - enemyPos[1]));
        }
        
        return score;
    }
}
