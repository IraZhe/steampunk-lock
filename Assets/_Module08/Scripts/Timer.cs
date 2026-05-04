using System.Collections;
using UnityEngine;
using UnityEngine.Events;

public class Timer : MonoBehaviour
{
    [SerializeField] private TimerView _view;
    [SerializeField] private float _timeLimit = 10f;
    [SerializeField] private float _countdownInterval = 1.0f;
    [SerializeField] private UnityEvent _timerFinished;

    private Coroutine _coroutine;
    private float _remainingTime;

    public bool IsTimerRunning => _coroutine != null;

    public void Stop()
    {
        if (IsTimerRunning)
        {
            StopCoroutine(_coroutine);
            _coroutine = null;
        }
        _remainingTime = _timeLimit;
        _view.Display(_timeLimit, _timeLimit);
    }

    public void Restart()
    {
        Stop();
        _coroutine = StartCoroutine(CountdownTime());
    }

    private IEnumerator CountdownTime()
    {
        _remainingTime = _timeLimit;
        WaitForSeconds wait = new WaitForSeconds(_countdownInterval);

        while (_remainingTime > 0)
        {
            yield return wait;
            _remainingTime = Mathf.Max(_remainingTime - _countdownInterval, 0f);
            _view.Display(_timeLimit, _remainingTime);
        }

        _coroutine = null;
        _timerFinished.Invoke();
    }
}