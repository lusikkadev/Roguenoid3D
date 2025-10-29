using System;
using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.SocialPlatforms.Impl;
using UnityEngine.UIElements;

public class UIManager : MonoBehaviour
{
    public TextMeshProUGUI ballAmount;
    public TextMeshProUGUI gameOverText;
    public TextMeshProUGUI whatASaveText;
    public TextMeshProUGUI scoreText;
    public TextMeshProUGUI popupTextPrefab;
    public GameObject popUpFolder;

    GameManager gameManager;
    Ball player;


    private void Awake()
    {
        player = FindAnyObjectByType<Ball>();
        gameManager = FindFirstObjectByType<GameManager>();
        popUpFolder = GameObject.Find("PopUpFolder");

    }
    void Start()
    {
        UpdateUI();
    }

    void Update()
    {

    }

    public void UpdateUI()
    {
        //var targetScore = blockGenerator.neededScore;
        ballAmount.text = "Comets: " + gameManager.playerLives + "\nIntegrity: " + player.hitPoints;
        scoreText.text = "Score: " + gameManager.score + "\nTargetScore: " + gameManager.targetScore;
    }

    public void ShowGameOver()
    {
        gameOverText.gameObject.SetActive(true);
        gameOverText.text = "Game Over!";

    }

    public void ShowBlockScorePopUp(int score, Vector3 worldPosition)
    {
        Vector3 screenPosition = Camera.main.WorldToScreenPoint(worldPosition);
        var popup = Instantiate(popupTextPrefab, popUpFolder.transform);
        RectTransform popupRect = popup.GetComponent<RectTransform>();
        popupRect.position = screenPosition;

        popup.text = "+" + score;
        Destroy(popup.gameObject, 1f);
    }

    public void ShowText(String text)
    {
        if (whatASaveText != null)
        {
            whatASaveText.gameObject.SetActive(true);
            whatASaveText.text = text;
            StartCoroutine(HideWhatASaveAfterDelay(1f));
        }
    }

    private IEnumerator HideWhatASaveAfterDelay(float delay)
    {
        yield return new WaitForSeconds(delay);
        whatASaveText.gameObject.SetActive(false);
    }
}
