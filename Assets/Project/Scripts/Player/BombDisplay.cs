using TMPro;
using UnityEngine;

public class BombsDisplay : MonoBehaviour
{
    [SerializeField] private PlayerBomb playerBomb;
    [SerializeField] private TMP_Text text;
    [SerializeField] private string prefix = "Bombs: ";

    private void Awake()
    {
        if (text == null) text = GetComponent<TMP_Text>();
        if (playerBomb == null) Debug.LogError("BombsDisplay: Player Bomb is not assigned.", this);
        if (text == null) Debug.LogError("BombsDisplay: Text is not assigned.", this);
    }

    private void OnEnable()
    {
        if (playerBomb != null) playerBomb.BombsChanged += Refresh;
    }

    private void Start()
    {
        if (playerBomb != null) Refresh(playerBomb.Bombs);
    }

    private void OnDisable()
    {
        if (playerBomb != null) playerBomb.BombsChanged -= Refresh;
    }

    private void Refresh(int bombs)
    {
        if (text != null) text.text = prefix + bombs;
    }
}