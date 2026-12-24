using System.Collections;
using UnityEngine;
using UnityEngine.Video;
using UnityEngine.UI;
using UnityEngine.SceneManagement;
using TMPro;
using AHAKuo.Signalia.LocalizationStandalone.Internal;
using System;
using DG.Tweening;
[System.Serializable]
public class CutsceneSlide
{
    public VideoClip shot;
    public VideoClip loopShot;
    // Number of text keys to show while this slide's loop plays.
    [Min(1)] public int numberOfTexts = 1;
}

public class CutsceneManager : MonoBehaviour
{
    [Header("3 video players (Render Mode = Camera)")]
    [SerializeField] private VideoPlayer playerA;
    [SerializeField] private VideoPlayer playerB;
    [SerializeField] private VideoPlayer playerC;

    [Header("UI")]
    [SerializeField] private TMP_Text storyText;


    [Header("Fade")]
    [SerializeField] private CanvasGroup fadeOverlay;
    [SerializeField] private float fadeDuration = 0.3f;

    [SerializeField] private CutsceneSlide[] slides;
    [SerializeField] private string nextSceneName;
    [SerializeField] private string textKey = "Panel_";

    private SimpleLocalizedText simpleText;

    private VideoPlayer activePlayer;
    private VideoPlayer loopPlayer;
    private VideoPlayer nextPlayer;

    private int index = -1;
    private int currentTextIndex;
    private bool isPlayingLoop = false;

    private int loopForIndex = -1;
    private bool loopPrepared = false;

    private int nextForIndex = -1;
    private bool nextPrepared = false;

    private bool pendingAdvance = false;



    [SerializeField] int trackNumToChangeMusic;
    [SerializeField] AudioClip firstClip;
    [SerializeField] AudioClip SecondClip;
    [SerializeField] AudioSource music;
    const float maxMusic = 0.3f;
    private void Start()
    {
        simpleText = storyText.gameObject.GetComponent<SimpleLocalizedText>();

        music.clip = firstClip;
        music.volume = 0;
        music.Play();
        music.DOFade(maxMusic, 2);
        music.loop = true;


        foreach (var vp in new[] { playerA, playerB, playerC })
        {
            vp.enabled = true;
            vp.isLooping = false;
            vp.targetCameraAlpha = 0f;
            vp.loopPointReached += OnVideoFinished;
        }

        activePlayer = playerA;
        loopPlayer = playerB;
        nextPlayer = playerC;

        fadeOverlay.alpha = 1f;

        StartCoroutine(StartCutscene());
    }
    private void LogState(string where)
    {
        Debug.Log(
            $"[Cutscene] {where} | index={index} (slide {index + 1}) | " +
            $"active={activePlayer.name} loop={loopPlayer.name} next={nextPlayer.name} | " +
            $"isPlayingLoop={isPlayingLoop} loopPrepared={loopPrepared} " +
            $"nextPrepared={nextPrepared} nextForIndex={nextForIndex} pending={pendingAdvance}");
    }
    private void OnDestroy()
    {
        foreach (var vp in new[] { playerA, playerB, playerC })
            vp.loopPointReached -= OnVideoFinished;
    }

    private IEnumerator StartCutscene()
    {
        index = 0;
        LoadActiveDirect(slides[index]);

        yield return new WaitUntil(() => activePlayer.isPlaying);
        yield return Fade(0f);

        PrepareLoop(index);
        PrepareNext(index + 1);
    }

    private void LoadActiveDirect(CutsceneSlide slide)
    {
        isPlayingLoop = false;

        activePlayer.clip = slide.shot;
        activePlayer.isLooping = false;
        activePlayer.prepareCompleted -= OnActivePrepared;
        activePlayer.prepareCompleted += OnActivePrepared;
        activePlayer.Prepare();

        currentTextIndex = 0;
        SetCurrentText();
    }

    private void OnActivePrepared(VideoPlayer vp)
    {
        vp.prepareCompleted -= OnActivePrepared;
        vp.targetCameraAlpha = 1f;
        vp.Play();
    }

    private void PrepareLoop(int forIndex)
    {
        loopForIndex = forIndex;
        loopPrepared = false;
        ResetPlayer(loopPlayer);
        if (slides[forIndex].loopShot == null) return;

        loopPlayer.clip = slides[forIndex].loopShot;
        loopPlayer.isLooping = true;
        loopPlayer.targetCameraAlpha = 0f;
        loopPlayer.prepareCompleted -= OnLoopPrepared;
        loopPlayer.prepareCompleted += OnLoopPrepared;
        loopPlayer.Prepare();
    }

    private void OnLoopPrepared(VideoPlayer vp)
    {
        vp.prepareCompleted -= OnLoopPrepared;
        vp.Play();
        vp.Pause();
        loopPrepared = true;
    }
    private void ResetPlayer(VideoPlayer vp)
    {
        vp.prepareCompleted -= OnLoopPrepared;
        vp.prepareCompleted -= OnNextPrepared;
        vp.prepareCompleted -= OnActivePrepared;
        vp.Stop();
        vp.clip = null;
    }
    private void PrepareNext(int forIndex)
    {
        nextForIndex = forIndex;
        nextPrepared = false;
        ResetPlayer(nextPlayer);
        if (forIndex >= slides.Length) return;

        nextPlayer.clip = slides[forIndex].shot;
        nextPlayer.isLooping = false;
        nextPlayer.targetCameraAlpha = 0f;
        nextPlayer.prepareCompleted -= OnNextPrepared;
        nextPlayer.prepareCompleted += OnNextPrepared;
        nextPlayer.Prepare();
    }

    private void OnNextPrepared(VideoPlayer vp)
    {
        vp.prepareCompleted -= OnNextPrepared;
        vp.Play();
        vp.Pause();
        nextPrepared = true;

        if (pendingAdvance)
        {
            pendingAdvance = false;
            AdvanceToNextSlide();
        }
    }

    private void OnVideoFinished(VideoPlayer vp)
    {
        if (vp != activePlayer) return;
        if (isPlayingLoop) return;

        if (loopPrepared && loopForIndex == index)
        {
            VideoPlayer oldActive = SwapActiveTo(loopPlayer);
            isPlayingLoop = true;

            loopPlayer = oldActive;
            loopPrepared = false;
            loopForIndex = -1;
            LogState("SwitchedToLoop");

        }
    }

    public void OnNextPressed()
    {
        if (currentTextIndex + 1 < Mathf.Max(1, slides[index].numberOfTexts))
        {
            currentTextIndex++;
            SetCurrentText();
            return;
        }

        LogState("NextPressed");
        int target = index + 1;

        if (target >= slides.Length)
        {
            StartCoroutine(EndCutscene());
            return;
        }

        if (nextPrepared && nextForIndex == target)
        {
            AdvanceToNextSlide();
        }
        else
        {
            pendingAdvance = true;
        }
    }

    private void AdvanceToNextSlide()
    {
        int target = index + 1;

        VideoPlayer oldActive = SwapActiveTo(nextPlayer);
        VideoPlayer oldLoop = loopPlayer;

        index = target;

        if (index == trackNumToChangeMusic)
        {
            music.DOFade(0, 2).OnComplete(() =>
            {
                music.Stop();
                music.clip = SecondClip;

                music.Play();
                music.DOFade(maxMusic, 2);
                music.loop = true;


            });
        }
        isPlayingLoop = false;
        currentTextIndex = 0;
        SetCurrentText();

        loopPlayer = oldActive;
        nextPlayer = oldLoop;

        PrepareLoop(index);
        PrepareNext(index + 1);
        LogState("Advanced");
    }

    private void SetCurrentText()
    {
        int keyIndex = 1;
        for (int i = 0; i < index; i++)
            keyIndex += Mathf.Max(1, slides[i].numberOfTexts);

        simpleText.SetKey(textKey + (keyIndex + currentTextIndex));
    }

    private VideoPlayer SwapActiveTo(VideoPlayer newActive)
    {
        newActive.targetCameraAlpha = 1f;
        newActive.Play();

        VideoPlayer oldActive = activePlayer;
        oldActive.targetCameraAlpha = 0f;
        oldActive.Pause();

        activePlayer = newActive;
        return oldActive;
    }

    public IEnumerator EndCutscene()
    {       
        // SteamAchWatcher.instance.SetIntro();
        // SteamAchWatcher.instance.FinishStory();
        
        music.DOFade(0, 0.5f);
        yield return Fade(1f);
        Finish();
    }

    private IEnumerator Fade(float target)
    {
        float start = fadeOverlay.alpha;
        float t = 0f;
        while (t < fadeDuration)
        {
            t += Time.deltaTime;
            fadeOverlay.alpha = Mathf.Lerp(start, target, t / fadeDuration);
            yield return null;
        }
        fadeOverlay.alpha = target;
    }

    private void Finish()
    {
        DOTween.KillAll();
        SceneManager.LoadScene("FullGame");
    }
}

