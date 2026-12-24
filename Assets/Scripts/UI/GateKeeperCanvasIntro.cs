using UnityEngine;
using System.Collections;
using System.Collections.Generic;
public class GateKeeperCanvasIntro : MonoBehaviour
{

    [SerializeField] private GameObject storyCanvas;
    [SerializeField] private Collider2D openingTriggerZone;

    [SerializeField] private GameObject npcInteractionTrigger;
    [SerializeField] private GameObject npcInteractionCanvas;

    private bool isPlayerInside = false;
    private bool isStoryDismissed = false;

    private void Start()
    {



        if (storyCanvas != null)
        {
            storyCanvas.SetActive(true);
        }

        if (openingTriggerZone != null)
        {
            openingTriggerZone.enabled = true;
        }

        if (npcInteractionTrigger != null)
        {
            npcInteractionTrigger.SetActive(false);
        }

                if (InputManager.Instance != null)
        {
            InputManager.Instance.InteractionEvent += DismissOpeningStory;
            
        }



    }


    private void OnDisable()
    {
        if (InputManager.Instance != null)
        {
            InputManager.Instance.InteractionEvent -= DismissOpeningStory;
            ;
        }
    }


    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (isStoryDismissed) return;

        if (collision.CompareTag("Player"))
        {
            isPlayerInside = true;
        }
    }

    private void OnTriggerExit2D(Collider2D collision)
    {
        if (isStoryDismissed) return;

        if (collision.CompareTag("Player"))
        {
            isPlayerInside = false;
            DismissOpeningStory();
        }
    }

    private void DismissOpeningStory()
    {
        if (isStoryDismissed) return;

        isStoryDismissed = true;
        isPlayerInside = false;



        if (storyCanvas != null)
        {
            storyCanvas.SetActive(false);
        }

        if (npcInteractionTrigger != null)
        {
            npcInteractionTrigger.SetActive(true);
        }

        if (openingTriggerZone != null)
        {
            openingTriggerZone.enabled = false;
        }
        npcInteractionCanvas.SetActive(false);
        gameObject.SetActive(false);


    }
}
