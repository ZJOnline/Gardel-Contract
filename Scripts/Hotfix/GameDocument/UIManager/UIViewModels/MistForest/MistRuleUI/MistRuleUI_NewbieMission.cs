using ETModel;
using GameClass.UI;
using GPCommon;

namespace ETHotfix
{
    /// <summary>
    /// 新手任务（单机迷雾深林）
    /// </summary>
    public class MistRuleUI_NewbieMission : UIControllerBase
    {
        [UIFieldInit("MissionText")]
        public LocalizationText MissionText;
        [UIFieldInit("EffectNode")]
        public CImage EffectNode;


        private int curCount = 0;
        private int totalCount = 3;
        protected override void OnAwake()
        {
            // EffectNode.gameObject.SetActiveEx(false);
        }

        protected override void OnShow()
        {
            EventManager.Regist(EventId.OnMistNewbieMission, OnMistNewbieMission);

            SetMissionText();
        }

        protected override void OnHide()
        {
            EventManager.UnRegist(EventId.OnMistNewbieMission, OnMistNewbieMission);
        }

        private void SetMissionText()
        {
            var str = GameDocument.Instance.StrLib[7810].Format(curCount, totalCount);
            MissionText.text = str;
        }
        private void OnMistNewbieMission(object[] args)
        {
            bool show = (bool) args[0];
            EffectNode.gameObject.SetActiveEx(show);
            if (!show)
            {
                return;
            }

            int newCount = (int) args[1];
            int rewardid = (int) args[2];
            
            curCount += newCount;
            if (curCount > totalCount)
            {
                curCount = totalCount;
            }
            SetMissionText();
        }
    }
}
