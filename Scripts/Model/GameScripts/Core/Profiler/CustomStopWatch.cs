using ETModel;
using System.Collections.Generic;
using System.Diagnostics;
using UnityEngine;

public static class CustomStopWatch
{
    private static Queue<Stopwatch> _pool = new Queue<Stopwatch>();
    private static Dictionary<string, Stopwatch> _watchDic = new Dictionary<string, Stopwatch>();
    private static Stopwatch _globalWatch;
    private const int LogThreshold = 10;
    private static Stopwatch GlobalWatch
    {
        get
        {
            if (_globalWatch == null)
            {
                _globalWatch = new Stopwatch();
            }
            return _globalWatch;
        }
    }

    [Conditional("CustomProfiler")]
    public static void Start()
    {
        GlobalWatch.Restart();
    }

    [Conditional("CustomProfiler")]
    public static void Stop(string hint)
    {
        GlobalWatch.Stop();
        LogWatch(GlobalWatch, hint);
    }

    [Conditional("CustomProfiler")]
    public static void Sample(string hint)
    {
        Stop(hint);
        Start();
    }

    [Conditional("CustomProfiler")]
    public static void PairStart(string key)
    {
        if (_watchDic.ContainsKey(key))
        {
            Log.Error("计时器重复开始：" + key);
        }
        else
        {
            Stopwatch watch = Obtain();
            _watchDic.Add(key, watch);
            watch.Start();
        }
    }

    [Conditional("CustomProfiler")]
    public static void PairStop(string key)
    {
        if (!_watchDic.ContainsKey(key))
        {
            Log.Error("计时器未开始：" + key);
        }
        else
        {
            Stopwatch watch = _watchDic[key];
            watch.Stop();
            LogWatch(watch, key);
            _watchDic.Remove(key);
            Release(watch);
        }
    }

    [Conditional("CustomProfiler")]
    public static void Clear()
    {
        _pool.Clear();
        _watchDic.Clear();
        _globalWatch = null;
    }

    private static void LogWatch(Stopwatch watch, string hint = "")
    {
        long time = watch.ElapsedMilliseconds;
        if (time >= LogThreshold)
        {
            Log.Debug($"<color=#FFFF00>【耗时】{hint}：{time}ms，第{Time.frameCount}帧</color>");
        }
    }

    private static Stopwatch Obtain()
    {
        if (_pool.Count > 0)
        {
            var watch = _pool.Dequeue();
            watch.Reset();
            return watch;
        }
        else
        {
            return new Stopwatch();
        }
    }

    private static void Release(Stopwatch watch)
    {
        watch.Stop();
        _pool.Enqueue(watch);
    }

}
