using UnityEngine;

public class PlayerController : MonoBehaviour
{
    [Header("Movement")]
    [SerializeField] private float moveSpeed = 4f;
    [SerializeField] private float xLimit = 4f;

    [Header("Kick")]
    [SerializeField] private KickZone kickZone;

    [Header("Animation")]
    [SerializeField] private Animator animator;

    private float moveDirection = 0f;

    private void Update()
    {
        if (GameManager.Instance == null)
            return;

        if (!GameManager.Instance.IsPlaying)
            return;

        MovePlayer();
    }

    private void MovePlayer()
    {
        Vector3 position = transform.position;

        position.x += moveDirection * moveSpeed * Time.deltaTime;

        position.x = Mathf.Clamp(
            position.x,
            -xLimit,
            xLimit
        );

        transform.position = position;
    }

    public void MoveLeft()
    {
        if (GameManager.Instance != null &&
            GameManager.Instance.IsPlaying)
        {
            moveDirection = -1f;
        }
    }

    public void MoveRight()
    {
        if (GameManager.Instance != null &&
            GameManager.Instance.IsPlaying)
        {
            moveDirection = 1f;
        }
    }

    public void StopMove()
    {
        moveDirection = 0f;
    }

    public void Kick()
    {
        if (GameManager.Instance == null ||
            !GameManager.Instance.IsPlaying)
        {
            return;
        }

        // Play the kick animation
        if (animator != null)
        {
            animator.SetTrigger("Kick");
        }
        else
        {
            Debug.LogWarning("Animator is not assigned!");
        }

        // Check if KickZone is assigned
        if (kickZone == null)
        {
            Debug.LogError("KickZone is not assigned!");
            return;
        }

        // Try to kick the Sipa
        bool successfulKick = kickZone.TryKick();

        // Increase score only if the Sipa was successfully kicked
        if (successfulKick)
        {
            GameManager.Instance.AddScore(1);

            Debug.Log("Successful kick! Score +1");
        }
        else
        {
            Debug.Log("Kick animation played, but the Sipa was not in range.");
        }
    }
}