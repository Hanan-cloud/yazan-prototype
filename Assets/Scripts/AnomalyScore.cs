using UnityEngine;
using System.Collections.Generic;
using TMPro;
using AHAKuo.Signalia.LocalizationStandalone.Internal;
using AHAKuo.Signalia.LocalizationStandalone.Framework;
using UnityEngine.UI;

public class AnomalyScore : MonoBehaviour
{
    private const string Key = "anomaliesData";

    private Dictionary<string, AnomalyData> data = new();

    [Header("UI")]
    [SerializeField] private TextMeshProUGUI discoveredCountText;
    [SerializeField] private HorizontalLayoutGroup horizontalLayoutGroup;
    private int discoveredCount;
    int totalAnomalies = 24;
    //[SerializeField] private SimpleLocalizedText simpleText;

    private LocalizationEvents.LanguageChangeSubscription localizationSubscription;

    private string discoveredCountLabel = string.Empty;

    private void Awake()
    {
        // if (simpleText != null)
        // {
        //     simpleText.enabled = false;
        // }
        // else if (discoveredCountText != null)
        // {
        //     discoveredCountLabel = discoveredCountText.text;
        // }
    }

    private void Start()
    {
        localizationSubscription = LocalizationEvents.Subscribe(UpdateDiscoveredCountText, gameObject);
        LoadAndCountDiscovered();
    }

    private void OnDestroy()
    {
        localizationSubscription?.Dispose();
    }

public void LoadAndCountDiscovered()
{
    discoveredCount = 0;

    totalAnomalies = System.Enum.GetValues(typeof(AnomalyList)).Length;

    data = new Dictionary<string, AnomalyData>();

    if (ES3.KeyExists(Key))
    {
        data = ES3.Load<Dictionary<string, AnomalyData>>(Key);
    }

    if (data != null)
    {
        foreach (AnomalyList anomalyName in System.Enum.GetValues(typeof(AnomalyList)))
        {
            string key = anomalyName.ToString();

            if (data.TryGetValue(key, out AnomalyData anomaly))
            {
                if (anomaly != null && anomaly.isDiscovered)
                {
                    discoveredCount++;
                }
            }
        }
    }

    

    //Debug.Log($"Discovered: {discoveredCount}/{totalAnomalies}");
LogNameMismatches();
    UpdateDiscoveredCountText();
}


public void LogNameMismatches()
{
    var enumNames = new HashSet<string>(System.Enum.GetNames(typeof(AnomalyList)));
    var savedKeys = new HashSet<string>(data.Keys);

    // Names present in the Enum but missing in the save data with the exact same name
    foreach (string name in enumNames)
    {
        if (!savedKeys.Contains(name))
        {
            Debug.LogWarning($"[In Enum but missing in Save]: {name}");
        }
    }

    // Keys present in the save data but missing in the Enum with the exact same name
    foreach (string key in savedKeys)
    {
        if (!enumNames.Contains(key))
        {
            Debug.LogWarning($"[In Save but missing in Enum]: {key}");
        }
    }
}
    private void UpdateDiscoveredCountText()
    {
        if (discoveredCountText != null)
        {
            string count= "";
            if(LocalizationRuntime.CurrentLanguageCode == "ar")
            {
                horizontalLayoutGroup.reverseArrangement = true;
               count = $"{totalAnomalies}/{discoveredCount}";
            }else {
                horizontalLayoutGroup.reverseArrangement = false;
               count = $"{discoveredCount}/{totalAnomalies}";
            }

            

            discoveredCountText.text = $"{count}";
            
    }
}}