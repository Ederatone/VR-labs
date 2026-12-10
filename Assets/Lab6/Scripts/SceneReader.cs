using Meta.XR.MRUtilityKit;
using UnityEngine;

public class SceneReader : MonoBehaviour
{
    public Transform tableObject;
    public float lineWidth = 0.01f;

    private Material lineMaterial;

    private void Start()
    {
        lineMaterial = new Material(Shader.Find("Sprites/Default"));
        if (tableObject != null) tableObject.gameObject.SetActive(false);
        MRUK.Instance.RegisterSceneLoadedCallback(OnSceneLoaded);
    }

    private void OnSceneLoaded()
    {
        MRUKRoom room = MRUK.Instance.GetCurrentRoom();
        if (room == null)
        {
            Debug.LogWarning("Scene loaded, but no room found");
            return;
        }

        MRUKAnchor table = null;
        int floors = 0, walls = 0, tables = 0;

        foreach (MRUKAnchor anchor in room.Anchors)
        {
            if (Has(anchor, MRUKAnchor.SceneLabels.FLOOR)) floors++;
            if (Has(anchor, MRUKAnchor.SceneLabels.WALL_FACE)) walls++;
            if (Has(anchor, MRUKAnchor.SceneLabels.TABLE))
            {
                tables++;
                if (table == null) table = anchor;
            }
            DrawOutline(anchor);
        }

        Debug.Log($"Room loaded: {floors} floor, {walls} walls, {tables} tables, {room.Anchors.Count} anchors total");

        if (table != null) PlaceOnTable(table);
        else Debug.LogWarning("No table found in the room");
    }

    private void PlaceOnTable(MRUKAnchor table)
    {
        tableObject.gameObject.SetActive(true);
        float halfHeight = tableObject.GetComponentInChildren<Renderer>().bounds.extents.y;
        tableObject.position = table.transform.position + Vector3.up * halfHeight;
        tableObject.rotation = Quaternion.Euler(0f, table.transform.eulerAngles.y, 0f);
        Debug.Log($"{tableObject.name} placed on table at {tableObject.position}");
    }

    private void DrawOutline(MRUKAnchor anchor)
    {
        if (!anchor.PlaneRect.HasValue) return;

        Rect r = anchor.PlaneRect.Value;
        LineRenderer line = new GameObject($"Outline_{anchor.Label}").AddComponent<LineRenderer>();
        line.transform.SetParent(anchor.transform, false);
        line.useWorldSpace = false;
        line.loop = true;
        line.positionCount = 4;
        line.SetPositions(new[]
        {
            new Vector3(r.xMin, r.yMin, 0f),
            new Vector3(r.xMax, r.yMin, 0f),
            new Vector3(r.xMax, r.yMax, 0f),
            new Vector3(r.xMin, r.yMax, 0f),
        });
        line.widthMultiplier = lineWidth;
        line.material = lineMaterial;

        Color color = Has(anchor, MRUKAnchor.SceneLabels.TABLE) ? Color.green
            : Has(anchor, MRUKAnchor.SceneLabels.FLOOR) ? Color.cyan
            : Has(anchor, MRUKAnchor.SceneLabels.WALL_FACE) ? Color.white
            : Color.yellow;
        line.startColor = color;
        line.endColor = color;
    }

    private static bool Has(MRUKAnchor anchor, MRUKAnchor.SceneLabels label)
    {
        return (anchor.Label & label) != 0;
    }
}
