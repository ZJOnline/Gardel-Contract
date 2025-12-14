using UnityEngine;
using UnityEngine.UI;
using ETModel;
using ETHotfix.GameManager;
using ETHotfix.Proto;
using GameClass;
using System;
using System.Text;

namespace ETHotfix
{
    [UIViewModel("ArtifactSkillIntroView", EnumUIType.Window)]
    public partial class ArtifactSkillIntroView : UIViewModelBase
    {
        public static readonly Color GrayColor = (0x8e8e8eff).Hex2Color();
        public static readonly Color DarkRedColor = (0xb11f1fff).Hex2Color();
        public static readonly Color GreenColor = ((uint)0x14ff0eff).Hex2Color();

        public void SetData(ArtifactObject dataContext)
        {
            var skill = dataContext.SkillInfo;
            var firstLvStarConfId = dataContext.Conf.starconfgid[1];

            //设置技能名称
            if (dataContext.IsLocked)
                skillNameTxt.text = $"{GameDocument.Instance.StrLib[skill.SkillConf.name]}({GameDocument.Instance.StrLib[3548]})";
            else
                skillNameTxt.text = $"{GameDocument.Instance.StrLib[skill.SkillConf.name]}({CommonTools.GetLvlString(skill.SkillLevel)})";

            //设置技能一级描述
            SkillDetailTxt.text = skill.GetSkillDetail_Level(firstLvStarConfId);

            StringBuilder sb = new StringBuilder();
            //从2级开始,设置分级技能描述
            for (int i = 2; i < dataContext.Conf.starconfgid.Count; i++)
            {
                int detailLv = i;
                string str_detail_lv = string.Format(GameDocument.Instance.StrLib[3550], CommonTools.GetLvlString(detailLv));
                str_detail_lv += skill.GetSkillDetail_Level(dataContext.Conf.starconfgid[i]);
                if (detailLv <= skill.SkillLevel)
                    str_detail_lv = str_detail_lv.SetColor(GreenColor);
                else
                {
                    str_detail_lv = str_detail_lv.SetColor(GrayColor);
                    str_detail_lv += string.Format(GameDocument.Instance.StrLib[3549],
                        GameDocument.Instance.StrLib[dataContext.Conf.name],
                        detailLv)
                        .SetColor(DarkRedColor);
                }

                sb.AppendLine(str_detail_lv);
            }
            skillLvDetailTxt_Text.text = sb.ToString();
        }
    }
}
