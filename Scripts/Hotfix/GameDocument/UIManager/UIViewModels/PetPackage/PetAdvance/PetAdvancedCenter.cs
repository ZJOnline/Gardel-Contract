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
using ETHotfix.UI;
using UnityEngine.EventSystems;
using System.Diagnostics;
using Debug = UnityEngine.Debug;

namespace ETHotfix
{


    public partial class PetAdvancedCenter : UIControllerBase, IHeedCallUI, IUIUpdator
    {
        [UIFieldInit("AdvancedPet")]
        public ETHotfix.CommPetItem AdvancedPet_CommPetItem;
        [UIFieldInit("AdvancedPet")]
        public UnityEngine.UI.LayoutElement AdvancedPet_LayoutElement;
        [UIFieldInit("AdvancedPet")]
        public SimpleRaycast AdvancedPet_SimpleRaycast;
        [UIFieldInit("AdvancedPet")]
        public ButtonEx AdvancedPet_ButtonEx;
        [UIFieldInit("name")]
        public GameClass.UI.LocalizationText name;
        [UIFieldInit("typeIcon")]
        public CImage typeIcon_Image;
        [UIFieldInit("typeIcon")]
        public FloatTipInvoker typeIcon_FloatTipInvoker;
        [UIFieldInit("Toggles")]
        public List<UnityEngine.UI.Toggle> Toggles;
        [UIFieldInit("oneKeyAdvance")]
        public CImage oneKeyAdvance_Image;
        [UIFieldInit("oneKeyAdvance")]
        public ButtonEx oneKeyAdvance_ButtonEx;
        [UIFieldInit("scrollView")]
        public UnityEngine.UI.ScrollRect scrollView_ScrollRect;
        [UIFieldInit("scrollView")]
        public SuperScrollView.LoopListView scrollView_LoopListView;
        [UIFieldInit("scrollView")]
        public SimpleRaycast scrollView_SimpleRaycast;
        [UIFieldInit("petIcon")]
        public UnityEngine.UI.RawImage petIcon_RawImage;
        [UIFieldInit("petIcon")]
        public UnityEngine.UI.Button petIcon_Button;
        [UIFieldInit("advanceBtn")]
        public CImage advanceBtn_Image;
        [UIFieldInit("advanceBtn")]
        public ButtonEx advanceBtn_ButtonEx;
        [UIFieldInit("effects")]
        public List<UnityEngine.GameObject> effects;
        [UIFieldInit("mask")]
        public SimpleRaycast mask_SimpleRaycast;
        [UIFieldInit("mask")]
        public ForceStretch mask_ForceStretch;
        [UIFieldInit("CondPets")]
        public UnityEngine.UI.HorizontalLayoutGroup CondPets_HorizontalLayoutGroup;
        [UIFieldInit("CondPets")]
        public UnityEngine.UI.ContentSizeFitter CondPets_ContentSizeFitter;
        [UIFieldInit("CondPets")]
        public ETHotfix.UIControlPool CondPets_UIControlPool;
        [UIFieldInit("PetTypeBgLoder")]
        public ETHotfix.PetTypeBgLoder PetTypeBgLoder;


        const int defaultPetType = 1;
        bool resCondition = false;
        PetInfo currentPetInfo;

        PetViewManager manager;
        PetAdvanceManager advanceManger;
        List<List<int>> consumes = new List<List<int>>();
        List<List<int>> conditon = new List<List<int>>();
        Dictionary<PetType, List<PetAdvanceItemData>> petdatas = new Dictionary<PetType, List<PetAdvanceItemData>>();
        Dictionary<PetAdvanceResources, PetAdvanceItemData> petDic = new Dictionary<PetAdvanceResources, PetAdvanceItemData>();
        public PetType fiterType = PetType.All;
        /// <summary>
        /// 一键进阶字典 键品质，值为能够升阶的宠物id
        /// </summary>
        Dictionary<int, List<List<PetAdvanceResources>>> OneKeyAdvancePetIdxDic = new Dictionary<int, List<List<PetAdvanceResources>>>();
        /// <summary>
        /// 一键进阶的宠物
        /// </summary>
        Dictionary<int, List<PetInfo>> oneKeyAdvancePets = new Dictionary<int, List<PetInfo>>();

        const int LineCount = 5;
        /// <summary>
        /// 一键进阶的起始品质
        /// </summary>
        public const int OneKeyStartRairty = 3;
        /// <summary>
        /// 一键进阶的结束品质
        /// </summary>
        public const int OneKeyEndRairty = 5;
        protected override void OnAwake()
        {
            advanceManger = GameDocument.Instance.PetAdvanceManager;
            for (int i = OneKeyStartRairty; i <= OneKeyEndRairty; i++)
            {
                OneKeyAdvancePetIdxDic.Add(i, new List<List<PetAdvanceResources>>());
                oneKeyAdvancePets.Add(i, new List<PetInfo>());
            }
            manager = GameDocument.Instance.PetViewManager;
            petIcon_Button.onClick.Add(OnClickPetIcon);
            foreach (var it in Toggles)
            {
                it.onValueChanged.Add((s) =>
                {
                    if (s)
                    {
                        PetToggle(it.gameObject.transform.GetSiblingIndex());
                    }
                });
            }
            oneKeyAdvance_ButtonEx.onClick.Add(OnOneKey);
            advanceBtn_ButtonEx.onClick.Add(OnAdvance);
            AdvancedPet_ButtonEx.onClick.Add(OnAdvancePet);

            FrameTask = new DelayFrameTask(50, 2, 1, PrepareTaskData, DoRefreshAllPet);
        }

        /// <summary>
        /// 重置取消进阶
        /// </summary>
        private void RestAdvance()
        {
            manager.currentSetting.CleaAdvance();
            SetPetAdvanceInfo();
            RefreshAllView(false);
        }

        private void OnAdvancePet()
        {
            RestAdvance();
        }
        private void OnAdvance()
        {
            var ui = GameDocument.Instance.UIManager.ShowUI<PetAdvanceInfoView>();
            ui.SendMessageAction = OnSendMessage;
            ui.Init(currentPetInfo, resCondition);
        }

        private void OnSendMessage()
        {
            mask_SimpleRaycast.gameObject.SetActive(true);
        }

        private void OnOneKey()
        {
            var ui = GameDocument.Instance.UIManager.ShowUI<PetOneKeyAdvanceView>();
            ui.SendMessageAction = OnSendMessage;
            ui.SetInfo(OneKeyAdvancePetIdxDic);
        }

        void PetToggle(int index)
        {
            fiterType = (PetType)index;
            RefreshAllView();
        }

        private void UpdateCondtion()
        {
            conditon.Clear();
            if (consumes != null)
            {
                for (int i = 0; i < consumes.Count; i++)
                {
                    if (manager.currentSetting.PetAdvance.AdvanceResourcesList[i].IsEmpty)
                    {
                        conditon.Add(consumes[i]);
                    }
                }
            }
        }

        private void SetPetAdvanceInfo()
        {
            currentPetInfo = manager.FindPetInfoByIdx(manager.currentSetting.PetAdvance.AdvancedPetId);
            if (currentPetInfo != null)
            {
                consumes = PetTools.GetPetUpConsume(PetUpType.rarity, currentPetInfo);
            }
            else
            {
                consumes = null;
            }
            UpdateCondtion();
        }
        Dictionary<Vector2Int, bool> CanAdvacneDic = new Dictionary<Vector2Int, bool>();


        public void RefreshData()
        {
            var dic = advanceManger.GetAdvanceSoulItems();
            for (int i = (int)PetType.All; i <= (int)PetType.Hell; i++)
            {
                PetType petType = (PetType)i;
                if (!petdatas.ContainsKey(petType))
                {
                    petdatas.Add(petType, new List<PetAdvanceItemData>());
                }
                else
                {
                    petdatas[petType].Clear();
                }
                var idList = dic[petType];
                foreach (var itemId in idList)
                {
                    var key = new PetAdvanceResources(itemId);
                    if (!petDic.ContainsKey(key))//复用对象
                    {
                        PetAdvanceItemData data = new PetAdvanceItemData(itemId, conditon);
                        petDic.Add(data.PetResources, data);
                    }
                    petdatas[petType].Add(petDic[key]);
                }
            }
            //System.Diagnostics.Stopwatch stopwatch = new System.Diagnostics.Stopwatch();
            //stopwatch.Start();
            //PetAdvanceUtil.ResetTimeCoplexity();
            CanAdvacneDic.Clear();

            var sortList = manager.PetLvlSortList.OrderByDescending((it) =>
            {
                var petInfo = it.GetPetInfo();
                bool canAdvance = PetAdvanceUtil.GetCanAdvance(petInfo, CanAdvacneDic);
                return SortUtils.GetPetAdvanceWeight(petInfo, canAdvance);
            });
            //stopwatch.Stop();
            //Debug.Log($"查找进化条件时间所需时间:{stopwatch.ElapsedMilliseconds}ms");
            //Debug.Log($"查找进化条件时间复杂度：{PetAdvanceUtil.TimeComplexity}");
            foreach (var it in sortList)
            {
                PetInfo petInfo = it.GetPetInfo();
                if ((petInfo.Rarity >= GameDocument.Instance.GameConfig.petadvancerarity[0] && petInfo.Rarity <= GameDocument.Instance.GameConfig.petadvancerarity[1]))
                {
                    var key = new PetAdvanceResources(petInfo.InsId);
                    if (!petDic.ContainsKey(key))//复用对象
                    {
                        PetAdvanceItemData data = new PetAdvanceItemData(it.insId, conditon);
                        petDic.Add(data.PetResources, data);
                    }
                    petdatas[it.PetType].Add(petDic[key]);
                    petdatas[PetType.All].Add(petDic[key]);
                }
            }
            //Stopwatch stopwatch = new Stopwatch();
            //stopwatch.Start();
            SetOneKeyDic();
            //stopwatch.Stop();
            //Debug.LogError($"SetOneKeyDic=>{stopwatch.ElapsedMilliseconds} ms");
        }
        List<PetAdvanceResources> tipPets = new List<PetAdvanceResources>();
        private void OnChoes(AdvanceCondItem item)
        {
            var resources = item.petAdvanceRes;
            tipPets.Clear();
            if (resources.IsEmpty)
            {//自动提示满足条件的宠物

                var orderedEnumerable = item.MeetConditonPets.OrderByDescending(s =>
                 {
                     if (!s.IsPet)
                     {
                         int petType = GameDocument.Instance.PetAdvanceManager.GetAdvancedSoulCondtion(s.ItemId).y;
                         if (petType == 0)
                             return 0;
                         return 2;
                     }
                     return 1;
                 });
                foreach (var it in orderedEnumerable)
                {
                    if (manager.currentSetting.PetAdvance.AdvancedPetId == it.PetId || manager.currentSetting.PetAdvance.AdvanceResourcesList.Contains(it))
                        continue;
                    tipPets.Add(it);//自动提示
                }
                PetAdvanceResources findResources = tipPets.Count > 0 ? tipPets[0] : null;
                if (findResources != null && !findResources.IsEmpty)
                {
                    var index = petdatas[fiterType].FindIndexEx(s =>
                    {
                        return s.PetResources == findResources;
                    });
                    MoveToIndex(index);
                }
                EventManager.Dispatch(HotfixEventId.TipAdvanceMatrialsPet, tipPets);
            }
            else
            {//取消选中
                manager.currentSetting.PetAdvance.RemoveResByIndex(item.Index);
                SetPetAdvanceInfo();
                RefreshAllView(false);
            }
        }

        private void OnClickPetIcon()
        {
            petIcon_RawImage.UIModelUseSkill();
            PlayPetVoice();
        }

        private void Manager_RemovePetAction(List<PetInfo> obj)
        {
            foreach (var it in obj)
            {
                var key = new PetAdvanceResources(it.InsId);
                if (petDic.ContainsKey(key))
                {
                    petDic.Remove(key);
                }
            }
        }

        private void InitShow()
        {
            mask_SimpleRaycast.gameObject.SetActive(false);
            Toggles[0].isOn = true;
            SetTogglesChoes((int)PetType.All);
            SetPetAdvanceInfo();
            RefreshData();
            RefreshAllView();
            MoveToSelect();
        }
        void SetTogglesChoes(int index)
        {
            foreach (var it in Toggles)
            {
                it.isOn = index == it.gameObject.transform.GetSiblingIndex();
            }
        }
        protected override void OnShow()
        {
            SetEffect(false);
            advanceManger.OnPetAdvance += Manager_OnPetAdvance;
            manager.RemovePetAction += Manager_RemovePetAction;
            advanceManger.OnPetAdvanceError += Manager_OnPetAdvanceError;
            InitShow();
        }

        private void MoveToSelect()
        {
            currentPetInfo = manager.FindPetInfoByIdx(manager.currentSetting.PetAdvance.AdvancedPetId);
            if (currentPetInfo != null)//打开界面时默认选中了某个宠物，需要移动到选择的宠物上去。
            {
                int index = petdatas[fiterType].FindIndexEx((it) => it.PetResources.PetId == currentPetInfo.InsId);
                if (index > 0)
                {
                    MoveToIndex(index);
                }
            }
        }

        protected override void OnHide()
        {
            advanceManger.OnPetAdvance -= Manager_OnPetAdvance;
            manager.RemovePetAction -= Manager_RemovePetAction;
            advanceManger.OnPetAdvanceError -= Manager_OnPetAdvanceError;
            manager.currentSetting.CleaAdvance();
            if (coroutine != null)
                StopCoroutine(coroutine);
            coroutine = null;
            mask_SimpleRaycast.gameObject.SetActive(false);
            StopPetVoice();
        }


        private void Manager_OnPetAdvance(List<RewardView> rewardViews)
        {
            this.rewardViews = rewardViews;
            PlayAnimation();
        }


        private void Manager_OnPetAdvanceError()
        {
            mask_SimpleRaycast.gameObject.SetActive(false);

            SetPetAdvanceInfo();
            RefreshData();
            RefreshAllView();
        }
        /// <summary>
        /// 包含列表
        /// </summary>
        void RefreshAllView(bool needUpdateList = true)
        {
            Debug.Log("RefreshAllView");
            if (needUpdateList)
            {
                scrollView_LoopListView.UpdateList<PetAdvanceItemData, PetAdvanceItem>(this, petdatas[fiterType], (it) =>
                {
                    it.SelectAction = OnSelect;
                    it.ReduceItemAction = OnReduceItem;
                });
            }
            else
            {
                scrollView_LoopListView.RefreshAllShownItem();
            }
            RefreshViewNotList();
        }

        private void OnReduceItem(PetAdvanceResources obj)
        {
            manager.currentSetting.PetAdvance.RemoveRes(obj);
            UpdateView(true);
        }

        /// <summary>
        /// 刷新view不包含列表
        /// </summary>
        private void RefreshViewNotList()
        {
            bool hasAdvancedPet = manager.currentSetting.PetAdvance.IsInit;
            resCondition = true;
            if (hasAdvancedPet)
            {

                if (currentPetInfo != null)
                {
                    petIcon_RawImage.gameObject.SetActive(true);
                    petIcon_RawImage.ShowUIModel(currentPetInfo.PetConfig.petid, currentPetInfo.EvolveLv);
                    name.text = currentPetInfo.Name;
                    CommonTools.SetNotCornerPetType(typeIcon_Image, currentPetInfo.PetType);
                    AdvancedPet_CommPetItem.SetPet(currentPetInfo);
                    PetTypeBgLoder.SetPetType(currentPetInfo.PetType);
                    int index = 0;
                    CondPets_UIControlPool.UpdateList<List<int>, AdvanceCondItem>(consumes, (s) =>
                    {
                        s.SetPet(manager.currentSetting.PetAdvance.AdvanceResourcesList[index], OnChoes);
                        if (manager.currentSetting.PetAdvance.AdvanceResourcesList[index].IsEmpty)
                            resCondition = false;
                        index++;
                    });
                }
            }
            else
            {
                PetTypeBgLoder.SetPetType(defaultPetType);
            }
            petIcon_RawImage.gameObject.SetActive(currentPetInfo != null);

            advanceBtn_ButtonEx.gameObject.SetActive(hasAdvancedPet);

            if (currentPetInfo != null)
            {
                advanceBtn_ButtonEx.interactable = true;
            }
            else
            {
                advanceBtn_ButtonEx.interactable = false;
            }

        }

        Dictionary<int, int> itemNumberDic = new Dictionary<int, int>();

        private int GetOneKeyPets(int rarity)
        {
            List<PetInfo> advancePets = oneKeyAdvancePets[rarity];
            List<List<PetAdvanceResources>> onkeyPets = OneKeyAdvancePetIdxDic[rarity];
            Dictionary<int, int> hasChoesItem = new Dictionary<int, int>();

            List<PetAdvanceResources> hasChoes = new List<PetAdvanceResources>();
            List<int> itemIds = new List<int>();
            HashSet<string> allChoes = new HashSet<string>();
            int maxNumber = GameDocument.Instance.GameConfig.maxpetadvancenum;
            for (int n = 0; n < advancePets.Count; n++)
            {
                PetInfo petInfo = advancePets[n];
                if (!petInfo.petProto.CanUse())
                    continue;
                var consumes = PetTools.GetPetUpConsume(PetUpType.rarity, petInfo);
                hasChoes.Clear();
                int consumeCount = consumes.Count;
                itemIds.Clear();
                var hasChoesItems = PetAdvanceUtil.AddItemConsume(false, hasChoes, consumes, itemNumberDic);//先加入固定的品质物品
                itemIds.AddRange(hasChoesItems);
                var hasChoseNum = hasChoesItems.Count;
                if (hasChoseNum < consumeCount)
                {
                    for (int j = 0; j < consumeCount; j++)
                    {
                        if (hasChoes[j] != null)
                            continue;
                        var consume = consumes[j];
                        var key = new RarityUpCondition(consume);

                        var list = PetAdvanceUtil.GetMaterialPetsInfosByCondition(key);
                        if ((rarity == 5) && (key.Type == (int)RarityUpConditionType.FixedRarity) && key.P1 == 3)//5升6时规则：取3品卡最少的作为进阶材料
                        {
                            list = list.OrderBy(s => GetSamePetIdNumber(s, 3)).ToList();
                        }
                        int listCount = list.Count;
                        for (int i = 0; i < listCount; i++)
                        {
                            var it = list[i];
                            if (!it.petProto.CanUse())
                                continue;
                            if (allChoes.Contains(it.InsId))
                            {
                                continue;
                            }
                            var petChoes = new PetAdvanceResources(it.InsId);
                            if ((!hasChoes.Contains(petChoes)) && (it != petInfo))
                            {
                                hasChoes[j] = petChoes;
                                hasChoseNum++;
                                break;
                            }
                        }
                    }
                }
                if (consumeCount > hasChoseNum)//还未找全时，尝试使用通用物品进阶
                {
                    var list = PetAdvanceUtil.AddItemConsume(true, hasChoes, consumes, itemNumberDic);
                    itemIds.AddRange(list);
                    hasChoseNum += list.Count;//先加入固定的品质物品
                }
                if (consumeCount == hasChoseNum)//找到一个合适的组合
                {
                    foreach (var resources in hasChoes)
                    {
                        if (resources.IsPet)
                        {
                            var pet = GameDocument.Instance.PetViewManager.FindPetInfoByIdx(resources.PetId);
                            advancePets.Remove(pet);
                        }
                    }
                    advancePets.Remove(petInfo);

                    List<PetAdvanceResources> list = new List<PetAdvanceResources> { new PetAdvanceResources(petInfo.InsId) };
                    for (int i = 0; i < consumeCount; i++)
                    {
                        var ressources = hasChoes[i];
                        list.Add(ressources);
                        allChoes.Add(ressources.PetId);
                    }
                    onkeyPets.Add(list);
                    if (onkeyPets.Count >= maxNumber)
                    {
                        return onkeyPets.Count;
                    }
                    allChoes.Add(petInfo.InsId);

                    n = 0;
                }
                else
                { //策略失败时，回退之前的物品
                    foreach (var item in itemIds)
                    {
                        if (itemNumberDic.ContainsKey(item))
                        {
                            itemNumberDic[item]--;
                        }
                    }
                }
            }
            return onkeyPets.Count;
        }
        Dictionary<Vector2Int, int> SamePetNumberDic = new Dictionary<Vector2Int, int>();

        private int GetSamePetIdNumber(PetInfo s, int rairty)
        {
            int petId = s.Id;
            int petType = s.PetType;
            Vector2Int key = new Vector2Int(petId, petType);
            if (SamePetNumberDic.ContainsKey(key))
            {
                return SamePetNumberDic[key];
            }
            else
            {
                var num = manager.PetQualityTypeDic[petType].Where(it =>
                 {
                     var pet = it.GetPetInfo();
                     return pet.Id == petId && pet.Rarity == rairty;
                 }).Count();
                SamePetNumberDic.Add(key, num);
                return num;
            }
        }
        public void SetOneKeyDic()
        {
            oneKeyAdvance_ButtonEx.interactable = false;
            StartFrameTask();

        }
        private void MoveToIndex(int index)
        {
            if (index >= 0)
            {
                scrollView_LoopListView.MovePanelToItemIndex(index / LineCount, 0);
            }
        }

        private void UpdateView(bool needJump = false)
        {
            SetPetAdvanceInfo();
            RefreshViewNotList();
            scrollView_LoopListView.RefreshAllShownItem();
            if (needJump)
            {
                var index = petdatas[fiterType].FindIndexEx(s => manager.currentSetting.PetAdvance.IfMaterials(s.PetResources));
                MoveToIndex(index);
            }
        }

        private void OnSelect(PetAdvanceResources petAdvance)
        {
            var code = manager.currentSetting.PetAdvance.TryPushRes(petAdvance);
            switch (code)
            {
                case AdvanceCode.UnknownError:
                    Debug.LogError("未知错误");
                    break;
                case AdvanceCode.Success:
                    UpdateView(true);
                    break;
                case AdvanceCode.PetRariryLowError:
                    TipsView.ShowTipsView(GameDocument.Instance.StrLib[1448]);
                    break;
                case AdvanceCode.PetNotCondCfgError:
                    break;
                case AdvanceCode.UpLvlWarning:
                    MessageBox.Invoke(GameDocument.Instance.StrLib[333], GameDocument.Instance.StrLib[1669], MessageBox.MessageBoxStyleFlag.BTN_CANCEL | MessageBox.MessageBoxStyleFlag.BTN_OK, (it) =>
                    {
                        if (it == MessageBox.MessageBoxStyleFlag.BTN_OK)
                        {
                            manager.currentSetting.PetAdvance.PushRes(petAdvance);
                            UpdateView(true);
                        }
                    });
                    break;
                case AdvanceCode.HightLvlWarning:
                    MessageBox.Invoke(GameDocument.Instance.StrLib[333], string.Format(GameDocument.Instance.StrLib[1668], GameDocument.Instance.GameConfig.petasawakereslvlgettip), MessageBox.MessageBoxStyleFlag.BTN_CANCEL | MessageBox.MessageBoxStyleFlag.BTN_OK, (it) =>
                    {
                        if (it == MessageBox.MessageBoxStyleFlag.BTN_OK)
                        {
                            manager.currentSetting.PetAdvance.PushRes(petAdvance);
                            UpdateView(true);
                        }
                    });
                    break;
                case AdvanceCode.PetCoreWarning:
                    MessageBox.Invoke(GameDocument.Instance.StrLib[333], GameDocument.Instance.StrLib[8951], MessageBox.MessageBoxStyleFlag.BTN_CANCEL | MessageBox.MessageBoxStyleFlag.BTN_OK, (it) =>
                    {
                        if (it == MessageBox.MessageBoxStyleFlag.BTN_OK)
                        {
                            manager.currentSetting.PetAdvance.PushRes(petAdvance);
                            UpdateView(true);
                        }
                    });
                    break;

                case AdvanceCode.PetLockError:
                case AdvanceCode.PetCountIsFull:
                    break;
                case AdvanceCode.InChange:
                    break;
                default:
                    break;
            }

        }



        Coroutine coroutine;
        private void PlayAnimation()
        {
            mask_SimpleRaycast.gameObject.SetActive(true);
            if (coroutine != null)
                StopCoroutine(coroutine);
            coroutine = StartCoroutine(WatiforPlayEffect());
        }
        List<RewardView> rewardViews;
        float effectTime = 1.1f;
        IEnumerator WatiforPlayEffect()
        {
            SetEffect(false);
            yield return new WaitForSeconds(0.02f);
            SetEffect(true);

            SetPetAdvanceInfo();
            RefreshData();
            RefreshAllView();

            CommGetView.Invoke(PetTools.OrderPetLeaveList(rewardViews));
            yield return new WaitForSeconds(1.8f);
            SetEffect(false);

            //屏蔽操作
            mask_SimpleRaycast.gameObject.SetActive(false);
        }

        public void SetEffect(bool enable)
        {
            foreach (var it in effects)
                it.SetActive(enable);
        }





        #region 音效
        private AudioSource _audioSource;

        public HashSet<EnumHeedCallTypeFlag> CanHeedtype => new HashSet<EnumHeedCallTypeFlag>() { EnumHeedCallTypeFlag.PetAdvancedBtn };

        public IPointerClickHandler InterableUI => advanceBtn_ButtonEx;

        private void PlayPetVoice()
        {
            manager.PlayPetUIAudio(currentPetInfo.Id);
        }
        private void StopPetVoice()
        {
            manager.StopPetUIAudio();
        }


        #endregion

        internal void RevertUI()
        {
            currentPetInfo = manager.FindPetInfoByIdx(manager.currentSetting.PetAdvance.AdvancedPetId);
            if (currentPetInfo == null)
            {
                RestAdvance();
            }
            else
            {
                foreach (var item in manager.currentSetting.PetAdvance.AdvanceResourcesList)
                {
                    if (item != null && !manager.PetDataInfoDic.ContainsKey(item.PetId))
                    {
                        RestAdvance();
                        break;
                    }
                }
            }
            InitShow();
        }

        public bool CanHeedCall(EnumHeedCallTypeFlag heedCallType)
        {
            if (heedCallType == EnumHeedCallTypeFlag.PetAdvancedBtn)
            {
                return advanceBtn_ButtonEx.interactable;
            }
            return false;
        }

        public void OnUpdate()
        {
            FrameTask?.UpdateTask();
        }
        private void DoRefreshAllPet(int index)
        {
            oneKeyAdvancePet += GetOneKeyPets(index);
            oneKeyAdvance_ButtonEx.interactable = oneKeyAdvancePet > 0;
        }
        DelayFrameTask FrameTask;

        public void StartFrameTask()
        {
            FrameTask.StartTask(manager.PetQualitySortList.Count);
        }
        int oneKeyAdvancePet = 0;
        Vector2Int PrepareTaskData()
        {
            foreach (var item in OneKeyAdvancePetIdxDic)
            {
                item.Value.Clear();
            }
            foreach (var item in oneKeyAdvancePets)
            {
                item.Value.Clear();
            }
            SamePetNumberDic.Clear();
            foreach (var it in manager.PetQualitySortList)
            {
                PetInfo petInfo = it.GetPetInfo();
                int rarity = petInfo.Rarity;
                if (petInfo.PetConfig.maxrarity > rarity && oneKeyAdvancePets.ContainsKey(rarity))
                {
                    oneKeyAdvancePets[rarity].Add(petInfo);
                }
            }
            for (int i = OneKeyStartRairty; i <= OneKeyEndRairty; i++)
            {
                if (i == 4)//4-》5规则为先找背包里有相同5的
                {
                    oneKeyAdvancePets[i] = oneKeyAdvancePets[i].OrderByDescending(s =>
                    {
                        return GetSamePetIdNumber(s, 4 + 1);
                    }).ToList();
                }
            }
            oneKeyAdvancePet = 0;
            itemNumberDic.Clear();
            return new Vector2Int(OneKeyStartRairty, OneKeyEndRairty + 1);
        }
    }
}