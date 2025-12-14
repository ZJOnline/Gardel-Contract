using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using GameClass;
using UnityEngine.UI;
using System.Linq;
using ETHotfix.Proto;
using ETModel;
using SuperScrollView;
using ETHotfix.GameManager;
using System;
using Excel;
using GameClass.UI;

namespace ETHotfix
{
    /// <summary>
    /// 宠物背包主ui
    /// </summary>
    [UIViewModel("PetPackageMainUI", EnumUIType.Page)]
    public partial class PetPackageMainUI : UIViewModelBase, IRevertableUI
    {
        private bool isHide = false;
        private SortPetEnum m_SortType;
        public SortPetEnum SortType
        {
            get => m_SortType;
            set
            {
                GameDocument.Instance.PetViewManager.currentSetting.sortType = value;
                m_SortType = value;
            }
        }
        PetBagPage m_currentPage;
        /// <summary>
        /// 当前选择的分页
        /// </summary>
        private PetBagPage currentPage
        {
            get => m_currentPage;
            set
            {
                m_currentPage = value;
                GameDocument.Instance.PetViewManager.currentSetting.petBagPage = value;
            }
        }
        PetType m_currentFilterType;
        /// <summary>
        /// 当前选择的宠物类型
        /// </summary>
        private PetType currentFilterType
        {
            get => m_currentFilterType;
            set
            {
                GameDocument.Instance.PetViewManager.currentSetting.filterType = value;
                m_currentFilterType = value;
            }
        }
        private int addPackagNumber = 0;
        public int AddPackagNumber
        {
            get { return addPackagNumber; }
            set
            {
                addPackagNumber = value;
                //addPackageIcon_ButtonEx.gameObject.SetActive(!manager.IsMaxBag(addPackagNumber));
            }
        }
        private int addPackageCapacity;
        private int qualityUpCount;

        private PetViewManager manager;
        private PetMapManager mapManager;

        private StrLib strLib;

        private AllCenterCurrecy allcenter;

        private PetLeaveCenterView leaveCenter;
        private PetAdvancedCenter advancedCenter;


        public List<PetCommonData> petItems;

        private RewardView rewardView;
        public override CommonTools.BroadcastType broadcastType => base.broadcastType | CommonTools.BroadcastType.EMS_Pet;

        private Dictionary<int, List<PetCommonData>> petMaps = new Dictionary<int, List<PetCommonData>>();

        private Dictionary<int, List<PetCommonData>> petDebrisType = new Dictionary<int, List<PetCommonData>>();
        protected override void OnAwake()
        {
            manager = GameDocument.Instance.PetViewManager;
            mapManager = GameDocument.Instance.PetMapManager;
            petMaps = mapManager.PetMaps;
            strLib = GameDocument.Instance.StrLib;

            allcenter = allCenter;


            petItems = new List<PetCommonData>();


            addPackageIcon_ButtonEx.onClick.Add(() =>
            {
                manager.TryEnterAddPetBagView();
                //PetBagConfig petBagEnlarge = manager.PetBagfindByEnlargeTime(AddPackagNumber);
                //if (petBagEnlarge == null)
                //{
                //    return;
                //}
                //rewardView = new RewardView(petBagEnlarge.petbagconsume[0], petBagEnlarge.petbagconsume[1], petBagEnlarge.petbagconsume[2]);
                //MessageBox.Invoke(strLib[333], string.Format(strLib[544], petBagEnlarge.petbagconsume[2], rewardView.Name, petBagEnlarge.petbagenlarge),
                //    MessageBox.MessageBoxStyleFlag.BTN_CANCEL | MessageBox.MessageBoxStyleFlag.BTN_OK, (style) =>
                //    {
                //        if (style == MessageBox.MessageBoxStyleFlag.BTN_OK)
                //        {
                //            if (ResUtil.TryUseResNotShowTip(petBagEnlarge.petbagconsume))
                //            {
                //                manager.AddPackageCapacity(0);
                //            }
                //        }
                //    });
            });
            all_CommToggle.ChoesAction = ((it, isChoes) =>
              {
                  if (isChoes)
                  {
                      currentFilterType = PetType.All;
                      SetPageTypeInfo(PetBagPage.PetBag);
                  }
              });
            debris_CommToggle.ChoesAction = ((it, isChoes) =>
              {
                  if (isChoes)
                  {
                      currentFilterType = PetType.All; 
                      SetPageTypeInfo(PetBagPage.Debris);
                  }
              });
            leave_CommToggle.ChoesAction = ((it, isChoes) =>
              {
                  if (isChoes)
                      SetPageTypeInfo(PetBagPage.Leave);
              });
            leave_CommToggle.clickDisable = (it) =>
            {
                TipsView.ShowTipsView(string.Format(GameDocument.Instance.StrLib[127], CommonTools.GetUnlockTip(EnumFunction.PetDischarge)));
            };
            relieve_CommToggle.ChoesAction = ((it, isChoes) =>
            {
                if (isChoes)
                    SetPageTypeInfo(PetBagPage.Relieve);
            });
            relieve_CommToggle.clickDisable = (it) =>
            {
                TipsView.ShowTipsView(string.Format(GameDocument.Instance.StrLib[127], CommonTools.GetUnlockTip(EnumFunction.PetDischarge)));
            };
            map_CommToggle.ChoesAction = ((it, isChoes) =>
             {
                 if (isChoes)
                     SetPageTypeInfo(PetBagPage.Map);
             });
            advance_CommToggle.ChoesAction = ((it, isChoes) =>
            {
                if (isChoes)
                    SetPageTypeInfo(PetBagPage.PetAdvance);
            });
            back_ButtonEx.onClick.Add(() =>
            {
                Hide();
                isHide = true;
                Rest();
            });
            //排序
            petType_PetTypeCurrecy.ChoesAction += OnChoesPet;



            sorts.ChoesSort = (it) =>
              {
                  SortType = it;
                  UpdatePetSort();
              };


            //getColloectAward_ButtonEx.onClick.Add(() => { manager.PetCollectRewardRequest(); });

            Btn_OneKeyUse_ButtonEx.onClick.Add(() =>
            {
                if (string.IsNullOrEmpty(PlayerPrefsUtils.GetString(PlayerPrefsUtils.FirstOneKeyComposePetKey)))
                {
                    PlayerPrefsUtils.AddVale(PlayerPrefsUtils.FirstOneKeyComposePetKey, PlayerPrefsUtils.OneStr);
                    MessageBox.Invoke(GameDocument.Instance.StrLib[333], string.Format(GameDocument.Instance.StrLib[1374], GameDocument.Instance.GameConfig.maxonekeycomposepetcount), MessageBox.MessageBoxStyleFlag.BTN_OK, (it) =>
                      {
                          if (it == MessageBox.MessageBoxStyleFlag.BTN_OK)
                          {
                              manager.TryCSPetFragmentAllUse();
                          }
                      });
                }
                else
                {
                    manager.TryCSPetFragmentAllUse();
                }
            });
            shopBtn_ButtonEx.onClick.Add(() => { ShopView.ShowShopByID(ShopTypeEnum.StePet); });
        }


        protected override void OnShow()
        {
            InitView();
            RefreshAddPackage();
            manager.OnAddPackageCapacity += RefreshAddPackage;
            manager.OnPetFragmentUpdate += OnPetFragmentUpdate;
            mapManager.UpdatePetCollectAction += OnUpdatePetCollect;
            manager.RemovePetAction += OnRemovePet;
            manager.PetUpdate += OnPetUpdate;
        }

        private void OnPetUpdate()
        {
            isNeedUpdate = true;
        }

        private void OnRemovePet(List<PetInfo> obj)
        {
            isNeedUpdate = true;
        }

        protected override void OnHide()
        {
            manager.OnAddPackageCapacity -= RefreshAddPackage;
            manager.OnPetFragmentUpdate -= OnPetFragmentUpdate;
            mapManager.UpdatePetCollectAction -= OnUpdatePetCollect;
            manager.RemovePetAction -= OnRemovePet;
            manager.PetUpdate -= OnPetUpdate;

            //防止背包ui打开时，两个子ui会调用onshow（onshow里面有逻辑运算）
            HidePetAdvance();
            HideLeaveCenter();
            HideMapCenter();
        }

        private void InitView()
        {
            isNeedUpdate = true;
            goldCurrencyBar.SetType(MoneyType.Gold);
            diamondCurrencyBar.SetType(MoneyType.Diamond);
            manager.InitPetSortList();
            sorts.SetSortType(SortType);
            AddPackagNumber = manager.PetAddPackageNumber;
            addPackageCapacity = manager.PetPackageCapacity;
            ChoesPetType(manager.currentSetting.filterType, manager.currentSetting.petBagPage);
        }
        private void Rest()
        {
            isNeedUpdate = true;
            SortType = SortPetEnum.Level;
            manager.currentSetting.filterType = PetType.All;
            manager.currentSetting.petBagPage = PetBagPage.PetBag;
            manager.currentSetting.RestPetRestore();
        }
        #region 宠物分页和宠物类型选择
        private void OnChoesPet(PetType obj)
        {
            currentFilterType = obj;
            RefreshItems();
        }

        public void ShowPage(PetBagPage petBagPage)
        {
            SetPage(petBagPage);
            RefreshItems();
        }
        public void ShowPetByType(PetType type, PetBagPage petBagPage)
        {
            ChoesPetType(type, petBagPage);
            RefreshItems();
        }
        private void SetPetType(PetType choesType)
        {
            currentFilterType = choesType;
            petType_PetTypeCurrecy.SetType(currentFilterType, false);
        }
        public int PetItemCount()
        {
            return petItems == null ? 0 : petItems.Count;
        }
        private void UpdatePetSort()
        {
            switch (SortType)
            {
                case SortPetEnum.Level:
                    LoadPetLvlDataSort(currentFilterType);
                    break;
                case SortPetEnum.Quality:
                    LoadPetQualityDataSort(currentFilterType);
                    break;
            }
            NoPanle_NoItemTip.gameObject.SetActive(PetItemCount() == 0);
            if (manager.PetDataInfoDic.Count > 0)
            {
                if (PetItemCount() == 0)
                    NoPanle_NoItemTip.SetTip(GameDocument.Instance.StrLib[2304]);
            }
            else
            {
                NoPanle_NoItemTip.SetTip(GameDocument.Instance.StrLib[2302]);
            }
            PackageCapacity.text = manager.PetDataInfoDic.Count + "/" + addPackageCapacity.ToString();
        }
        public void SetPage(PetBagPage petBagPage)
        {
            leave_CommToggle.SetEnable(() => !GameDocument.Instance.PlayerManager.FunctionLockStatus(EnumFunction.PetDischarge));
            relieve_CommToggle.SetEnable(() => !GameDocument.Instance.PlayerManager.FunctionLockStatus(EnumFunction.PetDischarge));
            if ((petBagPage == PetBagPage.Leave || petBagPage == PetBagPage.Relieve) && (GameDocument.Instance.PlayerManager.FunctionLockStatus(EnumFunction.PetDischarge)))
            {
                petBagPage = PetBagPage.PetBag;
            }
            switch (petBagPage)
            {
                case PetBagPage.PetBag:
                    all_CommToggle.ChoesIt();
                    break;
                case PetBagPage.Debris:
                    debris_CommToggle.ChoesIt();
                    break;
                case PetBagPage.Leave:
                    leave_CommToggle.ChoesIt();
                    break;
                case PetBagPage.Map:
                    map_CommToggle.ChoesIt();
                    break;
                case PetBagPage.PetAdvance:
                    advance_CommToggle.ChoesIt();
                    break;
                case PetBagPage.Relieve:
                    relieve_CommToggle.ChoesIt();
                    break;
                default:
                    all_CommToggle.ChoesIt();
                    break;
            }
        }

        private void UpdatePetbris()
        {
            bool canCombine = manager.PetDebrisInfoDic.Where((it) => it.Value.petDebrisProto.Number >= it.Value.petDebrisConfig.amount).Count() > 0;
            Btn_OneKeyUse_ButtonEx.gameObject.SetActive(canCombine);
        }

        private void SetPageTypeInfo(PetBagPage page)
        {
            bool currentNeedRefresh = isNeedRefresh;
            isNeedRefresh = false;
            currentPage = page;
            SetPetType(currentFilterType);
            if (page == PetBagPage.Leave || page == PetBagPage.Relieve)
            {
                goldCurrencyBar.Hide();
            }
            else
            {
                goldCurrencyBar.Show();
            }
            switch (currentPage)
            {
                case PetBagPage.PetBag:
                    sorts.Show();
                    petType_PetTypeCurrecy.Show();
                    allcenter.Show();
                    debrisCenter.SetActive(false);
                    mapCenter.Hide();
                    HideLeaveCenter();
                    HidePetAdvance();
                    isHide = true;
                    PetTypeButtonPitchOnTwo(null);
                    allIconScrollView_PitchOnItem.Show();
                    currentFilterType = PetType.All;
                    UpdatePetSort();

                    PackageCapacity.text = manager.PetDataInfoDic.Count + "/" + addPackageCapacity.ToString();
                    break;
                case PetBagPage.Debris:
                    //UI显示
                    petType_PetTypeCurrecy.Show();
                    sorts.Hide();
                    PetTypeButtonPitchOnTwo(null);
                    allIconScrollView_PitchOnItem.Show();
                    allcenter.Hide();
                    mapCenter.Hide();
                    HideLeaveCenter();
                    HidePetAdvance();
                    currentFilterType = PetType.All;
                    LoadPetDebrisDataSort(currentFilterType);
                    debrisCenter.SetActive(true);
                    UpdatePetbris();

                    break;
                case PetBagPage.Leave:
                    debrisCenter.SetActive(false);
                    petType_PetTypeCurrecy.Hide();
                    allcenter.Hide();
                    mapCenter.Hide();
                    ShowLeaveCenter();
                    HidePetAdvance();
                    sorts.Hide();
                    allIconScrollView_PitchOnItem.Hide();
                    currentFilterType = PetType.All;
                    LoadPetLeaveDataSort(PetBagPage.Leave);
                    var dischargeMode = GameDocument.Instance.PetViewManager.currentSetting.DischargeMode;
                    if (dischargeMode != DischargeMode.PetBack)
                        GameDocument.Instance.PetViewManager.currentSetting.DischargeMode = DischargeMode.PetBack;
                    leaveCenter.SetMode();
                    break;
                case PetBagPage.Relieve:
                    debrisCenter.SetActive(false);
                    petType_PetTypeCurrecy.Hide();
                    allcenter.Hide();
                    mapCenter.Hide();
                    ShowLeaveCenter();
                    HidePetAdvance();
                    sorts.Hide();
                    allIconScrollView_PitchOnItem.Hide();
                    currentFilterType = PetType.All;
                    LoadPetLeaveDataSort(PetBagPage.Relieve);
                    GameDocument.Instance.PetViewManager.currentSetting.DischargeMode = DischargeMode.Remove;
                    leaveCenter.SetMode();
                    break;
                case PetBagPage.Map:
                    //UI显示
                    petType_PetTypeCurrecy.Show();
                    allIconScrollView_PitchOnItem.Show();
                    PetTypeButtonPitchOnTwo(null);
                    debrisCenter.SetActive(false);
                    allcenter.Hide();
                    HideLeaveCenter();
                    HidePetAdvance();
                    mapCenter.Show();
                    sorts.Hide();
                    currentFilterType = PetType.All;
                    LoadMapData(currentFilterType);
                    break;
                case PetBagPage.PetAdvance:
                    debrisCenter.SetActive(false);
                    petType_PetTypeCurrecy.Hide();
                    allcenter.Hide();
                    mapCenter.Hide();
                    ShowPetAdvance();
                    HideLeaveCenter();
                    sorts.Hide();
                    allIconScrollView_PitchOnItem.Hide();
                    currentFilterType = PetType.All;
                    break;
            }
            if (currentNeedRefresh)
            {
                isNeedRefresh = true;
                RefreshItems();
            }
        }
        bool isNeedRefresh = true;
        private void ChoesPetType(PetType choesType, PetBagPage page)
        {
            isNeedRefresh = false;
            SetPage(page);
            SetPetType(choesType);
            isNeedRefresh = true;
            RefreshItems();
        }
        /// <summary>
        /// 刷新数据
        /// </summary>
        private void RefreshItems()
        {
            if (!isNeedRefresh)
                return;
            switch (currentPage)
            {
                case PetBagPage.PetBag:
                    UpdatePetSort();
                    break;
                case PetBagPage.Debris:
                    LoadPetDebrisDataSort(currentFilterType);
                    break;
                case PetBagPage.Leave:
                    LoadPetLeaveDataSort(PetBagPage.Leave);
                    break;
                case PetBagPage.Relieve:
                    LoadPetLeaveDataSort(PetBagPage.Relieve);
                    return;
                case PetBagPage.Map:
                    LoadMapData(currentFilterType);
                    break;
            }
        }
        #endregion

        ////点击排序按钮选中更换Ui颜色
        //private string UIPitchOn(string str, string color)
        //{
        //    str = string.Format("{0}{1}</color>", color, str);

        //    return str;
        //}
        SortPetEnum lastUpdateSortPet;
        PetType lastUpdatefilterType;
        PetBagPage lastUpdatepetBagPage;
        bool isNeedUpdate = true;
        private void UpdatePets()
        {
            if ((!isNeedUpdate) && ((lastUpdateSortPet == SortType) && (lastUpdatefilterType == manager.currentSetting.filterType) && (lastUpdatepetBagPage == manager.currentSetting.petBagPage)))
                return;
            if (petItems != null && petItems.Count > 0)
                isNeedUpdate = false;
            lastUpdateSortPet = SortType;
            lastUpdatefilterType = manager.currentSetting.filterType;
            lastUpdatepetBagPage = manager.currentSetting.petBagPage;
            allIconScrollView_LoopListView.UpdateList<PetCommonData, PetItem>(this, petItems);
        }

        /// <summary>
        /// 等级排序显示
        /// </summary>
        /// <param name="idx">下标</param>
        /// <param name="petSort">排序</param>
        private void LoadPetLvlDataSort(PetType type)
        {
            int keys = (int)type;

            List<PetCommonData> value;
            if (keys == 0)
            {
                value = manager.PetLvlSortList;
            }
            else
            {
                manager.PetLvlTypeDic.TryGetValue(keys, out value);
            }
            petItems = value;
            //if (petItems == null) {
            //    petItems = new List<PetCommonData>();
            //}
            UpdatePets();

        }
        /// <summary>
        /// 品质排序显示
        /// </summary>
        /// <param name="keys"></param>
        private void LoadPetQualityDataSort(PetType type)
        {
            int keys = (int)type;

            List<PetCommonData> value;
            if (keys == 0)
            {
                value = manager.PetQualitySortList;
            }
            else
            {
                manager.PetQualityTypeDic.TryGetValue(keys, out value);
            }
            if (value != null)
            {
                petItems = value;
            }
            UpdatePets();
        }

        /// <summary>
        /// 宠物放生
        /// </summary>
        /// <param name="idx"></param>
        private void LoadPetLeaveDataSort(PetBagPage page)
        {
            lastUpdatepetBagPage = page;
            if (leaveCenter != null)
                leaveCenter.LoadPetLeaveDataSort();
        }
        #region 碎片
        /// <summary>
        /// 更新宠物碎片
        /// </summary>
        /// <param name="petDebris"></param>
        private void OnPetFragmentUpdate(List<PetDebrisInfo> ids)
        {
            isNeedUpdate = true;
            LoadPetDebrisDataSort(currentFilterType);
        }
        List<PetCommonData> leavaDatas = new List<PetCommonData>();
        public void LoadPetDebrisDataSort(PetType type)
        {
            int keys = (int)type;
            leavaDatas.Clear();
            petItems = leavaDatas;
            foreach (var item in manager.DebrisCommonDataList)
            {
                PetDebrisInfo petDebrisInfo = GameDocument.Instance.PetViewManager.GetPetbrisInfo(item.insId);
                if (petDebrisInfo != null && ((keys == 0 || petDebrisInfo.petDebrisConfig.debristype == 0 || (petDebrisInfo.petDebrisConfig.debristype == keys)) && petDebrisInfo.petDebrisProto.Number > 0))
                {
                    petItems.Add(item);
                }
            }
            NoPanle_NoItemTip.gameObject.SetActive(PetItemCount() == 0);
            if (manager.PetDebrisInfoDic.Count > 0)
            {
                if (PetItemCount() == 0)
                    NoPanle_NoItemTip.SetTip(GameDocument.Instance.StrLib[2306]);
            }
            else
            {
                NoPanle_NoItemTip.SetTip(GameDocument.Instance.StrLib[2305]);
            }
            petItems = petItems.OrderByDescending((s) =>
              {
                  PetDebrisInfo it = GameDocument.Instance.PetViewManager.GetPetbrisInfo(s.insId);
                  long number = it == null ? 0 : ((it.petDebrisProto.Number >= it.petDebrisConfig.amount ? 1000000 : 0) + it.petDebrisConfig.debrisrarity * 100000 + it.petDebrisConfig.id);
                  return number;
              }).ToList();
            UpdatePets();
            UpdatePetbris();
        }
        #endregion
        private void LoadMapData(PetType type)
        {
            int idx = (int)type;
            petItems = mapManager.PetMaps[idx];
            UpdatePets();

            NoPanle_NoItemTip.gameObject.SetActive(false);
        }
        private void RefreshAddPackage()
        {
            addPackageCapacity = manager.PetPackageCapacity;
            AddPackagNumber = manager.PetAddPackageNumber;

            PackageCapacity.text = manager.PetDataInfoDic.Count + "/" + addPackageCapacity.ToString();
        }
        //宠物种类
        private UIControllerBase petTypePitchOn;
        /// <summary>
        /// 宠物类型选中
        /// </summary>
        private void PetTypeButtonPitchOn(UIControllerBase uiControllerBase)
        {
            if (uiControllerBase == null) { return; }
            if (petTypePitchOn != null)
            {
                petTypePitchOn.Hide();
            }
            petTypePitchOn = uiControllerBase;
            uiControllerBase.Show();
        }
        private void PetTypeButtonPitchOnTwo(UIControllerBase uiControllerBase)
        {
            if (uiControllerBase == null)
            {
                if (petTypePitchOn != null)
                {
                    petTypePitchOn.Hide();
                }
            }
        }

        private void OnUpdatePetCollect()
        {
            isNeedUpdate = true;
            if (currentPage == PetBagPage.Map)
                LoadMapData(currentFilterType);
        }
        public void ShowLeaveCenter()
        {
            if (leaveCenter == null)
            {
                leaveCenter = CreateChildController<PetLeaveCenterView>("petLeaveCenter", parent.transform);
            }
            shopBtn_ButtonEx.gameObject.SetActive(true);
            leaveCenter.Show();
        }
        public void HideLeaveCenter()
        {
            if (leaveCenter != null)
            {
                leaveCenter.Hide();
            }
            shopBtn_ButtonEx.gameObject.SetActive(false);
        }
        public void ShowPetAdvance()
        {
            if (advancedCenter == null)
            {
                advancedCenter = CreateChildController<PetAdvancedCenter>("PetAdvancedCenter", parent.transform);
            }
            advancedCenter.Show();
        }
        public void HidePetAdvance()
        {
            if (advancedCenter != null)
            {
                advancedCenter.Hide();
            }
        }
        public void HideMapCenter()
        {
            if (mapCenter != null)
            {
                mapCenter.Hide();
            }
        }

        public void RevertUI()
        {
            currentPage = currentPage;
            currentFilterType = currentFilterType;
            SortType = SortType;
            switch (currentPage)
            {
                case PetBagPage.PetBag:
                case PetBagPage.Debris:
                    InitView();
                    break;
                case PetBagPage.Leave:

                    if (leaveCenter != null && leaveCenter.UIState == EnumViewState.Shown)
                    {
                        leaveCenter.RevertUI();
                    }
                    break;
                case PetBagPage.Map:
                    InitView();
                    break;
                case PetBagPage.PetAdvance:
                    if (advancedCenter != null && advancedCenter.UIState == EnumViewState.Shown)
                    {
                        advancedCenter.RevertUI();
                    }
                    break;
                case PetBagPage.Relieve:

                    if (leaveCenter != null && leaveCenter.UIState == EnumViewState.Shown)
                    {
                        leaveCenter.RevertUI();
                    }
                    break;
                default:
                    break;
            }
        }
    }
}