using TMPro;
using UnityEngine;

public class InGameUIManager : Singleton<GameManager>
{
   [SerializeField] private TMP_Text _timer;

   protected override void Awake()
   {
      base.Awake();
      _timer.text = "00";
   }
   
   public void ChangeTimeText(float value)
   {
      _timer.text = value.ToString("00.00");
   }
}
