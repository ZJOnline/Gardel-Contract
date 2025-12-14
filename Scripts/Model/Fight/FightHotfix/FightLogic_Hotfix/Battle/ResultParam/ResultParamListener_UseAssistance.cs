using ETModel;

public class ResultParamListener_UseAssistance : ResultParamListenerBase
{
    private int _isUsed;
    protected override void OnInit()
    {
        _isUsed = 0;
        _battleLogic.EventComponent.Regist(ETModel.EventId.UseAssistance, OnUseAssistance);
    }

    protected override void OnDispose()
    {
        _battleLogic.EventComponent.UnRegist(ETModel.EventId.UseAssistance, OnUseAssistance);
    }

    public override long GetValue()
    {
        Log.Debug("是否使用助战券：" + _isUsed);
        return _isUsed;
    }

    private void OnUseAssistance()
    {
        _isUsed = 1;
    }
}
