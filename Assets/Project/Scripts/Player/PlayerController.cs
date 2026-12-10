using UnityEngine;

[RequireComponent(typeof(Rigidbody2D))]
public class PlayerController : MonoBehaviour
{
    [SerializeField] private float normalSpeed = 6f;
    [SerializeField] private float focusSpeed = 2.5f;
    [SerializeField] private CircleCollider2D hitbox;
    [SerializeField] private SpriteRenderer hitboxVisual;
    [SerializeField] private PlayfieldBounds playfield;

    private PlayerControls controls;
    private Rigidbody2D body;
    private Vector2 moveInput;
    private bool focusHeld;
    public bool IsFocused => focusHeld;    


    private void Awake()
    {
        body = GetComponent<Rigidbody2D>();
        controls = new PlayerControls();
        ControlsSettings.Load(controls);

        if (hitbox == null) hitbox = GetComponentInChildren<CircleCollider2D>();
        if (playfield == null) Debug.LogError("PlayerController: Playfield reference is not assigned.", this);
        if (hitboxVisual == null) Debug.LogError("PlayerController: HitboxVisual reference is not assigned.", this);

        SetHitboxVisualVisible(false);
    }

    private void OnEnable()
    {
        controls.Player.Enable();
    }

    private void OnDisable()
    {
        controls.Player.Disable();
        body.linearVelocity = Vector2.zero;
        moveInput = Vector2.zero;
        focusHeld = false;
        SetHitboxVisualVisible(false);
    }

    private void OnDestroy()
    {
        controls.Dispose();
    }

    private void Update()
    {
        moveInput = Vector2.ClampMagnitude(controls.Player.Move.ReadValue<Vector2>(), 1f);
        focusHeld = controls.Player.Focus.IsPressed();
        SetHitboxVisualVisible(focusHeld);
    }

    private void FixedUpdate()
    {
        float speed = focusHeld ? focusSpeed : normalSpeed;
        Vector2 target = body.position + moveInput * speed * Time.fixedDeltaTime;
        target = ClampToPlayfield(target);
        body.linearVelocity = (target - body.position) / Time.fixedDeltaTime;
    }

    private void SetHitboxVisualVisible(bool visible)
    {
        if (hitboxVisual != null) hitboxVisual.enabled = visible;
    }

    private Vector2 ClampToPlayfield(Vector2 bodyPosition)
    {
        if (playfield == null || hitbox == null || !hitbox.enabled) return bodyPosition;

        Bounds colliderBounds = hitbox.bounds;
        Vector2 offset = (Vector2)colliderBounds.center - body.position;
        Vector2 extents = colliderBounds.extents;

        Rect limits = playfield.GetMovementBounds(extents);

        Vector2 center = bodyPosition + offset;
        center.x = Mathf.Clamp(center.x, limits.xMin, limits.xMax);
        center.y = Mathf.Clamp(center.y, limits.yMin, limits.yMax);

        return center - offset;
    }
}