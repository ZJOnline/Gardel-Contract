public abstract class BuffFuncView_Base
{
    protected LiveUnitBuffCtrl _ctrl;
    protected BuffBase _buffBase;
    protected abstract void OnInit();
    protected abstract void OnDispose();
    public void Init(LiveUnitBuffCtrl ctrl, BuffBase buffBase)
    {
        _ctrl = ctrl;
        _buffBase = buffBase;
        OnInit();
    }
    public void Dispose()
    {
        OnDispose();
        _buffBase = null;
        _ctrl = null;
    }

    public virtual void OnUpdate(float deltaTime) { }

    public int FuncType => _buffBase.BuffFunc.BuffFuncType;

    public static BuffFuncView_Base Instantiate(LiveUnitBuffCtrl ctrl, BuffBase buff)
    {
        BuffFuncBase buffFunc = buff.BuffFunc;
        if (buffFunc == null)
            return null;
        BuffFuncView_Base funcView = null;
        int funcType = buffFunc.BuffFuncType;
        switch (funcType)
        {
            case BuffFuncType.SoulChain:
                funcView = new BuffFuncView_SoulChain();
                break;
            default:
                break;
        }
        if (funcView != null)
        {
            funcView.Init(ctrl, buff);
        }
        return funcView;
    }
}
