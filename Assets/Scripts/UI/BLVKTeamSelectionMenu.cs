using UnityEngine;

public class BLVKTeamSelectionMenu : MonoBehaviour
{
    private readonly string[] clubTeams = { "BLVK City", "River United", "Highland FC", "Coastal Athletic" };
    private readonly string[] nationalTeams = { "Uganda", "Kenya", "Nigeria", "Ghana", "Brazil", "France" };
    private readonly Color[] clubColors =
    {
        new Color(0.08f, 0.18f, 0.82f), new Color(0.82f, 0.12f, 0.08f),
        new Color(0.08f, 0.48f, 0.24f), new Color(0.92f, 0.68f, 0.08f)
    };
    private readonly Color[] nationColors =
    {
        new Color(0.82f, 0.08f, 0.12f), new Color(0.08f, 0.42f, 0.18f),
        new Color(0.06f, 0.32f, 0.68f), new Color(0.92f, 0.72f, 0.08f),
        new Color(0.08f, 0.62f, 0.28f), new Color(0.08f, 0.20f, 0.72f)
    };

    private BLVKMatchBootstrap bootstrap;
    private bool nationalMode;
    private int homeIndex;
    private int awayIndex = 1;
    private GUIStyle titleStyle;
    private GUIStyle teamStyle;
    private GUIStyle photoStyle;
    private Texture2D founderPhoto;

    public void Initialize(BLVKMatchBootstrap owner) => bootstrap = owner;

    private void Awake()
    {
        founderPhoto = Resources.Load<Texture2D>("BLVKFounderPhoto");
    }

    private void OnGUI()
    {
        float scale = Mathf.Clamp(Screen.width / 1000f, 0.68f, 1.15f);
        GUI.matrix = Matrix4x4.TRS(Vector3.zero, Quaternion.identity, Vector3.one * scale);
        float width = 540f;
        float height = 465f;
        float x = (Screen.width / scale - width) * 0.5f;
        float y = (Screen.height / scale - height) * 0.5f;

        GUI.color = new Color(0.015f, 0.035f, 0.075f, 0.97f);
        GUI.Box(new Rect(x, y, width, height), GUIContent.none);
        GUI.color = Color.white;
        if (titleStyle == null)
            titleStyle = new GUIStyle(GUI.skin.label) { alignment = TextAnchor.MiddleCenter, fontSize = 29, fontStyle = FontStyle.Bold };
        if (teamStyle == null)
            teamStyle = new GUIStyle(GUI.skin.label) { alignment = TextAnchor.MiddleCenter, fontSize = 19, fontStyle = FontStyle.Bold };
        if (photoStyle == null)
            photoStyle = new GUIStyle(GUI.skin.label) { alignment = TextAnchor.MiddleCenter, fontSize = 14, fontStyle = FontStyle.Bold, wordWrap = true };

        GUI.Label(new Rect(x + 20, y + 12, width - 40, 42), "BLVK FOOTBALL", titleStyle);
        Rect photoRect = new Rect(x + 185, y + 58, 170, 112);
        GUI.color = new Color(0.08f, 0.12f, 0.19f, 1f);
        GUI.Box(photoRect, GUIContent.none);
        GUI.color = Color.white;
        if (founderPhoto != null)
            GUI.DrawTexture(photoRect, founderPhoto, ScaleMode.ScaleToFit);
        else
            GUI.Label(new Rect(photoRect.x + 8, photoRect.y + 15, photoRect.width - 16, photoRect.height - 30),
                "YOUR PHOTO\nHOLDING A FOOTBALL\n(UPLOAD TO ADD)", photoStyle);
        GUI.Label(new Rect(x + 20, y + 174, width - 40, 24), "SELECT YOUR MATCH", GUI.skin.label);

        if (GUI.Button(new Rect(x + 65, y + 204, 190, 34), nationalMode ? "CLUBS" : "CLUBS  ✓")) nationalMode = false;
        if (GUI.Button(new Rect(x + 285, y + 204, 190, 34), nationalMode ? "NATIONAL TEAMS  ✓" : "NATIONAL TEAMS")) nationalMode = true;

        string[] teams = nationalMode ? nationalTeams : clubTeams;
        Color[] colors = nationalMode ? nationColors : clubColors;
        homeIndex %= teams.Length;
        awayIndex %= teams.Length;
        if (homeIndex == awayIndex) awayIndex = (homeIndex + 1) % teams.Length;

        GUI.Label(new Rect(x + 35, y + 244, 210, 26), "HOME TEAM", teamStyle);
        GUI.Label(new Rect(x + 295, y + 244, 210, 26), "AWAY TEAM", teamStyle);
        GUI.color = colors[homeIndex];
        GUI.Box(new Rect(x + 75, y + 274, 130, 8), GUIContent.none);
        GUI.color = Color.white;
        GUI.Label(new Rect(x + 35, y + 283, 210, 30), teams[homeIndex], teamStyle);
        GUI.color = colors[awayIndex];
        GUI.Box(new Rect(x + 335, y + 274, 130, 8), GUIContent.none);
        GUI.color = Color.white;
        GUI.Label(new Rect(x + 295, y + 283, 210, 30), teams[awayIndex], teamStyle);

        if (GUI.Button(new Rect(x + 45, y + 320, 90, 32), "◀")) homeIndex = (homeIndex - 1 + teams.Length) % teams.Length;
        if (GUI.Button(new Rect(x + 145, y + 320, 90, 32), "▶")) homeIndex = (homeIndex + 1) % teams.Length;
        if (GUI.Button(new Rect(x + 305, y + 320, 90, 32), "◀")) awayIndex = (awayIndex - 1 + teams.Length) % teams.Length;
        if (GUI.Button(new Rect(x + 405, y + 320, 90, 32), "▶")) awayIndex = (awayIndex + 1) % teams.Length;

        if (GUI.Button(new Rect(x + 150, y + 378, 240, 48), "KICK OFF"))
        {
            if (homeIndex == awayIndex) awayIndex = (homeIndex + 1) % teams.Length;
            bootstrap.BeginMatch(teams[homeIndex], teams[awayIndex], colors[homeIndex], colors[awayIndex]);
            enabled = false;
        }
    }
}