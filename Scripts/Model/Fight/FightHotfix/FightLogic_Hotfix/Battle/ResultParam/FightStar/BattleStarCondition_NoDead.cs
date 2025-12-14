using Excel;
using FightLogic_Hotfix.Scripts.Battle;
using FightLogic_Hotfix.Scripts.LogicObject;

public class BattleStarCondition_NoDead : BattleStarCondition_Base
{
    private bool _isNoDead;
    public override void Init(BattleLogic battleLogic, FightMakeStarType config)
    {
        base.Init(battleLogic, config);
        _isNoDead = true;
        _battleLogic.EventComponent.Regist(ETModel.EventId.PetDead, OnPetDead);
    }

    public override void Dispose()
    {
        _battleLogic.EventComponent.UnRegist(ETModel.EventId.PetDead, OnPetDead);
        base.Dispose();
    }

    private void OnPetDead(object data)
    {
        LogicPet logicPet = (LogicPet)data;
        if (_isNoDead)
        {
            if (logicPet.Camp == _battleLogic.SelfCamp)
            {
                _isNoDead = false;
            }
        }
    }


    public override bool IsMatch()
    {
        return _isNoDead;
    }
}
