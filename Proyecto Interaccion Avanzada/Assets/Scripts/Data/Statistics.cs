using UnityEngine;
using System;
using System.Collections.Generic;

public static class Statistics
{
    public static void ConfidenceInterval(List<double> values, out double lower, out double upper, out double mean)
    {
        int n = values.Count;

        if (n < 2)
            throw new ArgumentException("Se necesitan al menos 2 valores.");

        // Media
        mean = 0;

        foreach (double x in values)
            mean += x;

        mean /= n;

        // Desviación típica muestral
        double variance = 0;

        foreach (double x in values)
            variance += Math.Pow(x - mean, 2);

        variance /= (n - 1);

        double std = Math.Sqrt(variance);

        // Valor crítico aproximado para un IC del 95%
        double t = n >= 30 ? 1.96 : GetCriticalT(n - 1);

        // Margen de error
        double margin = t * std / Math.Sqrt(n);

        lower = mean - margin;
        upper = mean + margin;
    }

    private static double GetCriticalT(int df)
    {
        double[] values =
        {
            0, 12.706, 4.303, 3.182, 2.776,
            2.571, 2.447, 2.365, 2.306, 2.262,
            2.228, 2.201, 2.179, 2.160, 2.145,
            2.131, 2.120, 2.110, 2.101, 2.093,
            2.086, 2.080, 2.074, 2.069, 2.064,
            2.060, 2.056, 2.052, 2.048, 2.045
        };

        if (df < values.Length)
            return values[df];

        return 1.96;
    }
}