using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering.Universal;

public class LanternFlameAnomaly : AnomalyBase
{

    //[SerializeField]
    //private AnomalyList anomalyName;

    //public AnomalyList AnomalyName
    //{
    //    get => anomalyName;
    //}


    [SerializeField] Color originalColor;
    [SerializeField] Color anomalyColor;

    [SerializeField] List<Light2D> flames;
    [SerializeField] List<Animator> flamesAnim;

    private void Awake()
    {
        SetAnomalyName();
    }


 
    public override void ResetAnomaly()
    {
        foreach (Light2D light in flames) { 
        
            light.color= originalColor;
            
        }

        foreach (Animator anim in flamesAnim)
        {
            anim.SetBool("isGreen", false);
        }
    }

    public override void SetAnomaly()
    {
        foreach (Light2D light in flames)
        {

            light.color = anomalyColor;
        }

        foreach (Animator anim in flamesAnim)
        {
            anim.SetBool("isGreen", true);
        }
    }

}
