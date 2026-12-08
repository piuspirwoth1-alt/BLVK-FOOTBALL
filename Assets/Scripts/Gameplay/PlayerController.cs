using UnityEngine;

[RequireComponent(typeof(CharacterController))]
public class PlayerController : MonoBehaviour
{
    [SerializeField] private float moveSpeed = 6f;
    [SerializeField] private float turnSpeed = 720f;
    [SerializeField] private Transform kickOrigin;
    [SerializeField] private float kickRadius = 1.6f;
    [SerializeField] private float kickForce = 9f;
    [SerializeField] private float liftForce = 2f;

    private CharacterController controller;
    private Vector3 verticalVelocity;

    private void Awake()
    {
        controller = GetComponent<CharacterController>();
    }

    private void Update()
    {
        Vector2 moveInput = BLVKTouchControls.Move;
        Vector3 input = new Vector3(moveInput.x, 0f, moveInput.y);
        if (input.sqrMagnitude > 1f) input.Normalize();

        if (input.sqrMagnitude > 0.01f)
        {
            Quaternion target = Quaternion.LookRotation(input, Vector3.up);
            transform.rotation = Quaternion.RotateTowards(
                transform.rotation, target, turnSpeed * Time.deltaTime);
        }

        if (controller.isGrounded && verticalVelocity.y < 0f)
            verticalVelocity.y = -2f;

        verticalVelocity.y += Physics.gravity.y * Time.deltaTime;
        controller.Move((input * moveSpeed + verticalVelocity) * Time.deltaTime);

        if (Input.GetKeyDown(KeyCode.Space) || BLVKTouchControls.ConsumeKick())
            KickBall();
    }

    private void ShootBall()
    {
        Vector3 origin = kickOrigin != null ? kickOrigin.position : transform.position + Vector3.up;
        Collider[] hits = Physics.OverlapSphere(origin, kickRadius);
        foreach (Collider hit in hits)
        {
            Rigidbody body = hit.attachedRigidbody;
            if (body != null && hit.GetComponentInParent<BallController>() != null)
            {
                Vector3 direction = transform.forward + Vector3.up * (liftForce / kickForce);
                body.AddForce(direction.normalized * kickForce, ForceMode.Impulse);
                break;
            }
        }
    }
}