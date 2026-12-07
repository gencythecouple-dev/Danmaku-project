using UnityEngine;

[RequireComponent(typeof(Rigidbody2D))]
public class EnemyMover : MonoBehaviour
{
    [SerializeField, Min(0.001f)] private float arrivalTolerance = 0.05f;
    [SerializeField] private LayerMask separationMask;
    [SerializeField, Min(0f)] private float separationDistance = 1f;
    [SerializeField, Min(0f)] private float separationStrength = 6f;
    [SerializeField, Min(0f)] private float maxSeparationSpeed = 2.5f;

    private readonly Collider2D[] neighbours = new Collider2D[8];
    private ContactFilter2D filter;
    private Rigidbody2D body;
    private Vector2 target;
    private Vector2 drivenVelocity;
    private float speed;
    private float giveUpTime;
    private bool moving;
    private bool driving;

    public bool HasArrived => !moving;

    private void Awake()
    {
        body = GetComponent<Rigidbody2D>();
        filter = new ContactFilter2D { useTriggers = true };
        filter.SetLayerMask(separationMask);
    }

    public void MoveTo(Vector2 destination, float moveSpeed)
    {
        target = destination;
        speed = moveSpeed;
        giveUpTime = Time.time + Vector2.Distance(transform.position, destination) / moveSpeed * 2f + 1f;
        moving = true;
        driving = false;
        enabled = true;
    }

    public void Drive(Vector2 velocity)
    {
        drivenVelocity = velocity;
        driving = true;
        moving = false;
        enabled = true;
    }

    public void Stop()
    {
        moving = false;
        driving = false;
        enabled = false;
        body.linearVelocity = Vector2.zero;
    }

    private void FixedUpdate()
    {
        Vector2 separation = CalculateSeparation();

        if (driving)
        {
            body.linearVelocity = drivenVelocity + separation;
            return;
        }

        if (!moving)
        {
            body.linearVelocity = separation;
            return;
        }

        Vector2 toTarget = target - body.position;
        float distance = toTarget.magnitude;

        if (distance <= arrivalTolerance || Time.time >= giveUpTime)
        {
            moving = false;
            body.linearVelocity = separation;
            return;
        }

        float step = speed * Time.fixedDeltaTime;
        Vector2 desired = distance <= step
            ? toTarget / Time.fixedDeltaTime
            : toTarget / distance * speed;

        body.linearVelocity = desired + separation;
    }

    private Vector2 CalculateSeparation()
    {
        if (separationDistance <= 0f || separationMask.value == 0) return Vector2.zero;

        int count = Physics2D.OverlapCircle(body.position, separationDistance, filter, neighbours);
        Vector2 push = Vector2.zero;

        for (int i = 0; i < count; i++)
        {
            Rigidbody2D other = neighbours[i].attachedRigidbody;
            if (other == null || other == body) continue;

            Vector2 away = body.position - other.position;
            float distance = away.magnitude;
            if (distance >= separationDistance) continue;

            Vector2 direction = distance > 0.0001f
                ? away / distance
                : (Random.value < 0.5f ? Vector2.left : Vector2.right);

            push += direction * (separationDistance - distance);
        }

        return Vector2.ClampMagnitude(push * separationStrength, maxSeparationSpeed);
    }
}