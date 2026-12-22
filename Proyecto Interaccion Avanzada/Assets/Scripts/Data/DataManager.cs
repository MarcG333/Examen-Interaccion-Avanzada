using UnityEngine;
using TMPro;
using System.Collections.Generic;

public class DataManager : MonoBehaviour
{
    [Header("Canvas")]
    public TMP_Text dataText;

    private List<float> times = new List<float> {};
    private List<float> enemiesPercentages = new List<float> {};
    private List<float> victories = new List<float> {};

    //================================================
    //PUT DATA ON CANVAS
    //================================================
    void Start()
    {
        SetData();

        float time = MeanTime();
        float enemiesPercentage = MeanEnemiesPercentage()*100;
        float victories = MeanVictories()*100;

        dataText.text = "Time: " + time + "\nEnemiesKilled: " + enemiesPercentage + "%\nVictories: " + victories + "%";
    }

    //================================================
    //GET DATA
    //================================================
    private void SetData()
    {
        foreach(DataNode node in Data.allData)
        {            
            times.Add(node.time);
            enemiesPercentages.Add(node.enemyPercentage);
            if (node.victory)
            {
                victories.Add(1);
            }
            else
            {
                victories.Add(0);
            }
        }
    }

    //================================================
    //
    //CALCULATE THINGS
    //
    //================================================

    private float MeanTime()
    {
        float meanTime = 0;
        int counter = 0;

        foreach (float time in times)
        {
            meanTime += time;
            counter++;
        }

        meanTime /= counter;
        return meanTime;
    }

    private float MeanEnemiesPercentage()
    {
        float meanEnemiesPercentage = 0;
        int counter = 0;

        foreach (float enemies in enemiesPercentages)
        {
            meanEnemiesPercentage += enemies;
            counter++;
        }

        meanEnemiesPercentage /= counter;
        return meanEnemiesPercentage;
    }

    private float MeanVictories()
    {
        float meanVictories = 0;
        int counter = 0;

        foreach (float victory in victories)
        {
            meanVictories += victory;
            counter++;
        }

        meanVictories /= counter;
        return meanVictories;
    }
}
