using UnityEngine;

public class Launcher : MonoBehaviour
{
    public float forcePower = 500f;
    private Rigidbody rb;

    void Start()
    {
        rb = GetComponent<Rigidbody>();
        rb.AddForce(transform.forward * forcePower, ForceMode.Impulse);
    }
}
