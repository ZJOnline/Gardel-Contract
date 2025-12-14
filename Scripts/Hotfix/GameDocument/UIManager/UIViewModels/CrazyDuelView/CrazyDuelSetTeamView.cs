using GameClass;
using ETModel;
using UnityEngine;
using System;
using UnityEngine.UI;
using System.Collections.Generic;
using ETHotfix.GameManager;
using System.Linq;
using ETHotfix.Proto;
using Google.Protobuf.Collections;
using ETHotfix.PetUtils;
using Excel;

namespace ETHotfix
{
    [UIViewModel("CrazyDuelSetTeamView", EnumUIType.Window)]
    public partial class CrazyDuelSetTeamView : UIViewModelBase, IPrepareWar
    {
        Canvas canvas;
        private GameObject TempItem;
        private string TempStr;
        private int selectTeamIndex;
        public Dictionary<int, PrepareWarItem> prepareWarItems;
        public Dictionary<int, PrepareWarSkillItem> preparewarSkillItemsDic;

        public List<PrepareWarSkillItem> prepareWarSkillItems;
        private PrepareWarManager prepareWarManager;
        private PetViewManager PetViewManager;

        public List<string> InbattlePetIdList
        {
            get => inbattlePetIdList;
            set
            {
                inbattlePetIdList = value;
            }
        }

        private List<int> InbattlePetConfigId = new List<int>();

        public int UnlockPosition
        {
            get
            {
                return 15;
            }
        }
        private List<IPetDisplay> petInfos;
        private float dragY = 0;
        private Toggle lastToggle;
        public TeamTypeEnum CurViewEnum;
        public BattleSubTypeEnum CurBattleType;
        private Action<RepeatedField<PositionPetMap>, List<SkillMap>, List<int>> clickAction;
        private List<string> inbattlePetIdList;
        public int BuffLimit;
        /// <summary>
        /// 新手引导禁止下阵
        /// </summary>
        public bool DisablePetOff { get; set; }
        public List<VibrationInfo> EnableVibrationInfoList { get => enableVibrationInfoList; }
        public List<VibrationInfo> DisableVibrationInfoList { get => disableVibrationInfoList; }
        public List<IBasePet> ResonanceList { get => resonanceList; }

        public PrepareWarType viewType => PrepareWarType.CrazyDuel;

        List<IBasePet> resonanceList = new List<IBasePet>();

        List<VibrationInfo> enableVibrationInfoList = new List<VibrationInfo>();
        List<VibrationInfo> disableVibrationInfoList = new List<VibrationInfo>();

        List<int> buffList = new List<int>();
        protected override void OnAwake()
        {
            prepareWarManager = GameDocument.Instance.PrepareWarManager;
            InbattlePetIdList = new List<string>();
            Mask.Visible = false;
            canvas = GameDocument.Instance.UIManager.UIRootCanvas;
            prepareWarItems = new Dictionary<int, PrepareWarItem>();
            preparewarSkillItemsDic = new Dictionary<int, PrepareWarSkillItem>();
            petInfos = new List<IPetDisplay>();
            RemoveImage.gameObject.SetActive(false);
            BackBtn_ButtonEx.onClick.Add(() =>
            {
                if (isChange())
                {
                    MessageBox.Invoke(GameDocument.Instance.StrLib[333], GameDocument.Instance.StrLib[172], MessageBox.MessageBoxStyleFlag.BTN_OK | MessageBox.MessageBoxStyleFlag.BTN_CANCEL, (style) =>
                    {
                        if (style == MessageBox.MessageBoxStyleFlag.BTN_CANCEL)
                        {
                            Hide();
                        }
                        else
                        {
                            SaveTeamInfoBuff();
                            Hide();
                        }
                    }, GameDocument.Instance.StrLib[1061], GameDocument.Instance.StrLib[1060]);
                }
                else
                {
                    Hide();
                }
                var view = GameDocument.Instance.UIManager.GetUIViewModel<PlayerSkillView>();
                if (view != null && view.UIState == EnumViewState.Shown)
                {
                    view.Hide();
                }
            });
            SaveTeamInfo_ButtonEx.onClick.Add(SaveTeamInfoBuff);

            SaveTeamInfoSkill_ButtonEx.onClick.Add(SaveTeamInfoSkill);

            CurrencyBar.SetType(MoneyType.Gold);
            CurrencyBar2.SetType(MoneyType.Diamond);
            prepareWarSkillItems = new List<PrepareWarSkillItem>();

            Btn_SetBuff_ButtonEx.onClick.Add(() =>
            {
                GameDocument.Instance.UIManager.ShowUI<CrazyDuelSelectBuffView>().SetData(buffList, BuffLimit, (a) =>
                {
                    buffList = a;
                    ShowBuffGrid();
                    SaveTeamInfo_ButtonEx.interactable = isChange(false);
                });
            });

            //备战初始化的15个位置
            InitCenter();
            int i = 0;
            foreach (int v in Enum.GetValues(typeof(PetType)))
            {
                var image = CommonTools.GetNotCornerTypeRes(v);
                CustomToggle_CommToggle[i].SetInfoByImage((image, image, null), v, async (param, flag) =>
                {
                    if (flag)
                    {
                        petInfos = GameDocument.Instance.PetViewManager.FindPetsByType((int)param).Select(s => s.GetPetInfo() as IPetDisplay).ToList();
                        FilterAction();
                    }
                });
                i++;
            }
            BondageBtn_ButtonEx.onClick.Add(() =>
            {
                GameDocument.Instance.UIManager.ShowUI<BondageRestraintView>();
            });
        }

        protected override void OnWillShow()
        {

        }

        protected override async ETTask OnWillHide() { }

        /// <summary>
        /// 使用最强队伍
        /// </summary>
        public void SetBestTeam()
        {
            var allPetsCount = GameDocument.Instance.PetViewManager.PetLvlSortList.Count;
            if (allPetsCount == 0)
                return;
            TeamInfo bestTeam = GameDocument.Instance.PrepareWarManager.GetBestFightTeam();
            bool useBestTeam = true;
            foreach (var it in bestTeam.PetMap)
            {
                if ((CurTeamData.PetMap.FirstOrDefault((s) => s.PetIdx == it.PetIdx) == null))
                {
                    useBestTeam = false;
                }
            }
            if (!useBestTeam)
            {
                UseMainLineBestTeam();
            }
        }

        /// <summary>
        /// 使用主线最强队伍
        /// </summary>
        public void UseMainLineBestTeam()
        {
            MessageBox.Invoke(GameDocument.Instance.StrLib[333], GameDocument.Instance.StrLib[1098], MessageBox.MessageBoxStyleFlag.BTN_CANCEL | MessageBox.MessageBoxStyleFlag.BTN_OK, (it) =>
            {
                if (it == MessageBox.MessageBoxStyleFlag.BTN_OK)
                {
                    AutoSaveBestTeamInfo();
                }
            });
        }
        public void AutoSaveBestTeamInfo()
        {
            TeamInfo bestTeam = GameDocument.Instance.PrepareWarManager.GetBestFightTeam();
            List<PositionPetMap> petMap = new List<PositionPetMap>();
            foreach (var item in bestTeam.PetMap)
            {
                if (!string.IsNullOrEmpty(item.PetIdx))
                {
                    petMap.Add(new PositionPetMap() { Position = (TeamPetPositionEnum)item.Position, PetIdx = item.PetIdx });
                }
            }
            CrazyDuelTeamSet teamSet = new CrazyDuelTeamSet()
            {
                PetMap = petMap
            };

            InitOneTeam(teamSet);
        }
        private async void SaveTeamInfoBuff()
        {
            RepeatedField<PositionPetMap> petMap = new RepeatedField<PositionPetMap>();
            foreach (var item in prepareWarItems.Keys)
            {
                if (prepareWarItems[item].petInfo != null)
                {
                    petMap.Add(new PositionPetMap() { Position = (TeamPetPositionEnum)(item), PetIdx = prepareWarItems[item].petInfo.InsId });
                }
            }
            clickAction?.Invoke(petMap, new List<SkillMap>(), buffList);
        }

        private async void SaveTeamInfoSkill()
        {
            RepeatedField<PositionPetMap> petMap = new RepeatedField<PositionPetMap>();
            foreach (var item in prepareWarItems.Keys)
            {
                if (prepareWarItems[item].petInfo != null)
                {
                    petMap.Add(new PositionPetMap() { Position = (TeamPetPositionEnum)(item), PetIdx = prepareWarItems[item].petInfo.InsId });
                }
            }
            var skills = new List<SkillMap>();
            foreach (var item in preparewarSkillItemsDic.Keys)
            {
                if (preparewarSkillItemsDic[item].SkillId != 0)
                {
                    skills.Add(new SkillMap() { SkillPosition=(TeamSkillPositionEnum)item, SkillCfgId= preparewarSkillItemsDic[item].SkillId });
                }
            }
            clickAction?.Invoke(petMap, skills, buffList);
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
                if (DisablePetOff)
                {
                    return;
                }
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
                            //BattlePow();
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
                            AudioManager.PlaySound(7);
                            TipsView.ShowTipsView(GameDocument.Instance.StrLib[10057]);
                            break;
                        }

                    }
                }
            }
            item.InBattle(item.pet);//选中状态
            SaveTeamInfo_ButtonEx.interactable = isChange(false);
            SaveTeamInfoSkill_ButtonEx.interactable = isChange();
        }

        protected override void OnShow()
        {
            isBegin = false;
            BondController.TurnOff();
            BondController.isShowEffect = false;
            RemoveImage.gameObject.SetActive(false);
            PetViewManager = GameDocument.Instance.PetViewManager;
            GameDocument.Instance.RedNoticeManager.SetNodeStateFalse(RedTreeNodeName.PREPAREWAR_LEAF);
            EventManager.Regist(HotfixEventId.CrazyDuelTeamDataChanged, aaaaa);
            EventManager.Regist(HotfixEventId.OnPrepareSkillIdChanged, OnPrepareSkillIdChanged);
        }

        private void aaaaa()
        {
            inbattlePetIdList.Clear();
            InbattlePetConfigId.Clear();
            InitOneTeam(CurTeamData);

        }
        private void OnPrepareSkillIdChanged(object obj)
        {
            if (obj is PrepareSkillSlot prepareSkillSlot)
            {
                foreach (var item in preparewarSkillItemsDic.Keys)
                {
                    if (prepareSkillSlot.SlotId == item)
                    {
                        preparewarSkillItemsDic[item].setSkill(prepareSkillSlot.SkillId, prepareWarSkillItems);
                    }
                    else
                    {
                        preparewarSkillItemsDic[item].setSkill(preparewarSkillItemsDic[item].SkillId, prepareWarSkillItems);
                    }
                }
            }
            SaveTeamInfoSkill_ButtonEx.interactable = isChange();
        }

        private ITeamSetDisplay CurTeamData;

        public void SetData(ITeamSetDisplay teamDisplay, int iBuffLimit, Action<RepeatedField<PositionPetMap>, List<SkillMap>, List<int>> action)
        {
            CurTeamData = teamDisplay;
            inbattlePetIdList.Clear();
            InbattlePetConfigId.Clear();
            buffList = new List<int>();
            buffList.AddRange(teamDisplay.BuffId);
            clickAction = action;
            petInfos = new List<IPetDisplay>(PetViewManager.PetLvlSortList.Select(s => s.GetPetInfo() as IPetDisplay));
            InitOneTeam(CurTeamData);
            CustomToggle_CommToggle[0].ChoesIt();
            BuffLimit = iBuffLimit;
            BuffTip.text = string.Format(GameDocument.Instance.StrLib[83029], BuffLimit);
            ShowBuffGrid();
            SetBestTeam();
        }

        private void ShowBuffGrid()
        {
            List<int> list = new List<int>();
            list.AddRange(buffList);
            if (buffList.Count < BuffLimit)
            {
                for (int i = 0; i < BuffLimit - buffList.Count; i++)
                {
                    list.Add(0);
                }
            }
            BuffGrid_UIControlPool.UpdateList<int, CrazyDuelBuffItem>(list);
        }

        private void InitOneTeam(ITeamSetDisplay teamInfo)
        {
            var SumPower = 0;
            foreach (var item in prepareWarItems.Keys)
            {
                bool flag = false;
                foreach (var Petitem in teamInfo.PetMap)
                {
                    if (Petitem != null && item == (int)Petitem.Position)
                    {
                        inbattlePetIdList.Add(Petitem.PetIdx);
                        var petinfo = GameDocument.Instance.PetViewManager.FindPetInfoByIdx(Petitem.PetIdx);
                        if (petinfo != null)
                        {
                            InbattlePetConfigId.Add(petinfo.Id);
                        }
                        prepareWarItems[item].SetData(Petitem.PetIdx, UnlockPosition, CurViewEnum);
                        flag = true;
                        break;
                    }
                }
                if (preparewarSkillItemsDic.Count == 2)
                {
                    var oneSkill = CurTeamData.SkillMap.FirstOrDefault(s => s.SkillPosition == TeamSkillPositionEnum.TspePosition1);
                    preparewarSkillItemsDic[1].setSkill(oneSkill!=null? oneSkill.SkillCfgId:0, prepareWarSkillItems);
                     oneSkill = CurTeamData.SkillMap.FirstOrDefault(s => s.SkillPosition == TeamSkillPositionEnum.TspePosition2);
                    preparewarSkillItemsDic[2].setSkill(oneSkill != null ? oneSkill.SkillCfgId : 0,prepareWarSkillItems);
                }

                if (flag == false)
                {
                    prepareWarItems[item].SetData(string.Empty, UnlockPosition, CurViewEnum);
                }
                SumPower += prepareWarItems[item].petInfo != null ? (int)(prepareWarItems[item].petInfo.Ability.ToRealAbilityNumber()) : 0;
            }
            FilterAction();
        }

        private void InitCenter()
        {
            for (int i = (int)TeamPetPositionEnum.TppePosition1; i <= (int)TeamPetPositionEnum.TppePosition15; i++)
            {
                PrepareWarItem item = CreateChildController<PrepareWarItem>(PrepareWarItem.AssetList.PrepareWarItem, CenterGird.transform);
                item.InitPos(i);
                prepareWarItems.Add(i, item);
                item.OnClickAction = OnClickRemovePet;
                WarItemAddEvent(item);
            }
            for (TeamSkillPositionEnum i = TeamSkillPositionEnum.TspePosition1; i <= TeamSkillPositionEnum.TspePosition2; i++)
            {
                var skillItem = CreateChildController<PrepareWarSkillItem>(PrepareWarSkillItem.AssetList.PrepareWarSkillItem, SkillGrid.transform);
                skillItem.InitPos((int)i);
                //skillItem.ClickAction = SkillClickAction;
                skillItem.Interactable = false;
                preparewarSkillItemsDic.Add((int)i, skillItem);
                prepareWarSkillItems.Add(skillItem);
            }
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

        private void BattlePow()
        {
            if (prepareWarItems != null)
            {
                List<IPetDisplay> list;
                var collection = prepareWarItems.Where((it) => it.Value.petInfo != null).Select((s) => s.Value.petInfo);
                if (CurBattleType == BattleSubTypeEnum.BsteMistForest)
                {
                    list = new List<IPetDisplay>();
                    foreach (var petDisplay in collection)
                    {
                        if (petDisplay is PetInfo oldPetInfo)
                        {
                            PetInfo newPetInfo = new PetInfo();
                            oldPetInfo.CopyTo(newPetInfo);
                            //newPetInfo.SimulationLvl(GameDocument.Instance.MistBattleManager.GetMistFixLevel());
                            list.Add(newPetInfo);
                        }
                    }
                }
                else
                {
                    list = collection.ToList();
                }
                long SumPower = list.GetPetSumFighting(true, true, GameDocument.Instance.PrepareWarManager.GetSelfTeamBuffs(CurBattleType));
                //long clientSumPower = prepareWarItems.Where((it) => it.Value.petInfo != null).Select((it) => it.Value.petInfo).ToList().ClientGetSumFightValue();
                //Debug.Log($" client({clientSumPower}) server({SumPower})");
                //if (SumPower != clientSumPower)
                //{
                //    Debug.LogError($"power is error client({clientSumPower}) not equal server({SumPower})");
                //}
                FightingPowerText_RollingAdnShinyNumber.SetNumber(SumPower);
            }

        }


        protected override void OnHide()
        {
            DisablePetOff = false;
            isBegin = false;
            if (TempItem != null)
            {
                GameObject.Destroy(TempItem);
                //TempItem.();
                TempItem = null;
            }
            InbattlePetIdList.Clear();
            EventManager.UnRegist(HotfixEventId.CrazyDuelTeamDataChanged, aaaaa);
            EventManager.UnRegist(HotfixEventId.OnPrepareSkillIdChanged, OnPrepareSkillIdChanged);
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


        private void OnClickRemovePet(PrepareWarItem item, int pos)
        {
            if (item != null && item.petInfo != null)
            {
                if (DisablePetOff)
                {
                    return;
                }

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


        public int GetPetIndexInSelectPetList(IPetDisplay pet)
        {
            if (petInfos == null) return -1;

            return petInfos.IndexOf(pet);
        }

        /// <summary>
        /// 设置指定的宠物插入到候选列表的第一位
        /// </summary>
        /// <param name="petCfgId"></param>
        public void SetPetFirstAtPetSelectUI(int petCfgId)
        {
            if (petInfos == null) return;

            IPetDisplay target = null;
            foreach (var pet in petInfos)
            {
                if (pet.Id == petCfgId)
                {
                    target = pet; break;
                }
            }

            if (target != null) //插入第一个位置
            {
                petInfos.Remove(target);
                petInfos.Insert(0, target);
            }

            FilterAction();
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
            ResonanceController.SetData(EnableVibrationInfoList, DisableVibrationInfoList);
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
            //item.OnClickAction += OnClickRemovePet;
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
            //item.OnClickAction -= OnClickRemovePet;
        }


        //上面的ITEM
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
                            Debug.Log("333333333");
                            foreach (var item in prepareWarItems.Keys)
                            {
                                if (sender.CurPos == item)
                                {
                                    AudioManager.PlaySound(88);
                                    inbattlePetIdList.Remove(prepareWarItems[item].petInfo.InsId);
                                    InbattlePetConfigId.Remove(prepareWarItems[item].petInfo.Id);
                                    FilterAction();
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
                                    prepareWarItems[item].SetData(sender.CurpetIdx, UnlockPosition, CurViewEnum);
                                    sender.SetData(tempId, UnlockPosition, CurViewEnum);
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
                    { sender.PetItemImage.transform.parent.gameObject.SetActive(true); }
                    RemoveImage.gameObject.SetActive(false);
                    SaveTeamInfo_ButtonEx.interactable = isChange(false);
                    SaveTeamInfoSkill_ButtonEx.interactable = isChange();
                }
            }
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

        /// <summary>
        /// 共鸣
        /// </summary>
        private void getTeamResonance()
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
                item.SetResonanceFlag(resonanceList);
            }
        }

        private bool isChange(bool isSkill = true)
        {
            getTeamResonance();
            BondControInit();
            BattlePow();

            if (isSkill)
            {
                for (int i = (int)TeamPetPositionEnum.TppePosition1; i <= (int)TeamPetPositionEnum.TppePosition15; i++)
                {
                    var petMap = CurTeamData.PetMap.FirstOrDefault<PositionPetMap>(s => (int)s.Position == i);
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
                    var oneSkill = CurTeamData.SkillMap.FirstOrDefault(s => s.SkillPosition == TeamSkillPositionEnum.TspePosition1);
                    var oneSkillID = preparewarSkillItemsDic[(int)TeamSkillPositionEnum.TspePosition1].SkillId;
                    if (oneSkillID != 0 && oneSkill == null ||
                        oneSkillID != 0 && oneSkill != null && oneSkill.SkillCfgId != oneSkillID)
                    {
                        return true;
                    }
                }
                if (preparewarSkillItemsDic.ContainsKey((int)TeamSkillPositionEnum.TspePosition2))
                {
                    var oneSkill = CurTeamData.SkillMap.FirstOrDefault(s => s.SkillPosition == TeamSkillPositionEnum.TspePosition2);
                    var oneSkillID = preparewarSkillItemsDic[(int)TeamSkillPositionEnum.TspePosition2].SkillId;
                    if (oneSkillID != 0 && oneSkill == null ||
                        oneSkillID != 0 && oneSkill != null && oneSkill.SkillCfgId != oneSkillID)
                    {
                        return true;
                    }
                }
            }
            else
            {
                var petCount = prepareWarItems.Values.Where(s => s.petInfo != null).Count();
                bool isChane = false;
                foreach (var item in buffList)
                {
                    if (!CurTeamData.BuffId.Contains(item))
                    {
                        isChane = true;
                        break;
                    }
                }
                bool petChane = false;
                for (int i = (int)TeamPetPositionEnum.TppePosition1; i <= (int)TeamPetPositionEnum.TppePosition15; i++)
                {
                    var petMap = CurTeamData.PetMap.FirstOrDefault<PositionPetMap>(s => (int)s.Position == i);
                    if (petMap != null && prepareWarItems[i].petInfo == null ||
                        petMap != null && prepareWarItems[i].petInfo != null && !prepareWarItems[i].petInfo.InsId.Equals(petMap.PetIdx) ||
                        petMap == null && prepareWarItems[i].petInfo != null
                        )
                    {
                        petChane = true;
                        break;
                    }
                }
                return petChane && petCount > 0 && buffList.Count == BuffLimit || isChane && petCount > 0 && buffList.Count == BuffLimit;

            }
            return false;
        }


        private void FilterAction()
        {
            PrepareScrollView_LoopListView.gameObject.SetActive(petInfos.Count > 0);
            PrepareScrollView_LoopListView.UpdateList<IPetDisplay, PreparWarPetItem>(this, petInfos
             , (item) =>
             {
                 item.SetParameter(this);
                 item.action = ClickAction;
                 item.Longaction = LongAction;
             }
             );
            SaveTeamInfo_ButtonEx.interactable = isChange(false);
            SaveTeamInfoSkill_ButtonEx.interactable = isChange();
        }

        protected override void OnDispose()
        {
            foreach (var item in prepareWarItems.Values)
            {
                WarItemRemoveEvent(item);
            }
        }
    }
}



