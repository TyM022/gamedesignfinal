using UnityEngine;


public class WingAnimator : MonoBehaviour
{
    [Header("Wing Transforms")]
    public Transform leftWing; 
    public Transform rightWing; 

    [Header("Flap Animation")]
    public float flapAmplitude = 30f; 
    public float glideFlapSpeed = 1.5f;
    public float activeFlapSpeed = 8f; 

    private float flapTimer = 0f;
    private float currentFlapSpeed;
    private bool isActiveFlapping = false;
    private float activeFlappingTimer = 0f;

    void Start()
    {
        currentFlapSpeed = glideFlapSpeed;
    }

    void Update()
    {
        if (Input.GetKeyDown(KeyCode.Space) || Input.GetMouseButtonDown(0))
        {
            isActiveFlapping = true;
            activeFlappingTimer = 0.5f; 
        }

        if (activeFlappingTimer > 0f)
        {
            activeFlappingTimer -= Time.deltaTime;
            currentFlapSpeed = activeFlapSpeed;
        }
        else
        {
            isActiveFlapping = false;
            currentFlapSpeed = Mathf.Lerp(currentFlapSpeed, glideFlapSpeed, Time.deltaTime * 3f);
        }

        flapTimer += Time.deltaTime * currentFlapSpeed;
        float angle = Mathf.Sin(flapTimer) * flapAmplitude;

        if (leftWing != null)
            leftWing.localRotation = Quaternion.Euler(angle, 0f, 0f);

        if (rightWing != null)
            rightWing.localRotation = Quaternion.Euler(-angle, 0f, 0f);
    }
}