using UnityEngine;
using UnityEngine.UI;
using ETModel;
using ETHotfix.GameManager;
using ETHotfix.Proto;
using GameClass;
using Excel;

namespace ETHotfix
{
    [UIViewModel("FarmOwnView", EnumUIType.Window)]
    public partial class FarmOwnView : UIViewModelBase
    {
        FarmManager manager => GameDocument.Instance.FarmManager;
        FarmMineOneInfo MineInfo;
        FarmMineAward ConfigOfPet;

        private UIEffectObject titleeff;

        protected override void OnAwake()
        {
            Btn_Close.onClick.Add(Hide);
            AwardDesc_ButtonEx.onClick.Add(() =>
            {
                Debug.Log("矿物产出");
                FarmTipView.Invoke(FarmTipView.FramTipType.AWARDS, AwardDesc_ButtonEx.transform.GetChild(0).position, GameDocument.Instance.StrLib[8921], manager.FarmMineAwards(MineInfo));
            });
            AddDesc_ButtonEx.onClick.Add(() =>
            {
                Debug.Log("特殊魔灵加持");
                FarmTipView.Invoke(FarmTipView.FramTipType.TEXTWITHTITLE, AddDesc_ButtonEx.transform.GetChild(0).position, GameDocument.Instance.StrLib[8922],
                    string.Format(GameDocument.Instance.StrLib[8923], string.Format("{0:P0}", ConfigOfPet.petadd / 10000f)));
            });
            Button_UP_ButtonEx.onClick.Add(OnClick_UP);
            Button_Get_ButtonEx.onClick.Add(OnClick_Get);
        }

        protected override void OnShow()
        {
            manager.action_MyMine += UpdateUI;

            UpdateUI();
        }

        private void UpdateUI()
        {
            MineInfo = manager.MineDic[manager.MyMineInfo.Idx];
            ConfigOfPet = GameDocument.Instance.ExcelLoader.GetExcelData<FarmMineAward>()["id"][MineInfo.AddPet];

            MineUI_FarmMineUI.SetData_TimeOut(manager.MyMineInfo);
            //玩家信息
            var avatorRes = GameDocument.Instance.PlayerManager.FindAvatarById(MineInfo.Avatar);
            Image_Head.SetSprite(avatorRes);
            if (titleeff != null)
            {
                ReleaseUIEffect(titleeff);
            }
            NewTitleSytemConfig titleconfig = GameDocument.Instance.ExcelLoader.GetExcelData<NewTitleSytemConfig>()["id"][MineInfo.TitleIdPlayer];
            if (titleconfig != null)
            {
                titleeff = CreateUIEffect(titleconfig.samllprefab, TitleParent.transform);
            }
            Text_Name.text = MineInfo.PlayerName;
            //产量
            var list = manager.MyCurrentAwards();
            HLaytou_UIControlPool.UpdateList<FarmMineAwardInfo, FarmAwardItem>(list);
            //加成宠物
            Text_add_LocalizationTextEx.text = string.Format(GameDocument.Instance.StrLib[8905], string.Format("{0:P0}", ConfigOfPet.petadd / 10000f));
            if (manager.MyMineInfo.IsAddPet == 1)
            {
                var petinfo = manager.PetinfoInBag(ConfigOfPet.petid);
                CommPetItem.SetPet(petinfo);
                Text_num.text = "(1/1)";
                Image_add.gameObject.SetActive(true);
                AddDesc_ButtonEx.gameObject.SetActive(true);
            }
            else
            {
                var petinfo = manager.PetinfoDefault(ConfigOfPet.petid);
                CommPetItem.SetPet(petinfo);
                Text_num.text = "(0/1)";
                Image_add.gameObject.SetActive(false);
                AddDesc_ButtonEx.gameObject.SetActive(false);
            }
            //按钮处理,竞拍阶段不能提高产量和领取操作
            Button_UP_ButtonEx.gameObject.SetActive(manager.State == 2);
            Button_Get_ButtonEx.gameObject.SetActive(manager.State == 2);
            //加成时间处理
            if (manager.MyMineInfo.AddspeedEndTime > 0)
            {
                countDownPlayer_CountDownPlayerCtrl.SetEndTime(manager.MyMineInfo.AddspeedEndTime);
                countDownPlayer_CountDownPlayerCtrl.gameObject.SetActive(true);
            }
            else
            {
                countDownPlayer_CountDownPlayerCtrl.gameObject.SetActive(false);
            }
        }

        private void OnClick_UP()
        {
            Debug.Log("OnClick_UP");
            GameDocument.Instance.UIManager.ShowUI<FarmUpView>();
        }

        private async void OnClick_Get()
        {
            Debug.Log("OnClick_Get");
            var request = await manager.Send_CS_FarmMineHarvest(manager.MyMineInfo.Idx);
            if(request == null)
            {
                TipsView.ShowTipsView(GameDocument.Instance.StrLib[1000002]);
            }
            else
            {
                //领取成功直接关闭UI，手动打开才会刷数据
                Hide();
            }
        }

        protected override void OnHide()
        {
            manager.action_MyMine -= UpdateUI;
        }
    }
}
