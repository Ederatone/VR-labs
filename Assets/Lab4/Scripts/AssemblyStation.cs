using UnityEngine;
using UnityEngine.UI;

public class AssemblyStation : MonoBehaviour
{
    public MountSlot[] slots;
    public AssemblyPart[] parts;
    public Text status;

    private void Start()
    {
        foreach (MountSlot slot in slots) slot.Changed += Refresh;
        Refresh();
    }

    public void ResetAll()
    {
        foreach (MountSlot slot in slots) slot.Release();
        foreach (AssemblyPart part in parts) part.ResetPose();
        Debug.Log("Assembly reset");
        Refresh();
    }

    private void Refresh()
    {
        int filled = 0;
        foreach (MountSlot slot in slots)
            if (slot.IsFilled) filled++;

        bool complete = filled == slots.Length;
        status.text = complete ? "Assembly complete!" : $"Assembled: {filled}/{slots.Length}";
        status.color = complete ? Color.green : Color.white;
        if (complete) Debug.Log("Assembly complete");
    }
}
