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

    public void Initialize(BLVKMatchBootstrap owner) => bootstrap = owner;

    private void OnGUI()
    {
        float scale = Mathf.Clamp(Screen.width / 1000f, 0.75f, 1.25f);
        GUI.matrix = Matrix4x4.TRS(Vector3.zero, Quaternion.identity, Vector3.one * scale);
        float width = 520f;
        float height = 360f;
        float x = (Screen.width / scale - width) * 0.5f;
        float y = (Screen.height / scale - height) * 0.5f;

        GUI.color = new Color(0.015f, 0.035f, 0.075f, 0.96f);
        GUI.Box(new Rect(x, y, width, height), GUIContent.none);
        GUI.color = Color.white;
        if (titleStyle == null)
            titleStyle = new GUIStyle(GUI.skin.label) { alignment = TextAnchor.MiddleCenter, fontSize = 28, fontStyle = FontStyle.Bold };
        if (teamStyle == null)
            teamStyle = new GUIStyle(GUI.skin.label) { alignment = TextAnchor.MiddleCenter, fontSize = 20, fontStyle = FontStyle.Bold };

        GUI.Label(new Rect(x + 20, y + 18, width - 40, 42), "BLVK FOOTBALL", titleStyle);
        GUI.Label(new Rect(x + 20, y + 62, width - 40, 28), "SELECT YOUR MATCH", GUI.skin.label);

        if (GUI.Button(new Rect(x + 70, y + 100, 180, 38), nationalMode ? "CLUBS" : "CLUBS  ✓")) nationalMode = false;
        if (GUI.Button(new Rect(x + 270, y + 100, 180, 38), nationalMode ? "NATIONAL TEAMS  ✓" : "NATIONAL TEAMS")) nationalMode = true;

        string[] teams = nationalMode ? nationalTeams : clubTeams;
        Color[] colors = nationalMode ? nationColors : clubColors;
        homeIndex %= teams.Length;
        awayIndex %= teams.Length;
        if (homeIndex == awayIndex) awayIndex = (homeIndex + 1) % teams.Length;

        GUI.Label(new Rect(x + 35, y + 150, 210, 30), "HOME TEAM", teamStyle);
        GUI.Label(new Rect(x + 275, y + 150, 210, 30), "AWAY TEAM", teamStyle);
        GUI.color = colors[homeIndex];
        GUI.Box(new Rect(x + 75, y + 188, 130, 10), GUIContent.none);
        GUI.color = Color.white;
        GUI.Label(new Rect(x + 35, y + 202, 210, 35), teams[homeIndex], teamStyle);
        GUI.color = colors[awayIndex];
        GUI.Box(new Rect(x + 315, y + 188, 130, 10), GUIContent.none);
        GUI.color = Color.white;
        GUI.Label(new Rect(x + 275, y + 202, 210, 35), teams[awayIndex], teamStyle);

        if (GUI.Button(new Rect(x + 45, y + 250, 90, 36), "◀")) homeIndex = (homeIndex - 1 + teams.Length) % teams.Length;
        if (GUI.Button(new Rect(x + 145, y + 250, 90, 36), "▶")) homeIndex = (homeIndex + 1) % teams.Length;
        if (GUI.Button(new Rect(x + 285, y + 250, 90, 36), "◀")) awayIndex = (awayIndex - 1 + teams.Length) % teams.Length;
        if (GUI.Button(new Rect(x + 385, y + 250, 90, 36), "▶")) awayIndex = (awayIndex + 1) % teams.Length;

        if (GUI.Button(new Rect(x + 145, y + 305, 230, 42), "KICK OFF"))
        {
            if (homeIndex == awayIndex) awayIndex = (homeIndex + 1) % teams.Length;
            bootstrap.BeginMatch(teams[homeIndex], teams[awayIndex], colors[homeIndex], colors[awayIndex]);
            enabled = false;
        }
    }
}