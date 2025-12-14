using ETModel;
using ETModel.Proto;
using Google.Protobuf.Collections;
using System.Collections.Generic;

public class ResultParamBattleComponent : BattleComponentBase
{
    private RepeatedField<FightParamTypeEnum> _paramTypeList;
    private Dictionary<FightParamTypeEnum, ResultParamListenerBase> _listernerDic;

    protected override void OnDispose()
    {
        if (_listernerDic != null)
        {
            foreach (var listerner in _listernerDic.Values)
            {
                listerner.Dispose();
            }
            _listernerDic.Clear();
        }
    }


    public void SetParams(RepeatedField<FightParamTypeEnum> paramTypeList)
    {
        _paramTypeList = paramTypeList;
        _listernerDic = new Dictionary<FightParamTypeEnum, ResultParamListenerBase>();
        FightParamTypeEnum type;
        ResultParamListenerBase listerner;
        if (_paramTypeList != null)
        {
            for (var i = 0; i < paramTypeList.Count; i++)
            {
                type = paramTypeList[i];
                listerner = InstanceListerner(type);
                listerner.Init(_battleLogic);
                _listernerDic.Add(type, listerner);
            }
        }
    }

    private ResultParamListenerBase InstanceListerner(FightParamTypeEnum type)
    {
        switch (type)
        {
            case FightParamTypeEnum.FptePmBossDamage:
                return new ResultParamListener_BossDamage();
            case FightParamTypeEnum.FpteFriendHelpCard:
                return new ResultParamListener_UseAssistance();
            case FightParamTypeEnum.FpteBossRemainHpRate:
                return new ResultParamListener_BossRemainHpRate();
            case FightParamTypeEnum.FpteFightStar:
                return new ResultParamListener_FightStar();
            default:
                return null;
        }
    }

    public RepeatedField<FightParamDict> GetParamDict()
    {
        RepeatedField<FightParamDict> dictList = new RepeatedField<FightParamDict>();
        FightParamTypeEnum type;
        if (_paramTypeList != null)
        {
            for (var i = 0; i < _paramTypeList.Count; i++)
            {
                type = _paramTypeList[i];
                if (_listernerDic.ContainsKey(type))
                {
                    FightParamDict dict = new FightParamDict();
                    dict.Key = type;
                    dict.Value = _listernerDic[type].GetValue();
                    dictList.Add(dict);
                }
            }
        }
        return dictList;
    }

    public Dictionary<int, bool> GetStarDic()
    {
        if (_listernerDic.TryGetValue(FightParamTypeEnum.FpteFightStar, out ResultParamListenerBase listener))
        {
            ResultParamListener_FightStar starListener = listener as ResultParamListener_FightStar;
            return starListener.GetStarDic();
        }
        return null;
    }

    public int GetStarNum()
    {
        if (_listernerDic.TryGetValue(FightParamTypeEnum.FpteFightStar, out ResultParamListenerBase listener))
        {
            ResultParamListener_FightStar starListener = listener as ResultParamListener_FightStar;
            return (int)starListener.GetValue();
        }
        return 0;
    }
}
