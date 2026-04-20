using UnityEngine;


[RequireComponent(typeof(Rigidbody))]
public class BirdController : MonoBehaviour
{
    [Header("Flight Settings")]
    public float flapForce = 8f;
    public float flapCooldown = 0.3f;
    public float maxSpeed = 20f;
    public float glideGravity = 1.5f;
    public float diveGravity = 4f;

    [Header("Steering Settings")]
    public float pitchSpeed = 60f;
    public float rollSpeed = 80f;
    public float yawSpeed = 40f;
    public float bankAngleMax = 45f;

    [Header("Wind / Glide")]
    public float forwardDrift = 5f;
    public float windBoost = 3f;

    private Rigidbody rb;
    private float flapTimer = 0f;
    private bool isGliding = false;

    void Start()
    {
        rb = GetComponent<Rigidbody>();
        rb.useGravity = true;
        rb.linearDamping = 0.5f;
        rb.angularDamping = 2f;
        rb.freezeRotation = true;
    }

    void Update()
    {
        HandleInput();
        ClampSpeed();
    }

    void FixedUpdate()
    {
        ApplyGlideDrift();
    }

    void HandleInput()
    {
        flapTimer -= Time.deltaTime;

        if ((Input.GetKeyDown(KeyCode.Space) || Input.GetMouseButtonDown(0)) && flapTimer <= 0f)
        {
            Flap();
            flapTimer = flapCooldown;
            isGliding = false;
        }
        else
        {
            isGliding = true;
        }

        float pitchInput = -Input.GetAxis("Mouse Y") + Input.GetAxis("Vertical");
        transform.Rotate(Vector3.right * pitchInput * pitchSpeed * Time.deltaTime, Space.Self);

        float rollInput = -Input.GetAxis("Mouse X") - Input.GetAxis("Horizontal");
        float yawInput = Input.GetAxis("Mouse X") + Input.GetAxis("Horizontal");

        float currentRoll = rollInput * rollSpeed * Time.deltaTime;
        transform.Rotate(Vector3.forward * currentRoll, Space.Self);
        transform.Rotate(Vector3.up * yawInput * yawSpeed * Time.deltaTime, Space.Self);

        Vector3 euler = transform.eulerAngles;
        float roll = euler.z > 180 ? euler.z - 360 : euler.z;
        roll = Mathf.Clamp(roll, -bankAngleMax, bankAngleMax);
        transform.eulerAngles = new Vector3(euler.x, euler.y, roll);

        if (Input.GetKey(KeyCode.LeftShift))
        {
            rb.AddForce(transform.forward * windBoost, ForceMode.Acceleration);
        }

        if (Input.GetKey(KeyCode.S) || Input.GetKey(KeyCode.DownArrow))
        {
            // Diving - fast descent
            rb.useGravity = true;
            Physics.gravity = new Vector3(0, -9.81f * diveGravity, 0);
        }
        else if (isGliding)
        {
            Physics.gravity = new Vector3(0, -9.81f * glideGravity, 0);
        }
        else
        {
            Physics.gravity = new Vector3(0, -9.81f, 0);
        }
    }

    void Flap()
    {
        Vector3 vel = rb.linearVelocity;
        if (vel.y < 0) vel.y = 0;
        rb.linearVelocity = vel;

        rb.AddForce(transform.up * flapForce, ForceMode.Impulse);
        rb.AddForce(transform.forward * (flapForce * 0.5f), ForceMode.Impulse);
    }

    void ApplyGlideDrift()
    {
        if (isGliding)
        {
            rb.AddForce(transform.forward * forwardDrift, ForceMode.Acceleration);
        }
    }

    void ClampSpeed()
    {
        if (rb.linearVelocity.magnitude > maxSpeed)
        {
            rb.linearVelocity = rb.linearVelocity.normalized * maxSpeed;
        }
    }

    void OnDestroy()
    {
        Physics.gravity = new Vector3(0, -9.81f, 0);
    }
}