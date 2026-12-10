using System;
using UnityEngine;
using UnityEngine.XR.Interaction.Toolkit.Interactables;

public class LowerFencePart : MonoBehaviour
{
    public static event Action FenceMoving;
    public static event Action<bool> IsFenceClosed;
    public static event Action UseBattery;

    [SerializeField] private float limitThreshold;
    [SerializeField] private float pushSpeed;
    private Rigidbody rb;
    private ConfigurableJoint joint;
    private float jointLimit;
    private bool isClosed;
    private bool isGrabbed;
    private bool costsBattery;
    private bool spendTried;
    private float upperPosition;
    private float lowerPosition;
    private bool isCharged = true;

    private void Awake()
    {
        rb = GetComponent<Rigidbody>();
        joint = rb.GetComponent<ConfigurableJoint>();

        if (joint != null)
        {
            jointLimit = joint.linearLimit.limit;

            upperPosition = transform.position.y + jointLimit;
            lowerPosition = transform.position.y - jointLimit;
        }

        // Set position to equal the limit
        transform.position = new(transform.position.x, lowerPosition, transform.position.z);

        // Call fence props to realign themselves
        FenceMoving?.Invoke();
    }

    private void OnEnable()
    {
        DayManager.AnnounceShiftStart += EnableBatteryCost;

        TimerScript.AnnounceTimeCompletion += DisableBatteryCost;

        BatteryPanel.Charged += FenceCharged;
        BatteryPanel.NoCharge += DisableFence;
    }

    private void OnDisable()
    {
        DayManager.AnnounceShiftStart -= EnableBatteryCost;

        TimerScript.AnnounceTimeCompletion -= DisableBatteryCost;

        BatteryPanel.Charged -= FenceCharged;
        BatteryPanel.NoCharge -= DisableFence;
    }

    private void FixedUpdate()
    {
        CheckAtLimit();

        PushToLimit();

        AnnounceClosedState();

        if (rb.linearVelocity.y == 0) return;

        FenceMoving?.Invoke();
    }

    private void FenceCharged()
    {
        isCharged = true;

        XRGrabInteractable xrGrab = GetComponent<XRGrabInteractable>();

        if (!xrGrab.enabled) xrGrab.enabled = true;
    }

    private void DisableFence()
    {
        isCharged = false;
    }

    private bool CheckAtLimit()
    {
        if (joint == null) return false;

        float lowerLimitDist = Mathf.Abs(transform.position.y - lowerPosition);

        if (lowerLimitDist <= limitThreshold)
        {
            isClosed = true;

            if (!spendTried && isCharged)
            {
                spendTried = true;
                SpendBattery();
            }
        }
        else
        {
            if (!isCharged)
            {
                XRGrabInteractable xrGrab = GetComponent<XRGrabInteractable>();

                if (xrGrab.enabled) xrGrab.enabled = false;
            }

            isClosed = false;
            spendTried = false;
        }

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

    private void EnableBatteryCost()
    {
        costsBattery = true;
    }

    private void DisableBatteryCost()
    {
        costsBattery = false;
    }

    private void SpendBattery()
    {
        if (!costsBattery) return;

        UseBattery?.Invoke();
    }

    public void ToggleIsGrabbed(bool isBeingGrabbed)
    {
        isGrabbed = isBeingGrabbed;
    }
}
