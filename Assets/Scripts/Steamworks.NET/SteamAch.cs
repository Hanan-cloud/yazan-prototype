
using UnityEngine;
using Steamworks;
using System.Collections.Generic;

public class SteamAch : MonoBehaviour
{
    public static SteamAch instance;

    protected Callback<GameOverlayActivated_t> m_GameOverlayActivated;

    public enum AchievKey
    {
        FinishGame,
        AllAnomalies,
        StoryLore,
        NoMistake,
        FastRun
    }

    private Dictionary<AchievKey, string> Achievements = new Dictionary<AchievKey, string>()
    {
        { AchievKey.FinishGame,   "FINISH_GAME" },
        { AchievKey.AllAnomalies, "DISCOVER_ALL_ANOMALIES" },
        { AchievKey.StoryLore,    "STORY_LORE" },
        { AchievKey.NoMistake,    "NO_MISTAKE" },
        { AchievKey.FastRun,      "FAST_RUN" },
    };

    private void Awake()
    {
        if (instance == null)
        {
            instance = this;
            DontDestroyOnLoad(gameObject);
        }
        else if (instance != this)
        {
            Destroy(gameObject);
        }
    }

    private void Start()
    {
        if (SteamManager.Initialized)
        {
            m_GameOverlayActivated =
                Callback<GameOverlayActivated_t>.Create(OnGameOverlayActivated);
        }
    }

    private void OnGameOverlayActivated(GameOverlayActivated_t callback)
    {
        Time.timeScale = callback.m_bActive != 0 ? 0f : 1f;
    }

    // Unlock achievement
    public void SetAchievment(AchievKey key)
    {
        if (!SteamManager.Initialized) return;

        if (!Achievements.TryGetValue(key, out string achId)) return;

        if (!SteamUserStats.GetAchievement(achId, out bool achievementCompleted))
        {

            return;

        }

        if (achievementCompleted) return;
        if (SteamUserStats.SetAchievement(achId))
        {
            SteamUserStats.StoreStats();
        }
    }

    // Check if achievement is unlocked
    public bool IsAchieved(AchievKey key)
    {
        if (!SteamManager.Initialized) return false;

        if (!Achievements.TryGetValue(key, out string achId)) return false;

        if (SteamUserStats.GetAchievement(achId, out bool isUnlocked))
            return isUnlocked;

        return false;
    }

    // Reset one achievement
    public void ClearAchievement(AchievKey key)
    {
        if (!SteamManager.Initialized) return;

        if (!Achievements.TryGetValue(key, out string achId)) return;

        SteamUserStats.ClearAchievement(achId);
        SteamUserStats.StoreStats();
    }

    // Reset ALL achievements
    [ContextMenu("Clear All Achievements")]
    public void ClearAllAchievements()
    {
        if (!SteamManager.Initialized) return;

        foreach (var achievement in Achievements)
        {
            SteamUserStats.ClearAchievement(achievement.Value);
        }

        SteamUserStats.StoreStats();

        Debug.Log("[Steam] All achievements cleared.");
    }

    // Print ALL achievements and their status
    [ContextMenu("Print All Achievements")]
    public void PrintAllAchievements()
    {
        if (!SteamManager.Initialized) return;

        foreach (var achievement in Achievements)
        {
            bool success = SteamUserStats.GetAchievement(
                achievement.Value, out bool isUnlocked);

            if (success)
            {
                Debug.Log(
                    $"{achievement.Key} ({achievement.Value}): " +
                    (isUnlocked ? "UNLOCKED" : "LOCKED")
                );
            }
            else
            {
                Debug.LogWarning(
                    $"Failed to retrieve achievement: {achievement.Value}"
                );
            }
        }
    }
}
