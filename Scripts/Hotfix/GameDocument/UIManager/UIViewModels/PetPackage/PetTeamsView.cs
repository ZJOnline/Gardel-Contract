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

namespace ETHotfix
{
    [UIViewModel("PetTeamsView", EnumUIType.Window)]
    public partial class PetTeamsView : UIViewModelBase
    {
        List<string> tips = new List<string>();
        protected override void OnAwake()
        {
        }
        protected override void OnShow()
        {
        }
        protected override void OnHide()
        {
        }
        public void SetInfo(PetInfo petInfo)
        {
            List<int> teamNumbers = GameDocument.Instance.PrepareWarManager.GetTeamNumberByPetId(petInfo.InsId);
            tips.Clear();
            foreach (var number in teamNumbers)
            {
                var teamName = GameDocument.Instance.PrepareWarManager.FindTeamNumberNameByTeamNumber(number);
                if (!string.IsNullOrEmpty(teamName))
                {
                    tips.Add(teamName);
                }
            }
            AutoHeightTipControl.StartChangeSize();
            bigNode_PetTeamsItemControl.SetData(tips);
            smallNode_PetTeamsItemControl.SetData(tips);
        }
    }
}