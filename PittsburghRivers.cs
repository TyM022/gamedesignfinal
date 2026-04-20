using UnityEngine;

/// <summary>
/// PittsburghRivers - Attach to an empty GameObject called "Rivers".
/// Creates animated water planes for the three rivers.
/// The Point (confluence) is at world origin (0, 0, 0).
/// </summary>
public class PittsburghRivers : MonoBehaviour
{
    [Header("Water Settings")]
    public float waterY = 0f;               // Height of river surface
    public Color alleghenyColor = new Color(0.2f, 0.4f, 0.6f, 0.85f);
    public Color monongahelaColor = new Color(0.18f, 0.35f, 0.55f, 0.85f);
    public Color ohioColor = new Color(0.15f, 0.38f, 0.58f, 0.85f);

    [Header("Wave Animation")]
    public float waveSpeed = 0.5f;
    public float waveStrength = 0.1f;       // Subtle bobbing

    private Material[] waterMaterials;

    void Start()
    {
        BuildRivers();
    }

    void BuildRivers()
    {
        waterMaterials = new Material[3];

        // Allegheny River - flows west, north of The Point
        // Runs from east to The Point along z = +60
        GameObject allegheny = BuildRiverPlane("Allegheny River",
            new Vector3(200f, waterY, 70f),     // Center position
            new Vector3(400f, 1f, 80f),          // Size (length, thin, width)
            alleghenyColor, 0);

        // Monongahela River - flows west, south of The Point
        // Runs from east to The Point along z = -55
        GameObject mono = BuildRiverPlane("Monongahela River",
            new Vector3(200f, waterY, -65f),
            new Vector3(400f, 1f, 70f),
            monongahelaColor, 1);

        // Ohio River - flows west from The Point
        GameObject ohio = BuildRiverPlane("Ohio River",
            new Vector3(-200f, waterY, 5f),
            new Vector3(400f, 1f, 90f),
            ohioColor, 2);

        // The Point - small confluence area
        BuildRiverPlane("The Point",
            new Vector3(20f, waterY, 0f),
            new Vector3(120f, 1f, 120f),
            new Color(0.18f, 0.38f, 0.58f, 0.85f), -1);
    }

    GameObject BuildRiverPlane(string riverName, Vector3 position, Vector3 size, Color color, int matIndex)
    {
        GameObject river = GameObject.CreatePrimitive(PrimitiveType.Cube);
        river.name = riverName;
        river.transform.parent = transform;
        river.transform.position = position;
        river.transform.localScale = size;

        // Remove collider so bird can fly through water surface
        Destroy(river.GetComponent<Collider>());

        // Water material
        Material mat = new Material(Shader.Find("Universal Render Pipeline/Lit"));
        mat.color = color;
        mat.SetFloat("_Smoothness", 0.9f);
        mat.SetFloat("_Metallic", 0.0f);

        // Make water slightly transparent
        mat.SetFloat("_Surface", 1); // Transparent surface type
        mat.SetFloat("_Blend", 0);
        mat.renderQueue = 3000;

        river.GetComponent<Renderer>().material = mat;

        if (matIndex >= 0 && matIndex < waterMaterials.Length)
            waterMaterials[matIndex] = mat;

        return river;
    }

    void Update()
    {
        // Subtle color animation to simulate light on water
        if (waterMaterials == null) return;

        float wave = Mathf.Sin(Time.time * waveSpeed) * waveStrength;
        foreach (Material mat in waterMaterials)
        {
            if (mat == null) continue;
            Color c = mat.color;
            mat.color = new Color(c.r, c.g + wave * 0.02f, c.b + wave * 0.03f, c.a);
        }
    }
}
