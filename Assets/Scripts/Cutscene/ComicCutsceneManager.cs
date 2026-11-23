
using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;
using TMPro;
using DG.Tweening;
using AHAKuo.Signalia.LocalizationStandalone.Internal;

public class ComicCutsceneManager : MonoBehaviour
{
    [Header("Pages")]
    [SerializeField] private List<ComicPage> pages = new List<ComicPage>();

    [Header("Localization")]
    [SerializeField] private TextMeshProUGUI textDisplay;
    [SerializeField] private string textKey = "Comic_";

    private SimpleLocalizedText simpleText;

    [Header("Sprite Animation")]
    [SerializeField] private float imageFadeDuration = 0.5f;
    [SerializeField] private float imageDelay = 0.3f;

    [Header("Image Fade In")]
    [SerializeField] private Ease imageFadeInEase = Ease.OutQuad;

    [Header("Image Fade Out")]
    [SerializeField] private float pageFadeOutDuration = 0.5f;
    [SerializeField] private Ease imageFadeOutEase = Ease.InQuad;

    [Header("Text Animation")]
    [SerializeField] private float textFadeDuration = 0.25f;

    [Header("Events")]
    public UnityEvent onCutsceneFinished;

    // Events for ComicInput
    public event Action OnPageStarted;
    public event Action OnPageReady;
    public event Action OnPageTransitionStarted;

    // Current State
    private int currentPageIndex = -1;
    private int currentTextIndex = 0;

    private bool isTransitioning = false;
    private bool waitingForInput = false;

    private void Awake()
    {
        if (textDisplay != null)
            simpleText = textDisplay.GetComponent<SimpleLocalizedText>();

        if (simpleText == null)
        {
            Debug.LogError(
                "SimpleLocalizedText component is missing from Text Display.",
                this
            );
        }
    }

    private void Start()
    {
        InitializeCutscene();
        StartCoroutine(PlayPageRoutine(0));
    }

    #region Initialization

    private void InitializeCutscene()
    {
        foreach (ComicPage page in pages)
        {
            if (page == null || page.images == null)
                continue;

            int count = page.images.Count;

            for (int i = 0; i < count; i++)
            {
                ComicImage image = page.images[i];

                if (image == null || image.spriteRenderer == null)
                    continue;

                SetSpriteAlpha(image.spriteRenderer, 0);
            }
        }

        if (textDisplay != null)
            SetTextAlpha(0);
    }

    #endregion

    #region Page Animation

    private IEnumerator PlayPageRoutine(int pageIndex)
    {
        isTransitioning = true;
        waitingForInput = false;

        OnPageStarted?.Invoke();

        if (pageIndex >= pages.Count)
        {
            FinishCutscene();
            yield break;
        }

        ComicPage page = pages[pageIndex];

        if (page == null)
        {
            currentPageIndex = pageIndex;
            yield return PlayPageRoutine(pageIndex + 1);
            yield break;
        }

        currentPageIndex = pageIndex;
        currentTextIndex = 0;

        int imageCount = page.images != null
            ? page.images.Count
            : 0;

        // Show sprites one by one
        for (int i = 0; i < imageCount; i++)
        {
            ComicImage image = page.images[i];

            if (image == null || image.spriteRenderer == null)
                continue;

            yield return ShowImage(image);

            if (imageDelay > 0)
                yield return new WaitForSeconds(imageDelay);
        }

        // Show first localized text
        if (page.numberOfTexts > 0)
        {
            SetCurrentText();

            if (textDisplay != null)
                yield return FadeText(1).WaitForCompletion();

            waitingForInput = true;
            isTransitioning = false;

            OnPageReady?.Invoke();
        }
        else
        {
            // No texts: wait for player input
            waitingForInput = true;
            isTransitioning = false;

            OnPageReady?.Invoke();
        }
    }

    private IEnumerator ShowImage(ComicImage image)
    {
        SpriteRenderer sprite = image.spriteRenderer;

        SetSpriteAlpha(sprite, 0);

        Tween tween = DOTween.To(
            () => sprite.color.a,
            value => SetSpriteAlpha(sprite, value),
            1f,
            imageFadeDuration
        ).SetEase(imageFadeInEase);

        yield return tween.WaitForCompletion();
    }

    #endregion

    #region Next Input

    public void Next()
{
    if (!waitingForInput || isTransitioning)
        return;

    ComicPage page = pages[currentPageIndex];

    if (page == null)
        return;

    waitingForInput = false;
    isTransitioning = true;

    // No texts: Next moves directly to the next page
    if (page.numberOfTexts <= 0)
    {
        StartCoroutine(GoToNextPageRoutine());
        return;
    }

    // Check if there are more texts
    if (currentTextIndex < page.numberOfTexts - 1)
    {
        StartCoroutine(ShowNextTextRoutine());
    }
    else
    {
        StartCoroutine(GoToNextPageRoutine());
    }
}
    private IEnumerator ShowNextTextRoutine()
    {
        // Fade out current text
        if (textDisplay != null)
            yield return FadeText(0).WaitForCompletion();

        currentTextIndex++;

        // Load next localized text
        SetCurrentText();

        // Fade in next text
        if (textDisplay != null)
            yield return FadeText(1).WaitForCompletion();

        waitingForInput = true;
        isTransitioning = false;
    }

    #endregion

    #region Localization

    private void SetCurrentText()
    {
        if (simpleText == null)
            return;

        int keyIndex = 1;

        // Calculate the first key index of the current page
        for (int i = 0; i < currentPageIndex; i++)
        {
            if (pages[i] != null)
                keyIndex += Mathf.Max(0, pages[i].numberOfTexts);
        }

        // Add current text index
        keyIndex += currentTextIndex;

        simpleText.SetKey(textKey + keyIndex);
    }

    #endregion

    #region Page Transition

    private IEnumerator GoToNextPageRoutine()
    {
        isTransitioning = true;
        waitingForInput = false;

        OnPageTransitionStarted?.Invoke();

        // Fade out text
        if (textDisplay != null && textDisplay.color.a > 0)
            yield return FadeText(0).WaitForCompletion();

        // Fade out current page sprites
        if (currentPageIndex >= 0 &&
            currentPageIndex < pages.Count)
        {
            ComicPage page = pages[currentPageIndex];

            if (page != null)
                yield return FadeOutPage(page);
        }

        int nextPageIndex = currentPageIndex + 1;

        if (nextPageIndex >= pages.Count)
        {
            FinishCutscene();
            yield break;
        }

        yield return PlayPageRoutine(nextPageIndex);
    }

    private IEnumerator FadeOutPage(ComicPage page)
    {
        if (page.images == null)
            yield break;

        Sequence sequence = DOTween.Sequence();

        int imageCount = page.images.Count;

        for (int i = 0; i < imageCount; i++)
        {
            ComicImage image = page.images[i];

            if (image == null || image.spriteRenderer == null)
                continue;

            SpriteRenderer sprite = image.spriteRenderer;

            sequence.Join(
                DOTween.To(
                    () => sprite.color.a,
                    value => SetSpriteAlpha(sprite, value),
                    0f,
                    pageFadeOutDuration
                ).SetEase(imageFadeOutEase)
            );
        }

        if (sequence.Duration() > 0)
            yield return sequence.WaitForCompletion();
    }

    #endregion

    #region Text Animation

    private Tween FadeText(float targetAlpha)
    {
        if (textDisplay == null)
            return null;

        return DOTween.To(
            () => textDisplay.color.a,
            SetTextAlpha,
            targetAlpha,
            textFadeDuration
        );
    }

    private void SetTextAlpha(float alpha)
    {
        if (textDisplay == null)
            return;

        Color color = textDisplay.color;
        color.a = alpha;

        textDisplay.color = color;
    }

    #endregion

    #region Helpers

    private void SetSpriteAlpha(SpriteRenderer sprite, float alpha)
    {
        if (sprite == null)
            return;

        Color color = sprite.color;
        color.a = alpha;

        sprite.color = color;
    }

    private void FinishCutscene()
    {
        waitingForInput = false;
        isTransitioning = true;

        Debug.Log("Comic Cutscene Finished!");

        SteamAchWatcher.instance.SetOutro();
        SteamAchWatcher.instance.FinishStory();

        onCutsceneFinished?.Invoke();
    }

    #endregion

    private void OnDisable()
    {
        if (textDisplay != null)
            textDisplay.DOKill();

        foreach (ComicPage page in pages)
        {
            if (page == null || page.images == null)
                continue;

            foreach (ComicImage image in page.images)
            {
                if (image != null && image.spriteRenderer != null)
                    image.spriteRenderer.DOKill();
            }
        }
    }
}
