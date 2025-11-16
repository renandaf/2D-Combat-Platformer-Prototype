using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;

public class TimePanel : MonoBehaviour
{
    [SerializeField] private TMP_Text _ranking;
    [SerializeField] private TMP_Text _playerName;
    [SerializeField] private TMP_Text _playerTime;

    public void SetData(int ranking, string name, float time)
    {
        _ranking.text = ranking.ToString();
        _playerName.text = name;
        _playerTime.text = time.ToString("00.00");
    }
}
