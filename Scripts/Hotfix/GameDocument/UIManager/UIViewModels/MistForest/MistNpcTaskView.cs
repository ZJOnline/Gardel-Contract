using UnityEngine;
using UnityEngine.UI;
using ETModel;
using ETHotfix.GameManager;
using ETHotfix.Proto;
using GameClass;
using System.Collections.Generic;
using ETModel.Proto;

namespace ETHotfix
{
    [UIViewModel("MistNpcTaskView", EnumUIType.Window)]
    public partial class MistNpcTaskView : UIViewModelBase
    {
        protected override void OnAwake()
        {
            RemainTimeCounter_RemainTimeCounter.OnTimeCounterOver += Cdtime_RemainTimeCounter_OnTimeCounterOver;
            Btn_Close.onClick.Add(Hide);

            Btn_Receive_ButtonEx.onClick.Add(async () =>
            {
                var isSucces = await GameDocument.Instance.MistBattleManager.RuleLoader.CommonRule.AcceptNpcTask(NpcUnitId);
                if (isSucces)
                {
                    Hide();
                }
            });


            Btn_Claim_ButtonEx.onClick.Add(async () =>
            {
                var isSucces = await GameDocument.Instance.MistBattleManager.RuleLoader.CommonRule.ClaimNpcTaskReward(mistNpcTasks[CurIndex].TaskId);
                if (isSucces)
                {
                    SelectIndex();
                }
            });


            Left_Btn_ButtonEx.onClick.Add(() =>
            {
                if (CurIndex > 0)
                {
                    CurIndex--;
                }
                SelectIndex();
            });
            Right_Btn_ButtonEx.onClick.Add(() =>
            {
                if (CurIndex < mistNpcTasks.Count - 1)
                {
                    CurIndex++;
                }
                SelectIndex();
            });

        }

        protected override void OnShow()
        {
            EventManager.Regist(HotfixEventId.MistNpcTaskChanged, TaskChanged);
        }

        protected override void OnHide()
        {
            EventManager.UnRegist(HotfixEventId.MistNpcTaskChanged, TaskChanged);
        }

        private void TaskChanged()
        {
            if (mistNpcTasks != null && mistNpcTasks.Count > 0)
            {
                foreach (var item in mistNpcTasks)
                {
                    MistNpcTaskData data = null;
                    GameDocument.Instance.MistBattleManager.RuleLoader.CommonRule.NpcTaskDic.TryGetValue(item.TaskId, out data);
                    if (data != null)
                    {
                        item.TaskState = data.TaskState;
                    }
                }
                SelectIndex();

            }
        }

        private long NpcUnitId;
        public void AcceptNpcTask(long iNpcUnitId, int iTaskCfgId)
        {
            NpcUnitId = iNpcUnitId;
            var config = GameDocument.Instance.MistBattleManager.RuleLoader.CommonRule.FindNpcTaskConfigById(iTaskCfgId);
            if (config != null)
            {
                Desc.text = GameDocument.Instance.StrLib[config.desc];
                Condition.text = $"{string.Format(GameDocument.Instance.StrLib[config.targetdesc], config.targetcount)}{0.ColoredByUse(ByUseColor.Insufficient)}/{config.targetcount}";
                ShowReward(config);
            }
            var npcUnit = MistBattleEnvironment.Instance.UnitSystem.GetUnitById(iNpcUnitId);
            int needStamina = npcUnit == null ? 0 : npcUnit.NeedStamina;
            consumeBar_ConsumeBar.SetInfo((int)RewardTypeEnum.RteMistStamina, 0, needStamina, true, true);

            Btn_Receive_ButtonEx.gameObject.SetActive(true);
            consumeBar_ConsumeBar.gameObject.SetActive(true);
            Btn_Claim_ButtonEx.gameObject.SetActive(false);
            Btn_complete_ButtonEx.gameObject.SetActive(false);
            Left_Btn_ButtonEx.gameObject.SetActive(false);
            Right_Btn_ButtonEx.gameObject.SetActive(false);
            Btn_ExpireTime_ButtonEx.gameObject.SetActive(false);
            RemainTimeCounter_RemainTimeCounter.gameObject.SetActive(false);
        }

        private void ShowReward(Excel.MistNpcTaskConfig config)
        {
            List<RewardView> rewardViews = new List<RewardView>();
            foreach (var item in config.finishrewrad)
            {
                if (item.Count == 2)
                {
                    var conf = GameDocument.Instance.ExcelLoader.GetExcelData<Excel.MistLootPackCarryConfig>()["id"][item[0]];
                    if (conf != null)
                    {
                        rewardViews.Add(new RewardView(conf.rewardtype, conf.rewardid, item[1]));
                    }
                }
            }
            RewardGrid_UIControlPool.UpdateList<RewardView, CommItem>(rewardViews);
        }

        private int CurIndex = 0;
        private List<MistNpcTaskData> mistNpcTasks;
        public void SetShowTask(List<MistNpcTaskData> mistNpcTaskDatas)
        {
            CurIndex = 0;
            mistNpcTasks = mistNpcTaskDatas;
            consumeBar_ConsumeBar.gameObject.SetActive(false);
            Btn_Receive_ButtonEx.gameObject.SetActive(false);
            Btn_Claim_ButtonEx.gameObject.SetActive(false);
            Btn_complete_ButtonEx.gameObject.SetActive(false);
            Left_Btn_ButtonEx.gameObject.SetActive(false);
            Right_Btn_ButtonEx.gameObject.SetActive(false);
            Btn_ExpireTime_ButtonEx.gameObject.SetActive(false);
            SelectIndex();
        }

        private void SelectIndex()
        {
            Left_Btn_ButtonEx.gameObject.SetActive(CurIndex > 0);
            Right_Btn_ButtonEx.gameObject.SetActive(CurIndex < mistNpcTasks.Count - 1);

            var config = GameDocument.Instance.MistBattleManager.RuleLoader.CommonRule.FindNpcTaskConfigById(mistNpcTasks[CurIndex].TaskId);
            if (config != null)
            {
                Desc.text = GameDocument.Instance.StrLib[config.desc];
                ShowReward(config);
                if (mistNpcTasks[CurIndex].TaskState == EnumNpcTaskState.EntsNotFinish)
                {
                    Condition.text = $"{string.Format(GameDocument.Instance.StrLib[config.targetdesc], config.targetcount)}{mistNpcTasks[CurIndex].TaskProgress.ColoredByUse(ByUseColor.Insufficient)}/{config.targetcount}";
                }
                else
                {
                    Condition.text = $"{string.Format(GameDocument.Instance.StrLib[config.targetdesc], config.targetcount)}{config.targetcount.ColoredByUse(ByUseColor.Sufficient)}/{config.targetcount}";
                }
            }
            var timeSpan = CommonTools.TimestampToDateTime(mistNpcTasks[CurIndex].ExpireTime) - CommonTools.ServerTime;
            if (timeSpan.TotalSeconds > 0)
            {
                RemainTimeCounter_RemainTimeCounter.StartCount(timeSpan);
            }
            RemainTimeCounter_RemainTimeCounter.gameObject.SetActive(timeSpan.TotalSeconds > 0);
            Btn_ExpireTime_ButtonEx.gameObject.SetActive(mistNpcTasks[CurIndex].TaskState != EnumNpcTaskState.EntsFinishAndClaimed && timeSpan.TotalSeconds <= 0);
            Btn_Receive_ButtonEx.gameObject.SetActive(false);
            Btn_Claim_ButtonEx.interactable = mistNpcTasks[CurIndex].TaskState == EnumNpcTaskState.EntsFinishNotClaim;
            Btn_Claim_ButtonEx.gameObject.SetActive(timeSpan.TotalSeconds > 0 && mistNpcTasks[CurIndex].TaskState == EnumNpcTaskState.EntsFinishNotClaim ||
               timeSpan.TotalSeconds > 0 && mistNpcTasks[CurIndex].TaskState == EnumNpcTaskState.EntsNotFinish);
            Btn_complete_ButtonEx.gameObject.SetActive(mistNpcTasks[CurIndex].TaskState == EnumNpcTaskState.EntsFinishAndClaimed);
        }

        private void Cdtime_RemainTimeCounter_OnTimeCounterOver()
        {
            SelectIndex();
        }

        protected override void OnDispose()
        {
            RemainTimeCounter_RemainTimeCounter.OnTimeCounterOver -= Cdtime_RemainTimeCounter_OnTimeCounterOver;
        }
    }
}
