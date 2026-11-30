using UnityEngine;

public class PopUpAnomaly : AnomalyBase
{
    [SerializeField] GameObject anomaly;


    void Awake()
    {
        SetAnomalyName();
    }
    private void Start()
    {
        anomaly.SetActive(false);

    }
    public override void SetAnomaly()
    {

        anomaly.SetActive(true);

    }


    public override void ResetAnomaly()
    {

        anomaly.SetActive(false);

    }

}
