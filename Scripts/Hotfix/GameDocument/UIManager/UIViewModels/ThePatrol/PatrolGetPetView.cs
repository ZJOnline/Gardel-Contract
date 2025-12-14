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
using ETHotfix.PetUtils;
using FightLogic_Hotfix.Scripts.Core.Config;
using GameClass;
using Google.Protobuf.Collections;

namespace ETHotfix
{
    /// <summary>
    /// 魔灵密室
    /// </summary>
    [UIViewModel("PatrolGetPetView", EnumUIType.Window)]
    public partial class PatrolGetPetView : UIViewModelBase
    {
        public Action<PatrolChamberEvent> ClickSureCallback;
        protected override void OnAwake()
        {
            Btn_Close.onClick.Add(Hide);
            Btn_Ok_ButtonEx.onClick.Add(OnOk);
        }
        protected override void OnHide()
        {
            PatrolGetPetItem.RestChoesPet();
        }
        private void OnOk()
        {
            if (PatrolGetPetItem.ChoesPet != null)
            {
                ClickSureCallback?.Invoke(PatrolGetPetItem.ChoesPet.ChamberEventIndex);
                Hide();
            }
            else
            {
                TipsView.ShowTipsView(GameDocument.Instance.StrLib[1099]);
            }
        }
        public void SetPetInfos(PatrolPoint point, RepeatedField<Pet> petInfos,PatrolChamber chamber)
        {
            for (int i = 0; i < pets.Count; i++)
            {
                pets[i].SetPetInfo(PatrolChamberEvent.Chamber1 + i, petInfos[i], chamber);
            }
        }

        public void SetPetInfos(PatrolChamber chamber)
        {
            Tip.text = GameDocument.Instance.StrLib[9469].Format(LogicConfigManager.Instance.GameConfig.trainhelpcount);
            for (int i = 0; i < pets.Count; i++)
            {
                if (i < chamber.PetList.count)
                {
                    pets[i].SetPetInfo(i, chamber);
                }
                else
                {
                    pets[i].Hide();
                }
            }            
        }
    }
}