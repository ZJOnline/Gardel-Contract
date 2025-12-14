using Excel;
using System;
using System.Diagnostics;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ETModel
{
    public struct TheWarSkill
    {
        public BuffConfig BuffCfg { get;private set; }
        private BuffDisplayCfg buffDisplay { get; set; }
        private TheWarSkillConfig skillConf;

        public int SkillId => skillConf.skillid;
        /// <summary> 技能等级 </summary>
        public int SkillLevel { get; private set; }
        /// <summary> 技能图标 </summary>
        public string SkillIcon => skillConf.icon;
        /// <summary> 技能描述 </summary>
        public int SkillDescrib => buffDisplay != null ? buffDisplay.desc : default;
        /// <summary> 技能名称 </summary>
        public int SkillName => buffDisplay != null ? buffDisplay.name : default;
        /// <summary> 是否已激活 </summary>
        public bool IsActivity => SkillLevel > 0;
        /// <summary> 激活所需科技等级 </summary>
        public int ActiveTechLevel { get; private set; }

        public TheWarSkill(int skillId, int skillLevel, ItemTechSet techSet)
        {
            SkillLevel = skillLevel;
            skillConf = null;
            foreach (Excel.TheWarSkillConfig conf in techSet.m_env.ExcelLoader.GetExcelData<Excel.TheWarSkillConfig>())
            {
                if (conf.skillid == skillId && SkillLevel == 0)
                {
                    skillConf = conf;
                    break;
                }
                if (conf.skillid == skillId && conf.skilllevel == skillLevel)
                {
                    skillConf = conf;
                    break;
                }
            }

            if (skillConf == null)
            {
                UnityEngine.Debug.LogError($"未找到科技技能配置表 skillId:{skillId} skillLevel:{skillLevel}");
                BuffCfg = null;
                buffDisplay = null;
            }
            else
            {
                BuffCfg = techSet.m_env.ExcelLoader.GetExcelData<Excel.BuffConfig>()["id"][skillConf.buffid];
                buffDisplay = techSet.m_env.ExcelLoader.GetExcelData<Excel.BuffDisplayCfg>()["id"][skillConf.buffid];

                if (BuffCfg == null)
                {
                    UnityEngine.Debug.LogError($"未找到buffCfg skillId:{skillId} skillLevel:{skillLevel} buffId:{skillConf.buffid}");
                }
                if (buffDisplay == null)
                {
                    UnityEngine.Debug.LogError($"未找到buffdisplayCfg skillId:{skillId} skillLevel:{skillLevel} buffId:{skillConf.buffid}");
                }
            }

            ActiveTechLevel = -1;

            if (SkillLevel == 0)
            {
                ActiveTechLevel = GetActiveTechLevel(techSet);
            }
        }

        private int GetActiveTechLevel(ItemTechSet techSet)
        {
            int nextLevel = techSet.Level + 1;
            var nextConf = techSet.GetConfigByTechLevel(nextLevel);
            while (nextConf != null)
            {
                foreach (var skillRaw in nextConf.skilllist)
                {
                    var skillId = skillRaw[0];
                    var skillLevel = skillRaw[1];
                    if (skillId == SkillId && skillLevel > 0)
                    {
                        ActiveTechLevel = nextLevel;
                        return nextLevel;
                    }
                }

                nextLevel++;
                nextConf = techSet.GetConfigByTechLevel(nextLevel);
            }

            return -1;
        }
    }
}
