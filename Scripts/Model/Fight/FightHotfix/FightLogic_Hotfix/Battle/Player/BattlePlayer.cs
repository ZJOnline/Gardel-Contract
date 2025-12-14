using FightLogic_Hotfix.Scripts.Battle;
using FightLogic_Hotfix.Scripts.Core.Config;
using FightLogic_Hotfix.Scripts.Data;
using FightLogic_Hotfix.Scripts.Data.LogicData;
using FightLogic_Hotfix.Scripts.LogicObject;
using FightLogic_Hotfix.Scripts.Skill;
using FightLogic_Model.Scripts.Core.Math.FixedPoint;
using System.Collections.Generic;
using System.Linq;

/// <summary>
/// 战斗玩家数据管理
/// </summary>
public class BattlePlayer
{
    private BattleLogic _battleLogic;
    //阵营
    private CampEnum _camp;
    private C_BattlePlayerInfo _battlePlayerInfo;
    //玩家基础数据
    private C_PlayerBaseInfo _playerBaseInfo;
    //虚拟玩家，用于释放技能
    private LogicPlayer _logicPlayer;

    private BattlePlayerCardCtrl _cardCtrl;
    private BattlePlayerSkillCtrl _skillCtrl;
    private BattlePlayerLineCtrl _lineCtrl;
    private BattlePlayerAutoFightCtrl _autoFightCtrl;

    public BattlePlayer(BattleLogic battleLogic, C_BattlePlayerInfo battlePlayerInfo)
    {
        _battleLogic = battleLogic;
        _battlePlayerInfo = battlePlayerInfo;
        _camp = battlePlayerInfo.camp;
        _playerBaseInfo = battlePlayerInfo.playerBaseInfo;

        InitCtrls();
        InitLogicPlayer();
    }

    public void Dispose()
    {
        DisposeCtrls();
        _logicPlayer.OnDispose();
        _logicPlayer = null;
        _battleLogic = null;
    }

    private void InitCtrls()
    {
        _cardCtrl = InitCtrl<BattlePlayerCardCtrl>();
        _skillCtrl = InitCtrl<BattlePlayerSkillCtrl>();
        _lineCtrl = InitCtrl<BattlePlayerLineCtrl>();
        _autoFightCtrl = InitCtrl<BattlePlayerAutoFightCtrl>();
    }

    private void DisposeCtrls()
    {
        _cardCtrl.Dispose();
        _skillCtrl.Dispose();
        _lineCtrl.Dispose();
        _autoFightCtrl.Dispose();
        _cardCtrl = null;
        _skillCtrl = null;
        _lineCtrl = null;
        _autoFightCtrl = null;
    }

    private T InitCtrl<T>() where T : BattlePlayerBaseCtrl, new()
    {
        T ctrl = new T();
        ctrl.Init(this, _camp);
        return ctrl;
    }

    public void Update(Fix64 deltaTime)
    {
        _cardCtrl.Update(deltaTime);
        _lineCtrl.Update(deltaTime);
        _autoFightCtrl.Update(deltaTime);
    }

    #region 宠物阵容
    public LogicPetData GetRemainCard(string petIndex)
    {
        return _cardCtrl.GetRemainCard(petIndex);
    }

    public void RemoveCard(LogicPetData cardData)
    {
        _cardCtrl.RemoveCard(cardData);
    }

    public void UseAssistance()
    {
        _cardCtrl.UseAssistance();
    }

    public Fix64 DropPetCDTick => _cardCtrl.DropPetCDTick;
    public bool HasFriendPets => _cardCtrl.HasFriendPets;
    public bool IsUsedFriendPets => _cardCtrl.IsUsedFriendPets;
    public List<LogicPetData> AllCardList => _cardCtrl.AllCardList;
    public List<LogicPetData> RemainCardList => _cardCtrl.RemainCardList;
    public List<LogicPetData> UsedCardList => _cardCtrl.UsedCardList;

    #endregion



    #region 托管
    public bool IsAuto => _autoFightCtrl.IsAuto;
    public bool CanManual => _autoFightCtrl.CanManual;

    public void SetOffline(bool isOffline)
    {
        _autoFightCtrl.SetOffline(isOffline);
    }
    #endregion

    #region 战线
    public Fix64 BattleLineX1 => _lineCtrl.BattleLineX1;
    public Fix64 BattleLineX2 => _lineCtrl.BattleLineX2;
    public Fix64 BattleLineX2Max => _lineCtrl.BattleLineX2Max;
    #endregion


    #region 玩家技能
    private void InitLogicPlayer()
    {
        LogicPlayerData data = new LogicPlayerData();
        data.camp = _camp;
        data.skillList = _skillCtrl.SkillList;
        _logicPlayer = _battleLogic.CreateLogicObject(data) as LogicPlayer;
    }

    public void UseSkill(int skillId, FixVector3 pos)
    {
        _skillCtrl.UseSkill(skillId, pos);
    }

    public bool IsSkillCanUse(int skillId)
    {
        return _skillCtrl.IsSkillCanUse(skillId);
    }

    public List<PetSkillData> SkillList => _skillCtrl.SkillList;
    #endregion

    #region 玩家基础数据
    public C_PlayerBaseInfo PlayerBaseInfo => _playerBaseInfo;
    #endregion

    public C_BattlePlayerInfo PlayerInfo => _battlePlayerInfo;
    public BattleLogic BattleLogic => _battleLogic;
    public LogicPlayer LogicPlayer => _logicPlayer;
}
