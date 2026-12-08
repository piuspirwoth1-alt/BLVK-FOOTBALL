using UnityEngine;

public class BLVKTouchControls : MonoBehaviour
{
    public static Vector2 Move { get; private set; }
    private static bool kickRequested;\n    private static bool passRequested;\n    private static bool tackleRequested;
    public static bool ConsumePass() { bool value = passRequested; passRequested = false; return value; }\n    public static bool ConsumeTackle() { bool value = tackleRequested; tackleRequested = false; return value; }\n\n    public static bool ConsumeKick()
    {
        bool requested = kickRequested;
        kickRequested = false;
        return requested;
    }

    private int joystickFinger = -1;
    private Vector2 joystickStart;
    private Vector2 joystickValue;
    private const float JoystickRadius = 105f;
    private Rect kickRect;\n    private Rect passRect;\n    private Rect tackleRect;

    private void Update()
    {
        kickRect = new Rect(Screen.width - 170f, Screen.height - 150f, 130f, 110f);\n        passRect = new Rect(Screen.width - 315f, Screen.height - 125f, 105f, 85f);\n        tackleRect = new Rect(Screen.width - 455f, Screen.height - 125f, 105f, 85f);

        if (Input.touchCount == 0)
        {
            joystickFinger = -1;
            joystickValue = Vector2.zero;
            Move = new Vector2(Input.GetAxisRaw("Horizontal"), Input.GetAxisRaw("Vertical"));
            return;
        }

        for (int i = 0; i < Input.touchCount; i++)
        {
            Touch touch = Input.GetTouch(i);
            Vector2 point = new Vector2(touch.position.x, Screen.height - touch.position.y);

            if (touch.phase == TouchPhase.Began && kickRect.Contains(point))
                kickRequested = true;

            if (touch.phase == TouchPhase.Began && point.x < Screen.width * 0.55f && joystickFinger == -1)
            {
                joystickFinger = touch.fingerId;
                joystickStart = touch.position;
            }

            if (touch.fingerId == joystickFinger)
            {
                Vector2 delta = touch.position - joystickStart;
                joystickValue = Vector2.ClampMagnitude(delta / JoystickRadius, 1f);
                if (touch.phase == TouchPhase.Ended || touch.phase == TouchPhase.Canceled)
                {
                    joystickFinger = -1;
                    joystickValue = Vector2.zero;
                }
            }
        }

        Move = joystickFinger == -1
            ? new Vector2(Input.GetAxisRaw("Horizontal"), Input.GetAxisRaw("Vertical"))
            : joystickValue;
    }

    private void OnGUI()
    {
        float scale = Mathf.Clamp(Screen.width / 900f, 0.75f, 1.35f);
        GUI.matrix = Matrix4x4.TRS(Vector3.zero, Quaternion.identity, Vector3.one * scale);

        float baseX = 35f;
        float baseY = Screen.height / scale - 185f;
        GUI.color = new Color(1f, 1f, 1f, 0.22f);
        GUI.DrawTexture(new Rect(baseX, baseY, 145f, 145f), Texture2D.whiteTexture);
        GUI.color = new Color(0.1f, 0.25f, 0.8f, 0.75f);
        Vector2 knob = new Vector2(baseX + 72f + joystickValue.x * 48f, baseY + 72f - joystickValue.y * 48f);
        GUI.DrawTexture(new Rect(knob.x - 25f, knob.y - 25f, 50f, 50f), Texture2D.whiteTexture);

        GUI.color = new Color(0.08f, 0.25f, 0.85f, 0.85f);
        if (GUI.Button(new Rect(Screen.width / scale - 175f, Screen.height / scale - 155f, 135f, 105f), "KICK"))
            kickRequested = true;
        GUI.color = Color.white;
    }
}