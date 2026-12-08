using UnityEngine;

public class BLVKTouchControls : MonoBehaviour
{
    public static Vector2 Move { get; private set; }
    private static bool kickRequested, passRequested, tackleRequested, switchRequested;
    private int joystickFinger = -1;
    private Vector2 joystickStart, joystickValue;
    private const float JoystickRadius = 105f;
    private Rect kickRect, passRect, tackleRect, switchRect;

    public static bool ConsumeKick() { bool v = kickRequested; kickRequested = false; return v; }
    public static bool ConsumePass() { bool v = passRequested; passRequested = false; return v; }
    public static bool ConsumeTackle() { bool v = tackleRequested; tackleRequested = false; return v; }
    public static bool ConsumeSwitch() { bool v = switchRequested; switchRequested = false; return v; }

    private void Update()
    {
        float scale = Mathf.Clamp(Screen.width / 900f, 0.75f, 1.35f);
        kickRect = new Rect(Screen.width / scale - 175f, Screen.height / scale - 155f, 135f, 105f);
        passRect = new Rect(Screen.width / scale - 315f, Screen.height / scale - 135f, 110f, 85f);
        tackleRect = new Rect(Screen.width / scale - 445f, Screen.height / scale - 135f, 110f, 85f);
        switchRect = new Rect(Screen.width / scale - 445f, Screen.height / scale - 235f, 110f, 75f);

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
            float uiScale = Mathf.Clamp(Screen.width / 900f, 0.75f, 1.35f);
            Vector2 point = new Vector2(touch.position.x / uiScale, (Screen.height - touch.position.y) / uiScale);
            if (touch.phase == TouchPhase.Began)
            {
                if (kickRect.Contains(point)) kickRequested = true;
                else if (passRect.Contains(point)) passRequested = true;
                else if (tackleRect.Contains(point)) tackleRequested = true;
                else if (switchRect.Contains(point)) switchRequested = true;
                else if (point.x < Screen.width * 0.55f && joystickFinger == -1)
                {
                    joystickFinger = touch.fingerId;
                    joystickStart = touch.position;
                }
            }

            if (touch.fingerId == joystickFinger)
            {
                joystickValue = Vector2.ClampMagnitude((touch.position - joystickStart) / JoystickRadius, 1f);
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
        float baseX = 35f, baseY = Screen.height / scale - 185f;
        GUI.color = new Color(1f, 1f, 1f, 0.22f);
        GUI.DrawTexture(new Rect(baseX, baseY, 145f, 145f), Texture2D.whiteTexture);
        GUI.color = new Color(0.1f, 0.25f, 0.8f, 0.75f);
        Vector2 knob = new Vector2(baseX + 72f + joystickValue.x * 48f, baseY + 72f - joystickValue.y * 48f);
        GUI.DrawTexture(new Rect(knob.x - 25f, knob.y - 25f, 50f, 50f), Texture2D.whiteTexture);
        GUI.color = new Color(0.08f, 0.25f, 0.85f, 0.9f);
        if (GUI.Button(kickRect, "SHOOT")) kickRequested = true;
        if (GUI.Button(passRect, "PASS")) passRequested = true;
        if (GUI.Button(tackleRect, "TACKLE")) tackleRequested = true;
        if (GUI.Button(switchRect, "SWITCH")) switchRequested = true;
        GUI.color = Color.white;
    }
}