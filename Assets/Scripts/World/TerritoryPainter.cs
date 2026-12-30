using UnityEngine;

public sealed class TerritoryPainter : MonoBehaviour
{
    [SerializeField] private int resolution = 100;
    [SerializeField] private float arenaSize = 200f;

    private Texture2D territoryTexture;
    private bool[] paintedCells;
    private Transform player;
    private int paintedCount;
    private GUIStyle hudStyle;
    private readonly Color playerColor = new Color(1f, 0.48f, 0.08f, 1f);
    private readonly Color neutralColor = new Color(0.18f, 0.28f, 0.2f, 1f);

    public int PaintedCount => paintedCount;

    public void Initialize(Transform playerTransform, float size)
    {
        player = playerTransform;
        arenaSize = size;
        resolution = Mathf.Clamp(resolution, 32, 256);
        paintedCells = new bool[resolution * resolution];

        territoryTexture = new Texture2D(resolution, resolution, TextureFormat.RGBA32, false);
        territoryTexture.name = "Territory Map";
        territoryTexture.filterMode = FilterMode.Point;
        territoryTexture.wrapMode = TextureWrapMode.Clamp;

        Color[] pixels = new Color[resolution * resolution];
        for (int i = 0; i < pixels.Length; i++) pixels[i] = neutralColor;
        territoryTexture.SetPixels(pixels);
        territoryTexture.Apply(false);

        GameObject overlay = GameObject.CreatePrimitive(PrimitiveType.Plane);
        overlay.name = "Territory Paint Surface";
        overlay.transform.position = new Vector3(0f, 0.015f, 0f);
        overlay.transform.localScale = new Vector3(arenaSize / 10f, 1f, arenaSize / 10f);
        Collider overlayCollider = overlay.GetComponent<Collider>();
        if (overlayCollider) Destroy(overlayCollider);

        Shader shader = Shader.Find("Unlit/Texture");
        if (!shader) shader = Shader.Find("Standard");
        Material material = new Material(shader);
        material.mainTexture = territoryTexture;
        overlay.GetComponent<Renderer>().material = material;
    }

    private void Update()
    {
        if (!player || paintedCells == null) return;

        Vector3 position = player.position;
        int x = Mathf.FloorToInt((position.x / arenaSize + 0.5f) * resolution);
        int z = Mathf.FloorToInt((position.z / arenaSize + 0.5f) * resolution);
        if (x < 0 || x >= resolution || z < 0 || z >= resolution) return;

        int index = z * resolution + x;
        if (paintedCells[index]) return;

        paintedCells[index] = true;
        paintedCount++;
        territoryTexture.SetPixel(x, z, playerColor);
        territoryTexture.Apply(false);
    }

    private void OnGUI()
    {
        if (paintedCells == null) return;

        if (hudStyle == null)
        {
            hudStyle = new GUIStyle(GUI.skin.box);
            hudStyle.fontSize = 20;
            hudStyle.fontStyle = FontStyle.Bold;
            hudStyle.normal.textColor = Color.white;
        }

        GUI.Box(new Rect((Screen.width - 210f) * 0.5f, 18f, 210f, 42f),
            "BOYALI ALAN: " + paintedCount, hudStyle);
    }
}
