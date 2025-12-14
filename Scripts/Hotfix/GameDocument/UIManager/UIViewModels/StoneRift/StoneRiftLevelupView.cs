using UnityEngine;
using UnityEngine.UI;
using ETModel;
using ETHotfix.GameManager;
using ETHotfix.Proto;
using GameClass;
using Excel;
using System.Collections.Generic;

namespace ETHotfix
{
    [UIViewModel("StoneRiftLevelupView", EnumUIType.Window)]
    public partial class StoneRiftLevelupView : UIViewModelBase
    {

        StoneRiftObjInfo info;
        bool ResEnough = false;

        protected override void OnAwake()
        {
            BackBtn.onClick.Add(Hide);
            ButtonLevelup_ButtonEx.onClick.Add(OnClick_Levelup);
        }

        protected override void OnShow()
        {
        }

        public void Init(StoneRiftObjInfo _info)
        {
            info = _info;
            StoneNow.SetSprite(info.Icon);
            TextNowLv.text = "Lv." + info.Level;
            string nexticon = "";
            if (info.config.type == 1)
            {
                nexticon = info.config.resname + "_" + (info.Level + 1);
            }
            else
            {
                nexticon = info.config.resname;
            }
            StoneNext.SetSprite(nexticon);
            TextNextLv.text = "Lv." + (info.Level + 1);
            StoneMineLevel curlvcfg = GameDocument.Instance.ExcelLoader.GetExcelData<StoneMineLevel>()["level"][info.Level];
            StoneMineLevel nextlvcfg = GameDocument.Instance.ExcelLoader.GetExcelData<StoneMineLevel>()["level"][info.Level + 1];
            PropertyLayout_UIControlPool.ReleaseAll();
            SRLV_PropertyItem item = PropertyLayout_UIControlPool.GetItem<SRLV_PropertyItem>();
            item.SetPorperty(GameDocument.Instance.StrLib[1001838]/*"效率"*/, GetCfg_ImproveEfficiency(curlvcfg, info.Id), GetCfg_ImproveEfficiency(nextlvcfg, info.Id));
            item = PropertyLayout_UIControlPool.GetItem<SRLV_PropertyItem>();
            item.SetPorperty(GameDocument.Instance.StrLib[1001849]/*"储存上限"*/, GetCfg_ProduceTime(curlvcfg, info.Id), GetCfg_ProduceTime(nextlvcfg, info.Id));
            ResEnough = true;
            for (int i = 0; i < ConsumeLayout_ConsumeBar.Count; i++)
            {
                if(i < curlvcfg.upconsume.Count)
                {
                    RewardView rv = new RewardView(curlvcfg.upconsume[i]);
                    ConsumeLayout_ConsumeBar[i].SetRewardView(rv, true, true);
                    ConsumeLayout_ConsumeBar[i].gameObject.SetActive(true);
                    long selfnum = GameDocument.Instance.BagManager.GetItemNumber(rv.Id);
                    if(selfnum < rv.Num)
                    {
                        ResEnough = false;
                    }
                }
                else
                {
                    ConsumeLayout_ConsumeBar[i].gameObject.SetActive(false);
                }
            }
        }

        private async void OnClick_Levelup()
        {
            if (!ResEnough)
            {
                TipsView.ShowTipsView(GameDocument.Instance.StrLib[2744]);
            }
            else
            {
                var b = await GameDocument.Instance.StoneRiftManager.Send_CS_UpStoneRiftLv(info.Id);
                if (b)
                {
                    Hide();
                }
            }
        }

        private string GetCfg_ImproveEfficiency(StoneMineLevel config, int id)
        {
            string str = "";
            List<int> vec;
            for (int i = 0; i < config.improveefficiency.Count; i++)
            {
                vec = config.improveefficiency[i];
                if(vec.Count < 2)
                {
                    continue;
                }
                if(vec[0] == id)
                {
                    str = (vec[1] / 1000f).ToPercentStr();
                    break;
                }
            }
            return str;
        }

        private string GetCfg_ProduceTime(StoneMineLevel config, int id)
        {
            string str = "0%";
            int firstProduce = 0;
            StoneMineLevel firstcfg = GameDocument.Instance.ExcelLoader.GetExcelData<StoneMineLevel>()["level"][1];
            List<int> vec;
            for (int i = 0; i < firstcfg.producetime.Count; i++)
            {
                vec = firstcfg.producetime[i];
                if(vec.Count < 2)
                {
                    continue;
                }
                if(vec[0] == id)
                {
                    firstProduce = vec[1];
                    break;
                }
            }
            int curProduce = 0;
            for (int i = 0; i < config.producetime.Count; i++)
            {
                vec = config.producetime[i];
                if (vec.Count < 2)
                {
                    continue;
                }
                if (vec[0] == id)
                {
                    curProduce = vec[1];
                    break;
                }
            }
            if(firstProduce != 0)
            {
                str = ((float)curProduce / firstProduce).ToPercentStr();
            }
            return str;
        }
    }
}
