using UnityEngine;
using TMPro;
using System;

public class UIManager : MonoBehaviour
{
    [Header("Game Manager")]
    [SerializeField] private GameManager gameManager;

    [Header("HUD texts")]
    [SerializeField] private TMP_Text timerText;
    [SerializeField] private TMP_Text scoreText;
    [SerializeField] private TMP_Text messageText;

    [Header("Message Settings")]
    [SerializeField] private CanvasGroup messageCanvasGroup;
    [SerializeField] private float messageDuration = 3f;
    [SerializeField] private float fadeDuration = 0.8f;

    private float messageTimer = 0f;
    private bool isFading = false;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        messageCanvasGroup.alpha = 0f;
        UpdateHUD();
    }

    // Update is called once per frame
    void Update()
    {
        UpdateHUD();
        UpdateMessage();
    }

    private void UpdateHUD()
    {
        // Timer
        int remainingTime = Mathf.CeilToInt(gameManager.RemainingTime);
        timerText.text = remainingTime.ToString();

        // Score
        scoreText.text = "Score : " + gameManager.score;
    }

    private void UpdateMessage()
    {
        // Wait until the message duration is over
        if (messageTimer > 0f) messageTimer -= Time.deltaTime;
        else if (!isFading && messageCanvasGroup.alpha > 0f) isFading = true;

        // Gradually fade out the message
        if (isFading)
        {
            messageCanvasGroup.alpha -= Time.deltaTime / fadeDuration;
            if (messageCanvasGroup.alpha < 0f)
            {
                messageCanvasGroup.alpha = 0f;
                isFading = false;
            }
        }
    }

    public void ShowMessage(string message)
    {
        // Display the message
        messageText.text = message;
        messageCanvasGroup.alpha = 1f;

        // Reset the timer and stop any ongoing fade
        messageTimer = messageDuration;
        isFading = false;
    }
}
