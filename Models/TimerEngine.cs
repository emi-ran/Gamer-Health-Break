using System;
using System.Timers;

namespace twenty.Models
{
    public enum TimerMode
    {
        Paused,
        Play,
        Break,
        Snoozed
    }

    public class TimerEngine
    {
        private readonly System.Timers.Timer _timer;
        private TimerMode _currentMode = TimerMode.Paused;
        private int _timeLeft;
        private int _totalPhaseSeconds;
        private bool _timerActive;
        private int _snoozeCount;
        private AppSettings _settings;
        private TimerMode _pausedFromMode = TimerMode.Play;

        public event Action<int, int>? Tick;
        public event Action<TimerMode>? StateChanged;
        public event Action? BreakDue;

        public TimerMode CurrentMode
        {
            get => _currentMode;
            private set
            {
                if (_currentMode != value)
                {
                    _currentMode = value;
                    StateChanged?.Invoke(_currentMode);
                }
            }
        }

        public int TimeLeft
        {
            get => _timeLeft;
            private set => _timeLeft = value;
        }

        public int TotalPhaseSeconds => _totalPhaseSeconds;
        public bool TimerActive => _timerActive;
        public int SnoozeCount => _snoozeCount;

        public TimerEngine(AppSettings settings)
        {
            _settings = settings;
            _timer = new System.Timers.Timer(1000);
            _timer.Elapsed += OnTimerElapsed;
            Reset();
        }

        public void UpdateSettings(AppSettings settings)
        {
            _settings = settings;
            if (CurrentMode == TimerMode.Paused || CurrentMode == TimerMode.Play)
            {
                Reset();
            }
        }

        public void Start()
        {
            _timerActive = true;
            _timer.Start();
            if (CurrentMode == TimerMode.Paused)
            {
                CurrentMode = _pausedFromMode;
            }
            else
            {
                StateChanged?.Invoke(CurrentMode);
            }
        }

        public void Pause()
        {
            _timerActive = false;
            _timer.Stop();
            _pausedFromMode = CurrentMode;
            CurrentMode = TimerMode.Paused;
        }

        public void Reset()
        {
            _timerActive = false;
            _timer.Stop();
            _pausedFromMode = TimerMode.Play;
            _totalPhaseSeconds = (int)(_settings.PlayDurationMinutes * 60);
            _timeLeft = _totalPhaseSeconds;
            _snoozeCount = 0;
            CurrentMode = TimerMode.Paused;
            Tick?.Invoke(_timeLeft, _totalPhaseSeconds);
        }

        public void Snooze()
        {
            if (_snoozeCount >= _settings.MaxSnoozes)
            {
                StartBreak();
                return;
            }

            _snoozeCount++;
            _totalPhaseSeconds = (int)(_settings.SnoozeDurationMinutes * 60);
            _timeLeft = _totalPhaseSeconds;
            _timerActive = true;
            _timer.Start();
            CurrentMode = TimerMode.Snoozed;
        }

        public void StartBreak()
        {
            _totalPhaseSeconds = _settings.BreakDurationSeconds;
            _timeLeft = _totalPhaseSeconds;
            _timerActive = true;
            _timer.Start();
            CurrentMode = TimerMode.Break;
        }

        public void SkipBreak()
        {
            _snoozeCount = 0;
            _totalPhaseSeconds = (int)(_settings.PlayDurationMinutes * 60);
            _timeLeft = _totalPhaseSeconds;
            _timerActive = true;
            _timer.Start();
            CurrentMode = TimerMode.Play;
        }

        public void DoneBreak()
        {
            _snoozeCount = 0;
            _totalPhaseSeconds = (int)(_settings.PlayDurationMinutes * 60);
            _timeLeft = _totalPhaseSeconds;
            _timerActive = true;
            _timer.Start();
            CurrentMode = TimerMode.Play;
        }

        private void OnTimerElapsed(object? sender, ElapsedEventArgs e)
        {
            if (!_timerActive) return;

            if (_timeLeft <= 1)
            {
                _timeLeft = 0;
                Tick?.Invoke(_timeLeft, _totalPhaseSeconds);

                if (CurrentMode == TimerMode.Play || CurrentMode == TimerMode.Snoozed)
                {
                    _timerActive = false;
                    _timer.Stop();
                    StateChanged?.Invoke(CurrentMode);
                    BreakDue?.Invoke();
                }
                else if (CurrentMode == TimerMode.Break)
                {
                    SkipBreak();
                }
            }
            else
            {
                _timeLeft--;
                Tick?.Invoke(_timeLeft, _totalPhaseSeconds);
            }
        }
    }
}
