using System.Collections.Generic;

public abstract class BuffTriggerCondition_Base
{
    private int _type;
    protected List<float> _args;
    protected BuffTriggerContext _context;
    protected BuffBase _buffBase;
    protected BuffTrigger _buffTrigger;
    

    protected abstract void OnInit();
    protected abstract void OnDispose();
    public abstract bool OnCheck();

    public void Init(List<float> args, BuffTriggerContext context, BuffBase buffBase, BuffTrigger buffTrigger)
    {
        _type = (int)args[0];
        _args = args;
        _context = context;
        _buffBase = buffBase;
        _buffTrigger = buffTrigger;
        OnInit();
    }

    public void Dispose()
    {
        OnDispose();
        _args = null;
        _context = null;
        _buffBase = null;
        _buffTrigger = null;
    }

    public virtual void Reset() { }

    public int ConditionType => _type;
}
