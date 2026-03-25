using UnityEngine;

public class PlayerMovement : MonoBehaviour
{
    public float speed = 8f;

    public float minX = -4.5f;
    public float maxX = 4.5f;

    private Rigidbody rb;

    void Start()
    {
        rb = GetComponent<Rigidbody>();
    }

    void FixedUpdate()
    {
        float move = Input.GetAxis("Horizontal");

        Vector3 newPosition = rb.position +
                              Vector3.right * move * speed * Time.fixedDeltaTime;

        // Clamp the X position
        newPosition.x = Mathf.Clamp(newPosition.x, minX, maxX);

        rb.MovePosition(newPosition);
    }
}