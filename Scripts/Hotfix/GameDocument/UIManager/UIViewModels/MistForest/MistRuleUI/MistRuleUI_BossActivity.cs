using UnityEngine;
using UnityEngine.UI;
using ETModel;
using ETHotfix.GameManager;
using ETHotfix.Proto;
using GameClass;
using ETModel.Proto;
using Spine.Unity;
using GPCommon;
using System.Collections;
using Excel;

namespace ETHotfix
{
    public class MistRuleUI_BossActivity : UIControllerBase
    {
        [UIFieldInit("StartNode")]
        public UnityEngine.GameObject StartNode;
        [UIFieldInit("StartstateTip")]
        public GameClass.UI.LocalizationTextEx StartstateTip;
        [UIFieldInit("BossNode")]
        public UnityEngine.GameObject BossNode;
        [UIFieldInit("LeaveNode")]
        public UnityEngine.GameObject LeaveNode;
        [UIFieldInit("LeavestateTip")]
        public GameClass.UI.LocalizationTextEx LeavestateTip;
        [UIFieldInit("KillNode")]
        public UnityEngine.GameObject KillNode;
        [UIFieldInit("killstateTip")]
        public GameClass.UI.LocalizationTextEx killstateTip;
        [UIFieldInit("LeveaKillNode")]
        public UnityEngine.GameObject LeveaKillNode;
        [UIFieldInit("RankValue")]
        public TextEx RankValue;
        [UIFieldInit("StageNode")]
        public UnityEngine.GameObject StageNode;
        [UIFieldInit("stagestateTip")]
        public GameClass.UI.LocalizationTextEx stagestateTip;
        [UIFieldInit("stagesmallTip")]
        public GameClass.UI.LocalizationTextEx stagesmallTip;
        [UIFieldInit("Bg")]
        public CImage Bg;

        private int nameId;
        private string spineName;
        private string abName;
        private Coroutine coroutine;
        protected override void OnAwake()
        {
            SetNodeFalse();
        }

        private void SetNodeFalse()
        {
            StartNode.SetActive(false);
            LeaveNode.SetActive(false);
            KillNode.SetActive(false);
            LeveaKillNode.SetActive(false);
            StageNode.SetActive(false);
            Bg.gameObject.SetActive(false);
        }

        protected override void OnShow()
        {
            EventManager.Regist(HotfixEventId.MistBossState, StateChange);
            EventManager.Regist(EventId.OnMistActivityBossStageChange, BossStage2);
        }

        protected override void OnHide()
        {
            EventManager.UnRegist(HotfixEventId.MistBossState, StateChange);
            EventManager.UnRegist(EventId.OnMistActivityBossStageChange, BossStage2);
            if (coroutine!=null)
            {
                StopCoroutine(coroutine);
            }
        }

        private void BossStage2()
        {
            var stage = MistBattleEnvironment.Instance.ActivityBossUnit.Stage;
            if (stage == 1)
                coroutine = StartCoroutine(SetData(4));
            else if (stage == 2)
                coroutine = StartCoroutine(SetData(5));

        }

        private void StateChange(object arg0, object arg1)
        {
            BossType = (MistUnitTypeEnum)arg0;
            var config = MistBattleEnvironment.GetUnitImageConfig(BossType, 0);
            if (config != null)
            {
                nameId = config.name;
                spineName = config.spinename;
            }
            int State = (int)arg1;
            coroutine = StartCoroutine(SetData(State));
        }
        private MistUnitTypeEnum BossType;


        public IEnumerator SetData(int state)
        {
            Bg.gameObject.SetActive(true);
            switch (state)
            {
                case 1:
                    StartstateTip.text = $"{GameDocument.Instance.StrLib[nameId]}{GameDocument.Instance.StrLib[9615]}";
                    abName = GameDocument.Instance.MistBattleManager.GetMistSpineBundleName(spineName);
                    GameDocument.Instance.ResourcesManager.LoadBundle(abName);
                    var go = GameDocument.Instance.ResourcesManager.GetAsset(abName, spineName) as GameObject;
                    var spineGo = UnityUtils.InstantiateEnsureAwake(go, BossNode.transform);
                    spineGo.layer = BossNode.layer;
                    var _modelTrans = spineGo.transform;
                    for (int i = 0; i < _modelTrans.childCount; i++)
                    {
                        _modelTrans.GetChild(i).gameObject.layer = BossNode.layer;
                    }
                    _modelTrans.localPosition = Vector3.zero;
                    _modelTrans.localScale = new Vector3(100,100);
                    var _skeletonAni = spineGo.GetComponentInChildren<SkeletonAnimation>();
                    if (_skeletonAni != null)
                        _skeletonAni.AnimationState.SetAnimation(0, "idle", true);
                    GameDocument.Instance.ResourcesManager.UnloadBundle(abName);
                    break;
                case 2:
                case 3:
                    LeavestateTip.text = $"{GameDocument.Instance.StrLib[nameId]}{GameDocument.Instance.StrLib[9616]}";
                    killstateTip.text = $"{GameDocument.Instance.StrLib[nameId]}{GameDocument.Instance.StrLib[9617]}";
                    var rank = GameDocument.Instance.MistBattleManager.RuleLoader.CommonRule.SelfBossRankData.Rank;
                    RankValue.text = rank == -1 ? GameDocument.Instance.StrLib[1068] : rank.ToString();
                    break;
                case 4: //二阶段开始
                case 5: //二阶段结束
                    BossType = MistBattleEnvironment.Instance.ActivityBossUnit.UnitType;
                    stagestateTip.text = state == 4 ? GameDocument.Instance.StrLib[9618]: GameDocument.Instance.StrLib[9619];
                    var config = GameDocument.Instance.ExcelLoader.GetExcelData<MistActivityBossType>()["unittype"][(int)BossType];
                    stagesmallTip.text = config != null ? GameDocument.Instance.StrLib[config.desc] : string.Empty;
                    break;
            }
            StartNode.SetActive(state == 1);
            LeaveNode.SetActive(state == 3);
            KillNode.SetActive(state == 2);
            LeveaKillNode.SetActive(state == 2 || state == 3);
            StageNode.SetActive(state == 4 || state == 5);
            yield return new WaitForSeconds(2f);
            SetNodeFalse();
        }
    }
}
