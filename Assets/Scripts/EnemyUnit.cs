using System.Collections;
using UnityEngine;

public class EnemyUnit : MonoBehaviour
{
    public int scoreAmount;
    public int hitPoints;
    public Color enemyColor;
    public ColorID colorID;
    public Vector2Int gridPosition;

    Renderer meshRenderer;
    GameManager gameManager;
    UIManager uiManager;
    Ball playerBall;


    bool isDestroyed = false;


    public int prefabIndex = -1;


    private int defaultHitPoints;

    private void Awake()
    {
        playerBall = FindAnyObjectByType<Ball>();
        uiManager = FindFirstObjectByType<UIManager>();
        gameManager = FindFirstObjectByType<GameManager>();
        meshRenderer = GetComponentInChildren<Renderer>();
        if (meshRenderer == null)
        {
            Debug.LogWarning($"EnemyUnit ({name}): no Renderer found in children.");
        }

        defaultHitPoints = hitPoints;
    }


    public void Initialize(Color color, ColorID id, Vector2Int position, int prefabIndex)
    {
        enemyColor = color;
        colorID = id;
        gridPosition = position;
        this.prefabIndex = prefabIndex;

        isDestroyed = false;
        hitPoints = defaultHitPoints;

        if (meshRenderer != null && meshRenderer.material != null)
        {
            meshRenderer.material.color = color;
        }
        else
        {
            Debug.LogWarning($"EnemyUnit.Initialize: Renderer or material missing on {name}. Color not applied.");
        }

        if (!gameObject.activeSelf) gameObject.SetActive(true);
    }

    public void ResetForPool()
    {
        isDestroyed = false;
        hitPoints = defaultHitPoints;

        // stop ongoing movement coroutines
        StopAllCoroutines();

    }

    public void TakeDamage(int amount, ColorID ballColorID)
    {
        hitPoints -= amount;
        if (hitPoints <= 0) DestroyUnit(ballColorID);
    }

    public void DestroyUnit(ColorID ballColorID)
    {
        if (isDestroyed) return;
        isDestroyed = true;


        if (colorID == ballColorID)
        {
            scoreAmount = scoreAmount * playerBall.matchMultiplier;
        }
            gameManager.AddScore(scoreAmount);


        if (uiManager != null)
        {
            uiManager.ShowBlockScorePopUp(scoreAmount, transform.position);
        }
        else
        {
            Debug.LogWarning("EnemyUnit.DestroyUnit: UIManager not found.");
        }

        if (GridManager.Instance != null)
            GridManager.Instance.RemoveUnitAt(gridPosition);
        else
            Debug.LogWarning("EnemyUnit.DestroyUnit: GridManager.Instance is null.");


        if (GridManager.Instance != null && GridManager.Instance.usePooling)
        {
            GridManager.Instance.ReturnToPool(gameObject, prefabIndex);
        }
        else
        {
            Destroy(gameObject);
        }
    }

    public IEnumerator MoveToPosition(Vector3 targetPosition, float duration)
    {
        Vector3 startPos = transform.position;
        float elapsed = 0f;

        while (elapsed < duration)
        {
            transform.position = Vector3.Lerp(startPos, targetPosition, elapsed / duration);
            elapsed += Time.deltaTime;
            yield return null;
        }

        transform.position = targetPosition;
    }
}