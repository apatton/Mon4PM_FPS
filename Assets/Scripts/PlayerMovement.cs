using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerMovement : MonoBehaviour
{
    public Transform head;
    public float accelRate = 10f;
    public float sprintSpeed = 8f;
    public float walkSpeed = 5f;
    public float jumpHeight = 2f;
    public float lookSensitivity = 0.1f;

    Vector3 horizVelocity;
    float moveSpeed;
    Vector2 lookInput, moveInput;
    float headRotation = 0;
    Rigidbody rb;
    bool grounded = true;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        horizVelocity = Vector3.zero; 
        moveSpeed = walkSpeed;

        this.rb = GetComponent<Rigidbody>();

        Cursor.lockState = CursorLockMode.Locked;
    }

    // Update is called once per frame
    void Update()
    {
        // grounded check
        Ray ray = new Ray(this.transform.position + new Vector3(0,0.55f,0), Vector3.down);
        grounded = Physics.SphereCast(ray, 0.5f, 0.1f);

        // movement
        // backward: input(0,-1) => vel(0, 0, -5)
        // forward:  input(0,1)  => vel(0, 0, 5)
        // right:    input(1,0)  => vel(5, 0, 0)
        // left:    input(-1,0)  => vel(-5, 0, 0)

        // movement smoothing
        Vector3 targetVelocity = new Vector3(moveInput.x * moveSpeed, 0, moveInput.y * moveSpeed);
        horizVelocity = Vector3.Lerp(horizVelocity, targetVelocity, Time.deltaTime * accelRate);

        Vector3 localVelocity = new Vector3(horizVelocity.x, this.rb.linearVelocity.y, horizVelocity.z);
        this.rb.linearVelocity = transform.TransformDirection(localVelocity);

        // turn the 'Player' left and right
        // mouse x-input => 'Player' y-axis
        this.transform.Rotate(0, lookInput.x * lookSensitivity, 0);

        // turn the 'Head' up and down
        // mouse y-input => 'Head' x-axis
        headRotation -= lookInput.y * lookSensitivity;

        // limit to -90 and 90 degrees
        if (headRotation > 90) headRotation = 90;
        if (headRotation < -90) headRotation = -90;
        head.localEulerAngles = new Vector3(headRotation, 0, 0);

    }

    // InputSystem events
    void OnLook(InputValue value)
    {
        lookInput = value.Get<Vector2>();
    }
    void OnMove(InputValue value)
    {
        moveInput = value.Get<Vector2>();
    }
    void OnJump(InputValue value)
    {
        if (value.isPressed && grounded == true)
        {
            // formula to calculate jump speed from desired height
            float jumpSpeed = Mathf.Sqrt(-2f * Physics.gravity.y * jumpHeight);

            this.rb.linearVelocity = new Vector3(this.rb.linearVelocity.x, 
                                                jumpSpeed, 
                                                this.rb.linearVelocity.z);
        }
    }
    void OnSprint(InputValue value)
    {
        if (value.isPressed)
        {
            moveSpeed = sprintSpeed;
        }
        else
        {
            moveSpeed = walkSpeed;
        }
    }
}
