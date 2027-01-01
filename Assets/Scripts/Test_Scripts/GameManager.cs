using System;
using UnityEngine;

public class GameManager : MonoBehaviour
{
    [Header("Game Settings")]
    [SerializeField] private DayNightCycle dayNightCycle;

    private float gameDuration;
    private float elapsedTime = 0f;
    private bool gameEnded = false;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        gameDuration = dayNightCycle.CycleDuration;
        Debug.Log("Game Duration : " + gameDuration);
    }

    // Update is called once per frame
    void Update()
    {
        if (gameEnded) return;

        elapsedTime += Time.deltaTime;
        if (elapsedTime > gameDuration) EndGame();
    }

    private void EndGame()
    {
        gameEnded = true;
        Debug.Log("END !");
        Application.Quit();
    }
}
