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
            if (!SharedTimer.Enabled)
            {
                SharedTimer.Start();
            }
        }
    }

    public static void Cancel(Control owner, object key)
    {
        if (owner == null) throw new ArgumentNullException(nameof(owner));
        if (key == null) throw new ArgumentNullException(nameof(key));

        lock (SyncRoot)
        {
            Entries.RemoveAll(e => ReferenceEquals(e.Owner, owner) && Equals(e.Key, key));
            if (Entries.Count == 0) SharedTimer.Stop();
        }
    }

    public static void CancelAll(Control owner)
    {
        if (owner == null) throw new ArgumentNullException(nameof(owner));

        lock (SyncRoot)
        {
            Entries.RemoveAll(e => ReferenceEquals(e.Owner, owner));
            if (Entries.Count == 0) SharedTimer.Stop();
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
        AnimationEntry[] snapshot;
        lock (SyncRoot)
        {
            if (Entries.Count == 0)
            {
                SharedTimer.Stop();
                return;
            }
            snapshot = Entries.ToArray();
        }

        var completed = new List<AnimationEntry>();
        foreach (var entry in snapshot)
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

        if (completed.Count > 0)
        {
            lock (SyncRoot)
            {
                for (int i = 0; i < completed.Count; i++)
                {
                    Entries.Remove(completed[i]);
                }
                if (Entries.Count == 0) SharedTimer.Stop();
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
}
