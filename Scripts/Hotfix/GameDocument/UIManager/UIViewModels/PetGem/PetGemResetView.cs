using ETModel;
using ETHotfix.GameManager;
using ETHotfix.Proto;
using GameClass;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using Google.Protobuf.Collections;

namespace ETHotfix
{
    [UIViewModel("PetGemResetView", EnumUIType.Window)]
    public partial class PetGemResetView : UIViewModelBase
    {
        PetGemInfo info;
        Dictionary<int, int> currentRes = new Dictionary<int, int>();
        Dictionary<int, int> ConsumeRes = new Dictionary<int, int>();

        protected override void OnAwake()
        {
            Btn_Close.onClick.Add(() => { Hide(); });
            SaleBtn_ButtonEx.onClick.Add(() =>
            {
                RepeatedField<string> gemId = new RepeatedField<string>();
                if (info == null) { return; }
                gemId.Add(info.gem.Id);
                if (gemId.Count > 0)
                {
                    GameDocument.Instance.PetGemManager.PetGemSale(gemId);
                }
                Hide();
            });
        }

        protected override void OnShow()
        {
            base.OnShow();

        }

        public void SetData(PetGemInfo gemInfo)
        {
            info = gemInfo;
            RecyclePetGemItem_PetGemLeaveHurdleItem.SetInfo(gemInfo);
            currentRes.Clear();
            ConsumeRes.Clear();
            List<RewardView> res = new List<RewardView>();
            foreach (var it in gemInfo.AdvancesConfig.gemsale)
            {
                if (it[0] == (int)RewardTypeEnum.RteGold || it[0] == (int)RewardTypeEnum.RteDiamond)//金币 钻石
                {
                    if (!currentRes.ContainsKey(it[0]))
                    {
                        currentRes[it[0]] = 0;
                    }
                    currentRes[it[0]] += it[2];
                }
                else if (it.Count > 1)
                {
                    if (it[0] == (int)RewardTypeEnum.RteItem)//物品
                    {
                        if (!currentRes.ContainsKey(it[0]))
                        {
                            currentRes[it[1]] = 0;
                        }
                        currentRes[it[1]] += it[2];
                    }
                    if (it[0] == (int)RewardTypeEnum.RteGem) //宝石不叠加
                    {
                        res.Add(new RewardView(it));
                    }
                }
            }
            foreach (var it in gemInfo.Gemsale)
            {
                if (it[0] == (int)RewardTypeEnum.RteGold || it[0] == (int)RewardTypeEnum.RteDiamond)//金币 钻石
                {
                    if (!currentRes.ContainsKey(it[0]))
                    {
                        currentRes[it[0]] = 0;
                    }
                    currentRes[it[0]] += it[2];
                }
                else if (it.Count > 1)
                {
                    if (it[0] == (int)RewardTypeEnum.RteItem)//物品
                    {
                        if (!currentRes.ContainsKey(it[1]))
                        {
                            currentRes[it[1]] = 0;
                        }
                        currentRes[it[1]] += it[2];
                    }

                    if (it[0] == (int)RewardTypeEnum.RteGem) //宝石不叠加
                    {
                        res.Add(new RewardView(it));
                    }
                }
            }
            if (gemInfo.AdvancesConfig.gemsaleconsume.Count == 3)
            {
                var consumList = gemInfo.AdvancesConfig.gemsaleconsume;
                if (consumList[0] == (int)RewardTypeEnum.RteGold || consumList[0] == (int)RewardTypeEnum.RteDiamond)//金币 钻石
                {
                    if (!ConsumeRes.ContainsKey(consumList[0]))
                    {
                        ConsumeRes[consumList[0]] = 0;
                    }
                    ConsumeRes[consumList[0]] += consumList[2];
                }
            }

            foreach (var item in currentRes.Keys)
            {
                if (item == (int)RewardTypeEnum.RteGold)
                {
                    res.Insert(0, new RewardView(RewardTypeEnum.RteGold, 0, currentRes[item]));
                }
                else if (item == (int)RewardTypeEnum.RteDiamond)
                {
                    res.Insert(1, new RewardView(RewardTypeEnum.RteDiamond, 0, currentRes[item]));
                }
                else
                {
                    res.Add(new RewardView(RewardTypeEnum.RteItem, item, currentRes[item]));
                }
            }

            List<RewardView> Consumeres = new List<RewardView>();
            foreach (var item in ConsumeRes.Keys)
            {
                if (item == (int)RewardTypeEnum.RteGold)
                {
                    Consumeres.Add(new RewardView(RewardTypeEnum.RteGold, 0, ConsumeRes[item]));
                }
                else if (item == (int)RewardTypeEnum.RteDiamond)
                {
                    Consumeres.Add(new RewardView(RewardTypeEnum.RteDiamond, 0, ConsumeRes[item]));
                }
            }

            resItemGrid_UIControlPool.UpdateList<RewardView, CommItem>(res);

            consumeBar_ConsumeBar.gameObject.SetActive(Consumeres.Count > 0);
            if (Consumeres.Count > 0)
            {
                consumeBar_ConsumeBar.SetRewardView(Consumeres[0], true, true);
            }
        }
    }
}
