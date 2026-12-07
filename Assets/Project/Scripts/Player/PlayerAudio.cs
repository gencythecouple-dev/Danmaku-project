using UnityEngine;

[RequireComponent(typeof(PlayerHealth), typeof(PlayerBomb))]
public class PlayerAudio : MonoBehaviour
{
    [SerializeField] private AudioClip hitSound;
    [SerializeField] private AudioClip extraLifeSound;
    [SerializeField] private AudioClip bombSound;
    [SerializeField, Range(0f, 1f)] private float volume = 1f;

    private PlayerHealth health;
    private PlayerBomb bomb;
    private int lastLives;

    private void Awake()
    {
        health = GetComponent<PlayerHealth>();
        bomb = GetComponent<PlayerBomb>();
    }

    private void OnEnable()
    {
        health.LivesChanged += OnLivesChanged;
        bomb.BombsChanged += OnBombsChanged;
    }

    private void Start()
    {
        lastLives = health.Lives;
    }

    private void OnDisable()
    {
        health.LivesChanged -= OnLivesChanged;
        bomb.BombsChanged -= OnBombsChanged;
    }

    private void OnLivesChanged(int lives)
    {
        SfxPlayer.Play(lives < lastLives ? hitSound : extraLifeSound, volume);
        lastLives = lives;
    }

    private void OnBombsChanged(int bombs)
    {
        SfxPlayer.Play(bombSound, volume);
    }
}