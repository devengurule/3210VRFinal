using System;
using System.Collections;
using UnityEngine;

public class LowerFencePart : MonoBehaviour
{
    [SerializeField] private float limitThreshold;
    [SerializeField] private float pushSpeed;
    public static event Action FenceMoving;
    public static event Action<bool> IsFenceClosed;
    private Rigidbody rb;
    private ConfigurableJoint joint;
    private float jointLimit;
    private bool isClosed;
    private bool isGrabbed;
    private float upperPosition;
    private float lowerPosition;

    private void Awake()
    {
        rb = GetComponent<Rigidbody>();
        joint = rb.GetComponent<ConfigurableJoint>();

        if (joint != null)
        {
            //jointAnchor = joint.anchor;
            jointLimit = joint.linearLimit.limit;

            upperPosition = transform.position.y + jointLimit;
            lowerPosition = transform.position.y - jointLimit;
        }
    }

    private void FixedUpdate()
    {
        CheckAtLimit();

        PushToLimit();

        AnnounceClosedState();

        if (rb.linearVelocity.y == 0) return;

        FenceMoving?.Invoke();
    }

    private bool CheckAtLimit()
    {
        if (joint == null) return false;

        float lowerLimitDist = Mathf.Abs(transform.position.y - lowerPosition);

        if (lowerLimitDist <= limitThreshold)
        {
            isClosed = true;
        }
        else isClosed = false;

        return isClosed;
    }

    private void PushToLimit()
    {
        if (joint == null || isGrabbed) return;

        if (isClosed)
        {
            // Move to Lower Position
            MoveToYPos(lowerPosition);
        }
        else
        {
            // Move to Upper Position
            MoveToYPos(upperPosition);
        }
    }

    private void MoveToYPos(float yPos)
    {
        float distance = yPos - transform.position.y;

        Debug.Log(distance);

        if (Mathf.Abs(distance) < 0.001)
        {
            // Set position to equal the limit
            transform.position = new(transform.position.x, yPos, transform.position.z);
            
            // Call fence props to realign themselves
            FenceMoving?.Invoke();

            rb.linearVelocity = Vector3.zero;
            return;
        }

        float targetVelocity = Mathf.Clamp(distance, -pushSpeed, pushSpeed);

        float deltaVelocity = Mathf.Lerp(0, targetVelocity - rb.linearVelocity.y, 1 - Mathf.Exp(-8f * Time.deltaTime));

        rb.linearVelocity += Vector3.up * deltaVelocity;
    }

    private void AnnounceClosedState()
    {
        IsFenceClosed?.Invoke(isClosed);
    }

    public void ToggleIsGrabbed(bool isBeingGrabbed)
    {
        isGrabbed = isBeingGrabbed;
    }
}
