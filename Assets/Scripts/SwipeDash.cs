using UnityEngine;

public class SwipeDash : MonoBehaviour
{
    private Vector2 startTouchPosition, endTouchPosition;
    private Rigidbody2D rb;

    public float dashForce = 10f;

    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
    }

    void Update()
    {
        // Works only when there's at least 1 touch
        if (Input.touchCount > 0)
        {
            Touch touch = Input.GetTouch(0);

            // Start swipe
            if (touch.phase == TouchPhase.Began)
            {
                startTouchPosition = touch.position;
            }

            // End swipe
            if (touch.phase == TouchPhase.Ended)
            {
                endTouchPosition = touch.position;

                Vector2 swipeDirection = (endTouchPosition - startTouchPosition).normalized;

                // Apply dash
                rb.AddForce(swipeDirection * dashForce, ForceMode2D.Impulse);
            }
        }
    }
}
