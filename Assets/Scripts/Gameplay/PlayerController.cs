using UnityEngine;

[RequireComponent(typeof(CharacterController))]
public class PlayerController : MonoBehaviour
{
    [SerializeField] private float moveSpeed = 6f;
    [SerializeField] private float turnSpeed = 720f;
    [SerializeField] private float kickRadius = 1.6f;
    [SerializeField] private float kickForce = 9f;
    [SerializeField] private float liftForce = 2f;

    private CharacterController controller;
    private Vector3 verticalVelocity;

    private void Awake() => controller = GetComponent<CharacterController>();

    private void Update()
    {
        Vector2 moveInput = BLVKTouchControls.Move;
        Vector3 input = new Vector3(moveInput.x, 0f, moveInput.y);
        if (input.sqrMagnitude > 1f) input.Normalize();

        if (input.sqrMagnitude > 0.01f)
        {
            Quaternion target = Quaternion.LookRotation(input, Vector3.up);
            transform.rotation = Quaternion.RotateTowards(transform.rotation, target, turnSpeed * Time.deltaTime);
        }

        if (controller.isGrounded && verticalVelocity.y < 0f) verticalVelocity.y = -2f;
        verticalVelocity.y += Physics.gravity.y * Time.deltaTime;
        controller.Move((input * moveSpeed + verticalVelocity) * Time.deltaTime);

        if (BLVKTouchControls.ConsumeKick()) ShootBall();
        if (BLVKTouchControls.ConsumePass()) PassBall();
        if (BLVKTouchControls.ConsumeTackle()) TackleOpponent();
    }

    private BallController FindNearbyBall()
    {
        BallController ball = FindFirstObjectByType<BallController>();
        if (ball == null || Vector3.Distance(transform.position, ball.transform.position) > kickRadius + 0.35f)
            return null;
        return ball;
    }

    private void ShootBall()
    {
        BallController ball = FindNearbyBall();
        if (ball == null) return;
        Vector3 direction = transform.forward + Vector3.up * (liftForce / kickForce);
        ball.GetComponent<Rigidbody>().AddForce(direction.normalized * kickForce, ForceMode.Impulse);
    }

    private void PassBall()
    {
        BallController ball = FindNearbyBall();
        if (ball == null) return;

        Transform bestTarget = null;
        float bestScore = float.MaxValue;
        GameObject mainPlayer = GameObject.Find("BLVK_Player");
        if (mainPlayer != null && mainPlayer.transform != transform)
            ConsiderPassTarget(mainPlayer.transform, ball, ref bestTarget, ref bestScore);

        BLVKTeammateAI[] teammates = FindObjectsByType<BLVKTeammateAI>(FindObjectsSortMode.None);
        foreach (BLVKTeammateAI teammate in teammates)
        {
            if (!teammate.IsHomeTeam || teammate.transform == transform) continue;
            ConsiderPassTarget(teammate.transform, ball, ref bestTarget, ref bestScore);
        }

        Vector3 direction = bestTarget != null
            ? (bestTarget.position + Vector3.up * 0.15f - ball.transform.position).normalized
            : transform.forward;
        direction.y = Mathf.Clamp(direction.y, -0.05f, 0.12f);
        ball.GetComponent<Rigidbody>().AddForce(direction.normalized * 6.2f, ForceMode.Impulse);
    }

    private void ConsiderPassTarget(Transform candidate, BallController ball, ref Transform bestTarget, ref float bestScore)
    {
        Vector3 offset = candidate.position - transform.position;
        if (offset.z < -1.5f || offset.magnitude > 28f) return;
        float score = offset.magnitude + Mathf.Abs(offset.x) * 0.18f;
        if (score < bestScore)
        {
            bestScore = score;
            bestTarget = candidate;
        }
    }

    private void TackleOpponent()
    {
        BLVKOpponentAI opponent = FindFirstObjectByType<BLVKOpponentAI>();
        if (opponent == null || Vector3.Distance(transform.position, opponent.transform.position) > 2.2f) return;
        opponent.ApplyTackle(transform.forward);
    }
}