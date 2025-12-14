/* ========================================================================
* 【本类功能概述】
* 
* 作者：zxl 时间：2022/1/19 17:35:00
* 文件名：MistRuleUI_SkillGroup
* 版本：V1.0.1
*
* 修改者： 时间： 
* 修改说明：
* ========================================================================
*/

using ETHotfix.GameManager;
using ETHotfix.Proto;
using ETModel;
using ETModel.Proto;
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
    public class MistSkillData
    {
        public MistVipSkillData Proto;
        public MistPlayerSkillCfg Cfg;
    }
    /// <summary>
    /// 迷雾森林技能
    /// </summary>
    public class MistRuleUI_SkillGroup : UIControllerBase, IMistRuleUI
    {
        [UIFieldInit("root")]
        public UnityEngine.UI.HorizontalLayoutGroup root_HorizontalLayoutGroup;
        [UIFieldInit("root")]
        public ETHotfix.UIControlPool root_UIControlPool;

        [UISerializable]
        int groupId;
        List<MistSkillData> skillList = new List<MistSkillData>();
        ExcelModelBase.DictionGetter<MistPlayerSkillCfg> CfgGetter;
        protected override void OnAwake()
        {
            CfgGetter = GameDocument.Instance.ExcelLoader.GetExcelData<MistPlayerSkillCfg>()["id"];
        }
        public MistPlayerSkillCfg GetCfg(int id)
        {
            return CfgGetter[id];
        }

        public void Refresh()
        {
            var list = GameDocument.Instance.MistBattleManager.RuleLoader.CommonRule.MistVipSkill;
            skillList.Clear();
            foreach (var item in list)
            {
                var cfg = GetCfg(item.SkillId);
                if (cfg.groupid == groupId)
                {
                    skillList.Add(new MistSkillData() { Cfg = cfg, Proto = item });
                }
            }
            root_UIControlPool.UpdateList<MistSkillData, MistRuleUI_SkillItem>(skillList);
        }
    }
}