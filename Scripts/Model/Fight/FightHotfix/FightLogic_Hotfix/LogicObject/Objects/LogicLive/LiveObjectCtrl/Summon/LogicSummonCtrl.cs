using Excel;
using FightLogic_Hotfix.Scripts.Battle.Map;
using FightLogic_Hotfix.Scripts.Data;
using FightLogic_Hotfix.Scripts.LogicObject;
using FightLogic_Hotfix.Scripts.LogicObject.LogicCtrl;
using FightLogic_Hotfix.Scripts.Skill;
using FightLogic_Model.Scripts.Core.Math.FixedPoint;
using System.Collections.Generic;
using System.Linq;

public class LogicSummonCtrl : LiveObjectCtrlBase
{
    private List<LogicSummon> _summonList;
    private Dictionary<int, int> _numDic;

    public LogicSummonCtrl(LogicLiveObject logicObject) : base(logicObject)
    {
        _summonList = new List<LogicSummon>();
        _numDic = new Dictionary<int, int>();
    }

    protected override void OnDispose()
    {
        for (var i = _summonList.Count - 1; i >= 0; i--)
        {
            var logicSummon = _summonList[i];
            if (logicSummon.IsFollowOwnerDeath)
            {
                logicSummon.Killed();
            }
        }
        _summonList.Clear();
        _numDic.Clear();
    }

    private void AddSummonToList(LogicSummon logicSummon)
    {
        _summonList.Add(logicSummon);
        logicSummon.EventCtrl.Regist<LogicLiveObject>(LogicEventCtrl.LogicEventId.Killed, OnSummonKilled);
        int configId = logicSummon.SummonConfig.id;
        if (_numDic.TryGetValue(configId, out int num))
        {
            _numDic[configId] += 1;
        }
        else
        {
            _numDic[configId] = 1;
        }
    }

    private void RemoveSummonFromList(LogicSummon logicSummon)
    {
        _summonList.Remove(logicSummon);
        logicSummon.EventCtrl.UnRegist<LogicLiveObject>(LogicEventCtrl.LogicEventId.Killed, OnSummonKilled);
        int configId = logicSummon.SummonConfig.id;
        if (_numDic.TryGetValue(configId, out int num))
        {
            _numDic[configId] -= 1;
        }
    }

    private void OnSummonKilled(LogicLiveObject logicObject)
    {
        RemoveSummonFromList(logicObject as LogicSummon);
        LogicLiveObject.EventCtrl.Dispatch(LogicEventCtrl.LogicEventId.SummonDie);
    }

    internal void Summon(int configId, LogicLiveObject target, FixVector3? pos, int buffId)
    {
        SummonConfig summonConfig = SummonUtil.GetConfig(configId);
        if (!IsMaxNumByCamp(configId))
        {
            return;
        }

        PetSpineConfig spineConfig = PetConfigUtil.GetSpineConfig(summonConfig.spineid);
        LogicSummonData summonData = new LogicSummonData();
        summonData.caster = LogicLiveObject;
        summonData.camp = LogicLiveObject.Camp;
        summonData.summonCfgId = configId;
        summonData.spineCfgId = summonConfig.spineid;
        summonData.rangeRadias = (Fix64)spineConfig.rangeradias;
        summonData.hitPos = (Fix64)spineConfig.hitpos;
        summonData.deathId = summonConfig.deathid;
        summonData.bornId = summonConfig.bornid;

        SetInitPos(summonData, summonConfig, target, pos);
        SetProperty(summonData, summonConfig, target);
        SetSkills(summonData, summonConfig, target);

        LogicSummon logicSummon = LogicLiveObject.BattleLogic.CreateLogicObject(summonData) as LogicSummon;
        AddSummonToList(logicSummon);
        if (buffId > 0)
        {
            BuffProcessor.AttachBuff(logicSummon, buffId, LogicLiveObject);
        }
        while (IsMoreThanMaxNumByConfig(configId))
        {
            _summonList[0].Killed();
        }
    }

    private void SetInitPos(LogicSummonData summonData, SummonConfig summonConfig, LogicLiveObject target, FixVector3? pos)
    {
        switch (summonConfig.poscase)
        {
            //召唤者周围
            case 1:
                Fix64 minX;
                Fix64 maxX;
                Fix64 sign = LogicLiveObject.Forward == FaceDir.Right ? Fix64.One : -Fix64.One;
                Fix64 range = (Fix64)summonConfig.posparam[0];
                Fix64 gap = LogicLiveObject.RangeRadias + summonData.rangeRadias;
                Fix64 boundSpace = summonData.rangeRadias + FightMapSetting.TILE_SIZE;
                Fix64 maxZ = LogicLiveObject.BattleLogic.PathContext.EndPosZ - summonData.rangeRadias - FightMapSetting.TILE_SIZE;
                Fix64 minZ = LogicLiveObject.BattleLogic.PathContext.StartPosZ + summonData.rangeRadias + FightMapSetting.TILE_SIZE;
                Fix64 posZ = LogicLiveObject.BattleLogic.Random.Range(minZ, maxZ);
                if (LogicLiveObject.Forward == FaceDir.Right)
                {
                    maxX = LogicLiveObject.LogicPosX + gap + range;
                    maxX = Fix64.Min(maxX, LogicLiveObject.BattleLogic.PathContext.EndPosX - boundSpace);
                    minX = maxX - range;
                }
                else
                {
                    minX = LogicLiveObject.LogicPosX - gap - range;
                    minX = Fix64.Max(minX, LogicLiveObject.BattleLogic.PathContext.StartPosX + boundSpace);
                    maxX = minX + range;
                }
                Fix64 posX = LogicLiveObject.BattleLogic.Random.Range(minX, maxX);
                summonData.pos = new FixVector3(posX, Fix64.Zero, posZ);
                break;
            //目标处
            case 2:
                summonData.pos = target.LogicPos;
                break;
            //召唤者位置
            case 3:
                summonData.pos = LogicLiveObject.LogicPos + new FixVector3((Fix64)summonConfig.posparam[0], Fix64.Zero, (Fix64)summonConfig.posparam[1]);
                break;
            //指定位置
            case 4:
                summonData.pos = pos.Value;
                break;
        }
    }

    private void SetProperty(LogicSummonData summonData, SummonConfig summonConfig, LogicLiveObject target)
    {
        switch (summonConfig.propertycase)
        {
            //继承召唤者属性
            case 1:
                summonData.property = InheritAttribute(LogicLiveObject, summonConfig.inheritproperty);
                break;
            //继承目标属性
            case 2:
                summonData.property = InheritAttribute(target, summonConfig.inheritproperty);
                break;
            //绝对属性值
            case 3:
                summonData.property = ConvertAttribute(summonConfig.inheritproperty);
                break;
        }
        summonData.curHp = summonData.property[AttributeEnum.Health];
    }

    private Dictionary<AttributeEnum, Fix64> InheritAttribute(LogicLiveObject target, List<List<int>> inheritRateList)
    {
        Dictionary<AttributeEnum, Fix64> baseAttrDic = target.GetBaseAttrDic();
        if (inheritRateList == null || inheritRateList.Count == 0)
        {
            return baseAttrDic;
        }
        else
        {
            Dictionary<AttributeEnum, Fix64> inheritRateDic = new Dictionary<AttributeEnum, Fix64>();
            for (var i = 0; i < inheritRateList.Count; i++)
            {
                var subList = inheritRateList[i];
                inheritRateDic[(AttributeEnum)subList[0]] = (Fix64)subList[1];
            }

            Dictionary<AttributeEnum, Fix64> inheritAttrDic = new Dictionary<AttributeEnum, Fix64>();
            foreach (var kv in baseAttrDic)
            {
                if (inheritRateDic.TryGetValue(kv.Key, out Fix64 value))
                {
                    inheritAttrDic[kv.Key] = kv.Value * value / PropertyUtil.PERSCENT_RATE;
                }
                else
                {
                    inheritAttrDic[kv.Key] = kv.Value;
                }
            }
            return inheritAttrDic;
        }
    }

    private Dictionary<AttributeEnum, Fix64> ConvertAttribute(List<List<int>> attrList)
    {
        Dictionary<AttributeEnum, Fix64> attrDic = new Dictionary<AttributeEnum, Fix64>();
        for (var i = 0; i < attrList.Count; i++)
        {
            var subList = attrList[i];
            attrDic[(AttributeEnum)subList[0]] = (Fix64)subList[1];
        }
        return attrDic;
    }

    private void SetSkills(LogicSummonData summonData, SummonConfig summonConfig, LogicLiveObject target)
    {
        switch (summonConfig.skillcase)
        {
            //自己拥有技能
            case 1:
                summonData.skillList = SummonUtil.GetSkillList(summonConfig.id); ;
                break;
            //继承召唤者技能
            case 2:
                List<int> excludeSkillList = summonConfig.skilllist;
                List<PetSkillData> inheritList = LogicLiveObject.GetSkillList().ToList();
                for (var i = 0; i < excludeSkillList.Count; i++)
                {
                    for (var j = 0; j < inheritList.Count; j++)
                    {
                        if (excludeSkillList[i] == inheritList[j].skillId)
                        {
                            inheritList.RemoveAt(j);
                            break;
                        }
                    }
                }
                summonData.skillList = inheritList;
                break;
        }
    }

    public bool IsMaxNum(int configId)
    {
        return IsMaxNumByConfig(configId) || IsMaxNumByCamp(configId);
    }

    private bool IsMaxNumByCamp(int configId)
    {
        SummonConfig config = SummonUtil.GetConfig(configId);
        return config.totalmaxnumbycamp <= 0 || config.totalmaxnumbycamp > LogicLiveObject.BattleLogic.LogicObjectManager.GetSummonNum(LogicLiveObject.Camp, config.id);
    }

    private bool IsMaxNumByConfig(int configId)
    {
        SummonConfig summonConfig = SummonUtil.GetConfig(configId);
        if (summonConfig.maxnum <= 0)
        {
            return false;
        }
        else
        {
            int num = GetNum(configId);
            return num >= summonConfig.maxnum;
        }
    }

    private bool IsMoreThanMaxNumByConfig(int configId)
    {
        SummonConfig summonConfig = SummonUtil.GetConfig(configId);
        if (summonConfig.maxnum <= 0)
        {
            return false;
        }
        else
        {
            int num = GetNum(configId);
            return num > summonConfig.maxnum;
        }
    }

    private int GetNum(int configId)
    {
        if (_numDic.TryGetValue(configId, out int num))
        {
            return num;
        }
        else
        {
            return 0;
        }
    }

    public void KillAllSummons()
    {
        for (var i = _summonList.Count - 1; i >= 0; i--)
        {
            var logicSummon = _summonList[i];
            logicSummon.Killed();
        }
        _summonList.Clear();
        _numDic.Clear();
    }

    public List<LogicSummon> GetSummonList()
    {
        return _summonList;
    }
}
