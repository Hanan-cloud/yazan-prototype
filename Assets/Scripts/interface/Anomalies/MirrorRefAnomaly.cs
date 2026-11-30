using UnityEngine;
[RequireComponent(typeof(AnomalyNameSetter))]
public class MirrorRefAnomaly : AnomalyBase
{

    [SerializeField] GameObject mirrorRef;

    void Awake()
    {
        SetAnomalyName();
    }
    private void Start()
{        mirrorRef.SetActive(true);

    }

    public  override void ResetAnomaly()
    {
        mirrorRef.SetActive(true);

    }

    public override void SetAnomaly()
    {
        mirrorRef.SetActive(false);
    }


   

}
