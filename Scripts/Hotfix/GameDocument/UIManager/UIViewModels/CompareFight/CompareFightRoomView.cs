using UnityEngine;
using UnityEngine.UI;
using ETModel;
using ETHotfix.GameManager;
using ETHotfix.Proto;
using GameClass;
using System.Collections.Generic;
using System.Linq;
using Excel;
using Google.Protobuf.Collections;
using System.Threading.Tasks;

namespace ETHotfix
{
    [UIViewModel("CompareFightRoomView", EnumUIType.Window)]
    public partial class CompareFightRoomView : UIViewModelBase
    {

        CompareFightManager manager => GameDocument.Instance.CompareFightManager;

        protected override void OnAwake()
        {
            Mask.EnableRaycast = false;
            Btn_Close.onClick.Add(OnClose);
            BtnReadyLeft_ButtonEx.onClick.Add(OnLeftReady);
            BtnSetLeft_ButtonEx.onClick.Add(OnLeftSet);
            BtnReadyRight_ButtonEx.onClick.Add(OnRightReady);
            BtnSetRight_ButtonEx.onClick.Add(OnRighrSet);
            ButtonKick_ButtonEx.onClick.Add(OnClick_Kick);
            ButtonDelete_ButtonEx.onClick.Add(OnClick_Delete);
            ButtonYaoqing_ButtonEx.onClick.Add(OnClick_Yaoqing);
        }

        protected override void OnShow()
        {
            manager.action_UpdateRoom += OnUpdateRoom;
            manager.action_RoomDelete += OnRoomDelete;
            manager.action_BeKick += OnAtterKick;
        }

        public void InitUI()
        {
            //先检查一下房间数据
            if (manager.SelfRoom == null)
            {
                Debug.LogError("没有自己的房间数据");
                Hide();
                return;
            }
            ShowOwnerInfo();
            ShowOtherInfo();
            ShowRoomInfo();
            SetButtonState();
        }

        private void ShowOwnerInfo()
        {
            TextNameLeft.text = manager.SelfRoom.Owner.PlayerBaseInfo.PlayerName;
            TeamInfo teaminfo = manager.SelfRoom.Owner.TeamInfo;
            Dictionary<string, Pet> petdic = manager.GetPetDic(manager.SelfRoom.Owner.Pet);
            LayoutLeft.SetInfo(teaminfo, petdic);
        }

        private void ShowOtherInfo()
        {
            if (!string.IsNullOrEmpty(manager.SelfRoom.Atter?.PlayerBaseInfo?.PlayerId))
            {
                TextNameRight.text = manager.SelfRoom.Atter?.PlayerBaseInfo?.PlayerName;
                TeamInfo teaminfo = manager.SelfRoom.Atter?.TeamInfo;
                Dictionary<string, Pet> petdic = manager.GetPetDic(manager.SelfRoom.Atter?.Pet);
                LayoutRight.SetInfo(teaminfo, petdic);
            }
            else
            {
                TextNameRight.text = "";
                LayoutRight.ShowDefauleUI();
            }
        }

        private void ShowRoomInfo()
        {
            var _info = GameDocument.Instance.CompareFightManager.GetLuckyInfo(manager.SelfRoom.CostIndex);
            if (_info.index == -1)
            {
                ImageIcon.SetSprite(_info.rewardView.Icon);
                LabelNum_Text.text = "0";
            }
            else
            {
                ImageIcon.SetSprite(_info.rewardView.Icon);
                LabelNum_Text.text = _info.rewardView.Num.ToKMString();
            }
            TextLevel.text = manager.SelfRoom.MinLv.ToKMString() + " - " + manager.SelfRoom.MaxLv.ToKMString();
            //禁用魔灵处理
            List<PetBaseProperties> disableList = new List<PetBaseProperties>();
            foreach (var index in manager.SelfRoom.Blackpet)
            {
                disableList.Add(GameDocument.Instance.ExcelLoader.GetExcelData<PetBaseProperties>()["petid"][index]);
            }
            DisableGoup_UIControlPool.UpdateList<PetBaseProperties, CFPetDisableItem>(disableList);
        }

        private void SetButtonState()
        {
            BtnReadyLeft_ButtonEx.gameObject.SetActive(manager.SelfRoomOwner);
            TextReadyLeft.text = manager.SelfRoom.Owner.Ready == 0 ? GameDocument.Instance.StrLib[100010050] : GameDocument.Instance.StrLib[100010049];
            BtnSetLeft_ButtonEx.gameObject.SetActive(false/*manager.SelfRoomOwner*/);
            BtnReadyRight_ButtonEx.gameObject.SetActive(manager.SelfRoomAtter);
            if (manager.SelfRoomAtter)
            {
                TextReadyRight.text = manager.SelfRoom.Atter?.Ready == 0 ? GameDocument.Instance.StrLib[100010050] : GameDocument.Instance.StrLib[100010049];
            }
            BtnSetRight_ButtonEx.gameObject.SetActive(false/*manager.SelfRoomAtter*/);
            ButtonKick_ButtonEx.gameObject.SetActive(manager.SelfRoomOwner);
            ButtonKick_ButtonEx.interactable = !string.IsNullOrEmpty(manager.SelfRoom.Atter?.PlayerBaseInfo?.PlayerId);
            ButtonDelete_ButtonEx.gameObject.SetActive(manager.SelfRoomOwner);
            ButtonYaoqing_ButtonEx.gameObject.SetActive(manager.SelfRoomOwner);
        }

        private void OnUpdateRoom()
        {
            InitUI();
        }

        private void OnRoomDelete()
        {
            //TipsView.ShowTipsView("房间已被解散");
            Hide();
        }

        private void OnAtterKick()
        {
            TipsView.ShowTipsView(GameDocument.Instance.StrLib[100010066]);
            Hide();
        }

        protected override void OnHide()
        {
            manager.action_UpdateRoom -= OnUpdateRoom;
            manager.action_RoomDelete -= OnRoomDelete;
            manager.action_BeKick -= OnAtterKick;
        }

        #region 按钮点击事件处理
        private async void OnClose()
        {
            if (manager.SelfRoomAtter)
            {
                var b = await manager.Send_CS_CrossArenaPvpJoin(manager.SelfRoom.Id, false, new RepeatedField<PositionPetMap>(), new RepeatedField<SkillMap>());
                if (b)
                {
                    Hide();
                }
            }
            else
            {
                Hide();
            }
        }

        private async void OnLeftReady()
        {
            var b = await manager.Send_CS_CrossArenaPvpReady(manager.SelfRoom.Id, manager.SelfRoom.Owner.Ready == 0 ? false : true);
            if (b)
            {
                TextReadyLeft.text = manager.SelfRoom.Owner.Ready == 0 ? GameDocument.Instance.StrLib[100010050] : GameDocument.Instance.StrLib[100010049];
            }
        }

        private async void OnLeftSet()
        {
            //返回创建界面
            GameDocument.Instance.UIManager.ShowUI<CompareFightCreateView>().InitUI(manager.SelfRoom.Id);
            Hide();
        }

        private async void OnRightReady()
        {
            var b = await manager.Send_CS_CrossArenaPvpReady(manager.SelfRoom.Id, manager.SelfRoom.Atter?.Ready == 0 ? false : true);
            if (b)
            {
                TextReadyRight.text = manager.SelfRoom.Atter?.Ready == 0 ? GameDocument.Instance.StrLib[100010050] : GameDocument.Instance.StrLib[100010049];
            }
        }

        private async void OnRighrSet()
        {
            //var view = GameDocument.Instance.UIManager.ShowUI<CompareSetTeamView>();
            //view.SetEnterType(BattleSubTypeEnum.BsteCrossArenaPvp, TeamTypeEnum.TteQiecuo, OnSaveTempData, OnSetTeamClose);
            GameDocument.Instance.UIManager.ShowUI<TempTeamView>().Init(BattleSubTypeEnum.BsteCrossArenaPvp, TeamNumEnum.TneQiecuo, OnSaveTempData, OnSetTeamClose);
        }

        private async void OnClick_Kick()
        {
            var b = await manager.Send_CS_CrossArenaPvpKick(manager.SelfRoom.Id);
            if (b)
            {
                OnShow();
            }
        }

        private async void OnClick_Delete()
        {
            var b = await manager.Send_CS_CrossArenaPvpClose(manager.SelfRoom.Id);
            if (b)
            {
                Hide();
            }
        }

        private async void OnClick_Yaoqing()
        {
            //邀请待处理
            GameDocument.Instance.UIManager.ShowUI<CompareInviteView>();
        }
        #endregion

        #region 成员重新编队临时数据
        private bool OnSaveTempData(TeamNumEnum teamnum, RepeatedField<PositionPetMap> petmap, RepeatedField<SkillMap> skillmap, long power)
        {
            List<int> petidInMap = new List<int>();
            foreach (var pmap in petmap)
            {
                foreach (var pet in manager.SelfRoom.Atter.Pet)
                {
                    if(pmap.PetIdx == pet.Id)
                    {
                        petidInMap.Add(pet.PetBookId);
                        break;
                    }
                }
            }
            bool backPet = false;
            for (int i = 0; i < petidInMap.Count; i++)
            {
                if (manager.SelfRoom.Blackpet.Contains(petidInMap[i]))
                {
                    backPet = true;
                    break;
                }
            }
            if (backPet)
            {
                TipsView.ShowTipsView(GameDocument.Instance.StrLib[100010084]);
                return false;
            }
            return true;
            ////判断战力区间
            //if (manager.SelfRoom.MinPower <= power && power <= manager.SelfRoom.MaxPower)
            //{
            //    return true;
            //}
            //else
            //{
            //    TipsView.ShowTipsView(GameDocument.Instance.StrLib[100010072]);
            //    return false;
            //}
        }

        private async void OnSetTeamClose()
        {
            var tempdata = GameDocument.Instance.TempTeamManager.GetTempTeamData(TeamNumEnum.TneQiecuo);
            if (tempdata != null)
            {
                var b = await manager.Send_CS_CrossArenaPvpJoin(manager.SelfRoom.Id, true, tempdata.petMap, tempdata.skillMap);
                if (b)
                {
                    //刷新界面走更新包 但是重新加入成功需要保存临时编队到服务器成为正式编队
                    await GameDocument.Instance.TempTeamManager.SaveTeamDataToServer(tempdata.teamNum);
                }
            }
        }
        #endregion
    }
}
