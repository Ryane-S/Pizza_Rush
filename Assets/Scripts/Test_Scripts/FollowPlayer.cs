using System;
using UnityEngine;

public class FollowPlayer : MonoBehaviour
{
    public GameObject player;
    [SerializeField] private Vector3 offset = new Vector3(0,0,0);

    // Update is called once per frame
    void Update()
    {
        transform.position = player.transform.position + offset;
    }
}
