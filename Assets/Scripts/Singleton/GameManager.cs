using UnityEngine;
using UnityEngine.SceneManagement;

public class GameManager : Singleton<GameManager>
{
    private PlayerMovement _playerMovement;
    private InGameUIManager _inGameUIManager;

    private float _currentScore;
    
    private Checkpoint _activeCheckpoint;
    
    private Timer _timer;

    private Vector2 _initialPosition;

    protected override void Awake()
    {
        base.Awake();
        _playerMovement = FindAnyObjectByType<PlayerMovement>();
        _inGameUIManager = FindAnyObjectByType<InGameUIManager>();
        _timer = new StopWatchTimer(0);
    }

    private void Start()
    {
        _timer.StartTimer();
        _initialPosition = _playerMovement.transform.position;
    }

    private void Update()
    {
        DisplayTimer();
    }

    private void DisplayTimer()
    {
        _timer.Tick(Time.deltaTime);
        _inGameUIManager.ChangeTimeText(_timer.GetCurrentTime());
    }
    
    public void TransferPlayer()
    {
        if (_activeCheckpoint != null)
        {
            _playerMovement.gameObject.transform.position = _activeCheckpoint.Position;
        }
        else
        {
            _playerMovement.gameObject.transform.position = _initialPosition;
        }
    }

    public void SetActiveCheckpoint(Checkpoint checkpoint)
    {
        if (_activeCheckpoint != null) _activeCheckpoint.SetActive(false);
        _activeCheckpoint = checkpoint;
        if (_activeCheckpoint != null) _activeCheckpoint.SetActive(true);
    }

    public float GetTime()
    {
        return _timer.GetCurrentTime();
    }

    public void Finish()
    {
        _timer.StopTimer();
        _playerMovement.enabled = false;
    }

    public void Restart()
    {
        SceneSwapManager.Instance.Reset();
        _activeCheckpoint = null;
        TransferPlayer();
        _timer.StartTimer();
       _playerMovement.enabled = true;
    }
}
