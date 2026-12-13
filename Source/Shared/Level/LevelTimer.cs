using System;
using System.Timers;


namespace Lost.Shared.Level;

public class LevelTimer
{
    private const int Tick = 1;
    private DateTime _startTime, _endTime;
    private TimeSpan _time;

    private Timer _timer;
    private readonly object _sync = new object();

    /// <summary>
    /// Creates and starts a level countdown with the given number of seconds.
    /// </summary>
    /// <param name="seconds">The initial number of seconds in the countdown.</param>
    public LevelTimer(int seconds)
    {
        Initialize(seconds);
    }

    private void Initialize(int seconds)
    {
        SetTimer();
        TimeUp = false;
        _startTime = DateTime.Now;
        _endTime = _startTime.AddSeconds(seconds);
        _time = _endTime - _startTime;

        Start();
    }


    /// <summary>
    ///     Set the timer to update the speed
    /// </summary>
    private void SetTimer()
    {
        _timer = new Timer();
        _timer.Elapsed += Timer_Tick;
        _timer.Interval = Tick * 1000;
    }

    /// <summary>
    /// Starts or resumes the countdown timer.
    /// </summary>
    public void Start()
    {
        _timer.Start();
    }

    /// <summary>
    /// Stops the countdown without changing the remaining time.
    /// </summary>
    public void Stop()
    {
        lock (_sync)
        {
            _timer.Stop();
        }
    }

    /// <summary>
    /// Clears the expired flag and restarts ticking without restoring the remaining time.
    /// </summary>
    public void Reset()
    {
        TimeUp = false;
        Stop();
        SetTimer();
        Start();
    }

    /// <summary>
    /// Adds or subtracts time, stopping the countdown if the result reaches zero.
    /// </summary>
    /// <param name="s">The amount to add, with a negative value removing time.</param>
    public void Add(TimeSpan s)
    {
        lock (_sync)
        {
            _time = _time.Add(s);
            if (_time <= TimeSpan.Zero)
            {
                _time = TimeSpan.Zero;
                TimeUp = true;
                Stop();
            }
        }
    }

    /// <summary>
    /// Returns the remaining level time.
    /// </summary>
    /// <returns>The current remaining countdown time.</returns>
    public TimeSpan GetTime()
    {
        lock (_sync)
        {
            return _time;
        }
    }

    /// <summary>
    /// Returns the remaining time formatted as minutes and seconds.
    /// </summary>
    /// <returns>The remaining time in mm:ss format.</returns>
    public string GetTimeString()
    {
        var time = GetTime();
        return String.Format("{0}:{1}", time.ToString("mm"), time.ToString("ss"));
    }

    public bool TimeUp { get; set; }

    /// <summary>
    /// Checks whether the countdown timer is running.
    /// </summary>
    /// <returns>True while the timer is enabled, otherwise false.</returns>
    public bool IsStarted()
    {
        return _timer.Enabled;
    }

    #region Timer event

    private void Timer_Tick(object sender, EventArgs e)
    {
        lock (_sync)
        {
            if (_timer.Enabled)
            {
                Add(TimeSpan.FromSeconds(-Tick));
            }
        }
    }
    #endregion
}
