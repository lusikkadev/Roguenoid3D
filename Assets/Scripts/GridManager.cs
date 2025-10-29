using System.Collections.Generic;
using UnityEngine;

[System.Serializable]
public class EnemyRowPattern
{
    public string name;

    public List<int> columns = new List<int>();
}

public class GridManager : MonoBehaviour
{
    public int rows = 6;
    public int columns = 6;
    public float spacing = 1.1f;
    public float enemyMovement = 2f;
    [SerializeField] List<GameObject> enemyPrefabs;
    public bool usePooling = true;
    public int poolSizePerPrefab = 12;
    [SerializeField] List<EnemyRowPattern> rowPatterns;
    [Tooltip("If true, choose a random pattern for each row.")]
    public bool useRandomPatternSelection = true;

    public static GridManager Instance;

    // Area
    float minX;
    float maxX;

    float totalWidth;
    float startX;

    [SerializeField] Transform borderLeft;
    [SerializeField] Transform borderRight;

    [SerializeField] private float startZ = 5f;
    [SerializeField] private float enemyHeightY = 0f;

    public Color[] possibleColors;

    private Dictionary<Vector2Int, EnemyUnit> gridLookup = new();

    private List<Queue<GameObject>> prefabPools;

    public EnemyUnit GetUnitAt(Vector2Int pos)
    {
        gridLookup.TryGetValue(pos, out EnemyUnit unit);
        return unit;
    }

    private void Awake()
    {
        Instance = this;
    }

    void Start()
    {
        if (enemyPrefabs == null || enemyPrefabs.Count == 0)
        {
            Debug.LogError("GridManager: enemyPrefabs is not assigned or empty.");
            return;
        }

        minX = borderLeft != null ? borderLeft.transform.position.x : transform.position.x - 5f;
        maxX = borderRight != null ? borderRight.transform.position.x : transform.position.x + 5f;
        totalWidth = (columns - 1) * spacing;
        startX = (minX + maxX) / 2f - totalWidth / 2f;

        if (usePooling)
            PrewarmPool();

        GenerateGrid();
    }

    void PrewarmPool()
    {
        prefabPools = new List<Queue<GameObject>>(enemyPrefabs.Count);
        for (int i = 0; i < enemyPrefabs.Count; i++)
        {
            var q = new Queue<GameObject>(poolSizePerPrefab);
            GameObject prefab = enemyPrefabs[i];
            if (prefab == null)
            {
                Debug.LogError($"GridManager.PrewarmPool: enemyPrefabs[{i}] is null.");
                prefabPools.Add(q);
                continue;
            }
            for (int j = 0; j < poolSizePerPrefab; j++)
            {
                var go = Instantiate(prefab, transform);
                go.SetActive(false);
                q.Enqueue(go);
            }
            prefabPools.Add(q);
        }
    }

    GameObject GetEnemyInstance(int prefabIndex, Vector3 position)
    {
        if (prefabIndex < 0 || prefabIndex >= enemyPrefabs.Count)
        {
            Debug.LogError($"GridManager.GetEnemyInstance: prefabIndex {prefabIndex} out of range.");
            return null;
        }

        if (usePooling && prefabPools != null)
        {
            var q = prefabPools[prefabIndex];
            if (q.Count > 0)
            {
                var go = q.Dequeue();
                go.transform.SetParent(transform);
                go.transform.position = position;
                go.transform.rotation = Quaternion.identity;
                go.SetActive(true);
                return go;
            }
        }

        return Instantiate(enemyPrefabs[prefabIndex], position, Quaternion.identity, transform);
    }

    public void ReturnToPool(GameObject enemy, int prefabIndex)
    {
        if (enemy == null) return;

        if (usePooling && prefabPools != null && prefabIndex >= 0 && prefabIndex < prefabPools.Count)
        {
            var eu = enemy.GetComponent<EnemyUnit>();
            if (eu != null)
            {
                eu.ResetForPool();
            }

            enemy.SetActive(false);
            enemy.transform.SetParent(transform);
            prefabPools[prefabIndex].Enqueue(enemy);
        }
        else
        {
            Destroy(enemy);
        }
    }

    void GenerateGrid()
    {
        if (enemyPrefabs == null || enemyPrefabs.Count == 0)
        {
            Debug.LogError("GridManager.GenerateGrid: enemyPrefabs list is empty. Assign at least one prefab in the Inspector.");
            return;
        }

        if (possibleColors == null || possibleColors.Length == 0)
        {
            Debug.LogError("GridManager.GenerateGrid: possibleColors is null or empty. Assign at least one color in the Inspector.");
            return;
        }

        if (borderLeft == null || borderRight == null)
        {
            Debug.LogWarning("GridManager.GenerateGrid: borderLeft or borderRight not assigned. Using fallback.");
            minX = transform.position.x - 5f;
            maxX = transform.position.x + 5f;
        }

        for (int y = 0; y < rows; y++)
        {
            EnemyRowPattern pattern = null;
            if (rowPatterns != null && rowPatterns.Count > 0)
            {
                if (useRandomPatternSelection)
                    pattern = rowPatterns[Random.Range(0, rowPatterns.Count)];
                else
                    pattern = rowPatterns[y % rowPatterns.Count];
            }

            for (int x = 0; x < columns; x++)
            {
                float posX = startX + x * spacing;
                float posZ = startZ + y * spacing;

                Vector3 position = new Vector3(posX, enemyHeightY, posZ);

                int prefabIndex = -1;

                if (pattern != null && pattern.columns != null && x < pattern.columns.Count)
                {
                    prefabIndex = pattern.columns[x];
                }
                else
                {
                    prefabIndex = Random.Range(0, enemyPrefabs.Count);
                }
                // tyhjät
                if (prefabIndex < 0)
                    continue;

                GameObject enemyObj = GetEnemyInstance(prefabIndex, position);

                if (enemyObj == null)
                {
                    Debug.LogError($"GridManager.GenerateGrid: failed to create enemy at grid {x},{y}. Skipping.");
                    continue;
                }

                int colorIndex = Random.Range(0, possibleColors.Length);
                Color randomColor = possibleColors[colorIndex];
                ColorID id = (ColorID)colorIndex;

                EnemyUnit unit = enemyObj.GetComponent<EnemyUnit>();
                if (unit == null)
                {
                    Debug.LogError($"GridManager.GenerateGrid: Enemy prefab is missing EnemyUnit component. Destroying spawned object at grid {x},{y}.");
                    ReturnToPool(enemyObj, prefabIndex);
                    continue;
                }

                unit.Initialize(randomColor, id, new Vector2Int(x, y), prefabIndex);
                gridLookup[new Vector2Int(x, y)] = unit;
            }
        }
    }

    public void RemoveUnitAt(Vector2Int pos)
    {
        gridLookup.Remove(pos);
    }

    public void MoveEnemiesForward()
    {
        Dictionary<Vector2Int, EnemyUnit> newLookup = new();

        foreach (var kvp in gridLookup)
        {
            Vector2Int oldPos = kvp.Key;
            EnemyUnit unit = kvp.Value;

            Vector2Int newPos = new Vector2Int(oldPos.x, oldPos.y - 1);
            unit.gridPosition = newPos;

            Vector3 targetPos = unit.transform.position - new Vector3(0f, 0f, spacing * enemyMovement);
            StartCoroutine(unit.MoveToPosition(targetPos, 0.3f));

            newLookup[newPos] = unit;
        }

        gridLookup = newLookup;
    }

    void OnDrawGizmos()
    {
        Gizmos.color = Color.red;
        Gizmos.DrawLine(new Vector3(minX, enemyHeightY, startZ), new Vector3(maxX, enemyHeightY, startZ));
    }
}