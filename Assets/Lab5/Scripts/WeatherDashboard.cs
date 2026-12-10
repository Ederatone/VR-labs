using System;
using UnityEngine;
using UnityEngine.UI;

public class WeatherDashboard : MonoBehaviour
{
    [Serializable]
    private class WeatherResponse
    {
        public Current current;
    }

    [Serializable]
    private class Current
    {
        public string time;
        public float temperature_2m;
        public float relative_humidity_2m;
        public float wind_speed_10m;
    }

    public string city = "Kyiv";
    public float latitude = 50.45f;
    public float longitude = 30.52f;
    public Text dataText;
    public NetworkStatus status;

    private int requestCount;

    private string Url =>
        "https://api.open-meteo.com/v1/forecast" +
        $"?latitude={latitude.ToString(System.Globalization.CultureInfo.InvariantCulture)}" +
        $"&longitude={longitude.ToString(System.Globalization.CultureInfo.InvariantCulture)}" +
        "&current=temperature_2m,relative_humidity_2m,wind_speed_10m";

    private void Start()
    {
        Refresh();
    }

    public void Refresh()
    {
        status.Loading();
        StartCoroutine(ApiClient.Get(Url, OnSuccess, status.Error));
    }

    private void OnSuccess(string json)
    {
        WeatherResponse response = JsonUtility.FromJson<WeatherResponse>(json);
        if (response?.current == null)
        {
            status.Error("invalid response");
            return;
        }

        Current c = response.current;
        dataText.text =
            $"{city}\n" +
            $"Temperature: {c.temperature_2m:0.0} C\n" +
            $"Humidity: {c.relative_humidity_2m:0} %\n" +
            $"Wind: {c.wind_speed_10m:0.0} km/h\n" +
            $"Server data time: {c.time}\n" +
            $"Request #{++requestCount} at {DateTime.Now:HH:mm:ss}";
        status.Success("weather loaded");
    }
}
