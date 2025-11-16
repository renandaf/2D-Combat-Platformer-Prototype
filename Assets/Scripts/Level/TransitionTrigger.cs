using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public enum TransitionType
{
    LeftEqualsNext,
    RightEqualsNext,
    UpEqualsNext,
    DownEqualsNext,
}

public class TransitionTrigger : MonoBehaviour
{
    [SerializeField] private TransitionType _transitionType;
    private BoxCollider2D _collider2D;
    private bool _isDisable;

    private void Awake()
    {
       _collider2D = GetComponent<BoxCollider2D>();
    }

    private void OnTriggerExit2D(Collider2D other)
    {
        if (other.transform.parent.gameObject.TryGetComponent(out PlayerCollision player) && !_isDisable)
        {
            switch (_transitionType)
            {
                case TransitionType.LeftEqualsNext:
                    if (player.Rigidbody.velocity.x > 0)
                    {
                        SceneSwapManager.Instance.NextScene();
                    }
                    break;
                case TransitionType.RightEqualsNext:
                    if (player.Rigidbody.velocity.x < 0)
                    {
                        SceneSwapManager.Instance.NextScene();
                    }
                    break;
                case TransitionType.UpEqualsNext:
                    if (player.Rigidbody.velocity.y > 0)
                    {
                        SceneSwapManager.Instance.NextScene();
                    }
                    break;
                case TransitionType.DownEqualsNext:
                    if (player.Rigidbody.velocity.y < 0)
                    {
                        SceneSwapManager.Instance.NextScene();
                    }
                    break;
            }
            _collider2D.isTrigger = false;
            _isDisable = true;
        }
    }
}
