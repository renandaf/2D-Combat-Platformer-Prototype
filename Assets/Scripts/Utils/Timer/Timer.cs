using UnityEngine.Events;

public abstract class Timer
{
    protected float initialTime;

    protected float CurrentTime { get; set; }

    public bool IsRunning { get; protected set; }

    public float Progress => CurrentTime / initialTime;

    public event UnityAction OnTimerStart = delegate { };

    public event UnityAction OnTimerStop = delegate { };

    protected Timer(float value)
    {
        initialTime = value;
        IsRunning = false;
    }

    public void StartTimer()
    {
        CurrentTime = initialTime;
        if (!IsRunning) {
            IsRunning = true;
            OnTimerStart.Invoke();
        }
    }

    public void StopTimer()
    {
        if (IsRunning)
        {
            IsRunning = false;
            OnTimerStop.Invoke();
        }
    }

    public void Resume() => IsRunning = true;
    public void Pause() => IsRunning = false;
    public float GetCurrentTime() => CurrentTime;

    public abstract void Tick(float deltaTime);
}

public class CountDownTimer : Timer
{
    public CountDownTimer(float value) : base(value)
    {
    }

    public override void Tick(float deltaTime)
    {
        if (IsRunning)
        {
            CurrentTime -= deltaTime;

            if (CurrentTime <= 0)
            {
                StopTimer();
                CurrentTime = 0;
            }
        }
    }

    public bool IsFinished => CurrentTime <= 0;
    public void Reset() => CurrentTime = initialTime;
    public void SetNewTimer(float value) {
        initialTime = value;
        Reset();
    }
}

public class StopWatchTimer : Timer
{
    public StopWatchTimer(float value) : base(0)
    {
    }

    public override void Tick(float deltaTime)
    {
        if (IsRunning)
        {
            CurrentTime += deltaTime;
        }
    }

    public void Reset() => CurrentTime = 0;
}
