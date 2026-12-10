using System;
using UnityEngine;

public class ReportSender : MonoBehaviour
{
    [Serializable]
    private class Report
    {
        public string sessionId;
        public int score;
        public int errors;
        public float durationSeconds;
        public string finishedAt;
    }

    [Serializable]
    private class ReportResponse
    {
        public int id;
    }

    public string url = "https://jsonplaceholder.typicode.com/posts";
    public WizardController wizard;
    public NetworkStatus status;

    private readonly string sessionId = Guid.NewGuid().ToString("N").Substring(0, 8);

    private void OnEnable()
    {
        if (wizard != null) wizard.Finished += Send;
    }

    private void OnDisable()
    {
        if (wizard != null) wizard.Finished -= Send;
    }

    public void Send()
    {
        Report report = new Report
        {
            sessionId = sessionId,
            score = wizard.Score,
            errors = wizard.Errors,
            durationSeconds = Mathf.Round(wizard.Duration * 10f) / 10f,
            finishedAt = DateTime.UtcNow.ToString("o"),
        };

        string json = JsonUtility.ToJson(report);
        Debug.Log($"Sending report: {json}");
        status.Loading();
        StartCoroutine(ApiClient.PostJson(url, json, OnSuccess, status.Error));
    }

    private void OnSuccess(string json)
    {
        ReportResponse response = JsonUtility.FromJson<ReportResponse>(json);
        status.Success($"report sent, server id {response.id}");
    }
}
