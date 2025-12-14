using FightLogic_Hotfix.Scripts.Core.Config;
using FightLogic_Hotfix.Scripts.Data;
using FightLogic_Hotfix.Scripts.LogicObject;
using FightLogic_Model.Scripts.Core.Math.FixedPoint;

public class BattlePlayerLineCtrl : BattlePlayerBaseCtrl
{
    private bool _isNeedCalculateBattleLine = true;//是否需要计算战线
    private Fix64 _battleLineX1;//战线左侧x坐标
    private Fix64 _battleLineX2;//战线右侧x坐标
    private Fix64 _battleLineX2Min;//战线右侧最小坐标
    private Fix64 _battleLineX2Max;//战线右侧最大坐标
    private Fix64 BATTLE_LINE_GAP;
    private readonly Fix64 BATTLE_LINE_UPDATE_TIME = Fix64.One;
    private Fix64 _battleLineUpdateTick = Fix64.Zero;

    protected override void OnInit()
    {
        BATTLE_LINE_GAP = (Fix64)LogicConfigManager.Instance.GameConfig.battlelinegap;
        InitBattleLine();
    }

    protected override void OnDispose()
    {
    }

    public override void Update(Fix64 deltaTime)
    {
        UpdateBattleLine(deltaTime);
    }

    private void InitBattleLine()
    {
        //自己和敌对玩家镜像才需要计算
        _isNeedCalculateBattleLine = _camp == BattleLogic.SelfCamp || (_camp == BattleLogic.EnemyCamp && BattleLogic.BattleType == C_BattleTypeEnum.PVE);
        if (_isNeedCalculateBattleLine)
        {
            FightMapInfo mapInfo = BattleLogic.MapInfo;
            _battleLineX1 = BattleLogic.MirrorComponent.GetMirrorPosByCamp((Fix64)mapInfo.battleLine1, _camp);
            _battleLineX2Min = BattleLogic.MirrorComponent.GetMirrorPosByCamp((Fix64)mapInfo.battleLine2Min, _camp);
            _battleLineX2Max = BattleLogic.MirrorComponent.GetMirrorPosByCamp((Fix64)mapInfo.battleLine2Max, _camp);
            _battleLineX2 = _battleLineX2Min;
        }
    }

    private void UpdateBattleLine(Fix64 deltaTime)
    {
        if (_isNeedCalculateBattleLine)
        {
            _battleLineUpdateTick += deltaTime;
            if (_battleLineUpdateTick >= BATTLE_LINE_UPDATE_TIME)
            {
                _battleLineUpdateTick = Fix64.Zero;
                DoUpdateBattleLine();
            }
        }
    }

    private void DoUpdateBattleLine()
    {
        Fix64 maxX = _battleLineX2Min;
        if (BattleLogic.AllLiveObjects.Count > 0)
        {
            LogicLiveObject liveObject = BattleLogic.LogicObjectManager.GetFrontPet(_camp);
            if (liveObject != null)
            {

                maxX = BattleLogic.MirrorComponent.Add(_camp, liveObject.LogicPosX, BATTLE_LINE_GAP);
                if (BattleLogic.MirrorComponent.IsGreaterByCamp(_camp, maxX, _battleLineX2Max))
                {
                    maxX = _battleLineX2Max;
                }
                else if (BattleLogic.MirrorComponent.IsGreaterByCamp(_camp, _battleLineX2Min, maxX))
                {
                    maxX = _battleLineX2Min;
                }
            }
        }
        if (_battleLineX2 != maxX)
        {
            _battleLineX2 = maxX;
            if (_camp == BattleLogic.SelfCamp)
            {
                BattleLogic.EventComponent.Dispatch(ETModel.EventId.UpdateBattleLinePos);
            }
        }
    }

    public Fix64 BattleLineX1 => _battleLineX1;
    public Fix64 BattleLineX2 => _battleLineX2;
    public Fix64 BattleLineX2Max => _battleLineX2Max;
}
