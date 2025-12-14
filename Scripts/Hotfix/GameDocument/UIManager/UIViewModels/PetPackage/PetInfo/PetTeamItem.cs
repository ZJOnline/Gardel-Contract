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
using ETHotfix.PetUtils;
namespace ETHotfix
{
    public partial class PetTeamItem : UIControllerBase
    {
        [UIFieldInit("layout")]
        public UnityEngine.UI.VerticalLayoutGroup layout_VerticalLayoutGroup;
        [UIFieldInit("layout")]
        public ETHotfix.UIControlPool layout_UIControlPool;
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
        public void SetPetInfo(PetInfo petInfo)
        {
            List<int> teamNumbers = GameDocument.Instance.PrepareWarManager.GetTeamNumberByPetId(petInfo.InsId);
            tips.Clear();
            foreach (var number in teamNumbers)
            {
                tips.Add(GameDocument.Instance.PrepareWarManager.FindTeamNumberNameByTeamNumber(number));
            }
            layout_UIControlPool.UpdateList<string, PetTeamTip>(tips);
        }
    }
}