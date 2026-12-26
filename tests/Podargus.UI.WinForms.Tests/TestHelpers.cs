using System;
using System.Diagnostics;
using System.Reflection;
using System.Threading;
using System.Windows.Forms;

namespace Podargus.UI.WinForms.Tests;

internal static class StaTest
{
    public static void Run(Action action, int timeoutMs = 30000)
    {
        Exception? failure = null;
        var thread = new Thread(() =>
        {
            try
            {
                action();
            }
            catch (Exception ex)
            {
                failure = ex;
            }
        });
        thread.SetApartmentState(ApartmentState.STA);
        thread.Start();
        if (!thread.Join(timeoutMs))
            throw new TimeoutException("STA test did not complete in time.");
        if (failure != null)
            System.Runtime.ExceptionServices.ExceptionDispatchInfo.Capture(failure).Throw();
    }

    public static void Pump(int milliseconds = 50)
    {
        var sw = Stopwatch.StartNew();
        while (sw.ElapsedMilliseconds < milliseconds)
        {
            Application.DoEvents();
            Thread.Sleep(5);
        }
    }

    public static void WaitUntil(Func<bool> condition, int timeoutMs = 5000)
    {
        var sw = Stopwatch.StartNew();
        while (sw.ElapsedMilliseconds < timeoutMs)
        {
            Application.DoEvents();
            if (condition()) return;
            Thread.Sleep(10);
        }
        Application.DoEvents();
        if (!condition()) throw new TimeoutException("Condition not met within timeout.");
    }

    public static object? GetField(object instance, string name)
    {
        Type type = instance is Type t ? t : instance.GetType();
        var field = type.GetField(name, BindingFlags.Instance | BindingFlags.Static | BindingFlags.NonPublic)
            ?? throw new InvalidOperationException($"Field {name} not found on {type.Name}");
        return field.GetValue(instance is Type ? null : instance);
    }

    public static void SetField(object instance, string name, object? value)
    {
        var field = instance.GetType().GetField(name, BindingFlags.Instance | BindingFlags.NonPublic | BindingFlags.Public)
            ?? throw new InvalidOperationException($"Field {name} not found on {instance.GetType().Name}");
        field.SetValue(instance, value);
    }

    public static void Invoke(object instance, string method, params object[] args)
    {
        var mi = instance.GetType().GetMethod(method, BindingFlags.Instance | BindingFlags.NonPublic | BindingFlags.Public)
            ?? throw new InvalidOperationException($"Method {method} not found on {instance.GetType().Name}");
        try
        {
            mi.Invoke(instance, args);
        }
        catch (TargetInvocationException ex) when (ex.InnerException != null)
        {
            System.Runtime.ExceptionServices.ExceptionDispatchInfo.Capture(ex.InnerException).Throw();
        }
    }

    public static T Invoke<T>(object instance, string method, params object[] args)
    {
        var mi = instance.GetType().GetMethod(method, BindingFlags.Instance | BindingFlags.NonPublic | BindingFlags.Public)
            ?? throw new InvalidOperationException($"Method {method} not found on {instance.GetType().Name}");
        try
        {
            return (T)mi.Invoke(instance, args)!;
        }
        catch (TargetInvocationException ex) when (ex.InnerException != null)
        {
            System.Runtime.ExceptionServices.ExceptionDispatchInfo.Capture(ex.InnerException).Throw();
            throw;
        }
    }
}
