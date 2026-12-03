using System;
using UnityEngine;

public class LowerFencePart : MonoBehaviour
{
    public static event Action FenceMoving;
    public static event Action<bool> IsFenceClosed;
    public static event Action UseBattery;

    private Rigidbody rb;

    private ConfigurableJoint joint;
    private Vector3 jointAnchor;
    private float jointLimit;

    private bool isClosed;
    private bool announcedState;

    private bool usingBatteries;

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

    private void OnEnable()
    {
        DayManager.AnnounceShiftStart += MakeBatterySpendable;

        TimerScript.AnnounceTimeCompletion += StopBatterySpending;
    }

    private void OnDisable()
    {
        DayManager.AnnounceShiftStart -= MakeBatterySpendable;

        TimerScript.AnnounceTimeCompletion -= StopBatterySpending;
    }

    private void FixedUpdate()
    {
        if (transform.parent != null && !AtLimit())
        {
            PushToLimit();
        }

        if (transform.parent == null) announcedState = false;

        if (rb.linearVelocity.y == 0) return;

        FenceMoving?.Invoke();
    }

    private void UpdateClosedState()
    {
        if (joint == null) return;

        if (transform.position.y < jointAnchor.y)
        {
            isClosed = true;
            SpendBattery();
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

        if (transform.position.y < jointAnchor.y)
        {
            chosenLimit = jointAnchor.y - jointLimit;
            if (transform.position.y > chosenLimit) return false;
        }
        else
        {
            chosenLimit = jointAnchor.y + jointLimit;
            if (transform.position.y < chosenLimit) return false;
        }

        if (announcedState == false)
        {
            announcedState = true;
            UpdateClosedState();
        }
        
        return true;
    }

    private void PushToLimit()
    {
        if (joint == null) return;

        if (transform.position.y < jointAnchor.y)
        {
            rb.linearVelocity = new Vector3(0, -0.1f, 0);
        }
        else
        {
            rb.linearVelocity = new Vector3(0, 0.1f, 0);
        }
    }

    private void SpendBattery()
    {
        if (!usingBatteries) return;

        //Battery use code
    }

    private void MakeBatterySpendable()
    {
        usingBatteries = true;
    }

    private void StopBatterySpending()
    {
        usingBatteries = false;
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
