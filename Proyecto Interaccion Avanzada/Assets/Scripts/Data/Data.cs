using System.Collections.Generic;
using UnityEngine;

public static class Data
{
    public static List<DataNode> allData = new List<DataNode> {};

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
    private static void Reset()
    {
        allData = new List<DataNode> {};
    }
}
