using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using ETHotfix.GameManager;
using ETModel;
using System.Linq;
using GameClass;
using ETHotfix.Proto;
using Excel;
using UnityEngine.UI;
using System;
using FightLogic_Hotfix.Scripts.Skill;
using DG.Tweening;
using UnityEngine.EventSystems;
using FightLogic_Hotfix.Scripts.LogicObject;
using ETHotfix.PetUtils;
using Google.Protobuf.Collections;
using GameClass.UI;
using static ETHotfix.UIControllerBase;
using System.Diagnostics;
using HotfixExcel;

namespace ETHotfix
{
    /// <summary>
    /// 宠物属性组件
    /// </summary>
    public interface IPetCenterComp
    {
        void ShowAndSetData(PetCommonData petCommonData);
        void HideComp();
    }
    [UIViewModel("PetView", EnumUIType.Page)]
    public partial class PetView : UIViewModelBase, IRevertableUI, IUIUpdator
    {
        const string goldStr = "gold";

        private bool isLock = true;
        private int petInfoIdx;
        private static string petIdx;
        private PetViewManager manager;
        private PlayerManager playerMnager;
        private PetUpProperties petLvlUpProperties;
        private BagManager bagManager;
        private StrLib strLib;
        private List<string> petId;
        /// <summary>
        /// 分页类型
        /// </summary>
        private PetInfoPageType pageType;
        private PetBagPage loadCaller;
        private PetType petType;

        private string sendPetInfo;

        List<PetCommonData> petInfos;

        List<PetPropertyData> petMapDatas = new List<PetPropertyData>();
        private Transform lvlParent;
        Dictionary<string, string> sendPetInfoDic;
        public override CommonTools.BroadcastType broadcastType => base.broadcastType | CommonTools.BroadcastType.EMS_Pet;
        Dictionary<PetInfoPageType, IPetCenterComp> compDic = new Dictionary<PetInfoPageType, IPetCenterComp>();
        public PetInfo currentPetInfo { get => petInfos[petInfoIdx].GetPetInfo(); }
        IPetCenterComp currentComp;
        private void OnLeft()
        {
            if (petInfoIdx > 0)
            {
                petInfoIdx -= 1;
            }
            else
            {
                petInfoIdx = petInfos.Count - 1;
            }
            switch (loadCaller)
            {
                case PetBagPage.PetBag:
                    //var petdata = petInfos[petInfoIdx];
                    //var petinfo = petdata.GetPetInfo();
                    //var petProto = petinfo.petProto;
                    //var id = petProto.Id;
                    //manager.PetRuneInit(id);
                    break;
            }
            UpdateSetting();
            InitPetInfoView();
        }

        private void OnRight()
        {
            if (petInfoIdx < petInfos.Count - 1)
            {
                petInfoIdx += 1;
            }
            else
            {
                petInfoIdx = 0;
            }
            switch (loadCaller)
            {
                case PetBagPage.PetBag:
                    //var petdata = petInfos[petInfoIdx];
                    //var petinfo = petdata.GetPetInfo();
                    //var petProto = petinfo.petProto;
                    //var id = petProto.Id;
                    //manager.PetRuneInit(id);
                    //manager.PetRuneInit(petInfos[petInfoIdx].GetPetInfo().petProto.Id);
                    break;
            }
            UpdateSetting();
            InitPetInfoView();
        }

        protected override void OnAwake()
        {
            manager = GameDocument.Instance.PetViewManager;
            playerMnager = GameDocument.Instance.PlayerManager;
            bagManager = GameDocument.Instance.BagManager;

            petInfos = new List<PetCommonData>();
            petId = new List<string>();

            sendPetInfoDic = new Dictionary<string, string>() { { "pet", "" }, { "rune", "" }, { "gem", "" } };

            pageType = PetInfoPageType.Property;

            strLib = GameDocument.Instance.StrLib;
            petIcon_Button.onClick.Add(OnClickPetIcon);
            leftBtn_ButtonEx.onClick.Add(OnLeft);
            rightBtn_ButtonEx.onClick.Add(OnRight);
            back_ButtonEx.onClick.Add(() =>
            {
                pageType = PetInfoPageType.Property;
                Hide();
            });
            foreach (var it in toggles_CommToggle)
            {
                it.ChoesAction += OnChoesPage;
            }
            copyBtn_ButtonEx.onClick.Add((Action)(() =>
            {
                TipsView.ShowTipsView(strLib[921]);
                GeneratePetInfoStr();
                GameDocument.Instance.ChatManager.SetCopy(0, currentPetInfo.NameWithUpLvlWithOutColor,
                   CommonTools.GetQualityColorStr(currentPetInfo.Rarity), sendPetInfo);
            }));
            lockOpen_ButtonEx.onClick.Add((Action)(() =>
            {
                if (isLock)
                {
                    manager.PetLock(currentPetInfo.petProto.Id, (isSucess) =>
                    {
                        if (isSucess)
                        {
                            ShowLockTip();
                            lockOpen_ButtonEx.transform.GetChild(0).gameObject.SetActive(true);
                            isLock = false;
                        }
                    });
                }
                else
                {
                    manager.PetUnLock(currentPetInfo.petProto.Id, (isSucess) =>
                    {
                        if (isSucess)
                        {
                            lockOpen_ButtonEx.transform.GetChild(0).gameObject.SetActive(false);
                            isLock = true;
                        }
                    });
                }
            }));
            petDesc_ButtonEx.onClick.Add((Action)(() =>
            {
                PetDescView view = GameDocument.Instance.UIManager.ShowUI<PetDescView>();
                view.PetDesc((int)currentPetInfo.PetConfig.petid);
            }));
            GetCommToggle(PetInfoPageType.Resonance).clickDisable = ((s) =>
              {
                  TipsView.ShowTipsView(string.Format(GameDocument.Instance.StrLib[127], CommonTools.GetUnlockTip(EnumFunction.PetResonance)));
              });

            GetCommToggle(PetInfoPageType.Rune).clickDisable = ((s) =>
            {
                TipsView.ShowTipsView(string.Format(GameDocument.Instance.StrLib[127], CommonTools.GetUnlockTip(EnumFunction.MainEquipment)));
            });
            for (int i = 0; i < 1000; i++)
            {
                TestOrderList.Add(new TestOrder());
            }
        }

        private void OnChoesPage(object arg1, bool arg2)
        {
            if (arg2)
            {
                currentComp?.HideComp();
                goldCurrencyBar.RecoveryAutoNumber();
                diamondCurrencyBar.Show();
                int index = (int)arg1;
                pageType = (PetInfoPageType)index;
                ShowCompByType(pageType);
                switch (pageType)
                {
                    case PetInfoPageType.Property:
                        goldCurrencyBar.OverrideSetNumber(GameDocument.Instance.PlayerManager.Gold);
                        break;
                    case PetInfoPageType.Rune:
                        //manager.PetRuneInit(currentPetInfo.petProto.Id);
                        break;
                    case PetInfoPageType.Awaken:
                        break;
                    case PetInfoPageType.Gem:
                        break;
                }
            }
        }
        private void GeneratePetInfoStr()
        {
            sendPetInfoDic[ObjectToStringUtil.Pet] = currentPetInfo.ToPetString();

            var runes = GameDocument.Instance.RuneManager.GetPetRunes(currentPetInfo.petProto.Id);
            sendPetInfoDic[ObjectToStringUtil.Rune] = runes.ToRunesString();

            sendPetInfoDic[ObjectToStringUtil.Gem] = currentPetInfo.GemCfgId.ToString();

            sendPetInfoDic[ObjectToStringUtil.Artifact] = GameDocument.Instance.ArtifactManager.GetUnlockArtifacts().ToSimpleArtifactListString();

            sendPetInfoDic[ObjectToStringUtil.ArtifactAddition] = GameDocument.Instance.ArtifactManager.AllArtifactPropertiesCache.ToArtifactAdditionListString();

            sendPetInfoDic[ObjectToStringUtil.AvatarId] = GameDocument.Instance.PlayerManager.AvatarId.ToString();

            sendPetInfoDic[ObjectToStringUtil.AvatarBorderId] = GameDocument.Instance.PlayerManager.AvatarBorderId.ToString();

            sendPetInfoDic[ObjectToStringUtil.PlayerName] = GameDocument.Instance.PlayerManager.PlayerName;

            sendPetInfoDic[ObjectToStringUtil.Rank] = GameDocument.Instance.ArenaManager.PlayerRanking.ToString();

            sendPetInfoDic[ObjectToStringUtil.PlayerId] = GameDocument.Instance.PlayerManager.PlayerId;

            sendPetInfoDic[ObjectToStringUtil.TitleId] = GameDocument.Instance.TitleManager.UnLockTiles.Keys.ToList().ToTitleListString();

            sendPetInfo = ObjectToStringUtil.ConnectionStr(sendPetInfoDic);

        }

        public void ShowViewBySetting()
        {
            PetDataInfo(manager.currentSetting.choesIdx, manager.currentSetting.petBagPage, manager.currentSetting.filterType, manager.currentSetting.petInfoPageType);
        }

        protected override void OnShow()
        {
            manager.RemovePetAction += OnRemovePet;
            manager.PetAwakenLogic.OnPetAwakenUpdate += Manager_OnPetAwakenUpdate;
            manager.EvolveAgent.PetUpdate += EvolveAgent_PetUpdate;
            manager.PetUpdateAction += Manager_PetUpdateAction;
            ShowViewBySetting();
        }

        protected override void OnHide()
        {
            manager.RemovePetAction -= OnRemovePet;
            manager.PetAwakenLogic.OnPetAwakenUpdate -= Manager_OnPetAwakenUpdate;
            manager.EvolveAgent.PetUpdate -= EvolveAgent_PetUpdate;
            manager.PetUpdateAction -= Manager_PetUpdateAction;
            manager.currentSetting.SetPetInfoPageType(pageType);
            TipsViewItem_DOTweenAnimation.gameObject.SetActive(false);
            StopPetVoice();
            HideEffects();
        }

        private void Manager_PetUpdateAction(List<string> obj)
        {
            if (obj.Contains(currentPetInfo.InsId))
            {
                UpdatePower();
            }
        }

        private void EvolveAgent_PetUpdate(PetInfo obj)
        {
            name.text = currentPetInfo.NameWithEvolveLvl;
            PetEvolutionBtnComp.SetInfo(currentPetInfo);
            InitPetInfoView();
        }

        private void Manager_OnPetAwakenUpdate(int petUpLvl, string id)
        {
            if (currentPetInfo != null && currentPetInfo.InsId == id)
                name.text = currentPetInfo.NameWithEvolveLvl;
        }
        private void OnRemovePet(List<PetInfo> objs)
        {
            foreach (var obj in objs)
            {
                var currentPet = petInfos[petInfoIdx];
                var pet = petInfos.FirstOrDefault((it) => it.insId == obj.InsId);
                if (petInfos.Contains(pet))
                {
                    petInfos.Remove(pet);
                }
                petInfoIdx = petInfos.IndexOf(currentPet);
            }
        }

        public void RevertUI()
        {
            if (UIState == EnumViewState.Shown)
                PetDataInfo(petIdx, loadCaller, petType, pageType);
        }


        private void UpdatePower()
        {
            long atkIntNumber = (long)(currentPetInfo.Ability.ToRealAbilityNumber());
            RollingAdnShinyNumber_RollingAdnShinyNumber.SetNumber(atkIntNumber, currentPetInfo.petProto.Id);
        }

        /// <summary>
        /// 初始化宠物信息
        /// </summary>
        public void InitPetInfoView()
        {
            copyBtn_ButtonEx.gameObject.SetActive(loadCaller != PetBagPage.Map);
            GetCommToggle(PetInfoPageType.Resonance).SetEnable(() => loadCaller == PetBagPage.Map || !GameDocument.Instance.PlayerManager.FunctionLockStatus(EnumFunction.PetResonance));
            GetCommToggle(PetInfoPageType.Rune).SetEnable(() => !GameDocument.Instance.PlayerManager.FunctionLockStatus(EnumFunction.MainEquipment));
            TryGetPetInfoComp(pageType).ShowAndSetData(petInfos[petInfoIdx]);
            runeRedPoint.SetPoint(RedTreeNodeName.RUNE_LEAF, currentPetInfo.InsId);
            LookruneRedPoint.SetPoint(RedTreeNodeName.LOOKRUNE_LEAF, RedNoticeManager.LookRunePetStr + currentPetInfo.InsId);
            propertyRedPoint.SetPoint(RedTreeNodeName.PETLVLUP_LEAF, currentPetInfo.InsId);
            petviewpetgemRedPoint.SetPoint(RedTreeNodeName.PETVIEWPETGEM_LEAF, currentPetInfo.InsId);
            awakeRedPoint.SetPoint(RedTreeNodeName.PETAWAKEUP, currentPetInfo.InsId);           

            UpdatePower();


            name.text = currentPetInfo.NameWithEvolveLvl;
            typeIcon_Image.SetNotCornerPetType(currentPetInfo.PetConfig.pettype);
            typeIcon_FloatTipInvoker.InovkePetTypeTipCfg(currentPetInfo.PetConfig.pettype);

            petIcon_RawImage.ShowUIModel(currentPetInfo.PetConfig.petid, currentPetInfo.EvolveLv);
            PetTypeBgLoder.SetPetType(currentPetInfo.PetType);

            CommentController.SetData(CommentTypeEnum.CtePet, currentPetInfo.PetConfig.petid, loadCaller == PetBagPage.Map);
            SetPetToggleActive(PetInfoPageType.Gem, loadCaller != PetBagPage.Map);
            SetPetToggleActive(PetInfoPageType.Rune, loadCaller != PetBagPage.Map);
            switch (loadCaller)
            {
                case PetBagPage.PetBag:
                    if (currentPetInfo.petProto.PetLockStatus == 1)
                    {
                        lockOpen_ButtonEx.transform.GetChild(0).gameObject.SetActive(true);
                        isLock = false;
                    }
                    else
                    {
                        lockOpen_ButtonEx.transform.GetChild(0).gameObject.SetActive(false);
                        isLock = true;
                    }
                    lockOpen_ButtonEx.transform.gameObject.SetActive(true);
                    break;
                case PetBagPage.Debris:
                    break;
                case PetBagPage.Leave:
                    break;
                case PetBagPage.Map:
                    lockOpen_ButtonEx.transform.gameObject.SetActive(false);
                    break;
                case PetBagPage.PetAdvance:
                    break;
            }
            PlayPetAimation();
            if (loadCaller != PetBagPage.Map)
            {
                BestFightPetComp_BestFightPetComp.SetInfo(currentPetInfo.PetConfig.petid);//设置最强宠物
            }
            else
            {//图鉴不显示最强宠物
                BestFightPetComp_BestFightPetComp.Hide();
            }

            PetEvolutionBtnComp.SetInfo(currentPetInfo);
        }
        private void PlayPetAimation()
        {
            petIcon_RawImage.SetUIModelAnimation(AnimationName.Action);
            PlayPetVoice();
        }
        private void OnPlayLvlUpAimation()
        {
            petIcon_RawImage.SetUIModelAnimation(AnimationName.Action);
            PlayPetVoice();
            if (lvlUpCor != null)
            {
                StopCoroutine(lvlUpCor);
                foreach (GameObject it in lvlUpEffect)
                    it.SetActive(false);
                lvlUpCor = StartCoroutine(PlayLvlEffect());
            }
            else
            {
                lvlUpCor = StartCoroutine(PlayLvlEffect());
            }
            AudioManager.PlaySound(36);
        }
        void UpdateSetting()
        {
            manager.currentSetting.choesIdx = petInfos[petInfoIdx].GetPetInfo().petProto.Id;
        }
        public void PetDataInfo(string idx, PetBagPage loadCaller, PetType petType, PetInfoPageType petInfoPageType)
        {
            //Debug.Log($"{idx}  {loadCaller}   {petType}");

            petIdx = idx;
            this.loadCaller = loadCaller;
            if (pageType != petInfoPageType)
                TryGetPetInfoComp(pageType).HideComp();
            this.petType = petType;
            pageType = petInfoPageType;
            switch (petType)
            {
                case PetType.All:
                    LoadPetDainfoData(0, idx, loadCaller);
                    break;
                case PetType.Abyss:
                    LoadPetDainfoData(3, idx, loadCaller);
                    break;
                case PetType.Nature:
                    LoadPetDainfoData(1, idx, loadCaller);
                    break;
                case PetType.Wild:
                    LoadPetDainfoData(2, idx, loadCaller);
                    break;
                case PetType.Hell:
                    LoadPetDainfoData(4, idx, loadCaller);
                    break;
            }

            InitPetInfoView();
            SetPetToggleActive(PetInfoPageType.Gem, loadCaller != PetBagPage.Map);
            SetPetToggleActive(PetInfoPageType.Rune, loadCaller != PetBagPage.Map);
            if (loadCaller == PetBagPage.Map && (pageType == PetInfoPageType.Gem || pageType == PetInfoPageType.Rune))
            {
                pageType = PetInfoPageType.Property;
            }
            ChoesToggle(pageType, true);

        }
        public void PetyInfosCopyList(List<PetCommonData> target)
        {
            petInfos.Clear();
            foreach (var it in target)
            {
                petInfos.Add(it);
            }
            leftBtn_ButtonEx.gameObject.SetActive(petInfos.Count > 1);
            rightBtn_ButtonEx.gameObject.SetActive(petInfos.Count > 1);
        }
        private void OnClickPetIcon()
        {
            petIcon_RawImage.UIModelUseSkill();
            PlayPetVoice();
        }
        #region  特效

        Coroutine lvlUpCor;
        float lvlUpEffectTime = 1.2f;
        public IEnumerator PlayLvlEffect()
        {
            foreach (GameObject it in lvlUpEffect)
                it.SetActive(true);
            yield return new WaitForSeconds(lvlUpEffectTime);
            foreach (GameObject it in lvlUpEffect)
                it.SetActive(false);
        }
        public void HideEffects()
        {
            foreach (GameObject it in lvlUpEffect)
                it.SetActive(false);
        }
        #endregion
        private AudioSource _audioSource;
        private void PlayPetVoice()
        {
            if (currentPetInfo == null)
            {
                return;
            }
            manager.PlayPetUIAudio(currentPetInfo.Id);
        }
        private void StopPetVoice()
        {
            manager.StopPetUIAudio();
        }
        /// <summary>
        /// 加锁提示
        /// </summary>
        public async void ShowLockTip()
        {
            if (TipsViewItem_DOTweenAnimation.gameObject.activeInHierarchy)
            {
                return;
            }
            TipsViewItem_DOTweenAnimation.gameObject.SetActive(false);
            await 0.01f;
            TipsViewItem_DOTweenAnimation.gameObject.SetActive(true);
            await TipsViewItem_DOTweenAnimation.duration;
            TipsViewItem_DOTweenAnimation.gameObject.SetActive(false);
        }
        float moveNumber = 0.1f;
        public void OnUpdate()
        {
            if (Input.GetMouseButtonUp(0))
            {
                float moveChange = ScrollRectPet.horizontalNormalizedPosition - 0.5f;
                if (moveChange > moveNumber)
                {
                    //--
                    OnRight();
                }
                else if (moveChange < -moveNumber)
                {
                    //++
                    OnLeft();
                }
                ScrollRectPet.horizontalNormalizedPosition = 0.5f;
            }
            if (Input.GetKeyDown(KeyCode.B))
            {
                Stopwatch stopwatch = new Stopwatch();
                stopwatch.Start();
                var list = TestOrderList.OrderByDescending((s) =>
                 {
                     long sum = s.PetRarity * 1000000000L + s.PetType * 10000000L + s.PetLvl * 10000L + s.PetId;
                     return sum;
                 }).ToList();
                stopwatch.Stop();
                UnityEngine.Debug.Log("Linq OrderByDescending毫秒：" + stopwatch.ElapsedMilliseconds);
            }
            if (Input.GetKeyDown(KeyCode.C))
            {
                Stopwatch stopwatch = new Stopwatch();
                stopwatch.Start();
                //TestOrderList.OrderByDescendingList((s) =>
                //{
                //    long sum = s.PetRarity * 1000000000L + s.PetType * 10000000L + s.PetLvl * 10000L + s.PetId;
                //    return sum;
                //});
                //TestOrderList.QuickSortRelaxImproved((s) =>
                //{
                //    long sum = s.PetRarity * 1000000000L + s.PetType * 10000000L + s.PetLvl * 10000L + s.PetId;
                //    return sum;
                //});
                //stopwatch.Stop();
                //UnityEngine.Debug.Log("自定义的OrderByDescendingList毫秒：" + stopwatch.ElapsedMilliseconds);
            }
        }
        List<TestOrder> TestOrderList = new List<TestOrder>();
        public class TestOrder
        {
            public int PetId;
            public int PetRarity;
            public int PetType;
            public int PetLvl;

            public TestOrder()
            {
                PetId = UnityEngine.Random.Range(1000, 9000);
                PetRarity = UnityEngine.Random.Range(1, 10);
                PetType = UnityEngine.Random.Range(1, 8);
                PetLvl = UnityEngine.Random.Range(1, 99);
            }
        }
        private void LoadPetDainfoData(int keys, string idx, PetBagPage centerValue)
        {
            loadCaller = centerValue;

            switch (centerValue)
            {
                case PetBagPage.PetBag:
                    switch (manager.currentSetting.sortType)
                    {
                        case SortPetEnum.Level:
                            PetyInfosCopyList(manager.PetLvlTypeDic[keys]);
                            break;
                        case SortPetEnum.Quality:
                            PetyInfosCopyList(manager.PetQualityTypeDic[keys]);
                            break;
                    }
                    break;
                case PetBagPage.Map:
                    PetyInfosCopyList(GameDocument.Instance.PetMapManager.PetMaps[keys]);
                    break;
            }

            for (int i = 0; i < petInfos.Count; i++)
            {
                switch (centerValue)
                {
                    case PetBagPage.PetBag:
                        if (petInfos[i].GetPetInfo().petProto.Id == idx)
                        {
                            petInfoIdx = i;
                            return;
                        }
                        break;

                    case PetBagPage.Map:
                        if (petInfos[i].GetPetInfo().PetConfig.petid.ToString() == idx)
                        {
                            petInfoIdx = i;
                            return;
                        }
                        break;
                }
            }
        }
        public IPetCenterComp TryGetPetInfoComp(PetInfoPageType type)
        {
            if (compDic.ContainsKey(type))
            {
                return compDic[type];
            }
            IPetCenterComp icomp = null;
            switch (type)
            {
                case PetInfoPageType.Property:
                    icomp = CreateChildController<PetPropertyCenter>(AssetList.PetPropertyCenter, node.transform);
                    if (icomp is PetPropertyCenter propertyCenter)
                    {
                        propertyCenter.PlayLvlUpAnimationAction += OnPlayLvlUpAimation;
                        propertyCenter.GoldSetting += OnGoldSetting;
                    }
                    break;
                case PetInfoPageType.Rune:
                    icomp = CreateChildController<RuneCenterItem>(AssetList.RuneCenterItem, node.transform);
                    break;
                case PetInfoPageType.Awaken:
                    icomp = CreateChildController<PetAwakeCenterNew>(AssetList.PetAwakeCenter, node.transform);
                    break;
                case PetInfoPageType.Gem:
                    icomp = CreateChildController<GemCenter>(AssetList.GemCenter, node.transform);
                    break;
                case PetInfoPageType.Resonance:
                    icomp = CreateChildController<PetVibrationCenter>(AssetList.PetVibrationCenter, node.transform);
                    break;
            }
            compDic.Add(type, icomp);
            return compDic[type];
        }
        public void ShowCompByType(PetInfoPageType type)
        {
            currentComp = TryGetPetInfoComp(type);
            currentComp.ShowAndSetData(petInfos[petInfoIdx]);
        }
        public void SetPetToggleActive(PetInfoPageType type, bool isActive)
        {
            GetCommToggle(type).gameObject.SetActive(isActive);
        }
        public void ChoesToggle(PetInfoPageType type, bool isChoes)
        {
            if (isChoes)
            {
                GetCommToggle(type).ChoesIt();
            }
            else
            {
                GetCommToggle(type).NotChoesIt();
            }
        }
        public CommToggle GetCommToggle(PetInfoPageType type)
        {
            return toggles_CommToggle[(int)type];
        }


        public void OnGoldSetting(long gold)
        {
            goldCurrencyBar.OverrideSetNumber(gold);
        }
    }
}