using UnityEngine;

[RequireComponent(typeof(CharacterController))]
public class BLVKOpponentAI : MonoBehaviour
{
    [SerializeField] private float speed = 3.8f;
    [SerializeField] private float kickDistance = 1.9f;
    [SerializeField] private float kickPower = 7.5f;
    private CharacterController controller;
    private Transform ball;
    private Rigidbody ballBody;
    private float kickCooldown;
    private float tackledTimer;

    private void Awake() => controller = GetComponent<CharacterController>();

    private void Start()
    {
        GameObject ballObject = GameObject.Find("BLVK_Ball");
        if (ballObject != null)
        {
            ball = ballObject.transform;
            ballBody = ballObject.GetComponent<Rigidbody>();
        }
    }

    private void Update()
    {
        if (ball == null) return;
        if (tackledTimer > 0f) { tackledTimer -= Time.deltaTime; return; }
        kickCooldown -= Time.deltaTime;

        // The away side attacks the lower goal, so it tries to get behind the ball before shooting.
        Vector3 approachPoint = ball.position + Vector3.forward * 1.25f;
        Vector3 direction = approachPoint - transform.position;
        direction.y = 0f;

        if (Vector3.Distance(transform.position, ball.position) > kickDistance)
        {
            Vector3 move = direction.sqrMagnitude > 0.01f ? direction.normalized : Vector3.zero;
            controller.Move(move * speed * Time.deltaTime);
            if (move.sqrMagnitude > 0.01f)
                transform.rotation = Quaternion.RotateTowards(transform.rotation,
                    Quaternion.LookRotation(move, Vector3.up), 540f * Time.deltaTime);
        }
        else if (kickCooldown <= 0f && ballBody != null)
        {
            Vector3 towardGoal = new Vector3(-ball.position.x * 0.08f, 0f, -1f);
            ballBody.AddForce((towardGoal.normalized + Vector3.up * 0.1f) * kickPower, ForceMode.Impulse);
            kickCooldown = 1.8f;
        }
    }

    public void ApplyTackle(Vector3 direction)
    {
        tackledTimer = 1.1f;
        if (ballBody != null && ball != null && Vector3.Distance(transform.position, ball.position) < 2.4f)
            ballBody.AddForce((direction.normalized + Vector3.up * 0.08f) * 3.2f, ForceMode.Impulse);
    }
}