using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.Controls;

public class SwipeTest : MonoBehaviour
{
    [SerializeField] private float minSwipeDistance = 50f;
    
    private Vector2 startPosition;
    private bool isSwiping;

    private void Update()
    {
        // Эмуляция тача мышью
        if (Mouse.current.leftButton.wasPressedThisFrame)
        {
            startPosition = Mouse.current.position.ReadValue();
            isSwiping = true;
            
        }

        if (isSwiping && Mouse.current.leftButton.isPressed)
        {
            Vector2 currentPosition = Mouse.current.position.ReadValue();
            Vector2 delta = currentPosition - startPosition;
            
            if (delta.magnitude >= minSwipeDistance)
            {
                DetectSwipe(delta);
                isSwiping = false;
            }
        }

        if (Mouse.current.leftButton.wasReleasedThisFrame)
        {
            isSwiping = false;
        }
    }

    private void DetectSwipe(Vector2 delta)
    {
        if (Mathf.Abs(delta.x) > Mathf.Abs(delta.y))
        {
            if (delta.x > 0)
            {
                // swipe right detected (log removed)
            }
            else
            {
                // swipe left detected (log removed)
            }
        }
    }
}