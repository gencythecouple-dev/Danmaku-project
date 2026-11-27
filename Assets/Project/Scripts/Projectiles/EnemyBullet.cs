using System.Collections.Generic;
using UnityEngine;

[RequireComponent(typeof(Rigidbody2D))]
public class EnemyBullet : MonoBehaviour
{
    private static readonly List<EnemyBullet> active = new List<EnemyBullet>();

    private Rigidbody2D body;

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

    public static void ClearAll()
    {
        for (int i = active.Count - 1; i >= 0; i--) Destroy(active[i].gameObject);
    }
}