using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using ETHotfix.GameManager;
using ETModel;
using System.Linq;
using ETHotfix.Proto;
using Excel;
using UnityEngine.UI;
using System;
using GameClass;
using ETHotfix.PetUtils;
using Google.Protobuf.Collections;

namespace ETHotfix
{
    public partial class PetAwakeCenterNew : UIControllerBase, IPetCenterComp
    {
        [UIFieldInit("lvlLimit")]
        public UnityEngine.GameObject lvlLimit;
        [UIFieldInit("maxAwake")]
        public UnityEngine.GameObject maxAwake;
        [UIFieldInit("fightNumber")]
        public UnityEngine.UI.Text fightNumber_Text;
        [UIFieldInit("fightNumber")]
        public UnityEngine.UI.ContentSizeFitter fightNumber_ContentSizeFitter;
        [UIFieldInit("fightNumber")]
        public Coffee.UIExtensions.UIShiny fightNumber_UIShiny;
        [UIFieldInit("fightNumber")]
        public ETHotfix.RollingAdnShinyNumber fightNumber_RollingAdnShinyNumber;
        [UIFieldInit("AwakePropItems")]
        public List<ETHotfix.AwakePropItem> AwakePropItems_AwakePropItem;
        [UIFieldInit("AwakePropItems")]
        public List<ButtonEx> AwakePropItems_ButtonEx;
        [UIFieldInit("AwakePropItems")]
        public List<SimpleRaycast> AwakePropItems_SimpleRaycast;
        [UIFieldInit("CurrentLvl")]
        public GameClass.UI.LocalizationText CurrentLvl;
        [UIFieldInit("Btn_AwakeLvl")]
        public ButtonEx Btn_AwakeLvl_ButtonEx;
        [UIFieldInit("Btn_AwakeLvl")]
        public SimpleRaycast Btn_AwakeLvl_SimpleRaycast;
        [UIFieldInit("Btn_Property")]
        public ButtonEx Btn_Property_ButtonEx;
        [UIFieldInit("Btn_Property")]
        public SimpleRaycast Btn_Property_SimpleRaycast;
        [UIFieldInit("awakeGoods")]
        public UnityEngine.UI.HorizontalLayoutGroup awakeGoods_HorizontalLayoutGroup;
        [UIFieldInit("awakeGoods")]
        public UnityEngine.UI.ContentSizeFitter awakeGoods_ContentSizeFitter;
        [UIFieldInit("awakeGoods")]
        public ETHotfix.UIControlPool awakeGoods_UIControlPool;
        [UIFieldInit("Btn_UseGoods")]
        public CImage Btn_UseGoods_Image;
        [UIFieldInit("Btn_UseGoods")]
        public RepeatedButton Btn_UseGoods_RepeatedButton;
        [UIFieldInit("Btn_OneKey")]
        public CImage Btn_OneKey_Image;
        [UIFieldInit("Btn_OneKey")]
        public ButtonEx Btn_OneKey_ButtonEx;
        [UIFieldInit("maxAwakeTxt")]
        public GameClass.UI.LocalizationText maxAwakeTxt;
        [UIFieldInit("lvlLimitText")]
        public GameClass.UI.LocalizationText lvlLimitText;
        [UIFieldInit("Items")]
        public UnityEngine.GameObject Items;
        [UIFieldInit("awakenLvs")]
        public UnityEngine.UI.VerticalLayoutGroup awakenLvs_VerticalLayoutGroup;
        [UIFieldInit("awakenLvs")]
        public ETHotfix.UIControlPool awakenLvs_UIControlPool;
        [UIFieldInit("lvlLines")]
        public List<CImage> lvlLines;
        [UIFieldInit("normalLvl")]
        public CImage normalLvl_Image;
        [UIFieldInit("normalLvl")]
        public ButtonEx normalLvl_ButtonEx;
        [UIFieldInit("maxLvl")]
        public CImage maxLvl;
        [UIFieldInit("comRedPoint")]
        public RedPoint comRedPoint;
        [UIFieldInit("comRedPointList")]
        public List<RedPoint> comRedPointList;
        [UIFieldInit("lvlUpEffect")]
        public UnityEngine.GameObject lvlUpEffect;






        public const string greenColor = "#1ffe2f";
        public const string greyColor = "#b3b3b3";

        PetViewManager manager;
        const int needShowLvlItems = 3;
        List<AwakeLvlData> awakeLvlDatas = new List<AwakeLvlData>();
        PetInfo temPetInfo = new PetInfo();
        /// <summary>
        /// 选中的觉醒球
        /// </summary>
        AwakePropItem selectedAwakePropItem;
        //物品
        Dictionary<int, int> useItems = new Dictionary<int, int>();
        List<AwakeGoodsData> awakeGoodsDatas = new List<AwakeGoodsData>();

        /// <summary>
        /// 选中的物品
        /// </summary>
        AwakeGoodsData selectedawakeGoods;
        /// <summary>
        /// 当前类型
        /// </summary>
        AwakeType currentType => selectedAwakePropItem.type;

        protected override void OnAwake()
        {
            manager = GameDocument.Instance.PetViewManager;
            Btn_Property_ButtonEx.onClick.Add(OnLookAllProperty);
            Btn_AwakeLvl_ButtonEx.onClick.Add(OnLookTotalAwakeLvl);
            Btn_UseGoods_RepeatedButton.onClick.Add(OnUseGoods);
            Btn_UseGoods_RepeatedButton.OnEventPointerDown += StartSimulationLvlUp;
            Btn_UseGoods_RepeatedButton.OnEventPointerUpOrExit += StopSimulationp;
            Btn_OneKey_ButtonEx.onClick.Add(OnOneKey);
            normalLvl_ButtonEx.onClick.Add(OnLvlUp);
            foreach (var it in AwakePropItems_AwakePropItem)
            {
                it.ClickAction = OnSeleIt;
            }
        }
        /// <summary>
        /// 突破
        /// </summary>
        /// <param name="allAwakeConfig"></param>
        private async void BreachAwaken(PetAwakenConfig allAwakeConfig)
        {
            awakeItems.Clear();
            foreach (var item in allAwakeConfig.upconsume)
            {
                awakeItems.Add(new AwakeItem() { ItemId = item[1], ItemNum = item[2] });
            }
            isSendingMessage = true;
            await manager.PetAwakenLogic.ReqPetAwakeUp((int)PetProperty.AllMainProp, petid, awakeItems);
            isSendingMessage = false;
            Manager_OnPetAwakenUpdate();
            await 0.3f;
        }

        private void OnLvlUp()
        {
            if (manager.PetAwakenLogic.CanBreachByProperty(temPetInfo))
            {
                var allAwakeConfig = manager.PetAwakenLogic.GetAwakeCfg((int)PetProperty.AllMainProp, temPetInfo.petProto.PetUpLvl, temPetInfo.PetConfig.propertymodel);
                RewardView reward = new RewardView(allAwakeConfig.upconsume[0]);
                MessageBox.Invoke(GameDocument.Instance.StrLib[5010000], GameDocument.Instance.StrLib[5010001],
                   MessageBox.MessageBoxStyleFlag.BTN_OK | MessageBox.MessageBoxStyleFlag.BTN_CANCEL, reward, (s) =>
                   {
                       if (s == MessageBox.MessageBoxStyleFlag.BTN_OK)
                       {
                           if (manager.PetAwakenLogic.EnoughBreachRes(temPetInfo))
                           {
                               BreachAwaken(allAwakeConfig);
                           }
                       }
                   });
            }
            else
            {
                TipsView.ShowTipsView(GameDocument.Instance.StrLib[5010002]);
            }
        }




        /// <summary>
        /// 查看觉醒阶数
        /// </summary>
        private void OnLookTotalAwakeLvl()
        {
            GameDocument.Instance.UIManager.ShowUI<AwakenAllLvls>().SetInfo(temPetInfo);
        }

        /// <summary>
        /// 查看所有属性
        /// </summary>
        private void OnLookAllProperty()
        {
            if (temPetInfo.petProto.Awake.FirstOrDefault(it => it.Level > 0 || it.CurExp > 0) == null)
            {
                TipsView.ShowTipsView(GameDocument.Instance.StrLib[1689]);
                return;
            }
            GameDocument.Instance.UIManager.ShowUI<AwakenAllPropertys>().SetInfo(temPetInfo);
        }

        protected override void OnShow()
        {
            if (temPetInfo.petProto == null)
                return;
            if (!temPetInfo.IsMap)
            {
                PetInfo petInfo = manager.FindPetInfoByIdx(temPetInfo.InsId);
                if (petInfo != null)
                    SetInfo(petInfo);
            }
            else
            {
                SetInfo(temPetInfo);
            }
            GameDocument.Instance.BagManager.OnBagUpdate += BagManager_OnBagUpdate;
        }

        private void BagManager_OnBagUpdate()
        {
            SimulationView();
        }

        private void Rest()
        {
            isStartSimulation = false;
            isSendingMessage = false;
            useItems.Clear();
            awakeGoodsDatas.Clear();
        }

        protected override void OnHide()
        {
            GameDocument.Instance.BagManager.OnBagUpdate -= BagManager_OnBagUpdate;
            Rest();
        }
        public void UpdateView()
        {
            useItems.Clear();
            var currentPetInfo = manager.FindPetInfoByIdx(petid);
            if (currentPetInfo != null)//图鉴里找不到insid
            {
                currentPetInfo.CopyTo(temPetInfo);
            }
            else if (temPetInfo.IsMap)
            {
                currentPetInfo = GameDocument.Instance.PetMapManager.PetMapDic[petid];
                currentPetInfo.CopyTo(temPetInfo);
            }
            fightNumber_RollingAdnShinyNumber.SetNumber(temPetInfo.Ability - basePetInfo.Ability, temPetInfo.InsId);
            fightNumber_RollingAdnShinyNumber.IsPlayRoll = true;
            CurrentLvl.text = string.Format(GameDocument.Instance.StrLib[1736], temPetInfo.UpLvl);
            int maxUpLvl = manager.PetAwakenLogic.GetAwakeMaxLvl((int)PetProperty.AllMainProp, temPetInfo.PetConfig.propertymodel);
            normalLvl_ButtonEx.gameObject.SetActive(temPetInfo.UpLvl < maxUpLvl);
            maxLvl.gameObject.SetActive(temPetInfo.UpLvl >= maxUpLvl);
            lvlUpEffect.gameObject.SetActive(manager.PetAwakenLogic.CanBreach(temPetInfo));
            awakeLvlDatas.Clear();
            foreach (var it in manager.PetAwakenLogic.PetAwakeUpProperties)
            {
                if (it.Value.uplvl != 0 && it.Key.x == ((int)PetProperty.AllMainProp) && it.Key.y == temPetInfo.PetConfig.propertymodel)
                {
                    int upLvl = it.Key.z;
                    string propertyName = string.Format(GameDocument.Instance.StrLib[1686], upLvl);
                    string str = string.Empty;
                    foreach (var s in it.Value.addpercentage)
                    {
                        if (!string.IsNullOrEmpty(str))
                        {
                            str += ColorStringUtil.DouHaoFormat;//逗号分隔
                        }
                        if (s[0] >= PropertyTool.MinExtendPropety)
                        {
                            str += GameDocument.Instance.StrLib[PropertyUtil.GetPropertyConfig(s[0]).name] + ColorStringUtil.JiaHao + s[1].GetKPrecentValue() + ColorStringUtil.BaiFenHao;
                        }
                        else
                        {
                            str += GameDocument.Instance.StrLib[PropertyUtil.GetPropertyConfig(s[0]).name] + ColorStringUtil.JiaHao + s[1];
                        }
                    }
                    bool isLock = temPetInfo.UpLvl < upLvl;
                    if (isLock)
                    {
                        propertyName = propertyName.SetColorByForamt(greyColor);
                        str = str.SetColorByForamt(greyColor);
                    }
                    else
                    {
                        propertyName = propertyName.SetColorByForamt(greenColor);
                        str = str.SetColorByForamt(greenColor);
                    }
                    awakeLvlDatas.Add(new AwakeLvlData()
                    {
                        lvl = upLvl,
                        isLock = isLock,
                        nameStr = propertyName,
                        numberString = str
                    });
                }
            }

            int index = awakeLvlDatas.FindIndexEx((it) => it.isLock);//找到锁住了的 上一个就为最大已解锁index 

            if (index >= 0)
            {
                index = Mathf.Max(0, index);
            }
            else
            {
                index = awakeLvlDatas.Count - 1;
            }

            int count = index / needShowLvlItems;
            index = count * needShowLvlItems;

            List<AwakeLvlData> list = null;
            if (index + needShowLvlItems > awakeLvlDatas.Count)
            {//最后几个
                index = awakeLvlDatas.Count - needShowLvlItems;
            }
            if (index < 0)
            {
                Debug.Log($"配置错误少于{needShowLvlItems}");
            }
            else
            {
                list = awakeLvlDatas.GetRange(index, needShowLvlItems);
                awakenLvs_UIControlPool.UpdateList<AwakeLvlData, AwakeLvlItem>(list);
            }
            UpdateProperty();
            UpdateSelected();
            for (int i = 0; i < lvlLines.Count; i++)
            {
                PetAwake petAwake = GetOrAddAwake(i + 1);
                lvlLines[i].gameObject.SetActive(petAwake.Level > temPetInfo.UpLvl);
            }
        }
        string petid;
        /// <summary>
        /// 没有觉醒等级的基础信息
        /// </summary>
        PetInfo basePetInfo;
        public void SetInfo(PetInfo currentPetInfo)
        {
            petid = currentPetInfo.InsId;
            var findPetInfoByIdx = GameDocument.Instance.PetViewManager.FindPetInfoByIdx(petid);
            if (findPetInfoByIdx != null)
                currentPetInfo = findPetInfoByIdx;
            currentPetInfo.CopyTo(temPetInfo);
            basePetInfo = new PetInfo(currentPetInfo.PetConfig);
            currentPetInfo.CopyTo(basePetInfo);
            basePetInfo.petProto.PetUpLvl = 0;
            basePetInfo.petProto.Awake.Clear();
            basePetInfo.CalculationAndCreateProperty();

            fightNumber_RollingAdnShinyNumber.IsPlayRoll = false;

            AwakeType type = AwakePropItems_AwakePropItem[0].data.type;
            foreach (var it in AwakePropItems_AwakePropItem)
            {
                if (it.data.currentLvl <= temPetInfo.UpLvl && it.data.currentLvl < it.data.maxLvl)
                {
                    type = it.data.type;
                    break;
                }
            }
            SetSelectByType(type);//默认选中
            UpdateView();
            for (int i = 0; i < comRedPointList.Count; i++)
            {
                var comRedPoint = comRedPointList[i];
                switch ((AwakeType)(i + 1))
                {
                    case AwakeType.Attack:
                        comRedPoint.SetPoint(RedTreeNodeName.PETAWAKEATTACK_LEAF, petid);
                        break;
                    case AwakeType.Defense:
                        comRedPoint.SetPoint(RedTreeNodeName.PETAWAKEDEFENSE_LEAF, petid);
                        break;
                    case AwakeType.Health:
                        comRedPoint.SetPoint(RedTreeNodeName.PETAWAKEHEALTH_LEAF, petid);
                        break;
                }
            }
        }

        /// <summary>
        /// 更新球
        /// </summary>
        void UpdateProperty()
        {
            foreach (var it in AwakePropItems_AwakePropItem)
            {
                it.SetInfo(temPetInfo);
            }
        }

        #region  物品使用
        Dictionary<int, int> selectedIdDic = new Dictionary<int, int>();
        void SetGoodItems()
        {
            useItems.Clear();
            awakeGoodsDatas.Clear();
            List<ItemPetAwakeExpConfig> configs = manager.PetAwakenLogic.GetItemPetAwakeExpConfigsByType((int)selectedAwakePropItem.data.type);
            if (!selectedIdDic.ContainsKey((int)currentType))
            {
                if (configs.Count > 0)
                {
                    selectedIdDic.Add((int)currentType, configs[0].itemid);
                }
            }
            int selectedId = selectedIdDic[(int)currentType];
            foreach (var it in configs)
            {
                long count = GameDocument.Instance.BagManager.GetItemNumber(it.itemid);
                Item item = GameDocument.Instance.BagManager.GetBagItemConfigById(it.itemid);
                AwakeGoodsData itemData = new AwakeGoodsData() { config = it, count = count, item = item, selectedId = selectedId };
                awakeGoodsDatas.Add(itemData);
                if (item.id == selectedId)
                {
                    selectedawakeGoods = itemData;
                }
            }
            awakeGoods_UIControlPool.UpdateList<AwakeGoodsData, AwakeGoodsItem>(awakeGoodsDatas, (s) => s.ClickAction = ClickAwakeGood);
        }

        private void ClickAwakeGood(AwakeGoodsData obj)
        {
            selectedawakeGoods = obj;
            selectedIdDic[(int)currentType] = selectedawakeGoods.item.id;
            awakeGoods_UIControlPool.Forech<AwakeGoodsItem>((it) => (it).SetSelected(obj.config.itemid));
        }

        /// <summary>
        /// 一键使用
        /// </summary>
        private async void OnOneKey()
        {
            if (isSendingMessage)
            {
                return;
            }
            useItems.Clear();
            int type = (int)selectedAwakePropItem.data.type;
            PetAwake petAwake = GetOrAddAwake(type);
            int lvl = petAwake.Level;
            var config = manager.PetAwakenLogic.GetAwakeCfg(type, lvl, temPetInfo.PetConfig.propertymodel);
            var list = awakeGoodsDatas.OrderBy((s) => s.config.exp);//用升序排列
            int itemExp = 0;
            bool isLvlUp = false;
            foreach (var it in list)
            {
                int itemId = it.config.itemid;
                long bagItemCount = GameDocument.Instance.BagManager.GetItemNumber(itemId);
                int needExp = config.needexp - petAwake.CurExp - itemExp;
                int needMaxCount = Mathf.CeilToInt((float)needExp / it.config.exp);//向上取整，获得最大需要物品的数量
                int needItemCount = (int)Mathf.Min(bagItemCount, needMaxCount);
                itemExp += it.config.exp * needItemCount;

                if (!useItems.ContainsKey(itemId))
                {
                    useItems.Add(itemId, 0);
                }
                useItems[itemId] += needItemCount;

                if (config.needexp <= (itemExp + petAwake.CurExp))
                {//找到合适的可以升一级了
                    isLvlUp = true;
                    break;
                }
            }
            if (!isLvlUp)
            {//材料不足
                TipsView.ShowTipsView(GameDocument.Instance.StrLib[1719]);
            }
            PetInfo petInfo = manager.FindPetInfoByIdx(temPetInfo.InsId);
            long lastFightNumber = 0;
            if (petInfo != null)
            {
                lastFightNumber = petInfo.Ability;
            }
            await ReqUseItem();
            petInfo = manager.FindPetInfoByIdx(temPetInfo.InsId);
            if (petInfo != null)
            {
                if (lastFightNumber < petInfo.Ability)
                {
                    FightNumberChangeView.Invoke(petInfo.Ability - lastFightNumber, lastFightNumber);
                }
            }
        }

        private int GetCacheItemCount(int itemId)
        {
            return useItems.ContainsKey(itemId) ? useItems[itemId] : 0;
        }

        private PetAwake GetOrAddAwake(int type)
        {
            PetAwake awake = temPetInfo.petProto.Awake.FirstOrDefault((s) => s.Type == type);
            if (awake == null)
            {
                awake = new PetAwake();
                awake.Type = type;
                temPetInfo.petProto.Awake.Add(awake);
            }
            return awake;
        }

        /// <summary>
        /// 使用物品
        /// </summary>
        private void OnUseGoods()
        {//需要模拟
            if (!isStartSimulation)
                return;
            if (selectedawakeGoods == null)
            {
                TipsView.ShowTipsView(GameDocument.Instance.StrLib[1718]);
                return;
            }
            ItemPetAwakeExpConfig goodsConfig = selectedawakeGoods.config;
            int itemId = goodsConfig.itemid;
            int hasUseItemCount = GetCacheItemCount(itemId);
            long bagItemCount = GameDocument.Instance.BagManager.GetItemNumber(itemId);
            if (hasUseItemCount == bagItemCount)
            {//
                TipsView.ShowTipsView(GameDocument.Instance.StrLib[1719]);
                StopSimulationp();
                return;
            }
            int type = (int)selectedAwakePropItem.data.type;
            PetAwake petAwake = GetOrAddAwake(type);
            int lvl = 0;
            int curExp = 0;
            lvl = petAwake.Level;
            curExp = petAwake.CurExp;
            var config = manager.PetAwakenLogic.GetAwakeCfg(type, lvl, temPetInfo.PetConfig.propertymodel);
            int exp = curExp += goodsConfig.exp;
            if (config.needexp <= exp)
            {//需要发送协议
                int maxLvl = manager.PetAwakenLogic.GetAwakeMaxLvl(type, temPetInfo.PetConfig.propertymodel);
                if (config.uplvl + 1 >= maxLvl && config.needexp < exp)
                {//经验溢出
                    MessageBox.Invoke(GameDocument.Instance.StrLib[333], GameDocument.Instance.StrLib[1735], MessageBox.MessageBoxStyleFlag.BTN_CANCEL | MessageBox.MessageBoxStyleFlag.BTN_OK, (callBack) =>
                    {
                        if (callBack == MessageBox.MessageBoxStyleFlag.BTN_OK)
                        {
                            if (!useItems.ContainsKey(itemId))
                            {
                                useItems.Add(itemId, 0);
                            }
                            useItems[itemId]++;
                            StopSimulationp();
                        }
                    });
                    return;
                }
                if (!useItems.ContainsKey(itemId))
                {
                    useItems.Add(itemId, 0);
                }
                useItems[itemId]++;
                StopSimulationp();
                return;
            }
            if (!useItems.ContainsKey(itemId))
                useItems.Add(itemId, 0);
            useItems[itemId]++;

            temPetInfo.CalculationAndCreateProperty();

            petAwake.CurExp = exp;//模拟经验
            int awakeType = goodsConfig.property[0];
            var awake = GetOrAddAwake(awakeType);
            awake.PropertyAddition += goodsConfig.property[1];//模拟属性
            CurrentLvl.text = string.Format(GameDocument.Instance.StrLib[1736], temPetInfo.UpLvl);
            long lastFightNumber = temPetInfo.Ability;
            temPetInfo.CalculationAndCreateProperty();
            long nowFightNumber = temPetInfo.Ability;
            FightNumberChangeView.Invoke(nowFightNumber - lastFightNumber, lastFightNumber);
            SimulationView();

        }

        private void SimulationView()
        {
            foreach (var it in awakeGoodsDatas)
            {
                int itemId = it.config.itemid;
                it.count = GameDocument.Instance.BagManager.GetItemNumber(itemId) - GetCacheItemCount(itemId);
            }
            awakeGoods_UIControlPool.Forech<AwakeGoodsItem>((it) => (it).RefreshView());

            foreach (var it in AwakePropItems_AwakePropItem)
            {
                it.SetProgress(GetOrAddAwake((int)it.type).CurExp);
            }
            var currentPetInfo = manager.FindPetInfoByIdx(temPetInfo.InsId);
            fightNumber_RollingAdnShinyNumber.SetNumber(temPetInfo.Ability - basePetInfo.Ability, currentPetInfo.InsId);
        }
        bool isStartSimulation = false;
        bool isSendingMessage = false;
        private void StartSimulationLvlUp()
        {
            isStartSimulation = true;
        }
        RepeatedField<AwakeItem> awakeItems = new RepeatedField<AwakeItem>();
        private async ETTask ReqUseItem()
        {
            if (useItems.FirstOrDefault(it => it.Value > 0).Key == 0)
            {
                return;
            }
            awakeItems.Clear();
            foreach (var it in useItems)
            {
                if (it.Value > 0)
                {
                    AwakeItem awakeItem = new AwakeItem();
                    awakeItem.ItemId = it.Key;
                    awakeItem.ItemNum = it.Value;
                    awakeItems.Add(awakeItem);
                }
            }
            isSendingMessage = true;

            useItems.Clear();
            await manager.PetAwakenLogic.ReqPetAwakeUp((int)selectedAwakePropItem.type, temPetInfo.InsId, awakeItems);
            isSendingMessage = false;
            Manager_OnPetAwakenUpdate();
            await 0.3f;
            return;


        }

        /// <summary>
        /// 请求升级
        /// </summary>
        void StopSimulationp()
        {
            if (!isStartSimulation)
                return;
            isStartSimulation = false;
            ReqUseItem();
        }
        #endregion
        #region 觉醒球

        private void OnSeleIt(AwakePropData obj)
        {
            SetSelectByType(obj.type);
        }
        public void SetSelectByType(AwakeType type)
        {
            AwakePropData data = null;
            foreach (var it in AwakePropItems_AwakePropItem)
            {
                it.SelectIt(type);
                if (it.data.type == type)
                {
                    data = it.data;
                    selectedAwakePropItem = it;
                }
            }
            UpdateSelected();
        }
        private void UpdateSelected()
        {
            AwakePropData data = selectedAwakePropItem.data;
            AwakeType type = selectedAwakePropItem.type;
            switch (type)
            {
                case AwakeType.Attack:
                    maxAwakeTxt.text = GameDocument.Instance.StrLib[1694];
                    comRedPoint.SetPoint(RedTreeNodeName.PETAWAKEATTACK_LEAF, petid);
                    break;
                case AwakeType.Defense:
                    maxAwakeTxt.text = GameDocument.Instance.StrLib[1695];
                    comRedPoint.SetPoint(RedTreeNodeName.PETAWAKEDEFENSE_LEAF, petid);
                    break;
                case AwakeType.Health:
                    maxAwakeTxt.text = GameDocument.Instance.StrLib[1696];
                    comRedPoint.SetPoint(RedTreeNodeName.PETAWAKEHEALTH_LEAF, petid);
                    break;
            }
            bool canLvlUp = true;

            if (data.currentLvl >= data.maxLvl)
            {
                maxAwake.gameObject.SetActive(true);//觉醒等级达到最大
                lvlLimit.gameObject.SetActive(false);
                Items.gameObject.SetActive(false);
                canLvlUp = false;
            }
            else
            {
                maxAwake.gameObject.SetActive(false);
                lvlLimit.gameObject.SetActive(false);
                if (data.needPetLvl > temPetInfo.Level)
                {
                    lvlLimit.gameObject.SetActive(true);
                    lvlLimitText.text = string.Format(GameDocument.Instance.StrLib[1693], data.needPetLvl);
                    canLvlUp = false;
                }
                else if (data.currentLvl > temPetInfo.UpLvl)
                {
                    canLvlUp = false;
                    lvlLimit.gameObject.SetActive(true);
                    lvlLimitText.text = GameDocument.Instance.StrLib[5010003];//提升觉醒阶级不足
                }
            }
            Items.gameObject.SetActive(canLvlUp);
            SetGoodItems();
        }
        #endregion


        float effectTime = 0.3f;

        private async void Manager_OnPetAwakenUpdate()
        {
            var petinfo = manager.FindPetInfoByIdx(petid);
            if (petinfo.UpLvl > temPetInfo.UpLvl)
            {//表示升一阶
                //播放升阶动画
                awakenLvs_UIControlPool.Forech<AwakeLvlItem>((item) =>
                {
                    if (item.data.lvl == petinfo.UpLvl)
                    {
                        item.PlayEffect();
                    }
                });
                AudioManager.PlaySound(37);
            }
            foreach (var it in petinfo.petProto.Awake)
            {
                var lastAwake = GetOrAddAwake(it.Type);
                if (lastAwake.Level < it.Level)
                {
                    foreach (var s in AwakePropItems_AwakePropItem)
                    {
                        if (s.data.type == (AwakeType)it.Type)
                        {
                            s.PlayEffect();//播放单个球的升级动画
                            if (petinfo.UpLvl == temPetInfo.UpLvl)
                            {
                                AudioManager.PlaySound(36);
                            }
                            break;
                        }
                    }
                }
            }
            for (int i = 0; i < lvlLines.Count; i++)
            {
                var petAwake = petinfo.petProto.Awake.FirstOrDefault((s) => s.Type == i + 1);
                int lvl = petAwake == null ? 0 : petAwake.Level;
                lvlLines[i].gameObject.SetActive(lvl > temPetInfo.UpLvl);
            }
            await effectTime;
            PetInfo petInfo = manager.FindPetInfoByIdx(temPetInfo.InsId);
            if (petInfo != null)
            {
                if (temPetInfo.UpLvl < petInfo.UpLvl)
                {
                    GameDocument.Instance.UIManager.ShowUI<AwakenLvlUpView>().SetData(petinfo.UpLvl);
                }
            }
            UpdateView();

        }

        public void ShowAndSetData(PetCommonData petCommonData)
        {
            SetInfo(petCommonData.GetPetInfo());
            Show();
        }

        public void HideComp()
        {
            Hide();
        }

    }
}