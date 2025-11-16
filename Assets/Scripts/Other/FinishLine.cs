using UnityEngine;

public class FinishLine : MonoBehaviour
{
    [SerializeField] private GameObject _lastPanel;
    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.transform.parent.gameObject.TryGetComponent(out PlayerCollision player))
        {
            _lastPanel.SetActive(true);
           GameManager.Instance.Finish();
        }
    }
}
