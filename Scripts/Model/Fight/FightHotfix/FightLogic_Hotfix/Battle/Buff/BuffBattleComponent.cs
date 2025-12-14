using ETModel;
using Excel;
using FightLogic_Hotfix.Scripts.Core.Config;
using FightLogic_Hotfix.Scripts.Data;
using FightLogic_Hotfix.Scripts.LogicObject;
using FightLogic_Model.Scripts.Core.Math;
using FightLogic_Model.Scripts.Core.Math.FixedPoint;
using System;
using System.Collections.Generic;
using System.Linq;

public class BuffBattleComponent : BattleComponentBase
{
    private Dictionary<CampEnum, DictList<int, int>> _preBornBuffDic;//出生前阵营buff
    private Dictionary<CampEnum, DictList<int, int>> _postBornBuffDic;//出生后阵营buff
    private Dictionary<CampEnum, Dictionary<int, int>> _displayBuffDic;//显示在战斗界面的buff数据
    private HashSet<string> _buffFightUIEffectSet;
    private List<List<int>> _globleBuffDataList;

    protected override void OnInit()
    {
        _preBornBuffDic = new Dictionary<CampEnum, DictList<int, int>>();
        _postBornBuffDic = new Dictionary<CampEnum, DictList<int, int>>();
        _displayBuffDic = new Dictionary<CampEnum, Dictionary<int, int>>();
        _buffFightUIEffectSet = new HashSet<string>();
        _globleBuffDataList = LogicConfigManager.Instance.GameConfig.battlegloblebuff.ToList();
    }

    protected override void OnDispose()
    {
        _preBornBuffDic.Clear();
        _preBornBuffDic = null;
        _postBornBuffDic.Clear();
        _postBornBuffDic = null;
        _displayBuffDic.Clear();
        _displayBuffDic = null;
        _buffFightUIEffectSet.Clear();
        _buffFightUIEffectSet = null;
    }

    public void OnUpdate(Fix64 deltaTime)
    {
        if (_globleBuffDataList.Count > 0)
        {
            var data = _globleBuffDataList[0];
            if (_battleLogic.BattleTime > data[0])
            {
                _globleBuffDataList.RemoveAt(0);
                int buffId = data[1];
                AddBuff(CampEnum.Blue, buffId, 1);
                AddBuff(CampEnum.Red, buffId, 1);

                var allLiveObjects = _battleLogic.AllLiveObjects;
                for (var i = 0; i < allLiveObjects.Count; i++)
                {
                    var liveObject = allLiveObjects.GetValueByIndex(i);
                    BuffProcessor.AttachBuff(liveObject, buffId, liveObject, 1);
                }
            }
        }
    }

    public void SetData()
    {
        //初始阵营buff
        var fightMakeId = _battleLogic.FightStartData.fightMakeId;
        FightMakeBuff fightMakeBuffCfg = LogicConfigManager.Instance.FightMakeBuff_id[fightMakeId];
        if (fightMakeBuffCfg != null)
        {
            AddBuffList(_battleLogic.SelfCamp, fightMakeBuffCfg.selfbuffs);
            AddBuffList(_battleLogic.EnemyCamp, fightMakeBuffCfg.enemybuffs);
        }

        //战斗外附加buff
        var extendInfo = _battleLogic.FightStartData.campExtendInfo;
        if (extendInfo != null)
        {
            foreach (var kv in extendInfo)
            {
                if (kv.Value.extendBuff == null)
                    continue;
                AddBuffDictList(kv.Key, kv.Value.extendBuff);
                for (var i = 0; i < kv.Value.extendBuff.Count; i++)
                {
                    int buffId = kv.Value.extendBuff.GetKeyByIndex(i);
                    var effectConfig = LogicConfigManager.Instance.GetExcelData<BuffFightUIEffect>()["id"][buffId];
                    if (effectConfig != null)
                    {
                        _buffFightUIEffectSet.Add(effectConfig.effect);
                    }
                }
            }
        }

        //羁绊buff
        AddBuffDic(_battleLogic.BondComponent.BondBuffDic);

        InitAllDisplayDic();
    }


    private void AddBuffDic(Dictionary<CampEnum, DictList<int, int>> addDic)
    {
        if (addDic == null || addDic.Count == 0)
        {
            return;
        }

        foreach (var kv in addDic)
        {
            CampEnum camp = kv.Key;
            DictList<int, int> dic = kv.Value;
            AddBuffDictList(camp, dic);
        }
    }

    private void AddBuffDictList(CampEnum camp, DictList<int, int> buffDictList)
    {
        if (buffDictList == null)
            return;
        for (int i = 0, count = buffDictList.Count; i < count; i++)
        {
            int buffId = buffDictList.GetKeyByIndex(i);
            int buffCount = buffDictList.GetValueByIndex(i);
            AddBuff(camp, buffId, buffCount);
        }
    }

    private void AddBuffList(CampEnum camp, List<int> buffList)
    {
        if (buffList == null)
            return;
        for (var i = 0; i < buffList.Count; i++)
        {
            AddBuff(camp, buffList[i], 1);
        }
    }

    private void AddBuff(CampEnum camp, int buffId, int buffCount)
    {
        if (buffId <= 0)
            return;
        BuffConfig config = LogicConfigManager.Instance.BuffConfig_id[buffId];
        if (config == null)
            return;
        if (config.isprebornattach)
        {
            AddBuffToDic(camp, buffId, buffCount, _preBornBuffDic);
        }
        else
        {
            AddBuffToDic(camp, buffId, buffCount, _postBornBuffDic);
        }
    }

    private void AddBuffToDic(CampEnum camp, int buffId, int buffCount, Dictionary<CampEnum, DictList<int, int>> dic)
    {
        if (!dic.TryGetValue(camp, out DictList<int, int> subDic))
        {
            subDic = new DictList<int, int>();
            dic[camp] = subDic;
        }
        if (subDic.TryGetValue(buffId, out int count))
        {
            subDic[buffId] = buffCount + count;
        }
        else
        {
            subDic[buffId] = Math.Max(1, buffCount);
        }
    }

    private void InitAllDisplayDic()
    {
        InitDisplayDic(_preBornBuffDic);
        InitDisplayDic(_postBornBuffDic);
    }

    private void InitDisplayDic(Dictionary<CampEnum, DictList<int, int>> buffDic)
    {
        foreach (var kv in buffDic)
        {
            CampEnum camp = kv.Key;
            DictList<int, int> buffSubDic = kv.Value;
            for (int i = 0, count = buffSubDic.Count; i < count; i++)
            {
                int buffId = buffSubDic.GetKeyByIndex(i);
                int buffCount = buffSubDic.GetValueByIndex(i);
                SetDisplayBuff(camp, buffId, buffCount);
            }
        }
    }

    private bool SetDisplayBuff(CampEnum camp, int buffId, int buffCount)
    {
        BuffDisplayCfg displayCfg = LogicConfigManager.Instance.BuffDisplayCfg_id[buffId];
        if (displayCfg != null && displayCfg.isshowinfight)
        {
            if (!_displayBuffDic.TryGetValue(camp, out Dictionary<int, int> subDic))
            {
                subDic = new Dictionary<int, int>();
                _displayBuffDic[camp] = subDic;
            }
            subDic[buffId] = buffCount;
            return true;
        }
        return false;
    }

    public void UpdateDisplayBuff(CampEnum camp, int buffId, int buffCount)
    {
        bool isSucc = SetDisplayBuff(camp, buffId, buffCount);
        if (isSucc)
        {
            _battleLogic.EventComponent.Dispatch(EventId.UpdateOrAddBuffDisplay, camp, buffId, buffCount);
        }
    }

    public void AttachBuff(LogicObjectBase logicObject, bool isPreBorn)
    {
        var buffDic = isPreBorn ? _preBornBuffDic : _postBornBuffDic;
        if (logicObject is LogicPet logicPet)
        {
            if (buffDic.TryGetValue(logicObject.Camp, out DictList<int, int> subDic))
            {
                for (int i = 0, count = subDic.Count; i < count; i++)
                {
                    int buffId = subDic.GetKeyByIndex(i);
                    int buffCount = subDic.GetValueByIndex(i);
                    BuffProcessor.AttachBuff(logicPet, buffId, logicPet, buffCount);
                }
            }
        }
    }


    public Dictionary<CampEnum, Dictionary<int, int>> DisplayBuffDic => _displayBuffDic;
    public HashSet<string> BuffFightUIEffectSet => _buffFightUIEffectSet;
}
