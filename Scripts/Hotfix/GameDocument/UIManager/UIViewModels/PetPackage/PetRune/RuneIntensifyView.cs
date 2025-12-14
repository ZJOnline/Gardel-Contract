using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using ETModel;
using Excel;
using ETHotfix.GameManager;
using ETHotfix.Proto;
using GameClass;
using System.Linq;
using ETHotfix.PetUtils;
using System;
using Google.Protobuf.Collections;

namespace ETHotfix
{
    /// <summary>
    /// 符文强化
    /// </summary>
    [UIViewModel("RuneIntensifyView", EnumUIType.Window)]
    public partial class RuneIntensifyView : UIViewModelBase
    {

        private RuneManager manager;
        private StrLib strLib;
        private List<RuneGridData> runeItems;
        private List<RuneGridData> currentRuneItems;
        private ETHotfix.Proto.Rune rune;
        private int addExp;
        private int exp;
        private int addRuneExp;
        private int upLvl;
        private List<RuneGridData> selectRuneList;
        List<PetRuneExp> petRuneExp;
        Rune cacheRune = new Rune();
        public int minCount = 30;
        public int groupCount = 6;
        public System.Action<List<RuneGridData>> playEffectAction;
        public static System.Action CloseViewAction;
        Dictionary<int, int> runeExpCountDic = new Dictionary<int, int>();
        int runeMaxLvl;
        bool isShowMatrials = true;
        protected override void OnAwake()
        {
            manager = GameDocument.Instance.RuneManager;
            strLib = GameDocument.Instance.StrLib;
            runeItems = new List<RuneGridData>();
            petRuneExp = new List<PetRuneExp>();
            selectRuneList = new List<RuneGridData>();

            close.onClick.Add(() => { this.Hide(); });
            intensifyBtn_ButtonEx.onClick.Add(ClickIntensify);
            oneKeyBtn_ButtonEx.onClick.Add(OneKeyAddRune);

            MatrialsToggle_SimpleToggle.ChoesIt();

            RairtyToggleGroup_RairtyToggleGroup.CommonInit();
            RairtyToggleGroup_RairtyToggleGroup.ChoesChange += RairtyToggleGroup_ChoesChange;
            MatrialsToggle_SimpleToggle.ChoesAction += OnChoesMatrials;
        }


        private void OnChoesMatrials(object arg1, bool arg2)
        {
            isShowMatrials = arg2;
            UpdateRuneList();
        }

        private void RairtyToggleGroup_ChoesChange()
        {
            UpdateRuneList();
        }
        protected override void OnShow()
        {
            intensifyProperty_LocalizationText.gameObject.SetActive(false);
            manager.OnPetRuneInfoLvlUp += RuneLvlUp;

            Init();
        }


        protected override void OnHide()
        {
            if (isPlayingEffect)
            {
                ShowAwardAndRuneLvlUpTipView();
            }
            CloseViewAction?.Invoke();
            manager.OnPetRuneInfoLvlUp -= RuneLvlUp;
            StopRuneLvlUpEffect();
            CleanData();
            needShowAward.Clear();
        }
        private void Init()
        {
            if (runeScrollItem_LoopListView.IsInited)
                runeScrollItem_LoopListView.MovePanelToItemIndex(0, 0);
        }
        void ClickIntensify()
        {

            StopRuneLvlUpEffect();
            if (rune.CanBlessUp())
            {
                GameDocument.Instance.UIManager.ShowUI<RuneBlessLvlUpView>().InitRuneInfo(rune);
                Hide();
                return;
            }
            if (rune.RuneLvl >= runeMaxLvl)//等级到达最大后不能再增加经验
            {
                TipsView.ShowTipsView(GameDocument.Instance.StrLib[1034]);
                return;
            }
            if (ResUtil.TryUseResNotShowTip(consume))
            {
                if (selectRuneList.Count > 0)
                {
                    List<string> runeIds = selectRuneList.Where((it) => it.rune != null).Select((it) => it.rune.Id).ToList();

                    var findIt = selectRuneList.FirstOrDefault(s => s.rune != null && s.rune.GetRuneBlessLvl() > 0);
                    if (findIt != null)
                    {
                        //是否使用祝福符文
                        MessageBox.Invoke(GameDocument.Instance.StrLib[333], GameDocument.Instance.StrLib[8882],
                            MessageBox.MessageBoxStyleFlag.BTN_CANCEL | MessageBox.MessageBoxStyleFlag.BTN_OK,
                             (s) =>
                             {
                                 if (s == MessageBox.MessageBoxStyleFlag.BTN_OK)
                                 {
                                     manager.PetRuneIntensify(rune.Id, runeIds, runeExpCountDic);
                                 }
                             });
                    }
                    else
                    {
                        //RuneGridData runeExpItem = selectRuneList.FirstOrDefault((it) => it.rewardView != null);
                        //if (upLvl == rune.RuneLvl || ResUtil.TryUseResNotShowTip(consume))
                        manager.PetRuneIntensify(rune.Id, runeIds, runeExpCountDic);
                    }
                }
                else
                {
                    TipsView.ShowTipsView(strLib[567]);
                }
            }
        }

        float effectTime = 1f;
        Coroutine effectCoutine;
        List<RewardView> needShowAward = new List<RewardView>();
        Rune m_lastRune;
        Rune m_CurrentRune;
        /// <summary>
        /// 符文强化
        /// </summary>
        /// <param name="runeList"></param>
        /// <param name="capacity"></param>
        public void RuneLvlUp(Rune lastRune, RepeatedField<RuneExp> runeExps, ETHotfix.Proto.Rune rune)
        {
            m_lastRune = lastRune;
            m_CurrentRune = rune;
            addRuneExp = 0;
            runeExpCountDic.Clear();
            SetPropress();

            needShowAward.Clear();
            foreach (var it in runeExps)
            {
                if (it.Num > 0)
                    needShowAward.Add(new RewardView(RewardTypeEnum.RteItem, it.Id, it.Num));
            }
            effectCoutine = StartCoroutine(RuneLvlUp());

        }
        bool isPlayingEffect = false;

        private void SetPropress()
        {
            expNumber.text = "(" + addExp.ToString() + "/" + exp + ")";
            expProgress.value = addExp / (float)exp;
        }
        private void SetButtonText()
        {
            intensifyText_LocalizationText.text = rune.GetRuneintensifyStr();
        }
        int waitFrame = 2;
        IEnumerator RuneLvlUp()
        {
            AudioManager.PlaySound(8);
            isPlayingEffect = true;
            //播放进度条动画
            int currentLvl = rune.RuneLvl;
            PetRuneInfo petRuneInfo = manager.PetRuneInfo.FirstOrDefault((it) => it.rune.Id == rune.Id);
            //没升满一级
            if (currentLvl == petRuneInfo.rune.RuneLvl)
            {
                maxImg_Image.gameObject.SetActive(false);
                addExp = rune.RuneExp;
                SetPropress();
                yield return waitFrame * 5;
                addExp = petRuneInfo.rune.RuneExp;
                SetPropress();
            }
            else //越级动画
            {
                RuneIntensifyItem.PlayLvlChangeEffect();
                maxImg_Image.gameObject.SetActive(true);
                for (int i = 0; i < petRuneExp.Count; i++)
                {
                    if (petRuneExp[i].runelvl == petRuneInfo.rune.RuneLvl)
                    {
                        exp = petRuneExp[i].nextlvlexp;
                        if (petRuneExp[i].runelvl >= runeMaxLvl)
                        {
                            break;
                        }
                        if (petRuneInfo.rune.RuneExp < exp)
                        {//经验没满不显示满级经验底
                            maxImg_Image.gameObject.SetActive(false);
                        }
                        for (int j = 0; j <= 10; j++)
                        {
                            addExp = exp * j / 10;
                            if (addExp >= petRuneInfo.rune.RuneExp)
                            {
                                addExp = petRuneInfo.rune.RuneExp;
                                SetPropress();
                                break;
                            }
                            SetPropress();
                            yield return waitFrame;
                        }
                        break;
                    }
                    if (petRuneExp[i].runelvl == currentLvl)
                    {
                        exp = petRuneExp[i].nextlvlexp;
                        for (int j = 0; j <= 10; j++)
                        {
                            addExp = exp * j / 10;
                            SetPropress();
                            yield return waitFrame;
                        }
                        currentLvl++;
                    }
                    //符文经验归位
                    addExp = petRuneInfo.rune.RuneExp;
                    RuneIntensifyItem.SetLvl(rune.RuneBookId, currentLvl, petRuneInfo.rune.RuneLvl);
                }
            }
            List<int> indexs = rune.GetIndexAdd(petRuneInfo.rune);
            RuneIntensifyItem.PlayPropertyEffect(indexs);

            RuneIntensifyItem.ShowEffect(true);
            playEffectAction?.Invoke(selectRuneList);
            yield return new WaitForSeconds(effectTime);
            RuneIntensifyItem.ShowEffect(false);
            selectRuneList.Clear();
            if (petRuneInfo != null)
            {
                SetRuneInfo(petRuneInfo.rune);
                RunePackageUpadeList();
            }
            isPlayingEffect = false;
            intensifyProperty_LocalizationText.gameObject.SetActive(false);
            ShowAwardAndRuneLvlUpTipView();
            SetButtonText();

        }
        async void ShowAwardAndRuneLvlUpTipView()
        {
            if (needShowAward.Count > 0)
            {
                CommGetView.Invoke(needShowAward);
                if (m_lastRune.RuneLvl < m_CurrentRune.RuneLvl)
                {
                    await CommonTools.AwaitUIShowAndHide<CommGetView>();
                    GameDocument.Instance.UIManager.ShowUI<RuneLvlUpTipView>().SetInfo(m_lastRune, m_CurrentRune);
                }
            }
            else
            {
                if (m_lastRune.RuneLvl < m_CurrentRune.RuneLvl)
                {
                    GameDocument.Instance.UIManager.ShowUI<RuneLvlUpTipView>().SetInfo(m_lastRune, m_CurrentRune);
                }
            }

        }
        public void StopRuneLvlUpEffect()
        {
            if (isPlayingEffect)
            {
                StopCoroutine(effectCoutine);
                PetRuneInfo petRuneInfo = manager.PetRuneInfo.FirstOrDefault((it) => it.rune.Id == rune.Id);
                if (petRuneInfo != null)
                {
                    SetRuneInfo(petRuneInfo.rune);
                }
                isPlayingEffect = false;
                maxImg_Image.gameObject.SetActive(false);
                RuneIntensifyItem.ShowEffect(false);
                selectRuneList.Clear();
                RunePackageUpadeList();
                isPlayingEffect = false;
                intensifyProperty_LocalizationText.gameObject.SetActive(false);
            }
        }
        private int GetCount()
        {
            int count = Mathf.Max(minCount, currentRuneItems.Count);
            count = count % groupCount == 0 ? count : (1 + count / groupCount) * groupCount;
            //Debug.Log("count=>>" + count);
            return count;
        }
        List<RuneGridData> items = new List<RuneGridData>();
        /// <summary>
        /// 符文背包初始化
        /// </summary>
        /// <param name="runeList"></param>
        /// <param name="capacity"></param>
        private void RunePackageUpadeList()
        {
            List<PetRuneInfo> runeList = manager.PetSortRunes;
            addRuneExp = 0;
            runeItems.Clear();
            items.Clear();
            selectRuneList.Clear();
            foreach (var it in GameDocument.Instance.BagManager.BagItems)
            {
                if (it.ConfigItem.specialtype == 5)
                {
                    items.Add(new RuneGridData(null, new RewardView(RewardTypeEnum.RteItem, it.ConfigItem.id, it.Num)));
                }
            }
            runeItems.AddRange(items.OrderBy((it) => it.rewardView.Quality));
            try
            {
                for (int i = 0; i < runeList.Count; i++)
                {
                    if (runeList[i].rune.Id != rune.Id)
                    {
                        if (runeList[i].rune.RuneLockStatus == 0 && string.IsNullOrEmpty(runeList[i].rune.RunePet))
                        {
                            runeItems.Add(new RuneGridData(runeList[i].rune, null));
                            continue;
                        }
                    }
                }
                UpdateRuneList();

            }
            catch (Exception ex)
            {
                Debug.Log(ex);
            }
        }

        private bool FiltrateRune(RuneGridData s)
        {
            if (s.rewardView != null && isShowMatrials)
            {
                return true;
            }
            if (s.rune != null)
            {
                var rarity = manager.GetPetRuneByIdx(s.rune.Id).petRuneConfig.runerarity;
                if (RairtyToggleGroup_RairtyToggleGroup.HasTargetRairty(rarity))
                {
                    return true;
                }
            }
            return false;
        }

        private void UpdateRuneList()
        {
            currentRuneItems = runeItems.Where(s => FiltrateRune(s)).ToList();
            List<RuneGridData> needRemoveRune = selectRuneList.Where(s => !FiltrateRune(s)).ToList();
            foreach (RuneGridData runeGrid in needRemoveRune)
            {
                if (runeGrid.rewardView != null)
                {
                    runeGrid.selectCount = 0;
                }
                RemoveRuneGrid(runeGrid);

            }
            RefreshExpView();
            int itemCount = currentRuneItems.Count;
            int count = GetCount();
            if (count - currentRuneItems.Count > 0)
            {
                for (int i = currentRuneItems.Count; i < count; i++)
                {
                    currentRuneItems.Add(null);
                }
            }
            NoItemTip.gameObject.SetActive(itemCount <= 0);
            //Debug.Log("runeItem==>>" + runeItem.Count);
            runeScrollItem_LoopListView.UpdateList<RuneGridData, RuneGridItem>(this, currentRuneItems, (item) =>
            {
                item.SelectRuneFunc = SelectRune;
                item.CancleRuneActin = OnCancleRune;
                playEffectAction -= item.HideEffect;
                playEffectAction += item.HideEffect;
            });
        }

        private void RemoveRuneGrid(RuneGridData runeItem)
        {
            if (runeItem.rewardView == null)
            {
                selectRuneList.Remove(runeItem);
            }
            if (runeItem.rune != null)
            {
                PetRuneProperties runeCfg = manager.PetRuneBaseFindId(runeItem.rune.RuneBookId);
                int runerarity = runeCfg.runerarity;
                addRuneExp -= manager.GetRuneUpExp(runeCfg.runetype, runerarity, runeItem.rune.RuneLvl, runeItem.rune.RuneExp);

            }
            else if (runeItem.rewardView != null)
            {
                SetExpCount(runeItem.rewardView.Id, runeItem.selectCount);
            }
        }

        /// <summary>
        ///  减少消耗材料 （符文和经验道具）
        /// </summary>
        /// <param name="runeItem"></param>
        private void OnCancleRune(RuneGridData runeItem)
        {
            GameDocument.Instance.UIManager.GetUIViewModel<RuneBriefView>()?.Hide();
            RemoveRuneGrid(runeItem);

            RefreshExpView();
        }

        private bool AddRuneMaterial(RuneGridData runeItem)
        {
            if (runeItem == null)
            {
                Debug.Log("runItem.runeSave = null");
                return false;
            }
            if (runeItem.rune != null)
            {
                int suitrarity = runeItem.runeCfg.runerarity;

                if (runeItem.selectCount == 0)
                {
                    if (upLvl >= runeMaxLvl)//等级到达最大后不能再增加经验
                    {
                        TipsView.ShowTipsView(GameDocument.Instance.StrLib[1034]);
                        return false;
                    }
                    addRuneExp += manager.GetRuneUpExp(runeItem.runeCfg.runetype, suitrarity, runeItem.rune.RuneLvl, runeItem.rune.RuneExp);
                }
            }
            else if (runeItem.rewardView != null)
            {
                if (upLvl >= runeMaxLvl)//等级到达最大后不能再增加经验
                {
                    TipsView.ShowTipsView(GameDocument.Instance.StrLib[1034]);
                    return false;
                }
                SetExpCount(runeItem.rewardView.Id, (int)Mathf.Clamp(GetExpCount(runeItem.rewardView.Id) + 1, 0, runeItem.rewardView.Num));
            }
            if (!selectRuneList.Contains(runeItem))
            {
                selectRuneList.Add(runeItem);
            }
            return true;
        }
        public int GetExpCount(int id)
        {
            if (runeExpCountDic.ContainsKey(id))
            {
                return runeExpCountDic[id];
            }
            return 0;
        }
        public void SetExpCount(int id, int number)
        {
            if (!runeExpCountDic.ContainsKey(id))
            {
                runeExpCountDic.Add(id, 0);
            }
            runeExpCountDic[id] = number;
        }
        /// <summary>
        /// 添加消耗材料 （符文和经验道具）
        /// </summary>
        /// <param name="runeItem"></param>
        /// <returns></returns>
        private bool SelectRune(RuneGridData runeItem)
        {
            StopRuneLvlUpEffect();
            if (rune.RuneLvl >= runeMaxLvl)
            {
                TipsView.ShowTipsView(GameDocument.Instance.StrLib[1034]);
                return false;
            }
            bool isSuccess = AddRuneMaterial(runeItem);
            if (isSuccess && runeItem.rune != null)
            {
                GameDocument.Instance.UIManager.ShowUI<RuneBriefView>().LoadPackageRuneInfo(runeItem.rune);
            }
            RefreshExpView();
            return isSuccess;
        }

        public int GetExpItemExp()
        {
            int runeExpItemExp = 0;
            foreach (var it in runeExpCountDic)
            {
                runeExpItemExp += manager.GetRuneExpRate(it.Key) * it.Value;
            }
            return runeExpItemExp;
        }
        public void RefreshExpView()
        {
            int addExpCount = 0;
            int runeExpItemExp = GetExpItemExp();
            if (runeExpItemExp + addRuneExp > 0)
            {
                expNumber.text = "(" + addExp + ("+" + (addRuneExp + runeExpItemExp)).SetColorByForamt("#0DDA2A") + "/" + exp + ")";
            }
            else
            {
                expNumber.text = "(" + addExp.ToString() + "/" + exp + ")";
            }
            int upExp = exp;
            addExpCount = addRuneExp + addExp + runeExpItemExp;
            float value = addExpCount / (float)upExp;
            if (value > 1)
            {
                expProgress.value = 0;
                maxImg_Image.gameObject.SetActive(true);
            }
            else
            {
                expProgress.value = value;
                maxImg_Image.gameObject.SetActive(false);
            }
            upLvl = GetWillGetLvl();
            UpdateConsume();
            int intensifyCount = 0;
            if (rune.RuneLvl < upLvl)
            {
                List<int> intensifyLvls = manager.GetRuneIntensifyProperty(rune.RuneBookId);
                for (int i = rune.RuneLvl + 1; i <= upLvl; i++)
                {
                    if (intensifyLvls.Contains(i - 1))
                    {
                        intensifyCount++;
                    }
                }
            }
            intensifyProperty_LocalizationText.text = string.Format(GameDocument.Instance.StrLib[1101], intensifyCount);
            intensifyProperty_LocalizationText.gameObject.SetActive(intensifyCount > 0);
            UpdateRuneProperty();
        }
        /// <summary>
        /// 获取将要强化到的等级
        /// </summary>
        /// <returns></returns>
        public int GetWillGetLvl()
        {
            PetRuneProperties runeCfg = manager.PetRuneBaseFindId(rune.RuneBookId);
            return manager.GetPetRuneLevel(runeCfg.runetype, runeCfg.runerarity, addRuneExp + addExp + GetExpItemExp(), rune.RuneLvl);
        }
        /// <summary>
        /// 计算消耗
        /// </summary>
        public void CaConsume()
        {

        }
        private bool TryAddMaterial(RuneGridData it)
        {
            if (AddRuneMaterial(it))
            {
                it.selectCount++;
                if (GetWillGetLvl() >= nextLvl)
                {
                    return false;
                }
            }
            else
            {
                return false;
            }
            return true;
        }
        int nextLvl;
        /// <summary>
        /// 一键添加
        /// </summary>
        public void OneKeyAddRune()
        {
            StopRuneLvlUpEffect();
            //CleanData();
            int willLvl = GetWillGetLvl();
            if (willLvl >= runeMaxLvl)
            {
                TipsView.ShowTipsView(GameDocument.Instance.StrLib[1034]);
                return;
            }
            nextLvl = willLvl + 1;
            int needAccumExp = manager.GetPetRuneExpCfgByRun(rune.RuneBookId, willLvl).accumexp;
            // 该级符文的累积经验
            int currentExp = manager.GetPetRuneExpCfgByRun(rune.RuneBookId, rune.RuneLvl - 1).accumexp;
            foreach (var it in currentRuneItems)
            {
                if (it != null)
                {
                    if (it.rewardView != null)
                    {
                        if ((it.rewardView.Num - it.selectCount) > 0)
                        {
                            int currentAccumExp = addRuneExp + addExp + GetExpItemExp() + currentExp;
                            int needExp = needAccumExp - currentAccumExp;
                            int count = Mathf.CeilToInt((float)needExp / manager.GetRuneExpRate(it.rewardView.Id));//向上取整
                            int itemCount = (int)Mathf.Clamp(count, 0, it.rewardView.Num - it.selectCount);
                            it.selectCount = itemCount + it.selectCount;
                            SetExpCount(it.rewardView.Id, it.selectCount);
                            if (!selectRuneList.Contains(it))
                            {
                                selectRuneList.Add(it);
                            }
                            if (GetWillGetLvl() >= nextLvl)
                            {
                                break;
                            }
                        }
                    }
                    else
                    {
                        if (it.selectCount > 0)
                            continue;
                        if (!TryAddMaterial(it))
                            break;
                    }
                }
            }
            runeScrollItem_LoopListView.RefreshAllShownItem();
            RefreshExpView();
        }

        private void SetRuneInfo(Rune rune)
        {
            InitRuneIntensufyViewData();
            this.rune = rune.CopyRune();
            upLvl = this.rune.RuneLvl;
            runeMaxLvl = RuneUtils.GetRuneMaxLvl(rune.RuneBookId);
            petRuneExp = manager.GetRuneExps(rune.RuneBookId);
            if (this.rune.RuneLvl >= runeMaxLvl)
            {
                expNumber.text = GameDocument.Instance.StrLib[1246];
                expProgress.value = 1;
            }
            else
            {
                for (int i = 0; i < petRuneExp.Count; i++)
                {
                    if (petRuneExp[i].runelvl == rune.RuneLvl)
                    {
                        exp = petRuneExp[i].nextlvlexp;
                        addExp = rune.RuneExp;
                        expNumber.text = "(" + addExp.ToString() + "/" + exp + ")";
                        expProgress.value = addExp / (float)exp;
                    }
                }
            }
            UpdateConsume();
            UpdateRuneProperty();
        }
        List<int> consume = new List<int>() { 0, 0, 0 };
        private void UpdateConsume()
        {
            consume[2] = 0;
            if (rune.RuneLvl >= runeMaxLvl)
            {
                consumeBar_ConsumeBar.Hide();
            }
            else
            {
                if (rune.RuneLvl > upLvl)
                {//不能升级时，只显示一级的消耗
                    List<int> runeLvlUpConsum = manager.GetRuneLvlUpConsum(rune);
                    if (runeLvlUpConsum.Count > 0)
                    {
                        consume[0] = runeLvlUpConsum[0];
                        consume[1] = runeLvlUpConsum[1];
                        consume[2] = runeLvlUpConsum[2];
                    }
                }
                else if (rune.RuneLvl == upLvl) { }
                else
                {
                    int type = 0;
                    int id = 0;
                    int sum = 0;
                    foreach (PetRuneUpConsume it in manager.PetRuneUpConsumes)
                    {
                        if (it.runeid == rune.RuneBookId)
                        {
                            if (it.consume.Count > 0)
                            {
                                type = it.consume[0];
                                id = it.consume[1];
                                if (it.runelvl >= rune.RuneLvl && it.runelvl < upLvl)
                                {
                                    sum += it.consume[2];
                                }
                            }
                        }
                    }
                    consume[0] = type;
                    consume[1] = id;
                    consume[2] = sum;
                }
                if (consume[2] > 0)//获取消耗符文提供的符石
                {
                    foreach (var select in selectRuneList)
                    {
                        if (select.rune != null)
                        {
                            var it = manager.PetRuneWorthExpByRarity(manager.PetRuneBaseFindId(select.rune.RuneBookId).runerarity, select.rune.RuneLvl);
                            foreach (var s in it.runesale)
                            {
                                if (s[0] == consume[0] && s[1] == consume[1])
                                {
                                    consume[2] = Mathf.Max(0, consume[2] - s[2]);
                                }
                            }
                        }
                    }
                }
                consumeBar_ConsumeBar.SetCfgInfo(consume, true, true);
                consumeBar_ConsumeBar.gameObject.SetActive(consume[2] > 0);
            }
        }

        public void InitRuneInfo(ETHotfix.Proto.Rune rune)
        {
            SetRuneInfo(rune);
            RunePackageUpadeList();
        }
        void UpdateRuneProperty()
        {
            CaCheRune(rune);
            cacheRune.RuneLvl = upLvl;
            RuneIntensifyItem.SetInfo(cacheRune, upLvl, rune.RuneLvl);
            RuneIntensifyItem.SetLvl(rune.RuneBookId, rune.RuneLvl, upLvl);
        }
        void CaCheRune(Rune rune)
        {
            rune.CopyToOtherRune(cacheRune);
        }
        private void InitRuneIntensufyViewData()
        {
            expNumber.text = "0";
            maxImg_Image.gameObject.SetActive(false);
            CleanData();
        }
        private void CleanData()
        {
            foreach (var it in runeItems)
                if (it != null) it.selectCount = 0;
            addRuneExp = 0;
            runeExpCountDic.Clear();
        }
    }

}