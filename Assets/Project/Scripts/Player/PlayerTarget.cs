using UnityEngine;

[DefaultExecutionOrder(-100)]
public class PlayerTarget : MonoBehaviour
{
    public static PlayerTarget Current { get; private set; }

    public Vector2 Position => transform.position;

    private void Awake()
    {
        Current = this;
    }

    private void OnDestroy()
    {
        if (Current == this) Current = null;
    }
}