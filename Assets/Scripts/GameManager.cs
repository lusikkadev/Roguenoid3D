using NUnit.Framework;
using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;
public class GameManager : MonoBehaviour
{
    public int playerLives = 3;
    public int score = 0;
    public int targetScore = 1000;

    GameObject playerBall;
    Paddle paddle;
    Ball ball;
    UIManager ui;
    TurnManager turnManager;
    public List<PowerupType> paddlePowerupTypes;

    private void Awake()
    {
        turnManager = GetComponent<TurnManager>();
        ui = GameObject.FindFirstObjectByType<UIManager>().GetComponent<UIManager>();
        playerBall = GameObject.FindGameObjectWithTag("Player");
        paddle = GameObject.FindAnyObjectByType<Paddle>();
        ball = GameObject.FindAnyObjectByType<Ball>();
    }

    void Start()
    {

    }


    private void Update()
    {

    }

    public void ResetGame()
    {
        ResetTimeScale();
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }

    public void BallLost()
    {
        playerLives--;
        if (playerLives <= 0)
        {
            if (score > targetScore)
            {
                FinishLevel();
            }
            else
                Debug.Log("Game Over");
            ui.UpdateUI();
            ui.ShowGameOver();
            Time.timeScale = 0;
        }
        else
        {
            Debug.Log("Balls left: " + playerLives);
            playerBall.GetComponent<Ball>().ResetBall();
            ui.UpdateUI();
            turnManager.AdvanceTurn();
        }
    }

    public void AddScore(int points)
    {
        score += points;
        ui.UpdateUI();
    }

    public void ResetTimeScale()
    {
        Time.timeScale = 1f;
    }

    public void PowerUpActivated(PowerupType whichType)
    {
        if (whichType == PowerupType.ExtraLife)
        {
            playerLives++;
            ui.UpdateUI();
            ui.ShowText("Extra Comet!");
        }
        else if (paddlePowerupTypes.Contains(whichType))
        {
            paddle.PowerUpActivated(whichType);
        }
        else
        {
            Debug.Log("Powerup type not recognized");
        }
    }

    void FinishLevel()
    {
        Debug.Log("Level Complete!");
        ui.ShowText("Level Complete!");
        Time.timeScale = 0;
        //StartCoroutine(SlowDownTime());
    }

    //private IEnumerator SlowDownTime()
    //{
    //    float duration = 8f;
    //    float startScale = Time.timeScale;
    //    float elapsed = 0f;

    //    while (elapsed < duration)
    //    {
    //        Time.timeScale = Mathf.Lerp(startScale, 0f, elapsed / duration);
    //        elapsed += Time.unscaledDeltaTime;
    //        yield return null;
    //    }

    //    Time.timeScale = 0f;
    //}
}
