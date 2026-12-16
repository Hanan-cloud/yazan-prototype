using UnityEngine;

public class SelectBtwObjects : AnomalyBase
{


[SerializeField] GameObject[] objectsToSelectFrom;
GameObject selectedObject;

    void Awake()
    {
        SetAnomalyName();

    }
    public override void ResetAnomaly()
    {
        selectedObject.SetActive(false);
    }

    public override void SetAnomaly()
    {
        selectedObject = objectsToSelectFrom[Random.Range(0, objectsToSelectFrom.Length)];
        selectedObject.SetActive(true);
    }
}
