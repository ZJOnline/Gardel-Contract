using UnityEngine;
using UnityEngine.UI;
using ETModel;
using ETHotfix.GameManager;
using ETHotfix.Proto;
using GameClass;
using System.Collections.Generic;
using static ETHotfix.MistLootPack;
using System.Linq;
using ETModel.Proto;

namespace ETHotfix
{
    [UIViewModel("MistPointGoldStoneView", EnumUIType.Window)]
    public partial class MistPointGoldStoneView : UIViewModelBase
    {
        List<GoldStoneInfo> list = new List<GoldStoneInfo>();
        private MistPointGoldStoneItem _preSelectItemView;
        private GoldStoneInfo _selectedId;
        private GoldStoneInfo SelectedId
        {
            set
            {
                _selectedId = value;
                SetData(_selectedId);
            }
            get { return _selectedId; }
        }

        private int _chooseId;
        protected override void OnAwake()
        {
            Btn_Close.onClick.Add(Hide);

            BtnPointGold_ButtonEx.onClick.Add(async () =>
            {
                if (_selectedId != null)
                {
                    var count = GameDocument.Instance.MistBattleManager.GetCurrentMistLootPack().GetItemCount(_selectedId.CarryId);
                    if (goldStoneInfo ==null && count < _selectedId.CostNumber)
                    {
                        TipsView.ShowTipsView(167);
                        return;
                    }
                    if (goldStoneInfo!=null&& goldStoneInfo.AlchemyData!=null)
                    {
                        var ret2 = await GameDocument.Instance.MistBattleManager.RuleLoader.CommonRule.Choosealchemyreward(Item_MistPointGoldStoneSelectItem[0].CarryId, goldStoneInfo.AlchemyData.ExchangeRewardId,false);
                        var ret = await GameDocument.Instance.MistBattleManager.RuleLoader.CommonRule.Startalchemy(_selectedId.CarryId);
                        if (ret)
                        {
                            InitData();
                        }
                    }
                    else
                    {
                        var ret = await GameDocument.Instance.MistBattleManager.RuleLoader.CommonRule.Startalchemy(_selectedId.CarryId);
                        if (ret)
                        {
                            InitData();
                        }
                    }
                }

            });

            BtnReceive_ButtonEx.onClick.Add(async () =>
            {
                if (_selectedId != null && _chooseId != 0)
                {
                    var ret = await GameDocument.Instance.MistBattleManager.RuleLoader.CommonRule.Choosealchemyreward(_selectedId.CarryId, _chooseId);
                    if (ret)
                    {
                        InitData();
                    }
                }
            });

            queryBtn_ButtonEx.onClick.Add(() => 
            {
                GameDocument.Instance.UIManager.ShowUI<HelpTipView>().ShowView(GameDocument.Instance.StrLib[6552]);
            });

            foreach (var item in Item_MistPointGoldStoneSelectItem)
            {
                item.ClickAction = ItemClick;
            }
        }

        protected override void OnShow()
        {
            // EventManager.Regist(HotfixEventId.MistLootPackChanged, InitData);
            InitData();

        }

        protected override void OnHide()
        {
            _selectedId = null;
            _preSelectItemView = null;
            // EventManager.UnRegist(HotfixEventId.MistLootPackChanged, InitData);
        }

        private void InitData()
        {
            list.Clear();
            var PointGoldItems = GameDocument.Instance.MistBattleManager.RuleLoader.CommonRule.GetPointGoldItems();
            var AlchemyDatas = GameDocument.Instance.MistBattleManager.MistAlchemyDatas;

            foreach (var item in PointGoldItems)
            {
                var findit = AlchemyDatas.FirstOrDefault(s => s.ExchangeRewardId == item.CarryId);
                if (findit != null)
                {
                    list.Add(new GoldStoneInfo(item, findit));
                }
                else
                {
                    list.Add(new GoldStoneInfo(item, null));
                }
            }
            Node.gameObject.SetActive(list.Count > 0);
            if (list.Count > 0)
            {
                if (SelectedId != null)
                {
                    var findit = list.FirstOrDefault(s => s.CarryId == SelectedId.CarryId);
                    if (findit != null)
                    {
                        SelectedId = findit;
                    }
                    else
                    {
                        SelectedId = list[0];
                    }
                }
                else
                {
                    SelectedId = list[0];
                }
                LoopListScrollView_LoopListView.UpdateList<GoldStoneInfo, MistPointGoldStoneItem>(this, list, (item) =>
                {
                    item.action = OnClickTitle;
                    item.SelectItem(SelectedId.CarryId);
                });
            }
        }

        private void OnClickTitle(MistPointGoldStoneItem item)
        {
            if (SelectedId == null)
            {
                SelectedId = item.info;
                item.SelectItem(SelectedId.CarryId);
            }
            if (_preSelectItemView != null && SelectedId.CarryId != item.info.CarryId)
            {
                SelectedId = item.info;
                _preSelectItemView.SelectItem(SelectedId.CarryId);
                item.SelectItem(SelectedId.CarryId);
            }
            _preSelectItemView = item;
            //_chooseId = 0;
        }
        private GoldStoneInfo goldStoneInfo;
        public void SetData(GoldStoneInfo iItem)
        {
            goldStoneInfo = iItem;
            BtnReceive_ButtonEx.gameObject.SetActive(false);
            BtnPointGold_ButtonEx.gameObject.SetActive(true);
            var havecount = GameDocument.Instance.MistBattleManager.GetCurrentMistLootPack().GetItemCount(_selectedId.CarryId);
            if (iItem.AlchemyData != null)
            {
                for (int i = 0; i < Item_MistPointGoldStoneSelectItem.Count; i++)
                {
                    Item_MistPointGoldStoneSelectItem[i].gameObject.SetActive(i < iItem.AlchemyData.RewardIdList.count);
                    if (i < iItem.AlchemyData.RewardIdList.count)
                    {
                        Item_MistPointGoldStoneSelectItem[i].SetData(iItem.AlchemyData.RewardIdList[i], true);
                    }
                }
            }
            else
            {
                for (int i = 0; i < Item_MistPointGoldStoneSelectItem.Count; i++)
                {
                    Item_MistPointGoldStoneSelectItem[i].gameObject.SetActive(true);
                    Item_MistPointGoldStoneSelectItem[i].SetData(i == 0 ? iItem.CarryId : 0, false);
                }
            }
            TitleLocalText_LocalizationText.text = $"{GameDocument.Instance.StrLib[6291]}{Item_MistPointGoldStoneSelectItem[0].Name.text}";
            var Costconf = GameDocument.Instance.ExcelLoader.GetExcelData<Excel.MistLootPackCarryConfig>()["id"][iItem.CarryId];
            if (Costconf != null)
            {
                consumeBar_HorizontalLayoutGroup.gameObject.SetActive(BtnPointGold_ButtonEx.gameObject.activeSelf);
                var needalchemynum = Costconf != null ? Costconf.needalchemynum[1] : 0;
                needalchemynum = Hotfix_GameVipSeting.GetPointGoldConsume(needalchemynum);
                var neddCarryId = Costconf != null ? Costconf.needalchemynum[0] : 0;

                var count = GameDocument.Instance.MistBattleManager.GetCurrentMistLootPack().GetItemCount(neddCarryId);
                consumeValue_RollNumberText.text = $"{count.ColorByCon(count > needalchemynum)}/{needalchemynum}";

                var conf = GameDocument.Instance.ExcelLoader.GetExcelData<Excel.MistLootPackCarryConfig>()["id"][neddCarryId];
                if (conf != null)
                {
                    var item = new RewardView(conf.rewardtype, conf.rewardid, 0);
                    consumeIcon_Image.SetSprite(item.Icon);
                    consumeraycast_FloatTipInvoker.TitleStrID = item.TipTitleId;
                    consumeraycast_FloatTipInvoker.ContentStrID = item.TipId;
                }
                BtnPointGold_ButtonEx.interactable = count >= needalchemynum && (iItem.AlchemyData != null || havecount >= _selectedId.CostNumber);
            }
            var tip = string.Empty;
            var cfg = GameDocument.Instance.CrossArenaVipModuleManager.GetCrossArenaLvCfg(GameDocument.Instance.ContestArenaManager.LvGrade);
            if (cfg.mist_pointgoldstonetip > 0)
            {
                tip = GameDocument.Instance.StrLib[cfg.mist_pointgoldstonetip];
            }
            VipTip.text = tip;
        }

        private void ItemClick(MistPointGoldStoneSelectItem mistPointGold)
        {
            _chooseId = mistPointGold.CarryId;
            BtnReceive_ButtonEx.gameObject.SetActive(goldStoneInfo != null && goldStoneInfo.AlchemyData != null);
            BtnPointGold_ButtonEx.gameObject.SetActive(!BtnReceive_ButtonEx.gameObject.activeSelf);
            consumeBar_HorizontalLayoutGroup.gameObject.SetActive(false);
        }
    }

    public class GoldStoneInfo
    {
        public int CarryId { get; internal set; }
        public LootItem lootItem { get; internal set; }
        public int CostNumber { get; internal set; }
        public bool isSelect;
        public MistAlchemyData AlchemyData { get; internal set; }
        public GoldStoneInfo(LootItem mlootItem, MistAlchemyData alchemyData)
        {
            CostNumber = 1;
            CarryId = mlootItem.CarryId;
            lootItem = mlootItem;
            isSelect = false;
            AlchemyData = alchemyData;
        }
    }
}
