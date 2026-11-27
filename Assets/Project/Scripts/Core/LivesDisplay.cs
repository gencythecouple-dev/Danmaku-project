using TMPro;
using UnityEngine;

public class LivesDisplay : MonoBehaviour
{
    [SerializeField] private PlayerHealth playerHealth;
    [SerializeField] private TMP_Text text;
    [SerializeField] private string prefix = "Lives: ";

    private void Awake()
    {
        if (text == null) text = GetComponent<TMP_Text>();
        if (playerHealth == null) Debug.LogError("LivesDisplay: Player Health is not assigned.", this);
        if (text == null) Debug.LogError("LivesDisplay: Text is not assigned.", this);
    }

    private void OnEnable()
    {
        if (playerHealth != null) playerHealth.LivesChanged += Refresh;
    }

    private void Start()
    {
        if (playerHealth != null) Refresh(playerHealth.Lives);
    }

    private void OnDisable()
    {
        if (playerHealth != null) playerHealth.LivesChanged -= Refresh;
    }

    private void Refresh(int lives)
    {
        if (text != null) text.text = prefix + lives;
    }
}