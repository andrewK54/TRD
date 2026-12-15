using UnityEngine;

public class BoatController : MonoBehaviour
{
    public float speed = 5f;
    public Rigidbody boatRigidbody;
    public KeyCode forwardKey = KeyCode.W;

    private void FixedUpdate()
    {
        if (Input.GetKeyDown(KeyCode.Space))
        {
            boatRigidbody.AddForce(Vector3.up * 10f, ForceMode.Impulse);
        }
    }
}
