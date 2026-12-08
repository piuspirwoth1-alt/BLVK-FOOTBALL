using UnityEngine;

[RequireComponent(typeof(CharacterController))]
public class BLVKTeammateAI : MonoBehaviour
{
    private CharacterController controller;
    private Vector3 homePosition;
    private float moveSpeed = 4.2f;
    private BallController ball;
    public bool IsHomeTeam { get; private set; } = true;

    public void Initialize(Vector3 formationPosition, Color teamColor, bool homeTeam = true)
    {
        homePosition = formationPosition;
        IsHomeTeam = homeTeam;
        transform.position = formationPosition;
        Renderer renderer = GetComponent<Renderer>();
        if (renderer != null) renderer.material.color = teamColor;
    }

    private void Awake()
    {
        controller = GetComponent<CharacterController>();
    }

    private void Start()
    {
        ball = FindFirstObjectByType<BallController>();
    }

    private void Update()
    {
        if (ball == null) ball = FindFirstObjectByType<BallController>();
        Vector3 target = homePosition;
        if (ball != null)
        {
            Vector3 ballPosition = ball.transform.position;
            // Teammates shift toward play while retaining their formation lanes.
            target.x += Mathf.Clamp(ballPosition.x * 0.22f, -3.5f, 3.5f);
            float progress = IsHomeTeam ? ballPosition.z + 8f : 8f - ballPosition.z;
            float shift = Mathf.Clamp(progress * 0.16f, -2.5f, 5f);
            target.z += IsHomeTeam ? shift : -shift;
        }

        Vector3 delta = target - transform.position;
        delta.y = 0f;
        if (delta.magnitude > 0.2f)
        {
            Vector3 step = delta.normalized * moveSpeed * Time.deltaTime;
            controller.Move(step);
            transform.rotation = Quaternion.LookRotation(delta.normalized, Vector3.up);
        }
    }
}