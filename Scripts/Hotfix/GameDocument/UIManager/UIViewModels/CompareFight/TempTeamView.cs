using UnityEngine;
using UnityEngine.UI;
using ETModel;
using ETHotfix.GameManager;
using ETHotfix.Proto;
using GameClass;
using System.Collections.Generic;
using System.Linq;
using System;
using Google.Protobuf.Collections;
using ETHotfix.PetUtils;

namespace ETHotfix
{
    [UIViewModel("TempTeamView", EnumUIType.Window)]
    public partial class TempTeamView : UIViewModelBase, IPrepareWar
    {
        private TempTeamManager tempManager => GameDocument.Instance.TempTeamManager;
        private PrepareWarManager prepareWarManager => GameDocument.Instance.PrepareWarManager;
        private PetViewManager petViewManager => GameDocument.Instance.PetViewManager;

        private Canvas canvas;
        private GameObject TempItem;
        private List<IPetDisplay> PetList;

        public Dictionary<int, PrepareWarItem> prepareWarItems = new Dictionary<int, PrepareWarItem>();
        public Dictionary<int, PrepareWarSkillItem> preparewarSkillItemsDic = new Dictionary<int, PrepareWarSkillItem>();
        public List<PrepareWarSkillItem> prepareWarSkillItems = new List<PrepareWarSkillItem>();

        List<IBasePet> resonanceList = new List<IBasePet>();
        List<VibrationInfo> enableVibrationInfoList = new List<VibrationInfo>();
        List<VibrationInfo> disableVibrationInfoList = new List<VibrationInfo>();

        public int UnlockPosition
        {
            get
            {
                if (CurViewEnum == TeamTypeEnum.TteTheWar)
                {
                    return GameDocument.Instance.TheWarManager.Environment.StationSlotMaxCount;
                }
                else
                {
                    return prepareWarManager.UnlockPosition;
                }
            }
        }

        public PrepareWarType viewType => PrepareWarType.PreparWar;

        public List<string> InbattlePetIdList
        {
            get => inbattlePetIdList;
        }
        List<string> inbattlePetIdList = new List<string>();
        private List<int> InbattlePetConfigId = new List<int>();

        private TeamNumEnum CurrentTeamNum = TeamNumEnum.TneTeamNull;
        private TeamTypeEnum CurViewEnum;
        private BattleSubTypeEnum CurBattleType;
        private Func<TeamNumEnum, RepeatedField<PositionPetMap>, RepeatedField<SkillMap>, long, bool> Fun_Check;
        private Action Action_Close;

        private long SumPower = 0;
        private TeamInfo CurTeamInfo;

        protected override void OnAwake()
        {
            canvas = GameDocument.Instance.UIManager.UIRootCanvas;
            TeamTogglesParent_ToggleGroup.gameObject.SetActive(false);
            foreach (var toggle in CustomToggle_CommToggle)
            {
                toggle.ChoesAction = OnToggleChoose;
            }
            CurrencyBar.SetType(MoneyType.Gold);
            CurrencyBar1.SetType(MoneyType.Diamond);
            BackBtn_ButtonEx.onClick.Add(() =>
            {
                if (SaveTeamInfo_ButtonEx.interactable)
                {
                    MessageBox.Invoke(GameDocument.Instance.StrLib[333], GameDocument.Instance.StrLib[172], MessageBox.MessageBoxStyleFlag.BTN_OK | MessageBox.MessageBoxStyleFlag.BTN_CANCEL, (style) =>
                    {
                        if (style == MessageBox.MessageBoxStyleFlag.BTN_CANCEL)
                        {
                            Action_Close?.Invoke();
                            Hide();
                        }
                        else
                        {
                            SaveCurrentSet();
                            Action_Close?.Invoke();
                            Hide();
                        }
                    }, GameDocument.Instance.StrLib[1061], GameDocument.Instance.StrLib[1060]);
                }
                else
                {
                    Action_Close?.Invoke();
                    Hide();
                }
                var view = GameDocument.Instance.UIManager.GetUIViewModel<PlayerSkillView>();
                if (view != null && view.UIState == EnumViewState.Shown)
                {
                    view.Hide();
                }
            });
            SaveTeamInfo_ButtonEx.onClick.Add(SaveCurrentSet);
            InitCenter();
        }

        /// <summary>
        /// 保存当前设置
        /// </summary>
        private void SaveCurrentSet()
        {
            GetTempData(out RepeatedField<PositionPetMap> petMap, out RepeatedField<SkillMap> skillMap);
            bool cansave = false;
            if (Fun_Check != null)
            {
                cansave = Fun_Check.Invoke(CurrentTeamNum, petMap, skillMap, SumPower);
            }
            if (cansave)
            {
                tempManager.SaveTempData(CurrentTeamNum, petMap, skillMap, SumPower);
                InitOneTeam(tempManager.GetTempTeamInfo(CurrentTeamNum));
                FilterAction();
            }
            else
            {
                Debug.Log("不能保存,如果没有提示在处理判断的地方加");
            }
        }

        protected override void OnShow()
        {

        }

        protected override void OnDispose()
        {
            foreach (var item in prepareWarItems.Values)
            {
                WarItemRemoveEvent(item);
            }
        }

        public void Init(BattleSubTypeEnum battleType, TeamNumEnum teamNum, Func<TeamNumEnum, RepeatedField<PositionPetMap>, RepeatedField<SkillMap>, long, bool> func, Action closecall)
        {
            CurrentTeamNum = teamNum;
            CurViewEnum = prepareWarManager.GetTeamTypeByTeamNumer(CurrentTeamNum);
            CurBattleType = battleType;
            Fun_Check = func;
            Action_Close = closecall;
            TeamInfo info = tempManager.GetTempTeamInfo(CurrentTeamNum);
            if (info != null)
            {
                InitOneTeam(info);
            }
            else if (prepareWarManager.AllTeams.ContainsKey(CurrentTeamNum))
            {
                InitOneTeam(prepareWarManager.AllTeams[CurrentTeamNum]);
            }
            else
            {
                //没有编队，询问是否使用主线编队
                MessageBox.Invoke(GameDocument.Instance.StrLib[333], GameDocument.Instance.StrLib[1098], MessageBox.MessageBoxStyleFlag.BTN_CANCEL | MessageBox.MessageBoxStyleFlag.BTN_OK, (it) =>
                {
                    if (it == MessageBox.MessageBoxStyleFlag.BTN_OK)
                    {
                        InitOneTeam(prepareWarManager.GetBestFightTeam());
                    }
                });
            }
            CustomToggle_CommToggle[0].ChoesIt();
        }

        private void InitOneTeam(TeamInfo teamInfo)
        {
            inbattlePetIdList.Clear();
            InbattlePetConfigId.Clear();

            CurTeamInfo = teamInfo;
            foreach (var item in prepareWarItems.Keys)
            {
                bool flag = false;
                foreach (var Petitem in CurTeamInfo.PetMap)
                {
                    if (Petitem != null && item == Petitem.Position)
                    {
                        inbattlePetIdList.Add(Petitem.PetIdx);
                        var petinfo = petViewManager.FindPetInfoByIdx(Petitem.PetIdx);
                        if (petinfo != null)
                        {
                            InbattlePetConfigId.Add(petinfo.Id);
                        }
                        prepareWarItems[item].SetData(Petitem.PetIdx, UnlockPosition, CurViewEnum);
                        flag = true;
                        break;
                    }
                }
                if (flag == false)
                {
                    prepareWarItems[item].SetData(string.Empty, UnlockPosition, CurViewEnum);
                }
            }
            if (preparewarSkillItemsDic.Count == 2)
            {
                preparewarSkillItemsDic[1].setSkill(CurTeamInfo.LinkSkillId1, prepareWarSkillItems);
                preparewarSkillItemsDic[1].ClickAction = SkillClickAction;
                preparewarSkillItemsDic[2].setSkill(CurTeamInfo.LinkSkillId2, prepareWarSkillItems);
                preparewarSkillItemsDic[2].ClickAction = SkillClickAction;
            }
            BattlePow();
        }

        private void OnToggleChoose(object arg1, bool select)
        {
            if (select)
            {
                PetList = petViewManager.FindPetsByType((int)arg1).Select(s => s.GetPetInfo() as IPetDisplay).ToList();
            }
            PrepareScrollView_LoopListView.gameObject.SetActive(PetList.Count > 0);
            TheWarNoItemTip.gameObject.SetActive(PetList.Count == 0);
            FilterAction();
        }

        private void InitCenter()
        {
            prepareWarItems.Clear();
            for (int i = (int)TeamPetPositionEnum.TppePosition1; i <= (int)TeamPetPositionEnum.TppePosition15; i++)
            {
                PrepareWarItem item = CreateChildController<PrepareWarItem>(PrepareWarItem.AssetList.PrepareWarItem, CenterGird.transform);
                item.InitPos(i);
                prepareWarItems.Add(i, item);
                item.OnClickAction = OnClickRemovePet;
                WarItemAddEvent(item);
            }
            preparewarSkillItemsDic.Clear();
            prepareWarSkillItems.Clear();
            for (TeamSkillPositionEnum i = TeamSkillPositionEnum.TspePosition1; i <= TeamSkillPositionEnum.TspePosition2; i++)
            {
                var skillItem = CreateChildController<PrepareWarSkillItem>(PrepareWarSkillItem.AssetList.PrepareWarSkillItem, SkillGrid.transform);
                skillItem.InitPos((int)i);
                skillItem.ClickAction = SkillItemClick;
                preparewarSkillItemsDic.Add((int)i, skillItem);
                prepareWarSkillItems.Add(skillItem);
            }
        }

        private void OnClickRemovePet(PrepareWarItem item, int pos)
        {
            if (item != null && item.petInfo != null)
            {
                AudioManager.PlaySound(29);
                if (TempItem != null)
                {
                    GameObject.Destroy(TempItem);
                }
                inbattlePetIdList.Remove(item.petInfo.InsId);
                InbattlePetConfigId.Remove(item.petInfo.Id);
                prepareWarItems[pos].SetData(string.Empty, UnlockPosition, CurViewEnum);
                FilterAction();
                RemoveImage.gameObject.SetActive(false);
            }
        }

        public void SkillItemClick(PrepareWarSkillItem warSkillItem)
        {

        }

        private void ClickAction(PreparWarPetItem item)
        {
            BondController.isShowEffect = true;
            var InBattle = InbattlePetIdList.Contains(item.pet.InsId);
            if (InbattlePetConfigId.Contains(item.pet.Id) && InBattle == false)
            {
                TipsView.ShowTipsView(GameDocument.Instance.StrLib[6165]);
                return;
            }
            if (InBattle)
            {
                if (item != null && item.pet != null && item.InbattleOtherflag == false)
                {
                    for (int i = (int)TeamPetPositionEnum.TppePosition1; i <= (int)TeamPetPositionEnum.TppePosition15; i++)
                    {
                        if (prepareWarItems[i].petInfo != null && prepareWarItems[i].petInfo.InsId.Equals(item.pet.InsId))
                        {
                            AudioManager.PlaySound(88);
                            InbattlePetIdList.Remove(prepareWarItems[i].petInfo.InsId);
                            InbattlePetConfigId.Remove(prepareWarItems[i].petInfo.Id);
                            prepareWarItems[i].SetData(string.Empty, UnlockPosition, CurViewEnum);
                            break;
                        }
                    }
                }
            }
            else
            {
                if (item != null && item.pet != null && item.InbattleOtherflag == false)
                {
                    for (int i = (int)TeamPetPositionEnum.TppePosition1; i <= (int)TeamPetPositionEnum.TppePosition15; i++)
                    {
                        var UnLockCount = UnlockPosition;
                        if (CurViewEnum == TeamTypeEnum.TteTheWar)
                        {
                            if (i <= UnLockCount)
                            {
                                if (prepareWarItems[i].petInfo == null && !InbattlePetIdList.Contains(item.pet.InsId))
                                {
                                    AudioManager.PlaySound(87);
                                    /////注释掉【远征驻防的宠灵修改为可放入编队中】
                                    //if (item.pet is TheWarUtils.TheWarPetDisplay a && a.RawData.IsResident)
                                    //{
                                    //    TipsView.ShowTipsView(GameDocument.Instance.StrLib[4051]);
                                    //    break;
                                    //}
                                    InbattlePetIdList.Add(item.pet.InsId);
                                    InbattlePetConfigId.Add(item.pet.Id);
                                    prepareWarItems[i].SetTheWarPetData(item.pet.InsId);
                                    break;
                                }
                            }
                            else
                            {
                                AudioManager.PlaySound(7);
                                TipsView.ShowTipsView(GameDocument.Instance.StrLib[10057]);
                                break;
                            }
                        }
                        else
                        {
                            if (i <= UnLockCount)
                            {
                                if (prepareWarItems[i].petInfo == null && !InbattlePetIdList.Contains(item.pet.InsId))
                                {
                                    AudioManager.PlaySound(87);
                                    InbattlePetIdList.Add(item.pet.InsId);
                                    InbattlePetConfigId.Add(item.pet.Id);
                                    prepareWarItems[i].SetData(item.pet.InsId, UnlockPosition, CurViewEnum);
                                    break;
                                }
                            }
                            else
                            {
                                //todo 
                                AudioManager.PlaySound(7);
                                TipsView.ShowTipsView(GameDocument.Instance.StrLib[10057]);
                                break;
                            }
                        }
                    }
                }
            }
            item.InBattle(item.pet);//选中状态
            FilterAction();
        }

        private void LongAction(PreparWarPetItem item)
        {
            if (item.pet != null)
            {
                GameDocument.Instance.UIManager.ShowUI<PetBriefIinformation>().SetPetConfigId(item.pet.Id);
            }
        }

        /// <summary>
        ///  PrepareWarItem 添加事件
        /// </summary>
        private void WarItemAddEvent(PrepareWarItem item)
        {
            item.OnItemDrag += Item_OnItemDrag;
            item.OnItemBeginDrag += Item_OnItemBeginDrag;
            item.OnItemEndDrag += Item_OnItemEndDrag;
        }

        public void SkillClickAction(PrepareWarSkillItem skillItem)
        {
            List<PrepareSkillSlot> skillSlots = new List<PrepareSkillSlot>();
            foreach (var item in preparewarSkillItemsDic.Keys)
            {
                skillSlots.Add(new PrepareSkillSlot(item, preparewarSkillItemsDic[item].SkillId, skillSlots));
            }
            var view = GameDocument.Instance.UIManager.ShowUI<PlayerSkillView>();
            if (view != null)
            {
                view.SetData(skillSlots, CurViewEnum, CurBattleType);
            }
        }

        /// <summary>
        /// PrepareWarItem 移除事件
        /// </summary>
        /// <param name="item"></param>
        private void WarItemRemoveEvent(PrepareWarItem item)
        {
            item.OnItemDrag -= Item_OnItemDrag;
            item.OnItemBeginDrag -= Item_OnItemBeginDrag;
            item.OnItemEndDrag -= Item_OnItemEndDrag;
        }

        bool isBegin = false;
        private void Item_OnItemBeginDrag(UnityEngine.EventSystems.BaseEventData eventData, PrepareWarItem sender)
        {
            isBegin = true;
            if (eventData is UnityEngine.EventSystems.PointerEventData pointer)
            {
                if (TempItem == null)
                {
                    TempItem = CreateTemp(sender.gameObject);
                    RemoveImage.gameObject.SetActive(true);
                }
            }
        }

        /// <summary>
        /// 创建移动的零时Item
        /// </summary>
        /// <param name="petIdx"></param>
        /// <returns></returns>
        private GameObject CreateTemp(GameObject petItem)
        {
            var go = GameObject.Instantiate(petItem, canvas.transform);
            go.GetComponent<Graphic>().raycastTarget = false;
            (go.transform as RectTransform).sizeDelta = new Vector2(88f, 88f);
            return go;
        }

        private void Item_OnItemDrag(UnityEngine.EventSystems.BaseEventData eventData, PrepareWarItem sender)
        {
            if (eventData is UnityEngine.EventSystems.PointerEventData pointer)
            {
                if (isBegin == false)
                {
                    return;
                }
                Vector2 pos;
                if (RectTransformUtility.ScreenPointToLocalPointInRectangle(canvas.transform as RectTransform, Input.mousePosition, canvas.worldCamera, out pos))
                {
                    sender.PetItemImage.transform.parent.gameObject.SetActive(false);
                    if (TempItem != null)
                    {
                        TempItem.gameObject.transform.localPosition = pos;
                    }
                }
            }
        }

        private void Item_OnItemEndDrag(UnityEngine.EventSystems.BaseEventData eventData, PrepareWarItem sender)
        {
            isBegin = false;
            if (eventData is UnityEngine.EventSystems.PointerEventData pointer)
            {
                if (TempItem != null)
                {
                    GameObject.Destroy(TempItem);
                    TempItem = null;
                    if (null != pointer.pointerCurrentRaycast.gameObject)
                    {
                        if (pointer.pointerCurrentRaycast.gameObject == RemoveImage.gameObject)
                        {
                            foreach (var item in prepareWarItems.Keys)
                            {
                                if (sender.CurPos == item)
                                {
                                    AudioManager.PlaySound(88);
                                    inbattlePetIdList.Remove(prepareWarItems[item].petInfo.InsId);
                                    InbattlePetConfigId.Remove(prepareWarItems[item].petInfo.Id);
                                    prepareWarItems[item].SetData(string.Empty, UnlockPosition, CurViewEnum);
                                    break;
                                }
                            }
                        }
                        else
                        {
                            bool flag = false;
                            foreach (var item in prepareWarItems.Keys)
                            {
                                if (prepareWarItems[item].IsOpen && prepareWarItems[item].gameObject == pointer.pointerCurrentRaycast.gameObject)
                                {
                                    AudioManager.PlaySound(89);
                                    flag = true;
                                    string tempId = prepareWarItems[item].CurpetIdx;
                                    if (CurViewEnum == TeamTypeEnum.TteTheWar)
                                    {
                                        prepareWarItems[item].SetTheWarPetData(sender.CurpetIdx);
                                        sender.SetTheWarPetData(tempId);
                                    }
                                    else
                                    {
                                        prepareWarItems[item].SetData(sender.CurpetIdx, UnlockPosition, CurViewEnum);
                                        sender.SetData(tempId, UnlockPosition, CurViewEnum);
                                    }
                                    break;
                                }
                            }
                            if (flag == false)
                            {
                                sender.PetItemImage.transform.parent.gameObject.SetActive(true);
                            }
                        }
                    }
                    else
                    {
                        sender.PetItemImage.transform.parent.gameObject.SetActive(true);
                    }
                    RemoveImage.gameObject.SetActive(false);
                    FilterAction();
                }
            }
        }

        /// <summary>
        /// 筛选后的事件
        /// </summary>
        private void FilterAction()
        {
            PrepareScrollView_LoopListView.gameObject.SetActive(PetList.Count > 0);
            PrepareScrollView_LoopListView.UpdateList<IPetDisplay, PreparWarPetItem>(this, PetList
             , (item) =>
             {
                 item.SetParameter(this, CurViewEnum, CurTeamInfo.TeamNum);
                 item.action = ClickAction;
                 item.Longaction = LongAction;
             }
             );
            SaveTeamInfo_ButtonEx.interactable = IsChange();
        }

        private bool IsChange()
        {
            GetTeamResonance();
            BattlePow();

            for (int i = (int)TeamPetPositionEnum.TppePosition1; i <= (int)TeamPetPositionEnum.TppePosition15; i++)
            {
                var petMap = CurTeamInfo.PetMap.FirstOrDefault<PetMap>(s => s.Position == i);
                if (petMap != null && prepareWarItems[i].petInfo == null ||
                    petMap != null && prepareWarItems[i].petInfo != null && !prepareWarItems[i].petInfo.InsId.Equals(petMap.PetIdx) ||
                    petMap == null && prepareWarItems[i].petInfo != null
                    )
                {
                    return true;
                }
            }
            if (preparewarSkillItemsDic.ContainsKey((int)TeamSkillPositionEnum.TspePosition1))
            {
                if (preparewarSkillItemsDic[(int)TeamSkillPositionEnum.TspePosition1].SkillId != CurTeamInfo.LinkSkillId1)
                {
                    return true;
                }
            }
            if (preparewarSkillItemsDic.ContainsKey((int)TeamSkillPositionEnum.TspePosition2))
            {
                if (preparewarSkillItemsDic[(int)TeamSkillPositionEnum.TspePosition2].SkillId != CurTeamInfo.LinkSkillId2)
                {
                    return true;
                }
            }
            return false;
        }

        private void BattlePow()
        {
            if (prepareWarItems != null)
            {
                var collection = prepareWarItems.Where((it) => it.Value.petInfo != null).Select((s) => s.Value.petInfo);
                List<IPetDisplay> list = collection.ToList();
                SumPower = list.GetPetSumFighting(true, true);
                FightingPowerText_RollingAdnShinyNumber.SetNumber(SumPower);
            }
        }

        #region 共鸣
        /// <summary>
        /// 共鸣
        /// </summary>
        private void GetTeamResonance()
        {
            resonanceList.Clear();
            enableVibrationInfoList = VibrationManager.Ins.GetTeamVibration(InbattlePetIdList, disableVibrationInfoList);
            foreach (var item in enableVibrationInfoList)
            {
                foreach (var pet in item.Pets)
                {
                    resonanceList.Add(pet);
                }
            }
            foreach (var item in prepareWarItems.Values)
            {
                item.SetResonanceFlag();
            }
            BondControInit();
        }

        private void BondControInit()
        {
            Dictionary<PetType, int> bondData = new Dictionary<PetType, int>();
            bondData.Clear();
            for (int i = (int)PetType.Nature; i <= (int)PetType.Hell; i++)
            {
                var count = prepareWarItems.Values.Where(s => s.petInfo != null && s.petInfo.PetType == i).Count();
                bondData[(PetType)i] = count;
            }
            BondController.SetData(bondData);
            for (PetType i = PetType.Nature; i <= PetType.Hell; i++)
            {
                var level = BondController.GetCurrentLevel(i);
                var config = PetBondUtil.GetPetBondConfig((int)i, level);
                if (((int)i - 1) < BondControllerInfo.Count)
                {
                    BondControllerInfo[(int)i - 1].gameObject.SetActive(config != null);
                    if (config != null)
                    {
                        BondControllerInfo[(int)i - 1].text = GameDocument.Instance.StrLib[config.desc3];
                    }
                }
            }
            ResonanceController.SetData(enableVibrationInfoList, disableVibrationInfoList);
        }
        #endregion

        #region 数据处理
        private void GetTempData(out RepeatedField<PositionPetMap> petMap, out RepeatedField<SkillMap> skillMap)
        {
            petMap = new RepeatedField<PositionPetMap>();
            foreach (var item in prepareWarItems.Keys)
            {
                if (prepareWarItems[item].petInfo != null)
                {
                    petMap.Add(new PositionPetMap() { Position = (TeamPetPositionEnum)(item), PetIdx = prepareWarItems[item].petInfo.InsId });
                }
            }
            skillMap = new RepeatedField<SkillMap>();
            foreach (var item in preparewarSkillItemsDic.Keys)
            {
                if (preparewarSkillItemsDic[item].SkillId != 0)
                {
                    skillMap.Add(new SkillMap() { SkillCfgId = preparewarSkillItemsDic[item].SkillId, SkillPosition = (TeamSkillPositionEnum)item });
                }
            }
        }
        #endregion
    }
}
