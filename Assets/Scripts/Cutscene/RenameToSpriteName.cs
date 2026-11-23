using UnityEngine;

//[ExecuteAlways]
[RequireComponent(typeof(SpriteRenderer))]
public class RenameToSpriteName : MonoBehaviour
{
    private void OnValidate()
    {
        RenameObject();
    }

    private void RenameObject()
    {
        SpriteRenderer sr = GetComponent<SpriteRenderer>();

        if (sr != null && sr.sprite != null)
        {
            gameObject.name = sr.sprite.name;
        }
    }
}