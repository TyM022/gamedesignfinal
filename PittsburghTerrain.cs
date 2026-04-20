using UnityEngine;


public class PittsburghTerrain : MonoBehaviour
{
    [Header("Terrain Size")]
    public int resolution = 513;      
    public float terrainWidth = 2000f;    
    public float terrainLength = 2000f;
    public float maxHeight = 200f;     

    [Header("Hill Settings")]
    public float hillScale = 300f;     
    public float hillStrength = 0.6f;
    public float detailScale = 80f;  
    public float detailStrength = 0.15f;
    public int seed = 1758;           

    [Header("River Settings")]
    public float riverDepth = 0.08f;    
    public float alleghenyWidth = 60f;      
    public float monongahelaWidth = 55f;
    public float ohioWidth = 70f;

    [Header("Colors / Textures")]
    public Color hillColor = new Color(0.3f, 0.5f, 0.2f);
    public Color riverBankColor = new Color(0.6f, 0.55f, 0.4f);
    public Color rockColor = new Color(0.45f, 0.42f, 0.38f);    

    private Terrain terrain;
    private TerrainData terrainData;

    void Start()
    {
        GenerateTerrain();
    }

    public void GenerateTerrain()
    {
        terrainData = new TerrainData();
        terrainData.heightmapResolution = resolution;
        terrainData.size = new Vector3(terrainWidth, maxHeight, terrainLength);

        float[,] heights = GenerateHeights();
        terrainData.SetHeights(0, 0, heights);

        ApplyTerrainTextures();

        if (terrain == null)
        {
            GameObject terrainObj = Terrain.CreateTerrainGameObject(terrainData);
            terrainObj.name = "PittsburghHills";
            terrainObj.transform.position = new Vector3(-terrainWidth / 2f, -20f, -terrainLength / 2f);
            terrain = terrainObj.GetComponent<Terrain>();
        }
        else
        {
            terrain.terrainData = terrainData;
        }

        terrain.Flush();
        Debug.Log("Pittsburgh terrain generated! The Point is at (0, 0, 0).");
    }

    float[,] GenerateHeights()
    {
        float[,] heights = new float[resolution, resolution];
        System.Random rng = new System.Random(seed);
        float offsetX = (float)rng.NextDouble() * 1000f;
        float offsetZ = (float)rng.NextDouble() * 1000f;

        for (int z = 0; z < resolution; z++)
        {
            for (int x = 0; x < resolution; x++)
            {
                float nx = (float)x / resolution;
                float nz = (float)z / resolution;

                float wx = (nx - 0.5f) * terrainWidth;
                float wz = (nz - 0.5f) * terrainLength;

                float hill = Mathf.PerlinNoise(
                    (nx + offsetX) * terrainWidth / hillScale,
                    (nz + offsetZ) * terrainLength / hillScale) * hillStrength;

                float detail = Mathf.PerlinNoise(
                    (nx + offsetX) * terrainWidth / detailScale,
                    (nz + offsetZ) * terrainLength / detailScale) * detailStrength;

                float h = hill + detail;


                float alleghenyDist = AlleghenyDistance(wx, wz);
                float monoDist = MonongahelaDistance(wx, wz);
                float ohioDist = OhioDistance(wx, wz);

                h = CarveRiver(h, alleghenyDist, alleghenyWidth);
                h = CarveRiver(h, monoDist, monongahelaWidth);
                h = CarveRiver(h, ohioDist, ohioWidth);

                float pointDist = Mathf.Sqrt(wx * wx + wz * wz);
                if (pointDist < 120f)
                {
                    float blend = pointDist / 120f;
                    h = Mathf.Lerp(0.02f, h, blend);
                }

                if (wz < -80f && wz > -500f)
                {
                    float mtWashBlend = Mathf.Clamp01((-wz - 80f) / 200f);
                    float mtWash = mtWashBlend * 0.55f;
                    h = Mathf.Max(h, mtWash);
                }

                heights[z, x] = Mathf.Clamp01(h);
            }
        }

        return heights;
    }

    float AlleghenyDistance(float wx, float wz)
    {

        float riverZ = 60f + wx * 0.15f;
        return Mathf.Abs(wz - riverZ);
    }

    float MonongahelaDistance(float wx, float wz)
    {
        float riverZ = -55f + wx * 0.1f;
        if (wx < 0) return 9999f;
        return Mathf.Abs(wz - riverZ);
    }

    float OhioDistance(float wx, float wz)
    {
        float riverZ = 5f + wx * 0.05f;
        if (wx > 0) return 9999f;
        return Mathf.Abs(wz - riverZ);
    }

    float CarveRiver(float height, float distFromCenter, float width)
    {
        if (distFromCenter < width)
        {
            float t = distFromCenter / width;
            float carve = Mathf.SmoothStep(0f, riverDepth, t);
            return Mathf.Max(0f, height - (riverDepth - carve));
        }
        return height;
    }

    void ApplyTerrainTextures()
    {
        TerrainLayer grassLayer = new TerrainLayer();
        grassLayer.diffuseTexture = MakeColorTexture(hillColor);
        grassLayer.tileSize = new Vector2(20, 20);

        TerrainLayer rockLayer = new TerrainLayer();
        rockLayer.diffuseTexture = MakeColorTexture(rockColor);
        rockLayer.tileSize = new Vector2(15, 15);

        TerrainLayer bankLayer = new TerrainLayer();
        bankLayer.diffuseTexture = MakeColorTexture(riverBankColor);
        bankLayer.tileSize = new Vector2(10, 10);

        terrainData.terrainLayers = new TerrainLayer[] { grassLayer, rockLayer, bankLayer };
    }

    Texture2D MakeColorTexture(Color color)
    {
        Texture2D tex = new Texture2D(4, 4);
        Color[] pixels = new Color[16];
        for (int i = 0; i < 16; i++) pixels[i] = color;
        tex.SetPixels(pixels);
        tex.Apply();
        return tex;
    }
}