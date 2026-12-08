using UnityEngine;

[RequireComponent(typeof(Rigidbody), typeof(SphereCollider))]
public class BallController : MonoBehaviour
{
    [SerializeField] private float rollingDamping = 0.15f;

    private Rigidbody body;

    private void Awake()
    {
        body = GetComponent<Rigidbody>();
        body.mass = 0.43f;
        body.linearDamping = rollingDamping;
        body.angularDamping = 0.08f;
        body.collisionDetectionMode = CollisionDetectionMode.ContinuousDynamic;
        gameObject.tag = "Ball";
    }
}