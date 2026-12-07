using System.Collections.Generic;
using UnityEngine;

[RequireComponent(typeof(AudioSource))]
public class SfxPlayer : MonoBehaviour
{
    [SerializeField, Min(0f)] private float minInterval = 0.08f;

    private readonly Dictionary<AudioClip, float> lastPlayed = new Dictionary<AudioClip, float>();
    private AudioSource source;

    public static SfxPlayer Current { get; private set; }

    private void Awake()
    {
        Current = this;
        source = GetComponent<AudioSource>();
        source.playOnAwake = false;
    }

    private void OnDestroy()
    {
        if (Current == this) Current = null;
    }

    public static void Play(AudioClip clip, float volume = 1f)
    {
        if (Current != null) Current.PlayInternal(clip, volume);
    }

    private void PlayInternal(AudioClip clip, float volume)
    {
        if (clip == null) return;

        float now = Time.unscaledTime;
        if (lastPlayed.TryGetValue(clip, out float last) && now - last < minInterval) return;

        lastPlayed[clip] = now;
        source.PlayOneShot(clip, volume);
    }
}