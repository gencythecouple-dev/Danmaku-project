using UnityEngine;
using UnityEngine.InputSystem;

public static class ControlsSettings
{
    private const string PrefsKey = "controls.overrides";

    public static void Load(PlayerControls controls)
    {
        string json = PlayerPrefs.GetString(PrefsKey, string.Empty);
        if (!string.IsNullOrEmpty(json)) controls.asset.LoadBindingOverridesFromJson(json);
    }

    public static void Save(PlayerControls controls)
    {
        PlayerPrefs.SetString(PrefsKey, controls.asset.SaveBindingOverridesAsJson());
        PlayerPrefs.Save();
    }

    public static void Reset(PlayerControls controls)
    {
        controls.asset.RemoveAllBindingOverrides();
        PlayerPrefs.DeleteKey(PrefsKey);
        PlayerPrefs.Save();
    }
}