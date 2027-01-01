
using UnityEngine;

public class PlayerDelivery : MonoBehaviour
{
    [SerializeField] private GameManager gameManager;

    private void OnTriggerEnter(Collider other)
    {
        // The player enters the pizzeria
        if (other.CompareTag("Pickup")) gameManager.PickupOrder();

        // The player enters a delivery zone
        if (other.CompareTag("Delivery")) gameManager.DeliverOrder(other.transform);
    }
}
