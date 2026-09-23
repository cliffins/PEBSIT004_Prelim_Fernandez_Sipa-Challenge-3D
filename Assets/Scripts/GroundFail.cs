using UnityEngine;

public class GroundFail : MonoBehaviour
{
    private void OnCollisionEnter(Collision collision)
    {
        SipaController sipa =
            collision.gameObject.GetComponent<SipaController>();

        if (sipa != null)
        {
            Debug.Log("Sipa touched the ground!");

            if (GameManager.Instance != null &&
                GameManager.Instance.IsPlaying)
            {
                GameManager.Instance.GameOver();
            }
        }
    }
}