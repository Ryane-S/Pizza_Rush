using UnityEngine;

public class FollowPlayer : MonoBehaviour
{
    public GameObject player;

    [Header("Camera Movements")]
    [SerializeField] private Vector3 positionOffset = new(0, 0, 0);
    [SerializeField] private Vector3 rotationOffset = new(11.57f, 0, 0);

    // Update is called once per frame
    void Update()
    {
        // Get the player's horizontal rotation
        float playerYaw = player.transform.eulerAngles.y;
        Quaternion yawRotation = Quaternion.Euler(0f, playerYaw, 0f);

        // Calculate the camera position (behind the player)
        transform.position = player.transform.position + (yawRotation * positionOffset);

        // Apply camera rotation
        transform.rotation = Quaternion.Euler(
            rotationOffset.x,
            playerYaw + rotationOffset.y,
            rotationOffset.z
        );
    }
}