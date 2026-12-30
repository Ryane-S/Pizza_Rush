using System;
using UnityEngine;
using UnityEngine.UIElements;

public class FollowPlayer : MonoBehaviour
{
    [Header("Player Relative Position")]
    public GameObject player;
    [SerializeField] private Vector3 playerUpperOffset = new Vector3(0f, 1.5f, 0f);

    [Header("Camera Relative Position")]
    [SerializeField] private Vector3 positionOffset = new(0, 0, 0);
    [SerializeField] private Vector3 rotationOffset = new(11.57f, 0, 0);

    [Header("Camera Collision")]
    [SerializeField] private float collisionRadius = 0.2f;
    [SerializeField] private float collisionPadding = 0.1f;
    [SerializeField] private LayerMask obstacleMask; // Walls and obstacles

    // Update is called once per frame
    void Update()
    {
        // Get the player's horizontal rotation
        float playerYaw = player.transform.eulerAngles.y;
        Quaternion yawRotation = Quaternion.Euler(0f, playerYaw, 0f);

        // Define a reference point above the player
        Vector3 playerUpperPosition = player.transform.position + playerUpperOffset;

        // Calculate the desired camera position (behind the player)
        Vector3 cameraDesiredPosition = player.transform.position + yawRotation * positionOffset;

        // Detect obstacles between the player and the camera
        Vector3 direction = cameraDesiredPosition - playerUpperPosition;
        float distance = direction.magnitude;

        if (Physics.SphereCast(playerUpperPosition, collisionRadius, direction.normalized, out RaycastHit hit, distance, obstacleMask))
        {
            // Move camera closer to the player if an obstacle is detected
            transform.position = playerUpperPosition + direction.normalized * Mathf.Max(0f, hit.distance - collisionPadding);
        }
        else transform.position = cameraDesiredPosition;
        

        // Apply camera rotation
        transform.rotation = Quaternion.Euler(
            rotationOffset.x,
            playerYaw + rotationOffset.y,
            rotationOffset.z
        );
    }
}