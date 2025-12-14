using Excel;
using FightLogic_Hotfix.Scripts.Core.Config;
using FightLogic_Model.Scripts.Core.JsonConfig;
using LitJson;

public class BulletEventEffect:IBulletEvent
{
    public SkillFxInfo runningEffect = new SkillFxInfo();
    public string lineEffectName;

    public void FromJsonNode(JsonData json)
    {
        runningEffect.FromJsonNode(json["runningEffect"]);
        lineEffectName = json["lineEffectName"].toString();
    }

    public void FromConfig(int fightEffectId)
    {
        FightEffect effectConfig = LogicConfigManager.Instance.FightEffect_id[fightEffectId];
        runningEffect.effectName = effectConfig.name;
        runningEffect.effectTime = effectConfig.duration;
    }
}
