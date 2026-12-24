using System;
using System.Collections.Generic;
using UnityEngine;

public class AnomalySaveManager : MonoBehaviour
{
    public static AnomalySaveManager instance;

    const string Key = "anomaliesData";

    Dictionary<string, AnomalyData> data = new();
    private void Awake()
    {
        if (instance == null)
            instance = this;
        Load();
    }



public void Load()
{
    if (ES3.KeyExists(Key))
    {
        data = ES3.Load<Dictionary<string, AnomalyData>>(Key);
    }
    else
    {
        data = new Dictionary<string, AnomalyData>();
    }

    CleanInvalidAnomalyData();

    if (!ES3.KeyExists(Key))
        SaveAllDic(data);
}

void CleanInvalidAnomalyData()
{
    List<string> invalidKeys = new List<string>();

    foreach (string key in data.Keys)
    {
        // ارفض أي مفتاح يكون عبارة عن رقم فقط
        if (int.TryParse(key, out _))
        {
            invalidKeys.Add(key);
            continue;
        }

        if (!Enum.TryParse(key, out AnomalyList result) || !Enum.IsDefined(typeof(AnomalyList), result))
        {
            invalidKeys.Add(key);
        }

    }

    foreach (string key in invalidKeys)
    {
        Debug.LogWarning($"Removing invalid anomaly save key: {key}");
        data.Remove(key);
    }

    if (invalidKeys.Count > 0)
    {
        SaveAllDic(data);
        Debug.Log("Anomaly save data migration completed!");
    }
}

    public void Save(string a, AnomalyData d)
    {
        data[a] = d;
        SaveAllDic(data);
        CheckAllAnomaliesDiscovered();

    }

   void CheckAllAnomaliesDiscovered()
{
    foreach (AnomalyList name in Enum.GetValues(typeof(AnomalyList)))
    {
        // Debug.Log($"Checking anomaly {name} for discovery status.");

        if (!data.TryGetValue(name.ToString(), out AnomalyData d) || d == null || !d.isDiscovered)
        {
            // Debug.Log($"Anomaly {name} is not discovered yet.");
            return;
        }
    }

    // if (SteamAchWatcher.instance != null)
    //     SteamAchWatcher.instance.AllAnomaliesDiscovered();
}

    void SaveAllDic(Dictionary<string, AnomalyData> d)
    {
        ES3.Save(Key, data);
    }

    // Returns the anomaly's data, creating a default entry if it doesn't exist yet
    public AnomalyData GetData(string id)
    {
        if (data.TryGetValue(id, out AnomalyData value))
        {
            return value;
        }

        value = new AnomalyData();
        data[id] = value;

        return value;
    }



    void InitializeSaveData(string Key)
    {
        Dictionary<string, AnomalyData> dataIni = new();
        List<string> anomalyNames = new();



        for (int i = 0; i < anomalyNames.Count; i++)
        {
            dataIni[anomalyNames[i]] = new AnomalyData();

        }
        ES3.Save(Key, data);
    }

}
