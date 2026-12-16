using System;
using System.Collections;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.UI;
using UnityEngine.UI;

public class LanguageSelectionManager : MonoBehaviour
{
    [SerializeField] private InputActionReference ConfirmLanguageAction;
    [SerializeField] private InputSystemUIInputModule uiInputModule;

    [Header("Canvases")]
    [SerializeField] private GameObject languageCanvas;
    [SerializeField] private CanvasGroup languageCanvasGroup;

    [SerializeField] private GameObject mainMenuCanvas;
    [SerializeField] private CanvasGroup mainMenuCanvasGroup;

    [Header("Selected Buttons")]
    [SerializeField] private Selectable languageSelectedButton;
    [SerializeField] private Selectable startButton;

    [Header("Language Settings")]
    [SerializeField] private UnityEvent onConfirmLanguage;

    [Header("Fade Settings")]
    [SerializeField] private float fadeDuration = 0.2f;

    private const string LanguageSelectedKey = "LanguageSelectedOnStart";

    private bool isTransitioning = false;

    bool isConfirmed = false;

    private void OnEnable()
    {
        if (ConfirmLanguageAction != null)
        {
            ConfirmLanguageAction.action.Enable();
            ConfirmLanguageAction.action.performed += OnConfirmLanguagePerformed;
        }
    }

    private void OnDisable()
    {
        if (ConfirmLanguageAction != null)
        {
            ConfirmLanguageAction.action.performed -= OnConfirmLanguagePerformed;
            ConfirmLanguageAction.action.Disable();
        }
    }

    private void OnConfirmLanguagePerformed(InputAction.CallbackContext context)
    {
        ConfirmLanguage();
    }

    private void Start()
    {
        if (PlayerPrefs.GetInt(LanguageSelectedKey, 0) == 0)
        {
            languageCanvas.SetActive(true);
            mainMenuCanvas.SetActive(false);

            languageCanvasGroup.alpha = 1f;
            languageCanvasGroup.interactable = true;
            languageCanvasGroup.blocksRaycasts = true;

            SetNavigationEnabled(false);
            StartCoroutine(SetSelectedButton(languageSelectedButton));
        }
        else
        {
            languageCanvas.SetActive(false);
            mainMenuCanvas.SetActive(true);

            mainMenuCanvasGroup.alpha = 1f;
            mainMenuCanvasGroup.interactable = true;
            mainMenuCanvasGroup.blocksRaycasts = true;

            SetNavigationEnabled(true);
            StartCoroutine(SetSelectedButton(startButton));
isConfirmed = true;
        }
    }

    public void ConfirmLanguage()
    {if (isConfirmed) return;
        isConfirmed = true;
        if (isTransitioning)
            return;

        onConfirmLanguage?.Invoke();

        PlayerPrefs.SetInt(LanguageSelectedKey, 1);
        PlayerPrefs.Save();

        StartCoroutine(ShowMainMenu());
    }

    private IEnumerator ShowMainMenu()
    {
        isTransitioning = true;

        yield return StartCoroutine(FadeCanvas(
            languageCanvasGroup, 1f, 0f));

        languageCanvas.SetActive(false);

        mainMenuCanvas.SetActive(true);

        mainMenuCanvasGroup.alpha = 0f;
        mainMenuCanvasGroup.interactable = false;
        mainMenuCanvasGroup.blocksRaycasts = false;

        yield return StartCoroutine(FadeCanvas(
            mainMenuCanvasGroup, 0f, 1f));

        mainMenuCanvasGroup.interactable = true;
        mainMenuCanvasGroup.blocksRaycasts = true;

        SetNavigationEnabled(true);
        yield return StartCoroutine(SetSelectedButton(startButton));

        isTransitioning = false;

        gameObject.SetActive(false);
    }

    private void SetNavigationEnabled(bool enabled)
    {
        if (uiInputModule == null || uiInputModule.move == null)
            return;

        if (enabled)
            uiInputModule.move.action.Enable();
        else
            uiInputModule.move.action.Disable();
    }

    private IEnumerator FadeCanvas(CanvasGroup canvasGroup,
        float startAlpha, float targetAlpha)
    {
        float elapsed = 0f;

        canvasGroup.alpha = startAlpha;

        while (elapsed < fadeDuration)
        {
            elapsed += Time.unscaledDeltaTime;

            canvasGroup.alpha = Mathf.Lerp(
                startAlpha,
                targetAlpha,
                elapsed / fadeDuration
            );

            yield return null;
        }

        canvasGroup.alpha = targetAlpha;
    }

    private IEnumerator SetSelectedButton(Selectable button)
    {
        yield return null;

        if (EventSystem.current != null)
            EventSystem.current.SetSelectedGameObject(null);

        if (button != null && button.gameObject.activeInHierarchy && EventSystem.current != null)
        {
            EventSystem.current.SetSelectedGameObject(button.gameObject);
        }
    }
}