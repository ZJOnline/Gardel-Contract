using ETModel;
using System;
using System.Collections.Generic;
using UnityEngine;


public interface ITimer
{

}

public sealed class TimerManager
{
    private float _TimeScale = 1f;

    private float _TimeScaleTick;

    private bool _TimeScaleScaledTick;

    private bool _TimeScaleForced;

    private bool _IsPause;

    private Dictionary<ITimer, Action> _OnUpdate = new Dictionary<ITimer, Action>();

    private Dictionary<ITimer, Action> _OnLateUpdate = new Dictionary<ITimer, Action>();

    private Dictionary<ITimer, Action> _OnFixedUpdate = new Dictionary<ITimer, Action>();

    private Dictionary<ITimer, Action> _OnUpdateAddDict = new Dictionary<ITimer, Action>();
    private Dictionary<ITimer, Action> _OnLateUpdateAddDict = new Dictionary<ITimer, Action>();
    private Dictionary<ITimer, Action> _OnFixedUpdateAddDict = new Dictionary<ITimer, Action>();

    private List<ITimer> _OnUpdateRemoveList = new List<ITimer>();
    private List<ITimer> _OnLateUpdateRemoveList = new List<ITimer>();
    private List<ITimer> _OnFixedUpdateRemoveList = new List<ITimer>();

    private static TimerManager _instance;

    public static TimerManager Instance
    {
        get
        {
            if (_instance == null)
            {
                _instance = new TimerManager();
            }
            return _instance;
        }
    }

    public bool isTimeScale
    {
        get
        {
            return this._TimeScaleTick > 0f;
        }
    }

    public float timeScale
    {
        get
        {
            return Time.timeScale;
        }
    }

    public float timeScaleTick
    {
        get
        {
            return this._TimeScaleTick;
        }
    }

    public bool timeScaleScaledTick
    {
        get
        {
            return this._TimeScaleScaledTick;
        }
    }

    public bool timeScaleForced
    {
        get
        {
            return this._TimeScaleForced;
        }
    }

    public float time
    {
        get
        {
            return Time.time;
        }
    }

    public float deltaTime
    {
        get
        {
            return Time.deltaTime;
        }
    }

    public float unscaledDeltaTime
    {
        get
        {
            return Time.unscaledDeltaTime;
        }
    }

    public float fixedTime
    {
        get
        {
            return Time.fixedTime;
        }
    }

    public float fixedDeltaTime
    {
        get
        {
            return Time.fixedDeltaTime;
        }
    }

    public float realtimeSinceStartup
    {
        get
        {
            return Time.realtimeSinceStartup;
        }
    }

    public float captureFramerate
    {
        get
        {
            return (float)Time.captureFramerate;
        }
    }

    public float timeSinceLevelLoad
    {
        get
        {
            return Time.timeSinceLevelLoad;
        }
    }

    public float frameCount
    {
        get
        {
            return (float)Time.frameCount;
        }
    }

    public int countUpdate
    {
        get
        {
            if (this._OnUpdate == null)
            {
                return 0;
            }
            return this._OnUpdate.Count + this._OnUpdateAddDict.Count;
        }
    }

    public int countFixedUpdate
    {
        get
        {
            if (this._OnFixedUpdate == null)
            {
                return 0;
            }
            return this._OnFixedUpdate.Count + this._OnFixedUpdateAddDict.Count;
        }
    }

    public int countLateUpdate
    {
        get
        {
            if (this._OnLateUpdate == null)
            {
                return 0;
            }
            return this._OnLateUpdate.Count + this._OnLateUpdateAddDict.Count;
        }
    }

    public bool isPause
    {
        get { return _IsPause; }
    }


    public void FixedUpdate()
    {
        if (this.countFixedUpdate > 0)
        {
            Remove(_OnFixedUpdate, _OnFixedUpdateRemoveList);
            Add(_OnFixedUpdate, _OnFixedUpdateAddDict);

            Dictionary<ITimer, Action>.Enumerator e = _OnFixedUpdate.GetEnumerator();
            while (e.MoveNext())
            {
                try
                {
                    e.Current.Value();
                }
                catch (System.Exception exp)
                {
                    Log.Error(exp);
                }
            }

            Remove(_OnFixedUpdate, _OnFixedUpdateRemoveList);
        }
    }

    public void Update()
    {
        this.TimeScaleUpdate();
        if (this.countUpdate > 0)
        {
            Remove(_OnUpdate, _OnUpdateRemoveList);
            Add(_OnUpdate, _OnUpdateAddDict);

            Dictionary<ITimer, Action>.Enumerator e = _OnUpdate.GetEnumerator();
            while (e.MoveNext())
            {
                try
                {
                    e.Current.Value();
                }
                catch (System.Exception exp)
                {
                    Log.Error(exp);
                }
            }

            Remove(_OnUpdate, _OnUpdateRemoveList);
        }
    }

    public void LateUpdate()
    {
        if (this.countLateUpdate > 0)
        {
            Remove(_OnLateUpdate, _OnLateUpdateRemoveList);
            Add(_OnLateUpdate, _OnLateUpdateAddDict);

            Dictionary<ITimer, Action>.Enumerator e = _OnLateUpdate.GetEnumerator();
            while (e.MoveNext())
            {
                try
                {
                    e.Current.Value();
                }
                catch (System.Exception exp)
                {
                    Log.Error(exp);
                }
            }

            Remove(_OnLateUpdate, _OnLateUpdateRemoveList);
        }
    }


    private void Add(Dictionary<ITimer, Action> dict, Dictionary<ITimer, Action> addDict)
    {
        if (addDict.Count > 0)
        {
            var e = addDict.GetEnumerator();
            while (e.MoveNext())
            {
                if (!dict.ContainsKey(e.Current.Key))
                {
                    dict.Add(e.Current.Key, e.Current.Value);
                }
            }
            addDict.Clear();
        }
    }
    private void Remove(Dictionary<ITimer, Action> dict, List<ITimer> removeList)
    {
        if (removeList.Count > 0)
        {
            for (int i = 0; i < removeList.Count; i++)
            {
                dict.Remove(removeList[i]);
            }
            removeList.Clear();
        }
    }

    private void TimeScaleUpdate()
    {
        if (this._TimeScaleTick > 0f)
        {
            this._TimeScaleTick -= (this._TimeScaleScaledTick ? Time.deltaTime : Time.unscaledDeltaTime);
            if (this._TimeScaleTick <= 0f)
            {
                this.ResetTimeScale();
            }
        }
    }

    public void SetTimeScale(float scale, float duration, bool scaledTick = false, bool isForce = false)
    {
        if (scale < 0f || scale > 1f || duration <= 0f)
        {
            return;
        }
        if (!this._TimeScaleForced | isForce)
        {
            this._TimeScale = scale;
            this._TimeScaleTick = duration;
            this._TimeScaleScaledTick = scaledTick;
            this._TimeScaleForced = isForce;
            Time.timeScale = scale;
        }
    }

    public void SetPause(float duration, bool isForce = false)
    {
        if (duration <= 0f)
        {
            return;
        }
        if (!this._TimeScaleForced | isForce)
        {
            this._TimeScale = 1;
            this._IsPause = true;
            this._TimeScaleTick = duration;
            this._TimeScaleScaledTick = false;
            this._TimeScaleForced = isForce;
            Time.timeScale = 1;
        }
    }

    public void ResetTimeScale()
    {
        this._IsPause = false;
        this._TimeScale = 1f;
        this._TimeScaleTick = 0f;
        this._TimeScaleForced = false;
        Time.timeScale = 1f;
    }

    public void AddUpdateAction(ITimer timer, Action action)
    {
        if (_OnUpdateAddDict.ContainsKey(timer))
        {
            return;
        }

        _OnUpdateAddDict.Add(timer, action);
    }

    public void AddLateUpdateAction(ITimer timer, Action action)
    {
        if (_OnLateUpdateAddDict.ContainsKey(timer))
        {
            return;
        }

        _OnLateUpdateAddDict.Add(timer, action);
    }

    public void AddFixedUpdateAction(ITimer timer, Action action)
    {
        if (_OnFixedUpdateAddDict.ContainsKey(timer))
        {
            return;
        }

        _OnFixedUpdateAddDict.Add(timer, action);
    }

    public void RemoveUpdateAction(ITimer timer, Action action)
    {
        if (_OnUpdate.ContainsKey(timer))
        {
            _OnUpdateRemoveList.Add(timer);
        }
    }

    public void RemoveLateUpdateAction(ITimer timer, Action action)
    {
        if (_OnLateUpdate.ContainsKey(timer))
        {
            _OnLateUpdateRemoveList.Add(timer);
        }
    }

    public void RemoveFixedUpdateAction(ITimer timer, Action action)
    {
        if (_OnFixedUpdate.ContainsKey(timer))
        {
            _OnFixedUpdateRemoveList.Add(timer);
        }
    }
}
