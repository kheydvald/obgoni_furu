using UnityEngine;
using UnityEngine.InputSystem;

public class SwipeController : MonoBehaviour
{
    [SerializeField] private InputActionReference swipeAction;
    [SerializeField] private float minSwipeDistance = 50f;
    
    private Vector2 startTouchPosition;
    private bool isSwiping;

    private void OnEnable()
    {
        swipeAction.action.Enable();
        swipeAction.action.started += OnTouchStarted;
        swipeAction.action.performed += OnTouchPerformed;
    }

    private void OnDisable()
    {
        swipeAction.action.Disable();
        swipeAction.action.started -= OnTouchStarted;
        swipeAction.action.performed -= OnTouchPerformed;
    }

    private void OnTouchStarted(InputAction.CallbackContext context)
    {
        startTouchPosition = context.ReadValue<Vector2>();
        isSwiping = true;
    }

    private void OnTouchPerformed(InputAction.CallbackContext context)
    {
        if (!isSwiping) return;
        
        Vector2 currentPosition = context.ReadValue<Vector2>();
        Vector2 swipeDelta = currentPosition - startTouchPosition;
        
        if (swipeDelta.magnitude >= minSwipeDistance)
        {
            if (swipeDelta.x > 0)
            {
                // Swipe Right detected (log removed)
                // Выполнить действие для свайпа вправо
            }
            else
            {
                // Swipe Left detected (log removed)
                // Выполнить действие для свайпа влево
            }
        }
        
        isSwiping = false;
    }

    private void Update()
    {
        // Дополнительная проверка для отпускания пальца
        if (isSwiping && Touchscreen.current?.primaryTouch.press.isPressed == false)
        {
            isSwiping = false;
        }
    }
}