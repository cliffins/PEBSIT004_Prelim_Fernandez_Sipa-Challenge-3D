using UnityEngine;

[RequireComponent(typeof(Rigidbody))]
public class SipaController : MonoBehaviour
{
    private Rigidbody rb;

    public Rigidbody Body => rb;

    private void Awake()
    {
        rb = GetComponent<Rigidbody>();
    }

    public void SetFrozen(bool frozen)
    {
        if (frozen)
        {
            rb.linearVelocity = Vector3.zero;
            rb.angularVelocity = Vector3.zero;
        }

        rb.isKinematic = frozen;
    }
}