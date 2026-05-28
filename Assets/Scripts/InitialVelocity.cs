using UnityEngine;

public class InitialVelocity : MonoBehaviour
{
    public Vector3 velocity = Vector3.zero;

    void Start()
    {
        Rigidbody rb = GetComponent<Rigidbody>();
        if (rb != null)
            rb.AddForce(velocity, ForceMode.VelocityChange);
    }
}
