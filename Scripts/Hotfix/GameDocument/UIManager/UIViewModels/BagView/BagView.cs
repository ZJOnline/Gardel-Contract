using ETHotfix;
using GameClass;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using ETModel;
using ETHotfix.GameManager;
using System;
using GPCommon;
using System.Linq;
using ETHotfix.Proto;

namespace ETHotfix
{
    [UIViewModel("BagView", EnumUIType.Page)]
    public partial class BagView : UIViewModelBase
    {
        private readonly static string TimeRemainFormat = "{0}:{1}:{2}";
        private readonly static string TimeRemainFormat2 = "{0}:{1}";
        private readonly static string TimeRemainFormat3 = "{0}";
        private List<BagItem> Baglist;

        private BagItem _selectedBagItem;

        private BagViewItem _preSelectBagViewView;
        private long Num;
        public override CommonTools.BroadcastType broadcastType => base.broadcastType | CommonTools.BroadcastType.EMS_ItemBag;
        private BagItem SelectedBagItem
        {
            set
            {
                _selectedBagItem = value;
                SelectItem(_selectedBagItem);
                OnSelectItemChanged?.Invoke(_selectedBagItem);
            }
            get { return _selectedBagItem; }
        }

        public event Action<BagItem> OnSelectItemChanged;

        protected override void OnAwake()
        {
            BackBtn_ButtonEx.onClick.Add(() =>
            {
                Hide();
            });
            Title.text = GameDocument.Instance.StrLib[400];
            CurrencyBar.SetType(GameManager.MoneyType.Gold);
            CurrencyBar1.SetType(GameManager.MoneyType.Diamond);
            Baglist = new List<BagItem>();

            Buttonjian_RepeatedButton.onClick.Add(() =>
            {
                long.TryParse(InputField_InputField.text, out Num);
                if (Num > 1)
                {
                    Num--;
                    InputField_InputField.text = Num.ToString();
                }

            });
            Buttonjia_RepeatedButton.onClick.Add(() =>
            {
                if (_selectedBagItem != null)
                {
                    long.TryParse(InputField_InputField.text, out Num);
                    var maxNum = _selectedBagItem.ConfigItem.specialtype == 8 ? GameDocument.Instance.BagManager.GetItemUseChance(_selectedBagItem.ConfigItem.id) : _selectedBagItem.Num;
                    if (Num >= 0 && Num < maxNum)
                    {
                        Num++;
                        InputField_InputField.text = Num.ToString();
                    }
                    else
                    {
                        TipsView.ShowTipsView(GameDocument.Instance.StrLib[167]);
                    }
                }

            });

            InputField_InputField.onValueChanged.Add((s) =>
            {
                if (long.TryParse(s, out Num))
                {
                    SetUseTips();
                }
                else
                {
                    InputField_InputField.text = 1.ToString();
                }

            });

            UseButton_ButtonEx.onClick.Add(() =>
            {
                int num = 0;
                if (int.TryParse(InputField_InputField.text, out num) && num > 0 && num <= _selectedBagItem.Num)
                {
                    bool UseConfirm = true;
                    if (_selectedBagItem.ConfigItem.usecostitem.Count > 0)
                    {
                        List<RewardView> ownList;
                        long ownCostCount;
                        GetUseNeedItem(num, out ownList, out ownCostCount);

                        string tips = string.Empty;
                        string tipsText = string.Empty;

                        if (ownCostCount > 0)
                        {
                            foreach (var item in ownList)
                            {
                                if (item.Num > 0)
                                {
                                    tipsText += $"::{item.Icon}::x{item.Num}";
                                }
                            }
                            tips = string.Format(GameDocument.Instance.StrLib[887], tipsText, $"{GameDocument.Instance.StrLib[_selectedBagItem.ConfigItem.name]}x{ownCostCount}");
                        }
                        else
                        {
                            tipsText += $"::{ownList[0].Icon}::x{num}";
                            tips = string.Format(GameDocument.Instance.StrLib[887], tipsText, $"{GameDocument.Instance.StrLib[_selectedBagItem.ConfigItem.name]}x{num}");
                        }

                        //if (_selectedBagItem.HasOpenTimeLimit)
                        //{
                        //    int remainCount = 0;
                        //    if (_selectedBagItem.IsMistTreasureBox)
                        //    {
                        //        remainCount = GameDocument.Instance.MistBattleManager.GetTreasureBoxOpenTimeRemain(_selectedBagItem.ConfigItem.specialtype);
                        //    }
                        //    else
                        //    {
                        //        remainCount = GameDocument.Instance.BagManager.GetItemUseChance(_selectedBagItem.ConfigItem.id);
                        //    }
                        //    UseConfirmMessageBox.Invoke(
                        //        GameDocument.Instance.StrLib[333],
                        //        tips,
                        //        GameDocument.Instance.StrLib[888],
                        //        remainCount.ColorByCon(remainCount > 0),
                        //        MessageBox.MessageBoxStyleFlag.BTN_CANCEL | MessageBox.MessageBoxStyleFlag.BTN_OK,
                        //        (flag) =>
                        //        {
                        //            UseConfirm = flag == MessageBox.MessageBoxStyleFlag.BTN_OK;
                        //            if (flag == MessageBox.MessageBoxStyleFlag.BTN_OK)
                        //            {
                        //                if (ownCostCount == 0)
                        //                {
                        //                    TipsView.ShowTipsView($"{GameDocument.Instance.StrLib[889]}{ownList[0].Name}");
                        //                }
                        //                else
                        //                {
                        //                    useItem();
                        //                }
                        //            }
                        //        });
                        //}
                        //else
                        {
                            MessageBox.Invoke(
                                GameDocument.Instance.StrLib[333],
                                tips,
                                MessageBox.MessageBoxStyleFlag.BTN_CANCEL | MessageBox.MessageBoxStyleFlag.BTN_OK,
                                (flag) =>
                                {
                                    UseConfirm = flag == MessageBox.MessageBoxStyleFlag.BTN_OK;
                                    if (flag == MessageBox.MessageBoxStyleFlag.BTN_OK)
                                    {
                                        if (ownCostCount == 0)
                                        {
                                            TipsView.ShowTipsView($"{GameDocument.Instance.StrLib[889]}{ownList[0].Name}");
                                        }
                                        else
                                        {
                                            useItem();
                                        }
                                    }
                                });
                        }
                    }
                    else
                    {
                        useItem();
                    }
                }
                else
                {
                    TipsView.ShowTipsView(GameDocument.Instance.StrLib[167]);
                }
            });
            SellButton_ButtonEx.onClick.Add(() =>
            {
                int num = 0;
                if (int.TryParse(InputField_InputField.text, out num) && num > 0 && num <= _selectedBagItem.Num)
                {
                    GameDocument.Instance.BagManager.SellItem(_selectedBagItem.ConfigItem.id, num);
                }
                else
                {
                    TipsView.ShowTipsView(GameDocument.Instance.StrLib[167]);
                }
            });
        }

        private void useItem()
        {
            int num = 0;
            if (int.TryParse(InputField_InputField.text, out num) && num > 0 && num <= _selectedBagItem.Num)
            {
                if (_selectedBagItem.ConfigItem.useneedlv > GameDocument.Instance.PlayerManager.PlayerLv)
                {
                    TipsView.ShowTipsView(GameDocument.Instance.StrLib[1794]);//等级不足不能使用
                    return;
                }
                if (_selectedBagItem.ConfigItem.isshowtreasurechest)
                {
                    var treasureChest = GameDocument.Instance.BagManager.GetTreasureChestItem(_selectedBagItem.ConfigItem.id);
                    if (treasureChest.IsChooesAward)//自选奖励需要单独界面
                    {
                        GameDocument.Instance.UIManager.ShowUI<SelfChooesTreasureChestView>().SetData(treasureChest, num, (rewardView, index) =>
                        {
                            MessageBox.Invoke(GameDocument.Instance.StrLib[333], string.Format(GameDocument.Instance.StrLib[1773], num, GameDocument.Instance.StrLib[_selectedBagItem.ConfigItem.name].SetNameByQuality(_selectedBagItem.ConfigItem.quality), rewardView.Num * num, rewardView.Name.SetNameByQuality(rewardView.Quality)), MessageBox.MessageBoxStyleFlag.BTN_OK | MessageBox.MessageBoxStyleFlag.BTN_CANCEL, (result) =>
                            {
                                if (result == MessageBox.MessageBoxStyleFlag.BTN_OK)
                                {
                                    GameDocument.Instance.BagManager.UseItem(_selectedBagItem.ConfigItem.id, num, index);
                                }
                            });
                        });
                        return;
                    }
                }

                var RemainCount = GameDocument.Instance.BagManager.GetItemUseChance(_selectedBagItem.ConfigItem.id);
                if (RemainCount <= 0)
                {
                    TipsView.ShowTipsView(GameDocument.Instance.StrLib[1487]);
                    return;
                }

                if (_selectedBagItem.ConfigItem.specialtype == 8) // 盲盒类型
                {
                    GameDocument.Instance.UIManager.ShowUI<BoxWheelView>().SetData(_selectedBagItem.ConfigItem.id, num);
                }
                else
                {
                    GameDocument.Instance.BagManager.UseItem(_selectedBagItem.ConfigItem.id, num);
                    if (!_selectedBagItem.IsMistTreasureBox) // ????? why
                        AudioManager.PlaySound(6);
                }
            }
            else
            {
                TipsView.ShowTipsView(GameDocument.Instance.StrLib[167]);
            }
        }

        protected override void OnShow()
        {
            EventManager.Regist(HotfixEventId.MistTreasureBoxRemainOpenTimeChanged, RemainOpenTimeChanged);
            GameDocument.Instance.BagManager.OnBagUpdate += DelayUpdateBag;
            GameDocument.Instance.BagManager.OnBagAddUpdate += BagManager_OnBagAddUpdate;
            Details.gameObject.SetActive(SelectedBagItem != null);
            Manager_OnBagUpdate();
        }

        private void RemainOpenTimeChanged()
        {
            DelayUpdateBag();
        }

        protected override void OnHide()
        {
            EventManager.UnRegist(HotfixEventId.MistTreasureBoxRemainOpenTimeChanged, RemainOpenTimeChanged);
            GameDocument.Instance.BagManager.OnBagUpdate -= DelayUpdateBag;
            GameDocument.Instance.BagManager.OnBagAddUpdate -= BagManager_OnBagAddUpdate;
        }

        private void BagManager_OnBagAddUpdate(BagItem bag)
        {
            if (bag.ConfigItem.specialtype == LevelGiftItem.levelGiftType)//有等级礼包时需要选中
                SelectedBagItem = bag;
            else
            {
                SelectedBagItem = _selectedBagItem;
            }
        }

        private void DelayUpdateBag()
        {
            GameDocument.Instance.DelayInvokeManager.DelaySeconds(Manager_OnBagUpdate, 0.5f);
        }

        private void Manager_OnBagUpdate()
        {
            if (UIState != EnumViewState.Shown)
                return;
            Baglist.Clear();

            Baglist.AddRange(GameDocument.Instance.BagManager.BagItems);
            var levelGift = GameDocument.Instance.BagManager.BagItems.FirstOrDefault((bag) => bag.ConfigItem.specialtype == LevelGiftItem.levelGiftType);//等级礼包
            if (levelGift != null)
            {
                Baglist.Remove(levelGift);
                Baglist.Insert(0, levelGift);
            }
            UpdataBag();
        }

        private void UpdataBag()
        {
            NoItem.gameObject.SetActive(Baglist.Count == 0);
            if (Baglist.Count > 0)
            {
                if (SelectedBagItem == null || _selectedBagItem != null && SelectedBagItem.Num <= 0)
                {
                    SelectedBagItem = Baglist[0];
                }
                else
                {
                    SelectedBagItem = _selectedBagItem;
                }
            }
            else
            {
                SelectedBagItem = null;
            }
            addNullBag();
            ScrollView_LoopListView.UpdateList<BagItem, BagViewItem>(this, Baglist, (item) =>
             {
                 item.OnClickItem = ClickBagItem;
                 item.OnRefreshSelection(SelectedBagItem);
                 //item.Select(SelectedBagItem);
             });

        }

        private void addNullBag()
        {
            if (Baglist.Count < 36)
            {
                for (int i = Baglist.Count; i < 36; i++)
                    Baglist.Add(null);
            }
            else
            {
                if (Baglist.Count % 36 != 0)
                {
                    var count = Baglist.Count;
                    for (int i = 0; i < (6 - count % 6); i++)
                        Baglist.Add(null);
                }
            }
        }


        private void ClickBagItem(BagViewItem item)
        {
            if (SelectedBagItem != item.bagItem)
            {
                SelectedBagItem = item.bagItem;
                //_preSelectBagViewView.Select(SelectedBagItem);
                //item.Select(SelectedBagItem);
            }
            //  _preSelectBagViewView = item;
        }

        private BagItem m_selection;
        private void SelectItem(BagItem item)
        {
            m_selection = item;

            NumNode.gameObject.SetActive(item != null && item.ConfigItem.usable);
            BtnGrid.gameObject.SetActive(item != null);
            Details.gameObject.SetActive(item != null);
            if (item != null)
            {
                ItemNum_Text.text = item.Num.ToKMString();
                GameDocument.Instance.RedNoticeManager.SetNodeSateAndSaveDisk(RedTreeNodeName.NEWCHEST_LEAF, false, item.ConfigItem.id.ToString());
                ItemName.text = GameDocument.Instance.StrLib[item.ConfigItem.name].SetNameByQuality(item.ConfigItem.quality);
                Num = item.Num;
                if (item.ConfigItem.isshowtreasurechest)
                {
                    InfoText.gameObject.SetActive(false);
                    treasureChestInfoItem.gameObject.SetActive(true);
                    TreasureChestItem treasureChest = GameDocument.Instance.BagManager.GetTreasureChestItem(item.ConfigItem.id);

                    if (treasureChest.IsChooesAward)
                    {
                        treasureTip.text = GameDocument.Instance.StrLib[1771];
                        Num = 1;
                    }
                    else
                    {
                        treasureTip.text = GameDocument.Instance.StrLib[1770];
                    }
                    if (item.ConfigItem.useneedlv > 0)
                    {
                        string colorFromat = item.ConfigItem.useneedlv > GameDocument.Instance.PlayerManager.PlayerLv ? ColorStringUtil.redFromat : ColorStringUtil.greenFromat;
                        treasureTip.text += string.Format(GameDocument.Instance.StrLib[1793], item.ConfigItem.useneedlv).SetColorByForamt(colorFromat);
                    }
                    List<TreasureChestShowItemData> list = treasureChest.GetShowAwards();
                    treasureList_UIControlPool.UpdateList<TreasureChestShowItemData, TreasureChestShowItem>(list);
                }
                else
                {
                    InfoText.gameObject.SetActive(true);
                    Desc.text = GameDocument.Instance.StrLib[item.ConfigItem.desc_tips];
                    treasureChestInfoItem.gameObject.SetActive(false);
                }
                //如果需要消耗道具的时候默认数量1
                if (item.ConfigItem.usecostitem.Count > 0)
                {
                    Num = 1;
                }
                if (item.ConfigItem.specialtype == 8)
                { //盲盒需要限制输入
                    Num = 1;
                    //Buttonjian_RepeatedButton.interactable = false;
                    //Buttonjia_RepeatedButton.interactable = false;
                    //InputField_InputField.interactable = false;
                    Buttonjian_RepeatedButton.interactable = true;
                    Buttonjia_RepeatedButton.interactable = true;
                    InputField_InputField.interactable = true;
                }
                else
                {
                    Buttonjian_RepeatedButton.interactable = true;
                    Buttonjia_RepeatedButton.interactable = true;
                    InputField_InputField.interactable = true;
                }
                ItemIcon.SetSprite(item.ConfigItem.icon);

                InputField_InputField.text = Num.ToString();
                SellButton_ButtonEx.gameObject.SetActive(item.ConfigItem.salable);
                UseButton_ButtonEx.gameObject.SetActive(item.ConfigItem.usable);
                LineImage.gameObject.SetActive(item.ConfigItem.usable);
                Itemquality.SetQualityResBg(item.ConfigItem.quality);

                RemainOpen_LocalizationText.gameObject.SetActive(false);
                //if (item.HasOpenTimeLimit)
                //{
                //    UpdateRemainTimeAndRemainUseTime();
                //}
                //else
                {
                    RemainOpen_LocalizationText.gameObject.SetActive(false);
                }


            }


            void UpdateRemainTimeAndRemainUseTime()
            {
                if (m_selection == null) return;

                RemainOpen_LocalizationText.gameObject.SetActive(true);

                RemainOpen_LocalizationText.text =
                    string.Format(GameDocument.Instance.StrLib[2098],
                    GameDocument.Instance.BagManager.GetItemUseChance(m_selection.ConfigItem.id));
            }
            SetUseTips();
        }



        private void SetUseTips()
        {
            //UseTips_LocalizationText.gameObject.SetActive(_selectedBagItem.ConfigItem.usecostitem.Count > 0);
            if (_selectedBagItem != null)
            {
                Grid_UIControlPool.gameObject.SetActive(_selectedBagItem.ConfigItem.usecostitem.Count > 0);
                long num = 0;
                var maxNum = _selectedBagItem.ConfigItem.specialtype == 8 ? GameDocument.Instance.BagManager.GetItemUseChance(_selectedBagItem.ConfigItem.id) : _selectedBagItem.Num;
                if (long.TryParse(InputField_InputField.text, out num) && num > 0 && num <= maxNum)
                {

                    if (_selectedBagItem.ConfigItem.usecostitem.Count > 0)
                    {
                        List<RewardView> ownList;
                        long ownCostCount;
                        GetUseNeedItem(num, out ownList, out ownCostCount);
                        var tipsText = string.Empty;

                        for (int i = ownList.Count - 1; i >= 0; i--)
                        {
                            var item = ownList[i];
                            if (item.Num > 0 && item.Num <= num)
                            {
                                num -= item.Num;
                            }
                            if (i == 0 && num != 0)
                            {
                                item.Num += num;
                                num = 0;
                            }
                            if (num == 0)
                            {
                                break;
                            }
                        }
                        ownList = ownList.Where(s => s.Num != 0).ToList();
                        Grid_UIControlPool.UpdateList<RewardView, ConsumeBar>(ownList);
                    }
                }
            }
        }

        private void GetUseNeedItem(long needNumber, out List<RewardView> ownList, out long ownCostCount)
        {
            ownList = new List<RewardView>();
            ownCostCount = 0;
            foreach (var item in _selectedBagItem.ConfigItem.usecostitem)
            {
                var resCount = ResUtil.GetCurResNumber(item);
                if (ownCostCount + resCount >= needNumber)
                {
                    var curCost = resCount - (ownCostCount + resCount - needNumber);
                    ownCostCount += curCost;
                    ownList.Add(new RewardView((RewardTypeEnum)item[0], item[1], curCost));
                    break;
                }
                ownCostCount += resCount;
                ownList.Add(new RewardView((RewardTypeEnum)item[0], item[1], resCount));
            }
        }
    }

}
