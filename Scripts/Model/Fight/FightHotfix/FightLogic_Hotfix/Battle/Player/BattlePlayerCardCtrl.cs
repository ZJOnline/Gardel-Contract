using FightLogic_Hotfix.Scripts.Data;
using FightLogic_Hotfix.Scripts.Data.LogicData;
using FightLogic_Model.Scripts.Core.Math.FixedPoint;
using System.Collections.Generic;
using System.Linq;

public class BattlePlayerCardCtrl : BattlePlayerBaseCtrl
{
    //所有卡牌
    private List<LogicPetData> _allCardList;
    //还持有的卡牌
    private List<LogicPetData> _remainCardList;
    //已使用的卡牌
    private List<LogicPetData> _usedCardList;
    //助战的宠物卡牌
    private List<LogicPetData> _friendCardList;
    //是否已点击过助战
    private bool _isUsedFriendPets;
    private Fix64 _dropPetCdTick;

    protected override void OnInit()
    {
        _dropPetCdTick = Fix64.Zero;
        InitCards();
    }

    protected override void OnDispose()
    {
        _remainCardList.Clear();
        _usedCardList.Clear();
        _friendCardList.Clear();
    }

    public override void Update(Fix64 deltaTime)
    {
        UpdateDropPetTick(deltaTime);
    }

    private void InitCards()
    {
        _allCardList = new List<LogicPetData>();
        _remainCardList = new List<LogicPetData>();
        _usedCardList = new List<LogicPetData>();
        List<LogicPetData> list = PlayerInfo.petList;
        LogicPetData logicPetData;
        //自己宠物
        for (var i = 0; i < list.Count; i++)
        {
            logicPetData = list[i];
            AdjustProperty(logicPetData);
            _remainCardList.Add(logicPetData);
            _allCardList.Add(logicPetData);
        }

        //助阵宠物
        _friendCardList = new List<LogicPetData>();
        list = PlayerInfo.friendHelpPets;
        if (PlayerInfo.friendHelpPets != null)
        {
            for (var i = 0; i < list.Count; i++)
            {
                logicPetData = list[i];
                AdjustProperty(logicPetData);
                _friendCardList.Add(logicPetData);
            }
        }
    }

    /// <summary>
    /// 属性修正
    /// </summary>
    /// <param name="battlePetData"></param>
    private void AdjustProperty(LogicPetData logicPetData)
    {
        if (logicPetData.property == null)
        {
            //阵营加成
            var extPro = BattleLogic.GetExtendPropertyByCamp(_camp);
            PropertyUtil.AddPetProperty(logicPetData.initProValueDic, logicPetData.initProPersentDic, extPro);

            //最终属性
            logicPetData.property = PropertyUtil.GetFinalAttribute(logicPetData.initProValueDic, logicPetData.initProPersentDic);
        }

        //当前血量
        logicPetData.curHp = logicPetData.property[AttributeEnum.Health] * logicPetData.initCurHpRate;
    }

    private void UpdateDropPetTick(Fix64 deltaTime)
    {
        if (_dropPetCdTick > Fix64.Zero)
        {
            _dropPetCdTick -= deltaTime;
            if (_dropPetCdTick <= Fix64.Zero)
            {
                if (_camp == BattleLogic.SelfCamp)
                {
                    BattleLogic.EventComponent.Dispatch(ETModel.EventId.DropSelfPetCDEnd);
                }
            }
        }
    }

    public LogicPetData GetRemainCard(string petIndex)
    {
        return _remainCardList.FirstOrDefault(data => data.petIndex == petIndex);
    }

    public void RemoveCard(LogicPetData cardData)
    {
        _dropPetCdTick = BattleLogic.DragDropPetCD;
        if (_camp == BattleLogic.SelfCamp)
        {
            BattleLogic.EventComponent.Dispatch(ETModel.EventId.DropSelfPetCDBegin);
        }

        _remainCardList.Remove(cardData);
        _usedCardList.Add(cardData);
    }

    public void UseAssistance()
    {
        if (HasFriendPets && !_isUsedFriendPets)
        {
            _isUsedFriendPets = true;
            _remainCardList.InsertRange(0, _friendCardList);
            _allCardList.AddRange(_friendCardList);
            if (_camp == BattleLogic.SelfCamp)
            {
                BattleLogic.EventComponent.Dispatch(ETModel.EventId.UseAssistance);
                BattleLogic.EventComponent.Dispatch(ETModel.EventId.PetCardsAdd, _friendCardList);
            }
        }
    }

    public bool HasFriendPets => _friendCardList.Count > 0;
    public bool IsUsedFriendPets => _isUsedFriendPets;
    public Fix64 DropPetCDTick => Fix64.Clamp(_dropPetCdTick, Fix64.Zero, BattleLogic.DragDropPetCD);
    public List<LogicPetData> AllCardList => _allCardList;
    public List<LogicPetData> RemainCardList => _remainCardList;
    public List<LogicPetData> UsedCardList => _usedCardList;

}
