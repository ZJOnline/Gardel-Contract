using ETHotfix.GameManager;
using ETHotfix.Proto;
using Excel;
using ExcelModelBase;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.UI;
using ETModel;
using ETHotfix.PetUtils;
using System;
using static ETHotfix.MessageBox;

namespace ETHotfix
{
    /// <summary>
    /// 回退宠物状态
    /// </summary>
    public enum BackPetErrorCode
    {
        Success,
        /// <summary>
        /// 品质太低
        /// </summary>
        LowRairty,
        /// <summary>
        /// 有装备
        /// </summary>
        HasEquipment
    }
    public class PetLeaveCenterView : UIControllerBase
    {
        [UIFieldInit("okBtnText")]
        private Text okBtnText;
        [UIFieldInit("resItem")]
        private ConsumeBar resItem;
        [UIFieldInit("resItemGrid")]
        private GameObject resItemGrid;
        [UIFieldInit("leave")]
        private Button leave_Button;
        [UIFieldInit("allPutIn")]
        private Button allPutIn_Button;
        [UIFieldInit("iconParent2")]
        private Transform iconParent2;
        [UIFieldInit("iconParent1")]
        private Transform iconParent1;
        [UIFieldInit("shopBtn")]
        private Button shopBtn_Button;
        [UIFieldInit("petLeaveScrollView")]
        private SuperScrollView.LoopListView petLeaveScrollView_LoopListView;
        [UIFieldInit("LeaveHurdleItem")]
        private List<LeaveHurdleItem> LeaveHurdleItem;
        [UIFieldInit("LeaveNoPanle")]
        private GameObject LeaveNoPanle;
        [UIFieldInit("dischargeToggle")]
        private CommToggle dischargeToggle;
        [UIFieldInit("reorderToggle")]
        private CommToggle reorderToggle;
        [UIFieldInit("dischargePage")]
        private GameObject dischargePage;
        [UIFieldInit("reorderPage")]
        private GameObject reorderPage;
        [UIFieldInit("recorderConsumeBar")]
        private ConsumeBar recorderConsumeBar;

        [UIFieldInit("resItemGrid")]
        public ETHotfix.UIControlPool resItemGrid_UIControlPool;
        [UIFieldInit("AutoDisCharge")]
        public UnityEngine.UI.Toggle AutoDisCharge;

        [UIFieldInit("resReturnLoopList")]
        public SuperScrollView.LoopListView resReturnLoopList_LoopListView;

        PetViewManager manager;
        PetFreeManger freeManager;
        private StrLib strLib;
        /// <summary>
        /// 解除契约列表
        /// </summary>
        List<IPetAlltemItemDataContext> CurrentPetItems
        {
            get
            {
                if (IsDischargeMode)
                {
                    return dischargePetItems;
                }
                return reorderPetItems;
            }
        }
        /// <summary>
        /// 是不是解除契约模式
        /// </summary>
        public bool IsDischargeMode
        {
            get
            {
                return GameDocument.Instance.PetViewManager.currentSetting.DischargeMode == DischargeMode.Remove;
            }
        }

        /// <summary>
        /// 是否是回退模式
        /// </summary>
        bool IsBackPetMode => DischargeMode == DischargeMode.PetBack;
        public DischargeMode DischargeMode
        {
            get
            {
                return GameDocument.Instance.PetViewManager.currentSetting.DischargeMode;
            }
            set
            {
                GameDocument.Instance.PetViewManager.currentSetting.DischargeMode = value;
                currentMode = value;
            }
        }
        DischargeMode currentMode;
        /// <summary>
        /// 解除契约列表
        /// </summary>
        List<IPetAlltemItemDataContext> dischargePetItems = new List<IPetAlltemItemDataContext>();
        /// <summary>
        /// 重订契约列表
        /// </summary>
        List<IPetAlltemItemDataContext> reorderPetItems = new List<IPetAlltemItemDataContext>();
        List<PetCommonData> getPetQualitySort = new List<PetCommonData>();
        PetInfo[] petLeaveDataSave = new PetInfo[maxLeaveNumber];
        private int qualityUpCount;

        Dictionary<Vector2Int, int> currentRes = new Dictionary<Vector2Int, int>();
        Dictionary<Vector2Int, int> tempRes = new Dictionary<Vector2Int, int>();
        Dictionary<Vector2Int, RewardView> rewardViewDic = new Dictionary<Vector2Int, RewardView>();
        /// <summary>
        /// 返还资源rewards
        /// </summary>
        public List<RewardView> returnRewards = new List<RewardView>();
        /// <summary>
        /// 觉醒返回资源
        /// </summary>
        Dictionary<Vector2Int, int> awakeRetrunRes = new Dictionary<Vector2Int, int>();
        List<PetFreeConfig> tempConfigList1 = new List<PetFreeConfig>();
        List<PetFreeConfig> tempConfigList2 = new List<PetFreeConfig>();
        public const int maxLeaveNumber = 8;
        /// <summary>
        /// 每行个数
        /// </summary>
        int eachLineCount = 6;
        /// <summary>
        /// 行数
        /// </summary>
        int lineCount = 6;
        /// <summary>
        /// 能够回退的最小品质
        /// </summary>
        int backPetMinRarity = GameDocument.Instance.GameConfig.rarityresetminrarity;
        const int backPetMinLvl = 2;
        protected override void OnAwake()
        {
            freeManager = GameDocument.Instance.PetFreeManger;
            manager = GameDocument.Instance.PetViewManager;
            strLib = GameDocument.Instance.StrLib;
            leave_Button.onClick.Add(OnLeavePet);
            //一键添加放生宠物
            allPutIn_Button.onClick.Add(OneKeyLeave);
            shopBtn_Button.onClick.Add(() => { ShopView.ShowShopByID(ShopTypeEnum.StePet); });
            reorderToggle.ChoesIt();
            recorderConsumeBar.SetCfgInfo(GameDocument.Instance.GameConfig.rebornpet);
            AutoDisCharge.onValueChanged.Add(OnAutoDischargeChange);
        }
        public void SetMode()
        {
            currentMode = DischargeMode;
            switch (DischargeMode)
            {
                case DischargeMode.Remove:
                    dischargeToggle.gameObject.SetActive(true);
                    dischargeToggle.ChoesIt();
                    AutoDisCharge.isOn = GameDocument.Instance.PlayerManager.AutoFreePet;
                    reorderToggle.gameObject.SetActive(false);
                    break;
                case DischargeMode.PetBack:
                    dischargeToggle.gameObject.SetActive(false);
                    reorderToggle.gameObject.SetActive(true);
                    reorderToggle.ChoesIt();
                    break;
                default:
                    break;
            }


            RestSelectList();
            reorderPage.SetActive(!IsDischargeMode);
            dischargePage.SetActive(IsDischargeMode);
            if (IsDischargeMode)
            {
                okBtnText.text = GameDocument.Instance.StrLib[2542];
            }
            else
            {
                okBtnText.text = GameDocument.Instance.StrLib[1107];
            }
            RefreshRecorderConsume();
        }
        void RestSelectList()
        {
            foreach (var it in CurrentPetItems)
            {
                it.isPetPitchOn = false;
            }
            petLeaveScrollView_LoopListView.UpdateList<IPetAlltemItemDataContext, PetLeaveItem>(this, CurrentPetItems, (item) =>
            {
                item.petLeaveItemAction = PetLeaveItemInfo;
            });
            InitShow();
            RefreshRecorderConsume();
        }


        public void InitShow()
        {
            leave_Button.interactable = true;

            InitResItem();
            CleanPetData();
            SetCurrentRes();
            ShowResText();
            InitPetLeave();
        }
        protected override void OnShow()
        {
            InitShow();
            freeManager.OnPetCompoundUpdata += OnPetLeaveViewUpdate;
            manager.PetTeamUpdate += Manager_PetTeamUpdate;
            freeManager.OnPetCompoundUpdataError += Manager_OnPetCompoundUpdataError;
            for (int i = 0; i < LeaveHurdleItem.Count; i++)
            {
                LeaveHurdleItem[i].RestListenr().LeaveHurdleItemAction += BackPet;
            }
            RefreshRecorderConsume();
        }

        private void Manager_OnPetCompoundUpdataError()
        {
            InitShow();
        }

        private void Manager_PetTeamUpdate(List<PetInfo> petInfos)
        {
            petLeaveScrollView_LoopListView.RefreshAllShownItem();
        }

        int consum = 0;
        public void RefreshRecorderConsume()
        {
            consum = GameDocument.Instance.GameConfig.rebornpet[2] * LeaveHurdleItem.Where((it) => it.petinfo != null && it.petinfo.Level >= GameDocument.Instance.GameConfig.rebornpetlv).Count();
            recorderConsumeBar.SetTargetNumber(consum);
        }

        protected override void OnHide()
        {
            freeManager.OnPetCompoundUpdata -= OnPetLeaveViewUpdate;
            manager.PetTeamUpdate -= Manager_PetTeamUpdate;
            freeManager.OnPetCompoundUpdataError -= Manager_OnPetCompoundUpdataError;
            for (int i = 0; i < LeaveHurdleItem.Count; i++)
            {
                LeaveHurdleItem[i].LeaveHurdleItemAction -= BackPet;
            }
        }
        public void LoadPetLeaveDataSort()
        {
            dischargePetItems.Clear();
            reorderPetItems.Clear();
            //getPetQualitySort.Clear(); 
            getPetQualitySort = manager.PetLvlSortList.OrderBy((it) =>
            {
                int changeStatus = 0;
                int inTeamStatus = 0;
                if (it.GetPetInfo().petProto.PetChangeStatus > 0)
                {
                    changeStatus = 100;
                }
                else if (it.GetPetInfo().petProto.PetTeamStatus > 0)
                {
                    inTeamStatus = 10;
                }
                return changeStatus + inTeamStatus + it.GetPetInfo().Rarity;
            }).Where((it) => it.GetPetInfo().petProto.PetLockStatus == 0).ToList();
            foreach (var it in getPetQualitySort)
            {
                PetInfo petInfo = it.GetPetInfo();
                PetLeaveData data = new PetLeaveData()
                {
                    petinfo = petInfo,
                    isLoock = petInfo.petProto.PetLockStatus,
                    isPetPitchOn = false,
                    isBgShow = false
                };
                dischargePetItems.Add(data);
                if (petInfo.Level >= backPetMinLvl || petInfo.Rarity >= backPetMinRarity)
                {
                    reorderPetItems.Add(data);
                }
            }

            int itemCount = dischargePetItems.Count;
            if (itemCount < eachLineCount * lineCount)
            {
                for (int i = 0; i < (eachLineCount * lineCount - itemCount); i++)
                {
                    dischargePetItems.Add(new PetLeaveData()
                    {
                        isBgShow = true
                    });
                }
            }
            else
            {
                if (itemCount % eachLineCount != 0)
                {
                    for (int i = 0; i < (eachLineCount - itemCount % eachLineCount); i++)
                        dischargePetItems.Add(new PetLeaveData()
                        {
                            isBgShow = true
                        });
                }
            }

            itemCount = reorderPetItems.Count;
            if (itemCount < eachLineCount * lineCount)
            {
                for (int i = 0; i < (eachLineCount * lineCount - itemCount); i++)
                {
                    reorderPetItems.Add(new PetLeaveData()
                    {
                        isBgShow = true
                    });
                }
            }
            else
            {
                if (itemCount % eachLineCount != 0)
                {
                    for (int i = 0; i < (eachLineCount - itemCount % eachLineCount); i++)
                        reorderPetItems.Add(new PetLeaveData()
                        {
                            isBgShow = true
                        });
                }
            }

            petLeaveScrollView_LoopListView.UpdateList<IPetAlltemItemDataContext, PetLeaveItem>(this, CurrentPetItems, (item) =>
            {
                item.petLeaveItemAction = PetLeaveItemInfo;
            });
        }
        private void OnPetLeaveViewUpdate(DischargeMode discharge, List<Reward> rewards)
        {
            StartCoroutine(PetLeaveViewUpdate(discharge, rewards));
        }

        /// <summary>
        /// 宠物放生开始
        /// </summary>
        /// <param name="retCodeEnum"></param>
        private IEnumerator PetLeaveViewUpdate(DischargeMode discharge, List<Reward> rewards)
        {
            foreach (var it in LeaveHurdleItem)
            {
                if (it.petinfo != null)
                {
                    StartCoroutine(it.PlayEffect(effectShowTime));
                }
            }
            yield return new WaitForSeconds(effectShowTime);
            List<RewardView> rewardsList = new List<RewardView>();

            foreach (var item in returnRewards)
            {
                if (item.Type == RewardTypeEnum.RteRune)
                {
                    rewardsList.Add(item);
                }

            }
            CleanPetData();
            LoadPetLeaveDataSort();
            SetCurrentRes();
            ShowResText();
            RefreshRecorderConsume();

            petLeaveScrollView_LoopListView.RefreshAllShownItem();

            for (int i = 0; i < LeaveHurdleItem.Count; i++)
            {
                LeaveHurdleItem[i].SetInfo(null);
            }
            leave_Button.interactable = true;

            foreach (var it in rewards)
            {
                RewardView rewardView = new RewardView(it);
                rewardsList.Add(rewardView);
            }
            CommGetView.Invoke(PetTools.OrderPetLeaveList(rewardsList));
        }

        public float effectShowTime = 1f;
        void ShowResText()
        {
            foreach (var it in rewardViewDic)
            {
                it.Value.Num = 0;
            }
            foreach (var it in currentRes)
            {
                if (!rewardViewDic.ContainsKey(it.Key))
                {
                    rewardViewDic.Add(it.Key, new RewardView(it.Key.x, it.Key.y, 0));
                }
                rewardViewDic[it.Key].Num += it.Value;
            }
            returnRewards.Clear();
            foreach (var it in petLeaveDataSave)
            {
                if (it != null)
                {
                    if (it.GemCfgId != 0)
                    {
                        returnRewards.Add(new RewardView(Proto.RewardTypeEnum.RteGem, it.GemCfgId, 0));
                    }
                    List<PetRuneInfo> petRunes = GameDocument.Instance.RuneManager.FindPetRunesByPetIdx(it.InsId);
                    foreach (var s in petRunes)
                    {
                        var reward = new RewardView(Proto.RewardTypeEnum.RteRune, s.ID, 1);
                        reward.ExtraParameter = s;
                        returnRewards.Add(reward);
                    }
                }
            }
            foreach (var it in currentRes.Keys)
            {
                if (rewardViewDic.ContainsKey(it))
                {
                    if (rewardViewDic[it].Num > 0)
                    {
                        var rewardView = rewardViewDic[it];
                        if (rewardView.Type == RewardTypeEnum.RtePet)
                        {
                            rewardView.ExtraParameter = new PetDisplay(rewardView.Id, 1, GameDocument.Instance.GameConfig.afterrarityresetrarity);
                        }
                        returnRewards.Add(rewardView);
                    }
                }
            }
            returnRewards = PetTools.OrderPetLeaveList(returnRewards);
            resReturnLoopList_LoopListView.UpdateList<RewardView, CommItem>(this, returnRewards);
        }
        private void InitPetLeave()
        {
            for (int i = 0; i < LeaveHurdleItem.Count; i++)
            {
                LeaveHurdleItem[i].SetInfo(null);
            }
        }

        public void OneKeyLeave()
        {
            int saveCount = GetSavePetCount();
            if (saveCount >= maxLeaveNumber || saveCount >= CurrentPetItems.Count)
            {
                return;
            }
            int index = GetFirstNull();
            for (int i = 0; i < CurrentPetItems.Count; i++)
            {
                PetInfo pet = CurrentPetItems[i].petinfo;
                if (pet == null)
                    continue;
                if (CurrentPetItems[i].isPetPitchOn)//选中了的就不加了
                    continue;
                if (!pet.petProto.CanOneKeyLeaveLeave())
                    continue;
                if (IsBackPetMode && CanBackPet(pet) != BackPetErrorCode.Success)
                {
                    continue;
                }
                if (index >= petLeaveDataSave.Length)
                {
                    break;
                }
                for (; index < petLeaveDataSave.Length; index++)
                {
                    if (!HasKeyData(index))//组队中不能被一键选中
                    {
                        petLeaveDataSave[index] = pet;
                        CurrentPetItems[i].isPetPitchOn = true;
                        index++;
                        break;
                    }
                }
            }
            petLeaveScrollView_LoopListView.RefreshAllShownItem();
            AutoSortItems();
            SetCurrentRes();
            RefreshRecorderConsume();
            ShowResText();
        }
        void BackPet(LeaveHurdleItem item)
        {
            BackPet(item.petinfo.petProto.Id);
        }
        /// <summary>
        /// 点击按钮，宠物返还
        /// </summary>
        /// <param name="item"></param>
        private void BackPet(string id)
        {
            int index = LeaveHurdleItem.FindIndexEx((it) => it.petinfo.petProto.Id == id);
            IPetAlltemItemDataContext petAlltem = CurrentPetItems.FirstOrDefault((it) => it.petinfo != null && it.petinfo.petProto.Id == id);
            petAlltem.isPetPitchOn = false;
            petLeaveScrollView_LoopListView.RefreshAllShownItem();


            //重新赋值
            LeaveHurdleItem[index].SetInfo(null);

            petLeaveDataSave[index] = null;

            AutoSortItems();
            SetCurrentRes();
            ShowResText();
            RefreshRecorderConsume();
        }
        public IPetAlltemItemDataContext FindLeaveItem(string id)
        {
            foreach (var it in CurrentPetItems)
                if (it.petinfo.petProto.Id == id)
                {
                    return it;
                }
            return null;
        }

        private void SelectPet(PetLeaveItem item)
        {
            int index = GetFirstNull();
            LeaveHurdleItem[index].SetInfo(item.petInfo);
            //foreach (var it in GetRes(item.petInfo))
            //{
            //    if (currentRes.ContainsKey(it.Key))
            //    {
            //        currentRes[it.Key] += it.Value;
            //    }
            //}

            item.IsPitchOn = true;

            FindLeaveItem(item.petInfo.petProto.Id).isPetPitchOn = true;
            petLeaveDataSave[index] = item.petInfo;
            AutoSortItems();
            SetCurrentRes();
            ShowResText();
            RefreshRecorderConsume();
        }

        /// <summary>
        /// 选择放生的宠物
        /// </summary>
        /// <param name="item"></param>
        public void PetLeaveItemInfo(PetLeaveItem item)
        {
            if (item.isBgShow) { return; }
            if (item.IsPitchOn)
            {
                foreach (PetInfo pet in petLeaveDataSave)
                {
                    if (pet == item.petInfo)
                    {//选中同一个表示取消
                        BackPet(item.petInfo.petProto.Id);
                        return;
                    }
                }
            }
            if (GetSavePetCount() >= maxLeaveNumber) { return; }
            if (IsBackPetMode)
            {
                BackPetErrorCode code = CanBackPet(item.petInfo);
                switch (code)
                {
                    case BackPetErrorCode.Success:
                        break;
                    case BackPetErrorCode.LowRairty:
                        Invoke(strLib[333], strLib[7770151], MessageBoxStyleFlag.BTN_OK);
                        return;
                    case BackPetErrorCode.HasEquipment:
                        Invoke(strLib[333], strLib[7770215], MessageBoxStyleFlag.BTN_OK);
                        return;
                }
            }
            if (item.petInfo.petProto.PetTeamStatus > 0)
            {
                TerminateTeamMessageBox.Invoke(item.petInfo.InsId, (isOk) =>
                {
                    if (isOk)
                    {
                        SelectPet(item);
                    }
                });
                //MessageBox.Invoke(strLib[333], strLib[1181], MessageBox.MessageBoxStyleFlag.BTN_OK | MessageBox.MessageBoxStyleFlag.BTN_CANCEL, (s) =>
                //{
                //    if (s == MessageBox.MessageBoxStyleFlag.BTN_OK)
                //    {
                //        SelectPet(item);
                //    }
                //});
            }
            else
            {
                SelectPet(item);
            }

        }
        /// <summary>
        /// 稀有品质
        /// </summary>
        int uncommonQuality = 4;
        /// <summary>
        /// 高品质
        /// </summary>
        int hightQuality = 5;
        /// <summary>
        /// 是否可以回退宠物 
        /// </summary>
        private BackPetErrorCode CanBackPet(PetInfo pet)
        {
            //if (pet.Rarity < backPetMinRarity)
            //{
            //    return BackPetErrorCode.LowRairty;
            //}
            if (RuneUtils.IsEquipRune(pet.InsId))
            {
                return BackPetErrorCode.HasEquipment;
            }
            if (!string.IsNullOrEmpty(pet.GemId))
            {
                return BackPetErrorCode.HasEquipment;
            }
            return BackPetErrorCode.Success;
        }
        private bool CanRebirt(PetInfo pet)
        {
            if (pet.Level <= 1)
                return false;
            return true;
        }

        public void OnLeavePet()
        {
            if (!IsDischargeMode)
            {
                if (!ResUtil.TryUseResNotShowTip(recorderConsumeBar.resList))
                {
                    return;
                }
            }
            if (IsBackPetMode)
            {
                bool isSuccess = true;
                foreach (var item in petLeaveDataSave)
                {
                    if (item != null)
                    {
                        var code = CanBackPet(item);
                        switch (code)
                        {
                            case BackPetErrorCode.Success:
                                break;
                            case BackPetErrorCode.LowRairty:
                                Invoke(strLib[333], strLib[7770151], MessageBoxStyleFlag.BTN_OK, (s) => RestSelectList());
                                return;
                            case BackPetErrorCode.HasEquipment:
                                Invoke(strLib[333], strLib[7770215], MessageBoxStyleFlag.BTN_OK, (s) => RestSelectList());
                                return;
                        }
                        if (code != BackPetErrorCode.Success)
                        {
                            isSuccess = false;
                            break;
                        }
                    }
                }
                if (isSuccess)
                    SendLeaveToSever();
            }
            else
            {

                qualityUpCount = 0;
                int lowLvlCount = 0;
                //int highQuality = 0;
                for (int index = 0; index < petLeaveDataSave.Length; index++)
                {
                    PetInfo pet = petLeaveDataSave[index];
                    if ((pet != null))
                    {
                        if (pet.Rarity >= uncommonQuality)
                        {
                            qualityUpCount++;
                            //if (petLeaveDataSave[index].petConfig.petrarity >= hightQuality)
                            //{
                            //    highQuality++;
                            //}
                        }
                        if (pet.Level <= 1)
                            lowLvlCount++;
                    }
                }
                if (qualityUpCount > 0)
                {
                    //string tip = highQuality > 0 ? strLib[917] : strLib[546];
                    GameDocument.Instance.UIManager.ShowUI<MessageBox>();
                    MessageBox.Invoke(strLib[333], strLib[546], MessageBox.MessageBoxStyleFlag.BTN_CANCEL | MessageBox.MessageBoxStyleFlag.BTN_OK, (style) =>
                    {
                        if (style == MessageBox.MessageBoxStyleFlag.BTN_OK)
                        {
                            SendLeaveToSever();
                        }
                    });
                }
                else
                {
                    SendLeaveToSever();
                }
            }
        }
        List<string> cahchePetIDs = new List<string>();
        public void SendLeaveToSever()
        {

            cahchePetIDs.Clear();
            if (GetSavePetCount() <= 0) { return; }
            for (int i = 0; i < petLeaveDataSave.Length; i++)
            {
                if (petLeaveDataSave[i] != null)
                    cahchePetIDs.Add(petLeaveDataSave[i].petProto.Id);
            }
            if (cahchePetIDs.Count > 0)
            {
                if (IsDischargeMode && !PetTools.CanDiscardPet(cahchePetIDs.Count))
                {
                    TipsView.ShowTipsView(string.Format(GameDocument.Instance.StrLib[7606], GameDocument.Instance.PrepareWarManager.UnlockPosition));
                    return;
                }
                freeManager.PetLeave(cahchePetIDs, DischargeMode);
            }

            leave_Button.interactable = false;
        }
        int GetFirstNull()
        {
            for (int i = 0; i < petLeaveDataSave.Length; i++)
            {
                if (!HasKeyData(i))
                    return i;
            }
            return petLeaveDataSave.Length - 1;
        }
        bool HasKeyData(int key)
        {
            return petLeaveDataSave[key] != null;
        }
        void CleanPetData()
        {
            for (int i = 0; i < petLeaveDataSave.Length; i++)
            {
                petLeaveDataSave[i] = null;
            }
        }
        int GetSavePetCount()
        {
            int count = 0;
            for (int i = 0; i < petLeaveDataSave.Length; i++)
            {
                if (HasKeyData(i))
                    count++;
            }
            return count;
        }
        /// <summary>
        /// 自动补全数据并刷新ui
        /// </summary>
        void AutoSortItems()
        {
            List<PetInfo> pets = new List<PetInfo>();
            for (int i = 0; i < petLeaveDataSave.Length; i++)
            {
                if (HasKeyData(i))
                {
                    pets.Add(petLeaveDataSave[i]);
                }
            }

            for (int i = 0; i < petLeaveDataSave.Length; i++)
            {
                if (pets.Count > i)
                {
                    petLeaveDataSave[i] = pets[i];
                }
                else
                {
                    petLeaveDataSave[i] = null;
                }
                if (HasKeyData(i))
                {
                    LeaveHurdleItem[i].SetInfo(petLeaveDataSave[i]);
                }
                else
                {
                    LeaveHurdleItem[i].SetInfo(null);
                }
            }
        }

        #region Res
        List<PetInfo> tempPetInfos = new List<PetInfo>();

        void InitResItem()
        {
            currentRes.Clear();
        }
        /// <summary>
        /// 根据选中宠物来显示资源
        /// </summary>
        public void SetCurrentRes()
        {
            tempPetInfos.Clear();
            tempConfigList2.Clear();
            InitResItem();
            foreach (PetInfo data in petLeaveDataSave)
            {
                if (data != null)
                    tempPetInfos.Add(data);
            }

            foreach (PetInfo info in tempPetInfos)
            {
                Dictionary<Vector2Int, int> res = GetRes(info);
                foreach (var it in res)
                {
                    if (!currentRes.ContainsKey(it.Key))
                    {
                        currentRes[it.Key] = 0;
                    }
                    currentRes[it.Key] += it.Value;
                }
            }

            foreach (PetInfo info in tempPetInfos)//觉醒资源返回
            {
                var awakenRes = GetPetAwakeReturnRes(info);
                foreach (var it in awakenRes)
                {
                    if (!currentRes.ContainsKey(it.Key))
                    {
                        currentRes.Add(it.Key, 0);
                    }
                    currentRes[it.Key] += it.Value;
                }
            }
        }

        private Dictionary<Vector2Int, int> GetPetAwakeReturnRes(PetInfo info)
        {
            awakeRetrunRes.Clear();
            foreach (var item in info.petProto.Awake)
            {
                var allexp = manager.PetAwakenLogic.GetAwakeCfg(item.Type, item.Level, info.PetConfig.propertymodel).cumuexp;
                allexp += item.CurExp;
                int currentExp = allexp;
                List<ItemPetAwakeExpConfig> itemList = manager.PetAwakenLogic.GetItemPetAwakeExpConfigsByType(item.Type);
                for (int i = itemList.Count - 1; i >= 0; i--)
                {
                    if (currentExp <= 0)
                        break;
                    ItemPetAwakeExpConfig awakeExpItem = itemList[i];
                    if (currentExp >= awakeExpItem.exp)
                    {
                        int number = (int)(currentExp / (float)awakeExpItem.exp);
                        if (number > 0)
                        {
                            var key = new Vector2Int((int)RewardTypeEnum.RteItem, awakeExpItem.itemid);
                            if (!awakeRetrunRes.ContainsKey(key))
                            {
                                awakeRetrunRes.Add(key, 0);
                            }
                            awakeRetrunRes[key] += number;
                            currentExp -= number * awakeExpItem.exp;
                        }
                    }
                }
            }
            return awakeRetrunRes;
        }

        internal void RevertUI()
        {
            GameDocument.Instance.PetViewManager.currentSetting.DischargeMode = currentMode;
            InitShow();
            SetMode();
            //RefreshRecorderConsume();
        }

        public List<PetFreeConfig> GetConfigs(PetInfo info)
        {
            tempConfigList1.Clear();
            PetFreeConfig petFreeByLvl = freeManager.FindPetFree(PetUpType.level, info.petProto.PetLvl);
            PetFreeConfig petFreeByRarity = freeManager.FindPetFree(PetUpType.rarity, info.Rarity);

            tempConfigList1.Add(petFreeByLvl);
            tempConfigList1.Add(petFreeByRarity);
            if (info.EvolveLv > 0)
            {
                PetFreeConfig petFreeByEvolution = freeManager.FindPetFree(PetUpType.evolution, info.EvolveLv);
                tempConfigList1.Add(petFreeByEvolution);
            }
            return tempConfigList1;
        }
        /// <summary>
        /// 获得宠物放生或者重订返还的资源
        /// </summary>
        /// <param name="info"></param>
        /// <returns></returns>
        public Dictionary<Vector2Int, int> GetRes(PetInfo info)
        {
            Dictionary<Vector2Int, int> resByConfig = GetResByConfig(GetConfigs(info), info.PetConfig.IsPetCore());
            if (IsBackPetMode)//重订契约品质回退返还的材料
            {
                PetBackConfig petBackCfg = freeManager.GetPetBackCfg(info.Rarity, info.PetType);
                if (petBackCfg != null)
                {
                    var resources = petBackCfg.resources;
                    int count = petBackCfg.petcount;//需要加上自己本身宠物
                    ResUtil.AddResByList(resByConfig, new List<List<int>>() { new List<int>() { (int)RewardTypeEnum.RtePet, info.Id, count } });
                    ResUtil.AddResByList(resByConfig, resources);
                }
            }
            return resByConfig;
        }

        public Dictionary<Vector2Int, int> GetResByConfig(List<PetFreeConfig> configs, bool isPetCore)
        {
            tempRes.Clear();
            foreach (PetFreeConfig config in configs)
            {
                if (IsDischargeMode)
                {
                    ResUtil.AddResByList(tempRes, config.rewardbylvl);
                    if (isPetCore)
                    {
                        ResUtil.AddResByList(tempRes, config.petcorereward);
                    }
                }
                else
                {
                    ResUtil.AddResByList(tempRes, config.reorderbylvl);
                    if (isPetCore)
                    {
                        ResUtil.AddResByList(tempRes, config.petcorereorder);
                    }
                }
            }
            return tempRes;
        }
        #endregion

        private async void OnAutoDischargeChange(bool select)
        {
            if (select == GameDocument.Instance.PlayerManager.AutoFreePet)
            {
                return;
            }
            if (select)
            {
                MessageBox.Invoke(GameDocument.Instance.StrLib[9709], GameDocument.Instance.StrLib[9708], MessageBoxStyleFlag.BTN_CANCEL | MessageBoxStyleFlag.BTN_OK, async (flag) =>
                {
                    if (flag == MessageBoxStyleFlag.BTN_OK)
                    {
                        var b = await GameDocument.Instance.PetGemInscriptionManager.Send_CS_PetBagSetting(true);
                        if (b)
                        {
                            TipsView.ShowTipsView(GameDocument.Instance.StrLib[9710]);
                        }
                        else
                        {
                            AutoDisCharge.isOn = false;
                        }
                    }
                    else
                    {
                        AutoDisCharge.isOn = false;
                    }
                });
            }
            else
            {
                var b = await GameDocument.Instance.PetGemInscriptionManager.Send_CS_PetBagSetting(false);
                if (b)
                {
                    TipsView.ShowTipsView(GameDocument.Instance.StrLib[9711]);
                }
                else
                {
                    AutoDisCharge.isOn = true;
                }
            }
        }
    }
}