using System;
using System.Collections;
using UnityEngine.Networking;

public static class ApiClient
{
    private const int TimeoutSeconds = 10;

    public static IEnumerator Get(string url, Action<string> onSuccess, Action<string> onError)
    {
        using (UnityWebRequest request = UnityWebRequest.Get(url))
        {
            request.timeout = TimeoutSeconds;
            yield return request.SendWebRequest();
            Complete(request, onSuccess, onError);
        }
    }

    public static IEnumerator PostJson(string url, string json, Action<string> onSuccess, Action<string> onError)
    {
        using (UnityWebRequest request = UnityWebRequest.Post(url, json, "application/json"))
        {
            request.timeout = TimeoutSeconds;
            yield return request.SendWebRequest();
            Complete(request, onSuccess, onError);
        }
    }

    private static void Complete(UnityWebRequest request, Action<string> onSuccess, Action<string> onError)
    {
        if (request.result == UnityWebRequest.Result.Success)
            onSuccess?.Invoke(request.downloadHandler.text);
        else
            onError?.Invoke($"{request.responseCode} {request.error}");
    }
}
