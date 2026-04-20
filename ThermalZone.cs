using UnityEngine;


public class ThermalZone : MonoBehaviour
{
    [Header("Thermal Settings")]
    public float liftForce = 5f;
    public float liftRadius = 10f;
    public bool showGizmo = true;

    private void OnTriggerStay(Collider other)
    {
        Rigidbody rb = other.GetComponent<Rigidbody>();
        if (rb != null && other.CompareTag("Player"))
        {
            rb.AddForce(Vector3.up * liftForce, ForceMode.Acceleration);

            Vector3 toCenter = (transform.position - other.transform.position);
            toCenter.y = 0;
            rb.AddForce(toCenter.normalized * 0.5f, ForceMode.Acceleration);
        }
    }

    void OnDrawGizmos()
    {
        if (!showGizmo) return;
        Gizmos.color = new Color(1f, 0.4f, 0f, 0.3f);
        Gizmos.DrawSphere(transform.position, liftRadius);
        Gizmos.color = new Color(1f, 0.4f, 0f, 1f);
        Gizmos.DrawWireSphere(transform.position, liftRadius);
    }
}