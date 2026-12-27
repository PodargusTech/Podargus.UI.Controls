using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Windows.Forms;

namespace Podargus.UI.WinForms.Core.Animation;

/// <summary>
/// Single UI-thread animation ticker shared by all Podargus controls.
/// Entries are owner-bound and automatically cancelled when a control is disposed.
/// </summary>
public static class AnimationScheduler
{
    private const int TimerIntervalMs = 16;
    private static readonly object SyncRoot = new object();
    private static readonly List<AnimationEntry> Entries = new List<AnimationEntry>();
    private static readonly List<TickerEntry> Tickers = new List<TickerEntry>();
    private static readonly Stopwatch Clock = Stopwatch.StartNew();
    private static readonly Timer SharedTimer = CreateTimer();

    public static void Animate(
        Control owner,
        object key,
        float from,
        float to,
        TimeSpan duration,
        Action<float> onUpdate,
        Action? onCompleted = null)
    {
        if (owner == null) throw new ArgumentNullException(nameof(owner));
        if (key == null) throw new ArgumentNullException(nameof(key));
        if (onUpdate == null) throw new ArgumentNullException(nameof(onUpdate));

        if (owner.IsDisposed) return;

        Cancel(owner, key);

        if (duration <= TimeSpan.Zero || Math.Abs(to - from) < 0.0001f)
        {
            onUpdate(to);
            onCompleted?.Invoke();
            return;
        }

        var entry = new AnimationEntry(owner, key, from, to, duration, onUpdate, onCompleted);
        lock (SyncRoot)
        {
            Entries.Add(entry);
            StartTimerIfNeeded();
        }
    }

    public static void Cancel(Control owner, object key)
    {
        if (owner == null) throw new ArgumentNullException(nameof(owner));
        if (key == null) throw new ArgumentNullException(nameof(key));

        lock (SyncRoot)
        {
            Entries.RemoveAll(e => ReferenceEquals(e.Owner, owner) && Equals(e.Key, key));
            StopTimerIfIdle();
        }
    }

    public static void CancelAll(Control owner)
    {
        if (owner == null) throw new ArgumentNullException(nameof(owner));

        lock (SyncRoot)
        {
            Entries.RemoveAll(e => ReferenceEquals(e.Owner, owner));
            Tickers.RemoveAll(e => ReferenceEquals(e.Owner, owner));
            StopTimerIfIdle();
        }
    }

    public static void StartTicker(Control owner, object key, Action<TimeSpan> onTick)
    {
        if (owner == null) throw new ArgumentNullException(nameof(owner));
        if (key == null) throw new ArgumentNullException(nameof(key));
        if (onTick == null) throw new ArgumentNullException(nameof(onTick));

        if (owner.IsDisposed) return;

        lock (SyncRoot)
        {
            Tickers.RemoveAll(e => ReferenceEquals(e.Owner, owner) && Equals(e.Key, key));
            Tickers.Add(new TickerEntry(owner, key, onTick, Clock.Elapsed));
            StartTimerIfNeeded();
        }
    }

    public static void StopTicker(Control owner, object key)
    {
        if (owner == null) throw new ArgumentNullException(nameof(owner));
        if (key == null) throw new ArgumentNullException(nameof(key));

        lock (SyncRoot)
        {
            Tickers.RemoveAll(e => ReferenceEquals(e.Owner, owner) && Equals(e.Key, key));
            StopTimerIfIdle();
        }
    }

    public static bool IsAnimating(Control owner, object key)
    {
        if (owner == null) throw new ArgumentNullException(nameof(owner));
        if (key == null) throw new ArgumentNullException(nameof(key));

        lock (SyncRoot)
        {
            return Entries.Exists(e => ReferenceEquals(e.Owner, owner) && Equals(e.Key, key))
                || Tickers.Exists(e => ReferenceEquals(e.Owner, owner) && Equals(e.Key, key));
        }
    }

    public static bool IsAnimating(Control owner)
    {
        if (owner == null) throw new ArgumentNullException(nameof(owner));

        lock (SyncRoot)
        {
            return Entries.Exists(e => ReferenceEquals(e.Owner, owner))
                || Tickers.Exists(e => ReferenceEquals(e.Owner, owner));
        }
    }

    private static void StartTimerIfNeeded()
    {
        if (!SharedTimer.Enabled)
        {
            SharedTimer.Start();
        }
    }

    private static void StopTimerIfIdle()
    {
        if (Entries.Count == 0 && Tickers.Count == 0)
        {
            SharedTimer.Stop();
        }
    }

    private static Timer CreateTimer()
    {
        var timer = new Timer { Interval = TimerIntervalMs };
        timer.Tick += OnTick;
        return timer;
    }

    private static void OnTick(object? sender, EventArgs e)
    {
        AnimationEntry[] animationSnapshot;
        TickerEntry[] tickerSnapshot;
        lock (SyncRoot)
        {
            if (Entries.Count == 0 && Tickers.Count == 0)
            {
                SharedTimer.Stop();
                return;
            }
            animationSnapshot = Entries.ToArray();
            tickerSnapshot = Tickers.ToArray();
        }

        var completed = new List<AnimationEntry>();
        foreach (var entry in animationSnapshot)
        {
            if (entry.Owner.IsDisposed)
            {
                completed.Add(entry);
                continue;
            }

            double progress = entry.Stopwatch.Elapsed.TotalMilliseconds / entry.Duration.TotalMilliseconds;
            if (progress >= 1.0)
            {
                entry.OnUpdate(entry.To);
                completed.Add(entry);
            }
            else
            {
                float eased = 1f - (float)Math.Pow(1.0 - progress, 3.0);
                entry.OnUpdate(entry.From + (entry.To - entry.From) * eased);
            }
        }

        var staleTickers = new List<TickerEntry>();
        double nowMs = Clock.Elapsed.TotalMilliseconds;
        foreach (var ticker in tickerSnapshot)
        {
            if (ticker.Owner.IsDisposed)
            {
                staleTickers.Add(ticker);
                continue;
            }

            double deltaMs = nowMs - ticker.LastElapsedMs;
            ticker.LastElapsedMs = nowMs;
            if (deltaMs > 0)
            {
                ticker.OnTick(TimeSpan.FromMilliseconds(deltaMs));
            }

            if (ticker.Owner.IsDisposed)
            {
                staleTickers.Add(ticker);
            }
        }

        if (completed.Count > 0 || staleTickers.Count > 0)
        {
            lock (SyncRoot)
            {
                for (int i = 0; i < completed.Count; i++)
                {
                    Entries.Remove(completed[i]);
                }
                for (int i = 0; i < staleTickers.Count; i++)
                {
                    Tickers.Remove(staleTickers[i]);
                }
                StopTimerIfIdle();
            }

            for (int i = 0; i < completed.Count; i++)
            {
                completed[i].NotifyCompleted();
            }
        }
    }

    private sealed class AnimationEntry
    {
        private readonly Action? _onCompleted;

        public AnimationEntry(
            Control owner,
            object key,
            float from,
            float to,
            TimeSpan duration,
            Action<float> onUpdate,
            Action? onCompleted)
        {
            Owner = owner;
            Key = key;
            From = from;
            To = to;
            Duration = duration;
            OnUpdate = onUpdate;
            _onCompleted = onCompleted;
            Stopwatch = Stopwatch.StartNew();
        }

        public Control Owner { get; }

        public object Key { get; }

        public float From { get; }

        public float To { get; }

        public TimeSpan Duration { get; }

        public Action<float> OnUpdate { get; }

        public Stopwatch Stopwatch { get; }

        public void NotifyCompleted()
        {
            _onCompleted?.Invoke();
        }
    }

    private sealed class TickerEntry
    {
        public TickerEntry(Control owner, object key, Action<TimeSpan> onTick, TimeSpan startedAt)
        {
            Owner = owner;
            Key = key;
            OnTick = onTick;
            LastElapsedMs = startedAt.TotalMilliseconds;
        }

        public Control Owner { get; }

        public object Key { get; }

        public Action<TimeSpan> OnTick { get; }

        public double LastElapsedMs { get; set; }
    }
}
