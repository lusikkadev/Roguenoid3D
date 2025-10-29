using UnityEngine;

public class SlowMotionDeathZone : MonoBehaviour
{
    GameManager gameManager;
    Camera mainCamera;
    Transform playerBall;
    UIManager uiManager;
    Ball ball;

    private void Awake()
    {
        uiManager = FindFirstObjectByType<UIManager>();
        ball = FindFirstObjectByType<Ball>();
        playerBall = GameObject.FindGameObjectWithTag("Player").transform;
        mainCamera = Camera.main;
        gameManager = FindFirstObjectByType<GameManager>();
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        var launched = ball.launched;
        if (other.CompareTag("Player") && launched)
        {
            mainCamera.GetComponent<CameraShake>().ZoomAtPlayer();
            Time.timeScale = 0.1f;
            Time.fixedDeltaTime = 0.02f * Time.timeScale;
        }
    }

    private void OnTriggerExit2D(Collider2D other)
    {
        var launched = ball.launched;
        if (other.CompareTag("Player") && launched)
        {
            uiManager.ShowText("Skill Issue");
            Time.timeScale = 1f;
            Time.fixedDeltaTime = 0.02f * Time.timeScale;
            mainCamera.GetComponent<CameraShake>().ResetZoom();
        }
    }
}
