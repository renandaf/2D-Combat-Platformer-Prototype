using System;
using System.Collections;
using System.Collections.Generic;
using MEC;
using UnityEngine;

public class ScoreManager : MonoBehaviour
{
    [SerializeField] private float _timeInterval;
    [SerializeField] private float _countInterval;
    
    [SerializeField] private float _scorePerTime;
    [SerializeField] private float _dashScoreDeduction;
    [SerializeField] private float _jumpScoreDeduction;
    [SerializeField] private float _scorePerCoin;
    
    private float _currentScore;

    private float _tempScore;
    private bool _isCounting;
    
    private float _timer;
    
    private float _dashCount;
    private float _timeCount;
    private float _jumpCount;
    private float _coinCount;

    private void Start()
    {
        _timeCount = 6;
        _tempScore = _timeCount/_timeInterval * _scorePerTime;
        _timer = 0;
        Timing.RunCoroutine(CountTimeScore());
    }

    private IEnumerator<float> CountTimeScore()
    {
        int steps = Mathf.FloorToInt(5 / 0.01f);
        float increment = _tempScore / steps;
        
        while (_timer <= 5)
        {
            _currentScore += increment;
            _timer += 0.01f;
            yield return Timing.WaitForSeconds(0.01f);
        }
    }
    
    private IEnumerator<float> CountDashPoint()
    {
        while (_dashCount > 0)
        {
            _currentScore -= _dashScoreDeduction;
            _dashCount -= 1;
            yield return Timing.WaitForSeconds(0.2f);
        }
    }
    
    private IEnumerator<float> CountJumpPoint()
    {
        while (_jumpCount > 0)
        {
            _currentScore -= _jumpScoreDeduction;
            _jumpCount -= 1;
            yield return Timing.WaitForSeconds(0.3f);
        }
    }
    
    private IEnumerator<float> CountCointPoint()
    {
        while (_coinCount > 0)
        {
            _currentScore += _scorePerCoin;
            _coinCount -= 1;
            yield return Timing.WaitForSeconds(0.3f);
        }
    }

    public void StartCounting()
    {
        Timing.RunCoroutine(CountDashPoint());
    }
    
    
    public float GetCurrentScore()
    {
        return _currentScore;
    }
}
