using UnityEngine;

public class KickZone : MonoBehaviour
{
    [SerializeField] private float kickForce = 6.5f;
    [SerializeField] private float sideForce = 0.5f;

    private SipaController currentSipa;

    private void OnTriggerEnter(Collider other)
    {
        SipaController sipa = other.GetComponentInParent<SipaController>();

        if (sipa != null)
        {
            currentSipa = sipa;
            Debug.Log("Sipa ENTERED KickZone");
        }
    }

    private void OnTriggerStay(Collider other)
    {
        SipaController sipa = other.GetComponentInParent<SipaController>();

        if (sipa != null)
        {
            currentSipa = sipa;
        }
    }

    private void OnTriggerExit(Collider other)
    {
        SipaController sipa = other.GetComponentInParent<SipaController>();

        if (sipa != null && sipa == currentSipa)
        {
            currentSipa = null;
            Debug.Log("Sipa LEFT KickZone");
        }
    }

    public bool TryKick()
    {
        Debug.Log("TryKick() was called");

        if (currentSipa == null)
        {
            Debug.LogWarning("KICK FAILED: No Sipa detected inside KickZone");
            return false;
        }

        Rigidbody rb = currentSipa.Body;

        if (rb == null)
        {
            Debug.LogError("KICK FAILED: Sipa Rigidbody is missing");
            return false;
        }

        rb.linearVelocity = new Vector3(
            rb.linearVelocity.x * 0.3f,
            0f,
            0f
        );

        float randomSide = Random.Range(-sideForce, sideForce);

        rb.AddForce(
            new Vector3(randomSide, kickForce, 0f),
            ForceMode.Impulse
        );

        Debug.Log("KICK SUCCESS! Sipa launched upward.");

        return true;
    }
}