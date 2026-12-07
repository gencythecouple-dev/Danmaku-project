using UnityEngine;

public enum ItemKind
{
    Point,
    Life
}

public class ItemPickup : MonoBehaviour
{
    [SerializeField] private ItemKind kind = ItemKind.Point;
    [SerializeField, Min(0.1f)] private float fallSpeed = 1.5f;
    [SerializeField, Min(0.1f)] private float homingSpeed = 12f;
    [SerializeField, Min(0.1f)] private float collectRadius = 0.6f;
    [SerializeField, Range(0.3f, 1f)] private float collectionLineFraction = 0.8f;
    [SerializeField, Min(0)] private int maxPointValue = 1000;
    [SerializeField, Min(0)] private int minPointValue = 200;
    [SerializeField, Min(0)] private int lifeBonusWhenFull = 10000;
    [SerializeField] private AudioClip collectSound;
    [SerializeField, Range(0f, 1f)] private float collectVolume = 0.6f;


    private PlayerHealth playerHealth;
    private bool homing;

    private void Update()
    {
        PlayerTarget target = PlayerTarget.Current;

        if (target == null)
        {
            Fall();
            return;
        }

        if (playerHealth == null) playerHealth = target.GetComponentInParent<PlayerHealth>();
        if (playerHealth != null && !playerHealth.IsAlive) return;

        PlayfieldBounds playfield = PlayfieldBounds.Current;
        Vector2 targetPosition = target.Position;

        if (!homing && playfield != null && HeightFraction(playfield.Bounds, targetPosition.y) >= collectionLineFraction)
            homing = true;

        if (homing) MoveToward(targetPosition);
        else Fall();

        Vector2 offset = (Vector2)transform.position - targetPosition;
        if (offset.sqrMagnitude <= collectRadius * collectRadius) Collect(playfield);
    }

    private void Fall()
    {
        transform.position += Vector3.down * (fallSpeed * Time.deltaTime);
    }

    private void MoveToward(Vector2 destination)
    {
        transform.position = Vector2.MoveTowards(transform.position, destination, homingSpeed * Time.deltaTime);
    }

    private void Collect(PlayfieldBounds playfield)
    {
        ScoreKeeper keeper = ScoreKeeper.Current;

        if (kind == ItemKind.Point)
        {
            if (keeper != null) keeper.Add(PointValue(playfield));
        }
        else
        {
            bool added = playerHealth != null && playerHealth.AddLife();
            if (!added && keeper != null) keeper.Add(lifeBonusWhenFull);
        }

        SfxPlayer.Play(collectSound, collectVolume);
        Destroy(gameObject);
    }


    private int PointValue(PlayfieldBounds playfield)
    {
        if (playfield == null) return minPointValue;

        float fraction = HeightFraction(playfield.Bounds, transform.position.y);
        float t = Mathf.Clamp01(fraction / collectionLineFraction);
        return Mathf.RoundToInt(Mathf.Lerp(minPointValue, maxPointValue, t));
    }

    private static float HeightFraction(Rect field, float worldY)
    {
        return Mathf.InverseLerp(field.yMin, field.yMax, worldY);
    }
}