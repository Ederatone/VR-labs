using UnityEngine;
using UnityEngine.UI;

public class FormController : MonoBehaviour
{
    public InputField operatorName;
    public Toggle gloves;
    public Toggle goggles;
    public Slider torque;
    public Text torqueLabel;
    public Text status;

    private void Start()
    {
        torque.onValueChanged.AddListener(UpdateTorqueLabel);
        ResetForm();
    }

    public void Save()
    {
        string name = string.IsNullOrWhiteSpace(operatorName.text) ? "(no name)" : operatorName.text;
        status.text = $"Saved: {name}, gloves {(gloves.isOn ? "on" : "off")}, goggles {(goggles.isOn ? "on" : "off")}, torque {torque.value:0} Nm";
        Debug.Log(status.text);
    }

    public void ResetForm()
    {
        operatorName.text = "";
        gloves.isOn = false;
        goggles.isOn = false;
        torque.value = torque.minValue;
        UpdateTorqueLabel(torque.value);
        status.text = "Not saved";
    }

    private void UpdateTorqueLabel(float value)
    {
        torqueLabel.text = $"Torque: {value:0} Nm";
    }
}
