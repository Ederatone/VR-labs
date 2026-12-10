using UnityEngine;

[RequireComponent(typeof(BoxCollider))]
public class SnapZone : MonoBehaviour
{
    public Vector3 snapOffset = new Vector3(0f, 0.15f, 0f);
    public Color snappedColor = Color.green;

    private Renderer rend;
    private Color baseColor;
    private Rigidbody snapped;

    private void Start()
    {
        BoxCollider box = GetComponent<BoxCollider>();
        box.isTrigger = true;
        box.size = new Vector3(1f, 4f, 1f);
        box.center = new Vector3(0f, 1.5f, 0f);

        rend = GetComponent<Renderer>();
        baseColor = rend.material.color;
    }

    private void OnTriggerStay(Collider other)
    {
        Rigidbody rb = other.attachedRigidbody;
        // Held objects are kinematic, so this snaps only after the object is released
        if (rb == null || rb.isKinematic || snapped != null) return;

        rb.linearVelocity = Vector3.zero;
        rb.angularVelocity = Vector3.zero;
        rb.constraints = RigidbodyConstraints.FreezeAll;
        rb.transform.SetPositionAndRotation(transform.position + snapOffset, transform.rotation);

        snapped = rb;
        rend.material.color = snappedColor;
        Debug.Log($"{rb.name} snapped to {name}");
    }

    private void OnTriggerExit(Collider other)
    {
        Rigidbody rb = other.attachedRigidbody;
        if (rb == null || rb != snapped) return;

        rb.constraints = RigidbodyConstraints.None;
        snapped = null;
        rend.material.color = baseColor;
        Debug.Log($"{rb.name} removed from {name}");
    }
}
