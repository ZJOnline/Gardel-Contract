using System;

public abstract class BuffTriggerTime_Base
{
    private int _type;
    protected BuffTriggerContext _context;
    protected BuffBase _buffBase;
    protected BuffTrigger _buffTrigger;
    private Action _triggerAction;

    protected abstract void OnInit();
    protected abstract void OnDispose();
    public void Init(int type, BuffTriggerContext context, BuffBase buffBase, BuffTrigger buffTrigger, Action triggerAction)
    {
        _type = type;
        _context = context;
        _buffBase = buffBase;
        _buffTrigger = buffTrigger;
        _triggerAction = triggerAction;
        OnInit();
    }

    public void Dispose()
    {
        OnDispose();
        _context = null;
        _buffBase = null;
        _triggerAction = null;
    }

    protected void Trigger()
    {
        _triggerAction?.Invoke();
    }

    public int TimeType => _type;
}
