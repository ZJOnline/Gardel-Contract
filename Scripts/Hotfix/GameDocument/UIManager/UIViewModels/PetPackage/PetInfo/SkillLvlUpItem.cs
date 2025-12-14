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
    public partial class SkillLvlUpItem : UIControllerBase, IUIPool<Vector2Int>
    {
        [UIFieldInit("skillItem")]
        public UnityEngine.UI.Image skillItem_Image;
        [UIFieldInit("skillItem")]
        public ETHotfix.PetSkillIconItem skillItem_PetSkillIconItem;
        [UIFieldInit("skillItem")]
        public UnityEngine.UI.LayoutElement skillItem_LayoutElement;
        [UIFieldInit("newMark")]
        public UnityEngine.UI.Image newMark;
        Vector2Int vector2Int;
        protected override void OnAwake()
        {
        }
        protected override void OnShow()
        {
        }
        protected override void OnHide()
        {
        }
        public void SetSkill(PetBaseProperties petConfig, int petLvl, int EvolveLv)
        {
            newMark.gameObject.SetActive(vector2Int.y == 1);
            skillItem_PetSkillIconItem.SetInfo(petConfig, vector2Int.x, petLvl);
        }
        /// <summary>
        /// 
        /// </summary>
        /// <param name="vector2Int">x 为技能index，y 为1表示新技能</param>
        public void PoolSetData(Vector2Int vector2Int)
        {
            this.vector2Int = vector2Int;
        }
    }
}