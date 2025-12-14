using FightLogic_Hotfix.Scripts.LogicObject;
using FightLogic_Model.Scripts.Core.Math.FixedPoint;

public class BattleResultTriggerListener_TimeOut : BattleResultTriggerListenerBase
{
    protected override void OnInit()
    {
        _battleLogic.EventComponent.Regist(ETModel.EventId.BattleTimeOut, OnTimeOut);
        _battleLogic.EventComponent.Regist(ETModel.EventId.PetDead, OnPetDead);
    }

    protected override void OnDispose()
    {
        _battleLogic.EventComponent.UnRegist(ETModel.EventId.BattleTimeOut, OnTimeOut);
        _battleLogic.EventComponent.UnRegist(ETModel.EventId.PetDead, OnPetDead);
    }

    private void OnTimeOut()
    {
        TimeOutType type = (TimeOutType)_battleLogic.FightMakeConfig.timeouttype;
        switch (type)
        {
            case TimeOutType.None:
                break;
            case TimeOutType.Lose:
                _battleLogic.OnFinish(BattleResultEnum.Lose, true);
                break;
            case TimeOutType.Win:
                _battleLogic.OnFinish(BattleResultEnum.Win, true);
                break;
            case TimeOutType.CompareBasementHp:
                Fix64 selfBaseHp = _battleLogic.SelfBasement.CurHp;
                Fix64 enemyBaseHp = _battleLogic.EnemyBasement.CurHp;
                if (selfBaseHp > enemyBaseHp)
                {
                    _battleLogic.OnFinish(BattleResultEnum.Win, true);
                }
                else if (selfBaseHp < enemyBaseHp)
                {
                    _battleLogic.OnFinish(BattleResultEnum.Lose, true);
                }
                else
                {
                    _battleLogic.OnFinish(BattleResultEnum.Draw, true);
                }
                break;
        }
    }

    /// <summary>
    /// 战斗单位死绝，直接按时间到处理，避免玩家干等
    /// </summary>
    private void OnPetDead()
    {
        if (_battleLogic.IsDispose)
            return;
        //还有怪物
        if (_battleLogic.HasMonsterLeft)
            return;

        //自己还有卡牌
        var selfRemainCardList = _battleLogic.SelfRemainCardList;
        if (selfRemainCardList != null && selfRemainCardList.Count > 0)
            return;

        var enemyRemainCardList = _battleLogic.EnemyRemainCardList;
        if (enemyRemainCardList != null && enemyRemainCardList.Count > 0)
            return;

        var liveObjects = _battleLogic.AllLiveObjects;
        LogicLiveObject liveObject;
        for (int i = 0, count = liveObjects.Count; i < count; i++)
        {
            liveObject = liveObjects.GetValueByIndex(i);
            if (liveObject.LogicObjectType == LogicObjectType.Pet
                && !liveObject.IsDead)
            {
                return;
            }
        }

        OnTimeOut();
    }
}
