using UnityEngine;

public class TriggerZone : MonoBehaviour
{
    public Color activeColor = Color.green;

    private Renderer rend;
    private Color baseColor;

    private void Start()
    {
        rend = GetComponent<Renderer>();
        baseColor = rend.material.color;
    }

    private void OnTriggerEnter(Collider other)
    {
        Debug.Log($"{other.name} entered {name}");
        rend.material.color = activeColor;
    }

    private void OnTriggerExit(Collider other)
    {
        Debug.Log($"{other.name} left {name}");
        rend.material.color = baseColor;
    }
}
