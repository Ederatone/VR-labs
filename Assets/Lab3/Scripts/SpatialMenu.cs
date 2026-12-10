using UnityEngine;

public class SpatialMenu : MonoBehaviour
{
    public GameObject panel;
    public Transform head;
    public float distance = 0.6f;
    public float heightOffset = -0.1f;

    private void Start()
    {
        if (head == null)
        {
            OVRCameraRig rig = GetComponent<OVRCameraRig>();
            if (rig != null) head = rig.centerEyeAnchor;
        }
        panel.SetActive(false);
    }

    private void Update()
    {
        if (OVRInput.GetDown(OVRInput.Button.Start) || OVRInput.GetDown(OVRInput.Button.Two))
            Toggle();
    }

    public void Toggle()
    {
        bool show = !panel.activeSelf;
        if (show) PlaceInFront();
        panel.SetActive(show);
    }

    private void PlaceInFront()
    {
        Vector3 forward = Vector3.ProjectOnPlane(head.forward, Vector3.up).normalized;
        if (forward.sqrMagnitude < 0.01f) forward = Vector3.forward;

        panel.transform.position = head.position + forward * distance + Vector3.up * heightOffset;
        panel.transform.rotation = Quaternion.LookRotation(forward);
    }
}
