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
    public enum PrepareWarType
    {
        PreparWar = 1,
        CrazyDuel = 2,
    }
    public interface IPrepareWar
    {
        PrepareWarType viewType { get; }
        List<string> InbattlePetIdList { get; }
    }

    [UIViewModel("PrepareWar", EnumUIType.Window)]
    public partial class PrepareWar : UIViewModelBase, IPrepareWar
    {
        Canvas canvas;
        private GameObject TempItem;
        private DropBtn dropBtn;
        private string TempStr;
        private int selectTeamIndex;
        public Dictionary<int, PrepareWarItem> prepareWarItems;
        public Dictionary<int, PrepareWarSkillItem> preparewarSkillItemsDic;

        public List<PrepareWarSkillItem> prepareWarSkillItems;
        private PrepareWarManager prepareWarManager;
        private PetViewManager PetViewManager;
        /// <summary>
        /// 竞技场列表
        /// </summary>
        public List<TeamInfo> arenaTeamInfos;
        public TeamInfo CurTeamInfo { get; private set; }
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
                if (CurViewEnum == TeamTypeEnum.TteTheWar)
                {
                    return GameDocument.Instance.TheWarManager.Environment.StationSlotMaxCount;
                }
                else if (CurViewEnum == TeamTypeEnum.TteEpisode)
                {
                    return GameDocument.Instance.MainLineEpisodeManager.GetUnlockCount();
                }
                else
                {
                    return GameDocument.Instance.PrepareWarManager.UnlockPosition;
                }
            }
        }

        public TheWarTeamData CurTheWarTeamInfo;
        private List<IPetDisplay> petInfos;
        private float dragY = 0;
        private Toggle lastToggle;
        public TeamTypeEnum CurViewEnum;
        public BattleSubTypeEnum CurBattleType;
        private Action clickAction;
        private List<string> inbattlePetIdList;
        private int ArenaTeamLock = 0;

        /// <summary>
        /// 新手引导禁止下阵
        /// </summary>
        public bool DisablePetOff { get; set; }
        public List<VibrationInfo> EnableVibrationInfoList { get => enableVibrationInfoList; }
        public List<VibrationInfo> DisableVibrationInfoList { get => disableVibrationInfoList; }
        public List<IBasePet> ResonanceList { get => resonanceList; }

        public PrepareWarType viewType => PrepareWarType.PreparWar;

        List<IBasePet> resonanceList = new List<IBasePet>();

        List<VibrationInfo> enableVibrationInfoList = new List<VibrationInfo>();
        List<VibrationInfo> disableVibrationInfoList = new List<VibrationInfo>();
        /// <summary>
        /// 用来记录组队界面是否保存，通知服务器了,不要再hide里重置，有些功能需要等待界面关闭时判断是否保存
        /// </summary>
        public bool IsSaveTeamInfo = false;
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
                if (isChange(CurViewEnum != TeamTypeEnum.TteArena))
                {
                    MessageBox.Invoke(GameDocument.Instance.StrLib[333], GameDocument.Instance.StrLib[172], MessageBox.MessageBoxStyleFlag.BTN_OK | MessageBox.MessageBoxStyleFlag.BTN_CANCEL, (style) =>
                      {
                          if (style == MessageBox.MessageBoxStyleFlag.BTN_CANCEL)
                          {
                              if (!NotSaveTryHide())
                                  return;
                              Hide();
                          }
                          else
                          {
                              if (!SaveTryHide())
                                  return;
                              SaveTeamInfo();
                              Hide();
                          }
                      }, GameDocument.Instance.StrLib[1061], GameDocument.Instance.StrLib[1060]);
                }
                else
                {
                    if (!NotSaveTryHide())
                        return;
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
            prepareWarSkillItems = new List<PrepareWarSkillItem>();
            FilterBtn_ButtonEx.onClick.Add(() => GameDocument.Instance.UIManager.ShowUI<PrepareWarFilter>().action = FilterAction);
            ChallengeBtn_ButtonEx.onClick.Add(async () =>
            {

                RepeatedField<PositionPetMap> petMap = new RepeatedField<PositionPetMap>();
                foreach (var item in prepareWarItems.Keys)
                {
                    if (prepareWarItems[item].petInfo != null)
                    {
                        petMap.Add(new PositionPetMap() { Position = (TeamPetPositionEnum)(item), PetIdx = prepareWarItems[item].petInfo.InsId });
                    }
                }
                RepeatedField<SkillMap> SkillMap = new RepeatedField<SkillMap>();
                foreach (var item in preparewarSkillItemsDic.Keys)
                {
                    if (preparewarSkillItemsDic[item].SkillId != 0)
                    {
                        SkillMap.Add(new Proto.SkillMap() { SkillCfgId = preparewarSkillItemsDic[item].SkillId, SkillPosition = (TeamSkillPositionEnum)item });
                    }
                }
                await GameDocument.Instance.PrepareWarManager.SetTeamInfoPet(CurTeamInfo.TeamNum, petMap, SkillMap);
                clickAction?.Invoke();
            });
            dropBtn = CreateChildController<DropBtn>(DropBtn.AssetList.DropBtn, DropGo.transform);
            dropBtn.OnClickItemAdd += DropBtn_OnClickItemAdd;
            dropBtn.OnClickItemEdit += DropBtn_OnClickItemEdit;
            dropBtn.OnClickItemAsyn += DropBtn_OnClickItem;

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
            int i = 0;
            foreach (int v in Enum.GetValues(typeof(PetType)))
            {
                var image = CommonTools.GetNotCornerTypeRes(v);
                CustomToggle_CommToggle[i].SetInfoByImage((image, image, null), v, async (param, flag) =>
                 {
                     if (flag)
                     {
                         if (CurViewEnum == TeamTypeEnum.TteTheWar)
                         {
                             initTheWarPet((int)param);
                         }
                         else if (CurViewEnum == TeamTypeEnum.TteEpisode)
                         {
                             petInfos = GameDocument.Instance.MainLineEpisodeManager.GetPetDisplays((int)param);
                         }
                         else
                         {
                             petInfos = GameDocument.Instance.PetViewManager.FindPetsByType((int)param).Select(s => s.GetPetInfo() as IPetDisplay).ToList();
                         }
                         FilterAction();
                     }
                 });
                i++;
            }
            BondageBtn_ButtonEx.onClick.Add(() =>
            {
                GameDocument.Instance.UIManager.ShowUI<BondageRestraintView>();
            });
            TeamToggles_Toggle[0].onValueChanged.Add(OnTeam1);
            TeamToggles_Toggle[1].onValueChanged.Add(OnTeam2);
            TeamToggles_Toggle[2].onValueChanged.Add(OnTeam3);

            Btn_TheWarGo_ButtonEx.onClick.Add(() =>
            {
                GameDocument.Instance.UIManager.ShowUI<TheWarPlayerConsole>().SetupPage(TheWarPlayerConsole.PageEnum.Pet);

            });
        }
        private void SetArena()
        {
            bool? handleRes = null;//1060 1061
            MessageBox.Invoke(GameDocument.Instance.StrLib[333], GameDocument.Instance.StrLib[172], MessageBox.MessageBoxStyleFlag.BTN_OK | MessageBox.MessageBoxStyleFlag.BTN_CANCEL, (style) =>
            {
                if (style == MessageBox.MessageBoxStyleFlag.BTN_OK)
                {
                    SaveTeamInfo();
                    InbattlePetIdList.Clear();
                    RefreshArena();
                    handleRes = true;
                }
                else
                {
                    InbattlePetIdList.Clear();
                    RefreshArena();
                    handleRes = false;
                }
            }, GameDocument.Instance.StrLib[1061], GameDocument.Instance.StrLib[1060]);
            //while (!handleRes.HasValue) await Awaiters.NextFrame;
            //return handleRes.Value;
        }

        private async void OnTeam1(bool obj)
        {
            if (obj)
            {
                InbattlePetConfigId.Clear();
                if (isChange(false))
                {
                    bool? handleRes = null;//1060 1061
                    MessageBox.Invoke(GameDocument.Instance.StrLib[333], GameDocument.Instance.StrLib[172], MessageBox.MessageBoxStyleFlag.BTN_OK | MessageBox.MessageBoxStyleFlag.BTN_CANCEL, (style) =>
                    {
                        if (style == MessageBox.MessageBoxStyleFlag.BTN_OK)
                        {
                            SaveTeamInfo();
                            InbattlePetIdList.Clear();
                            CurTeamInfo = arenaTeamInfos[0];
                            RefreshArena();

                            handleRes = true;
                        }
                        else
                        {
                            InbattlePetIdList.Clear();
                            CurTeamInfo = arenaTeamInfos[0];
                            RefreshArena();

                            handleRes = false;
                        }
                    }, GameDocument.Instance.StrLib[1061], GameDocument.Instance.StrLib[1060]);
                    //while (!handleRes.HasValue) await Awaiters.NextFrame;
                    //return handleRes;
                }
                else
                {
                    InbattlePetIdList.Clear();
                    CurTeamInfo = arenaTeamInfos[0];
                    RefreshArena();

                }
            }
        }
        private async void OnTeam2(bool obj)
        {
            if (obj)
            {
                InbattlePetConfigId.Clear();
                if (isChange(false))
                {
                    bool? handleRes = null;//1060 1061
                    MessageBox.Invoke(GameDocument.Instance.StrLib[333], GameDocument.Instance.StrLib[172], MessageBox.MessageBoxStyleFlag.BTN_OK | MessageBox.MessageBoxStyleFlag.BTN_CANCEL, (style) =>
                    {
                        if (style == MessageBox.MessageBoxStyleFlag.BTN_OK)
                        {
                            SaveTeamInfo();
                            InbattlePetIdList.Clear();
                            CurTeamInfo = arenaTeamInfos[1];
                            RefreshArena();

                            handleRes = true;
                        }
                        else
                        {
                            InbattlePetIdList.Clear();
                            CurTeamInfo = arenaTeamInfos[1];
                            RefreshArena();
                            handleRes = false;
                        }
                    }, GameDocument.Instance.StrLib[1061], GameDocument.Instance.StrLib[1060]);
                    //while (!handleRes.HasValue) await Awaiters.NextFrame;
                    //return;
                }
                else
                {
                    InbattlePetIdList.Clear();
                    CurTeamInfo = arenaTeamInfos[1];
                    RefreshArena();

                }
            }
        }

        private async void OnTeam3(bool obj)
        {
            if (obj)
            {
                InbattlePetConfigId.Clear();
                if (isChange(false))
                {
                    bool? handleRes = null;//1060 1061
                    MessageBox.Invoke(GameDocument.Instance.StrLib[333], GameDocument.Instance.StrLib[172], MessageBox.MessageBoxStyleFlag.BTN_OK | MessageBox.MessageBoxStyleFlag.BTN_CANCEL, (style) =>
                    {
                        if (style == MessageBox.MessageBoxStyleFlag.BTN_OK)
                        {
                            SaveTeamInfo();
                            InbattlePetIdList.Clear();
                            CurTeamInfo = arenaTeamInfos[2];
                            RefreshArena();
                            handleRes = true;
                        }
                        else
                        {
                            InbattlePetIdList.Clear();
                            CurTeamInfo = arenaTeamInfos[2];
                            RefreshArena();
                            handleRes = false;
                        }
                    }, GameDocument.Instance.StrLib[1061], GameDocument.Instance.StrLib[1060]);
                    //while (!handleRes.HasValue) await Awaiters.NextFrame;
                    //return;
                }
                else
                {
                    InbattlePetIdList.Clear();
                    CurTeamInfo = arenaTeamInfos[2];
                    RefreshArena();
                }
            }
        }


        protected override void OnWillShow()
        {

        }

        protected override async ETTask OnWillHide() { }

        public void onValueChanged(Toggle toggle)
        {
            lastToggle = toggle;
            if (toggle == LvToggle_Toggle)
            {
                petInfos.Clear();
                petInfos = PetViewManager.PetLvlSortList.Select(s => s.GetPetInfo() as IPetDisplay).ToList();

            }
            else if (toggle == QualityToggle_Toggle)
            {
                petInfos.Clear();
                petInfos = PetViewManager.PetQualitySortList.Select(s => s.GetPetInfo() as IPetDisplay).ToList();

            }
            FilterAction();
        }
        public int GetPetMapCount(RepeatedField<PetMap> petMap)
        {
            int count = 0;
            foreach (var it in petMap)
            {
                if (!string.IsNullOrEmpty(it.PetIdx))
                {
                    count++;
                }
            }
            return count;
        }
        /// <summary>
        /// 使用最强队伍
        /// </summary>
        public void SetBestTeam(TeamTypeEnum prepareViewEnum)
        {
            var allPetsCount = GameDocument.Instance.PetViewManager.PetLvlSortList.Count;
            if (allPetsCount == 0)
                return;
            TeamInfo bestTeam = GameDocument.Instance.PrepareWarManager.GetBestFightTeam();
            bool useBestTeam = true;

            switch (prepareViewEnum)
            {
                case TeamTypeEnum.TteEpisode:
                case TeamTypeEnum.TteGloryRoad://排除荣耀之路（不需要展示推荐主线编队）
                    break;
                case TeamTypeEnum.TteTheWar://排除远征
                    break;
                case TeamTypeEnum.TteArena:
                    {
                        var list = GameDocument.Instance.PetViewManager.GetBestFightPets();
                        List<string> allPets = new List<string>();
                        int maxCount = 0;
                        var selfTeamDic = GameDocument.Instance.ArenaManager.GetSelfTeamCfg();
                        foreach (var it in arenaTeamInfos)
                        {
                            int teamNum = (int)it.TeamNum;
                            if (selfTeamDic.ContainsKey(teamNum))
                            {
                                int count = Mathf.Min(GameDocument.Instance.PrepareWarManager.UnlockPosition, selfTeamDic[teamNum]);
                                maxCount += count;

                                foreach (var s in it.PetMap)
                                {
                                    if (!string.IsNullOrEmpty(s.PetIdx))
                                    {
                                        allPets.Add(s.PetIdx);
                                    }
                                }
                            }
                        }

                        for (int i = 0; i < list.Count; i++)
                        {
                            if (i >= maxCount)
                                break;
                            if (allPets.FirstOrDefault((it) => it == list[i].insId) == null)
                            {
                                useBestTeam = false;
                                break;
                            }
                        }
                        if (!useBestTeam)
                        {
                            UseBestFightTeam(prepareViewEnum);
                        }
                    }
                    break;
                case TeamTypeEnum.TteMine:
                    {
                        if (GetPetMapCount(CurTeamInfo.PetMap) == 0)//矿区当前编队没有宠物时需要提示编队
                        {
                            int count = 0;
                            foreach (var team in GameDocument.Instance.PrepareWarManager.MiningAreaTeamInfos)
                            {
                                if (CurTeamInfo.TeamNum != team.TeamNum)
                                {
                                    foreach (var it in team.PetMap)
                                    {
                                        if (!string.IsNullOrEmpty(it.PetIdx))
                                        {
                                            count++;
                                        }
                                    }
                                }
                            }
                            if (allPetsCount > count)//只有多余的宠物宠物时才提示
                                UseBestFightTeam(prepareViewEnum);
                        }
                    }
                    break;
                default:
                    {
                        foreach (var it in bestTeam.PetMap)
                        {
                            if ((CurTeamInfo.PetMap.FirstOrDefault((s) => s.PetIdx == it.PetIdx) == null))
                            {
                                useBestTeam = false;
                            }
                        }
                        if (!useBestTeam)
                        {
                            UseMainLineBestTeam();
                        }
                    }
                    break;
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
        /// <summary>
        /// 使用最强战力编队
        /// </summary>
        public void UseBestFightTeam(TeamTypeEnum prepareViewEnum)
        {
            MessageBox.Invoke(GameDocument.Instance.StrLib[333], GameDocument.Instance.StrLib[1612], MessageBox.MessageBoxStyleFlag.BTN_CANCEL | MessageBox.MessageBoxStyleFlag.BTN_OK, (it) =>
            {
                if (it == MessageBox.MessageBoxStyleFlag.BTN_OK)
                {
                    var list = GameDocument.Instance.PetViewManager.GetBestFightPets();
                    switch (prepareViewEnum)
                    {
                        case TeamTypeEnum.TteArena://竞技场
                            GameDocument.Instance.PrepareWarManager.SaveBestFightTeamInfoByFight(prepareViewEnum, arenaTeamInfos);
                            break;
                        case TeamTypeEnum.TteMine:
                            GameDocument.Instance.PrepareWarManager.SaveBestFightTeamInfoByFight(prepareViewEnum, new List<TeamInfo>() { CurTeamInfo });
                            break;
                    }
                }
            });




        }
        float time = 0.1f;
        /// <summary>
        /// 自动保存最好的编队
        /// </summary>
        public void AutoSaveBestTeamInfo()
        {
            GameDocument.Instance.PrepareWarManager.SaveBestFightTeamInfoByMainLine(CurTeamInfo.TeamNum);
        }
        private async void SaveTeamInfo()
        {
            if (CurViewEnum == TeamTypeEnum.TteTheWar)
            {
                Dictionary<int, string> keyValuePairs = new Dictionary<int, string>();
                foreach (var item in prepareWarItems.Keys)
                {
                    if (prepareWarItems[item].petInfo != null)
                        keyValuePairs.Add(item - 1, prepareWarItems[item].petInfo.InsId); //下标减1
                }
                var flag = await CurTheWarTeamInfo.UpdatePetTeam(keyValuePairs);
                Dictionary<int, TheWarTeamData.TeamSkill> newSkillInfo = new Dictionary<int, TheWarTeamData.TeamSkill>();
                foreach (var item in preparewarSkillItemsDic.Keys)
                {
                    var id = preparewarSkillItemsDic[item].SkillId;
                    newSkillInfo.Add(item - 1, new TheWarTeamData.TeamSkill(id, GameDocument.Instance.PlayerManager.GetSkillLvl(id)));
                }
                var flag2 = await CurTheWarTeamInfo.UpdatePetTeam(newSkillInfo);
                if (flag || flag2)
                {
                    inbattlePetIdList.Clear();
                    InbattlePetConfigId.Clear();
                    InitTheWar(CurTheWarTeamInfo);
                }
            }
            else
            {
                RepeatedField<PositionPetMap> petMap = new RepeatedField<PositionPetMap>();
                foreach (var item in prepareWarItems.Keys)
                {
                    if (prepareWarItems[item].petInfo != null)
                    {
                        petMap.Add(new PositionPetMap() { Position = (TeamPetPositionEnum)(item), PetIdx = prepareWarItems[item].petInfo.InsId });
                    }
                }
                RepeatedField<SkillMap> SkillMap = new RepeatedField<SkillMap>();
                foreach (var item in preparewarSkillItemsDic.Keys)
                {
                    if (preparewarSkillItemsDic[item].SkillId != 0)
                    {
                        SkillMap.Add(new Proto.SkillMap() { SkillCfgId = preparewarSkillItemsDic[item].SkillId, SkillPosition = (TeamSkillPositionEnum)item });
                    }
                }
                GameDocument.Instance.PrepareWarManager.SetTeamInfoPet(CurTeamInfo.TeamNum, petMap, SkillMap);
            }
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
                        if (CurViewEnum == TeamTypeEnum.TteArena)
                        {
                            if (ArenaTeamLock <= UnlockPosition)
                            {
                                UnLockCount = ArenaTeamLock;
                            }
                        }
                        if (CurViewEnum == TeamTypeEnum.TteTheWar)
                        {
                            //if (prepareWarItems[i].teamSlot != null && prepareWarItems[i].teamSlot.IsLocked == false)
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
                                // var petMap = CurTeamInfo.PetMap.FirstOrDefault<PetMap>(s => s.Position == i);
                                if (prepareWarItems[i].petInfo == null && !InbattlePetIdList.Contains(item.pet.InsId))
                                {
                                    AudioManager.PlaySound(87);
                                    InbattlePetIdList.Add(item.pet.InsId);
                                    InbattlePetConfigId.Add(item.pet.Id);
                                    prepareWarItems[i].SetData(item.pet.InsId, UnlockPosition, CurViewEnum);
                                    //BattlePow();
                                    // GameDocument.Instance.PrepareWarManager.SetPet(item.pet.petProto.Id, (TeamPetPositionEnum)i, CurTeamInfo.TeamNum);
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
            SaveTeamInfo_ButtonEx.interactable = isChange(CurViewEnum != TeamTypeEnum.TteArena);
        }

        protected override void OnShow()
        {
            IsSaveTeamInfo = false;
            isBegin = false;
            EventManager.Regist(ETModel.EventId.TheWarPetPoolUpdate, OnTheWarPetPoolUpdate);
            BondController.TurnOff();
            BondController.isShowEffect = false;
            RemoveImage.gameObject.SetActive(false);
            PetViewManager = GameDocument.Instance.PetViewManager;
            GameDocument.Instance.PrepareWarManager.OnPrepareWarUpdate += PrepareWar_OnPrepareWarUpdate;
            GameDocument.Instance.PrepareWarManager.OnPrepareWarAddUpdate += PrepareWarManager_OnPrepareWarAddUpdate;
            GameDocument.Instance.RedNoticeManager.SetNodeStateFalse(RedTreeNodeName.PREPAREWAR_LEAF);
            EventManager.Regist(HotfixEventId.OnPrepareSkillIdChanged, OnPrepareSkillIdChanged);
        }

        private void PrepareWarManager_OnPrepareWarAddUpdate()
        {
            List<string> names = new List<string>();
            for (int i = 0; i < prepareWarManager.TeamInfos.Count; i++)
            {
                names.Add(prepareWarManager.TeamInfos[i].GetTeamName());
            }
            dropBtn.InitStr(names, selectTeamIndex, GameDocument.Instance.GameConfig.buyteamcost.Count != GameDocument.Instance.PrepareWarManager.BuyTeamCount, null, selectTeamIndex != 0);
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
            SaveTeamInfo_ButtonEx.interactable = isChange();
        }

        public void SetEnterType(BattleSubTypeEnum battleType, TeamTypeEnum prepareViewEnum, Action action = null, object param = null)
        {
            inbattlePetIdList.Clear();
            InbattlePetConfigId.Clear();
            TheWarNoItemTip.gameObject.SetActive(false);
            Title.text = GameDocument.Instance.StrLib[100];
            clickAction = action;
            CurViewEnum = prepareViewEnum;
            CurBattleType = battleType;
            //SaveTeamInfo_ButtonEx.gameObject.SetActive(prepareViewEnum != TeamTypeEnum.TteCrazyDuel);
            ChallengeBtn_ButtonEx.gameObject.SetActive(false);
            TeamTogglesParent_ToggleGroup.gameObject.SetActive(false);
            SkillItem.SetActive(true);

            if (prepareViewEnum == TeamTypeEnum.TteTheWar)
            {
                PrepareScrollView_LoopListView.gameObject.SetActive(false);
                initTheWarPet(0);
            }
            else
            {
                petInfos = new List<IPetDisplay>(PetViewManager.PetLvlSortList.Select(s => s.GetPetInfo() as IPetDisplay));
            }
            List<TeamNumEnum> teamNums = GameDocument.Instance.PrepareWarManager.GetTeamNumbersByTeamType(prepareViewEnum);
            switch (prepareViewEnum)
            {
                case TeamTypeEnum.TteCommon:
                    SetArenaTeamLock(GameDocument.Instance.PrepareWarManager.UnlockPosition);
                    if (param != null && param is TeamNumEnum teamNum && teamNum == TeamNumEnum.TneTeam1)
                    {
                        InitNormal(0);
                    }
                    else
                    {
                        InitNormal(GameDocument.Instance.PrepareWarManager.Selection);
                    }
                    break;
                case TeamTypeEnum.TteMine:
                    SetArenaTeamLock(GameDocument.Instance.PrepareWarManager.UnlockPosition);
                    InitMiningArea(GameDocument.Instance.PrepareWarManager.UsedMineTeamIndex);
                    break;
                case TeamTypeEnum.TteCourageTrial:
                    SetArenaTeamLock(GameDocument.Instance.PrepareWarManager.UnlockPosition);
                    InitBraveChallenge();
                    break;
                case TeamTypeEnum.TteArena:
                    SetArenaTeamLock(GameDocument.Instance.PrepareWarManager.UnlockPosition);
                    InitArenalData((ArenaTeamEnum)param);
                    break;
                case TeamTypeEnum.TteTheWar:
                    InitTheWar(GameDocument.Instance.TheWarManager.Environment.TeamManager.CurrentUse);
                    break;
                case TeamTypeEnum.TteMistForest:
                    SetArenaTeamLock(GameDocument.Instance.PrepareWarManager.UnlockPosition);
                    InitMistTeam();
                    break;
                default:
                    if (teamNums.Count == 1)
                    {
                        SetArenaTeamLock(UnlockPosition);
                        var teamInfo = GameDocument.Instance.PrepareWarManager.GetTeamInfoByTeamNumber(teamNums[0]);
                        InitOneTeam(teamInfo);
                    }
                    else
                    {
                        Debug.LogError($"未实现{prepareViewEnum}的逻辑");
                    }
                    break;
            }

            CustomToggle_CommToggle[0].ChoesIt();
            SetBestTeam(prepareViewEnum);
            if (CurBattleType == BattleSubTypeEnum.BsteFestivalBoss)
                SkillGrid.gameObject.SetActive(false);
            //LvToggle_Toggle.isOn = true;
            // onValueChanged(LvToggle_Toggle);
            //getTeamResonance();
        }

        private void InitMistTeam()
        {
            dropBtn.gameObject.SetActive(false);
            var SumPower = 0;
            CurTeamInfo = GameDocument.Instance.PrepareWarManager.MistBattleTeamInfo;
            foreach (var item in prepareWarItems.Keys)
            {
                bool flag = false;
                foreach (var Petitem in CurTeamInfo.PetMap)
                {
                    if (Petitem != null && item == Petitem.Position)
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
                if (flag == false)
                {
                    prepareWarItems[item].SetData(string.Empty, UnlockPosition, CurViewEnum);
                }
                SumPower += prepareWarItems[item].petInfo != null ? (int)(prepareWarItems[item].petInfo.Ability.ToRealAbilityNumber()) : 0;
            }
            if (preparewarSkillItemsDic.Count == 2)
            {
                preparewarSkillItemsDic[1].setSkill(CurTeamInfo.LinkSkillId1, prepareWarSkillItems);
                preparewarSkillItemsDic[1].ClickAction = SkillClickAction;
                preparewarSkillItemsDic[2].setSkill(CurTeamInfo.LinkSkillId2, prepareWarSkillItems);
                preparewarSkillItemsDic[2].ClickAction = SkillClickAction;
            }
            FilterAction();
        }

        public ArenaTeamEnum arenaTeamType;

        public void SetArenaTeamLock(int UnLockPos)
        {
            ArenaTeamLock = UnLockPos;
            for (int i = (int)TeamPetPositionEnum.TppePosition1; i <= (int)TeamPetPositionEnum.TppePosition15; i++)
            {
                if (i > UnLockPos)
                {
                    prepareWarItems[i].SetArenaLock();
                }
                else
                {
                    prepareWarItems[i].SetArenaLockFalse();
                }
            }
        }
        private void InitArenalData(ArenaTeamEnum arenaTeamEnum)
        {
            arenaTeamType = arenaTeamEnum;
            switch (arenaTeamType)
            {
                case ArenaTeamEnum.Attack:
                    arenaTeamInfos = GameDocument.Instance.PrepareWarManager.ArenaAttackTeams;
                    PrepareEmptySlotController1.SetTeamNum(TeamNumEnum.TneArenaAttack1);
                    PrepareEmptySlotController2.SetTeamNum(TeamNumEnum.TneArenaAttack2);
                    PrepareEmptySlotController3.SetTeamNum(TeamNumEnum.TneArenaAttack3);
                    break;
                case ArenaTeamEnum.Defend:
                    arenaTeamInfos = GameDocument.Instance.PrepareWarManager.ArenaDefendTeams;
                    PrepareEmptySlotController1.SetTeamNum(TeamNumEnum.TneArenaDefense1);
                    PrepareEmptySlotController2.SetTeamNum(TeamNumEnum.TneArenaDefense2);
                    PrepareEmptySlotController3.SetTeamNum(TeamNumEnum.TneArenaDefense3);
                    break;
            }
            CurTeamInfo = arenaTeamInfos[0];
            RefreshArena();
            TeamToggles_Toggle[0].isOn = true;


        }
        public void RefreshArena()
        {
            TeamTogglesParent_ToggleGroup.gameObject.SetActive(GameDocument.Instance.ArenaManager.GetSelfTeamCfg().Count > 2);
            dropBtn.gameObject.SetActive(false);
            SkillItem.SetActive(false);
            for (int i = 0; i < teamcomRedPoints.Count; i++)
            {
                teamcomRedPoints[i].SetActive(!(arenaTeamInfos.Count > i && arenaTeamInfos[i].PetMap.count > 0 && arenaTeamInfos[i].PetMap.Where((it) => !string.IsNullOrEmpty(it.PetIdx)).Count() > 0));
            }

            foreach (var item in prepareWarItems.Keys)
            {
                bool flag = false;
                foreach (var Petitem in CurTeamInfo.PetMap)
                {
                    if (Petitem != null && item == Petitem.Position)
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
                if (flag == false)
                {
                    prepareWarItems[item].SetData(string.Empty, UnlockPosition, CurViewEnum);

                }
            }

            //FightingPowerText_RollingAdnShinyNumber.SetNumber(SumPower);
            FilterAction();
        }
        private void InitNormal(int index = 0)
        {
            dropBtn.gameObject.SetActive(true);
            if (prepareWarManager != null && prepareWarManager.TeamInfos != null)
            {
                if (index < prepareWarManager.TeamInfos.Count)
                {
                    List<string> names = new List<string>();
                    for (int i = 0; i < prepareWarManager.TeamInfos.Count; i++)
                    {
                        names.Add(prepareWarManager.TeamInfos[i].GetTeamName());
                    }
                    selectTeamIndex = index;
                    dropBtn.InitStr(names, selectTeamIndex, GameDocument.Instance.GameConfig.buyteamcost.Count != GameDocument.Instance.PrepareWarManager.BuyTeamCount, null, selectTeamIndex != 0);
                    CurTeamInfo = prepareWarManager.TeamInfos[selectTeamIndex];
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
                            if (flag == false)
                            {
                                prepareWarItems[item].SetData(string.Empty, UnlockPosition, CurViewEnum);

                            }
                            SumPower += prepareWarItems[item].petInfo != null ? (int)(prepareWarItems[item].petInfo.Ability.ToRealAbilityNumber()) : 0;
                        }
                        // FightingPowerText_RollingAdnShinyNumber.SetNumber(SumPower);
                        if (preparewarSkillItemsDic.Count == 2)
                        {
                            preparewarSkillItemsDic[1].setSkill(CurTeamInfo.LinkSkillId1, prepareWarSkillItems);
                            preparewarSkillItemsDic[1].ClickAction = SkillClickAction;
                            preparewarSkillItemsDic[2].setSkill(CurTeamInfo.LinkSkillId2, prepareWarSkillItems);
                            preparewarSkillItemsDic[2].ClickAction = SkillClickAction;
                        }
                    }
                }
            }
            FilterAction();
        }

        private void InitBraveChallenge()
        {
            dropBtn.gameObject.SetActive(false);
            var SumPower = 0;
            CurTeamInfo = GameDocument.Instance.PrepareWarManager.BraveChallengeTeamInfo;
            foreach (var item in prepareWarItems.Keys)
            {
                bool flag = false;
                foreach (var Petitem in GameDocument.Instance.PrepareWarManager.BraveChallengeTeamInfo.PetMap)
                {
                    if (Petitem != null && item == Petitem.Position)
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
                if (flag == false)
                {
                    prepareWarItems[item].SetData(string.Empty, UnlockPosition, CurViewEnum);

                }
                SumPower += prepareWarItems[item].petInfo != null ? (int)(prepareWarItems[item].petInfo.Ability.ToRealAbilityNumber()) : 0;
            }
            //FightingPowerText_RollingAdnShinyNumber.SetNumber(SumPower);
            if (preparewarSkillItemsDic.Count == 2)
            {
                preparewarSkillItemsDic[1].setSkill(GameDocument.Instance.PrepareWarManager.BraveChallengeTeamInfo.LinkSkillId1, prepareWarSkillItems);
                preparewarSkillItemsDic[1].ClickAction = SkillClickAction;
                preparewarSkillItemsDic[2].setSkill(GameDocument.Instance.PrepareWarManager.BraveChallengeTeamInfo.LinkSkillId2, prepareWarSkillItems);
                preparewarSkillItemsDic[2].ClickAction = SkillClickAction;
            }
            FilterAction();
        }

        private async void InitTheWar(TheWarTeamData theWarTeamData)
        {
            dropBtn.gameObject.SetActive(true);
            CurTheWarTeamInfo = theWarTeamData;
            selectTeamIndex = theWarTeamData.IndexInTeamList;
            PrepareScrollView_LoopListView.gameObject.SetActive(petInfos.Count > 0);
            var theWarAllTeam = await GameDocument.Instance.TheWarManager.Environment.TeamManager.BeginGetAttackTeamDataList();
            List<string> names = new List<string>();
            foreach (var team in theWarAllTeam)
            {
                names.Add(GameDocument.Instance.StrLib[team.TeamName]);
            }
            dropBtn.InitStr(names, selectTeamIndex, false, null, false);

            if (theWarTeamData != null)
            {
                var SumPower = 0;
                var theWar = theWarTeamData.GetTeamSlotList();

                foreach (var item in prepareWarItems.Keys)
                {
                    bool flag = false;

                    foreach (var Petitem in theWar)
                    {
                        if (Petitem != null && item == Petitem.SlotIndex + 1) //位置是从1开始 远征的是0开始
                        {
                            InbattlePetIdList.Add(Petitem.PetIdx.ToString());
                            var petinfo = GameDocument.Instance.PetViewManager.FindPetInfoByIdx(Petitem.PetIdx.ToString());
                            if (petinfo != null)
                            {
                                InbattlePetConfigId.Add(petinfo.Id);
                            }
                            prepareWarItems[item].SetTheWarTeamSlotData(Petitem, item <= UnlockPosition);

                            flag = true;
                            break;
                        }
                    }
                    if (flag == false)
                    {
                        prepareWarItems[item].SetTheWarTeamSlotData(null, item <= UnlockPosition);

                    }
                    SumPower += prepareWarItems[item].petInfo != null ? (int)(prepareWarItems[item].petInfo.Ability.ToRealAbilityNumber()) : 0;
                }
                // FightingPowerText_RollingAdnShinyNumber.SetNumber(SumPower);
                if (preparewarSkillItemsDic.Count == 2)
                {
                    var skill = theWarTeamData.GetSkillIdBySlotId(0);
                    preparewarSkillItemsDic[1].setSkill(skill != null ? skill.SkillId : 0, prepareWarSkillItems);
                    preparewarSkillItemsDic[1].ClickAction = SkillClickAction;
                    var skill2 = theWarTeamData.GetSkillIdBySlotId(1);
                    preparewarSkillItemsDic[2].setSkill(skill2 != null ? skill2.SkillId : 0, prepareWarSkillItems);
                    preparewarSkillItemsDic[2].ClickAction = SkillClickAction;
                }
            }

            if (preparewarSkillItemsDic.Count == 2)
            {
                for (int i = 0; i < preparewarSkillItemsDic.Count; i++)
                {
                    preparewarSkillItemsDic[i + 1].setSkill(theWarTeamData.GetOnlySkillIdBySlotId(i), prepareWarSkillItems);
                    preparewarSkillItemsDic[i + 1].ClickAction = SkillClickAction;
                }
            }
            PrepareScrollView_LoopListView.gameObject.SetActive(petInfos.Count > 0);
            TheWarNoItemTip.gameObject.SetActive(petInfos.Count == 0);
            FilterAction();
        }

        private void InitOneTeam(TeamInfo teamInfo)
        {
            dropBtn.gameObject.SetActive(false);
            var SumPower = 0;
            CurTeamInfo = teamInfo;
            foreach (var item in prepareWarItems.Keys)
            {
                bool flag = false;
                foreach (var Petitem in CurTeamInfo.PetMap)
                {
                    if (Petitem != null && item == Petitem.Position)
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
                if (flag == false)
                {
                    prepareWarItems[item].SetData(string.Empty, UnlockPosition, CurViewEnum);

                }
                SumPower += prepareWarItems[item].petInfo != null ? (int)(prepareWarItems[item].petInfo.Ability.ToRealAbilityNumber()) : 0;
            }
            //FightingPowerText_RollingAdnShinyNumber.SetNumber(SumPower);
            if (preparewarSkillItemsDic.Count == 2)
            {
                if (CurViewEnum == TeamTypeEnum.TteEpisode)
                {
                    var skills = GameDocument.Instance.MainLineEpisodeManager.Defaultskill;
                    preparewarSkillItemsDic[1].setSkill(CurTeamInfo.LinkSkillId1, prepareWarSkillItems, false, true, true, skills.Count > 0 ? skills[0][1] : 0);
                    preparewarSkillItemsDic[2].setSkill(CurTeamInfo.LinkSkillId2, prepareWarSkillItems, false, true, true, skills.Count > 1 ? skills[1][1] : 0);
                }
                else
                {
                    preparewarSkillItemsDic[1].setSkill(CurTeamInfo.LinkSkillId1, prepareWarSkillItems);
                    preparewarSkillItemsDic[2].setSkill(CurTeamInfo.LinkSkillId2, prepareWarSkillItems);
                }
                preparewarSkillItemsDic[1].ClickAction = SkillClickAction;
                preparewarSkillItemsDic[2].ClickAction = SkillClickAction;

            }
            FilterAction();
        }

        private void InitMiningArea(int index = 0)
        {
            dropBtn.gameObject.SetActive(true);
            if (GameDocument.Instance.PrepareWarManager.MiningAreaTeamInfos != null)
            {
                if (index < GameDocument.Instance.PrepareWarManager.MiningAreaTeamInfos.Count)
                {
                    List<string> names = new List<string>();
                    for (int i = 0; i < GameDocument.Instance.PrepareWarManager.MiningAreaTeamInfos.Count; i++)
                    {
                        names.Add(GameDocument.Instance.PrepareWarManager.MiningAreaTeamInfos[i].GetTeamName());
                    }
                    selectTeamIndex = index;
                    dropBtn.InitStr(names, selectTeamIndex, false, null, false);
                    CurTeamInfo = GameDocument.Instance.PrepareWarManager.MiningAreaTeamInfos[selectTeamIndex];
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
                            if (flag == false)
                            {
                                prepareWarItems[item].SetData(string.Empty, UnlockPosition, CurViewEnum);

                            }
                            SumPower += prepareWarItems[item].petInfo != null ? (int)(prepareWarItems[item].petInfo.Ability.ToRealAbilityNumber()) : 0;
                        }
                        //FightingPowerText_RollingAdnShinyNumber.SetNumber(SumPower);
                        if (preparewarSkillItemsDic.Count == 2)
                        {
                            preparewarSkillItemsDic[1].setSkill(CurTeamInfo.LinkSkillId1, prepareWarSkillItems);
                            preparewarSkillItemsDic[1].ClickAction = SkillClickAction;
                            preparewarSkillItemsDic[2].setSkill(CurTeamInfo.LinkSkillId2, prepareWarSkillItems);
                            preparewarSkillItemsDic[2].ClickAction = SkillClickAction;
                        }
                    }
                }
            }
            FilterAction();
        }

        private void PrepareWar_OnPrepareWarUpdate(TeamTypeEnum typeEnum)
        {

            Debug.Log($"PrepareWar_OnPrepareWarUpdate{typeEnum.ToString()}");
            if (CurViewEnum == typeEnum)
            {
                IsSaveTeamInfo = true;
                List<TeamNumEnum> teamNums = GameDocument.Instance.PrepareWarManager.GetTeamNumbersByTeamType(typeEnum);
                inbattlePetIdList.Clear();
                InbattlePetConfigId.Clear();
                switch (typeEnum)
                {
                    case TeamTypeEnum.TteCommon:
                        InitNormal(selectTeamIndex);
                        break;
                    case TeamTypeEnum.TteCourageTrial:
                        InitBraveChallenge();
                        break;
                    case TeamTypeEnum.TteMine:
                        InitMiningArea(selectTeamIndex);
                        break;
                    case TeamTypeEnum.TteArena:
                        RefreshArena();
                        SetArenaTeamLock(ArenaTeamLock);
                        break;
                    case TeamTypeEnum.TteMistForest:
                        SetArenaTeamLock(GameDocument.Instance.PrepareWarManager.UnlockPosition);
                        InitMistTeam();
                        break;
                    default:
                        if (teamNums.Count == 1)
                        {
                            var teamInfo = GameDocument.Instance.PrepareWarManager.GetTeamInfoByTeamNumber(teamNums[0]);
                            InitOneTeam(teamInfo);
                        }
                        else
                        {
                            Debug.LogError($"未实现{typeEnum}的逻辑");
                        }
                        break;
                }
            }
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
                skillItem.ClickAction = SkillItemClick;
                preparewarSkillItemsDic.Add((int)i, skillItem);
                prepareWarSkillItems.Add(skillItem);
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
        public void SkillItemClick(PrepareWarSkillItem warSkillItem)
        {

        }

        protected override void OnHide()
        {
            DisablePetOff = false;
            isBegin = false;
            EventManager.UnRegist(ETModel.EventId.TheWarPetPoolUpdate, OnTheWarPetPoolUpdate);
            EventManager.UnRegist(HotfixEventId.OnPrepareSkillIdChanged, OnPrepareSkillIdChanged);
            if (TempItem != null)
            {
                GameObject.Destroy(TempItem);
                //TempItem.();
                TempItem = null;
            }

            InbattlePetIdList.Clear();
            GameDocument.Instance.PrepareWarManager.OnPrepareWarUpdate -= PrepareWar_OnPrepareWarUpdate;
            GameDocument.Instance.PrepareWarManager.OnPrepareWarAddUpdate -= PrepareWarManager_OnPrepareWarAddUpdate;
        }

        private void OnTheWarPetPoolUpdate()
        {
            foreach (var item in CustomToggle_CommToggle)
            {
                if (item.IsOn)
                {
                    initTheWarPet((int)item.parameter);
                    TheWarNoItemTip.gameObject.SetActive(petInfos.Count == 0);
                    FilterAction();
                }
            }
        }

        private void initTheWarPet(int param)
        {
            var temp = GameDocument.Instance.TheWarManager.Environment.TeamManager.GetPlayerPetList();
            petInfos.Clear();
            if ((int)param == 0)
            {
                petInfos = temp;
            }
            else
            {
                foreach (var item in temp)
                {
                    if (item.PetType == (int)param)
                    {
                        petInfos.Add(item);
                    }
                }
            }
        }

        /// <summary>
        /// 下拉事件
        /// </summary>
        /// <param name="sender"></param>
        private void DropBtn_OnClickItemEdit(DropBtnItem sender)
        {

            switch (CurViewEnum)
            {
                case TeamTypeEnum.TteCommon:
                    var view = GameDocument.Instance.UIManager.ShowUI<PrepareWarModPlan>();
                    if (view != null)
                    {
                        view.SetData(prepareWarManager.TeamInfos[sender.Index]);
                    }
                    break;
                case TeamTypeEnum.TteCourageTrial:
                    break;
                case TeamTypeEnum.TteMine:
                    break;
                default:
                    break;
            }


        }

        private void DropBtn_OnClickItemAdd(DropBtnItem sender)
        {
            var Costnum = GameDocument.Instance.GameConfig.buyteamcost[GameDocument.Instance.PrepareWarManager.BuyTeamCount];

            MessageBox.Invoke(GameDocument.Instance.StrLib[333], string.Format(GameDocument.Instance.StrLib[165], Costnum), MessageBox.MessageBoxStyleFlag.BTN_OK | MessageBox.MessageBoxStyleFlag.BTN_CANCEL, new RewardView(RewardTypeEnum.RteDiamond, 0, Costnum), (style) =>
                 {
                     if (style == MessageBox.MessageBoxStyleFlag.BTN_OK)
                     {
                         GameDocument.Instance.PrepareWarManager.BuyTeam();
                     }
                 });

        }

        private async ETTask<bool> DropBtn_OnClickItem(DropBtnItem sender)
        {
            InbattlePetConfigId.Clear();
            switch (CurViewEnum)
            {
                case TeamTypeEnum.TteCommon:
                    if (isChange())
                    {
                        int operating = 0;
                        MessageBox.Invoke(GameDocument.Instance.StrLib[333], GameDocument.Instance.StrLib[172], MessageBox.MessageBoxStyleFlag.BTN_OK | MessageBox.MessageBoxStyleFlag.BTN_CANCEL, (style) =>
                        {
                            if (style == MessageBox.MessageBoxStyleFlag.BTN_OK)
                            {
                                SaveTeamInfo();
                                InbattlePetIdList.Clear();
                                InitNormal(sender.Index);
                                operating = 1;
                            }
                            else
                            {
                                InbattlePetIdList.Clear();
                                InitNormal(sender.Index);
                                operating = 2;
                            }
                        }, GameDocument.Instance.StrLib[1061], GameDocument.Instance.StrLib[1060]);

                        await Awaiters.Until(() => operating != 0);

                        return operating == 1;
                    }
                    else
                    {
                        InbattlePetIdList.Clear();
                        InitNormal(sender.Index);
                    }
                    break;
                case TeamTypeEnum.TteCourageTrial:
                    break;
                case TeamTypeEnum.TteMine:
                    if (isChange())
                    {
                        int operating = 0;
                        MessageBox.Invoke(GameDocument.Instance.StrLib[333], GameDocument.Instance.StrLib[172], MessageBox.MessageBoxStyleFlag.BTN_OK | MessageBox.MessageBoxStyleFlag.BTN_CANCEL, (style) =>
                        {
                            if (style == MessageBox.MessageBoxStyleFlag.BTN_OK)
                            {
                                SaveTeamInfo();
                                InbattlePetIdList.Clear();
                                InitMiningArea(sender.Index);
                                operating = 1;
                            }
                            else
                            {
                                InbattlePetIdList.Clear();
                                InitMiningArea(sender.Index);
                                operating = 2;
                            }
                        }, GameDocument.Instance.StrLib[1061], GameDocument.Instance.StrLib[1060]);
                        await Awaiters.Until(() => operating != 0);
                        return operating == 1;
                    }
                    else
                    {
                        InbattlePetIdList.Clear();
                        InitMiningArea(sender.Index);
                    }
                    break;
                case TeamTypeEnum.TteTheWar:
                    var theWarAllTeam = await GameDocument.Instance.TheWarManager.Environment.TeamManager.BeginGetAttackTeamDataList();
                    var thewar = theWarAllTeam[0];
                    if (sender.Index < theWarAllTeam.Count)
                    {
                        thewar = theWarAllTeam[sender.Index];
                    }
                    if (isChange())
                    {
                        int operating = 0;
                        MessageBox.Invoke(GameDocument.Instance.StrLib[333], GameDocument.Instance.StrLib[172], MessageBox.MessageBoxStyleFlag.BTN_OK | MessageBox.MessageBoxStyleFlag.BTN_CANCEL, (style) =>
                        {
                            if (style == MessageBox.MessageBoxStyleFlag.BTN_OK)
                            {
                                SaveTeamInfo();
                                InbattlePetIdList.Clear();
                                InitTheWar(thewar);
                                operating = 1;
                            }
                            else
                            {
                                InbattlePetIdList.Clear();
                                InitTheWar(thewar);
                                operating = 2;
                            }
                        }, GameDocument.Instance.StrLib[1061], GameDocument.Instance.StrLib[1060]);

                        await Awaiters.Until(() => operating != 0);

                        return operating == 1;
                    }
                    else
                    {
                        InbattlePetIdList.Clear();
                        InitTheWar(thewar);
                    }
                    break;
                default:
                    break;
            }
            AudioManager.PlaySound(91);
            return true;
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

        public void SkillClickAction(PrepareWarSkillItem skillItem)
        {
            if (CurViewEnum == TeamTypeEnum.TteEpisode)
            {
                return;
            }
            List<PrepareSkillSlot> skillSlots = new List<PrepareSkillSlot>();
            foreach (var item in preparewarSkillItemsDic.Keys)
            {
                skillSlots.Add(new PrepareSkillSlot(item, preparewarSkillItemsDic[item].SkillId, skillSlots));
            }

            var view = GameDocument.Instance.UIManager.ShowUI<PlayerSkillView>();
            if (view != null)
            {
                view.SetData(skillSlots, CurViewEnum, CurBattleType);
                //if (CurViewEnum == TeamTypeEnum.TteTheWar)
                //{
                //    view.SetWarData(GameDocument.Instance.TheWarManager.Environment.TeamManager.CurrentUse);
                //}
                //else
                //{
                //    if (CurTeamInfo != null)
                //        view.SetData(CurTeamInfo.TeamNum);
                //}
                //view.SetData(skillItem.CurPos, preparewarSkillItems[(int)TeamSkillPositionEnum.TspePosition1], preparewarSkillItems[(int)TeamSkillPositionEnum.TspePosition2], CurTeamInfo.TeamNum, () => { SaveTeamInfo_ButtonEx.interactable = isChange(); });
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

        /// <summary>
        /// 筛选后的事件
        /// </summary>
        private void FilterAction()
        {
            PrepareScrollView_LoopListView.gameObject.SetActive(petInfos.Count > 0);
            PrepareScrollView_LoopListView.UpdateList<IPetDisplay, PreparWarPetItem>(this, petInfos
             , (item) =>
            {
                //item.OnItemBeginDrag = Item_OnItemBeginDrag;
                //item.OnItemDrag = Item_OnItemDrag;
                //item.OnItemEndDrag = Item_OnItemEndDrag;
                item.SetParameter(this, CurViewEnum, CurTeamInfo != null ? CurTeamInfo.TeamNum : TeamNumEnum.TneTeamNull);
                item.action = ClickAction;
                item.Longaction = LongAction;
            }
             );
            SaveTeamInfo_ButtonEx.interactable = isChange(CurViewEnum != TeamTypeEnum.TteArena);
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
                                    //WarItemRemoveEvent(prepareWarItems[item]);
                                    break;
                                }
                            }
                            // sender.petInfo.petProto.Id
                            // sender.SetData(string.Empty, prepareWarManager.UnlockPosition, CurViewEnum);
                            // WarItemRemoveEvent(sender);
                            //   prepareWarManager.RemovePet((TeamPetPositionEnum)sender.CurPos, CurTeamInfo.TeamNum);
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
                                    //    prepareWarManager.ExchangePet(CurTeamInfo.TeamNum, (TeamPetPositionEnum)prepareWarItems[item].CurPos, (TeamPetPositionEnum)sender.CurPos);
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
                    SaveTeamInfo_ButtonEx.interactable = isChange(CurViewEnum != TeamTypeEnum.TteArena);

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
                item.SetResonanceFlag();
            }
        }

        private bool isChange(bool isSkill = true)
        {
            getTeamResonance();
            BondControInit();
            BattlePow();

            if (CurViewEnum == TeamTypeEnum.TteTheWar)
            {
                var allTheWarPetInfo = CurTheWarTeamInfo.GetTeamSlotList();
                for (int i = (int)TeamPetPositionEnum.TppePosition1; i <= (int)TeamPetPositionEnum.TppePosition15; i++)
                {
                    var petMap = allTheWarPetInfo.FirstOrDefault(s => s.SlotIndex + 1 == i); //下标加1
                    if (petMap != null && petMap.PetIdx != 0 && prepareWarItems[i].petInfo == null ||
                        petMap != null && prepareWarItems[i].petInfo != null && !(prepareWarItems[i].petInfo.InsId == petMap.PetIdx.ToString()))
                    {

                        return true;
                    }
                }

                foreach (var item in preparewarSkillItemsDic.Keys)
                {
                    var SlotIndex = item - 1;
                    if (SlotIndex >= 0)
                    {
                        var skillInfo = CurTheWarTeamInfo.GetSkillIdBySlotId(SlotIndex);
                        if (skillInfo != null && skillInfo.SkillId != preparewarSkillItemsDic[item].SkillId ||
                           skillInfo == null && preparewarSkillItemsDic[item].SkillId != 0)
                        {
                            return true;
                        }
                    }
                }
            }
            else
            {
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
                // if (isSkill)
                {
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


        #region 退出处理
        /// <summary>
        /// 没有保存时，尝试退出
        /// </summary>
        /// <returns></returns>
        bool NotSaveTryHide()
        {
            if (CurBattleType == BattleSubTypeEnum.BsteLtcpTeam)
            {
                if (!TeamHasPet())//组队，没有宠物编队时不能关闭
                {
                    MessageBox.Invoke(GameDocument.Instance.StrLib[333], GameDocument.Instance.StrLib[4520], MessageBox.MessageBoxStyleFlag.BTN_OK);
                    return false;
                }
            }
            return true;
        }
        /// <summary>
        /// 保存后尝试退出
        /// </summary>
        /// <returns></returns>
        bool SaveTryHide()
        {
            if (CurBattleType == BattleSubTypeEnum.BsteLtcpTeam)
            {
                if (!ViewHasPet())//组队，没有宠物编队时不能关闭
                {
                    MessageBox.Invoke(GameDocument.Instance.StrLib[333], GameDocument.Instance.StrLib[4519], MessageBox.MessageBoxStyleFlag.BTN_OK);
                    return false;
                }
            }
            return true;
        }
        /// <summary>
        /// 界面里是否有宠物
        /// </summary>
        /// <returns></returns>
        bool ViewHasPet()
        {
            bool hasPet = false;
            foreach (var item in prepareWarItems.Keys)
            {
                if (prepareWarItems[item].petInfo != null)
                {
                    hasPet = true;
                    break;
                }
            }
            return hasPet;
        }
        bool TeamHasPet()
        {
            bool hasPet = false;
            foreach (var it in CurTeamInfo.PetMap)
            {
                if (it != null && !string.IsNullOrEmpty(it.PetIdx))
                {
                    hasPet = true;
                    break;
                }
            }
            return hasPet;
        }
        #endregion
    }
}

