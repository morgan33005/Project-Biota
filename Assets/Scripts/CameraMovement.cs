using UnityEngine;
using UnityEngine.InputSystem;

public class CameraMovement : MonoBehaviour
{
    private Camera cam;
    
    [Header("Camera Settings")]
    [SerializeField] private float moveSpeed = 10f;

    [Header("Zoom Settings")]
    [SerializeField] private float zoomSpeed = 2f;
    [SerializeField] private float minZoom = 2f;
    [SerializeField] private float maxZoom = 20f;
    [SerializeField] private float zoomSmoothTime = 0.1f;

    private float targetZoom;
    private float zoomVelocity;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        // Cache the camera component
        cam = GetComponent<Camera>();
        
        if (cam != null)
        {
            targetZoom = cam.orthographicSize;
        }
    }

    // Update is called once per frame
    void Update()
    {
        HandleMovement();
        HandleZoom();
    }

    private void HandleMovement(){
        // Check if a keyboard is available
        if (Keyboard.current == null) return;

        Vector3 direction = Vector3.zero;

        // Check WASD and Arrow keys
        if (Keyboard.current.wKey.isPressed || Keyboard.current.upArrowKey.isPressed)
            direction.y += 1f;
        if (Keyboard.current.sKey.isPressed || Keyboard.current.downArrowKey.isPressed)
            direction.y -= 1f;
        if (Keyboard.current.aKey.isPressed || Keyboard.current.leftArrowKey.isPressed)
            direction.x -= 1f;
        if (Keyboard.current.dKey.isPressed || Keyboard.current.rightArrowKey.isPressed)
            direction.x += 1f;

        // Normalize to prevent faster diagonal movement
        direction.Normalize();

        // Move the camera
        transform.position += direction * moveSpeed * Time.unscaledDeltaTime;
    }

    private void HandleZoom(){
        if (Mouse.current == null || cam == null) return;

        // Get the scroll wheel vector (Y axis tracks up/down scrolling)
        float scrollInput = Mouse.current.scroll.ReadValue().y;

        if (Mathf.Abs(scrollInput) > 0.01f)
        {
            // Scrolling up gives a positive value (zoom in -> decrease orthographic size)
            // Scrolling down gives a negative value (zoom out -> increase orthographic size)
            targetZoom -= scrollInput * zoomSpeed * 0.01f;
            
            // Keep the target zoom within your specified min and max bounds
            targetZoom = Mathf.Clamp(targetZoom, minZoom, maxZoom);
        }

        // Smoothly interpolate to the target zoom value
        cam.orthographicSize = Mathf.SmoothDamp(cam.orthographicSize, targetZoom, ref zoomVelocity, zoomSmoothTime, Mathf.Infinity, Time.unscaledDeltaTime);
    }
}
