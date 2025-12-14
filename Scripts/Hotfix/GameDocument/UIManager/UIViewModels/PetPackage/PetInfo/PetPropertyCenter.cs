using ETHotfix.PetUtils;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using ETHotfix.GameManager;
using ETModel;
using System.Linq;
using ETHotfix.Proto;
using Excel;
using ETHotfix.UI;
using UnityEngine.EventSystems;


namespace ETHotfix
{
    public partial class PetPropertyCenter : UIControllerBase, IUIUpdator, IPetCenterComp, IHeedCallUI
    {
        #region ui 字段        
        [UIFieldInit("upgradeBtn")]
        public CImage upgradeBtn_Image;
        [UIFieldInit("upgradeBtn")]
        public RepeatedButton upgradeBtn_RepeatedButton;
        [UIFieldInit("upgradeBtn")]
        public ETHotfix.ResCondtionBtn upgradeBtn_ResCondtionBtn;
        [UIFieldInit("lvl")]
        public GameClass.UI.LocalizationText lvl;
        [UIFieldInit("skills")]
        public List<CImage> skills_Image;
        [UIFieldInit("skills")]
        public List<ETHotfix.PetSkillIconItem> skills_PetSkillIconItem;
        [UIFieldInit("skills")]
        public List<UnityEngine.UI.LayoutElement> skills_LayoutElement;
        [UIFieldInit("upLvlItem")]
        public UnityEngine.GameObject upLvlItem;
        [UIFieldInit("level")]
        public GameClass.UI.LocalizationText level;
        [UIFieldInit("PetPropertiesView")]
        public CImage PetPropertiesView_Image;
        [UIFieldInit("PetPropertiesView")]
        public UnityEngine.UI.GridLayoutGroup PetPropertiesView_GridLayoutGroup;
        [UIFieldInit("PetPropertiesView")]
        public ETHotfix.PetPropertiesView PetPropertiesView_PetPropertiesView;
        [UIFieldInit("maxLvlItem")]
        public UnityEngine.GameObject maxLvlItem;
        [UIFieldInit("maxCurrentLvlItem")]
        public UnityEngine.GameObject maxCurrentLvlItem;
        [UIFieldInit("Btn_Advanced")]
        public CImage Btn_Advanced_Image;
        [UIFieldInit("Btn_Advanced")]
        public ButtonEx Btn_Advanced_ButtonEx;
        [UIFieldInit("ConsumeBars")]
        public List<ETHotfix.ConsumeBar> ConsumeBars_ConsumeBar;
        [UIFieldInit("ConsumeBars")]
        public List<UnityEngine.UI.HorizontalLayoutGroup> ConsumeBars_HorizontalLayoutGroup;
        [UIFieldInit("ConsumeBars")]
        public List<UnityEngine.UI.ContentSizeFitter> ConsumeBars_ContentSizeFitter;
        [UIFieldInit("ConsumeBars")]
        public List<SimpleRaycast> ConsumeBars_SimpleRaycast;
        [UIFieldInit("lvlUpText")]
        public GameClass.UI.LocalizationText lvlUpText;
        [UIFieldInit("lvlUpRedPoint")]
        public RedPoint lvlUpRedPoint;
        [UIFieldInit("oneKeyLvlUpBtn")]
        public CImage oneKeyLvlUpBtn_Image;
        [UIFieldInit("oneKeyLvlUpBtn")]
        public ButtonEx oneKeyLvlUpBtn_ButtonEx;
        [UIFieldInit("oneKeyLvlUpBtn")]
        public ETHotfix.DelayHideComp oneKeyLvlUpBtn_DelayHideComp;
        [UIFieldInit("petTypeName")]
        public CImage petTypeName;
        [UIFieldInit("tags")]
        public UnityEngine.UI.HorizontalLayoutGroup tags_HorizontalLayoutGroup;
        [UIFieldInit("tags")]
        public ETHotfix.UIControlPool tags_UIControlPool;
        [UIFieldInit("petClassIcon")]
        public CImage petClassIcon;
        [UIFieldInit("petClassText")]
        public GameClass.UI.LocalizationText petClassText;
        [UIFieldInit("petPropertiesInfoBtn")]
        public CImage petPropertiesInfoBtn_Image;
        [UIFieldInit("petPropertiesInfoBtn")]
        public ButtonEx petPropertiesInfoBtn_ButtonEx;
        [UIFieldInit("name")]
        public GameClass.UI.LocalizationText name;
        [UIFieldInit("petrarityIcon")]
        public CImage petrarityIcon;
        [UIFieldInit("typeIcon")]
        public CImage typeIcon_Image;
        [UIFieldInit("typeIcon")]
        public FloatTipInvoker typeIcon_FloatTipInvoker;
        [UIFieldInit("petrarityText")]
        public GameClass.UI.LocalizationText petrarityText_LocalizationText;
        [UIFieldInit("petrarityText")]
        public UnityEngine.UI.Outline petrarityText_Outline;


        #endregion
        private bool isLock = true;
        private PetViewManager manager;
        private PlayerManager playerMnager;
        private PetUpProperties petLvlUpProperties;
        private BagManager bagManager;
        private StrLib strLib;

        private PetBagPage loadCaller;
        private PetType petType;


        List<PetPropertyData> petMapDatas = new List<PetPropertyData>();



        /// <summary>
        /// 连续升级的步长
        /// </summary>
        private int lvlContinuStep = 1;
        /// <summary>
        /// 通常情况下的步长，不长按
        /// </summary>
        const int normalStep = 1;
        /// <summary>
        /// 长按后的步长
        /// </summary>
        const int longPressStep = 5;
        private bool isLongPress = false;
        bool IsLongPress
        {
            set
            {
                //isLongPress = value;
                //if (isLongPress)
                //{
                //    lvlContinuStep = longPressStep;
                //}
                //else
                //{
                //    lvlContinuStep = normalStep;
                //}
            }
            //get => isLongPress;
            get => false;//屏蔽连升5级功能
        }

        protected override void OnAwake()
        {
            manager = GameDocument.Instance.PetViewManager;
            playerMnager = GameDocument.Instance.PlayerManager;
            bagManager = GameDocument.Instance.BagManager;

            strLib = GameDocument.Instance.StrLib;

            GoldSetting?.Invoke(CurrentGold);
            //升级
            upgradeBtn_RepeatedButton.OnEventPointerDown += StartSimulationLvlUp;
            upgradeBtn_RepeatedButton.OnEventPointerUpOrExit += StopSimulationLvlUp;
            upgradeBtn_RepeatedButton.onClick.Add(SimulationPetLvlUp);

            Btn_Advanced_ButtonEx.onClick.Add(() =>
            {
                manager.currentSetting.petBagPage = PetBagPage.PetAdvance;
                manager.currentSetting.PetAdvance.Init(currentPetInfo.InsId);
                GameDocument.Instance.UIManager.ShowUI<PetPackageMainUI>();
            });
            oneKeyLvlUpBtn_ButtonEx.onClick.Add(() =>
            {
                oneKeyLvlUpBtn_DelayHideComp.Hide();
                GameDocument.Instance.UIManager.ShowUI<PetOneKeyLvlUpView>().SetPet(currentPetInfo, simulationLvlUpConsume);
            });
            petPropertiesInfoBtn_ButtonEx.onClick.Add(() =>
            {
                GameDocument.Instance.UIManager.ShowUI<PetPropertyListInfoView>().SetInfo(currentPetInfo);
            });
            PreHot();
            sortProperties = GameDocument.Instance.GameConfig.showbriefpropertys;
            foreach (var it in sortProperties)
            {
                showProperties.Add((PetProperty)it);
            }
            PetPropertiesView_PetPropertiesView.SetShow(showProperties);
        }

        /// <summary>
        /// 预热
        /// </summary>
        void PreHot()
        {
            if (manager.PetDataInfoDic.Count > 0)
            {
                PetTools.GetLvlUpPetMaxLvl(manager.PetDataInfoDic.First().Value, null, sumTempConsume, 20);
            }
        }

        private void ShowLog(PetInfo petInfo)
        {
            //TODO;属性查看以及战力查看比较
            var pet = GameDocument.Instance.PetViewManager.FindPetInfoByIdx(petInfo.InsId);
            if (pet == null)
                return;
            var runes = GameDocument.Instance.RuneManager.GetPetRunes(pet.petProto.Id);
            Dictionary<int, double> currentDic = PropertyTool.GetSumPropety(runes, pet.petProto, pet.GemCfgId, true, false);
            string str = "客户端算的基础属性：";
            foreach (var it in currentDic)
            {
                str += ((PetProperty)it.Key) + ":" + it.Value + ",";
            }
            Debug.Log(str);
            currentDic = PropertyTool.GetSumPropety(runes, pet.petProto, pet.GemCfgId, true, true);
            str = "客户端算的总属性：";
            foreach (var it in currentDic)
            {
                str += ((PetProperty)it.Key) + ":" + (long)it.Value + ",";
            }
            Debug.Log(str);

            str = "服务器算的总属性：";
            foreach (var it in currentDic)
            {
                str += ((PetProperty)it.Key) + ":" + (pet.SumProperty.ContainsKey(it.Key) ? pet.SumProperty[it.Key] : 0) + ",";
            }
            Debug.Log(str);
            //错误检查
            foreach (var it in currentDic)
            {
                if (pet.SumProperty[it.Key] != (long)it.Value)
                {
                    Debug.LogError($"find {(PetProperty)it.Key} isnot equal:{pet.SumProperty[it.Key]}!={(long)it.Value}");
                }
            }

            str = "服务器的除神器属性：";
            foreach (var it in pet.petProto.PetProperty.Property)
            {
                str += ((PetProperty)it.PropertyType) + ":" + it.PropertyValue + ",";
            }
            Debug.Log(str);


            var addFightNumber = pet.GetAddFihtNumber();
            long fight = FightPowerUtils.GetFightingValue(pet.Id, pet.Level, pet.Rarity, pet.EvolveLv, pet.UpPropertys, runes, pet.GemCfgId, false, false, addFightNumber.x, addFightNumber.y);
            long fight1 = FightPowerUtils.GetFightingValue(pet.Id, pet.Level, pet.Rarity, pet.EvolveLv, pet.UpPropertys, runes, pet.GemCfgId, true, false, addFightNumber.x, addFightNumber.y);
            str = $"战力查看： 服务器总战力({pet.Ability})=  服务器战力({ pet.petProto.Ability}) + 神器增加的战力({GameDocument.Instance.PlayerManager.ExtraBonusFight}) 客户端没有神器的战力：{fight}" +
                $"  客户端有神器的战力：{fight1} 附加固定战力： {addFightNumber.x}  附加等级固定战力系数：{addFightNumber.y}";
            Debug.Log(str);
            if (fight1 != pet.Ability)
            {
                Debug.LogError($"战力不对：{pet.Ability} isnot equil {fight1}");
            }
        }

        /// <summary>
        /// 外部接口
        /// </summary>
        /// <param name="petInfo"></param>
        public void SetInfo(PetCommonData petInfo)
        {
            oneKeyLvlUpBtn_DelayHideComp.Hide();//初始化，关闭一键升级按钮
            if (petInfo == null)
                return;
            switch (petInfo.BagPageType)
            {
                case PetBagPage.PetBag:
                    petInfo.GetPetInfo().CopyTo(currentPetInfo);
                    break;
                case PetBagPage.Debris:
                    break;
                case PetBagPage.Map:
                    petInfo.GetPetInfo().CopyTo(currentPetInfo);
                    break;
                case PetBagPage.Leave:
                    break;
            }
            loadCaller = petInfo.BagPageType;
            PetPropertiesView_PetPropertiesView.InitInfo(currentPetInfo);
            SetSimpleInfo(currentPetInfo);
            UpdateView();

        }

        #region 宠物信息 等级 ，星级， 属性设置
        private void PetPropertiesModifyView(PetInfo petInfo)
        {
            PetPropertiesView_PetPropertiesView.ModifyView(petInfo);
            SetSimpleInfo(petInfo);
        }
        private void SetSimpleInfo(PetInfo petInfo)
        {
            int upLvl = petInfo.PetConfig.maxuplvl;
            int petLvlUp = petInfo.petProto.PetUpLvl;
            int maxLvl = petInfo.Rarity.GetPetMaxLvlByRarity();

            if (petInfo.petProto.PetLvl < maxLvl)
            {
                level.text = petInfo.petProto.PetLvl + "/" + maxLvl;
            }
            else
            {
                level.text = maxLvl + "/" + maxLvl;
            }

            PetClassConfig petClassConfig = manager.GetPetClassConfig(petInfo.Class);
            petClassIcon.SetSprite(petClassConfig.icon);

            petClassText.text = GameDocument.Instance.StrLib[petClassConfig.name];
            tags_UIControlPool.UpdateList<int, PetTagItem>(petInfo.PetConfig.pettag);
            name.text = petInfo.NameWithEvolveLvl;
            petrarityIcon.SetPetQualitIcon(currentPetInfo.Rarity);
            petrarityText_LocalizationText.text = CommonTools.GetPetQualitName(currentPetInfo.Rarity);
            typeIcon_Image.SetNotCornerPetType(currentPetInfo.PetConfig.pettype);
            typeIcon_FloatTipInvoker.InovkePetTypeTipCfg(currentPetInfo.PetConfig.pettype);
        }
        #endregion
        protected override void OnShow()
        {
            Init();
            manager.OnPetLvlUpdate += Manager_OnPetLvlUpdate;
            manager.PetUpdateAction += OnPetUpdate;
            GameDocument.Instance.PlayerManager.OnMoneyUpdate += CurrecyBar_OnGoldUpdate;
            GameDocument.Instance.BagManager.OnBagUpdate += OnBagUpdate;
            GameDocument.Instance.RuneManager.OnPetRuneEquip += PetRuneEquip;
            manager.PetLvlUpErrorAction += Manager_PetLvlUpErrorAction;
        }

        protected override void OnHide()
        {
            //currentPetInfo.petProto = null;
            manager.OnPetLvlUpdate -= Manager_OnPetLvlUpdate;
            manager.PetUpdateAction -= OnPetUpdate;
            GameDocument.Instance.PlayerManager.OnMoneyUpdate -= CurrecyBar_OnGoldUpdate;
            GameDocument.Instance.BagManager.OnBagUpdate -= OnBagUpdate;
            GameDocument.Instance.RuneManager.OnPetRuneEquip -= PetRuneEquip;
            manager.PetLvlUpErrorAction -= Manager_PetLvlUpErrorAction;
            simulationLvlUpConsume.RestRes();
        }

        /// <summary>
        /// 装备宠物符文
        /// </summary>
        /// <param name="runeId"></param>
        private void PetRuneEquip(string petID, List<string> runeIds)
        {
            if (currentPetInfo.InsId == petID)
            {
                currentPetInfo.CalculationAndCreateProperty();
                PetPropertiesModifyView(currentPetInfo);
            }

        }
        private void OnBagUpdate()
        {
            UpdateLvlRes();
        }

        /// <summary>
        /// 更新宠物信息
        /// </summary>
        private void UpdatgePetInfo()
        {
            if (loadCaller == PetBagPage.PetBag)
            {
                manager.FindPetInfoByIdx(currentPetInfo.InsId).CopyTo(currentPetInfo);
                PetPropertiesView_PetPropertiesView.InitInfo(currentPetInfo);
            }
        }

        private void UpdateLvlView()
        {
            simulationLvlUpConsume.RestRes();
            UpdateLvlRes();
        }

        private void Manager_OnPetLvlUpdate(string obj)
        {
            UpdateLvlView();
            long lastAbility = abilityNumber;
            abilityNumber = (currentPetInfo.Ability.ToRealAbilityNumber());
            PlayLvlUpAnimation();

            FightNumberChangeView.Invoke(abilityNumber - lastAbility);
        }

        private void CurrecyBar_OnGoldUpdate(MoneyType moneyType, long num, long oldNum)
        {
            if (moneyType == MoneyType.Gold)
            {
                UpdateLvlRes();
            }
        }

        public void RevertUI()
        {
            PetDataInfo();
        }


        private void Init()
        {
            UpdateLvlRes();
        }

        private void PlaySkillEffect()
        {
            //播放技能特效
            PetInfo petInfo = manager.FindPetInfoByIdx(currentPetInfo.InsId);
            foreach (var it in skills_PetSkillIconItem)
            {
                it.UpdatePetLvl(petInfo.Level, currentPetInfo.EvolveLv);
            }
            PetPropertiesModifyView(petInfo);
        }


        private void Manager_PetLvlUpErrorAction(int upType)
        {
            if (upType == 0)
            {//
                var petinfo = manager.FindPetInfoByIdx(currentPetInfo.InsId);
                petinfo.CopyTo(currentPetInfo);
                RefreshView();
            }
        }

        private void RefreshView()
        {
            PetPropertiesView_PetPropertiesView.InitInfo(currentPetInfo);
            SetSimpleInfo(currentPetInfo);
            UpdateView();
        }

        private void OnPetUpdate(List<string> petIds)
        {
            foreach (var petId in petIds)
            {
                if (currentPetInfo.petProto.Id == petId)
                {

                    PlaySkillEffect();

                    bool isLvlUp = false;
                    PetInfo newPetInfo = manager.FindPetInfoByIdx(petId);
                    if (currentPetInfo.Level != newPetInfo.Level)
                    {
                        isLvlUp = true;
                    }
                    newPetInfo.CopyTo(currentPetInfo);
                    simulationStartLvl = currentPetInfo.Level;
                    //if (!isLvlUp)
                    //{
                    //    PetPropertiesModifyView(currentPetInfo);
                    //}
                    //else//由于是模拟升级，所以等级不统一时只刷新界面不需要任何表现
                    {
                        RefreshView();

                    }
                    break;
                }
            }
        }
        private PetInfo currentPetInfo = new PetInfo();


        List<int> skillIndexs = new List<int>();
        private void PetDataInfo()
        {
            switch (loadCaller)
            {
                case PetBagPage.PetBag:
                    PetInfo petInfo = currentPetInfo;
                    if (petInfo.petProto.PetLvl > petInfo.Rarity.GetPetMaxLvlByRarity()) { return; }


                    upgradeBtn_RepeatedButton.transform.gameObject.SetActive(true);

                    //显示升级进化消耗资源
                    PetUpLvl(PetUpType.level);



                    //注:报错有可能是服务器发送的最大觉醒等级超出上限
                    //List<PetUpConsume> petUpConsume = new List<PetUpConsume>();
                    //manager.PetUpConfig.TryGetValue(PetUpType.upLvl, out petUpConsume);

                    //int upsucrate = petUpConsume.FirstOrDefault(s => s.uplvl == petInfo.petProto.PetUpLvl).upsucrate;

                    //successRate.text = $"{upsucrate / 10f}%";
                    lvl.text = GameDocument.Instance.StrLib[516];

                    lvlUpRedPoint.SetPoint(RedTreeNodeName.PETLVLUP_LEAF, petInfo.InsId);
                    break;
                case PetBagPage.Debris:

                    break;
                case PetBagPage.Map:
                    SetPetMap();
                    break;
            }

            int j = 0;
            skillIndexs.Clear();
            for (int i = 0; i < currentPetInfo.PetConfig.skill.Count; i++)
            {
                PetSkillConfig skillItem = manager.PetSkillByIdFindId(currentPetInfo.PetConfig.skill[i]);
                if (skillItem != null && skillItem.showonui == 1 && skillItem.kind != (int)(FightLogic_Hotfix.Scripts.Skill.SkillKindEnum.Evolution))
                {
                    if (skills_PetSkillIconItem.Count <= j)
                    {
                        Debug.LogError($"宠物 id=>>{currentPetInfo.PetConfig.petid}多配置了多余{skills_PetSkillIconItem.Count}个技能");
                        continue;
                    }
                    skills_PetSkillIconItem[j].SetInfo(currentPetInfo.PetConfig, i, currentPetInfo.Level, currentPetInfo.EvolveLv);
                    skillIndexs.Add(j);
                    j++;
                }
            }
            for (int i = 0; i < skills_PetSkillIconItem.Count; i++)
            {
                if (!skillIndexs.Contains(i))
                    skills_PetSkillIconItem[i].Hide();
            }


            int maxLvl = currentPetInfo.PetConfig.maxrarity.GetPetMaxLvlByRarity();
            int currentMaxLvl = currentPetInfo.Rarity.GetPetMaxLvlByRarity();
            if (currentPetInfo.Level >= maxLvl)
            {
                upLvlItem.SetActive(false);
                maxLvlItem.SetActive(true);
                maxCurrentLvlItem.SetActive(false);
            }
            else if (currentPetInfo.Level >= currentMaxLvl)
            {
                upLvlItem.SetActive(false);
                maxLvlItem.SetActive(false);
                maxCurrentLvlItem.SetActive(true);
            }
            else
            {
                upLvlItem.SetActive(true);
                maxLvlItem.SetActive(false);
                maxCurrentLvlItem.SetActive(false);
            }
        }
        ///// <summary>
        ///// 宠物进化
        ///// </summary>
        //public void PetStarUpdate(List<RewardView> rewardViews)
        //{
        //    if (tupoCor != null)
        //    {
        //        StopCoroutine(tupoCor);
        //        foreach (GameObject it in tuPoEffect)
        //            it.SetActive(false);
        //        tupoCor = StartCoroutine(PlayToPuEffect());
        //    }
        //    else
        //    {
        //        tupoCor = StartCoroutine(PlayToPuEffect());
        //    }
        //    AudioManager.PlaySound(37);
        //    UpdateView();
        //    PlayPetAimation();
        //}


        long abilityNumber;
        public System.Action PlayLvlUpAnimationAction;
        private void PlayLvlUpAnimation()
        {
            PlayLvlUpAnimationAction?.Invoke();
        }

        /// <summary>
        /// 宠物升级
        /// </summary>
        /// <param name="retCodeEnum"></param>
        private void PetLvlUpgrade()
        {
            long lastAbility = (currentPetInfo.Ability.ToRealAbilityNumber());
            UpdateView();
            long currentAbilityNumber = (currentPetInfo.Ability.ToRealAbilityNumber());
            if (currentAbilityNumber > lastAbility)
                FightNumberChangeView.Invoke(currentAbilityNumber - lastAbility);
        }
        void SetPetMap()
        {
            SetSimpleInfo(currentPetInfo);
            petMapDatas.Clear();
            int maxUpLvl = currentPetInfo.PetConfig.maxuplvl;

            upgradeBtn_RepeatedButton.transform.gameObject.SetActive(false);
            oneKeyLvlUpBtn_DelayHideComp.Hide();
        }
        void UpdateView()
        {
            if (currentPetInfo.petProto != null)
            {
                PetDataInfo();
            }
        }


        private void PetUpLvl(PetUpType petUptype)
        {
            if (petUptype == PetUpType.level)
            {
                currentLvlUpConsume = PetTools.GetPetUpConsume(petUptype, currentPetInfo);
            }
            foreach (var item in ConsumeBars_ConsumeBar)
            {
                item.Hide();
            }
            for (int i = 0; i < currentLvlUpConsume.Count; i++)
            {
                ConsumeBars_ConsumeBar[i].Show();
                ConsumeBars_ConsumeBar[i].SetAutoValue();
                ConsumeBars_ConsumeBar[i].SetCfgInfo(currentLvlUpConsume[i], true, true);
            }
            switch (petUptype)
            {
                case PetUpType.level:
                    upgradeBtn_ResCondtionBtn.SetCfgInfo(currentLvlUpConsume);
                    UpdateLvlRes();
                    break;
            }
        }


        float moveNumber = 0.1f;

        #region 模拟升级
        public List<List<int>> simulationLvlUpConsume = new List<List<int>>();
        bool isStartSimulation = false;
        /// <summary>
        /// 长按几秒显示
        /// </summary>
        float pressTimeShowOneKeyLvlUp = 1f;
        /// <summary>
        /// 长按升级时间
        /// </summary>
        float pressTime;
        /// <summary>
        /// 一键按钮延迟关闭时间
        /// </summary>
        float HideOneKeydelayTime = 5f;
        float lastPressTime;
        public void StopSimulationLvlUp()
        {
            IsLongPress = false;
            //Debug.Log("StopSimulationLvlUp");
            if (!isStartSimulation)
                return;
            isStartSimulation = false;
            pressTime = 0;
            oneKeyMaxLvl = 0;
            //检验是否能完成升级
            bool isEnough = true;
            foreach (var it in simulationLvlUpConsume)
            {
                if (!ResUtil.EnoughRes(it))
                {
                    isEnough = false;
                    break;
                }
            }
            simulationLvlUpConsume.RestRes();
            //模拟的当前等级
            int simulationCurrentLvl = currentPetInfo.Level;
            int targetLvl = simulationCurrentLvl;
            if (!isEnough)
            {//当发现不能升到模拟等级时，需要给出最大升级值
                currentPetInfo.SimulationLvl(simulationStartLvl);
                for (int i = simulationStartLvl; i <= simulationCurrentLvl; i++)
                {
                    if (!PetTools.CheckLevelUp(PetUpType.level, i))
                    {
                        targetLvl = i;
                        break;
                    }
                }
            }
            if (targetLvl > simulationStartLvl)
            {//当有等级提升时才能升级

                if (!PetTools.CanPetLvlUpWithTip(currentPetInfo.InsId, targetLvl))
                {
                    return;
                }
                manager.PetLvlUp(currentPetInfo.InsId, 0, targetLvl - simulationStartLvl, null);
            }
        }
        /// <summary>
        /// 开始模拟升级时的等级
        /// </summary>
        int simulationStartLvl;
        public void StartSimulationLvlUp()
        {
            //Debug.Log("StartSimulationLvlUp");
            abilityNumber = currentPetInfo.Ability;
            isStartSimulation = true;
            pressTime = 0;
            oneKeyMaxLvl = 0;
            lastPressTime = Time.time;
            simulationStartLvl = currentPetInfo.Level;
            simulationLvlUpConsume.RestRes();
            Await();
        }
        async void Await()
        {
            await pressTimeShowOneKeyLvlUp;
        }
        /// <summary>
        /// 当前升级消耗
        /// </summary>
        List<List<int>> currentLvlUpConsume;
        //当前等级
        List<List<int>> upconsume = new List<List<int>>();
        List<List<int>> sumTempConsume = new List<List<int>>();
        int oneKeyMaxLvl = 0;
        /// <summary>
        /// 模拟升级
        /// </summary>
        /// <param name="petInfo"></param>
        public void SimulationPetLvlUp()
        {
            if (!isStartSimulation)
            {
                IsLongPress = false;
                return;
            }
            {//持续长按
                if (oneKeyMaxLvl == 0)
                {
                    pressTime += Time.time - lastPressTime;
                    //Debug.Log("pressTime=>" + pressTime);
                    if (pressTime >= pressTimeShowOneKeyLvlUp)
                    {//尝试呼出一键升级按钮
                        sumTempConsume.RestRes();
                        oneKeyMaxLvl = PetTools.GetLvlUpPetMaxLvl(currentPetInfo, simulationLvlUpConsume, sumTempConsume, GameDocument.Instance.GameConfig.petminlvlshowonekeylvlup);
                        if (oneKeyMaxLvl - currentPetInfo.Level >= GameDocument.Instance.GameConfig.petminlvlshowonekeylvlup)
                        {
                            oneKeyLvlUpBtn_DelayHideComp.StartDelay(HideOneKeydelayTime);
                            IsLongPress = true;
                        }
                    }
                    else
                    {
                        IsLongPress = false;
                    }
                    //记录上次按下的时间点
                    lastPressTime = Time.time;
                }
                else
                {
                    if (oneKeyMaxLvl - currentPetInfo.Level >= GameDocument.Instance.GameConfig.petminlvlshowonekeylvlup)
                    {
                        oneKeyLvlUpBtn_DelayHideComp.StartDelay(HideOneKeydelayTime);
                        IsLongPress = true;
                    }
                }
            }

            if (!IsLongPress && (currentLvlUpConsume.FirstOrDefault((it) => it[1] == GameDocument.Instance.GameConfig.petbreakresid) != null))
            {
                //if (GameDocument.Instance.UIManager.GetUIViewModel<PetEvolutionView>().UIState == EnumViewState.Shown)
                //{
                //    return;
                //}
                StopSimulationLvlUp();//结束模拟打开突破界面
                oneKeyLvlUpBtn_DelayHideComp.Hide();//到达突破等级时，关闭一键升级按钮
                GameDocument.Instance.UIManager.ShowUI<PetEvolutionView>().SetInfo(currentPetInfo, () =>
                {
                    if (PetTools.CanPetLvlUpWithTip(currentPetInfo.InsId, currentPetInfo.Level + 1))
                    {
                        foreach (var it in currentLvlUpConsume)
                        {
                            if (!ResUtil.TryUseResNotShowTip(it))
                            {
                                return;
                            }
                        }
                        manager.PetLvlUp(currentPetInfo.InsId, 0, 1, null);
                    }
                });
                return;
            }
            PetInfo petInfo = currentPetInfo;
            //当前等级
            upconsume.RestRes();
            currentLvlUpConsume = PetTools.GetPetUpConsume(PetUpType.level, petInfo);
            upconsume.AddRess(currentLvlUpConsume);
            //需要总的资源
            simulationLvlUpConsume.AddRess(upconsume);
            List<List<int>> needSumConsume = simulationLvlUpConsume;

            //检查升级材料是否充足
            foreach (var it in needSumConsume)
            {
                if ((!PetTools.CanPetLvlUpWithTip(petInfo.InsId, petInfo.Level + 1)) //必须要比配置最大等级小 ，
                    || (!ResUtil.TryUseResNotShowTip(it)))//材料必须要充足
                {
                    StopSimulationLvlUp();
                    oneKeyLvlUpBtn_DelayHideComp.Hide();//不满足升级条件时，关闭一键升级按钮
                    IsLongPress = false;
                    return;
                }
            }
            simulationLvlUpConsume = needSumConsume;
            //Debug.Log("设置等级-------" + (petInfo.Level + 1));

            //设置等级
            petInfo.SimulationLvl(petInfo.Level + lvlContinuStep);
            //扣除材料
            UpdateLvlRes();
            //刷新界面
            PetLvlUpgrade();
            //Debug.Log("SimulationPetLvlUp");
            PetPropertiesModifyView(currentPetInfo);
            if (petInfo.Level >= petInfo.Rarity.GetPetMaxLvlByRarity())
            {
                StopSimulationLvlUp();
                oneKeyLvlUpBtn_DelayHideComp.Hide();//到达最大级时，关闭一键升级按钮
                IsLongPress = false;
            }
            //Debug.Log("PetLvlUpgrade");
        }
        Dictionary<Vector2Int, int> sumRes = new Dictionary<Vector2Int, int>();
        /// <summary>
        /// 获得模拟的资源
        /// </summary>
        /// <param name="type"></param>
        /// <param name="i"></param>
        /// <returns></returns>
        private int GetCacheRes(int type, int i)
        {
            if (currentLvlUpConsume == null || currentLvlUpConsume.Count == 0)
                return 0;
            var key = new Vector2Int() { x = type, y = currentLvlUpConsume[i][1] };
            if (sumRes.ContainsKey(key))
            {
                return sumRes[key];
            }
            return 0;
        }

        /// <summary>
        /// 更新升级消耗资源
        /// </summary>
        public void UpdateLvlRes()
        {
            lvlUpText.text = GameDocument.Instance.StrLib[516];
            if (currentPetInfo.petProto == null)
                return;
            currentLvlUpConsume = PetTools.GetPetUpConsume(PetUpType.level, currentPetInfo);
            sumRes.Clear();
            if (simulationLvlUpConsume != null)
            {
                foreach (var it in simulationLvlUpConsume)
                {
                    if (it == null)
                    {
                        Debug.LogError("simulationLvlUpConsume 里的item 为null");
                        continue;
                    }
                    sumRes.Add(new Vector2Int() { x = it[0], y = it[1] }, it[2]);
                }
            }
            else
            {
                Debug.LogError("simulationLvlUpConsume is null");
            }
            foreach (var item in ConsumeBars_ConsumeBar)
            {
                item.Hide();
            }
            for (int i = 0; i < currentLvlUpConsume.Count; i++)
            {
                int type = currentLvlUpConsume[i][0];
                if (i < ConsumeBars_ConsumeBar.Count)
                {
                    long res = 0;

                    res = ResUtil.GetCurResNumber(currentLvlUpConsume[i]) - GetCacheRes(type, i);
                    ConsumeBars_ConsumeBar[i].Show();
                    ConsumeBars_ConsumeBar[i].SetSelfValue((long)Mathf.Max(0, res));
                    ConsumeBars_ConsumeBar[i].SetCfgInfo(currentLvlUpConsume[i], true, true);
                }
            }
            if (IsLongPress)
            {
                lvlUpText.text = GameDocument.Instance.StrLib[9705];
            }
            else
            {
                if (currentLvlUpConsume.HasBreakResId())
                {
                    lvlUpText.text = GameDocument.Instance.StrLib[565];
                }
            }
            GoldSetting?.Invoke(CurrentGold);
        }
        public System.Action<long> GoldSetting;
        private List<int> sortProperties;
        private List<PetProperty> showProperties = new List<PetProperty>();

        public long CurrentGold
        {
            get
            {
                return GameDocument.Instance.PlayerManager.Gold - GetCacheRes((int)RewardTypeEnum.RteGold, 0);
            }
        }


        #endregion


        public void OnUpdate()
        {
            if (Input.GetKeyDown(KeyCode.A))
            {
                ShowLog(currentPetInfo);
            }

            //if (Input.GetKeyDown(KeyCode.A))
            //{
            //    GameDocument.Instance.RedNoticeManager.RefreshAllAdvancePet();
            //}
            //if (Input.GetKeyDown(KeyCode.T))
            //{
            //    for (int i = 0; i < 10000; i++)
            //    {
            //        GameDocument.Instance.PetViewManager.PetRuneBaseFindId(1001);
            //    }
            //}
            ////TODO:测试连续升级资源消耗问题 +
            //if (Input.GetKeyDown(KeyCode.KeypadPlus))
            //{
            //    GameDocument.Instance.ExchangeGoldManager.ReqGoldExchange();
            //}
            ////TODO:测试连续升级资源消耗问题 -
            //if (Input.GetKeyDown(KeyCode.Minus))
            //{
            //    GameDocument.Instance.ShopManager.ReqBuy(ShopTypeEnum.SteBlackMarket, 93, 1);
            //}
            //if (Input.GetKeyUp(KeyCode.S))
            //{//TODO:测试红点
            //    PetRuneInfo runeInfo = null;
            //    foreach (var it in GameDocument.Instance.PetViewManager.PetRuneInfo)
            //    {
            //        if (!string.IsNullOrEmpty(it.rune.RunePet))
            //        {
            //            var pet = GameDocument.Instance.PetViewManager.PetDataInfo.FirstOrDefault((s) => s.petProto.Id == it.rune.RunePet);
            //            Rune rune = new Rune();
            //            rune.Id = "19820938";
            //            rune.RuneBookId = it.rune.RuneBookId;
            //            rune.RuneLvl = 1;
            //            rune.RuneBaseProperty = it.rune.RuneBaseProperty;
            //            rune.RuneExPropertyOne = new PetProperties();
            //            rune.RuneExPropertyOne.Property.AddRange(it.rune.RuneExPropertyOne.Property);
            //            rune.RuneExPropertyOne.Property.AddRange(it.rune.RuneExPropertyOne.Property);
            //            rune.RuneExPropertyTwo = it.rune.RuneExPropertyTwo;
            //            runeInfo = new PetRuneInfo(rune);
            //            if (runeInfo.GetSortPetRuneweight(pet.petProto.OneKeyEquipType) > it.GetSortPetRuneweight(pet.petProto.OneKeyEquipType))
            //            {
            //                Debug.Log("new > old");
            //            }
            //            break;
            //        }
            //    }
            //    GameDocument.Instance.PetViewManager.SortNewRunes(new List<PetRuneInfo>() { runeInfo,runeInfo });
            //}
        }

        public void ShowAndSetData(PetCommonData petCommonData)
        {
            Show();
            SetInfo(petCommonData);
        }

        public void HideComp()
        {
            Hide();
        }

        public HashSet<EnumHeedCallTypeFlag> CanHeedtype => new HashSet<EnumHeedCallTypeFlag>() { EnumHeedCallTypeFlag.PetViewUpLevelBtn };

        public IPointerClickHandler InterableUI => upgradeBtn_RepeatedButton;

        public bool CanHeedCall(EnumHeedCallTypeFlag heedCallType)
        {
            return heedCallType == EnumHeedCallTypeFlag.PetViewUpLevelBtn;

        }
    }
}