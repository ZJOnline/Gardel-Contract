using FightLogic_Hotfix.Scripts.LogicObject;

public static class BuffProcessor
{
    public static bool AttachBuff(LogicLiveObject liveObject, int buffId, LogicLiveObject attacker, int count = 1)
    {
        BuffData buffData = new BuffData();
        buffData.configId = buffId;
        buffData.attacker = attacker;
        return liveObject.AttachBuff(buffData, count);
    }
}
