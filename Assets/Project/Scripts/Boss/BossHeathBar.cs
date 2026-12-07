using TMPro;
using UnityEngine;

[RequireComponent(typeof(CanvasGroup), typeof(RectTransform))]
public class BossHealthBar : MonoBehaviour
{
    [SerializeField] private RectTransform fill;
    [SerializeField] private TMP_Text phaseLabel;
    [SerializeField] private bool followBoss;
    [SerializeField] private Vector2 followOffset = new Vector2(0f, 1.8f);
    [SerializeField] private Vector2 followSize = new Vector2(90f, 6f);

    private CanvasGroup group;
    private RectTransform barRect;
    private RectTransform canvasRect;
    private Canvas rootCanvas;

    private void Awake()
    {
        group = GetComponent<CanvasGroup>();
        barRect = (RectTransform)transform;

        Canvas parent = GetComponentInParent<Canvas>();
        if (parent != null)
        {
            rootCanvas = parent.rootCanvas;
            canvasRect = (RectTransform)rootCanvas.transform;
        }

        if (fill == null) Debug.LogError("BossHealthBar: Fill is not assigned.", this);

        if (followBoss && rootCanvas != null)
        {
            barRect.anchorMin = new Vector2(0.5f, 0.5f);
            barRect.anchorMax = new Vector2(0.5f, 0.5f);
            barRect.pivot = new Vector2(0.5f, 0.5f);
            barRect.sizeDelta = followSize;
        }
    }

    private void LateUpdate()
    {
        BossBehaviour boss = BossBehaviour.Current;
        group.alpha = boss != null ? 1f : 0f;

        if (boss == null || fill == null) return;

        fill.anchorMin = Vector2.zero;
        fill.anchorMax = new Vector2(boss.PhaseHealthFraction, 1f);
        fill.offsetMin = Vector2.zero;
        fill.offsetMax = Vector2.zero;

        if (phaseLabel != null) phaseLabel.text = boss.PhaseName;
        if (followBoss && rootCanvas != null) Follow(boss);
    }

    private void Follow(BossBehaviour boss)
    {
        Vector3 world = boss.transform.position + (Vector3)followOffset;
        Vector2 screen = RectTransformUtility.WorldToScreenPoint(Camera.main, world);

        Camera uiCamera = rootCanvas.renderMode == RenderMode.ScreenSpaceOverlay ? null : rootCanvas.worldCamera;

        if (RectTransformUtility.ScreenPointToLocalPointInRectangle(canvasRect, screen, uiCamera, out Vector2 local))
            barRect.anchoredPosition = local;
    }
}