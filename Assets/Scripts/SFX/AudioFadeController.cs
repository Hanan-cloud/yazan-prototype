
using UnityEngine;
using System.Collections;

[RequireComponent(typeof(AudioSource))]
public class AudioFadeController : MonoBehaviour
{
    [Header("Fade Settings")]
    [SerializeField] private float fadeInDuration = 2f;
    [SerializeField] private float fadeOutDuration = 2f;

    [Header("Audio Settings")]
    [SerializeField, Range(0f, 1f)] private float targetVolume = 1f;

    private AudioSource audioSource;
    private Coroutine fadeCoroutine;

    private void Awake()
    {
        audioSource = GetComponent<AudioSource>();
    }

    private void Start()
    {
        PlayWithFadeIn();
    }

    public void PlayWithFadeIn()
    {
        if (fadeCoroutine != null)
            StopCoroutine(fadeCoroutine);

        audioSource.volume = 0f;
        audioSource.Play();

        fadeCoroutine = StartCoroutine(
            FadeVolume(0f, targetVolume, fadeInDuration)
        );
    }

    public void FadeOut()
    {
        if (fadeCoroutine != null)
            StopCoroutine(fadeCoroutine);

        fadeCoroutine = StartCoroutine(
            FadeVolume(audioSource.volume, 0f, fadeOutDuration)
        );
    }

    private IEnumerator FadeVolume(float startVolume, float endVolume, float duration)
    {
        if (duration <= 0f)
        {
            audioSource.volume = endVolume;

            if (endVolume == 0f)
                audioSource.Stop();

            yield break;
        }

        float elapsed = 0f;

        while (elapsed < duration)
        {
            elapsed += Time.deltaTime;

            float t = Mathf.Clamp01(elapsed / duration);

            audioSource.volume = Mathf.Lerp(startVolume, endVolume, t);

            yield return null;
        }

        audioSource.volume = endVolume;

        if (endVolume == 0f)
            audioSource.Stop();

        fadeCoroutine = null;
    }
}
