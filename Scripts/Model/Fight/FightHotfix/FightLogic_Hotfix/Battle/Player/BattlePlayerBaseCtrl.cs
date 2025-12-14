using FightLogic_Hotfix.Scripts.Battle;
using FightLogic_Hotfix.Scripts.Data;
using FightLogic_Model.Scripts.Core.Math.FixedPoint;

public class BattlePlayerBaseCtrl
{
    protected BattlePlayer _battlePlayer;
    protected CampEnum _camp;
    protected virtual void OnInit() { }
    protected virtual void OnDispose() { }
    public virtual void Update(Fix64 deltaTime) { }

    public void Init(BattlePlayer battlePlayer, CampEnum camp)
    {
        _battlePlayer = battlePlayer;
        _camp = camp;
        OnInit();
    }

    public void Dispose()
    {
        OnDispose();
        _battlePlayer = null;
    }

    protected C_BattlePlayerInfo PlayerInfo => _battlePlayer.PlayerInfo;
    protected BattleLogic BattleLogic => _battlePlayer.BattleLogic;
}
