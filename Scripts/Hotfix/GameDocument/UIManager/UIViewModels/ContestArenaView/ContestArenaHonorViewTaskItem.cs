using ETHotfix.GameManager;
using ETHotfix.Proto;
using FightLogic_Hotfix.Scripts.Core.Config;
using SuperScrollView;

namespace ETHotfix
{
    public class ContestArenaHonorViewTaskItem : UIControllerBase, IUIPool<CrossArenaTaskCommon>
    {
        [UIFieldInit("DescText")]
        public UnityEngine.UI.Text DescText;
        [UIFieldInit("ScoreText")]
        public UnityEngine.UI.Text ScoreText;
        
        
        public void PoolSetData(CrossArenaTaskCommon data)
        {
            var taskCfg = LogicConfigManager.Instance.CrossArenaLvTask_id[data.Id];
            if (taskCfg == null)
            {
                return;
            }

            DescText.text = $"{GameDocument.Instance.StrLib[taskCfg.desc].Format(data.Max)} ({data.Cur}/{data.Max})";
            int grade = 0;
            foreach (var r in taskCfg.reward)
            {
                if (r[0] == (int)RewardTypeEnum.RteCrossArenaGrade)
                {
                    grade = r[2];
                    break;
                }
            }
            ScoreText.text = $"{grade} {GameDocument.Instance.StrLib[1975]}";
        }
    }
}