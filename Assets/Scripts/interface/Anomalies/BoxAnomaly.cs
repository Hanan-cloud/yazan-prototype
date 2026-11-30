using UnityEngine;

public class BoxAnomaly : AnomalyBase
{


    [SerializeField] Animator animator;
    void Awake()
    {
        SetAnomalyName();
    }

    public override void ResetAnomaly()
    {
        
        animator.SetBool("isOpen", false);
    }

    public override void SetAnomaly()
    {
        animator.SetBool("isOpen", true);
    }


}
