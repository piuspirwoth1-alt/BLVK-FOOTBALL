using UnityEngine;

public class BLVKMatchHUD : MonoBehaviour
{
    private float elapsed;
    private int homeScore;
    private int awayScore;
    private bool broadcast;
    private BLVKCameraFollow cameraFollow;

    private void Start() => cameraFollow = Camera.main != null
        ? Camera.main.GetComponent<BLVKCameraFollow>() : null;

    private string homeName = "HOME";
    private string awayName = "AWAY";

    public void SetTeamNames(string home, string away) { homeName = home; awayName = away; }
    public void AddHomeGoal() => homeScore++;
    public void AddAwayGoal() => awayScore++;

    private void Update() => elapsed += Time.deltaTime;

    private void OnGUI()
    {
        GUI.matrix = Matrix4x4.TRS(Vector3.zero, Quaternion.identity, Vector3.one * Mathf.Clamp(Screen.width / 1000f, 0.8f, 1.2f));
        GUI.color = new Color(0.02f, 0.04f, 0.09f, 0.88f);
        GUI.Box(new Rect(Screen.width / 2f - 155f, 18f, 310f, 62f), GUIContent.none);
        GUI.color = Color.white;
        GUIStyle score = new GUIStyle(GUI.skin.label) { alignment = TextAnchor.MiddleCenter, fontSize = 25, fontStyle = FontStyle.Bold };
        GUI.Label(new Rect(Screen.width / 2f - 145f, 22f, 290f, 34f), homeName + "  " + homeScore + " - " + awayScore + "  " + awayName, score);
        GUIStyle clock = new GUIStyle(GUI.skin.label) { alignment = TextAnchor.MiddleCenter, fontSize = 13 };
        int minutes = Mathf.FloorToInt(elapsed / 60f);
        int seconds = Mathf.FloorToInt(elapsed % 60f);
        GUI.Label(new Rect(Screen.width / 2f - 60f, 53f, 120f, 22f), string.Format("{0:00}:{1:00}", minutes, seconds), clock);

        if (GUI.Button(new Rect(Screen.width - 155f, 18f, 135f, 42f), broadcast ? "PLAYER CAMERA" : "BROADCAST CAM"))
        {
            broadcast = !broadcast;
            if (cameraFollow != null) cameraFollow.SetBroadcastMode(broadcast);
        }
    }
}