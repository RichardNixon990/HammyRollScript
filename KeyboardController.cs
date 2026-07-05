using UnityEngine;

public class KeyboardController : MonoBehaviour
{
    public float speed = 10f;
    public Transform cameraP2;
    [SerializeField] private Rigidbody rb;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        rb = GetComponent<Rigidbody>();
    }

    // Update is called once per frame
    void FixedUpdate()
    {
        float movementHorizontal = Input.GetAxis("Horizontal");
        float moveVertical = Input.GetAxis("Vertical");

        Vector3 camForward = cameraP2.forward;
        Vector3 camRight = cameraP2.right;

        camForward.y = 0f;
        camRight.y = 0f;

        camForward.Normalize();
        camRight.Normalize();

        Vector3 Movement = (camForward * moveVertical) + (camRight * movementHorizontal);

        rb.AddForce(Movement * speed);
    }
}
