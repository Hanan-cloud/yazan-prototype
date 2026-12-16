using UnityEngine;
using System.Collections.Generic;
using System.Collections;
using UnityEngine.SceneManagement;


public class SteamAchWatcher : MonoBehaviour
{
    public static SteamAchWatcher instance;

    WaitForSeconds wait1s = new WaitForSeconds(1);

    bool doesPlayerMistake= false;
    bool allAnomaliesAchGiven =false;


    int timer = 0;
    [SerializeField] int timeToComplete = 300;

    private void Awake()
    {
        if (instance == null)
        instance = this;
        else Destroy(gameObject);
    }

    void Start()
    {
        // Debug.Log($"check story and lore intro outro: {ES3.Load("ReadenLore", 0)} {ES3.Load("Intro", 0)} {ES3.Load("Outro", 0)}");
        // SteamAch.instance.SetAchievment(SteamAch.AchievKey.StoryLore);
        // SteamAch.instance.SetAchievment(SteamAch.AchievKey.NoMistake);
        // SteamAch.instance.SetAchievment(SteamAch.AchievKey.FastRun);
        // SteamAch.instance.SetAchievment(SteamAch.AchievKey.FinishGame);
        // SteamAch.instance.SetAchievment(SteamAch.AchievKey.AllAnomalies);

        if(SceneManager.GetActiveScene().name == "FullGame")
        {
         StartCoroutine(Timer());
        }
     
        doesPlayerMistake= false;
        timer = 0;

        if (SteamManager.Initialized && SteamAch.instance != null)
        allAnomaliesAchGiven = SteamAch.instance.IsAchieved(SteamAch.AchievKey.AllAnomalies);
        //Debug.Log($"allAnomaliesAchGiven: {allAnomaliesAchGiven}");

    }

    public void PlayerMistake()
    {
        doesPlayerMistake = true;
    }

    IEnumerator Timer()
    {

        yield return wait1s;
        timer++;


    }


    public void CheckOnEndAch()
    {

        StopCoroutine(Timer());

    if (!SteamManager.Initialized) return;

    SteamAch.instance.SetAchievment(SteamAch.AchievKey.FinishGame);

    if (doesPlayerMistake== false)
        SteamAch.instance.SetAchievment(SteamAch.AchievKey.NoMistake);

    if (timer <= timeToComplete)
        SteamAch.instance.SetAchievment(SteamAch.AchievKey.FastRun);


    }



[ContextMenu("All anomaly ach")]
public void AllAnomaliesDiscovered()
{
    if (allAnomaliesAchGiven) return;
    if (!SteamManager.Initialized) return;

    SteamAch.instance.SetAchievment(SteamAch.AchievKey.AllAnomalies);
    allAnomaliesAchGiven = true;
}




    // [ContextMenu("check")]
    // public void check()
    // {

    //     //SteamAch.instance.Checkkkk(SteamAch.AchievKey.AllAnomalies);

    // }

    [ContextMenu("clear All anomaly ach")]
    public void ClearAllAnomaliesDiscovered()
    {

        SteamAch.instance.ClearAchievement(SteamAch.AchievKey.AllAnomalies);


    }


    public void FinishStory()
    {
      
        if (!SteamManager.Initialized) return;

        if(ES3.Load("ReadenLore", false) == true &&
           ES3.Load("Intro", false) == true &&
            ES3.Load("Outro", false) == true)
         {
            SteamAch.instance.SetAchievment(SteamAch.AchievKey.StoryLore);
         }
    }


    public void SetReadenLore()
    {
        ES3.Save("ReadenLore", true);
    }

    public void SetIntro()
    {
        ES3.Save("Intro", true);
    }

    public void SetOutro()
    {
        ES3.Save("Outro", true);
    }

}
