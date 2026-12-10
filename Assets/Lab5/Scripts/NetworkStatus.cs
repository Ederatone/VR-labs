using UnityEngine;
using UnityEngine.UI;

public class NetworkStatus : MonoBehaviour
{
    public Text label;
    public string prefix = "Status";

    public void Loading() => Set("Loading...", Color.yellow);
    public void Success(string message) => Set(message, Color.green);
    public void Error(string message) => Set($"Error: {message}", Color.red);

    private void Set(string message, Color color)
    {
        label.text = $"{prefix}: {message}";
        label.color = color;
        Debug.Log(label.text);
    }
}
