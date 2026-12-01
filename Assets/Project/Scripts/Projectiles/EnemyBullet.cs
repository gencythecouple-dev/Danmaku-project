using System.Collections.Generic;
using UnityEngine;

[RequireComponent(typeof(Rigidbody2D))]
public class EnemyBullet : MonoBehaviour
{
    private static readonly List<EnemyBullet> active = new List<EnemyBullet>();

    private Rigidbody2D body;
    private bool grazeArmed;
    private bool grazeSpent;

    private void Awake()
    {
        body = GetComponent<Rigidbody2D>();
    }

    private void OnEnable()
    {
        active.Add(this);
    }

    private void OnDisable()
    {
        active.Remove(this);
    }

    public void Initialize(Vector2 direction, float speed)
    {
        body.linearVelocity = direction.normalized * speed;
    }

    public void ArmGraze()
    {
        if (!grazeSpent) grazeArmed = true;
    }

    public bool ConsumeGraze()
    {
        if (!grazeArmed || grazeSpent) return false;

        grazeArmed = false;
        grazeSpent = true;
        return true;
    }

    public void CancelGraze()
    {
        grazeArmed = false;
        grazeSpent = true;
    }

    public static void ClearWithin(Vector2 center, float radius)
    {
        float sqrRadius = radius * radius;

        for (int i = active.Count - 1; i >= 0; i--)
        {
            Vector2 offset = (Vector2)active[i].transform.position - center;
            if (offset.sqrMagnitude > sqrRadius) continue;

            active[i].CancelGraze();
            Destroy(active[i].gameObject);
        }
    }
}