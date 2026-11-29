using System;
using UnityEngine;
using UnityEngine.InputSystem;

public class CameraSettings : MonoBehaviour
{
    [SerializeField] private float smoothTime = 1;
    [SerializeField] private bool smoothMode = true;
    [SerializeField] private float zoomMin = 1;
    [SerializeField] private float zoomMax = 3.5f;
    [SerializeField] private float zoomSpeed = 0.1f;
    private GameObject player;
    private Vector3 velocity;
    private float target;
    private Camera cam;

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
        cam = gameObject.GetComponent<Camera>();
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
        float scroll = Mouse.current.scroll.ReadValue().y;
        if (scroll != 0) 
        {
            target = Math.Clamp(cam.orthographicSize - scroll * zoomSpeed, zoomMin, zoomMax);
            cam.orthographicSize = Mathf.Lerp(cam.orthographicSize, target, 1f - Mathf.Exp(-zoomSpeed * Time.deltaTime));
        }
        
    }
}
