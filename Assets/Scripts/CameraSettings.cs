using System;
using UnityEngine;

public class CameraSettings : MonoBehaviour
{
    [SerializeField] private float smoothTime = 1;
    [SerializeField] private bool smoothMode = true;
    private GameObject player;
    private Vector3 velocity;

    void Start()
    {
        GameObject find = GameObject.FindWithTag("Player");
        if (find == null)
        {
            Debug.LogWarning("CameraSettings: GameObject with Tag 'Player' isn't found");
        }
        else
        {
            player = find;
        }
    }

    void LateUpdate()
    {
        if (player == null) return;
        Vector3 pos = player.transform.position;
        pos.z = transform.position.z;
        if (smoothMode)
        {
            transform.position = Vector3.SmoothDamp(transform.position, pos, ref velocity, smoothTime);    
        }
        else
        {
            transform.position = pos;
        }
    }
}
