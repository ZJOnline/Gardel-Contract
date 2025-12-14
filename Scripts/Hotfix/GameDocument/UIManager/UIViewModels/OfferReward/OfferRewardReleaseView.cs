using UnityEngine;
using UnityEngine.UI;
using ETModel;
using ETHotfix.GameManager;
using ETHotfix.Proto;
using GameClass;
using System.Collections.Generic;
using Excel;
using FightLogic_Hotfix.Scripts.Data.LogicData;
using System.Linq;

namespace ETHotfix
{
    [UIViewModel("OfferRewardReleaseView", EnumUIType.Window)]
    public partial class OfferRewardReleaseView : UIViewModelBase
    {
        OfferRewardManager manager => GameDocument.Instance.OfferRewardManager;
        OfferRewardPrePare data;
        ORRBossItem SelectBoss;
        List<ORRRewardItem> RewardItemList = new List<ORRRewardItem>();
        List<RewardView> RewardViewList = new List<RewardView>();
        protected override void OnAwake()
        {
            Btn_Close.onClick.Add(Hide);
            ButtonSure_ButtonEx.onClick.Add(OnRelease);
            //foreach (var toggle in PC_Toggles)
            //{
            //    toggle.graphic.gameObject.SetActive(toggle.isOn);
            //    toggle.onValueChanged.AddListener(OnPCToggleChange);
            //}
            //DOBBtnDelete_ButtonEx.onClick.Add(OnDeleteBoss);
            //for (int i = 0; i < DORBtnDeletes_ButtonEx.Count; i++)
            //{
            //    var btn = DORBtnDeletes_ButtonEx[i];
            //    btn.onClick.Add(() => { OnDeleteAward(btn); });
            //}
        }

        public void Init(OfferRewardPrePare _data)
        {
            data = _data;
            SelectBoss = null;
            RewardItemList.Clear();
            ButtonSure_ButtonEx.interactable = false;
            ShowStar(0);
            TextName.text = "";
            TextPower.text = "";
            PB_DataFull_UIControlPool.UpdateList<OfferRewardMonster, ORRBossItem>(data.MonsterInfo, (item) =>
            {
                if (SelectBoss == null)
                {
                    OnPBBossSelect(item);
                }
            });
        }

        protected override void OnShow()
        {
            manager.action_ReleaseBossSelect += OnPBBossSelect;
            manager.action_ReleaseRewardSelect += OnRewardSelect;
        }

        protected override void OnHide()
        {
            manager.action_ReleaseBossSelect -= OnPBBossSelect;
            manager.action_ReleaseRewardSelect -= OnRewardSelect;
        }

        private async void OnRelease()
        {
            int bossin = data.MonsterInfo.IndexOf(SelectBoss.data);
            List<Reward> list = new List<Reward>();
            RewardView rv;
            for (int i = 0; i < RewardItemList.Count; i++)
            {
                rv = RewardItemList[i].data;
                list.Add(new Reward() { RewardType = rv.Type, Id = rv.Id, Count = System.Convert.ToInt32(rv.Num) });
            }
            var b = await manager.Send_CS_OfferRewardRelease(data.Grade, bossin, list);
            if (b)
            {
                TipsView.ShowTipsView(GameDocument.Instance.StrLib[100010012]);
                Hide();
            }
        }

        private void OnPBBossSelect(ORRBossItem item)
        {
            if (SelectBoss == item)
            {
                return;
            }
            else if (SelectBoss != null)
            {
                SelectBoss.HideSelect();
            }
            SelectBoss = item;
            SelectBoss.ShowSelect();
            ShowRightDetail();
        }

        private void OnRewardSelect(ORRRewardItem item)
        {
            if (RewardItemList.Contains(item))
            {
                item.ShowSelect(false);
                RewardItemList.Remove(item);
            }
            else if (RewardItemList.Count < 3)
            {
                item.ShowSelect(true);
                RewardItemList.Add(item);
            }
            else
            {
                item.ShowSelect(false);
                TipsView.ShowTipsView(GameDocument.Instance.StrLib[1810004]);
            }
            ButtonSure_ButtonEx.interactable = RewardItemList.Count >= 3 || RewardItemList.Count >= RewardViewList.Count;
        }

        private void ShowStar(int num)
        {
            for (int i = 0; i < StarArray.Count; i++)
            {
                StarArray[i].gameObject.SetActive(i < num);
            }
        }

        private void ShowRightDetail()
        {
            if (SelectBoss != null)
            {
                LogicPetData petdata = GameDocument.Instance.FightConfigManager.GetBossOrFirstEnemy(SelectBoss.data.FightMakeId);
                var config = GameDocument.Instance.ExcelLoader.GetExcelData<PetBaseProperties>()["petid"][petdata.petCfgId];
                ImageZhiye.SetNotCornerPetType(config.pettype);
                ShowStar(SelectBoss.data.Star);
                //buff¥¶¿Ì
                //LogicPetData petdata = GameDocument.Instance.FightConfigManager.GetBossOrFirstEnemy(SelectBoss.data.FightMakeId);
                var bufflist = SelectBoss.data.BuffId.ToList();
                BuffGrid_UIControlPool.UpdateList<int, BossTowerBuffItem>(SelectBoss.data.BuffId/*, (item) =>
                {
                    item.SetImage(bufflist);
                }*/);
                FightMake fmcfg = GameDocument.Instance.ExcelLoader.GetExcelData<FightMake>()["id"][SelectBoss.data.FightMakeId];
                string color = ColorStringUtil.COLOR_Green;
                switch (config.pettype)
                {
                    case 1:
                        color = ColorStringUtil.COLOR_Green;
                        break;
                    case 2:
                        color = ColorStringUtil.COLOR_Yellow;
                        break;
                    case 3:
                        color = ColorStringUtil.COLOR_Purple;
                        break;
                    case 4:
                        color = ColorStringUtil.COLOR_Red;
                        break;
                }
                TextName.text = GameDocument.Instance.StrLib[fmcfg.name].SetColorByForamt(color);
                TextPower.text = fmcfg.needfightpower.ToKMString();
                RewardViewList.Clear();
                //OfferReward orcfg = GameDocument.Instance.ExcelLoader.GetExcelData<OfferReward>()["id"][data.Grade];
                for (int i = 0; i < SelectBoss.data.Reward.Count; i++)
                {
                    RewardViewList.Add(new RewardView(SelectBoss.data.Reward[i]));
                }
                PD_DataFull_UIControlPool.UpdateList<RewardView, ORRRewardItem>(RewardViewList);
                RewardItemList.Clear();
            }
        }
    }
}
