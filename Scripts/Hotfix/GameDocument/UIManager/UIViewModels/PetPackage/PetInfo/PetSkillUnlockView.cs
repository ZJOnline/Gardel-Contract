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
    [UIViewModel("PetSkillUnlockView", EnumUIType.Window)]
    public partial class PetSkillUnlockView : UIViewModelBase
    {
        protected override void OnAwake()
        {
        }
        protected override void OnShow()
        {
        }
        protected override void OnHide()
        {
            skills.Clear();
        }
        List<Vector2Int> skills = new List<Vector2Int>();
        public void SetInfo(int id, int lvl)
        {
            skills.Add(new Vector2Int(id, lvl));
            skillNodes_UIControlPool.UpdateList<Vector2Int, PetUnlockSkillItem>(skills);
        }
    }
}