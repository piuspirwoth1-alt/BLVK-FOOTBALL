using UnityEngine;

public class BLVKMatchBootstrap : MonoBehaviour
{
    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
    private static void EnsurePrototype()
    {
        if (FindFirstObjectByType<BLVKMatchBootstrap>() != null) return;
        GameObject root = new GameObject("BLVK Match Prototype");
        root.AddComponent<BLVKMatchBootstrap>();
    }

    private void Start()
    {
        if (GameObject.Find("BLVK_Pitch") != null) return;
        gameObject.AddComponent<BLVKAdaptiveQuality>();
        CreateLighting();
        gameObject.AddComponent<BLVKTeamSelectionMenu>().Initialize(this);
    }

    public void BeginMatch(string homeName, string awayName, Color homeColor, Color awayColor)
    {
        CreatePitch();
        CreatePitchMarkings();
        CreatePlayer(homeColor);
        CreateBall();
        CreateGoal(21f, true);
        CreateGoal(-21f, false);
        CreateGoalkeeper(-21f, homeColor);
        CreateGoalkeeper(21f, awayColor);
        CreateOpponent(awayColor);
        CreateHomeSupportPlayers(homeColor);
        CreateAwaySupportPlayers(awayColor);
        gameObject.AddComponent<BLVKTouchControls>();
        gameObject.AddComponent<BLVKPlayerSwitching>();
        BLVKMatchHUD hud = gameObject.AddComponent<BLVKMatchHUD>();
        hud.SetTeamNames(homeName, awayName);
    }

    private static void CreatePitch()
    {
        GameObject pitch = GameObject.CreatePrimitive(PrimitiveType.Cube);
        pitch.name = "BLVK_Pitch";
        pitch.transform.position = new Vector3(0f, -0.25f, 0f);
        pitch.transform.localScale = new Vector3(30f, 0.5f, 48f);
        pitch.GetComponent<Renderer>().material.color = new Color(0.12f, 0.42f, 0.18f);
    }

    private static void CreatePitchMarkings()
    {
        Color lineColor = new Color(0.92f, 0.96f, 0.91f);
        CreateMarking("BLVK_Center_Line", new Vector3(0f, 0.012f, 0f), new Vector3(30f, 0.025f, 0.12f), lineColor);
        CreateMarking("BLVK_Touchline_Left", new Vector3(-14.8f, 0.012f, 0f), new Vector3(0.12f, 0.025f, 48f), lineColor);
        CreateMarking("BLVK_Touchline_Right", new Vector3(14.8f, 0.012f, 0f), new Vector3(0.12f, 0.025f, 48f), lineColor);
        CreateMarking("BLVK_Goal_Line_Top", new Vector3(0f, 0.012f, 23.8f), new Vector3(30f, 0.025f, 0.12f), lineColor);
        CreateMarking("BLVK_Goal_Line_Bottom", new Vector3(0f, 0.012f, -23.8f), new Vector3(30f, 0.025f, 0.12f), lineColor);
        CreateCenterCircle(lineColor);
        CreateMarking("BLVK_Penalty_Box_Top", new Vector3(0f, 0.014f, 17.5f), new Vector3(16f, 0.02f, 0.12f), lineColor);
        CreateMarking("BLVK_Penalty_Box_Bottom", new Vector3(0f, 0.014f, -17.5f), new Vector3(16f, 0.02f, 0.12f), lineColor);
        CreateMarking("BLVK_Box_Left_Top", new Vector3(-8f, 0.014f, 20.6f), new Vector3(0.12f, 0.02f, 6.4f), lineColor);
        CreateMarking("BLVK_Box_Right_Top", new Vector3(8f, 0.014f, 20.6f), new Vector3(0.12f, 0.02f, 6.4f), lineColor);
        CreateMarking("BLVK_Box_Left_Bottom", new Vector3(-8f, 0.014f, -20.6f), new Vector3(0.12f, 0.02f, 6.4f), lineColor);
        CreateMarking("BLVK_Box_Right_Bottom", new Vector3(8f, 0.014f, -20.6f), new Vector3(0.12f, 0.02f, 6.4f), lineColor);
    }

    private static void CreateCenterCircle(Color color)
    {
        const int segments = 40;
        const float radius = 5.8f;
        for (int i = 0; i < segments; i++)
        {
            float a = i * Mathf.PI * 2f / segments;
            float b = (i + 1) * Mathf.PI * 2f / segments;
            Vector3 midpoint = new Vector3((Mathf.Cos(a) + Mathf.Cos(b)) * radius * 0.5f, 0.014f,
                (Mathf.Sin(a) + Mathf.Sin(b)) * radius * 0.5f);
            Vector3 difference = new Vector3((Mathf.Cos(b) - Mathf.Cos(a)) * radius, 0f,
                (Mathf.Sin(b) - Mathf.Sin(a)) * radius);
            GameObject segment = GameObject.CreatePrimitive(PrimitiveType.Cube);
            segment.name = "BLVK_Center_Circle_Segment";
            segment.transform.position = midpoint;
            segment.transform.rotation = Quaternion.LookRotation(difference.normalized, Vector3.up);
            segment.transform.localScale = new Vector3(0.09f, 0.02f, difference.magnitude + 0.04f);
            segment.GetComponent<Renderer>().material.color = color;
            Object.Destroy(segment.GetComponent<Collider>());
        }
    }

    private static void CreateMarking(string objectName, Vector3 position, Vector3 scale, Color color)
    {
        GameObject marking = GameObject.CreatePrimitive(PrimitiveType.Cube);
        marking.name = objectName;
        marking.transform.position = position;
        marking.transform.localScale = scale;
        marking.GetComponent<Renderer>().material.color = color;
        Object.Destroy(marking.GetComponent<Collider>());
    }

    private static void CreatePlayer(Color homeColor)
    {
        GameObject player = GameObject.CreatePrimitive(PrimitiveType.Capsule);
        player.name = "BLVK_Player";
        player.transform.position = new Vector3(0f, 1f, -8f);
        player.GetComponent<Renderer>().material.color = homeColor;
        Object.Destroy(player.GetComponent<CapsuleCollider>());
        CharacterController controller = player.AddComponent<CharacterController>();
        controller.height = 2f;
        controller.radius = 0.45f;
        player.AddComponent<PlayerController>();

        Camera camera = Camera.main;
        if (camera == null)
        {
            GameObject cameraObject = new GameObject("Main Camera");
            cameraObject.tag = "MainCamera";
            camera = cameraObject.AddComponent<Camera>();
        }
        camera.transform.position = new Vector3(0f, 9f, -17f);
        camera.transform.rotation = Quaternion.Euler(18f, 0f, 0f);
        BLVKCameraFollow follow = camera.GetComponent<BLVKCameraFollow>();
        if (follow == null) follow = camera.gameObject.AddComponent<BLVKCameraFollow>();
        follow.SetTarget(player.transform);
    }

    private static void CreateHomeSupportPlayers(Color homeColor)
    {
        // Nine AI-controlled outfield players plus the user-controlled player make ten outfielders.
        Vector3[] positions =
        {
            new Vector3(-9f, 1f, -15f), new Vector3(-3f, 1f, -16f),
            new Vector3(3f, 1f, -16f), new Vector3(9f, 1f, -15f),
            new Vector3(-8f, 1f, -4f), new Vector3(0f, 1f, -2f),
            new Vector3(8f, 1f, -4f),
            new Vector3(-6f, 1f, 8f), new Vector3(6f, 1f, 8f)
        };

        for (int i = 0; i < positions.Length; i++)
        {
            GameObject teammate = GameObject.CreatePrimitive(PrimitiveType.Capsule);
            teammate.name = "BLVK_Home_Teammate_" + (i + 1);
            Object.Destroy(teammate.GetComponent<CapsuleCollider>());
            CharacterController controller = teammate.AddComponent<CharacterController>();
            controller.height = 2f;
            controller.radius = 0.45f;
            teammate.AddComponent<BLVKTeammateAI>().Initialize(positions[i], homeColor);
        }
    }

    private static void CreateAwaySupportPlayers(Color awayColor)
    {
        // Nine supporting outfielders plus the pressing striker make ten away outfielders.
        Vector3[] positions =
        {
            new Vector3(-9f, 1f, 15f), new Vector3(-3f, 1f, 16f),
            new Vector3(3f, 1f, 16f), new Vector3(9f, 1f, 15f),
            new Vector3(-8f, 1f, 4f), new Vector3(0f, 1f, 5f),
            new Vector3(8f, 1f, 4f),
            new Vector3(-6f, 1f, -8f), new Vector3(6f, 1f, -8f)
        };

        for (int i = 0; i < positions.Length; i++)
        {
            GameObject teammate = GameObject.CreatePrimitive(PrimitiveType.Capsule);
            teammate.name = "BLVK_Away_Teammate_" + (i + 1);
            Object.Destroy(teammate.GetComponent<CapsuleCollider>());
            CharacterController controller = teammate.AddComponent<CharacterController>();
            controller.height = 2f;
            controller.radius = 0.45f;
            teammate.AddComponent<BLVKTeammateAI>().Initialize(positions[i], awayColor, false);
        }
    }

    private static void CreateOpponent(Color awayColor)
    {
        GameObject opponent = GameObject.CreatePrimitive(PrimitiveType.Capsule);
        opponent.name = "BLVK_Opponent";
        opponent.transform.position = new Vector3(0f, 1f, -10f);
        opponent.GetComponent<Renderer>().material.color = awayColor;
        Object.Destroy(opponent.GetComponent<CapsuleCollider>());
        CharacterController controller = opponent.AddComponent<CharacterController>();
        controller.height = 2f;
        controller.radius = 0.45f;
        opponent.AddComponent<BLVKOpponentAI>();
    }

    private static void CreateBall()
    {
        GameObject ball = GameObject.CreatePrimitive(PrimitiveType.Sphere);
        ball.name = "BLVK_Ball";
        ball.transform.position = new Vector3(0f, 0.55f, -3f);
        ball.transform.localScale = Vector3.one * 0.45f;
        ball.GetComponent<Renderer>().material.color = Color.white;
        ball.AddComponent<Rigidbody>();
        ball.AddComponent<BallController>();
    }

    private static void CreateGoalkeeper(float zPosition, Color teamColor)
    {
        GameObject keeper = GameObject.CreatePrimitive(PrimitiveType.Capsule);
        keeper.name = zPosition < 0f ? "BLVK_Home_Goalkeeper" : "BLVK_Away_Goalkeeper";
        keeper.GetComponent<Renderer>().material.color = teamColor;
        Object.Destroy(keeper.GetComponent<CapsuleCollider>());
        keeper.AddComponent<BLVKGoalkeeperAI>().Initialize(zPosition);
    }

    private static void CreateGoal(float zPosition, bool homeAttackingGoal)
    {
        GameObject goal = new GameObject(homeAttackingGoal ? "BLVK_Home_Goal" : "BLVK_Away_Goal");
        goal.transform.position = new Vector3(0f, 0f, zPosition);
        CreatePost(goal.transform, new Vector3(-3.6f, 1.2f, 0f));
        CreatePost(goal.transform, new Vector3(3.6f, 1.2f, 0f));
        CreatePost(goal.transform, new Vector3(0f, 2.4f, 0f), new Vector3(7.2f, 0.12f, 0.12f));
        BoxCollider trigger = goal.AddComponent<BoxCollider>();
        trigger.isTrigger = true;
        trigger.center = new Vector3(0f, 1.2f, 0f);
        trigger.size = new Vector3(7f, 2.5f, 1.8f);
        BLVKGoalDetector detector = goal.AddComponent<BLVKGoalDetector>();
        detector.IsHomeAttackingGoal = homeAttackingGoal;
    }

    private static void CreatePost(Transform parent, Vector3 localPosition, Vector3? scale = null)
    {
        GameObject post = GameObject.CreatePrimitive(PrimitiveType.Cube);
        post.transform.SetParent(parent);
        post.transform.localPosition = localPosition;
        post.transform.localScale = scale ?? new Vector3(0.12f, 2.4f, 0.12f);
        post.GetComponent<Renderer>().material.color = Color.white;
    }

    private static void CreateLighting()
    {
        if (FindFirstObjectByType<Light>() != null) return;
        GameObject lightObject = new GameObject("BLVK_Sun");
        Light light = lightObject.AddComponent<Light>();
        light.type = LightType.Directional;
        light.intensity = 1.2f;
        lightObject.transform.rotation = Quaternion.Euler(50f, -30f, 0f);
    }
}