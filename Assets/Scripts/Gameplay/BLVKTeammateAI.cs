using UnityEngine;

[RequireComponent(typeof(CharacterController))]
public class BLVKTeammateAI : MonoBehaviour
{
    [Header("Movement")]
    [SerializeField] private float moveSpeed = 4.2f;
    [SerializeField] private float pressSpeed = 4.8f;
    [SerializeField] private float pressRadius = 13f;
    [SerializeField] private float pressStopDistance = 2.4f;
    [SerializeField] private float formationResponsiveness = 5f;

    private CharacterController controller;
    private Vector3 homePosition;
    private BallController ball;
    private static BLVKTeammateAI[] homeRoster;\n    private static BLVKTeammateAI[] awayRoster;
    private bool rosterIsHome;
    public bool IsHomeTeam { get; private set; } = true;

    public void Initialize(Vector3 formationPosition, Color teamColor, bool homeTeam = true)
    {
        homePosition = formationPosition;
        IsHomeTeam = homeTeam;
        rosterIsHome = homeTeam;
        transform.position = formationPosition;
        Renderer playerRenderer = GetComponent<Renderer>();
        if (playerRenderer != null) playerRenderer.material.color = teamColor;
    }

    private void Awake()
    {
        controller = GetComponent<CharacterController>();
    }

    private void Start()
    {
        ball = FindFirstObjectByType<BallController>();
        RefreshRoster();
    }

    private void OnDestroy()
    {
        homeRoster = null;\n        awayRoster = null;
    }

    private void RefreshRoster()
    {
        BLVKTeammateAI[] all = FindObjectsByType<BLVKTeammateAI>(FindObjectsSortMode.None);
        int count = 0;
        for (int i = 0; i < all.Length; i++)
            if (all[i] != null && all[i].IsHomeTeam == rosterIsHome) count++;

        roster = new BLVKTeammateAI[count];
        int index = 0;
        for (int i = 0; i < all.Length; i++)
            if (all[i] != null && all[i].IsHomeTeam == rosterIsHome)
                roster[index++] = all[i];
    }

    private BLVKTeammateAI FindNearestTeammateToBall(Vector3 ballPosition)
    {
        if (roster == null || roster.Length == 0) RefreshRoster();
        BLVKTeammateAI nearest = null;
        float nearestDistance = float.MaxValue;

        if (roster == null) return null;
        for (int i = 0; i < roster.Length; i++)
        {
            BLVKTeammateAI teammate = roster[i];
            if (teammate == null) continue;
            float distance = (teammate.transform.position - ballPosition).sqrMagnitude;
            if (distance < nearestDistance)
            {
                nearestDistance = distance;
                nearest = teammate;
            }
        }
        return nearest;
    }

    private void Update()
    {
        if (ball == null) ball = FindFirstObjectByType<BallController>();
        if (ball == null) return;

        Vector3 ballPosition = ball.transform.position;
        BLVKTeammateAI pressingPlayer = FindNearestTeammateToBall(ballPosition);
        bool shouldPress = pressingPlayer == this &&
            Vector3.Distance(transform.position, ballPosition) < pressRadius;

        Vector3 target = CalculateFormationTarget(ballPosition);

        if (shouldPress)
        {
            // Approach from the goal side, leaving room to challenge rather than running through the ball.
            Vector3 attackDirection = IsHomeTeam ? Vector3.forward : Vector3.back;
            Vector3 challengePoint = ballPosition - attackDirection * pressStopDistance;
            target = Vector3.Lerp(target, challengePoint, 0.82f);
        }

        MoveTowardsTarget(target, shouldPress ? pressSpeed : moveSpeed);
    }

    private Vector3 CalculateFormationTarget(Vector3 ballPosition)
    {
        Vector3 target = homePosition;

        // Shift the whole shape toward the ball while preserving each player's lane.
        target.x += Mathf.Clamp(ballPosition.x * 0.22f, -3.5f, 3.5f);

        float attackingProgress = IsHomeTeam ? ballPosition.z + 8f : 8f - ballPosition.z;
        float depthShift = Mathf.Clamp(attackingProgress * 0.16f, -2.5f, 5f);
        target.z += IsHomeTeam ? depthShift : -depthShift;

        // Keep support players compact around the play and inside the touchlines.
        target.x = Mathf.Clamp(target.x, -13.2f, 13.2f);
        target.z = Mathf.Clamp(target.z, -22f, 22f);
        return target;
    }

    private void MoveTowardsTarget(Vector3 target, float speed)
    {
        Vector3 delta = target - transform.position;
        delta.y = 0f;

        if (delta.magnitude > 0.18f)
        {
            Vector3 move = Vector3.ClampMagnitude(delta, 1f);
            controller.Move(move * speed * Time.deltaTime);
            if (move.sqrMagnitude > 0.01f)
            {
                Quaternion facing = Quaternion.LookRotation(move, Vector3.up);
                transform.rotation = Quaternion.Slerp(transform.rotation, facing,
                    formationResponsiveness * Time.deltaTime);
            }
        }
    }
}
