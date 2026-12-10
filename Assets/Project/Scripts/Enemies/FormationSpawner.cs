using System.Collections;
using UnityEngine;

public enum EntrySide
{
    Top,
    Left,
    Right,
    EitherSide
}

[System.Serializable]
public class Formation
{
    public string label = "Formation";
    public GameObject enemyPrefab;
    public EntrySide entrySide = EntrySide.Top;
    [Range(1, 8)] public int count = 2;
    [Min(0f)] public float spacing = 1.6f;
    [Min(0f)] public float stagger = 0f;
    [Min(0f)] public float enemyHalfSize = 0.5f;
    public Vector2 heightRange = new Vector2(0.5f, 0.85f);
}

public class FormationSpawner : MonoBehaviour
{
    [SerializeField] private PlayfieldBounds playfield;
    [SerializeField] private bool autoSpawn = true;
    [SerializeField] private Formation[] formations;
    [SerializeField, Min(0f)] private float initialDelay = 1f;
    [SerializeField, Min(0.1f)] private float timeBetweenFormations = 3f;
    [SerializeField] private bool pickRandomly = true;
    [SerializeField, Min(0f)] private float edgeOffset = 0.5f;

    private Coroutine spawnRoutine;
    private int nextIndex;

    private void Awake()
    {
        if (playfield == null) Debug.LogError("FormationSpawner: Playfield reference is not assigned.", this);
    }

    private void OnEnable()
    {
        if (autoSpawn) spawnRoutine = StartCoroutine(SpawnLoop());
    }

    private void OnDisable()
    {
        if (spawnRoutine == null) return;

        StopCoroutine(spawnRoutine);
        spawnRoutine = null;
    }

    private void OnValidate()
    {
        if (formations == null) return;

        foreach (Formation formation in formations)
        {
            bool isSweeper = formation.enemyPrefab != null
                && formation.enemyPrefab.GetComponent<SideSweepBehaviour>() != null;

            if (isSweeper && formation.entrySide == EntrySide.Top)
                Debug.LogWarning($"FormationSpawner: '{formation.label}' uses a sweeper but enters from the Top.", this);

            if (formation.entrySide != EntrySide.Top && formation.heightRange.y <= formation.heightRange.x)
                Debug.LogWarning($"FormationSpawner: '{formation.label}' has a Height Range that is empty or backwards.", this);
        }
    }

    public void Spawn(Formation formation)
    {
        if (formation == null || playfield == null) return;

        if (formation.enemyPrefab == null)
        {
            Debug.LogWarning($"FormationSpawner: '{formation.label}' has no Enemy Prefab assigned.", this);
            return;
        }

        StartCoroutine(SpawnFormation(formation));
    }

    private IEnumerator SpawnLoop()
    {
        yield return new WaitForSeconds(initialDelay);
        var gap = new WaitForSeconds(timeBetweenFormations);

        while (true)
        {
            Formation formation = PickFormation();
            if (formation != null) yield return StartCoroutine(SpawnFormation(formation));

            yield return gap;
        }
    }

    private IEnumerator SpawnFormation(Formation formation)
    {
        Vector2[] positions = ComputePositions(formation);

        for (int i = 0; i < positions.Length; i++)
        {
            Instantiate(formation.enemyPrefab, positions[i], Quaternion.identity);

            if (formation.stagger > 0f && i < positions.Length - 1)
                yield return new WaitForSeconds(formation.stagger);
        }
    }

    private Formation PickFormation()
    {
        if (formations == null || formations.Length == 0 || playfield == null) return null;

        int index = pickRandomly ? Random.Range(0, formations.Length) : nextIndex++ % formations.Length;
        Formation formation = formations[index];

        if (formation.enemyPrefab == null)
        {
            Debug.LogWarning($"FormationSpawner: '{formation.label}' has no Enemy Prefab assigned.", this);
            return null;
        }

        return formation;
    }

    private Vector2[] ComputePositions(Formation formation)
    {
        Rect field = playfield.Bounds;
        int count = Mathf.Clamp(formation.count, 1, 8);
        Vector2[] positions = new Vector2[count];

        float centerOffset = (count - 1) * 0.5f;
        EntrySide side = ResolveSide(formation.entrySide);

        if (side == EntrySide.Top)
        {
            float spacing = FitSpacing(formation.spacing, count, field.width - formation.enemyHalfSize * 2f);
            float span = (count - 1) * spacing;
            Rect range = playfield.GetMovementBounds(new Vector2(formation.enemyHalfSize + span * 0.5f, 0f));
            float centerX = range.width > 0f ? Random.Range(range.xMin, range.xMax) : field.center.x;
            float y = field.yMax + formation.enemyHalfSize + edgeOffset;

            for (int i = 0; i < count; i++)
                positions[i] = new Vector2(centerX + (i - centerOffset) * spacing, y);

            return positions;
        }

        float sideSpacing = FitSpacing(formation.spacing, count, field.height - formation.enemyHalfSize * 2f);
        float sideSpan = (count - 1) * sideSpacing;

        float x = side == EntrySide.Left
            ? field.xMin - formation.enemyHalfSize - edgeOffset
            : field.xMax + formation.enemyHalfSize + edgeOffset;

        Rect vertical = playfield.GetMovementBounds(new Vector2(0f, formation.enemyHalfSize + sideSpan * 0.5f));
        float centerY = field.yMin + field.height * Random.Range(formation.heightRange.x, formation.heightRange.y);
        if (vertical.height > 0f) centerY = Mathf.Clamp(centerY, vertical.yMin, vertical.yMax);

        for (int i = 0; i < count; i++)
            positions[i] = new Vector2(x, centerY + (i - centerOffset) * sideSpacing);

        return positions;
    }

    private static float FitSpacing(float spacing, int count, float available)
    {
        if (count <= 1 || available <= 0f) return spacing;
        return Mathf.Min(spacing, available / (count - 1));
    }

    private static EntrySide ResolveSide(EntrySide side)
    {
        if (side != EntrySide.EitherSide) return side;
        return Random.value < 0.5f ? EntrySide.Left : EntrySide.Right;
    }
}