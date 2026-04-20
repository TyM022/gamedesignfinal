using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class BirdHUD : MonoBehaviour
{
    [Header("UI References")]
    public TMP_Text speedText;
    public TMP_Text altitudeText;
    public Image staminaBar;

    [Header("Bird Reference")]
    public Rigidbody bird;

    [Header("Stamina Settings")]
    public float maxStamina = 100f;
    public float staminaDrainPerFlap = 10f;
    public float staminaRegenRate = 5f;    

    private float stamina;
    private BirdController birdController;

    void Start()
    {
        stamina = maxStamina;
        if (bird != null)
            birdController = bird.GetComponent<BirdController>();
    }

    void Update()
    {
        UpdateHUD();
        HandleStamina();
    }

    void UpdateHUD()
    {
        if (bird == null) return;

        float speed = bird.linearVelocity.magnitude * 3.6f;
        if (speedText != null)
            speedText.text = $"Speed: {speed:F0} km/h";

        float altitude = bird.transform.position.y;
        if (altitudeText != null)
            altitudeText.text = $"Altitude: {altitude:F0} m";

        if (staminaBar != null)
            staminaBar.fillAmount = stamina / maxStamina;
    }

    void HandleStamina()
    {
        if (Input.GetKeyDown(KeyCode.Space) || Input.GetMouseButtonDown(0))
        {
            stamina -= staminaDrainPerFlap;
            stamina = Mathf.Clamp(stamina, 0f, maxStamina);

            if (birdController != null && stamina <= 0f)
                birdController.flapForce = 0f;
        }

        if (!Input.GetKey(KeyCode.Space))
        {
            stamina += staminaRegenRate * Time.deltaTime;
            stamina = Mathf.Clamp(stamina, 0f, maxStamina);

            if (birdController != null && stamina > 10f)
                birdController.flapForce = 8f;
        }
    }
}