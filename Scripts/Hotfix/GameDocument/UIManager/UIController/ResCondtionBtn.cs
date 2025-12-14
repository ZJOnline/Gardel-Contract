using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using ETHotfix.GameManager;
using ETModel;
using System.Linq;
using ETHotfix.Proto;
using Excel;
using UnityEngine.UI;
using System;
using GameClass;
using UnityEngine.EventSystems;
using UnityEngine.Events;

namespace ETHotfix
{
    /// <summary>
    /// 资源button （资源不足时，变灰禁用，资源更新时自动改变禁用状态）
    /// </summary>
    public partial class ResCondtionBtn : UIControllerBase
    {
        private BagManager bagManager;
        private PlayerManager playerManager;
        public List<List<int>> resList = new List<List<int>>();
        RewardView rewardView = new RewardView(0, 0, 0);
        public EnumFunction enumFunction;
        [UIFieldInit("button")]
        Button button;
        EventTrigger eventTrigger;
        bool isPetCondition = false;
        string text;
        bool isResEngouh = true;
        bool isLvlEngouh = true;
        
        protected override void OnAwake()
        {
            bagManager = GameDocument.Instance.BagManager;
            playerManager = GameDocument.Instance.PlayerManager;
            eventTrigger = gameObject.GetComponent<EventTrigger>();
            if (eventTrigger == null)
                eventTrigger = gameObject.AddComponent<EventTrigger>();

            EventTrigger.Entry entry = new EventTrigger.Entry()
            {
                eventID = EventTriggerType.PointerClick
            };
            entry.callback.AddListener(new UnityAction<BaseEventData>(OnEventTriggerClick));
            eventTrigger.triggers.Add(entry);           
        }

        private void OnEventTriggerClick(BaseEventData arg0)
        {
            ShowTip();
        }

        protected override void OnShow()
        {
            base.OnShow();
            RefreshView();
            playerManager.OnMoneyUpdate += CurrecyBar_OnGoldUpdate;
            playerManager.OnLevelUpdate += PlayerManager_OnLevelUpdate;
            bagManager.OnBagUpdate += RefreshView;
        }


        protected override void OnHide()
        {
            base.OnHide();
            playerManager.OnMoneyUpdate -= CurrecyBar_OnGoldUpdate;
            playerManager.OnLevelUpdate -= PlayerManager_OnLevelUpdate;
            bagManager.OnBagUpdate -= RefreshView;
        }
        private void CurrecyBar_OnGoldUpdate(MoneyType moneyType, long num, long oldNum)
        {
            RefreshView();
        }

        public void RefreshView()
        {
            if (isPetCondition)
                return;
            isResEngouh = true;
            isLvlEngouh = true;
            //foreach (List<int> list in resList)
            //{
            //    if (!ResUtil.EnoughRes(list))
            //    {
            //        isResEngouh = false;
            //        break;
            //    }
            //}
            if (enumFunction != EnumFunction.NullFuntion && (GameDocument.Instance.PlayerManager.FunctionLockStatus(enumFunction)))
            {
                isLvlEngouh = false;
            }
            if (isResEngouh && isLvlEngouh)
            {
                button.interactable = true;
                button.enabled = true;
                eventTrigger.enabled = false;
            }
            else
            {
                button.interactable = false;
                button.enabled = false;
                eventTrigger.enabled = true;
            }
        }
        public void ShowTip()
        {
            if (!isLvlEngouh)
            {
                TipsView.ShowTipsView(string.Format(GameDocument.Instance.StrLib[1080], CommonTools.GetUnlockTip(enumFunction)));
                return;
            }
            if (!isResEngouh)
            {
                TipsView.ShowTipsView(GameDocument.Instance.StrLib[10062]);
                return;
            }
        }
        public void SetCfgInfo(List<List<int>> list, EnumFunction enumFunction = EnumFunction.NullFuntion)
        {
            resList = list;
            this.enumFunction = enumFunction;
            RefreshView();
        }
        //public void SetPetData(List<List<int>> conditionPets, EnumFunction enumFunction = EnumFunction.NullFuntion)
        //{
        //    isPetCondition = true;
        //    foreach (List<int> consumPet in conditionPets)
        //    {
        //        int type = consumPet[0];
        //        int petBookId = 0;
        //        int petCount = 0;
        //        if (type == PetConst.SPECIFIED_PET)//id指定宠物
        //        {
        //            petBookId = consumPet[1];
        //        }
        //        else if (type == PetConst.CONDITON_PET)
        //        {
        //            //符合条件宠物
        //        }
        //        if (petBookId != 0)
        //        {
        //            GameDocument.Instance.PetViewManager.PetDataInfo.Where((it) => (it.petProto.PetBookId == petBookId) && (it.petProto.PetStar >= consumPet[2])).Count();
        //            if (petCount < consumPet[3])
        //            {
        //                button.interactable = false;
        //                return;
        //            }
        //        }
        //        else//{101,宠物最低需求品质,宠物需求星级,宠物族群,宠物数量}
        //        {
        //            GameDocument.Instance.PetViewManager.PetDataInfo.Where((it) => (it.petConfig.petrarity >= consumPet[1]) && (it.petProto.PetStar >= consumPet[2]) && (it.petConfig.pettype == consumPet[3])).Count();
        //            if (petCount < consumPet[4])
        //            {
        //                button.interactable = false;
        //                return;
        //            }
        //        }

        //    }
        //    button.interactable = true;
        //    this.enumFunction = enumFunction;
        //}
        private void PlayerManager_OnLevelUpdate()
        {
            RefreshView();
        }
    }
}