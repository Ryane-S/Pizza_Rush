using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;

public class GameManager : MonoBehaviour
{
    [Header("Game Settings")]
    [SerializeField] private DayNightCycle dayNightCycle;
    [SerializeField] private Transform[] deliveryZones;

    [Header("Game Score")]
    public int score = 0;

    [Header("UI Settings")]
    [SerializeField] private UIManager uiManager;

    [Header("End Game UI")]
    [SerializeField] private GameObject endPanel;
    [SerializeField] private TMP_Text finalScoreText;

    private float gameDuration;
    private float elapsedTime = 0f;
    private Transform currentDestination;
    private bool hasOrder = false;
    private bool gameEnded = false;

    public float RemainingTime
    {
        get { return Mathf.Max(0f, gameDuration - elapsedTime); }
    }

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        gameDuration = dayNightCycle.CycleDuration;
        endPanel.SetActive(false);
    }

    // Update is called once per frame
    void Update()
    {
        if (gameEnded) return;

        elapsedTime += Time.deltaTime;
        if (elapsedTime > gameDuration) EndGame();
    }

    public void PickupOrder()
    {
        if (gameEnded) return;
        if (hasOrder)
        {
            uiManager.ShowMessage("You already have an order !");
            return;
        }

        // Choose next destination randomly
        int randomIndex = Random.Range(0, deliveryZones.Length);
        currentDestination = deliveryZones[randomIndex];
        hasOrder = true;
        uiManager.ShowMessage("New Order ! Go to : " + currentDestination.parent.name);
    }

    public void DeliverOrder(Transform deliveryZone)
    {
        if (gameEnded) return;
        if (!hasOrder)
        {
            uiManager.ShowMessage("You don't have an order !");
            return;
        }

        // If the delivered zone is the right one, increment score
        if (deliveryZone == currentDestination)
        {
            score++;
            uiManager.ShowMessage("Delivery Successful !");
            hasOrder = false;
            currentDestination = null;
        }
        else uiManager.ShowMessage("Wrong House ! Keep Looking ...");
    }

    public void QuitToMainMenu()
    {
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex - 1);
    }

    public void RestartLevel()
    {
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }

    private void EndGame()
    {
        gameEnded = true;

        // Display the final score and endPanel
        finalScoreText.text = "Final Score : " + score;
        endPanel.SetActive(true);
    }
}
