using UnityEngine;

public class PlayerVisualController : MonoBehaviour
{
    [Header("Sprite Renderer")]
    [SerializeField] private SpriteRenderer spriteRenderer;

    [Header("Player Sprites")]
    [SerializeField] private Sprite idleSprite;
    [SerializeField] private Sprite moveSprite;
    [SerializeField] private Sprite kickSprite;

    [Header("Kick Animation")]
    [SerializeField] private float kickDisplayTime = 0.25f;

    private bool kickActive;
    private float kickUntil;
    private bool isMoving = false;

    private void Start()
    {
        ShowIdle();
    }

    public void ShowIdle()
    {
        isMoving = false;

        if (!kickActive && spriteRenderer != null)
        {
            spriteRenderer.sprite = idleSprite;
        }
    }

    public void ShowMove(float direction)
    {
        isMoving = true;

        if (spriteRenderer == null)
            return;

        if (!kickActive)
        {
            spriteRenderer.sprite = moveSprite;
        }

        // Flip character depending on direction
        if (direction < 0)
        {
            spriteRenderer.flipX = true;
        }
        else if (direction > 0)
        {
            spriteRenderer.flipX = false;
        }
    }

    public void ShowKick()
    {
        kickActive = true;
        kickUntil = Time.time + kickDisplayTime;
        if (spriteRenderer != null) spriteRenderer.sprite = kickSprite;
    }
    private void Update()
    {
        if (!kickActive || Time.time < kickUntil) return;
        kickActive = false;
        if (spriteRenderer != null) spriteRenderer.sprite = isMoving ? moveSprite : idleSprite;
    }
}
