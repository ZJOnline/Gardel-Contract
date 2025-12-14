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
    /// <summary>
    /// 助阵魔灵编队
    /// </summary>
    [UIViewModel("PatrolPrepareWarView", EnumUIType.Window)]
    public partial class PatrolPrepareWarView : UIViewModelBase
    {
        Canvas canvas;
        private GameObject TempItem;
        private string TempStr;
        public Dictionary<int, PatrolPrepareWarItem> prepareWarItems;
        public Dictionary<int, PrepareWarSkillItem> preparewarSkillItems;
        private PrepareWarManager prepareWarManager;
        private PatrolManager patrolManager;
        private TrainingManager trainingManager;
        private PetViewManager PetViewManager;
        public TeamInfo CurTeamInfo { get; private set; }
        public System.Action HideActin;
        public List<string> InbattlePetIdList
        {
            get => inbattlePetIdList;
            set
            {
                inbattlePetIdList = value;
            }
        }

        private List<PetInfo> petInfos;
        private List<PetInfo> helpPetInfos;

        private float dragY = 0;
        private Toggle lastToggle;
        private Action clickAction;
        private List<string> inbattlePetIdList;
        public List<PetInfo> petLvlSortList;
        public List<PetInfo> petQualitySortList;
        private BattleSubTypeEnum battleSubTypeEnum;
        public List<VibrationInfo> EnableVibrationInfoList { get => enableVibrationInfoList; }
        public List<VibrationInfo> DisableVibrationInfoList { get => disableVibrationInfoList; }
        public List<IBasePet> ResonanceList { get => resonanceList; }

        List<IBasePet> resonanceList = new List<IBasePet>();

        List<VibrationInfo> enableVibrationInfoList = new List<VibrationInfo>();
        List<VibrationInfo> disableVibrationInfoList = new List<VibrationInfo>();
        private List<int> InbattlePetConfigId = new List<int>();
        protected override void OnAwake()
        {
            prepareWarManager = GameDocument.Instance.PrepareWarManager;
            patrolManager = GameDocument.Instance.PatrolManager;
            PetViewManager = GameDocument.Instance.PetViewManager;
            trainingManager = GameDocument.Instance.TrainingManager;

            InbattlePetIdList = new List<string>();
            Mask.Visible = false;
            canvas = GameDocument.Instance.UIManager.UIRootCanvas;
            prepareWarItems = new Dictionary<int, PatrolPrepareWarItem>();
            preparewarSkillItems = new Dictionary<int, PrepareWarSkillItem>();
            petInfos = new List<PetInfo>();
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
                            SaveTeamInfo();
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
            SaveTeamInfo_ButtonEx.onClick.Add(SaveTeamInfo);
            CurrencyBar.SetType(MoneyType.Gold);
            CurrencyBar1.SetType(MoneyType.Diamond);

            LvToggle_Toggle.onValueChanged.Add((isOn) =>
            {
                if (isOn)
                {
                    onValueChanged(LvToggle_Toggle);
                }
            });

            QualityToggle_Toggle.onValueChanged.Add((isOn) =>
            {
                if (isOn)
                {
                    onValueChanged(QualityToggle_Toggle);
                }
            });
            lastToggle = QualityToggle_Toggle;
            //备战初始化的15个位置
            InitCenter();
            Title.text = GameDocument.Instance.StrLib[100];
            int i = 0;
            foreach (int v in Enum.GetValues(typeof(PetType)))
            {
                var image = CommonTools.GetNotCornerTypeRes(v);
                CustomToggle_CommToggle[i].SetInfoByImage((image, image, null), v, (param, flag) =>
                {
                    if (flag)
                    {
                        SetPetsByType((int)param);
                        FilterAction(QualityEnum.none, TypeEnum.none, RangEnum.none);
                    }
                });
                i++;
            }
            BondageBtn_ButtonEx.onClick.Add(() =>
            {
                GameDocument.Instance.UIManager.ShowUI<BondageRestraintView>();
            });
        }
        void SetPetsByType(int type)
        {
            if (lastToggle == LvToggle_Toggle)
            {
                petInfos = petLvlSortList;
            }
            else if (lastToggle == QualityToggle_Toggle)
            {
                petInfos = petQualitySortList;
            }
            petInfos = petInfos.Where((s) => s.PetType == type || type == 0).ToList();
        }
        protected override void OnWillShow() { }

        protected override async ETTask OnWillHide() { }

        public void onValueChanged(Toggle toggle)
        {
            lastToggle = toggle;
            if (toggle == LvToggle_Toggle)
            {
                petInfos = petLvlSortList;
            }
            else if (toggle == QualityToggle_Toggle)
            {
                petInfos = petQualitySortList;
            }
            FilterAction(QualityEnum.none, TypeEnum.none, RangEnum.none);
        }
        /// <summary>
        /// 使用最强队伍
        /// </summary>
        public void SetBestTeam()
        {
            MessageBox.Invoke(GameDocument.Instance.StrLib[333], GameDocument.Instance.StrLib[1098], MessageBox.MessageBoxStyleFlag.BTN_CANCEL | MessageBox.MessageBoxStyleFlag.BTN_OK, (it) =>
            {
                if (it == MessageBox.MessageBoxStyleFlag.BTN_OK)
                {
                    AutoSaveBestTeamInfo();
                }
            });

        }
        float time = 0.3f;
        /// <summary>
        /// 自动保存最好的编队
        /// </summary>
        public void AutoSaveBestTeamInfo()
        {
            GameDocument.Instance.PrepareWarManager.SaveBestFightTeamInfoByMainLine(CurTeamInfo.TeamNum);
        }
        private void SaveTeamInfo()
        {
            RepeatedField<PositionPetMap> petMap = new RepeatedField<PositionPetMap>();
            foreach (var item in prepareWarItems.Keys)
            {
                if (prepareWarItems[item].petInfo != null)
                {
                    petMap.Add(new PositionPetMap() { Position = (TeamPetPositionEnum)(item), PetIdx = prepareWarItems[item].petInfo.petProto.Id });
                }
            }
            RepeatedField<SkillMap> SkillMap = new RepeatedField<SkillMap>();
            foreach (var item in preparewarSkillItems.Keys)
            {
                if (preparewarSkillItems[item].SkillId != 0)
                {
                    SkillMap.Add(new Proto.SkillMap() { SkillCfgId = preparewarSkillItems[item].SkillId, SkillPosition = (TeamSkillPositionEnum)item });
                }
            }
            GameDocument.Instance.PrepareWarManager.SetTeamInfoPet(CurTeamInfo.TeamNum, petMap, SkillMap);
            InbattlePetConfigId.Clear();
        }
        private void ClickAction(PatrolPreparWarPetItem item)
        {
            var InBattle = InbattlePetIdList.Contains(item.pet.petProto.Id);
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
                        if (prepareWarItems[i].petInfo != null && prepareWarItems[i].petInfo.petProto.Id.Equals(item.pet.petProto.Id))
                        {
                            AudioManager.PlaySound(88);
                            InbattlePetIdList.Remove(prepareWarItems[i].petInfo.petProto.Id);
                            InbattlePetConfigId.Remove(prepareWarItems[i].petInfo.Id);
                            prepareWarItems[i].SetData(string.Empty, prepareWarManager.UnlockPosition);
                            BattlePow();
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
                        if (i <= prepareWarManager.UnlockPosition)
                        {
                            // var petMap = CurTeamInfo.PetMap.FirstOrDefault<PetMap>(s => s.Position == i);
                            if (prepareWarItems[i].petInfo == null && !InbattlePetIdList.Contains(item.pet.petProto.Id))
                            {
                                AudioManager.PlaySound(87);
                                InbattlePetIdList.Add(item.pet.petProto.Id);
                                InbattlePetConfigId.Add(item.pet.Id);
                                prepareWarItems[i].SetData(item.pet.petProto.Id, prepareWarManager.UnlockPosition);
                                BattlePow();
                                // GameDocument.Instance.PrepareWarManager.SetPet(item.pet.petProto.Id, (TeamPetPositionEnum)i, CurTeamInfo.TeamNum);
                                break;
                            }

                        }
                        else
                        {
                            //todo 
                            TipsView.ShowTipsView(GameDocument.Instance.StrLib[10057]);
                            break;
                        }
                    }
                }
            }
            item.SetData(item.pet);
            SaveTeamInfo_ButtonEx.interactable = isChange();
        }

        protected override void OnShow()
        {
            RemoveImage.gameObject.SetActive(false);

            prepareWarManager.OnPrepareWarUpdate += PrepareWar_OnPrepareWarUpdate;
            GameDocument.Instance.RedNoticeManager.SetNodeStateFalse(RedTreeNodeName.PREPAREWAR_LEAF);
            EventManager.Regist(HotfixEventId.OnPrepareSkillIdChanged, OnPrepareSkillIdChanged);
        }

        public void SetData(BattleSubTypeEnum subType)
        {
            battleSubTypeEnum = subType;
            SetBattleSubTypeData();
            petLvlSortList = PetViewManager.PetLvlSortList.ToPetInfoList();
            petLvlSortList.InsertRange(0, helpPetInfos);
            petQualitySortList = PetViewManager.PetQualitySortList.ToPetInfoList();
            petQualitySortList.InsertRange(0, helpPetInfos);
            petInfos = petLvlSortList;

            UpdateView();
            CustomToggle_CommToggle[0].ChoesIt();
            LvToggle_Toggle.isOn = true;
            onValueChanged(LvToggle_Toggle);
        }

        private void SetBattleSubTypeData()
        {
            switch (battleSubTypeEnum)
            {
                case BattleSubTypeEnum.BstePatrol:
                    var hasPet = false;
                    helpPetInfos = patrolManager.ChamberPets;
                    CurTeamInfo = prepareWarManager.PatrolTeamInfo;
                    foreach (var it in CurTeamInfo.PetMap)
                    {
                        if (it != null && !string.IsNullOrEmpty(it.PetIdx))
                        {
                            hasPet = true;
                            break;
                        }
                    }
                    if (!hasPet)
                    {
                        UseMainLineBestTeam();
                    }
                    break;
                case BattleSubTypeEnum.BsteTraining:
                    helpPetInfos = trainingManager.HelpPets;
                    CurTeamInfo = prepareWarManager.TrainingTeamInfo;
                    break;
            }

            prepareWarManager.HelpPetInfos = helpPetInfos;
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
        private void UpdateView()
        {
            if (prepareWarManager != null)
            {
                if (CurTeamInfo != null)
                {
                    var SumPower = 0;
                    foreach (var item in prepareWarItems.Keys)
                    {
                        bool flag = false;
                        foreach (var Petitem in CurTeamInfo.PetMap)
                        {
                            if (Petitem != null && item == Petitem.Position)
                            {
                                InbattlePetIdList.Add(Petitem.PetIdx);
                                var petinfo = prepareWarManager.FindPetInfoInTeam(Petitem.PetIdx);
                                if (petinfo != null)
                                {
                                    InbattlePetConfigId.Add(petinfo.Id);
                                }
                                prepareWarItems[item].SetData(Petitem.PetIdx, prepareWarManager.UnlockPosition);
                                flag = true;
                                break;
                            }
                        }
                        if (flag == false)
                        {
                            prepareWarItems[item].SetData(string.Empty, prepareWarManager.UnlockPosition);
                        }
                        SumPower += prepareWarItems[item].petInfo != null ? (int)(prepareWarItems[item].petInfo.Ability.ToRealAbilityNumber()) : 0;
                    }
                    FightingPowerText_RollingAdnShinyNumber.SetNumber(SumPower);
                    if (preparewarSkillItems.Count == 2)
                    {
                        var skillItem = preparewarSkillItems.Values.ToList();
                        preparewarSkillItems[1].setSkill(CurTeamInfo.LinkSkillId1, skillItem);
                        preparewarSkillItems[1].ClickAction = SkillClickAction;
                        preparewarSkillItems[2].setSkill(CurTeamInfo.LinkSkillId2, skillItem);
                        preparewarSkillItems[2].ClickAction = SkillClickAction;
                    }
                }

            }
            FilterAction(QualityEnum.none, TypeEnum.none, RangEnum.none);
        }
        private void PrepareWar_OnPrepareWarUpdate(TeamTypeEnum typeEnum)
        {
            InbattlePetIdList.Clear();
            InbattlePetConfigId.Clear();
            UpdateView();
        }

        private void InitCenter()
        {
            for (int i = (int)TeamPetPositionEnum.TppePosition1; i <= (int)TeamPetPositionEnum.TppePosition15; i++)
            {
                PatrolPrepareWarItem item = CreateChildController<PatrolPrepareWarItem>(PrepareWarItem.AssetList.PatrolPrepareWarItem, CenterGird.transform);
                item.InitPos(i);
                prepareWarItems.Add(i, item);
                item.OnClickAction = OnClickRemovePet;
                WarItemAddEvent(item);
            }
            for (TeamSkillPositionEnum i = TeamSkillPositionEnum.TspePosition1; i <= TeamSkillPositionEnum.TspePosition2; i++)
            {
                var skillItem = CreateChildController<PrepareWarSkillItem>(PrepareWarSkillItem.AssetList.PrepareWarSkillItem, SkillGrid.transform);
                skillItem.InitPos((int)i);
                skillItem.ClickAction = SkillItemClick;
                preparewarSkillItems.Add((int)i, skillItem);
            }
        }
        private void BattlePow()
        {
            if (prepareWarItems != null)
            {
                List<IPetDisplay> list = prepareWarItems.Where((it) => it.Value.petInfo != null).Select((s) => (IPetDisplay)s.Value.petInfo).ToList();
                long SumPower = list.GetPetSumFighting(true, true, GameDocument.Instance.PrepareWarManager.GetSelfTeamBuffs(battleSubTypeEnum));
                //long clientSumPower = prepareWarItems.Where((it) => it.Value.petInfo != null).Select((it) => it.Value.petInfo).ToList().ClientGetSumFightValue();
                //Debug.Log($" client({clientSumPower}) server({SumPower})");
                //if (SumPower != clientSumPower)
                //{
                //    Debug.LogError($"power is error client({clientSumPower}) not equal server({SumPower})");
                //}
                FightingPowerText_RollingAdnShinyNumber.SetNumber(SumPower);
            }
        }
        public void SkillItemClick(PrepareWarSkillItem warSkillItem)
        {

        }
        private void OnPrepareSkillIdChanged(object obj)
        {
            if (obj is PrepareSkillSlot prepareSkillSlot)
            {
                var skillItem = preparewarSkillItems.Values.ToList();
                foreach (var item in preparewarSkillItems.Keys)
                {
                    if (prepareSkillSlot.SlotId == item)
                    {
                        preparewarSkillItems[item].setSkill(prepareSkillSlot.SkillId, skillItem);
                    }
                    else
                    {
                        preparewarSkillItems[item].setSkill(preparewarSkillItems[item].SkillId, skillItem);
                    }
                }
            }
            SaveTeamInfo_ButtonEx.interactable = isChange();
        }
        protected override void OnHide()
        {
            EventManager.UnRegist(HotfixEventId.OnPrepareSkillIdChanged, OnPrepareSkillIdChanged);
            HideActin?.Invoke();
            if (TempItem != null)
            {
                GameObject.Destroy(TempItem);
                //TempItem.();
                TempItem = null;
            }
            InbattlePetIdList.Clear();
            InbattlePetConfigId.Clear();
            GameDocument.Instance.PrepareWarManager.OnPrepareWarUpdate -= PrepareWar_OnPrepareWarUpdate;
            if (battleSubTypeEnum == BattleSubTypeEnum.BstePatrol)
            {
                patrolManager.LookNewForeignAid();
            }

            prepareWarManager.HelpPetInfos = null;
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


        private void OnClickRemovePet(PatrolPrepareWarItem item, int pos)
        {
            if (item != null && item.petInfo != null)
            {
                AudioManager.PlaySound(29);
                if (TempItem != null)
                {
                    GameObject.Destroy(TempItem);
                }
                InbattlePetIdList.Remove(item.petInfo.petProto.Id);
                InbattlePetConfigId.Remove(item.petInfo.Id);
                prepareWarItems[pos].SetData(string.Empty, prepareWarManager.UnlockPosition);
                FilterAction(QualityEnum.none, TypeEnum.none, RangEnum.none);
                BattlePow();
                RemoveImage.gameObject.SetActive(false);
            }
        }

        public void SkillClickAction(PrepareWarSkillItem skillItem)
        {
            List<PrepareSkillSlot> skillSlots = new List<PrepareSkillSlot>();
            foreach (var item in preparewarSkillItems.Keys)
            {
                skillSlots.Add(new PrepareSkillSlot(item, preparewarSkillItems[item].SkillId, skillSlots));
            }

            var view = GameDocument.Instance.UIManager.ShowUI<PlayerSkillView>();
            if (view != null && CurTeamInfo != null)
            {
                view.SetData(skillSlots, TeamTypeEnum.TtePatrol, BattleSubTypeEnum.BstePatrol);
                //view.SetData(skillItem.CurPos, preparewarSkillItems[(int)TeamSkillPositionEnum.TspePosition1], preparewarSkillItems[(int)TeamSkillPositionEnum.TspePosition2], CurTeamInfo.TeamNum, () => { SaveTeamInfo_ButtonEx.interactable = isChange(); });
            }
        }

        /// <summary>
        /// 筛选后的事件
        /// </summary>
        /// <param name="qualityEnum"></param>
        /// <param name="typeEnum"></param>
        /// <param name="rangEnum"></param>
        private void FilterAction(QualityEnum qualityEnum, TypeEnum typeEnum, RangEnum rangEnum)
        {
            PrepareScrollView_LoopListView.UpdateList<PetInfo, PatrolPreparWarPetItem>(this, petInfos
             , (item) =>
             {
                 item.action = ClickAction;
                 item.Longaction = LongAction;
             }
             );
            SaveTeamInfo_ButtonEx.interactable = isChange();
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
            ResonanceController.SetData(enableVibrationInfoList, disableVibrationInfoList);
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
        }

        private void LongAction(PatrolPreparWarPetItem item)
        {
            if (item.pet != null)
            {
                GameDocument.Instance.UIManager.ShowUI<PetBriefIinformation>().SetPetInfo(item.pet);
            }
        }
        /// <summary>
        ///  PrepareWarItem 添加事件
        /// </summary>
        private void WarItemAddEvent(PatrolPrepareWarItem item)
        {
            item.OnItemDrag += Item_OnItemDrag;
            item.OnItemBeginDrag += Item_OnItemBeginDrag;
            item.OnItemEndDrag += Item_OnItemEndDrag;
        }
        /// <summary>
        /// PrepareWarItem 移除事件
        /// </summary>
        /// <param name="item"></param>
        private void WarItemRemoveEvent(PatrolPrepareWarItem item)
        {
            item.OnItemDrag -= Item_OnItemDrag;
            item.OnItemBeginDrag -= Item_OnItemBeginDrag;
            item.OnItemEndDrag -= Item_OnItemEndDrag;
        }


        //上面的ITEM
        private void Item_OnItemEndDrag(UnityEngine.EventSystems.BaseEventData eventData, PatrolPrepareWarItem sender)
        {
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
                                    InbattlePetIdList.Remove(prepareWarItems[item].petInfo.petProto.Id);
                                    InbattlePetConfigId.Remove(prepareWarItems[item].petInfo.Id);
                                    FilterAction(QualityEnum.none, TypeEnum.none, RangEnum.none);
                                    prepareWarItems[item].SetData(string.Empty, prepareWarManager.UnlockPosition);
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
                                    prepareWarItems[item].SetData(sender.CurpetIdx, prepareWarManager.UnlockPosition);
                                    sender.SetData(tempId, prepareWarManager.UnlockPosition);
                                    break;
                                }
                            }
                            if (flag == false)
                            {
                                sender.PetItemImage.gameObject.SetActive(true);
                            }
                        }
                    }
                    else
                    { sender.PetItemImage.gameObject.SetActive(true); }
                    RemoveImage.gameObject.SetActive(false);
                    SaveTeamInfo_ButtonEx.interactable = isChange();
                }
            }
        }

        private void Item_OnItemBeginDrag(UnityEngine.EventSystems.BaseEventData eventData, PatrolPrepareWarItem sender)
        {
            if (eventData is UnityEngine.EventSystems.PointerEventData pointer)
            {
                if (TempItem == null)
                {
                    TempItem = CreateTemp(sender.gameObject);
                    RemoveImage.gameObject.SetActive(true);
                }
            }
        }

        private void Item_OnItemDrag(UnityEngine.EventSystems.BaseEventData eventData, PatrolPrepareWarItem sender)
        {
            if (eventData is UnityEngine.EventSystems.PointerEventData pointer)
            {
                Vector2 pos;
                if (RectTransformUtility.ScreenPointToLocalPointInRectangle(canvas.transform as RectTransform, Input.mousePosition, canvas.worldCamera, out pos))
                {
                    sender.PetItemImage.gameObject.SetActive(false);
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
            var pets = GetChoesPets();
            enableVibrationInfoList = VibrationManager.Ins.GetTeamVibration(pets, disableVibrationInfoList);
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
        }
        public List<PetInfo> GetChoesPets()
        {
            List<PetInfo> pets = new List<PetInfo>();
            foreach (var it in InbattlePetIdList)
            {
                var pet = prepareWarManager.FindPetInfoInTeam(it);
                pets.Add(pet);
            }
            return pets;
        }
        private bool isChange()
        {
            getTeamResonance();
            BondControInit();
            BattlePow();
            for (int i = (int)TeamPetPositionEnum.TppePosition1; i <= (int)TeamPetPositionEnum.TppePosition15; i++)
            {
                var petMap = CurTeamInfo.PetMap.FirstOrDefault<PetMap>(s => s.Position == i);
                if (petMap != null && prepareWarItems[i].petInfo == null ||
                    petMap != null && prepareWarItems[i].petInfo != null && !prepareWarItems[i].petInfo.petProto.Id.Equals(petMap.PetIdx) ||
                    petMap == null && prepareWarItems[i].petInfo != null
                    )
                {
                    return true;
                }
            }
            if (preparewarSkillItems.ContainsKey((int)TeamSkillPositionEnum.TspePosition1))
            {
                if (preparewarSkillItems[(int)TeamSkillPositionEnum.TspePosition1].SkillId != CurTeamInfo.LinkSkillId1)
                {
                    return true;
                }
            }
            if (preparewarSkillItems.ContainsKey((int)TeamSkillPositionEnum.TspePosition2))
            {
                if (preparewarSkillItems[(int)TeamSkillPositionEnum.TspePosition2].SkillId != CurTeamInfo.LinkSkillId2)
                {
                    return true;
                }
            }
            return false;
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

