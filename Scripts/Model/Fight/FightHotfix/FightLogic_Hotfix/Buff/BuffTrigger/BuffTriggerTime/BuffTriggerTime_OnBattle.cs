using ETModel;
using FightLogic_Hotfix.Scripts.LogicObject;

public class BuffTriggerTime_OnBattle : BuffTriggerTime_Base
{
    protected override void OnInit()
    {
        _buffBase.Owner.BattleLogic.EventComponent.Regist(EventId.PetOnBattle, PetOnBattle);
    }
    protected override void OnDispose()
    {
        _buffBase.Owner.BattleLogic.EventComponent.UnRegist(EventId.PetOnBattle, PetOnBattle);
    }

    private void PetOnBattle(object data)
    {
        _context.onBattlePet = data as LogicPet;
        Trigger();
    }
}
