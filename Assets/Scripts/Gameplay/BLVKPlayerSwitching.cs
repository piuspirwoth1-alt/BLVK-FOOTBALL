using UnityEngine;

public class BLVKPlayerSwitching : MonoBehaviour
{
    private PlayerController[] homePlayers;
    private int activeIndex;
    private BLVKCameraFollow cameraFollow;

    private void Start()
    {
        GameObject mainPlayer = GameObject.Find("BLVK_Player");
        BLVKTeammateAI[] teammates = FindObjectsByType<BLVKTeammateAI>(FindObjectsSortMode.None);
        int homeCount = 0;
        foreach (BLVKTeammateAI teammate in teammates)
            if (teammate.IsHomeTeam) homeCount++;

        homePlayers = new PlayerController[homeCount + 1];
        if (mainPlayer != null)
            homePlayers[0] = mainPlayer.GetComponent<PlayerController>();

        int index = 1;
        foreach (BLVKTeammateAI teammate in teammates)
        {
            if (!teammate.IsHomeTeam) continue;
            PlayerController player = teammate.GetComponent<PlayerController>();
            if (player == null) player = teammate.gameObject.AddComponent<PlayerController>();
            homePlayers[index++] = player;
            player.enabled = false;
        }

        Camera mainCamera = Camera.main;
        if (mainCamera != null) cameraFollow = mainCamera.GetComponent<BLVKCameraFollow>();
        SetActivePlayer(0);
    }

    private void Update()
    {
        if (BLVKTouchControls.ConsumeSwitch() && homePlayers != null && homePlayers.Length > 1)
            SetActivePlayer((activeIndex + 1) % homePlayers.Length);
    }

    private void SetActivePlayer(int nextIndex)
    {
        if (homePlayers == null || nextIndex < 0 || nextIndex >= homePlayers.Length) return;
        for (int i = 0; i < homePlayers.Length; i++)
        {
            PlayerController player = homePlayers[i];
            if (player == null) continue;
            player.enabled = i == nextIndex;
            BLVKTeammateAI ai = player.GetComponent<BLVKTeammateAI>();
            if (ai != null) ai.enabled = i != nextIndex;
        }

        activeIndex = nextIndex;
        if (cameraFollow != null) cameraFollow.SetTarget(homePlayers[activeIndex].transform);
    }
}