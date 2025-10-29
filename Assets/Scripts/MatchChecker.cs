using System.Collections.Generic;
using UnityEngine;

public class MatchChecker : MonoBehaviour
{
    public GridManager gridManager;
    public Ball playerBall;
    public GameManager gameManager;
    public UIManager uiManager;


    private void Awake()
    {
        if (gridManager == null)
        {
            gridManager = FindFirstObjectByType<GridManager>();
        }
        if (playerBall == null)
        {
            playerBall = FindAnyObjectByType<Ball>();
        }
        if (gameManager == null)
        {
            gameManager = FindFirstObjectByType<GameManager>();
        }
        if (uiManager == null)
        {
            uiManager = FindFirstObjectByType<UIManager>();
        }
    }

    public void CheckMatch(EnemyUnit originUnit, ColorID ballColorID)
    {
        if (originUnit.colorID != ballColorID)
        {
            originUnit.TakeDamage(playerBall.damageAmount, ballColorID);
            return;
        }

        List<EnemyUnit> matched = new List<EnemyUnit> { originUnit };
        Vector2Int originPos = originUnit.gridPosition;

        matched.AddRange(GetLineMatches(originPos, Vector2Int.left, ballColorID));
        matched.AddRange(GetLineMatches(originPos, Vector2Int.right, ballColorID));
        matched.AddRange(GetLineMatches(originPos, Vector2Int.up, ballColorID));
        matched.AddRange(GetLineMatches(originPos, Vector2Int.down, ballColorID));

        if (matched.Count >= 2)
        {
            foreach (var unit in matched)
            {
                unit.TakeDamage(playerBall.damageAmount * 2, ballColorID);
            }
        }
        else
        {
            originUnit.TakeDamage(playerBall.damageAmount * 2, ballColorID);
        }
    }

    List<EnemyUnit> GetLineMatches(Vector2Int start, Vector2Int direction, ColorID colorID)
    {
        List<EnemyUnit> line = new List<EnemyUnit>();
        for (int i = 1; i <= 2; i++)
        {
            Vector2Int checkPos = start + direction * i;
            EnemyUnit unit = gridManager.GetUnitAt(checkPos);
            if (unit != null && unit.colorID == colorID)
            {
                line.Add(unit);
            }
            else
            {
                break;
            }
        }
        return line;
    }

}