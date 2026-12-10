using TMPro;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;

public class RebindRow : MonoBehaviour
{
    [SerializeField] private TMP_Text title;
    [SerializeField] private TMP_Text keyLabel;
    [SerializeField] private Button button;

    private RebindMenu menu;
    private InputAction action;
    private int bindingIndex;
    private string previousOverride;
    private string previousPath;
    private InputActionRebindingExtensions.RebindingOperation operation;

    public void Setup(RebindMenu owner, InputAction target, int index, string label)
    {
        menu = owner;
        action = target;
        bindingIndex = index;

        title.text = label;
        button.onClick.AddListener(BeginRebind);
        Refresh();
    }

    public void Refresh()
    {
        keyLabel.text = action.GetBindingDisplayString(bindingIndex);
    }

    public void Unlock()
    {
        button.interactable = true;
        Refresh();
    }

    private void OnDestroy()
    {
        DisposeOperation();
    }

    private void BeginRebind()
    {
        previousOverride = action.bindings[bindingIndex].overridePath;
        previousPath = action.bindings[bindingIndex].effectivePath;

        keyLabel.text = "Press a key";
        button.interactable = false;
        action.Disable();

        operation = action.PerformInteractiveRebinding(bindingIndex)
            .WithControlsHavingToMatchPath("<Keyboard>")
            .WithCancelingThrough("<Keyboard>/escape")
            .OnComplete(_ => Completed())
            .OnCancel(_ => Cancelled())
            .Start();
    }

    private void Completed()
    {
        DisposeOperation();
        menu.ResolveRebind(this, action, bindingIndex, previousOverride, previousPath);
    }

    private void Cancelled()
    {
        DisposeOperation();
        Unlock();
    }

    private void DisposeOperation()
    {
        operation?.Dispose();
        operation = null;
    }
}