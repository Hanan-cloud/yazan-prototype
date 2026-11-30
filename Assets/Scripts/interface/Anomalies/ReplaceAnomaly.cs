using UnityEngine;

public class ReplaceAnomaly : AnomalyBase
{


    [SerializeField] GameObject originalObject;
    [SerializeField] GameObject anomalyObject;


    void Awake()
    {
        SetAnomalyName();
    }
    private void Start()
    {
        anomalyObject.SetActive(false);

    }
    public override void SetAnomaly()
    {
        anomalyObject.SetActive(true);
        originalObject.SetActive(false);

    }


    public override void ResetAnomaly()
    {

        if(anomalyObject!=null)
        anomalyObject.SetActive(false);
        if(originalObject!=null)
        originalObject.SetActive(true);

    }


}
