using UnityEngine;

[RequireComponent(typeof(Rigidbody2D))]
public class PlayerProjectile : MonoBehaviour
{
    private Rigidbody2D body;
    private float expireTime;

    private void Awake()
    {
        body = GetComponent<Rigidbody2D>();
    }

    private void Update()
    {
        if (Time.time >= expireTime) ObjectPooler.Release(gameObject);
    }

    public void Initialize(Vector2 direction, float speed, float lifetime)
    {
        body.linearVelocity = direction.normalized * speed;
        expireTime = Time.time + lifetime;
    }
}