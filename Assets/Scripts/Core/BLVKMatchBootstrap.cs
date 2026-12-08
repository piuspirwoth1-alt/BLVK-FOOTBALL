using UnityEngine;

public class BLVKMatchBootstrap : MonoBehaviour
{
    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
    private static void EnsurePrototype()
    {
        if (FindFirstObjectByType<BLVKMatchBootstrap>() != null) return;
        var root = new GameObject("BLVK Match Prototype");
        root.AddComponent<BLVKMatchBootstrap>();
    }

    private void Start()
    {
        if (GameObject.Find("BLVK_Pitch") != null) return;
        CreatePitch();\n        CreatePitchMarkings();
        CreatePlayer();
        CreateBall();
        CreateGoal(21f, true);
        CreateGoal(-21f, false);
        CreateOpponent();
        CreateLighting();
        gameObject.AddComponent<BLVKTouchControls>();
        gameObject.AddComponent<BLVKMatchHUD>();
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
        CreateMarking("BLVK_Center_Circle_Top", new Vector3(0f, 0.014f, 5.8f), new Vector3(14f, 0.02f, 0.1f), lineColor);
        CreateMarking("BLVK_Center_Circle_Bottom", new Vector3(0f, 0.014f, -5.8f), new Vector3(14f, 0.02f, 0.1f), lineColor);
        CreateMarking("BLVK_Penalty_Box_Top", new Vector3(0f, 0.014f, 17.5f), new Vector3(16f, 0.02f, 0.12f), lineColor);
        CreateMarking("BLVK_Penalty_Box_Bottom", new Vector3(0f, 0.014f, -17.5f), new Vector3(16f, 0.02f, 0.12f), lineColor);
        CreateMarking("BLVK_Box_Left_Top", new Vector3(-8f, 0.014f, 20.6f), new Vector3(0.12f, 0.02f, 6.4f), lineColor);
        CreateMarking("BLVK_Box_Right_Top", new Vector3(8f, 0.014f, 20.6f), new Vector3(0.12f, 0.02f, 6.4f), lineColor);
        CreateMarking("BLVK_Box_Left_Bottom", new Vector3(-8f, 0.014f, -20.6f), new Vector3(0.12f, 0.02f, 6.4f), lineColor);
        CreateMarking("BLVK_Box_Right_Bottom", new Vector3(8f, 0.014f, -20.6f), new Vector3(0.12f, 0.02f, 6.4f), lineColor);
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

    private static void CreateGoalkeeper(float zPosition, Color color)
    {
        GameObject keeper = GameObject.CreatePrimitive(PrimitiveType.Capsule);
        keeper.name = zPosition > 0f ? "BLVK_Home_Goalkeeper" : "BLVK_Away_Goalkeeper";
        keeper.GetComponent<Renderer>().material.color = color;
        Object.Destroy(keeper.GetComponent<CapsuleCollider>());
        keeper.AddComponent<BLVKGoalkeeperAI>().Initialize(zPosition);
    }
\n    private static void CreatePlayer()
    {
        GameObject player = GameObject.CreatePrimitive(PrimitiveType.Capsule);
        player.name = "BLVK_Player";
        player.transform.position = new Vector3(0f, 1f, -8f);
        player.GetComponent<Renderer>().material.color = new Color(0.08f, 0.12f, 0.85f);
        Object.Destroy(player.GetComponent<CapsuleCollider>());
        var controller = player.AddComponent<CharacterController>();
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
        var follow = camera.GetComponent<BLVKCameraFollow>();
        if (follow == null) follow = camera.gameObject.AddComponent<BLVKCameraFollow>();
        follow.SetTarget(player.transform);
    }

    private static void CreateOpponent()
    {
        GameObject opponent = GameObject.CreatePrimitive(PrimitiveType.Capsule);
        opponent.name = "BLVK_Opponent";
        opponent.transform.position = new Vector3(5f, 1f, 10f);
        opponent.GetComponent<Renderer>().material.color = new Color(0.85f, 0.12f, 0.08f);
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