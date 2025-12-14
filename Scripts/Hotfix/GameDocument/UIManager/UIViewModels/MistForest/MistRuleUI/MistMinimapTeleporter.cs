/* ========================================================================
* 【本类功能概述】
* 
* 作者：zxl 时间：2022/1/18 16:31:37
* 文件名：MistMinimapTeleporter
* 版本：V1.0.1
*
* 修改者： 时间： 
* 修改说明：
* ========================================================================
*/

using ETHotfix.GameManager;
using ETHotfix.Proto;
using ETModel;
using Excel;
using GameClass;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.UI;

namespace ETHotfix
{
    public class MistTeleporter
    {
        public int id;
        public Vector3 Pos;

        public MistTeleporter(int id, List<int> it, Vector2 mapScaleFactor)
        {
            var pos = MistUnit.GridPos2UnityPos(new Vector2Int(it[0], it[1]));
            Pos = new Vector3(pos.x * mapScaleFactor.x, pos.y * mapScaleFactor.y, 0);
            this.id = id;
        }
    }
    /// <summary>
    /// 【本类功能简述】
    /// </summary>
    public class MistMinimapTeleporter : UIControllerBase, IUIPool<MistTeleporter>
    {
        [UIFieldInit("Icon")]
        public CImage Icon_Image;
        [UIFieldInit("Icon")]
        public ButtonEx Icon_ButtonEx;
        MistTeleporter m_data;
        GameManager.MistRule.CommonRule commonRule;
        ETModel.Proto.MistVipSkillData skillData;
        protected override void OnAwake()
        {
            commonRule = GameDocument.Instance.MistBattleManager.RuleLoader.CommonRule;
            Icon_ButtonEx.onClick.Add(OnTransfer);
        }
        protected override void OnShow()
        {
            EventManager.Regist(HotfixEventId.UseMistSkill, OnUseSkill);
        }

        private void OnUseSkill(object skill,object useSkill)
        {
            if (skill is int skillId && skillId == skillData.SkillId)
            {
                var view = GameDocument.Instance.UIManager.GetUIViewModel<MistForestMinimapView>();
                if (view.UIState == EnumViewState.Shown)
                {
                    view.Hide();
                }
            }
        }

        protected override void OnHide()
        {
            EventManager.UnRegist(HotfixEventId.UseMistSkill, OnUseSkill);
        }
        private void OnTransfer()
        {
            commonRule.UseMistVipSkill(skillData.SkillId, m_data.id.ToString());
            Debug.Log("传送到=>" + m_data.id);
        }


        public void PoolSetData(MistTeleporter data)
        {
            skillData = commonRule.GetSkillByType(MistSkillType.Transfer);
            m_data = data;
            gameObject.transform.localPosition = data.Pos;
        }
    }
}