using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using UnityEngine;

public class AnchoredInfoPanel : MonoBehaviour
{
    private const string UuidKey = "lab6_info_anchor_uuid";

    public Transform panel;
    public OVRCameraRig rig;
    public Transform target;
    public float aboveTarget = 0.35f;

    private OVRSpatialAnchor current;
    private bool busy;

    private async void Start()
    {
        if (rig == null) rig = GetComponent<OVRCameraRig>();
        if (target == null)
        {
            SceneReader reader = GetComponent<SceneReader>();
            if (reader != null) target = reader.tableObject;
        }
        panel.gameObject.SetActive(false);

        if (PlayerPrefs.HasKey(UuidKey))
            await Restore(new Guid(PlayerPrefs.GetString(UuidKey)));
    }

    private void Update()
    {
        if (busy) return;
        if (OVRInput.GetDown(OVRInput.Button.One)) _ = PlaceAndSave();
        if (OVRInput.GetDown(OVRInput.Button.Two)) Remove(true);
    }

    private async Task PlaceAndSave()
    {
        busy = true;
        Remove(false);

        Vector3 position = target != null && target.gameObject.activeInHierarchy
            ? target.position + Vector3.up * aboveTarget
            : rig.rightHandAnchor.position;
        Vector3 toPanel = position - rig.centerEyeAnchor.position;
        toPanel.y = 0f;

        GameObject go = new GameObject("InfoAnchor");
        go.transform.SetPositionAndRotation(position, Quaternion.LookRotation(toPanel.sqrMagnitude > 0.001f ? toPanel : Vector3.forward));
        current = go.AddComponent<OVRSpatialAnchor>();
        Attach(go.transform);

        if (!await current.WhenLocalizedAsync())
        {
            Debug.LogWarning("Anchor was not localized");
            busy = false;
            return;
        }

        var result = await current.SaveAnchorAsync();
        if (result.Success)
        {
            PlayerPrefs.SetString(UuidKey, current.Uuid.ToString());
            PlayerPrefs.Save();
            Debug.Log($"Anchor saved: {current.Uuid}");
        }
        else
        {
            Debug.LogWarning($"Anchor save failed: {result.Status}");
        }

        busy = false;
    }

    private async Task Restore(Guid uuid)
    {
        busy = true;
        var unbound = new List<OVRSpatialAnchor.UnboundAnchor>();
        var result = await OVRSpatialAnchor.LoadUnboundAnchorsAsync(new[] { uuid }, unbound);

        if (!result.Success || unbound.Count == 0)
        {
            Debug.LogWarning($"Saved anchor {uuid} not found");
            busy = false;
            return;
        }

        OVRSpatialAnchor.UnboundAnchor anchor = unbound[0];
        if (!await anchor.LocalizeAsync())
        {
            Debug.LogWarning("Saved anchor could not be localized");
            busy = false;
            return;
        }

        GameObject go = new GameObject("InfoAnchor (restored)");
        current = go.AddComponent<OVRSpatialAnchor>();
        anchor.BindTo(current);
        Attach(go.transform);
        Debug.Log($"Anchor restored: {uuid}");
        busy = false;
    }

    private void Remove(bool forget)
    {
        if (current != null)
        {
            panel.SetParent(null, true);
            panel.gameObject.SetActive(false);
            Destroy(current.gameObject);
            current = null;
        }

        if (forget)
        {
            PlayerPrefs.DeleteKey(UuidKey);
            Debug.Log("Anchor removed");
        }
    }

    private void Attach(Transform anchorTransform)
    {
        panel.SetParent(anchorTransform, false);
        panel.localPosition = Vector3.zero;
        panel.localRotation = Quaternion.identity;
        panel.gameObject.SetActive(true);
    }
}
