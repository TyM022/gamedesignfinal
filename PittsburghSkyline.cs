using UnityEngine;

/// <summary>
/// PittsburghSkyline - Attach to an empty GameObject called "Skyline".
/// Builds a stylized but recognizable Pittsburgh downtown skyline.
/// Buildings are placed in the Golden Triangle (The Point area).
/// </summary>
public class PittsburghSkyline : MonoBehaviour
{
    [Header("Skyline Settings")]
    public Material buildingMaterial;       // Leave null for auto-generated materials
    public bool addWindows = true;

    // Pittsburgh's most iconic buildings with approximate relative heights/sizes
    private struct Building
    {
        public string name;
        public Vector3 position;    // Relative to The Point
        public Vector3 size;        // Width, Height, Depth
        public Color color;
        public bool hasSpire;
        public float spireHeight;

        public Building(string n, Vector3 pos, Vector3 sz, Color col, bool spire = false, float spireH = 0f)
        {
            name = n; position = pos; size = sz; color = col;
            hasSpire = spire; spireHeight = spireH;
        }
    }

    void Start()
    {
        BuildSkyline();
    }

    void BuildSkyline()
    {
        Building[] buildings = new Building[]
        {
            // US Steel Tower (tallest - 841ft, black/dark)
            new Building("US Steel Tower",
                new Vector3(180, 0, 20), new Vector3(22, 120, 22),
                new Color(0.15f, 0.15f, 0.18f)),

            // One PPG Place (Gothic glass tower with spires)
            new Building("PPG Place",
                new Vector3(150, 0, -10), new Vector3(18, 100, 18),
                new Color(0.4f, 0.6f, 0.7f), true, 15f),

            // Fifth Avenue Place (pointy top, lighter color)
            new Building("Fifth Avenue Place",
                new Vector3(200, 0, -20), new Vector3(16, 90, 16),
                new Color(0.75f, 0.72f, 0.65f), true, 20f),

            // One Oxford Centre (octagonal, dark glass)
            new Building("One Oxford Centre",
                new Vector3(220, 0, 10), new Vector3(20, 85, 20),
                new Color(0.2f, 0.25f, 0.3f)),

            // Gulf Tower (Art Deco, stepped pyramid top)
            new Building("Gulf Tower",
                new Vector3(160, 0, 30), new Vector3(15, 78, 15),
                new Color(0.8f, 0.75f, 0.6f)),

            // 11 Stanwix (BNY Mellon Center)
            new Building("BNY Mellon Center",
                new Vector3(170, 0, -30), new Vector3(18, 88, 18),
                new Color(0.55f, 0.5f, 0.45f)),

            // Highmark Building
            new Building("Highmark Building",
                new Vector3(240, 0, -10), new Vector3(14, 65, 14),
                new Color(0.3f, 0.35f, 0.4f)),

            // Various mid-size downtown buildings
            new Building("Building A", new Vector3(130, 0, 10), new Vector3(12, 50, 12), new Color(0.6f, 0.55f, 0.5f)),
            new Building("Building B", new Vector3(250, 0, 25), new Vector3(14, 55, 14), new Color(0.5f, 0.48f, 0.45f)),
            new Building("Building C", new Vector3(135, 0, -25), new Vector3(10, 45, 10), new Color(0.65f, 0.6f, 0.55f)),
            new Building("Building D", new Vector3(260, 0, -30), new Vector3(12, 48, 12), new Color(0.4f, 0.42f, 0.45f)),
            new Building("Building E", new Vector3(280, 0, 5), new Vector3(16, 42, 16), new Color(0.7f, 0.65f, 0.58f)),
            new Building("Building F", new Vector3(190, 0, 40), new Vector3(11, 38, 11), new Color(0.55f, 0.52f, 0.48f)),
            new Building("Building G", new Vector3(145, 0, 45), new Vector3(10, 35, 10), new Color(0.45f, 0.48f, 0.5f)),

            // PNC Park area (north, near Allegheny)
            new Building("PNC Park Structure", new Vector3(80, 0, 80), new Vector3(60, 12, 40), new Color(0.3f, 0.35f, 0.55f)),

            // Heinz Field / Acrisure Stadium area (west, near Ohio river)
            new Building("Acrisure Stadium", new Vector3(-60, 0, 80), new Vector3(70, 15, 50), new Color(0.25f, 0.3f, 0.25f)),
        };

        foreach (Building b in buildings)
        {
            CreateBuilding(b);
        }

        Debug.Log($"Pittsburgh skyline built with {buildings.Length} buildings!");
    }

    void CreateBuilding(Building b)
    {
        GameObject building = new GameObject(b.name);
        building.transform.parent = transform;
        building.transform.position = b.position;

        // Main tower
        GameObject tower = GameObject.CreatePrimitive(PrimitiveType.Cube);
        tower.name = "Tower";
        tower.transform.parent = building.transform;
        tower.transform.localPosition = new Vector3(0, b.size.y / 2f, 0);
        tower.transform.localScale = b.size;

        // Apply material
        Renderer rend = tower.GetComponent<Renderer>();
        Material mat = new Material(Shader.Find("Universal Render Pipeline/Lit"));
        mat.color = b.color;

        // Make glass buildings slightly metallic/transparent looking
        if (b.color.b > b.color.r) // Bluish = glass
        {
            mat.SetFloat("_Smoothness", 0.8f);
            mat.SetFloat("_Metallic", 0.3f);
        }

        rend.material = mat;

        // Add spire for buildings that have one
        if (b.hasSpire)
        {
            GameObject spire = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
            spire.name = "Spire";
            spire.transform.parent = building.transform;
            spire.transform.localPosition = new Vector3(0, b.size.y + b.spireHeight / 2f, 0);
            spire.transform.localScale = new Vector3(1.5f, b.spireHeight / 2f, 1.5f);

            Renderer spireRend = spire.GetComponent<Renderer>();
            Material spireMat = new Material(Shader.Find("Universal Render Pipeline/Lit"));
            spireMat.color = b.color * 0.8f;
            spireRend.material = spireMat;
        }

        // Add simple window grid texture effect using smaller cubes on facade
        if (addWindows && b.size.y > 60f)
        {
            AddWindowLines(building, b);
        }
    }

    void AddWindowLines(GameObject building, Building b)
    {
        // Add horizontal bands to simulate floors
        int floors = Mathf.FloorToInt(b.size.y / 8f);
        for (int i = 0; i < floors; i += 3)
        {
            GameObject band = GameObject.CreatePrimitive(PrimitiveType.Cube);
            band.name = $"Floor_{i}";
            band.transform.parent = building.transform;
            band.transform.localPosition = new Vector3(0, 4f + i * 8f, 0);
            band.transform.localScale = new Vector3(b.size.x + 0.2f, 0.3f, b.size.z + 0.2f);

            Renderer r = band.GetComponent<Renderer>();
            Material m = new Material(Shader.Find("Universal Render Pipeline/Lit"));
            m.color = new Color(0.8f, 0.75f, 0.5f, 1f); // Warm window glow color
            r.material = m;
            Destroy(band.GetComponent<Collider>());
        }
    }
}
