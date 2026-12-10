using System;
using UnityEngine;

[RequireComponent(typeof(BoxCollider))]
public class MountSlot : MonoBehaviour
{
    public string acceptedId;
    public Color idleColor = new Color(0.4f, 0.4f, 0.4f);
    public Color correctColor = Color.green;
    public Color wrongColor = Color.red;

    public event Action Changed;
    public bool IsFilled => mounted != null;

    private Renderer rend;
    private AssemblyPart mounted;
    private float wrongUntil;

    private void Start()
    {
        BoxCollider box = GetComponent<BoxCollider>();
        box.isTrigger = true;
        box.size = new Vector3(1f, 10f, 1f);
        box.center = new Vector3(0f, 5f, 0f);

        rend = GetComponent<Renderer>();
        rend.material.color = idleColor;
    }

    private void Update()
    {
        if (mounted == null && wrongUntil > 0f && Time.time > wrongUntil)
        {
            wrongUntil = 0f;
            rend.material.color = idleColor;
        }
    }

    private void OnTriggerStay(Collider other)
    {
        Rigidbody rb = other.attachedRigidbody;
        // Held objects are kinematic, so parts are checked only after release
        if (rb == null || rb.isKinematic || mounted != null) return;

        AssemblyPart part = rb.GetComponent<AssemblyPart>();
        if (part == null) return;

        if (part.id != acceptedId)
        {
            if (wrongUntil == 0f) Debug.Log($"{part.id} does not fit {name}");
            wrongUntil = Time.time + 0.3f;
            rend.material.color = wrongColor;
            return;
        }

        float halfHeight = rb.GetComponentInChildren<Renderer>().bounds.extents.y;
        rb.linearVelocity = Vector3.zero;
        rb.angularVelocity = Vector3.zero;
        rb.constraints = RigidbodyConstraints.FreezeAll;
        rb.transform.SetPositionAndRotation(transform.position + Vector3.up * (halfHeight + 0.01f), transform.rotation);

        mounted = part;
        wrongUntil = 0f;
        rend.material.color = correctColor;
        Debug.Log($"{part.id} mounted into {name}");
        Changed?.Invoke();
    }

    private void OnTriggerExit(Collider other)
    {
        Rigidbody rb = other.attachedRigidbody;
        if (rb == null || mounted == null || rb.gameObject != mounted.gameObject) return;
        Release();
    }

    public void Release()
    {
        if (mounted == null) return;

        mounted.GetComponent<Rigidbody>().constraints = RigidbodyConstraints.None;
        Debug.Log($"{mounted.id} removed from {name}");
        mounted = null;
        rend.material.color = idleColor;
        Changed?.Invoke();
    }
}
