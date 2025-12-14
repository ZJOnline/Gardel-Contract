using UnityEngine;
using UnityEngine.UI;
using ETModel;
using ETHotfix.GameManager;
using ETHotfix.Proto;
using GameClass;
using System.Linq;

namespace ETHotfix
{
    public class MistRuleUI_NpcTaskBtn : UIControllerBase
    {
        [UIFieldInit("Btn")]
        public CImage Btn_Image;
        [UIFieldInit("Btn")]
        public ButtonEx Btn_ButtonEx;

        protected override void OnAwake()
        {
            Btn_ButtonEx.onClick.Add(() =>
            {
                var list = GameDocument.Instance.MistBattleManager.RuleLoader.CommonRule.NpcTaskDic.Values.OrderBy(s =>
                {
                    int priority = 0;
                    switch (s.TaskState)
                    {
                        case ETModel.Proto.EnumNpcTaskState.EntsFinishNotClaim:
                            priority = 1;
                            break;
                        case ETModel.Proto.EnumNpcTaskState.EntsNotFinish:
                            priority = 2;
                            break;
                        case ETModel.Proto.EnumNpcTaskState.EntsFinishAndClaimed:
                            priority = 3;
                            break;

                    }
                    bool isExpire = s.TaskState == ETModel.Proto.EnumNpcTaskState.EntsNotFinish && s.ExpireTime > CommonTools.ServerTime.DateTimeToTimestamp();
                    return priority + 10 * (isExpire ? 1 : 0);
                }).ToList();
                GameDocument.Instance.UIManager.ShowUI<MistNpcTaskView>().SetShowTask(list);
            });
        }

        protected override void OnShow()
        {
            EventManager.Regist(HotfixEventId.MistNpcTaskChanged, ShowBtn);
            ShowBtn();
        }

        private void ShowBtn()
        {
            Btn_ButtonEx.gameObject.SetActive(GameDocument.Instance.MistBattleManager.RuleLoader.CommonRule.NpcTaskDic.Count > 0);
        }

        protected override void OnHide()
        {
            EventManager.UnRegist(HotfixEventId.MistNpcTaskChanged, ShowBtn);
        }

    }
}
