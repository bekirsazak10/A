using UnityEngine;

public sealed class ArenaBootstrap : MonoBehaviour
{
    [SerializeField] private int arenaSize = 200;
    [SerializeField] private float groundThickness = 2f;
    private Transform playerBall;

    private void Start()
    {
        BuildArena();
        BuildPlayer();
        BuildTerritory();
        BuildLighting();
    }

    private void BuildArena()
    {
        GameObject ground = GameObject.CreatePrimitive(PrimitiveType.Cube);
        ground.name = "Arena Ground (200m)";
        ground.transform.position = new Vector3(0f, -groundThickness * 0.5f, 0f);
        ground.transform.localScale = new Vector3(arenaSize, groundThickness, arenaSize);
        ApplyMaterial(ground, new Color(0.24f, 0.42f, 0.28f));

        CreateBoundary("North Boundary", new Vector3(0, 2, arenaSize * 0.5f), new Vector3(arenaSize, 4, 2));
        CreateBoundary("South Boundary", new Vector3(0, 2, -arenaSize * 0.5f), new Vector3(arenaSize, 4, 2));
        CreateBoundary("East Boundary", new Vector3(arenaSize * 0.5f, 2, 0), new Vector3(2, 4, arenaSize));
        CreateBoundary("West Boundary", new Vector3(-arenaSize * 0.5f, 2, 0), new Vector3(2, 4, arenaSize));

        for (int i = 0; i < 18; i++)
        {
            float x = Random.Range(-arenaSize * 0.42f, arenaSize * 0.42f);
            float z = Random.Range(-arenaSize * 0.42f, arenaSize * 0.42f);
            if (new Vector2(x, z).magnitude < 18f) continue;

            GameObject rock = GameObject.CreatePrimitive(PrimitiveType.Sphere);
            rock.name = "Arena Rock";
            float scale = Random.Range(1.2f, 3.5f);
            rock.transform.position = new Vector3(x, scale * 0.45f, z);
            rock.transform.localScale = new Vector3(scale * 1.2f, scale * 0.8f, scale);
            ApplyMaterial(rock, new Color(0.35f, 0.36f, 0.38f));
        }
    }

    private void CreateBoundary(string objectName, Vector3 position, Vector3 scale)
    {
        GameObject wall = GameObject.CreatePrimitive(PrimitiveType.Cube);
        wall.name = objectName;
        wall.transform.position = position;
        wall.transform.localScale = scale;
        ApplyMaterial(wall, new Color(0.12f, 0.16f, 0.2f));
    }

    private void BuildPlayer()
    {
        GameObject ball = GameObject.CreatePrimitive(PrimitiveType.Sphere);
        ball.name = "Player Ball";
        playerBall = ball.transform;
        ball.transform.position = new Vector3(0f, 2f, 0f);
        ball.transform.localScale = Vector3.one;
        ApplyMaterial(ball, new Color(0.95f, 0.55f, 0.12f));

        Rigidbody rb = ball.AddComponent<Rigidbody>();
        rb.mass = 1.4f;
        rb.linearDamping = 1.8f;
        BallController controller = ball.AddComponent<BallController>();

        GameObject cameraObject = new GameObject("Third Person Camera");
        Camera camera = cameraObject.AddComponent<Camera>();
        camera.fieldOfView = 68f;
        camera.nearClipPlane = 0.1f;
        camera.farClipPlane = 450f;
        cameraObject.AddComponent<AudioListener>();
        ThirdPersonCamera rig = cameraObject.AddComponent<ThirdPersonCamera>();
        rig.SetTarget(ball.transform);
        controller.Initialize(cameraObject.transform);

        MobileInput input = gameObject.AddComponent<MobileInput>();
        input.Configure(controller, rig);
    }

    private void BuildTerritory()
    {
        TerritoryPainter painter = gameObject.AddComponent<TerritoryPainter>();
        painter.Initialize(playerBall, arenaSize);
    }

    private void BuildLighting()
    {
        RenderSettings.ambientLight = new Color(0.55f, 0.58f, 0.62f);
        GameObject sunObject = new GameObject("Sun");
        Light sun = sunObject.AddComponent<Light>();
        sun.type = LightType.Directional;
        sun.intensity = 1.15f;
        sunObject.transform.rotation = Quaternion.Euler(48f, -32f, 0f);
    }

    private static void ApplyMaterial(GameObject target, Color color)
    {
        Renderer renderer = target.GetComponent<Renderer>();
        if (!renderer) return;
        Material material = new Material(Shader.Find("Standard"));
        material.color = color;
        renderer.material = material;
    }
}
