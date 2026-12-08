using UnityEngine;

public class BLVKGoalkeeperAI : MonoBehaviour
{
    [SerializeField] private float lateralSpeed = 4.2f;
    [SerializeField] private float patrolLimit = 3.1f;
    [SerializeField] private float clearPower = 6.5f;
    private Transform ball;
    private Rigidbody ballBody;
    private float goalZ;
    private float clearCooldown;

    public void Initialize(float zPosition)
    {
        goalZ = zPosition;
        transform.position = new Vector3(0f, 1f, goalZ);
    }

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
        clearCooldown -= Time.deltaTime;
        float targetX = Mathf.Clamp(ball.position.x, -patrolLimit, patrolLimit);
        Vector3 target = new Vector3(targetX, transform.position.y, goalZ);
        transform.position = Vector3.MoveTowards(transform.position, target, lateralSpeed * Time.deltaTime);

        Vector3 toBall = ball.position - transform.position;
        if (toBall.sqrMagnitude < 5.2f && clearCooldown <= 0f && ballBody != null)
        {
            float fieldDirection = goalZ > 0f ? -1f : 1f;
            Vector3 clearance = new Vector3(Mathf.Clamp(ball.position.x - transform.position.x, -0.6f, 0.6f), 0.2f, fieldDirection);
            ballBody.AddForce(clearance.normalized * clearPower, ForceMode.Impulse);
            clearCooldown = 1.25f;
        }
    }
}