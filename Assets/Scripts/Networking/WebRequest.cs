using System;
using System.Collections;
using System.Collections.Generic;
using System.Text;
using MEC;
using Newtonsoft.Json;
using UnityEngine;
using UnityEngine.Networking;

public enum RequestType
{
    GET,
    POST,
    PUT,
    DELETE
}

public static class WebRequest
{
    public static IEnumerator<float> GetRequestCoroutine(string url,Action<string> onError, Action<string> onSuccess)
    {
        using (UnityWebRequest webRequest = CreateRequest(url, RequestType.GET))
        {
            yield return Timing.WaitUntilDone(webRequest.SendWebRequest());
            
            if (webRequest.result == UnityWebRequest.Result.ConnectionError || 
                webRequest.result == UnityWebRequest.Result.ProtocolError)
            {
                onError(webRequest.downloadHandler.text);
            }
            else
            {
                onSuccess(webRequest.downloadHandler.text);
            }
        }
    }
    
    public static IEnumerator<float> PostRequestCoroutine(string url, TimeBody dataBody,Action< bool,string> onDatasent)
    {
        using (UnityWebRequest webRequest = CreateRequest(url, RequestType.POST, dataBody))
        {
            yield return Timing.WaitUntilDone(webRequest.SendWebRequest());
            if (webRequest.result == UnityWebRequest.Result.ConnectionError || 
                webRequest.result == UnityWebRequest.Result.ProtocolError)
            {
                onDatasent(false,webRequest.downloadHandler.text);
            }
            else
            {
                onDatasent(true, webRequest.downloadHandler.text);
            }
        }
    }

    private static UnityWebRequest CreateRequest(string url, RequestType type, object dataBody = null)
    {
        UnityWebRequest request = new  UnityWebRequest(url, type.ToString());

        if (dataBody != null)
        {
            var body = Encoding.UTF8.GetBytes(JsonConvert.SerializeObject(dataBody));
            request.uploadHandler = new UploadHandlerRaw(body);
        }
        
        request.downloadHandler = new DownloadHandlerBuffer();
        request.SetRequestHeader("Content-Type", "application/json");

        return request;
    }
}
