using UnityEngine;
using System.Collections;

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

    private Coroutine kickRoutine;
    private bool isMoving = false;

    private void Start()
    {
        ShowIdle();
    }

    public void ShowIdle()
    {
        isMoving = false;

        if (kickRoutine == null && spriteRenderer != null)
        {
            spriteRenderer.sprite = idleSprite;
        }
    }

    public void ShowMove(float direction)
    {
        isMoving = true;

        if (spriteRenderer == null)
            return;

        if (kickRoutine == null)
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
        if (kickRoutine != null)
        {
            StopCoroutine(kickRoutine);
        }

        kickRoutine = StartCoroutine(KickSpriteRoutine());
    }

    private IEnumerator KickSpriteRoutine()
    {
        if (spriteRenderer != null)
        {
            spriteRenderer.sprite = kickSprite;
        }

        yield return new WaitForSeconds(kickDisplayTime);

        kickRoutine = null;

        if (spriteRenderer == null)
            yield break;

        if (isMoving)
        {
            spriteRenderer.sprite = moveSprite;
        }
        else
        {
            spriteRenderer.sprite = idleSprite;
        }
    }
}