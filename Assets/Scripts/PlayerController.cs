using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerController : MonoBehaviour
{
    [Header("Movement")]
    [SerializeField] private float moveSpeed = 4f;
    [SerializeField] private float xLimit = 4f;

    [Header("Kick")]
    [SerializeField] private KickZone kickZone;

    [Header("Player Visual")]
    [SerializeField] private PlayerVisualController playerVisual;

    // Used by the mobile LEFT and RIGHT buttons
    private float mobileMoveDirection = 0f;

    private void Update()
    {
        if (GameManager.Instance == null)
            return;

        if (!GameManager.Instance.IsPlaying)
            return;

        HandleKeyboardInput();
        MovePlayer();
    }

    private void HandleKeyboardInput()
    {
        // SPACE = Kick
        if (Keyboard.current != null && Keyboard.current.spaceKey.wasPressedThisFrame)
        {
            Kick();
        }
    }

    private void MovePlayer()
    {
        float keyboardDirection = 0f;
        Keyboard keyboard = Keyboard.current;

        // A or Left Arrow = move left
        if (keyboard != null && (keyboard.aKey.isPressed || keyboard.leftArrowKey.isPressed))
        {
            keyboardDirection = -1f;
        }

        // D or Right Arrow = move right
        if (keyboard != null && (keyboard.dKey.isPressed || keyboard.rightArrowKey.isPressed))
        {
            keyboardDirection = 1f;
        }

        // Keyboard has priority when a keyboard key is held.
        // Otherwise use the mobile button direction.
        float finalDirection =
            keyboardDirection != 0f
            ? keyboardDirection
            : mobileMoveDirection;

        Vector3 position = transform.position;

        position.x +=
            finalDirection * moveSpeed * Time.deltaTime;

        position.x = Mathf.Clamp(
            position.x,
            -xLimit,
            xLimit
        );

        transform.position = position;

        // Update the player picture
        if (playerVisual != null)
        {
            if (finalDirection != 0f)
            {
                playerVisual.ShowMove(finalDirection);
            }
            else
            {
                playerVisual.ShowIdle();
            }
        }
    }

    // MOBILE LEFT BUTTON
    public void MoveLeft()
    {
        if (GameManager.Instance != null &&
            GameManager.Instance.IsPlaying)
        {
            mobileMoveDirection = -1f;
        }
    }

    // MOBILE RIGHT BUTTON
    public void MoveRight()
    {
        if (GameManager.Instance != null &&
            GameManager.Instance.IsPlaying)
        {
            mobileMoveDirection = 1f;
        }
    }

    // Called when mobile movement button is released
    public void StopMove()
    {
        mobileMoveDirection = 0f;
    }

    // MOBILE KICK BUTTON + SPACEBAR
    public void Kick()
    {
        if (GameManager.Instance == null ||
            !GameManager.Instance.IsPlaying)
        {
            return;
        }

        // Show kick sprite
        if (playerVisual != null)
        {
            playerVisual.ShowKick();
        }

        if (kickZone == null)
        {
            Debug.LogError(
                "KickZone is not assigned to PlayerController!"
            );

            return;
        }

        bool successfulKick = kickZone.TryKick();

        if (successfulKick)
        {
            GameManager.Instance.AddScore(1);
            if (GameUsabilityUI.Instance != null)
                GameUsabilityUI.Instance.ShowKickFeedback(true);

            Debug.Log(
                "Successful kick! Score +1"
            );
        }
        else
        {
            if (GameUsabilityUI.Instance != null)
                GameUsabilityUI.Instance.ShowKickFeedback(false);
            Debug.Log(
                "Kick attempted, but Sipa was not inside KickZone."
            );
        }
    }
}
