using UnityEngine;

[RequireComponent(typeof(BoxCollider))]
public class BLVKGoalDetector : MonoBehaviour
{
    public bool IsHomeAttackingGoal { private get; set; } = true;
    private bool scored;

    private void Awake()
    {
        BoxCollider trigger = GetComponent<BoxCollider>();
        trigger.isTrigger = true;
        trigger.size = new Vector3(7f, 2.5f, 1.8f);
    }

    private void OnTriggerEnter(Collider other)
    {
        if (scored || other.GetComponentInParent<BallController>() == null) return;
        scored = true;

        BLVKMatchHUD hud = FindFirstObjectByType<BLVKMatchHUD>();
        if (hud != null)
        {
            if (IsHomeAttackingGoal) hud.AddHomeGoal();
            else hud.AddAwayGoal();
        }

        Rigidbody ballBody = other.attachedRigidbody;
        if (ballBody != null)
        {
            ballBody.linearVelocity = Vector3.zero;
            ballBody.angularVelocity = Vector3.zero;
            ballBody.position = new Vector3(0f, 0.65f, 0f);
        }
        else other.transform.position = new Vector3(0f, 0.65f, 0f);

        Invoke(nameof(AllowNextGoal), 1.25f);
    }

    private void AllowNextGoal() => scored = false;
}