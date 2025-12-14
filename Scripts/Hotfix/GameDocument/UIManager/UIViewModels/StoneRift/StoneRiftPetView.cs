using UnityEngine;
using UnityEngine.UI;
using ETModel;
using ETHotfix.GameManager;
using ETHotfix.Proto;
using GameClass;
using System.Collections.Generic;
using Excel;
using System.Linq;
using System;

namespace ETHotfix
{
    [UIViewModel("StoneRiftPetView", EnumUIType.Window)]
    public partial class StoneRiftPetView : UIViewModelBase
    {

        private SRPV_Item selectItem;
        private string curPetId;        //当前服务器存的petid
        private Action<PetInfo> chooseCall;

        protected override void OnAwake()
        {
            Btn_Close.onClick.Add(Hide);
            ButtonSure_ButtonEx.onClick.Add(OnClick_Sure);
        }

        protected override void OnShow()
        {
            petType_PetTypeCurrecy.ChoesAction += OnChooseAction;
        }

        public void Init(string petid, Action<PetInfo> _chooseCall)
        {
            curPetId = petid;
            chooseCall = _chooseCall;
            petType_PetTypeCurrecy.SetType(PetType.All, true);
            petType_PetTypeCurrecy.All.ChoesIt(true);
        }

        protected override void OnHide()
        {
            petType_PetTypeCurrecy.ChoesAction -= OnChooseAction;
        }

        private void OnChooseAction(PetType _type)
        {
            selectItem = null;
            ButtonSure_ButtonEx.interactable = false;
            var selfpetlist = GameDocument.Instance.PetViewManager.PetDataInfoDic.Values.ToList();
            List<PetInfo> petlist = null;
            switch (_type)
            {
                case PetType.All:
                    petlist = selfpetlist.FindAll(s => s.PetConfig.showmap == 1);
                    break;
                case PetType.Nature:
                case PetType.Wild:
                case PetType.Abyss:
                case PetType.Hell:
                    petlist = selfpetlist.FindAll(s => s.PetConfig.pettype == (int)_type && s.PetConfig.showmap == 1);
                    break;
                default:
                    break;
            }
            petlist = petlist.OrderBy(s => -s.PetConfig.startrarity).ToList();
            ScrollView_LoopListView.UpdateList<PetInfo, SRPV_Item>(this, petlist, (item) =>
            {
                item.clickAction = OnItemClick;
                if (item.petInfo.InsId == curPetId)
                {
                    OnItemClick(item);
                }
            });
        }

        private void OnItemClick(SRPV_Item item)
        {
            if(selectItem != null)
            {
                selectItem.ShowMask(false);
            }
            selectItem = item;
            selectItem.ShowMask(true);
            ButtonSure_ButtonEx.interactable = selectItem != null;
        }

        private void OnClick_Sure()
        {
            chooseCall?.Invoke(selectItem.petInfo);
            Hide();
        }
    }
}
