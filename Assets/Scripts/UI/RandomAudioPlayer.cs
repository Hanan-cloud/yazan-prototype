
using UnityEngine;
using System.Collections.Generic;

public class RandomAudioPlayer : MonoBehaviour
{
    [Header("Audio Clips")]
    [SerializeField] private List<AudioClip> audioClips = new List<AudioClip>();

    [Header("Pitch")]
    [SerializeField] private float minPitch = 0.8f;
    [SerializeField] private float maxPitch = 1.2f;

    private AudioSource audioSource;

    private void Awake()
    {
        audioSource = GetComponent<AudioSource>();

        if (audioSource == null)
            audioSource = gameObject.AddComponent<AudioSource>();

        audioSource.playOnAwake = false;
    }

    public void PlayRandomSound()
    {
        // Skip if another sound is playing
        if (audioSource.isPlaying)
            return;


        AudioClip clip = audioClips[Random.Range(0, audioClips.Count)];

        audioSource.pitch = Random.Range(minPitch, maxPitch);
        audioSource.clip = clip;
        audioSource.Play();
    }
}
