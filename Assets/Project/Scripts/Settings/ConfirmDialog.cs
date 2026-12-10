using System;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class ConfirmDialog : MonoBehaviour
{
    [SerializeField] private TMP_Text message;
    [SerializeField] private Button yesButton;
    [SerializeField] private Button noButton;

    private Action onYes;
    private Action onNo;

    private void Awake()
    {
        yesButton.onClick.AddListener(Confirm);
        noButton.onClick.AddListener(Decline);
    }

    public void Show(string text, Action yes, Action no)
    {
        message.text = text;
        onYes = yes;
        onNo = no;
        gameObject.SetActive(true);
    }

    private void Confirm()
    {
        gameObject.SetActive(false);
        onYes?.Invoke();
    }

    private void Decline()
    {
        gameObject.SetActive(false);
        onNo?.Invoke();
    }
}