using UnityEngine;

public class TurnManager : MonoBehaviour
{
    public GridManager gridManager;

    public void AdvanceTurn()
    {
        gridManager.MoveEnemiesForward();
        //gridManager.ExecuteEnemyActions(); SITTEN KUN AMPUU TAI JOTAI
    }
}
