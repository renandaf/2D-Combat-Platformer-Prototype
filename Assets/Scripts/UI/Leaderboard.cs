using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class Leaderboard : MonoBehaviour
{
    private List<TimeModel> _list = new List<TimeModel>();

    [SerializeField] private GameObject _inputPanel;
    [SerializeField] private GameObject _canvasPanel;
    [SerializeField] private DataHandler _handler;
    [SerializeField] private GameObject _loading;
    [SerializeField] private GameObject _content;
    [SerializeField] private GameObject _scrollBar;
    [SerializeField] private GameObject _noData;
    
    [SerializeField] private GameObject _timePanel;
    
    [SerializeField] private Button _refreshButton;
    [SerializeField] private Button _restartButton;
    
    private bool isGetScoreRunning;

    private void Awake()
    {
        _handler.OnDataReceived += SetLeaderboard;
    }
    private void Start()
    {
        _refreshButton.onClick.AddListener(GetScores);
        _restartButton.onClick.AddListener(Restart);
    }

    private void OnEnable()
    {
        _handler.OnDataReceived += SetLeaderboard;
    }

    private void OnDisable()
    {
        _handler.OnDataReceived -= SetLeaderboard;
    }

    private void SetLeaderboard()
    {
        if (isGetScoreRunning)
        {
            _loading.SetActive(false);
            _list = _handler.GetList();
            if (_list.Count > 0)
            {
                int index = 1;
                foreach (TimeModel item in _list)
                {
                    GameObject a = Instantiate(_timePanel, _content.transform);
                    TimePanel t = a.GetComponent<TimePanel>();
                    t.SetData(index, item.Name, item.Time);
                    index++;
                }
            }
            else
            {
                _noData.SetActive(true);
            }
            isGetScoreRunning = false;
        }
    }

    public void GetScores()
    {
        isGetScoreRunning = true;
        _noData.SetActive(false);
        foreach (Transform child in _content.transform)
        {
            Destroy(child.gameObject);
        }
        
        _list.Clear();
        _loading.SetActive(true);
        _handler.GetScore();
    }

    public void Restart()
    {
        GameManager.Instance.Restart();
        gameObject.SetActive(false);
        _inputPanel.SetActive(true);
        _canvasPanel.SetActive(false);
    }
}
