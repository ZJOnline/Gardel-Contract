using UnityEngine;
using UnityEngine.UI;
using ETModel;
using ETHotfix.GameManager;
using ETHotfix.Proto;
using GameClass;
using Excel;

namespace ETHotfix
{
    [UIViewModel("FarmBiddingDetailView", EnumUIType.Window)]
    public partial class FarmBiddingDetailView : UIViewModelBase
    {

        private FarmManager manager => GameDocument.Instance.FarmManager;

        FarmMineOneInfo info;
        protected override void OnAwake()
        {
            Btn_Close.onClick.Add(Hide);
            MineTitleDesc_ButtonEx.onClick.Add(() =>
            {
                FarmTipView.Invoke(FarmTipView.FramTipType.TEXTONLY, MineTitleDesc_ButtonEx.transform.GetChild(0).position, GameDocument.Instance.StrLib[8924]);
            });
            Button_Price_ButtonEx.onClick.Add(OnClick_Price);
            Button_PriceAdd_ButtonEx.onClick.Add(OnClick_PriceAdd);
        }

        public void SetData(int idx)
        {
            info = manager.MineDic[idx];
            MineUI_FarmMineUI.SetData(info);
            Text_Hot.text = string.Format(GameDocument.Instance.StrLib[8929], manager.HotPeopleNum);
            Text_Hot.gameObject.SetActive(manager.Hot(info.OfferPriceNum));
            if(info.TitleId == 0)
            {
                MineTitle.gameObject.SetActive(false);
            }
            else
            {
                NewTitleSytemConfig titleconfig = GameDocument.Instance.ExcelLoader.GetExcelData<NewTitleSytemConfig>()["id"][info.TitleId];
                MineTitle.text = GameDocument.Instance.StrLib[titleconfig.name];
                MineTitle.gameObject.SetActive(true);
            }
            //产出处理
            var list = manager.FarmMineAwards(info);
            HLaytou_UIControlPool.UpdateList<FarmMineAwardInfo, FarmAwardItem>(list);
            //宠物加成
            FarmMineAward config = GameDocument.Instance.ExcelLoader.GetExcelData<FarmMineAward>()["id"][info.AddPet];
            Text_add_LocalizationTextEx.text = string.Format(GameDocument.Instance.StrLib[8905], string.Format("{0:P0}", config.petadd / 10000f));
            var petinfo = GameDocument.Instance.FarmManager.PetinfoInBag(config.petid);
            if(petinfo != null)
            {
                CommPetItem.SetPet(petinfo, true);
                Text_num.text = "(1/1)";
                Image_add.gameObject.SetActive(true);
            }
            else
            {
                petinfo = GameDocument.Instance.FarmManager.PetinfoDefault(config.petid);
                CommPetItem.SetPet(petinfo, true);
                Text_num.text = "(0/1)";
                Image_add.gameObject.SetActive(false);
            }
            //按钮处理
            int selfprice = manager.MineSelfPrice(idx);
            if (selfprice == -1)
            {
                consumeBar_ConsumeBar.gameObject.SetActive(true);
                consumeBar_ConsumeBar.SetCfgInfo(manager.MineConfig.offerpriceconsume);
                Button_Price_ButtonEx.gameObject.SetActive(true);
                Button_Price_ButtonEx.interactable = manager.MyMineInfo.Idx == 0;
                SelfPrice_LocalizationTextEx.gameObject.SetActive(false);
                Button_PriceAdd_ButtonEx.gameObject.SetActive(false);
            }
            else
            {
                consumeBar_ConsumeBar.gameObject.SetActive(false);
                Button_Price_ButtonEx.gameObject.SetActive(false);
                SelfPrice_LocalizationTextEx.gameObject.SetActive(true);
                SelfPrice_LocalizationTextEx.text = GameDocument.Instance.StrLib[8919] + ": " + selfprice;
                Button_PriceAdd_ButtonEx.gameObject.SetActive(true);
                Text_PriceAdd.text = string.Format(GameDocument.Instance.StrLib[8920], manager.MineConfig.addpricepre);
            }
        }

        private void OnClick_Price()
        {
            RewardView rv = new RewardView(manager.MineConfig.offerpriceconsume);
            if (rv.IsCostEnough())
            {
                GameDocument.Instance.UIManager.ShowUI<FarmMsgPriceSureView>().Init(GameDocument.Instance.StrLib[8925], rv.Id, (int)rv.Num, manager.MineName(info), PriceSure);
            }
            else
            {
                TipsView.ShowTipsView(string.Format(GameDocument.Instance.StrLib[970], rv.Name));
            }
        }

        private void PriceSure()
        {
            RewardView rv = new RewardView(manager.MineConfig.offerpricitem);
            GameDocument.Instance.UIManager.ShowUI<FarmMsgPriceView>().Init(GameDocument.Instance.StrLib[8925], info.OfferPriceNum, info.AveragePrice, async (price) =>
            {
                if(ResUtil.EnoughRes((int)rv.Type, rv.Id, price))
                {
                    var b = await manager.Send_CS_FarmMineOfferPrice(info.Idx, new Consume() { RewardType = rv.Type, Id = rv.Id, Count = price });
                    if (b)
                    {
                        Hide();
                    }
                    else
                    {
                        TipsView.ShowTipsView(GameDocument.Instance.StrLib[1000002]);
                    }
                }
                else
                {
                    TipsView.ShowTipsView(string.Format(GameDocument.Instance.StrLib[970], rv.Name));
                }
            });
        }

        private async void OnClick_PriceAdd()
        {
            RewardView rv = new RewardView(manager.MineConfig.offerpricitem);
            int price = info.LastPrice * (1 + manager.MineConfig.addpricepre / 100);
            if (ResUtil.EnoughRes((int)rv.Type, rv.Id, price))
            {
                var b = await manager.Send_CS_FarmMineOfferPriceAdd(info.Idx);
                if (b)
                {
                    Hide();
                }
                else
                {
                    TipsView.ShowTipsView(GameDocument.Instance.StrLib[1000002]);
                }
            }
            else
            {
                TipsView.ShowTipsView(string.Format(GameDocument.Instance.StrLib[970], rv.Name));
            }
        }
    }
}
