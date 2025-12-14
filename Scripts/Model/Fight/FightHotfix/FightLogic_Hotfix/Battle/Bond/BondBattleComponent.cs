using Excel;
using FightLogic_Hotfix.Scripts.Core.Config;
using FightLogic_Hotfix.Scripts.Data;
using FightLogic_Hotfix.Scripts.LogicObject;
using FightLogic_Hotfix.Scripts.Skill;
using FightLogic_Model.Scripts.Core.Math;
using System.Collections.Generic;

public class BondBattleComponent : BattleComponentBase
{
    private Dictionary<CampEnum, Dictionary<int, int>> _petNumDic;//每个种族宠物数量字典（<阵营,<种族,数量>>）
    private Dictionary<CampEnum, Dictionary<int, int>> _bondDic;//羁绊（<阵营，<种族，羁绊等阶>>)
    private Dictionary<CampEnum, DictList<int, int>> _bondBuffDic;//羁绊buff（<阵营,<buffId，buff层级>>)


    protected override void OnInit()
    {
        _petNumDic = new Dictionary<CampEnum, Dictionary<int, int>>();
        _bondDic = new Dictionary<CampEnum, Dictionary<int, int>>();
        _bondBuffDic = new Dictionary<CampEnum, DictList<int, int>>();
    }

    protected override void OnDispose()
    {
        _battleLogic = null;
        _petNumDic.Clear();
        _petNumDic = null;
        _bondDic.Clear();
        _bondDic = null;
        _bondBuffDic.Clear();
        _bondBuffDic = null;
    }

    public void SetData()
    {
        InitPetNumDic();
        InitBondDic();
        InitBondBuffDic();
    }


    private void InitPetNumDic()
    {
        var allPetDataDic = _battleLogic.AllPetDataDic;
        foreach (var kv in allPetDataDic)
        {
            CampEnum camp = kv.Key;
            var raceNumDic = new Dictionary<int, int>();
            foreach (var petData in kv.Value)
            {
                var petConfig = PetConfigUtil.GetPetConfig(petData.petCfgId);
                var race = petConfig.pettype;
                if (raceNumDic.TryGetValue(race, out int num))
                {
                    raceNumDic[race] = num + 1;
                }
                else
                {
                    raceNumDic[race] = 1;
                }
            }
            _petNumDic[camp] = raceNumDic;
        }
    }

    private void InitBondDic()
    {
        foreach (var dicKV in _petNumDic)
        {
            var bondLvlDic = new Dictionary<int, int>();
            foreach (var numKV in dicKV.Value)
            {
                var race = numKV.Key;
                var num = numKV.Value;
                var bondLvl = PetBondUtil.GetLvlByNum(num);
                bondLvlDic[race] = bondLvl;
            }
            _bondDic[dicKV.Key] = bondLvlDic;
        }
    }

    private void InitBondBuffDic()
    {
        //纯客户端战斗忽略羁绊buff
        if (_battleLogic.IsClientBattle)
            return;
        foreach (var dicKV in _bondDic)
        {
            var buffDic = new DictList<int, int>();
            CampEnum camp = dicKV.Key;
            C_BattleTypeEnum battleType = _battleLogic.BattleType;
            bool hasBondBuff = HasBondBuff(camp, battleType, _battleLogic.BattleSubType);
            if (hasBondBuff)
            {
                bool isMonsterCamp = battleType == C_BattleTypeEnum.PVE && camp == CampEnum.Red;
                foreach (var bondLvlKV in dicKV.Value)
                {
                    var race = bondLvlKV.Key;
                    var bondLvl = bondLvlKV.Value;
                    if (bondLvl > 0)
                    {
                        PetBondConfig bondConfig = PetBondUtil.GetPetBondConfig(race, bondLvl);
                        var buffId = isMonsterCamp ? bondConfig.monsterbuffid : bondConfig.buffid;
                        if (buffId > 0)
                        {
                            if (buffDic.TryGetValue(buffId, out int buffCount))
                            {
                                buffDic.SetValueByKey(buffId, buffCount + bondConfig.buffcount);
                            }
                            else
                            {
                                buffDic.SetValueByKey(buffId, bondConfig.buffcount);
                            }
                        }
                    }
                }
                _bondBuffDic[dicKV.Key] = buffDic;
            }
        }
    }

    private bool HasBondBuff(CampEnum camp, C_BattleTypeEnum battleType, int battleSubType)
    {
        if (battleType == C_BattleTypeEnum.PVP)
        {
            return true;
        }
        if (camp == CampEnum.Blue)
        {
            return true;
        }
        var subTypeCfg = LogicConfigManager.Instance.GetExcelData<BattleSubTypeConfig>()["id"][battleSubType];
        if (subTypeCfg != null)
        {
            return subTypeCfg.hasmonsterbondbuff;
        }
        return false;
    }

    public Dictionary<CampEnum, Dictionary<int, int>> BondDic => _bondDic;
    public Dictionary<CampEnum, DictList<int, int>> BondBuffDic => _bondBuffDic;
    public Dictionary<CampEnum, Dictionary<int, int>> PetRaceNumDic => _petNumDic;

    public int GetPetNumByRace(CampEnum camp, int race)
    {
        var dic = _petNumDic[camp];
        if (dic.TryGetValue(race, out int num))
        {
            return num;
        }
        return 0;
    }

}
