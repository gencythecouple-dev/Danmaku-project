using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;

public class RebindMenu : MonoBehaviour
{
    [SerializeField] private RebindRow rowPrefab;
    [SerializeField] private Transform rowContainer;
    [SerializeField] private ConfirmDialog confirmDialog;

    private readonly List<RebindRow> rows = new List<RebindRow>();
    private PlayerControls controls;

    private void Awake()
    {
        controls = new PlayerControls();
        ControlsSettings.Load(controls);

        if (confirmDialog == null) Debug.LogError("RebindMenu: Confirm Dialog is not assigned.", this);
        else confirmDialog.gameObject.SetActive(false);

        AddRows(controls.Player.Move);
        AddRows(controls.Player.Focus);
        AddRows(controls.Player.Bomb);
    }

    private void OnDestroy()
    {
        controls.Dispose();
    }

    public void ResetToDefaults()
    {
        ControlsSettings.Reset(controls);
        RefreshAll();
    }

    public void ResolveRebind(RebindRow row, InputAction action, int index, string previousOverride, string previousPath)
    {
        string newPath = action.bindings[index].effectivePath;

        if (!TryFindConflict(action, index, newPath, out InputAction otherAction, out int otherIndex))
        {
            Commit(row);
            return;
        }

        if (confirmDialog == null)
        {
            Revert(row, action, index, previousOverride);
            return;
        }

        string keyName = action.GetBindingDisplayString(index);
        string owner = Describe(otherAction, otherIndex);

        confirmDialog.Show(
            $"{keyName} is already used by {owner}.\nSwap the two keys?",
            () => Swap(row, otherAction, otherIndex, previousPath),
            () => Revert(row, action, index, previousOverride));
    }

    private void Swap(RebindRow row, InputAction otherAction, int otherIndex, string previousPath)
    {
        otherAction.ApplyBindingOverride(otherIndex, previousPath);
        Commit(row);
    }

    private void Revert(RebindRow row, InputAction action, int index, string previousOverride)
    {
        if (string.IsNullOrEmpty(previousOverride)) action.RemoveBindingOverride(index);
        else action.ApplyBindingOverride(index, previousOverride);

        row.Unlock();
        RefreshAll();
    }

    private void Commit(RebindRow row)
    {
        ControlsSettings.Save(controls);
        row.Unlock();
        RefreshAll();
    }

    private void RefreshAll()
    {
        foreach (RebindRow row in rows) row.Refresh();
    }

    private bool TryFindConflict(InputAction action, int index, string path, out InputAction otherAction, out int otherIndex)
    {
        foreach (InputAction candidate in controls.asset)
        {
            for (int i = 0; i < candidate.bindings.Count; i++)
            {
                if (candidate == action && i == index) continue;

                InputBinding binding = candidate.bindings[i];
                if (binding.isComposite || binding.effectivePath != path) continue;

                otherAction = candidate;
                otherIndex = i;
                return true;
            }
        }

        otherAction = null;
        otherIndex = -1;
        return false;
    }

    private void AddRows(InputAction action)
    {
        for (int i = 0; i < action.bindings.Count; i++)
        {
            InputBinding binding = action.bindings[i];

            if (binding.isComposite || !binding.path.StartsWith("<Keyboard>")) continue;

            RebindRow row = Instantiate(rowPrefab, rowContainer);
            row.Setup(this, action, i, Describe(action, i));
            rows.Add(row);
        }
    }

    private static string Describe(InputAction action, int index)
    {
        InputBinding binding = action.bindings[index];
        if (!binding.isPartOfComposite) return action.name;

        string composite = string.Empty;

        for (int i = index - 1; i >= 0; i--)
        {
            if (!action.bindings[i].isComposite) continue;

            composite = action.bindings[i].name;
            break;
        }

        return $"{action.name} {Capitalize(binding.name)} ({composite})";
    }

    private static string Capitalize(string text)
    {
        return string.IsNullOrEmpty(text) ? text : char.ToUpper(text[0]) + text.Substring(1);
    }
}