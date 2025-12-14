using GameClass;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using ETModel;
using ETHotfix.GameManager;
using ETHotfix.Proto;
using Excel;
using System;

namespace ETHotfix
{
    [Obsolete("废弃")]
    [UIViewModel("PrepareWarPlayerSkill", EnumUIType.Window)]
    public partial class PrepareWarPlayerSkill : UIViewModelBase
    {
        List<PrepareWarPlayerSkillItem> prepareWarPlayerSkillItems;
        private PrepareWarManager manager;
        private int CurPos;
        private PrepareWarPlayerSkillItem SelectItem;
        private TeamNumEnum teamNum;
        private PrepareWarSkillItem skill1;
        private PrepareWarSkillItem skill2;
        private Action endAction;
        private List<PrepareWarSkillItem> prepareWarSkills=new List<PrepareWarSkillItem> ();
        protected override void OnAwake()
        {
            Close_ButtonEx.onClick.Add(() => { Hide(); });
            prepareWarPlayerSkillItems = new List<PrepareWarPlayerSkillItem>();
            prepareWarPlayerSkillItems.Add(SkillItem_PrepareWarPlayerSkillItem);
            prepareWarPlayerSkillItems.Add(SkillItem1_PrepareWarPlayerSkillItem);
            prepareWarPlayerSkillItems.Add(SkillItem2_PrepareWarPlayerSkillItem);
            prepareWarPlayerSkillItems.Add(SkillItem3_PrepareWarPlayerSkillItem);
            prepareWarPlayerSkillItems.Add(SkillItem4_PrepareWarPlayerSkillItem);
            prepareWarPlayerSkillItems.Add(SkillItem5_PrepareWarPlayerSkillItem);
            prepareWarSkills.Add(skill1);
            prepareWarSkills.Add(skill2);
        }

        protected override void OnShow()
        {
            manager = GameDocument.Instance.PrepareWarManager;
            if (manager != null)
            {
                var temp = new List<Playerskill>(manager.AllSkillConfig);
                for (int i = 0; i < temp.Count; i++)
                {
                    if (i < prepareWarPlayerSkillItems.Count)
                    {
                        prepareWarPlayerSkillItems[i].SetData(temp[i],i== prepareWarPlayerSkillItems.Count-1);
                        prepareWarPlayerSkillItems[i].action = OnClickSkillItem;
                    }
                }
            }
        }

        public void SetData(int pos, PrepareWarSkillItem iSkill1, PrepareWarSkillItem iSkill2, TeamNumEnum iteamNum,Action action)
        {
            endAction = action;
            CurPos = pos;
            teamNum = iteamNum;
            skill1 = iSkill1;
            skill2 = iSkill2;
            if (iSkill1.SkillId != 0 || iSkill2.SkillId != 0)
            {
                foreach (var item in prepareWarPlayerSkillItems)
                {
                    item.SelectImage.gameObject.SetActive(CurPos == 1 && item.CurSkill.id == iSkill1.SkillId
                        || CurPos == 2 && item.CurSkill.id == skill2.SkillId);
                    if (CurPos == 1 && item.CurSkill.id == skill1.SkillId
                        || CurPos == 2 && item.CurSkill.id == skill2.SkillId)
                    {
                        SelectItem = item;
                    }
                    item.UnSelect.gameObject.SetActive(CurPos == 1 && item.CurSkill.id == skill2.SkillId
                       || CurPos == 2 && item.CurSkill.id == skill1.SkillId);
                }
            }

        }

        protected override void OnHide()
        {
            endAction.Invoke();
        }

        private void OnClickSkillItem(PrepareWarPlayerSkillItem skillItem)
        {
            var player = GameDocument.Instance.PlayerManager;
            if (GameDocument.Instance.PlayerManager.IsPlayerSkillUnLock(skillItem.CurSkill.id))
            {
                if (CurPos == 1&& skillItem.CurSkill.id == skill2.SkillId ||
                    CurPos == 2 && skillItem.CurSkill.id == skill1.SkillId)
                {
                    TipsView.ShowTipsView(GameDocument.Instance.StrLib[129]);
                    return;
                }
                if (SelectItem != null)
                {
                    SelectItem.SelectImage.gameObject.SetActive(false);
                }
                if (skillItem != null)
                {
                    skillItem.SelectImage.gameObject.SetActive(true);
                    SelectItem = skillItem;
                }
                AudioManager.PlaySound(90);
                if (CurPos == 1)
                {
                    skill1.setSkill(skillItem.CurSkill.id, prepareWarSkills,true);
                }
                else
                {
                    skill2.setSkill(skillItem.CurSkill.id, prepareWarSkills, true);
                }
           
               // GameDocument.Instance.GetManager<PrepareWarManager>().SetPlayerSkill(skillItem.CurSkill.id, (TeamSkillPositionEnum)CurPos, teamNum);
                Hide();
            }
            else
            {
                TipsView.ShowTipsView(string.Format(GameDocument.Instance.StrLib[127], skillItem.CurSkill.unlock));
            }

        }
    }

}

