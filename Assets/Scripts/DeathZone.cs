using UnityEngine;

public class DeathZone : MonoBehaviour
{
    GameManager gameManager;
    Camera mainCamera;


    void Awake()
    {
        mainCamera = Camera.main;
        gameManager = FindFirstObjectByType<GameManager>();
    }
    private void OnTriggerEnter(Collider collision)
    {
        if (collision.gameObject.CompareTag("Player"))
        {
            gameManager.BallLost();
            Time.timeScale = 1f;
            Time.fixedDeltaTime = 0.02f * Time.timeScale;
            //mainCamera.GetComponent<CameraShake>().ResetZoom();

        }
    }
}
