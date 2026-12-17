using UnityEngine;

public class TouchControls : MonoBehaviour
{
    void Update()
    {
        // Only allow touch controls while actually playing
        if (GameManager.Instance == null || !GameManager.Instance.IsPlaying) return;

        // --- PC MOUSE TESTING ---
        if (Input.GetMouseButtonDown(0))
        {
            if (Input.mousePosition.x > Screen.width / 2f)
            {
                if (PlayerController.Instance != null) PlayerController.Instance.TriggerJump();
            }
            else
            {
                if (PlayerController.Instance != null) PlayerController.Instance.TriggerSlide();
            }
        }
        // ------------------------

        // Check for touch input (Mobile)
        if (Input.touchCount > 0)
        {
            Touch touch = Input.GetTouch(0);

            if (touch.phase == TouchPhase.Began)
            {
                // Right half of the screen = Jump
                if (touch.position.x > Screen.width / 2f)
                {
                    if (PlayerController.Instance != null)
                        PlayerController.Instance.TriggerJump();
                }
                // Left half of the screen = Slide
                else
                {
                    if (PlayerController.Instance != null)
                        PlayerController.Instance.TriggerSlide();
                }
            }
        }
    }
}