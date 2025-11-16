using System;
using System.Collections;
using System.Collections.Generic;
using MEC;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class InputPlayerData : MonoBehaviour
{
    [SerializeField] private DataHandler _handler;
    [SerializeField] private TMP_InputField _inputField;
    [SerializeField] private Button _enterButton;
    [SerializeField] private Button _skipButton;
    [SerializeField] private Leaderboard _leaderboardPanel;
    
    [SerializeField] private TMP_Text _errorMessage;
    [SerializeField] private TMP_Text _playerTime;
    [SerializeField] private GameObject _loadingMessage;

    private void OnEnable()
    {
        _playerTime.text = GameManager.Instance.GetTime().ToString("00.00");
        _handler.OnDataPosted += CheckMessage;
    }

    private void OnDisable()
    {
        _handler.OnDataPosted -= CheckMessage;
    }
    
    private void Start()
    {
       _enterButton.onClick.AddListener(OnEnterClick);
       _skipButton.onClick.AddListener( OnSuccess);
    }

    public void OnEnterClick()
    {
        var dataBody = new TimeBody
        {
            name = _inputField.text, 
            time = GameManager.Instance.GetTime()
        };
        _handler.PostScore(dataBody);
        _enterButton.gameObject.SetActive(false);
        _loadingMessage.SetActive(true);
        _skipButton.enabled = false;
    }

    private void CheckMessage(bool isSuccess, string message)
    {
        _skipButton.enabled = true;
        if (isSuccess)
        {
            OnSuccess();
        }
        else
        {
            OnFail(message);
        }
    }
    private void OnFail(string message)
    {

        Timing.RunCoroutine(DisplayError(message));
        _enterButton.gameObject.SetActive(true);
        _loadingMessage.SetActive(false);
    }
    private void OnSuccess()
    {
        
        _leaderboardPanel.GetScores();
        _leaderboardPanel.gameObject.SetActive(true);
        gameObject.SetActive(false);
    }

    private IEnumerator<float> DisplayError(string message)
    {
        _errorMessage.text = message;
        _errorMessage.gameObject.SetActive(true);
        yield return Timing.WaitForSeconds(5f);
        _errorMessage.gameObject.SetActive(false);
    }
}
