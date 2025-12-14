/* ========================================================================
* 由于策划经常修改宠物升级条件所以写了宠物升级条件类，来满足经常改变条件的情况
* 
* 作者：zxl 时间：2021/11/16 17:33:01
* 文件名：PetLvlCondition
* 版本：V1.0.1
*
* 修改者： 时间： 
* 修改说明：
* ========================================================================
*/

using ETHotfix.GameManager;
using ETHotfix.PetUtils;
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
    public class PetLvlUpConditionAgent : PetLvlCondition
    {
        public static PetLvlUpConditionAgent Ins
        {
            get
            {
                if (m_ins == null)
                    m_ins = new PetLvlUpConditionAgent();
                return m_ins;
            }
        }
        private static PetLvlUpConditionAgent m_ins;
        public PetLvlUpConditionAgent()
        {
            AddChild(new PetLvlUp_RarityCodition());
            AddChild(new PetLvlUp_CouponCondition());
        }
    }

    /// <summary>
    /// 宠物升级条件数据
    /// </summary>
    public abstract class PetLvlCondition
    {
        public PetInfo PetInfo => m_PetInfo;
     
        private PetInfo m_PetInfo;
        private bool m_needTipShow;
        public virtual List<PetLvlCondition> ChildConditions => m_ChildConditions;
        private List<PetLvlCondition> m_ChildConditions;
        const int invalidNumber = int.MaxValue;

        public virtual bool IsCondition(string petId, int targetLvl, bool needTipShow = false)
        {
            if (ChildConditions == null)
            {
                return false;
            }
            else
            {
                SetPetInfo(petId);
                m_needTipShow = needTipShow;
                foreach (var item in ChildConditions)
                {
                    if (!item.IsCondition(petId, targetLvl, needTipShow))
                    {
                        if (m_needTipShow)
                        {
                            item.ShowLackTip();
                        }
                        return false;
                    }
                }
                return true;
            }
        }
        /// <summary>
        /// 符合条件能够到达的最大等级,取所有条件中最小的值
        /// </summary>
        /// <param name="petId"></param>
        /// <returns></returns>
        public virtual int GetMaxLvl(string petId)
        {
            if (ChildConditions == null)
                return invalidNumber;
            SetPetInfo(petId);
            if (PetInfo == null)
                return invalidNumber;
            int minLvl = int.MaxValue;
            foreach (var item in ChildConditions)
            {
                int maxLvl = item.GetMaxLvl(petId);
                if (maxLvl == invalidNumber)
                    continue;
                if (minLvl > maxLvl)
                {
                    minLvl = maxLvl;
                }
            }
            return minLvl;
        }

        protected void SetPetInfo(string petId)
        {
            m_PetInfo = GameDocument.Instance.PetViewManager.FindPetInfoByIdx(petId);
            if (m_PetInfo == null)
            {
                Debug.LogError("宠物已被删除？？");
            }
        }
        public void AddChild(PetLvlCondition condition)
        {
            if (m_ChildConditions == null)
            {
                m_ChildConditions = new List<PetLvlCondition>();
            }
            m_ChildConditions.Add(condition);
        }
        public virtual void ShowLackTip() { }

    }
    /// <summary>
    /// 宠物升级条件代理
    /// </summary>
    /// <summary>
    /// 宠物升级品质需求
    /// </summary>
    public class PetLvlUp_RarityCodition : PetLvlCondition
    {
        public override bool IsCondition(string petId, int targetLvl, bool needTipShow = false)
        {
            var maxLvl = GetMaxLvl(petId);
            return maxLvl >= targetLvl;
        }
        public override int GetMaxLvl(string petId)
        {
            int maxLvl = base.GetMaxLvl(petId);
            SetPetInfo(petId);
            if (PetInfo != null)
            {
                m_rairty = GameDocument.Instance.PetViewManager.FindPetInfoByIdx(petId).Rarity;
                return Mathf.Min(maxLvl, m_rairty.GetPetMaxLvlByRarity());
            }
            return 0;
        }

        private int m_rairty;
        public override void ShowLackTip()
        {
            TipsView.ShowTipsView(GameDocument.Instance.StrLib[1034]);
        }
    }
    /// <summary>
    /// 宠物升级需要的水晶编队
    /// </summary>
    public class PetLvlUp_CouponCondition : PetLvlCondition
    {

        public override bool IsCondition(string petId, int targetLvl, bool needTipShow = false)
        {

            var maxLvl = GetMaxLvl(petId);
            return maxLvl >= targetLvl;
        }
        public override int GetMaxLvl(string petId)
        {
            int maxLvl = base.GetMaxLvl(petId);
            SetPetInfo(petId);
            if (PetInfo != null)
            {
                var currentLvl = PetInfo.Level;
                return Mathf.Min(maxLvl, GameDocument.Instance.PetViewManager.GetMaxlLvlCouponLimit(currentLvl));
            }
            return 0;
        }

        public override void ShowLackTip()
        {
            TipsView.ShowTipsView(GameDocument.Instance.StrLib[7608]);
            GameDocument.Instance.UIManager.ShowUI<CouponTeamView>();
        }
    }

}