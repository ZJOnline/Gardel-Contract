using ETHotfix.Proto;
using FightLogic_Hotfix.Scripts.Core.Config;
using GameClass;
using UnityEngine;

namespace ETHotfix
{
    [UIViewModel("ContestArenaWeekBoxView", EnumUIType.Window)]
    public partial class ContestArenaWeekBoxView : UIViewModelBase
    {
        protected override void OnAwake()
        {
            Btn_Close.onClick.AddListener(Hide);
        }

        public void SetData(SC_CrossArenaWeekBoxPanel response)
        {
            TaskGrid_UIControlPool.UpdateList<CrossArenaTaskWeekBox,ContestArenaWeekBoxViewItem>(response.Weekbox);
            
            if (response.Type == 0)
            {
                TipsText.text = GameDocument.Instance.StrLib[1800014];
            }else if (response.Type == 1)
            {
                TipsText.text = GameDocument.Instance.StrLib[1800013]
                    .Format(LogicConfigManager.Instance.CrossArenaCfg.weekboxgetnum);

                GameDocument.Instance.ContestArenaManager.IsInitWeekBoxAnim = false;
            }
            
            var gradeCfg = LogicConfigManager.Instance.CrossArenaLvCfg_lv[GameDocument.Instance.ContestArenaManager.LvGrade];
            if (gradeCfg != null)
            {
                GradeTipsText.text = gradeCfg.week_box_tips > 0
                    ? GameDocument.Instance.StrLib[gradeCfg.week_box_tips]
                    : string.Empty;                    
            }else
            {
                GradeTipsText.text = "error ";
                Debug.LogError($"CrossArenaLvCfg lv:{GameDocument.Instance.ContestArenaManager.LvGrade} not found!");
            }
        }
    }
}