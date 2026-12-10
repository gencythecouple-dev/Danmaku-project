using UnityEngine;

public class MainMenu : MonoBehaviour
{
    [SerializeField] private GameObject mainPanel;
    [SerializeField] private GameObject settingsPanel;

    private void Awake()
    {
        if (mainPanel == null) Debug.LogError("MainMenu: Main Panel is not assigned.", this);
        if (settingsPanel == null) Debug.LogError("MainMenu: Settings Panel is not assigned.", this);

        if (mainPanel != null && settingsPanel != null && settingsPanel.transform.IsChildOf(mainPanel.transform))
            Debug.LogError("MainMenu: Settings Panel is inside (or the same as) Main Panel. Make them siblings under the Canvas.", this);
    }

    private void Start()
    {
        ShowMain();
    }

    public void ShowMain()
    {
        SetPanels(true);
    }

    public void ShowSettings()
    {
        SetPanels(false);
    }

    private void SetPanels(bool showMain)
    {
        if (mainPanel == null || settingsPanel == null) return;

        mainPanel.SetActive(showMain);
        settingsPanel.SetActive(!showMain);
    }
}