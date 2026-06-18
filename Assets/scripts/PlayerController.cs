using UnityEngine;
using UnityEngine.InputSystem;
using System.Collections;

public class PlayerController : MonoBehaviour
{
    [Header("Movement Settings")]
    [SerializeField] private float forwardSpeed = 25f;

    [Header("Lane Settings")]
    [SerializeField] private int laneCount = 3;
    [SerializeField] private float laneWidth = 3f;

    [Header("Swipe Settings")]
    [SerializeField] private float minSwipeDistance = 50f;

    [Header("Tilt Settings")]
    [SerializeField] private float tiltAngle = -30f;
    [SerializeField] private float tiltSpeed = 5f;
    [SerializeField] private float turnYAngle = 15f;
    [SerializeField] private float turnYSpeed = 5f;

    [Header("Spawn Settings")]
    public Transform spawnPoint;

    private int currentLane = 1;
    private float targetX;
    private Vector2 touchStartPosition;
    private bool isTouching = false;
    private float xVelocity = 0f;

    // Публичные свойства для системы сохранений
    public int CurrentLane => currentLane;
    public float ForwardSpeed => forwardSpeed;
    
    // Публичные свойства для записи
    public int CurrentLaneValue { get => currentLane; set => currentLane = value; }
    public float ForwardSpeedValue { get => forwardSpeed; set => forwardSpeed = value; }

    private float targetRotationZ = 0f;
    private float targetRotationY = 0f;

    private float initialForwardSpeed;
    private Vector3 initialPosition;
    private int initialLane;

    private bool isGameOver = false;
    private bool canControl = true;
    private bool isInvulnerable = false;
    private bool isSpawned = false;

    private void Awake()
    {
        initialForwardSpeed = forwardSpeed;
        initialPosition = transform.position;
        initialLane = currentLane;
    }

    private void Start()
    {
        targetX = transform.position.x;
    }

    private void Update()
    {
        if (isGameOver)
        {
            forwardSpeed = 0f;
            return;
        }

        if (canControl)
        {
            HandleInput();
            HandleTouchInput();
        }

        float newX = Mathf.SmoothDamp(transform.position.x, targetX, ref xVelocity, 0.1f);
        float newZ = transform.position.z + forwardSpeed * Time.deltaTime;
        transform.position = new Vector3(newX, transform.position.y, newZ);

        float currentZRotation = Mathf.LerpAngle(transform.eulerAngles.z, targetRotationZ, Time.deltaTime * tiltSpeed);
        float currentYRotation = Mathf.LerpAngle(transform.eulerAngles.y, targetRotationY, Time.deltaTime * turnYSpeed);
        transform.rotation = Quaternion.Euler(transform.eulerAngles.x, currentYRotation, currentZRotation);

        if (Mathf.Abs(targetX - transform.position.x) < 0.05f)
        {
            targetRotationZ = 0f;
            targetRotationY = 0f;
        }
    }

    private void HandleInput()
    {
        if (Keyboard.current.leftArrowKey.wasPressedThisFrame || Keyboard.current.aKey.wasPressedThisFrame)
        {
            ChangeLane(-1);
        }
        else if (Keyboard.current.rightArrowKey.wasPressedThisFrame || Keyboard.current.dKey.wasPressedThisFrame)
        {
            ChangeLane(1);
        }
    }

    private void HandleTouchInput()
    {
        if (Touchscreen.current != null)
        {
            var touch = Touchscreen.current.primaryTouch;

            if (touch.press.wasPressedThisFrame)
            {
                touchStartPosition = touch.position.ReadValue();
                isTouching = true;
            }
            else if (touch.press.isPressed && isTouching)
            {
                CheckSwipe(touch.position.ReadValue());
            }
            else if (touch.press.wasReleasedThisFrame)
            {
                isTouching = false;
            }
        }
    }

    private void CheckSwipe(Vector2 currentTouchPosition)
    {
        float swipeDistance = currentTouchPosition.x - touchStartPosition.x;

        if (Mathf.Abs(swipeDistance) > minSwipeDistance)
        {
            if (swipeDistance < 0)
                ChangeLane(-1);
            else
                ChangeLane(1);

            isTouching = false;
        }
    }

    private void ChangeLane(int direction)
    {
        if (!canControl) return;

        int newLane = Mathf.Clamp(currentLane + direction, 0, laneCount - 1);
        if (newLane != currentLane)
        {
            currentLane = newLane;
            targetX = (currentLane - (laneCount - 1) / 2f) * laneWidth;
            targetRotationZ = direction * tiltAngle;
            targetRotationY = direction * turnYAngle;
        }
    }

    public void AdjustSpeed(float delta)
    {
        forwardSpeed += delta;
        forwardSpeed = Mathf.Clamp(forwardSpeed, 0f, 100f);
    }

    private void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.yellow;
        for (int i = 0; i < laneCount; i++)
        {
            float laneX = (i - (laneCount - 1) / 2f) * laneWidth;
            Vector3 lanePos = new Vector3(laneX, transform.position.y, transform.position.z);
            Gizmos.DrawWireCube(lanePos, new Vector3(0.5f, 0.5f, 2f));
        }
    }

    public void ResetPlayer()
    {
        forwardSpeed = initialForwardSpeed;
        if (spawnPoint != null)
        {
            // Place the player exactly at the configured spawn point (keep Y) so editor-placed spawn height is respected
            SpawnAt(spawnPoint, alignToGround: false);
            // Start a short validation coroutine to ensure the player didn't end up below the road colliders;
            // if detected, try to fix placement shortly after physics settles.
            StartCoroutine(ValidateSpawnAndFix(6, 1, 0.5f, 0.05f));
        }
        else
        {
            transform.position = initialPosition;
        }
        currentLane = initialLane;
        targetX = (currentLane - (laneCount - 1) / 2f) * laneWidth;
        xVelocity = 0f;
        targetRotationZ = 0f;
        targetRotationY = 0f;
        isGameOver = false;
        canControl = true;
        // isSpawned will be set by the spawn coroutine once position is validated
    }

    /// <summary>
    /// Спавнит игрока в указанной точке и аккуратно выравнивает по поверхности (raycast вниз).
    /// Сбрасывает физику (velocity) и вращение при наличии Rigidbody.
    /// </summary>
    public void SpawnAt(Transform spawn, bool alignToGround = true, float raycastHeight = 5f, float extraOffset = 0.05f)
    {
        if (spawn == null) return;

        Vector3 pos = spawn.position;

        // Use retrying spawn coroutine to ensure road colliders are present (or to place exactly if alignToGround==false)
        StartCoroutine(SpawnAtPositionWithRetry(pos, 5, 1, raycastHeight, extraOffset, alignToGround));
    }

    /// <summary>
    /// Спавнит игрока в указанной позиции (аналог SpawnAt для Vector3).
    /// </summary>
    public void SpawnAtPosition(Vector3 position, bool alignToGround = true, float raycastHeight = 5f, float extraOffset = 0.05f)
    {
        // Start the retrying spawn routine
        StartCoroutine(SpawnAtPositionWithRetry(position, 5, 1, raycastHeight, extraOffset, alignToGround));
    }

    /// <summary>
    /// Tries to place the player at the given position, retrying if no ground is detected beneath.
    /// Waits using FixedUpdate to allow physics/colliders to register.
    /// </summary>
    private System.Collections.IEnumerator SpawnAtPositionWithRetry(Vector3 position, int maxRetries = 8, int waitFixedUpdates = 2, float raycastHeight = 5f, float extraOffset = 0.05f, bool alignToGround = true)
    {
        int attempt = 0;
        bool placed = false;

        Collider col = GetComponent<Collider>();
        float halfHeight = 0f;
        if (col != null) halfHeight = col.bounds.extents.y;

        while (attempt <= maxRetries && !placed)
        {
            Vector3 pos = position;

            RaycastHit hit;

            if (alignToGround)
            {
                // Raycast down to find ground
                Vector3 rayStart = pos + Vector3.up * raycastHeight;
                if (Physics.Raycast(rayStart, Vector3.down, out hit, raycastHeight + 1f))
                {
                    pos.y = hit.point.y + halfHeight + extraOffset;
                }
                else
                {
                    // If no hit, place at requested Y for now
                    pos.y = position.y;
                }
            }
            else
            {
                // Keep exact spawn Y
                pos.y = position.y;
            }

            // Apply position and reset physics
            transform.position = pos;
            transform.rotation = Quaternion.identity;

            var rb = GetComponent<Rigidbody>();
            if (rb != null)
            {
                rb.linearVelocity = Vector3.zero;
                rb.angularVelocity = Vector3.zero;
                rb.Sleep();
            }

            gameObject.SetActive(true);

            // Ensure transforms are synced to physics
            Physics.SyncTransforms();

            // Wait a few FixedUpdates to allow colliders to register
            for (int i = 0; i < waitFixedUpdates; i++)
                yield return new WaitForFixedUpdate();

            // After waiting, if we are aligning to ground, check again if there's ground below within reasonable distance
            if (alignToGround)
            {
                Vector3 checkStart = transform.position + Vector3.up * raycastHeight;
                if (Physics.Raycast(checkStart, Vector3.down, out hit, raycastHeight + 1f))
                {
                    // Good — place precisely on hit
                    transform.position = new Vector3(transform.position.x, hit.point.y + halfHeight + extraOffset, transform.position.z);
                    placed = true;
                    break;
                }
            }
            else
            {
                // If we don't align to ground, consider placement successful immediately
                placed = true;
                break;
            }

            // Not placed — increment attempt and try again (raise spawn point slightly on retry)
            attempt++;
            position += Vector3.up * 1f; // try 1 unit higher next time
        }

        if (!placed)
        {
            // Final fallback: put player somewhat above and let physics drop them
            transform.position = position + Vector3.up * 3f;
            Physics.SyncTransforms();
        }

        // Final physics reset and mark spawned
        var finalRb = GetComponent<Rigidbody>();
        if (finalRb != null)
        {
            finalRb.linearVelocity = Vector3.zero;
            finalRb.angularVelocity = Vector3.zero;
            finalRb.Sleep();
        }

        isSpawned = true;
        yield break;
    }

    /// <summary>
    /// After spawning at the configured spawn point, validate that the player is not below the ground.
    /// If the player's Y is significantly below the detected ground, attempt to reposition above the ground.
    /// Runs a few checks using FixedUpdate to let physics/colliders settle.
    /// </summary>
    private System.Collections.IEnumerator ValidateSpawnAndFix(int checks = 10, int waitFixedUpdates = 1, float maxAllowedBelowGround = 0.5f, float extraOffset = 0.05f)
    {
        Collider col = GetComponent<Collider>();
        float halfHeight = 0f;
        if (col != null) halfHeight = col.bounds.extents.y;

        for (int attempt = 0; attempt < checks; attempt++)
        {
            for (int i = 0; i < waitFixedUpdates; i++)
                yield return new WaitForFixedUpdate();

            // Raycast down from a bit above current position to find nearest ground
            RaycastHit hit;
            Vector3 rayStart = transform.position + Vector3.up * 5f;
            if (Physics.Raycast(rayStart, Vector3.down, out hit, 50f))
            {
                float desiredY = hit.point.y + halfHeight + extraOffset;
                if (transform.position.y + maxAllowedBelowGround < desiredY)
                {
                    // Player is too far below ground — lift to safe position
                    transform.position = new Vector3(transform.position.x, desiredY + 0.05f, transform.position.z);
                    var rb = GetComponent<Rigidbody>();
                    if (rb != null)
                    {
                        rb.linearVelocity = Vector3.zero;
                        rb.angularVelocity = Vector3.zero;
                        rb.Sleep();
                    }
                    // After fix, continue one more FixedUpdate then exit
                    yield return new WaitForFixedUpdate();
                    yield break;
                }
                else
                {
                    // Good — within acceptable range
                    yield break;
                }
            }
            else
            {
                // No ground detected yet — nudge upward a bit and retry
                transform.position += Vector3.up * 1f;
            }
        }

        // If we exit loop without detecting ground, final fallback: lift player above and let physics drop
        transform.position += Vector3.up * 3f;
        Physics.SyncTransforms();
        yield break;
    }

    // Публичный флаг, показывает, был ли игрок уже заспавнен
    public bool IsSpawned => isSpawned;

    public void SetGameOver()
    {
        isGameOver = true;
        canControl = false;
    }

    public void SetGameOver(bool value)
    {
        isGameOver = value;
        canControl = !value;
    }

    // public void ContinueGame()
    // {
    //     isGameOver = false;
    //     canControl = true;
    //     forwardSpeed = initialForwardSpeed;
    //     StartCoroutine(InvulnerabilityCoroutine());
    // }

    // public void RefillFuel()
    // {
    //     // Здесь будет логика восстановления бензина
    // }

    // private IEnumerator InvulnerabilityCoroutine()
    // {
    //     isInvulnerable = true;
    //     yield return new WaitForSeconds(2f);
    //     isInvulnerable = false;
    // }

    public bool IsGameOver()
    {
        return isGameOver;
    }

    public bool CanControl()
    {
        return canControl;
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Car"))
        {
            if (isInvulnerable)
                return;
            SetGameOver();
        }
    }
}