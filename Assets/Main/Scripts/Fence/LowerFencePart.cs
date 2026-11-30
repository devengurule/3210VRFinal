using System;
using UnityEngine;

public class LowerFencePart : MonoBehaviour
{
    public static event Action FenceMoving;
    public static event Action<bool> IsFenceClosed;

    private Rigidbody rb;

    private ConfigurableJoint joint;
    private Vector3 jointAnchor;
    private float jointLimit;

    private bool isClosed;

    private void Awake()
    {
        rb = GetComponent<Rigidbody>();
        joint = rb.GetComponent<ConfigurableJoint>();

        if (joint != null)
        {
            jointAnchor = joint.anchor;
            jointLimit = joint.linearLimit.limit;
        }
    }

    private void FixedUpdate()
    {
        if (transform.parent != null && !AtLimit())
        {
            PushToLimit();
        }

        if (transform.parent == null) UpdateClosedState();

        if (rb.linearVelocity.y == 0) return;

        FenceMoving?.Invoke();
    }

    private void UpdateClosedState()
    {
        if (joint == null) return;

        if (transform.position.y < jointAnchor.y)
        {
            isClosed = true;
        }
        else
        {
            isClosed = false;
        }

        AnnounceClosedState();
    }

    private bool AtLimit()
    {
        if (joint == null) return false;

        float chosenLimit = 0;

        if (isClosed)
        {
            chosenLimit = jointAnchor.y - jointLimit;
            if (transform.position.y > chosenLimit) return false;
        }
        else
        {
            chosenLimit = jointAnchor.y + jointLimit;
            if (transform.position.y < chosenLimit) return false;
        }

        return true;
    }

    private void PushToLimit()
    {
        if (joint == null) return;

        if (isClosed)
        {
            rb.linearVelocity = new Vector3(0, -0.1f, 0);
        }
        else
        {
            rb.linearVelocity = new Vector3(0, 0.1f, 0);
        }
    }

    private void AnnounceClosedState()
    {
        try
        {
            Debug.Log(isClosed);
            IsFenceClosed.Invoke(isClosed);
        }
        catch (Exception) { };
    }
}
