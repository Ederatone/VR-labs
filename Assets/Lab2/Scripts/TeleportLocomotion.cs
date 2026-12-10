using UnityEngine;

[RequireComponent(typeof(LineRenderer))]
public class TeleportLocomotion : MonoBehaviour
{
    public OVRCameraRig rig;
    public float maxDistance = 15f;

    private LineRenderer line;
    private bool wasAiming;
    private bool hasTarget;
    private Vector3 target;

    private void Awake()
    {
        if (rig == null) rig = GetComponent<OVRCameraRig>();

        line = GetComponent<LineRenderer>();
        line.positionCount = 2;
        line.widthMultiplier = 0.01f;
        line.material = new Material(Shader.Find("Sprites/Default"));
        line.enabled = false;
    }

    private void Update()
    {
        Vector2 stick = OVRInput.Get(OVRInput.Axis2D.PrimaryThumbstick, OVRInput.Controller.RTouch);
        bool aiming = stick.y > 0.6f || OVRInput.Get(OVRInput.Button.One, OVRInput.Controller.RTouch);

        if (aiming)
        {
            Aim();
        }
        else if (wasAiming)
        {
            if (hasTarget) Teleport();
            line.enabled = false;
        }

        wasAiming = aiming;
    }

    private void Aim()
    {
        Transform hand = rig.rightHandAnchor;
        Vector3 end = hand.position + hand.forward * maxDistance;
        hasTarget = false;

        if (Physics.Raycast(hand.position, hand.forward, out RaycastHit hit, maxDistance, ~0, QueryTriggerInteraction.Ignore))
        {
            end = hit.point;
            hasTarget = hit.normal.y > 0.7f;
            target = hit.point;
        }

        Color color = hasTarget ? Color.green : Color.red;
        line.startColor = color;
        line.endColor = color;
        line.SetPosition(0, hand.position);
        line.SetPosition(1, end);
        line.enabled = true;
    }

    private void Teleport()
    {
        Vector3 head = rig.centerEyeAnchor.position;
        Vector3 headOffset = new Vector3(head.x - rig.transform.position.x, 0f, head.z - rig.transform.position.z);
        rig.transform.position = target - headOffset;
    }
}
