using System;
using System.Collections.Generic;
using MEC;
using UnityEngine;
using UnityEngine.Networking;

public class DataHandler : MonoBehaviour
{
    private readonly string GetTopUrl = "https://leaderboard-api-two-phi.vercel.app/api/time/top";
    private readonly string PostUrl = "https://leaderboard-api-two-phi.vercel.app/api/time";
    
    private List<TimeModel> _listTime = new List<TimeModel>();
    
    public event Action OnDataReceived = delegate { };
    
    public event Action<bool, string> OnDataPosted = delegate { };

    private void ParseScoreData(string data)
    {
        _listTime.Clear();
        _listTime = TimeModel.FromJson(data);
        OnDataReceived.Invoke();
    }

    private void DataSent(bool isSuccess,string message)
    {
        OnDataPosted.Invoke(isSuccess, message);
    }

    public void GetScore()
    {
        Timing.RunCoroutine(WebRequest.GetRequestCoroutine(GetTopUrl, Debug.Log, ParseScoreData));
    }
    
    public void PostScore(TimeBody body)
    {
        Timing.RunCoroutine(WebRequest.PostRequestCoroutine(PostUrl, body, DataSent));
    }

    public List<TimeModel> GetList()
    {
        return _listTime;
    }
}


