using ETModel;
using FightLogic_Hotfix.Scripts.Data;
using System.Collections.Generic;

public class OfflineBattleComponent : BattleComponentBase
{
    private Dictionary<CampEnum, bool> _offlineDic;//双方掉线状态

    protected override void OnInit()
    {
        InitOfflineDic();
    }
    protected override void OnDispose()
    {
        DisposeOfflineDic();
    }

    private void InitOfflineDic()
    {
        _offlineDic = new Dictionary<CampEnum, bool>();
        _offlineDic[CampEnum.Blue] = false;
        _offlineDic[CampEnum.Red] = false;
    }

    private void DisposeOfflineDic()
    {
        _offlineDic.Clear();
        _offlineDic = null;
    }

    public void SetOfflineStateChange(CampEnum camp, bool isOffline)
    {
        _offlineDic[camp] = isOffline;
        if (_offlineDic[CampEnum.Blue] && _offlineDic[CampEnum.Red])
        {
            _battleLogic.EventComponent.Dispatch(EventId.BothOfflineInFight);
        }
    }
}
