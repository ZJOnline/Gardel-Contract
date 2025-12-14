using System;
using ETHotfix.Proto;
using ETModel;
using Excel;
using ExcelModelBase;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
namespace ETHotfix.GameManager
{
    public class CourageTrialManager : GameDocManagerBase, IRevertableManager
    {

        public event System.Action BraveChallengeFinishedAction;
        MultiKeyDictionary<BraveChallengePoint> challengePoint;
        public ExcelModelBase.MultiKeyDictionary<Excel.BraveChallengePoint> ChallengeReward
        {
            get { return challengePoint; }
            set { challengePoint = value; }
        }

        ChallengeProgress challengeProgress;
        public ETHotfix.Proto.ChallengeProgress ChallengeProgress
        {
            get { return challengeProgress; }
            set { challengeProgress = value; }
        }
        public List<BattleRemainPet> RemainPet
        {
            get
            {
                return ChallengeProgress.Pet.ToList();
            }
        }

        public event System.Action BraveChallengeCompleteAction;
        public event System.Action InitActin;
        /// <summary>
        /// 重生
        /// </summary>
        public event System.Action RebornAction;
        public event System.Action ResetToNewDayAction;
        public event System.Action ResetByItemAction;
        public event System.Action UpdateAction;


        public Dictionary<int, int> FightPointIndexDic = new Dictionary<int, int>();
        public bool needDrawLine = false;
        /// <summary>
        /// 每次勇气试炼第一次失败
        /// </summary>
        public bool IsFirstFail { get; set; }

        public bool IsShowBraveComplete = false;

        protected override void OnInit()
        {
            challengePoint = GameDocument.Instance.ExcelLoader.GetExcelData<BraveChallengePoint>();
            int i = 1;
            foreach (BraveChallengePoint point in challengePoint)
            {
                if (point.pointtype == 1)
                {
                    FightPointIndexDic.Add(point.id, i);
                    i++;
                }
            }
        }
        public async ETTask BraveChallengeInitRequest(System.Action onfinsh = null)
        {
            var response = await MessageSendHelper.CsBravechallengeinit(new CS_BraveChallengeInit());
            if (response.Result.RetCode_ == RetCodeEnum.RceSuccess)
            {
                onfinsh?.Invoke();
            }
            else
            {
                TipsView.ShowTipsView(response.Result.RetCode_, response.Result.Params);
            }
        }
        [MessageHandler(MessageId.SC_BraveChallengeInit)]
        public void OnBraveChallengeInit(SC_BraveChallengeInit result)
        {
            if (result.Result.RetCode_ == RetCodeEnum.RceSuccess)
            {
                challengeProgress = result.ProgressMsg;
                InitActin?.Invoke();
            }
            else
            {
                TipsView.ShowTipsView(result.Result.RetCode_, result.Result.Params);
            }

        }
        [MessageHandler(MessageId.SC_BraveChallengePetHP)]
        public void OnBraveChallengePetHP(SC_BraveChallengePetHP braveChallengePetHP)
        {
            if (challengeProgress == null)
            {//断线重连
                challengeProgress = new ChallengeProgress();
            }
            if (challengeProgress.Progress != braveChallengePetHP.Progress)
            {
                needDrawLine = true;
            }
            challengeProgress.Progress = braveChallengePetHP.Progress;
            challengeProgress.Pet = braveChallengePetHP.Pet;
            challengeProgress.Boss = braveChallengePetHP.Boss;
            UpdateAction?.Invoke();

        }
        [MessageHandler(MessageId.SC_BraveChallengeFinished)]
        public async void OnBraveChallengeFinished(SC_BraveChallengeFinished sC_BraveChallenge)
        {
            await BraveChallengeInitRequest();
            //var ui = GameDoc.UIManager.GetUIViewModel<TheCourageTrialView>();
            //if (ui != null && ui.UIState == UIObject.EnumViewState.Shown)
            //{
            //    NeedShowRestMessage = false;
            //}
            //else
            //{
            //    NeedShowRestMessage = true;
            //}
            NeedShowRestMessage = true;
            ResetToNewDayAction?.Invoke();
        }
        [MessageHandler(MessageId.SC_BraveChallengeComplete)]
        public void OnBraveChallengeComplete(SC_BraveChallengeComplete sC_Brave)
        {
            IsShowBraveComplete = true;
            BraveChallengeCompleteAction?.Invoke();
        }
        public void TryRequestBraveChallengeReborn()
        {
            bool canReborn = false;
            foreach (var it in ChallengeProgress.Pet)
            {
                if (it.RemainHpRate < 1000)
                {
                    canReborn = true;
                    break;
                }
            }
            if (canReborn)
            {

                if (challengeProgress.TodayRebornTimes >= GameDoc.PlayerManager.VipAddition.bravechallengereborntimes)
                {
                    if (GameDoc.PlayerManager.MaxVipConfig.bravechallengereborntimes <= challengeProgress.TodayRebornTimes)
                    {
                        MessageBox.Invoke(GameDoc.StrLib[333], GameDoc.StrLib[1252], MessageBox.MessageBoxStyleFlag.BTN_OK);
                        return;
                    }
                    MessageBox.Invoke(GameDocument.Instance.StrLib[333], GameDocument.Instance.StrLib[1250], MessageBox.MessageBoxStyleFlag.BTN_CANCEL | MessageBox.MessageBoxStyleFlag.BTN_OK, (it) =>
                {
                    if (it == MessageBox.MessageBoxStyleFlag.BTN_OK)
                    {
                        TargetManager.GoToView(TargetView.Vip);
                    }
                }, GameDocument.Instance.StrLib[171]);
                }
                else
                {
                    MessageBox.Invoke(GameDocument.Instance.StrLib[333], GameDocument.Instance.StrLib[1253], MessageBox.MessageBoxStyleFlag.BTN_CANCEL | MessageBox.MessageBoxStyleFlag.BTN_OK, new RewardView(GameDoc.GameConfig.bravechallengerebornprice), (it) =>
                    {
                        if (it == MessageBox.MessageBoxStyleFlag.BTN_OK)
                        {
                            if (ResUtil.TryUseResNotShowTip(GameDoc.GameConfig.bravechallengerebornprice))//消耗物品是否充足
                            {
                                RequestBraveChallengeReborn();
                            }
                        }
                    });
                }
            }
            else
            {
                TipsView.ShowTipsView(GameDoc.StrLib[1249]);
            }
        }
        [MessageHandler(MessageId.SC_BraveChallengeFirstFail)]
        public void OnBraveChallengeFail(SC_BraveChallengeFirstFail sC_BraveChallengeFirstFail)
        {
            IsFirstFail = true;
        }
        public async void RequestBraveChallengeReborn()
        {
            var response = await MessageSendHelper.CsBravechallengereborn(new CS_BraveChallengeReborn());
            if (response.RetCode.RetCode_ == RetCodeEnum.RceSuccess)
            {
                challengeProgress.TodayRebornTimes++;
                RebornAction?.Invoke();
            }
            else
            {
                TipsView.ShowTipsView(response.RetCode.RetCode_, response.RetCode.Params);
            }
        }
        public async ETTask<bool> RequestBraveClaimPointRewards(int pointId)
        {
            var response = await MessageSendHelper.CsBraveclaimpointrewards(new CS_BraveClaimPointRewards() { PointId = pointId });
            if (response.RetCode.RetCode_ == RetCodeEnum.RceSuccess)
            {
                return true;
            }
            else
            {
                TipsView.ShowTipsView(response.RetCode.RetCode_, response.RetCode.Params);
            }
            return false;
        }

        public async ETVoid RequestBraveChallengeReset()
        {
            if (GameDocument.Instance.BagManager.GetItemNumber((int)ItemIDEnum.ResetCourageTrial) <= 0)//判断是否有重置道具
            {
                int itemNameID = GameDocument.Instance.ExcelLoader.GetExcelData<Item>()["ID"][(int)ItemIDEnum.ResetCourageTrial].name;
                TipsView.ShowTipsView(String.Format(GameDocument.Instance.StrLib[970], GameDocument.Instance.StrLib[itemNameID]));
                return;
            }
            var response = await MessageSendHelper.CsBravechallengereset(new CS_BraveChallengeReset());
            if (response.RetCode.RetCode_ == RetCodeEnum.RceSuccess)
            {
                challengeProgress = response.ProgressMsg;
                TipsView.ShowTipsView(GameDocument.Instance.StrLib[9713]);
                ResetByItemAction?.Invoke();
            }
            else
            {
                TipsView.ShowTipsView(response.RetCode.RetCode_, response.RetCode.Params);
            }
        }

        public BraveChallengePoint GetChallengePointCfg(int process)
        {
            return challengePoint["id"][process];
        }
        public override void Reset()
        {
            challengeProgress = null;
            needDrawLine = false;
            IsFirstFail = false;
            IsShowBraveComplete = false;
            NeedShowRestMessage = false;
        }
        //重置新天
        public bool NeedShowRestMessage = false;
        public void ResetNeedShowRestMessage()
        {
            NeedShowRestMessage = false;
        }

        public void RevertManager()
        {
            var ui = GameDocument.Instance.UIManager.GetUIViewModel<TheCourageTrialView>();
            if (ui != null && ui.UIState == UIObject.EnumViewState.Shown)
            {
                _ = BraveChallengeInitRequest();
            }
        }
    }
}