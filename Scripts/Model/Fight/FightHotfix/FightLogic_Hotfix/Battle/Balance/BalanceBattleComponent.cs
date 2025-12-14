using ETModel;
using Excel;
using FightLogic_Hotfix.Scripts.Core.Config;
using FightLogic_Hotfix.Scripts.Data;
using FightLogic_Hotfix.Scripts.Data.LogicData;
using FightLogic_Hotfix.Scripts.LogicObject;
using FightLogic_Hotfix.Scripts.Skill;
using FightLogic_Model.Scripts.Core.Math.FixedPoint;
using System.Collections.Generic;

public enum FightBalanceResult
{
    DontBalance,    //不介入
    ConditionLmt,   //条件限制
    Balance,        //开启战斗天平
}

public class BalanceBattleComponent : BattleComponentBase
{
    public FightBalanceResult Result { get; private set; }
    private CampEnum _highPowerCamp = CampEnum.None;//战力高阵营
    private List<SkillEffectBase> _abilityList;
    readonly Fix64 MAX_RATIO = Fix64.Thousand;

    protected override void OnDispose()
    {
        if (_abilityList != null)
        {
            SkillEffectManager.Instance.FreeList(_abilityList);
            _abilityList = null;
        }
    }

    public void AppendAbility(LogicObjectBase logicObject)
    {
        if (_abilityList == null)
            return;
        if (logicObject is LogicLiveObject liveObject && liveObject.Camp == _highPowerCamp)
        {
            for (var i = 0; i < _abilityList.Count; i++)
            {
                _abilityList[i].Do(liveObject, liveObject, 1);
            }
        }
    }

    public void SetData(int battleSubType)
    {
        _highPowerCamp = CampEnum.None;
        _abilityList = null;

        if (_battleLogic.IsClientBattle)
        {
            Result = FightBalanceResult.DontBalance;
            return;
        }
        BattleSubTypeConfig subTypeCfg = LogicConfigManager.Instance.BattleSubTypeConfig_id[battleSubType];
        if (subTypeCfg == null || subTypeCfg.fightbalancetype <= 0)
        {
            Result = FightBalanceResult.DontBalance;
            return;
        }

        var result = ComparePower();
        Fix64 ratio = result.Item1;
        if (ratio < subTypeCfg.fightbalanceratio)
        {
            Result = FightBalanceResult.ConditionLmt;
            return;
        }

        Result = FightBalanceResult.Balance;
        _highPowerCamp = result.Item2;
        var fightBalanceCfg = PetConfigUtil.GetFightBalance(subTypeCfg.fightbalancetype, ratio);
        _abilityList = SkillEffectManager.Instance.ObtainList(fightBalanceCfg.ability);
    }

    private (Fix64, CampEnum) ComparePower()
    {
        Fix64 bluePower = GetCampPower(CampEnum.Blue);
        Fix64 redPower = GetCampPower(CampEnum.Red);

        Fix64 ratio;
        CampEnum highPowerCamp;
        if (bluePower >= redPower)
        {
            highPowerCamp = CampEnum.Blue;
            ratio = redPower <= Fix64.Zero ? MAX_RATIO : bluePower / redPower;
        }
        else
        {
            highPowerCamp = CampEnum.Red;
            ratio = bluePower <= Fix64.Zero ? MAX_RATIO : redPower / bluePower;
        }
        return (ratio, highPowerCamp);
    }

    private Fix64 GetCampPower(CampEnum camp)
    {
        Fix64 totalPower = GetPlayerPower(camp);
        if (camp == CampEnum.Red && totalPower <= Fix64.Zero)
        {
            totalPower = (Fix64)_battleLogic.FightMakeConfig.needfightpower;
        }
        return totalPower;
    }

    private Fix64 GetPlayerPower(CampEnum camp)
    {
        Fix64 totalPower = Fix64.Zero;
        BattlePlayer player = _battleLogic.GetPlayer(camp);
        if (player != null)
        {
            List<LogicPetData> list = player.AllCardList;
            foreach (var logicPetData in list)
            {
                totalPower += logicPetData.ability;
            }
        }
        return totalPower;
    }
}
