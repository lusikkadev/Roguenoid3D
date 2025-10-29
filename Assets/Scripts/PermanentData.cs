using UnityEngine;

public class PermanentData : MonoBehaviour
{
   public int highScore = 0;

    private void Awake()
    {
        DontDestroyOnLoad(gameObject);
    }
}
