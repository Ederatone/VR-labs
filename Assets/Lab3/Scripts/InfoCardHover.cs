using UnityEngine;
using UnityEngine.UI;

public class InfoCardHover : MonoBehaviour
{
    public Transform rayOrigin;
    public Transform head;
    public GameObject card;
    public Text titleText;
    public Text bodyText;
    public float maxDistance = 10f;

    private InfoTarget current;

    private void Start()
    {
        OVRCameraRig rig = GetComponent<OVRCameraRig>();
        if (rig != null)
        {
            if (rayOrigin == null) rayOrigin = rig.rightHandAnchor;
            if (head == null) head = rig.centerEyeAnchor;
        }
        card.SetActive(false);
    }

    private void Update()
    {
        InfoTarget target = null;
        if (Physics.Raycast(rayOrigin.position, rayOrigin.forward, out RaycastHit hit, maxDistance, ~0, QueryTriggerInteraction.Ignore))
            target = hit.collider.GetComponentInParent<InfoTarget>();

        if (target != current)
        {
            current = target;
            card.SetActive(current != null);
            if (current != null)
            {
                titleText.text = current.title;
                bodyText.text = current.description;
            }
        }

        if (current == null) return;

        Renderer rend = current.GetComponentInChildren<Renderer>();
        Bounds bounds = rend != null ? rend.bounds : new Bounds(current.transform.position, Vector3.zero);
        card.transform.position = bounds.center + Vector3.up * (bounds.extents.y + 0.2f);

        Vector3 direction = card.transform.position - head.position;
        direction.y = 0f;
        if (direction.sqrMagnitude > 0.001f)
            card.transform.rotation = Quaternion.LookRotation(direction);
    }
}
