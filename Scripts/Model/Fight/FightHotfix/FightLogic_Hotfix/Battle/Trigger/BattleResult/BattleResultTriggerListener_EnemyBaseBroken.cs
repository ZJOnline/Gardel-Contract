using ETModel;
using FightLogic_Hotfix.Scripts.Battle;
using FightLogic_Hotfix.Scripts.Data;

public class BattleResultTriggerListener_EnemyBaseBroken : BattleResultTriggerListenerBase
{
    protected override void OnInit()
    {
        _battleLogic.EnemyHasBasement = true;
        _battleLogic.EventComponent.Regist(ETModel.EventId.BasementBroken, OnBasementBroken);
    }

    protected override void OnDispose()
    {
        _battleLogic.EventComponent.UnRegist(ETModel.EventId.BasementBroken, OnBasementBroken);
    }

    private void OnBasementBroken(object data)
    {
        CampEnum baseCamp = (CampEnum)data;
        if (baseCamp == _battleLogic.EnemyCamp)
        {
            Trigger();
        }
    }
}
