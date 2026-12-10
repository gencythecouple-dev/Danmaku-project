using TMPro;
using UnityEngine;
using UnityEngine.UI;

[RequireComponent(typeof(TMP_Text))]
public class SliderValueLabel : MonoBehaviour
{
    [SerializeField] private Slider slider;

    private TMP_Text label;
    private int shown = -1;

    private void Awake()
    {
        label = GetComponent<TMP_Text>();
    }

    private void Update()
    {
        if (slider == null) return;

        int percent = Mathf.RoundToInt(slider.value * 100f);
        if (percent == shown) return;

        shown = percent;
        label.text = percent + "%";
    }
}