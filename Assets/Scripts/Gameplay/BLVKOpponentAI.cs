using UnityEngine;

[RequireComponent(typeof(CharacterController))]
public class BLVKOpponentAI : MonoBehaviour
{
    [SerializeField] private float speed = 3.4f;
    [SerializeField] private float kickDistance = 1.8f;
    [SerializeField] private float kickPower = 7f;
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
        Vector3 direction = ball.position - transform.position;
        direction.y = 0f;

        if (direction.magnitude > kickDistance)
        {
            Vector3 move = direction.normalized;
            controller.Move(move * speed * Time.deltaTime);
            if (move.sqrMagnitude > 0.01f) transform.rotation = Quaternion.LookRotation(move);
        }
        else if (kickCooldown <= 0f && ballBody != null)
        {
            Vector3 towardGoal = new Vector3(-transform.position.x * 0.15f, 0f, -1f);
            ballBody.AddForce((towardGoal.normalized + Vector3.up * 0.12f) * kickPower, ForceMode.Impulse);
            kickCooldown = 2.2f;
        }
    }

    public void ApplyTackle(Vector3 direction)
    {
        tackledTimer = 1.1f;
        if (ballBody != null && Vector3.Distance(transform.position, ball.position) < 2.4f)
            ballBody.AddForce((direction.normalized + Vector3.up * 0.08f) * 3.2f, ForceMode.Impulse);
    }
}