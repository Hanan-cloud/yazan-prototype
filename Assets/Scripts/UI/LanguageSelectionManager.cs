
using System.Collections;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public class LanguageSelectionManager : MonoBehaviour
{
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
    [SerializeField] private float fadeDuration = 0.5f;

    private const string LanguageSelectedKey = "LanguageSelectedOnStart";

    private bool isTransitioning = false;

    private void Start()
    {
        if (PlayerPrefs.GetInt(LanguageSelectedKey, 0) == 0)
        {
            // First time: Show language selection
            languageCanvas.SetActive(true);
            mainMenuCanvas.SetActive(false);

            languageCanvasGroup.alpha = 1f;
            languageCanvasGroup.interactable = true;
            languageCanvasGroup.blocksRaycasts = true;

            StartCoroutine(SetSelectedButton(languageSelectedButton));
        }
        else
        {
            // Returning player: Show main menu
            languageCanvas.SetActive(false);
            mainMenuCanvas.SetActive(true);

            mainMenuCanvasGroup.alpha = 1f;
            mainMenuCanvasGroup.interactable = true;
            mainMenuCanvasGroup.blocksRaycasts = true;

            StartCoroutine(SetSelectedButton(startButton));
        }
    }

    // Call this function from your Confirm / Continue button
    public void ConfirmLanguage()
    {
        if (isTransitioning)
            return;

        // Apply the selected language
        onConfirmLanguage?.Invoke();

        // Save that the player has selected a language
        PlayerPrefs.SetInt(LanguageSelectedKey, 1);
        PlayerPrefs.Save();

        StartCoroutine(ShowMainMenu());
    }

    private IEnumerator ShowMainMenu()
    {
        isTransitioning = true;

        // Fade out language canvas
        yield return StartCoroutine(FadeCanvas(
            languageCanvasGroup, 1f, 0f));

        languageCanvas.SetActive(false);

        // Show main menu
        mainMenuCanvas.SetActive(true);

        mainMenuCanvasGroup.alpha = 0f;
        mainMenuCanvasGroup.interactable = false;
        mainMenuCanvasGroup.blocksRaycasts = false;

        yield return StartCoroutine(FadeCanvas(
            mainMenuCanvasGroup, 0f, 1f));

        mainMenuCanvasGroup.interactable = true;
        mainMenuCanvasGroup.blocksRaycasts = true;

        // Select Start button
        yield return StartCoroutine(SetSelectedButton(startButton));

        isTransitioning = false;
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

        EventSystem.current.SetSelectedGameObject(null);

        if (button != null && button.gameObject.activeInHierarchy)
        {
            EventSystem.current.SetSelectedGameObject(button.gameObject);
        }
    }
}
