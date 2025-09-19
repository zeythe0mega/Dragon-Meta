using UnityEngine;

public class controller : MonoBehaviour
{
    public float moveSpeed = 5f;
    float XInput;
    float YInput;
    Rigidbody rb;
    Animator animator; // Reference to Animator

    void Start()
    {
        rb = GetComponent<Rigidbody>();
        animator = GetComponent<Animator>(); // Get Animator component
    }

    void Update()
    {
        XInput = Input.GetAxis("Horizontal");
        YInput = Input.GetAxis("Vertical");

        // Set Animator parameters (example: "Speed" parameter)
        if (animator != null)
        {
            float speed = new Vector2(XInput, YInput).magnitude;
            animator.SetFloat("Speed", speed);
        }
    }

    void FixedUpdate()
    {
        Vector3 move = new Vector3(XInput, 0, YInput) * moveSpeed;
        rb.AddForce(move, ForceMode.Force);
    }
}