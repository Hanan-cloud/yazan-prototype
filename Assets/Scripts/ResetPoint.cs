using System;
using UnityEngine;

public class ResetPoint : MonoBehaviour
{
    [SerializeField] GameObject RunStarterLeft;
    [SerializeField] GameObject RunStarterRight;

    public static Action OnNailsFalls;
    public static Action OnNailsReset;


    bool playerInTrigger = true;

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("Player"))
        {
            if(playerInTrigger== true)  return;
            playerInTrigger = true;
           
            {


                // I Only care if the player dir = coorect dir
                if (PlayerController.Instance.PlayerCurrentDir == RunManager.Instance.CorrectDirection)
                {

                    // Debug.Log("n-1");
                    GameManager.Instance.NailFalls();
                    OnNailsFalls?.Invoke();

                    AnomallyManager.Instance.ResetAnomaly(true);
                    // n-1 
                    //progress

                }
                else
                {
                    // reset
                    //n=10
                   // Debug.Log("n=10");
                    GameManager.Instance.NailsReset();
                    OnNailsReset?.Invoke();
                    // SteamAchWatcher.instance.PlayerMistake();
                    AnomallyManager.Instance.ResetAnomaly();


                }

            }


        }
    }

    private void OnTriggerExit2D(Collider2D collision)
    {
        if (collision.CompareTag("Player"))
        {
            playerInTrigger= false;
            // Set Anomaly proability
            AnomallyManager.Instance.SetAnomalyProbability();
            if (RunStarterLeft != null && RunStarterRight != null)
            {
                RunStarterLeft.SetActive(true);
                RunStarterRight.SetActive(true);
            }
 

            this.gameObject.SetActive(false);


        }
    }

}
