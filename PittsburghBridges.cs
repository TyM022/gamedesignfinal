using UnityEngine;

/// <summary>
/// PittsburghBridges - Attach to an empty GameObject called "Bridges".
/// Builds Pittsburgh's iconic yellow bridges over the three rivers.
/// Pittsburgh has ~446 bridges — more than any other city!
/// The bird starts on the Roberto Clemente Bridge.
/// </summary>
public class PittsburghBridges : MonoBehaviour
{
    [Header("Bridge Settings")]
    public Color bridgeColor = new Color(1f, 0.82f, 0f);   // Pittsburgh gold/yellow
    public Color cableColor = new Color(0.9f, 0.75f, 0.1f);
    public float bridgeHeight = 18f;        // Height above river

    [Header("Player Spawn")]
    public Transform player;               // Drag Bird here
    public bool spawnOnBridge = true;

    void Start()
    {
        BuildAllBridges();

        if (spawnOnBridge && player != null)
        {
            // Spawn bird on Roberto Clemente Bridge (north side, over Allegheny)
            player.position = new Vector3(60f, bridgeHeight + 2f, 60f);
            Debug.Log("Bird spawned on Roberto Clemente Bridge!");
        }
    }

    void BuildAllBridges()
    {
        // Pittsburgh's most iconic bridges
        // Roberto Clemente Bridge (over Allegheny, north)
        BuildSuspensionBridge("Roberto Clemente Bridge",
            new Vector3(-20f, bridgeHeight, 60f),
            new Vector3(140f, bridgeHeight, 60f),
            20f, true);

        // Andy Warhol Bridge (over Allegheny, parallel)
        BuildSuspensionBridge("Andy Warhol Bridge",
            new Vector3(-20f, bridgeHeight, 80f),
            new Vector3(140f, bridgeHeight, 80f),
            20f, true);

        // Rachel Carson Bridge (over Allegheny)
        BuildSuspensionBridge("Rachel Carson Bridge",
            new Vector3(-20f, bridgeHeight, 100f),
            new Vector3(140f, bridgeHeight, 100f),
            20f, true);

        // Smithfield Street Bridge (over Monongahela, south) - older style
        BuildTrussBridge("Smithfield Street Bridge",
            new Vector3(80f, bridgeHeight, -55f),
            new Vector3(80f, bridgeHeight, -180f),
            18f);

        // Fort Pitt Bridge (over Monongahela, west)
        BuildSuspensionBridge("Fort Pitt Bridge",
            new Vector3(20f, bridgeHeight, -55f),
            new Vector3(20f, bridgeHeight, -180f),
            22f, false);

        // West End Bridge (over Ohio River, west of The Point)
        BuildSuspensionBridge("West End Bridge",
            new Vector3(-80f, bridgeHeight, 5f),
            new Vector3(-250f, bridgeHeight, 5f),
            25f, true);

        Debug.Log("Pittsburgh bridges built! The city of bridges awaits.");
    }

    void BuildSuspensionBridge(string bridgeName, Vector3 start, Vector3 end, float width, bool hasTowers)
    {
        GameObject bridge = new GameObject(bridgeName);
        bridge.transform.parent = transform;

        Vector3 center = (start + end) / 2f;
        Vector3 direction = end - start;
        float length = direction.magnitude;
        Quaternion rotation = Quaternion.LookRotation(direction);

        // Bridge deck
        GameObject deck = GameObject.CreatePrimitive(PrimitiveType.Cube);
        deck.name = "Deck";
        deck.transform.parent = bridge.transform;
        deck.transform.position = center;
        deck.transform.rotation = rotation;
        deck.transform.localScale = new Vector3(width, 1.5f, length);
        ApplyBridgeMaterial(deck, bridgeColor);

        // Railings
        BuildRailing(bridge.transform, start, end, width / 2f - 0.5f, rotation);
        BuildRailing(bridge.transform, start, end, -(width / 2f - 0.5f), rotation);

        if (hasTowers)
        {
            // Two suspension towers
            float towerHeight = 40f;
            Vector3 fwd = direction.normalized;

            Vector3 tower1Pos = Vector3.Lerp(start, end, 0.25f) + Vector3.up * towerHeight / 2f;
            Vector3 tower2Pos = Vector3.Lerp(start, end, 0.75f) + Vector3.up * towerHeight / 2f;

            BuildTower(bridge.transform, tower1Pos, rotation, width, towerHeight);
            BuildTower(bridge.transform, tower2Pos, rotation, width, towerHeight);

            // Suspension cables (diagonal lines from tower tops to deck)
            BuildCables(bridge.transform, tower1Pos, tower2Pos, start, end, towerHeight, rotation);
        }
    }

    void BuildTrussBridge(string bridgeName, Vector3 start, Vector3 end, float width)
    {
        GameObject bridge = new GameObject(bridgeName);
        bridge.transform.parent = transform;

        Vector3 center = (start + end) / 2f;
        Vector3 direction = end - start;
        float length = direction.magnitude;
        Quaternion rotation = Quaternion.LookRotation(direction);

        // Deck
        GameObject deck = GameObject.CreatePrimitive(PrimitiveType.Cube);
        deck.name = "Deck";
        deck.transform.parent = bridge.transform;
        deck.transform.position = center;
        deck.transform.rotation = rotation;
        deck.transform.localScale = new Vector3(width, 1.5f, length);
        ApplyBridgeMaterial(deck, bridgeColor);

        // Truss sides (simplified as tall thin walls)
        for (int side = -1; side <= 1; side += 2)
        {
            GameObject truss = GameObject.CreatePrimitive(PrimitiveType.Cube);
            truss.name = $"Truss_{side}";
            truss.transform.parent = bridge.transform;
            truss.transform.position = center + rotation * new Vector3(side * (width / 2f), 8f, 0);
            truss.transform.rotation = rotation;
            truss.transform.localScale = new Vector3(1f, 16f, length);
            ApplyBridgeMaterial(truss, bridgeColor * 0.85f);
            Destroy(truss.GetComponent<Collider>());
        }
    }

    void BuildRailing(Transform parent, Vector3 start, Vector3 end, float offset, Quaternion rotation)
    {
        Vector3 center = (start + end) / 2f + rotation * new Vector3(offset, 1.5f, 0);
        float length = (end - start).magnitude;

        GameObject railing = GameObject.CreatePrimitive(PrimitiveType.Cube);
        railing.name = "Railing";
        railing.transform.parent = parent;
        railing.transform.position = center;
        railing.transform.rotation = rotation;
        railing.transform.localScale = new Vector3(0.3f, 1f, length);
        ApplyBridgeMaterial(railing, bridgeColor);
        Destroy(railing.GetComponent<Collider>());
    }

    void BuildTower(Transform parent, Vector3 position, Quaternion rotation, float width, float height)
    {
        // Two vertical columns
        for (int side = -1; side <= 1; side += 2)
        {
            GameObject col = GameObject.CreatePrimitive(PrimitiveType.Cube);
            col.name = "TowerColumn";
            col.transform.parent = parent;
            col.transform.position = position + rotation * new Vector3(side * (width / 2f - 1f), 0, 0);
            col.transform.localScale = new Vector3(2.5f, height, 2.5f);
            ApplyBridgeMaterial(col, bridgeColor);
        }

        // Cross beam at top
        GameObject beam = GameObject.CreatePrimitive(PrimitiveType.Cube);
        beam.name = "TowerBeam";
        beam.transform.parent = parent;
        beam.transform.position = position + Vector3.up * (height / 2f - 2f);
        beam.transform.rotation = rotation;
        beam.transform.localScale = new Vector3(width, 2f, 2.5f);
        ApplyBridgeMaterial(beam, bridgeColor);
        Destroy(beam.GetComponent<Collider>());
    }

    void BuildCables(Transform parent, Vector3 t1, Vector3 t2, Vector3 start, Vector3 end, float towerHeight, Quaternion rot)
    {
        // Main cable connecting tower tops
        Vector3 cableStart = t1 + Vector3.up * (towerHeight / 2f);
        Vector3 cableEnd = t2 + Vector3.up * (towerHeight / 2f);
        BuildCableSegment(parent, cableStart, cableEnd);

        // Hanger cables down from main cable to deck
        int hangers = 6;
        for (int i = 0; i <= hangers; i++)
        {
            float t = (float)i / hangers;
            Vector3 top = Vector3.Lerp(cableStart, cableEnd, t);
            Vector3 bottom = top - Vector3.up * (towerHeight / 2f - 2f);
            BuildCableSegment(parent, top, bottom);
        }
    }

    void BuildCableSegment(Transform parent, Vector3 from, Vector3 to)
    {
        Vector3 center = (from + to) / 2f;
        Vector3 dir = to - from;

        GameObject cable = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
        cable.name = "Cable";
        cable.transform.parent = parent;
        cable.transform.position = center;
        cable.transform.up = dir.normalized;
        cable.transform.localScale = new Vector3(0.3f, dir.magnitude / 2f, 0.3f);
        ApplyBridgeMaterial(cable, cableColor);
        Destroy(cable.GetComponent<Collider>());
    }

    void ApplyBridgeMaterial(GameObject obj, Color color)
    {
        Renderer rend = obj.GetComponent<Renderer>();
        if (rend == null) return;
        Material mat = new Material(Shader.Find("Universal Render Pipeline/Lit"));
        mat.color = color;
        mat.SetFloat("_Smoothness", 0.3f);
        rend.material = mat;
    }
}
