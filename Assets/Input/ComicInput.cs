
using UnityEngine;
using UnityEngine.UI;
using DG.Tweening;

public class ComicInput : MonoBehaviour
{
    public static ComicInput instance;

    [Header("Skip")]
    [SerializeField] private float holdDuration = 1f;
    [SerializeField] private Image load;
    [SerializeField] private SceneController sceneController;

    [Header("Buttons Panel")]
    [SerializeField] private CanvasGroup nextPanelCanvasGroup;
    [SerializeField] private float panelFadeDuration = 0.3f;

    [Header("References")]
    [SerializeField] private ComicCutsceneManager controller;

    private float holdTimer;

    private bool isSkip;
    private bool isSkipped;


    private void Awake()
    {
        if (instance == null)
            instance = this;
        else
        {
            Destroy(gameObject);
            return;
        }

        SetPanelVisible(false, true);
    }


    private void OnEnable()
    {
        // Subscribe to ComicCutsceneManager events
        if (controller != null)
        {
            controller.OnPageStarted += HandlePageStarted;
            controller.OnPageReady += HandlePageReady;
            controller.OnPageTransitionStarted += HandlePageTransitionStarted;
        }
    }


    private void Start()
    {
        isSkipped = false;
        isSkip = false;
        holdTimer = 0f;

        // Subscribe to existing New Input System events
        if (InputManager.Instance != null)
        {
            InputManager.Instance.NextEvent += Next;
            InputManager.Instance.SkipEvent += SkipOn;
            InputManager.Instance.SkipEventCancel += SkipOff;
        }
        else
        {
            Debug.LogError("InputManager.Instance is NULL!", this);
        }
    }


    private void OnDisable()
    {
        // Unsubscribe from InputManager
        if (InputManager.Instance != null)
        {
            InputManager.Instance.NextEvent -= Next;
            InputManager.Instance.SkipEvent -= SkipOn;
            InputManager.Instance.SkipEventCancel -= SkipOff;
        }

        // Unsubscribe from ComicCutsceneManager
        if (controller != null)
        {
            controller.OnPageStarted -= HandlePageStarted;
            controller.OnPageReady -= HandlePageReady;
            controller.OnPageTransitionStarted -= HandlePageTransitionStarted;
        }

        if (nextPanelCanvasGroup != null)
            nextPanelCanvasGroup.DOKill();
    }


    #region Input Events

    private void Next()
    {
        if (controller == null)
            return;

        controller.Next();
    }


    private void SkipOn()
    {
        if (isSkipped)
            return;

        isSkip = true;
    }


    private void SkipOff()
    {
        isSkip = false;
    }

    #endregion


    #region Page Events

    private void HandlePageStarted()
    {
        SetPanelVisible(false);
    }


    private void HandlePageReady()
    {
        SetPanelVisible(true);
    }


    private void HandlePageTransitionStarted()
    {
        SetPanelVisible(false);
    }

    #endregion


    #region Update

    private void Update()
    {
        HandleSkip();
    }


    private void HandleSkip()
    {
        if (!isSkip || isSkipped)
        {
            if (load != null && !isSkip)
                load.fillAmount = 0f;

            if (!isSkip)
                holdTimer = 0f;

            return;
        }

        holdTimer += Time.deltaTime;

        if (load != null)
            load.fillAmount = Mathf.Clamp01(holdTimer / holdDuration);

        if (holdTimer >= holdDuration)
        {
            isSkipped = true;
            isSkip = false;

            if (sceneController != null)
                sceneController.SetScene("MainMenu");
        }
    }

    #endregion


    #region Panel Visibility

    private void SetPanelVisible(bool visible, bool instant = false)
    {
        if (nextPanelCanvasGroup == null)
            return;

        nextPanelCanvasGroup.DOKill();

        nextPanelCanvasGroup.interactable = visible;
        nextPanelCanvasGroup.blocksRaycasts = visible;

        if (instant)
        {
            nextPanelCanvasGroup.alpha = visible ? 1f : 0f;
            return;
        }

        nextPanelCanvasGroup.DOFade(
            visible ? 1f : 0f,
            panelFadeDuration
        );
    }

    #endregion
}
