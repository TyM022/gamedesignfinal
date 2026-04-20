using UnityEngine;


public class BirdCamera : MonoBehaviour
{
    [Header("Target")]
    public Transform target;

    [Header("Camera Settings")]
    public float distance = 6f; 
    public float height = 2f;     
    public float smoothSpeed = 8f; 
    public float rotationSmooth = 5f;  

    [Header("Look Ahead")]
    public float lookAheadAmount = 3f; 

    private Vector3 desiredPosition;

    void LateUpdate()
    {
        if (target == null) return;

        Vector3 offset = -target.forward * distance + Vector3.up * height;
        desiredPosition = target.position + offset;

        transform.position = Vector3.Lerp(transform.position, desiredPosition, smoothSpeed * Time.deltaTime);

        Vector3 lookTarget = target.position + target.forward * lookAheadAmount;
        Quaternion desiredRotation = Quaternion.LookRotation(lookTarget - transform.position);
        transform.rotation = Quaternion.Slerp(transform.rotation, desiredRotation, rotationSmooth * Time.deltaTime);
    }
}