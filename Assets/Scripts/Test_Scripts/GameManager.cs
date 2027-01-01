using UnityEngine;
using UnityEngine.SceneManagement;

public class GameManager : MonoBehaviour
{
    [Header("Game Settings")]
    [SerializeField] private DayNightCycle dayNightCycle;
    [SerializeField] private Transform[] deliveryZones;

    [Header("Game Score")]
    public int score = 0;

    private float gameDuration;
    private float elapsedTime = 0f;
    private Transform currentDestination;
    private bool hasOrder = false;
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

    public void PickupOrder()
    {
        if (gameEnded) return;
        if (hasOrder) Debug.Log("You already have an order");

        // Choose next destination randomly
        int randomIndex = Random.Range(0, deliveryZones.Length);
        currentDestination = deliveryZones[randomIndex];
        hasOrder = true;
        Debug.Log("New Order ! Go to : " + currentDestination.parent.name);
    }

    public void DeliverOrder(Transform deliveryZone)
    {
        if (gameEnded) return;
        if (!hasOrder) Debug.Log("You don't have an order !");

        // If the delivered zone is the right one, increment score
        if (deliveryZone == currentDestination)
        {
            score++;
            Debug.Log("Delivery Successful !");
            hasOrder = false;
            currentDestination = null;
        }
        else Debug.Log("Wrong House ! Keep Looking ...");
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
        Debug.Log("END !");
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex - 1);
    }
}
