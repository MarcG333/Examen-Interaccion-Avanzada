using UnityEngine;
using TMPro;
using System.Collections.Generic;

public class DataManager : MonoBehaviour
{
    [Header("Canvas")]
    /*public List<List<TMP_Text>> dataTable = new List<List<TMP_Text>> {};
    public List<List<TMP_Text>> calculationsTable = new List<List<TMP_Text>> {};*/
    public GameObject dataRowPrefab;
    public GameObject calculationsRowPrefab;
    public Transform dataTableContent;
    public Transform calculationsTableContent;

    private List<double> times = new List<double> {};
    private List<double> enemiesPercentages = new List<double> {};
    private List<double> victories = new List<double> {};

    //================================================
    //PUT DATA ON CANVAS
    //================================================
    void Start()
    {
        SetData();

        double[] time = CalculateAll(times);
        double[] enemiesPercentage = CalculateAll(enemiesPercentages);
        double[] victory = CalculateAll(victories);

        for (int i = 0; i < 3; i++)
        {
            GameObject newRow = Instantiate(calculationsRowPrefab, calculationsTableContent);
            TMP_Text[] cells = newRow.GetComponentsInChildren<TMP_Text>();

            switch (i)
            {
                case 0: // Time
                    cells[0].text = "Time";
                    cells[1].text = time[0].ToString("F2") + "s";
                    cells[2].text = time[1].ToString("F2") + "s - "
                                + time[2].ToString("F2") + "s";
                    break;

                case 1: // Enemies
                    cells[0].text = "Enemies";
                    cells[1].text = (enemiesPercentage[0] * 100).ToString("F2") + "%";
                    cells[2].text = (enemiesPercentage[1] * 100).ToString("F2") + "% - "
                                + (enemiesPercentage[2] * 100).ToString("F2") + "%";
                    break;

                case 2: // Victories
                    cells[0].text = "Victories";
                    cells[1].text = (victory[0] * 100).ToString("F2") + "%";
                    cells[2].text = (victory[1] * 100).ToString("F2") + "% - "
                                + (victory[2] * 100).ToString("F2") + "%";
                    break;
            }
            
        }
    }

    //================================================
    //GET DATA
    //================================================
    private void SetData()
    {
        int counter = 0;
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

            GameObject newRow = Instantiate(dataRowPrefab, dataTableContent);
            TMP_Text[] cells = newRow.GetComponentsInChildren<TMP_Text>();
            cells[0].text = counter.ToString();
            cells[1].text = node.time.ToString("F2") + "s";
            cells[2].text = (node.enemyPercentage*100).ToString("F2") + "%";
            cells[3].text = node.victory.ToString();

            counter++;
        }
    }

    //================================================
    //CALCULATE MEAN AND INTERVAL
    //================================================
    private double[] CalculateAll(List<double> list)
    {
        double[] result = new double[3];

        Statistics.ConfidenceInterval(list, out double lower, out double upper, out double mean);

        result[0] = mean;
        result[1] = lower;
        result[2] = upper;

        return result;
    }
}
