
using UnityEngine;
using DG.Tweening;
using UnityEngine.SceneManagement;
using UnityEngine.Events;

public class CreditsScroll : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private RectTransform creditsText;

    [Header("Scroll Settings")]
    [SerializeField] private float duration = 40f;
    [SerializeField] private float extraDistance = 500f;
    [SerializeField] private UnityEvent onCreditsFinished;
    private Vector2 startPosition;
    private Tween scrollTween;

    private void Awake()
    {
        if (creditsText != null)
            startPosition = creditsText.anchoredPosition;

            if(SceneManager.GetActiveScene().name == "Credits")
            {
                OpenCredits();
            }
    }

    public void OpenCredits()
    {
        gameObject.SetActive(true);

        // Wait until the Canvas is enabled and its layout is updated.
        Canvas.ForceUpdateCanvases();

        scrollTween?.Kill();

        creditsText.anchoredPosition = startPosition;

        float distance = creditsText.rect.height + extraDistance;

        scrollTween = creditsText
            .DOAnchorPosY(startPosition.y + distance, duration)
            .SetDelay(2f)
            .SetEase(Ease.Linear)
            .SetUpdate(true).OnComplete(() =>
            {
                onCreditsFinished?.Invoke();
            });
    }

    public void CloseCredits()
    {
        scrollTween?.Kill();
        scrollTween = null;

        gameObject.SetActive(false);
    }

    private void OnDisable()
    {
        scrollTween?.Kill();
        scrollTween = null;
    }

    private void OnDestroy()
    {
        scrollTween?.Kill();
    }
}
