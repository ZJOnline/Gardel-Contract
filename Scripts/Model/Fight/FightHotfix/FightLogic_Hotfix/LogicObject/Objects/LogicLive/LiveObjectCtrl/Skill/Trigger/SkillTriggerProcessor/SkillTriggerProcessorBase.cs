using ETHotfix;
using ETModel;
using System.Collections.Generic;

public enum SkillTriggerProcessorEnum
{
    SkillEffect = 1,//通用技能效果
}


public abstract class SkillTriggerProcessorBase
{
    protected List<List<float>> _args;
    protected SkillTrigger _trigger;
    protected SkillTriggerListenerBase _listener;

    protected abstract void OnInit();
    protected abstract void OnDispose();
    public void Init(List<List<float>> args, SkillTrigger trigger, SkillTriggerListenerBase listener)
    {
        _args = args;
        _trigger = trigger;
        _listener = listener;
        OnInit();
    }

    public void Dispose()
    {
        OnDispose();
        _args = null;
        _trigger = null;
        _listener = null;
    }

    public abstract void Do(int count);
    public abstract void Undo(int count);

    public static SkillTriggerProcessorBase Instantiate(int type, List<List<float>> args, SkillTrigger trigger, SkillTriggerListenerBase listener)
    {
        SkillTriggerProcessorEnum processorEnum = (SkillTriggerProcessorEnum)type;
        SkillTriggerProcessorBase processor = null;
        switch(processorEnum)
        {
            case SkillTriggerProcessorEnum.SkillEffect:
                processor = new SkillTriggerProcessor_SkillEffect();
                break;
            default:
                Log.Error("配置了无法识别的触发器效果：" + type);
                break;
        }

        if(processor != null)
        {
            processor.Init(args, trigger, listener);
        }
        return processor;
    }
}
