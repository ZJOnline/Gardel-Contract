using System;
using UnityEngine;
using UnityEngine.UI;
using ETModel;
using ETHotfix.GameManager;
using ETHotfix.Proto;
using GameClass;
using System.Collections.Generic;
using System.Linq;
using System.Collections;
using GPCommon;
using Excel;
using ExcelModelBase;
using HotfixExcel;

namespace ETHotfix
{
    [UIViewModel("BossTowerView", EnumUIType.Page)]
    public partial class BossTowerView : UIViewModelBase
    {
        BossTowerManager manager_bosstower => GameDocument.Instance.BossTowerManager;
        PetViewManager manager_petview => GameDocument.Instance.PetViewManager;
        /// <summary>
        /// 0默认，1挑战或者扫荡，2购买次数
        /// </summary>
        private int BlueBtnState = 0;

        static readonly string select = "#ffffff";
        static readonly string unselect = "#bf6657";
        static readonly string limitColor = "#ffd9b0";
        private BossTowerInfo _selectedInfo;
        private BossTowerItemView _preSelectInfoItemView;

        private List<int> listShowSkill = new List<int>();
        private BossTowerInfo lastPassInfo;

        //private int normalCount;
        //private int difficuCount;
        private int unbeatCount;
        //private int normalSumCount;
        //private int DifficuSumCount;
        private int UnbeatSumCount;
        //private List<BossTowerBuff> bossTowerBuffs;
        private GPCommon.Timer timer;
        private BossTowerInfo SelectedBossTowerInfo
        {
            set
            {
                _selectedInfo = value;
                SelectBossInfo(_selectedInfo);
                manager_bosstower.CurSelectTowerInfo = value;
            }
            get { return _selectedInfo; }
        }

        protected override void OnAwake()
        {
            CurrencyBar.SetType(MoneyType.Gold);
            CurrencyBar2.SetType(MoneyType.Diamond);
            CurrencyBar3.SetType(MoneyType.Item, null, (int)ItemIDEnum.BossTowerKey);
            BackBtn_ButtonEx.onClick.Add(() => { Hide(); });
            Btn_Blue_ButtonEx.onClick.Add(() =>
            {
                //if ((SelectedBossTowerInfo.passLimit + GameDocument.Instance.PlayerManager.VipAddition.plusboostowertimes - SelectedBossTowerInfo.passCount) > 0)
                //{
                //    if (manager_bosstower.CanSweeps.Contains(_selectedInfo.fightMakeId))
                //    {
                //        manager_bosstower.CsSweepbosstower(_selectedInfo.id, _selectedInfo.fightMakeId);
                //    }
                //    else
                //    {
                //        GameDocument.Instance.UIManager.ShowUI<ReadyFightNewView>().SetData(BattleSubTypeEnum.BsteBossTower, _selectedInfo.fightMakeId, _selectedInfo.id.ToString(), _selectedInfo.fightMakeId.ToString());
                //    }
                //}
                //else
                //{
                //    MessageBox.Invoke(GameDocument.Instance.StrLib[781], GameDocument.Instance.StrLib[782], MessageBox.MessageBoxStyleFlag.BTN_CANCEL | MessageBox.MessageBoxStyleFlag.BTN_OK, (item) =>
                //    {
                //        if (item == MessageBox.MessageBoxStyleFlag.BTN_OK)
                //        {
                //            TargetManager.GoToView(TargetView.Recharge);
                //        }
                //    });
                //}
                switch (BlueBtnState)
                {
                    case 1:
                        {
                            RequestFightORSweep();
                        }
                        break;
                    case 2:
                        {
                            manager_bosstower.CsBuybosstower(_selectedInfo.id, 1, BossTowerBuyType.ITEM);
                        }
                        break;
                    default:
                        break;
                }
            });

            book_Button.onClick.Add(() =>
            {
                GameDocument.Instance.UIManager.ShowUI<BossInfoView>().SetBossInfo(_selectedInfo.fightMakeId);

            });

            VipBuyBtn_ButtonEx.onClick.Add(OnClickVipBuy);

            //CaleTimes();
        }

        private void CaleTimes()
        {
            //var normal = manager_bosstower.NomarlbossTowerInfos.Where(s => GameDocument.Instance.PlayerManager.PlayerLv >= s.UnLevel);
            //normalSumCount = normal.Sum(s => s.passLimit);
            //foreach (var item in normal)
            //{
            //    normalSumCount += GameDocument.Instance.PlayerManager.VipAddition.plusboostowertimes;
            //}
            //normalCount = normalSumCount - normal.Sum(s => s.passCount);

            //var difficu = manager_bosstower.DifficultbossTowerInfos.Where(s => GameDocument.Instance.PlayerManager.PlayerLv >= s.UnLevel);
            //DifficuSumCount = difficu.Sum(s => s.passLimit);
            //foreach (var item in difficu)
            //{
            //    DifficuSumCount += GameDocument.Instance.PlayerManager.VipAddition.plusboostowertimes;
            //}
            //difficuCount = DifficuSumCount - difficu.Sum(s => s.passCount);

            var Unbeat = manager_bosstower.UnbeatablebossTowerInfos.Where(s => GameDocument.Instance.PlayerManager.PlayerLv >= s.UnLevel);
            UnbeatSumCount = Unbeat.Sum(s => s.passLimit);
            foreach (var item in Unbeat)
            {
                UnbeatSumCount += GameDocument.Instance.PlayerManager.VipAddition.plusboostowertimes;
            }
            unbeatCount = UnbeatSumCount - Unbeat.Sum(s => s.passCount);
        }

        private void SetToggleText(Text text, bool isOn, int sumCount, int count)
        {
            var str = $"/{sumCount}".SetColorByForamt(isOn ? select : unselect);
            text.text = $"{count.ColorByCon(count > 0)}{str}";
        }


        private void onValueChanged()
        {
            // SetToggleText(NormalNum, toogle == normalToggle_Toggle, normalSumCount, normalCount);
            // SetToggleText(DifficuNum, toogle == difficultSetToggle_Toggle, DifficuSumCount, difficuCount);
            // SetToggleText(UnbeatNum, toogle == unbeatableSetToggle_Toggle, UnbeatSumCount, unbeatCount);
            List<BossTowerInfo> infos = new List<BossTowerInfo>();
            /*if (normalToggle_Toggle == toogle)
            {
                infos = manager_bosstower.NomarlbossTowerInfos;
                Bg_Image.SetSprite(UISpriteLoader.BossTower._pata_bg_1);
                bossTowerBuffs = manager_bosstower.NomarlbossTowerBuffs;
                manager_bosstower.LastSelectIndex = 0;
            }
            else if (difficultSetToggle_Toggle == toogle)
            {
                infos = manager_bosstower.DifficultbossTowerInfos;
                Bg_Image.SetSprite(UISpriteLoader.BossTower._pata_bg_2);
                bossTowerBuffs = manager_bosstower.DifficultbossTowerBuffs;
                manager_bosstower.LastSelectIndex = 1;
            }
            else */
            infos = manager_bosstower.UnbeatablebossTowerInfos;
            Bg_Image.SetSprite(UISpriteLoader.BossTower_NA._pata_bg_3);
            //bossTowerBuffs = manager_bosstower.UnbeatablebossTowerBuffs;
            manager_bosstower.LastSelectIndex = 2;

            //顶部从层数最高的可扫荡关卡开始显示，之前的关卡沉底
            BossTowerInfo firstPassInfo = infos.FirstOrDefault(s => { return s.isFirst; });//寻找第一个还有首通奖励的关卡
            if (lastPassInfo == null)
            {
                //找层数最高的关卡
                lastPassInfo = infos[0];
                infos.ForEach(i =>
                {
                    if (i.id > lastPassInfo.id)
                        lastPassInfo = i;
                });
            }
            if (firstPassInfo == null)
            {
                //不存在有首通奖励的关卡，说明只剩下最后一关且可扫荡，保留最后一关
                int copyEndIndex = infos.IndexOf(lastPassInfo);
                for (int i = 0; i < copyEndIndex; i++)
                {
                    BossTowerInfo info = infos[0];
                    info.sink = true;
                    infos.RemoveAt(0);
                    int lastPassIndex = infos.IndexOf(lastPassInfo);
                    infos.Insert(++lastPassIndex, info);
                }
                //infos.RemoveRange(0, infos.Count - 1);
            }
            else
            {
                //存在有首通奖励的关卡
                int passCount = infos.IndexOf(firstPassInfo);
                if (passCount > 0)
                {
                    //如果不是第一关，保留其和前一关之后的关卡
                    int copyEndIndex = passCount - 1;
                    for (int i = 0; i < copyEndIndex; i++)
                    {
                        BossTowerInfo info = infos[0];
                        info.sink = true;
                        infos.RemoveAt(0);
                        int lastPassIndex = infos.IndexOf(lastPassInfo);
                        infos.Insert(++lastPassIndex, info);
                    }
                    //infos.RemoveRange(0, passCount - 1);
                }
            }

            if (manager_bosstower.CurSelectTowerInfo == null)
            {
                // SelectedBossTowerInfo = infos.FirstOrDefault(s => s.isFirst);
                SelectedBossTowerInfo = infos[0];
                manager_bosstower.CurSelectTowerInfo = SelectedBossTowerInfo;
            }
            else
            {
                SelectedBossTowerInfo = infos.FirstOrDefault(s => s.id == manager_bosstower.CurSelectTowerInfo.id);
                manager_bosstower.CurSelectTowerInfo = SelectedBossTowerInfo;
                SelectBossInfo(manager_bosstower.CurSelectTowerInfo);
            }

            BoosScrollView_LoopListView.UpdateList<BossTowerInfo, BossTowerItemView>(this, infos, (item) =>
            {
                item.OnClickItem = OnClickItem;
                item.Select(_selectedInfo);
            }, false);
            // int jumpin = infos.IndexOf(SelectedBossTowerInfo);
            // if (SelectedBossTowerInfo.isFirst && jumpin > 0)
            // {
            //     jumpin -= 1;
            // }
            // BoosScrollView_LoopListView.MovePanelToItemIndex(jumpin, 0);
        }
        protected override void OnShow()
        {
            manager_bosstower.OnDataUpdate += BossTowerManager_OnDataUpdate;
            GameDocument.Instance.PlayerManager.OnVipLevelUpdate += OnVipChange;
            BossTowerManager_OnDataUpdate();
            manager_bosstower.OnRequestFightORSweep += RequestFightORSweep;
        }

        private void BossTowerManager_OnDataUpdate()
        {
            //CaleTimes();
            //if (manager_bosstower.LastSelectIndex == 0)
            //{
            //    normalToggle_Toggle.isOn = true;
            //    onValueChanged(normalToggle_Toggle);
            //}
            //else if (manager_bosstower.LastSelectIndex == 1)
            //{
            //    difficultSetToggle_Toggle.isOn = true;
            //    onValueChanged(difficultSetToggle_Toggle);
            //}
            //else
            //{
            //    unbeatableSetToggle_Toggle.isOn = true;
            //    onValueChanged(unbeatableSetToggle_Toggle);
            //}
            //去掉简单和普通难度
            onValueChanged();
            //---------//
            var span = CommonTools.NextRefreshTime - CommonTools.ServerTime;
            timer.TryKill();
            if (span.TotalSeconds > 0)
            {
                ShowTime();
                timer = GPCommon.Timer.Repeat((float)span.TotalSeconds, 1f, ShowTime);
            }

            if (manager_bosstower.UnLockNewBossInfo)
            {
                StartCoroutine(AnimO());
            }
            //DayTimes.text = $"{ColorStringUtil.ColorByCon(manager_bosstower.TodayRemainingTime, manager_bosstower.TodayRemainingTime > 0)}/{GameDocument.Instance.PlayerManager.VipAddition.bosstowerchallengetimes}";
        }

        private void OnVipChange()
        {
            if (SelectedBossTowerInfo != null)
            {
                SelectBossInfo(SelectedBossTowerInfo);
            }
            else
            {
                BossTowerManager_OnDataUpdate();
            }
        }

        private void ShowTime()
        {
            var span = CommonTools.NextRefreshTime - CommonTools.ServerTime;
            if (span.TotalSeconds > 0)
                Time.text = string.Format(GameDocument.Instance.StrLib[585], span.ToString(@"hh\:mm\:ss").SetColor(Color.green));
            else
            {
                timer.TryKill();
            }
        }

        private void OnClickItem(BossTowerItemView item)
        {
            //if (GameDocument.Instance.PlayerManager.PlayerLv < item.bossTowerInfo.UnLevel)
            //{
            //    TipsView.ShowTipsView(string.Format(GameDocument.Instance.StrLib[3001], item.bossTowerInfo.UnLevel));
            //    return;
            //}
            if (SelectedBossTowerInfo == null)
            {
                SelectedBossTowerInfo = item.bossTowerInfo;
                item.Select(SelectedBossTowerInfo);
            }
            if (_preSelectInfoItemView != null && SelectedBossTowerInfo != item.bossTowerInfo)
            {
                SelectedBossTowerInfo = item.bossTowerInfo;
                _preSelectInfoItemView.Select(SelectedBossTowerInfo);
                item.Select(SelectedBossTowerInfo);
            }
            _preSelectInfoItemView = item;
        }

        public void SelectBossInfo(BossTowerInfo info)
        {
            if (info != null)
            {
                CommentController.SetData(CommentTypeEnum.CteBossTower, info.fightMakeId);
                var enemys = GameDocument.Instance.FightConfigManager.GetFightMakeEnemyForUI(info.fightMakeId);
                BoosRawImage.gameObject.SetActive(enemys != null && enemys.Count > 0);
                if (enemys != null && enemys.Count > 0)
                {
                    var boss = enemys.FirstOrDefault(s => s.isBoss == true);
                    if (boss != null)
                    {
                        BoosRawImage.ShowUIModel(boss.spineCfgId, boss.petEvolutionLvl);
                        var config = GameDocument.Instance.PetViewManager.FindPetCfgByBookId(boss.petCfgId);
                        if (config != null)
                        {
                            CommonTools.SetNotCornerPetType(typeIcon_Image, config.pettype);
                        }

                        if (boss.skillList != null)
                        {
                            // 收集该boss可显示的技能
                            listShowSkill.Clear();
                            for(int i = 0, count = boss.skillList.Count; i < count; i++)
                            {
                                if(manager_petview.PetSkillByIdFindId(boss.skillList[i].skillId).showonui==1)
                                {
                                    listShowSkill.Add(boss.skillList[i].skillId);
                                }
                            }

                            for (int i = 0; i < skill1_PetSkillIconItem.Count; i++)
                            {

                                skill1_PetSkillIconItem[i].gameObject.SetActive(i < listShowSkill.Count);
                                if (i < listShowSkill.Count)
                                {
                                    skill1_PetSkillIconItem[i].SetInfo(listShowSkill[i], i, boss.petLevel, boss.petEvolutionLvl);
                                }
                            }
                        }
                    }


                    var buffs = info.enemybuffs; // new List<int>();
                    List<Vector2Int> buffVector2 = new List<Vector2Int>();
                    //foreach (var item in bossTowerBuffs)
                    //{
                    //    buffs.AddRange(item.BuffId.ToList());
                    //}
                    foreach (var it in buffs)
                    {
                        buffVector2.Add(new Vector2Int() { x = it, y = 1 });
                    }
                    var sumFightValue = FightPowerUtils.GetFightMakeSumFight(info.fightMakeId, 1, buffVector2);//总战力
                    BattlePower_Text.text = sumFightValue.ToKMString();
                    if (buffs.Count > 0)
                    {
                        BuffGrid_UIControlPool.UpdateList<int, BossTowerBuffItem>(buffs/*, (item) =>
                         {
                             item.SetImage(buffs);
                         }*/);
                    }
                    BuffGrid_UIControlPool.gameObject.SetActive(buffs.Count > 0);
                    var buffConfig = manager_bosstower.GetBuffDispByFightMakeId(info.fightMakeId);
                    if (buffConfig != null)
                    {
                        BuffDesc.text = GameDocument.Instance.StrLib[buffConfig.desc];
                    }
                    //BuffDesc.gameObject.SetActive(buffConfig != null);
                    BuffDesc.gameObject.SetActive(false);
                }

                List<BossTowerReward> listReward;
                if (info.isFirst)
                {
                    //首次通过显示首通奖励
                    listReward = GameDocument.Instance.FightConfigManager.GetBossTowerRewards(info.fightMakeId, info.towerConfig.unbeatablefirstreward);
                }
                else
                {
                    listReward = GameDocument.Instance.FightConfigManager.GetBossTowerRewards(info.fightMakeId);
                }
                RewardScrollView_LoopListView.UpdateList<BossTowerReward, BossTowerViewRewardItem>(this, listReward);

                //已沉底的关卡不再显示扫荡相关的信息
                Btn_Blue_ButtonEx.gameObject.SetActive(!info.sink);
                GameObject_VIPBuy_ContentSizeFitter.gameObject.SetActiveEx(!info.sink);
                DayTimesContent.gameObject.SetActiveEx(!info.sink);
                PassedImage.enabled = info.sink;
                if (info.sink)
                    return;


                BtnText.text = manager_bosstower.CanSweeps.Contains(info.fightMakeId) ? GameDocument.Instance.StrLib[3029] : GameDocument.Instance.StrLib[608];
                //Btn_Blue_ButtonEx.interactable = (GameDocument.Instance.PlayerManager.PlayerLv >= info.UnLevel && (info.passLimit + GameDocument.Instance.PlayerManager.VipAddition.plusboostowertimes - info.passCount) > 0);
                //按钮状态判断重新处理
                BlueBtnState = 0;
                GameObject_VIPBuy_ContentSizeFitter.gameObject.SetActive(false);
                VipBuyBtn_ButtonEx.gameObject.SetActiveEx(false);
                if (!info.isFirst)
                {
                    int timesPerDay = manager_bosstower.TodayRemainingTime;//每日剩余次数，不包括VIP购买的额外次数
                    int vipBuyTimes = manager_bosstower.TodayVipBuyTime;//vip购买过的次数
                    int vipCanBuyTimes = GameDocument.Instance.PlayerManager.VipAddition.plusboostowertimes - vipBuyTimes;//剩余可购买vip次数
                    int itemBuyTimes = manager_bosstower.TodayItemBuyTime;//道具购买次数（与道具使用次数一致）
                    int todayTotalUseTimes = manager_bosstower.TodayVipUseTime;//vip次数和道具使用次数之和
                    vipCanBuyTimes = vipCanBuyTimes < 0 ? 0 : vipCanBuyTimes;//不得小于0，因使用风暴之钥会额外增加TodayVipBuyTime

                    if (timesPerDay > 0 || vipBuyTimes - todayTotalUseTimes + itemBuyTimes > 0)
                    {
                        //还有挑战次数（免费次数或购买次数）
                        BtnText.gameObject.SetActiveEx(true);
                        consumeBar_ConsumeBar.gameObject.SetActiveEx(false);
                        int showTimes = Math.Max(timesPerDay, vipBuyTimes - todayTotalUseTimes + itemBuyTimes);
                        DayTimes.text = GameDocument.Instance.StrLib[695] + $"{ColorStringUtil.ColorByCon(showTimes, true)}";
                        Btn_Blue_ButtonEx.interactable = true;
                        BlueBtnState = 1;
                    }
                    else
                    {
                        //没有挑战次数，判断是否可购买
                        BtnText.gameObject.SetActiveEx(false);
                        consumeBar_ConsumeBar.gameObject.SetActiveEx(true);
                        consumeBar_ConsumeBar.SetItemInfo((int)ItemIDEnum.BossTowerKey, 1);
                        DayTimes.text = GameDocument.Instance.StrLib[695] + $"{ColorStringUtil.ColorByCon(0, false)}";

                        if (GameDocument.Instance.BagManager.GetItemNumber((int)ItemIDEnum.BossTowerKey) > 0)
                        {
                            //有购买次数的道具
                            Btn_Blue_ButtonEx.interactable = true;
                            BlueBtnState = 2;
                        }
                        else
                        {
                            Btn_Blue_ButtonEx.interactable = false;
                        }


                        //vip购买移动到独立的按钮
                        // if (vipCanBuyTimes > 0)
                        // {
                        //     BtnText.text = GameDocument.Instance.StrLib[71717];
                        //     Btn_Blue_ButtonEx.interactable = true;
                        //     BlueBtnState = 2;
                        // }
                        // else
                        // {
                        //     Btn_Blue_ButtonEx.interactable = false;
                        // }


                        GameObject_VIPBuy_ContentSizeFitter.gameObject.SetActive(true);
                        VipBuyBtn_ButtonEx.gameObject.SetActiveEx(true);
                        VipLevel.text = GameDocument.Instance.PlayerManager.VipLevel.ToString();
                        VipTimes.text = ColorStringUtil.ColorByCon(vipCanBuyTimes, vipCanBuyTimes > 0);
                    }

                    if (vipCanBuyTimes > 0)
                    {
                        //只要有vip可购买次数，可以随时买
                        VipBuyBtn_ButtonEx.interactable = true;
                    }
                    else
                    {
                        VipBuyBtn_ButtonEx.interactable = false;
                    }
                }
                else
                {
                    BtnText.gameObject.SetActiveEx(true);
                    consumeBar_ConsumeBar.gameObject.SetActiveEx(false);
                    //不能扫荡,判断是否解锁
                    var prveInfo = manager_bosstower.UnbeatablebossTowerInfos.FirstOrDefault(s => s.id == info.id - 1);
                    if (prveInfo == null)
                    {
                        DayTimes.text = GameDocument.Instance.StrLib[71718];
                        Btn_Blue_ButtonEx.interactable = true;
                        BlueBtnState = 1;
                    }
                    else if (GameDocument.Instance.PlayerManager.PlayerLv < info.UnLevel)
                    {
                        DayTimes.text = string.Format(GameDocument.Instance.StrLib[3001], info.UnLevel);
                        Btn_Blue_ButtonEx.interactable = false;
                    }
                    else if (!prveInfo.isFirst)
                    {
                        DayTimes.text = GameDocument.Instance.StrLib[71718];
                        Btn_Blue_ButtonEx.interactable = true;
                        BlueBtnState = 1;
                    }
                    else
                    {
                        DayTimes.text = GameDocument.Instance.StrLib[71719];
                        Btn_Blue_ButtonEx.interactable = false;
                    }
                }
                // Image_redpoint.gameObject.SetActive(BlueBtnState == 1 || (BlueBtnState == 2 && !manager_bosstower.VipRedPoint.Contains(info.id)));
            }
        }

        protected override void OnHide()
        {
            manager_bosstower.OnDataUpdate -= BossTowerManager_OnDataUpdate;
            GameDocument.Instance.PlayerManager.OnVipLevelUpdate -= OnVipChange;
            timer.TryKill();
            StopAllCoroutines();
            manager_bosstower.OnRequestFightORSweep -= RequestFightORSweep;
        }

        public IEnumerator AnimO()
        {
            manager_bosstower.UnLockNewBossInfo = false;
            var teffect = CreateUIEffect(UIEffectloader.ui_jsnewboss_01, gameObject.transform);
            yield return new WaitForSeconds(1.5f);
            ReleaseUIEffect(teffect);
        }

        private void OnClickVipBuy()
        {
            //var buyConfigs = GameDocument.Instance.GameConfig.bosstower_buy;
            List<List<int>> costlist = new List<List<int>>();
            int canBuyTimes = GameDocument.Instance.PlayerManager.VipAddition.plusboostowertimes - manager_bosstower.TodayVipBuyTime;//剩余可购买vip次数
            for (int i = 0; i < canBuyTimes; ++i)
            {
                var consume = GameDocument.Instance.ExcelLoader.GetExcelData<BossTowerBuyTimeConsume>()["id"][manager_bosstower.TodayVipBuyTime + 1 + i].consume;
                costlist.Add(consume);
            }
            DiffCostInfo _diffinfo = new DiffCostInfo(GameDocument.Instance.StrLib[333], costlist);
            BuyMessageBox.Invoke_DiffCost(_diffinfo, MessageBox.MessageBoxStyleFlag.BTN_OK, (style, times) =>
            {
                if (style == MessageBox.MessageBoxStyleFlag.BTN_OK)
                {
                    manager_bosstower.CsBuybosstower(_selectedInfo.id, times, BossTowerBuyType.VIP);
                }
            });
        }

        private void RequestFightORSweep()
        {
            if (!_selectedInfo.isFirst && (manager_bosstower.TodayRemainingTime <= 0 && manager_bosstower.TodayVipBuyTime - manager_bosstower.TodayVipUseTime + manager_bosstower.TodayItemBuyTime <= 0))
            {
                TipsView.ShowTipsView(GameDocument.Instance.StrLib[1000581]);
                return;
            }
            if (manager_bosstower.CanSweeps.Contains(_selectedInfo.fightMakeId))
            {
                manager_bosstower.CsSweepbosstower(_selectedInfo.id, _selectedInfo.fightMakeId);

            }
            else
            {
                GameDocument.Instance.UIManager.ShowUI<ReadyFightNewView>().SetData(BattleSubTypeEnum.BsteBossTower, _selectedInfo.fightMakeId, _selectedInfo.id.ToString(), _selectedInfo.fightMakeId.ToString());
            }
        }

    }
}
