using UnityEngine;
using UnityEngine.UI;
using ETModel;
using ETHotfix.GameManager;
using ETHotfix.Proto;
using GameClass;
using System.Collections.Generic;
using System.Linq;
using Excel;

namespace ETHotfix
{
    public class CompareFightItem : UIControllerBase, ILoopListItem<CompareFightRoomInfo>
    {
        [UIFieldInit("Image_Head")]
        public CImage Image_Head;
        [UIFieldInit("TextName")]
        public GameClass.UI.LocalizationTextEx TextName;
        [UIFieldInit("TextPower")]
        public GameClass.UI.LocalizationTextEx TextPower;
        [UIFieldInit("consumeBar")]
        public ETHotfix.ConsumeBar consumeBar_ConsumeBar;
        [UIFieldInit("consumeBar")]
        public UnityEngine.UI.HorizontalLayoutGroup consumeBar_HorizontalLayoutGroup;
        [UIFieldInit("consumeBar")]
        public UnityEngine.UI.ContentSizeFitter consumeBar_ContentSizeFitter;
        [UIFieldInit("consumeBar")]
        public SimpleRaycast consumeBar_SimpleRaycast;
        [UIFieldInit("TextGoldLimit")]
        public GameClass.UI.LocalizationTextEx TextGoldLimit;
        [UIFieldInit("ButtonDetailDis")]
        public CImage ButtonDetailDis_Image;
        [UIFieldInit("ButtonDetailDis")]
        public ButtonEx ButtonDetailDis_ButtonEx;
        [UIFieldInit("ButtonEnter")]
        public CImage ButtonEnter_Image;
        [UIFieldInit("ButtonEnter")]
        public ButtonEx ButtonEnter_ButtonEx;
        [UIFieldInit("ButtonDetailArray")]
        public CImage ButtonDetailArray_Image;
        [UIFieldInit("ButtonDetailArray")]
        public ButtonEx ButtonDetailArray_ButtonEx;
        [UIFieldInit("TextGoldNone")]
        public GameClass.UI.LocalizationTextEx TextGoldNone;
        [UIFieldInit("ImageBg")]
        public CImage ImageBg;
        [UIFieldInit("ImageMyBg")]
        public CImage ImageMyBg;
        [UIFieldInit("ButtonLook")]
        public CImage ButtonLook_Image;
        [UIFieldInit("ButtonLook")]
        public ButtonEx ButtonLook_ButtonEx;
        [UIFieldInit("MaxPowers")]
        public List<ETHotfix.CommPetItem> MaxPowers;
        [UIFieldInit("ImageHonorIcon")]
        public CImage ImageHonorIcon;

        CompareFightManager manager => GameDocument.Instance.CompareFightManager;
        //---一些判断条件---//
        private bool GoldEnough = false;

        public CompareFightRoomInfo data { get; private set; }

        public List<IPetDisplay> petlist { get; private set; }
        protected override void OnAwake()
        {
            ButtonEnter_ButtonEx.onClick.Add(OnClick_Enter);
            ButtonEnter_ButtonEx.OnInValidClick.Add(() =>
            {
                if (manager.SelfRoom != null)
                {
                    TipsView.ShowTipsView(GameDocument.Instance.StrLib[100010073]);
                }
                else if (!data.LevelPass)
                {
                    TipsView.ShowTipsView(GameDocument.Instance.StrLib[100010075]);
                }
                else if (!data.ConusmePass)
                {
                    TipsView.ShowTipsView(GameDocument.Instance.StrLib[100010076]);
                }
                else if (!data.TickPass)
                {
                    TipsView.ShowTipsView(GameDocument.Instance.StrLib[100010077]);
                }
                else if (!data.PetPass)
                {
                    TipsView.ShowTipsView(GameDocument.Instance.StrLib[100010078]);
                }
            });
            ButtonDetailArray_ButtonEx.onClick.Add(OnClick_Array);
            ButtonDetailDis_ButtonEx.onClick.Add(OnClick_Disable);
            ButtonLook_ButtonEx.onClick.Add(OnClick_Look);
        }

        protected override void OnShow()
        {
        }
        public void SetData(CompareFightRoomInfo _data)
        {
            data = _data;
            CrossArenaPvpPlayer playerInfo = data.Room.Owner;
            if(playerInfo?.PlayerBaseInfo?.PlayerId == GameDocument.Instance.PlayerManager.PlayerId)
            {
                ImageBg.gameObject.SetActive(false);
                ImageMyBg.gameObject.SetActive(true);
                TextName.text = GameDocument.Instance.StrLib[100010064];
            }
            else
            {
                ImageBg.gameObject.SetActive(true);
                ImageMyBg.gameObject.SetActive(false);
                TextName.text = playerInfo.PlayerBaseInfo.PlayerName;
            }
            var cfg = FightLogic_Hotfix.Scripts.Core.Config.LogicConfigManager.Instance.CrossArenaLvCfg_lv[GameDocument.Instance.ContestArenaManager.LvGrade];
            if (cfg != null)
            {
                ImageHonorIcon.SetSprite(cfg.icon);
            }
            var avatorRes = GameDocument.Instance.PlayerManager.FindAvatarById(playerInfo.PlayerBaseInfo.Avatar);
            Image_Head.SetSprite(avatorRes);
            TextPower.text = GameDocument.Instance.StrLib[1112] + ": " + playerInfo.PlayerBaseInfo.Power.ToKMString();
            //彩金处理
            var _info = manager.GetLuckyInfo(data.Room.CostIndex);
            if (_info.index == -1)
            {
                GoldEnough = true;
                TextGoldNone.gameObject.SetActive(true);
                consumeBar_ConsumeBar.gameObject.SetActive(false);
            }
            else
            {
                GoldEnough = ResUtil.GetCurResNumber(_info.rewardView) >= _info.rewardView.Num;
                TextGoldNone.gameObject.SetActive(false);
                consumeBar_ConsumeBar.gameObject.SetActive(true);
                consumeBar_ConsumeBar.SetInfo((int)_info.rewardView.Type, _info.rewardView.Id, (int)_info.rewardView.Num, GoldEnough);
            }
            //最高战力4魔灵（改成禁用魔灵显示）
            //petlist = new List<IPetDisplay>();
            //foreach (var pet in playerInfo.Pet)
            //{
            //    petlist.Add(new PetInfo(pet));
            //}
            //petlist = petlist.OrderBy(s => -s.Ability).ToList();
            //for (int i = 0; i < MaxPowers.Count; i++)
            //{
            //    if (i < petlist.Count)
            //    {
            //        MaxPowers[i].gameObject.SetActive(true);
            //        MaxPowers[i].SetPet(petlist[i]);
            //    }
            //    else
            //    {
            //        MaxPowers[i].gameObject.SetActive(false);
            //    }
            //}
            List<PetBaseProperties> disableList = new List<PetBaseProperties>();
            foreach (var petid in data.Room.Blackpet)
            {
                disableList.Add(GameDocument.Instance.ExcelLoader.GetExcelData<PetBaseProperties>()["petid"][petid]);
            }
            for (int i = 0; i < MaxPowers.Count; i++)
            {
                if (i < disableList.Count)
                {
                    MaxPowers[i].gameObject.SetActive(true);
                    MaxPowers[i].SetPet(new PetInfo(disableList[i]));
                }
                else
                {
                    MaxPowers[i].gameObject.SetActive(false);
                }
            }
            //-----//
            TextGoldLimit.text = GameDocument.Instance.StrLib[2017] + ": <color=#E0C2A1>" + data.Room.MinLv.ToString() + "-" + data.Room.MaxLv.ToString() + "</color>";
            //加入按钮状态处理
            if(data.Room.Id == manager.SelfRoom?.Id)
            {
                ButtonEnter_ButtonEx.interactable = true;
            }
            else
            {
                ButtonEnter_ButtonEx.interactable = manager.SelfRoom == null && data.LevelPass && data.ConusmePass && data.TickPass && data.PetPass;
            }
            ButtonEnter_ButtonEx.gameObject.SetActive(data.Room.Fight == 0);
            ButtonLook_ButtonEx.gameObject.SetActive(data.Room.Fight != 0);
            Debug.Log($"{data.Room.Owner.PlayerBaseInfo.PlayerName} {data.Room.Fight}   {data.Room.TotalPower}  {data.Room.TotalLv}");
        }

        private async void OnClick_Enter()
        {
            if (GameDocument.Instance.PrepareWarManager.AllTeams[TeamNumEnum.TneQiecuo] == null || GameDocument.Instance.PrepareWarManager.AllTeams[TeamNumEnum.TneQiecuo].PetMap.FirstOrDefault(s => s != null && s.PetIdx != null) == null)
            {
                TipsView.ShowTipsView("需要先完成编队才可以加入房间");
                //MessageBox.Invoke(GameDocument.Instance.StrLib[333], GameDocument.Instance.StrLib[9311], MessageBox.MessageBoxStyleFlag.BTN_OK, (it) =>
                //{
                //    if (it == MessageBox.MessageBoxStyleFlag.BTN_OK)
                //    {
                //        //是否使用主线编队
                //        var view = GameDocument.Instance.UIManager.ShowUI<PrepareWar>();
                //        view.SetEnterType(BattleSubTypeEnum.BsteCrossArenaPvp, TeamTypeEnum.TteQiecuo);
                //        view.UseMainLineBestTeam();
                //    }
                //});
            }
            else
            {
                if (data.Room.Id == manager.SelfRoom?.Id)
                {
                    //自己的房间直接加入
                    GameDocument.Instance.UIManager.ShowUI<CompareFightRoomView>().InitUI();
                }
                else
                {
                    var petmap = manager.GetSelfPetMap();
                    var skillmap = manager.GetSelfSkillMap();
                    var b = await manager.Send_CS_CrossArenaPvpJoin(data.Room.Id, true, petmap, skillmap);
                    if (b)
                    {
                        GameDocument.Instance.UIManager.ShowUI<CompareFightRoomView>().InitUI();
                    }
                }
            }
        }

        private void OnClick_Array()
        {
            manager.action_LookItemArray?.Invoke(this);
        }

        private void OnClick_Disable()
        {
            manager.action_LookItemDisable?.Invoke(this);
        }

        private void OnClick_Look()
        {
            manager.Send_CS_CrossArenaPvpViewFight(data.Room.Id);
        }
    }
}
