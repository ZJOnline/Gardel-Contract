using UnityEngine;
using UnityEngine.UI;
using ETModel;
using ETHotfix.GameManager;
using ETHotfix.Proto;
using GameClass;
using GPCommon;
using System.Collections;
using System;
using ETModel.Proto;
using ETHotfix.UI;
using System.Collections.Generic;
using UnityEngine.EventSystems;
using Excel;

namespace ETHotfix
{
    public class MistMinimapUnitObj : UIControllerBase, IHeedCallUI
    {
        [UIFieldInit("PickupGo")]
        public CImage PickupGo;
        [UIFieldInit("commonNode")]
        public UnityEngine.GameObject commonNode;
        [UIFieldInit("time")]
        public UnityEngine.UI.Text time_Text;
        [UIFieldInit("time")]
        public UnityEngine.UI.Outline time_Outline;
        [UIFieldInit("MonsterNode")]
        public UnityEngine.GameObject MonsterNode;
        [UIFieldInit("ui_mwsl_xdtboss")]
        public UnityEngine.GameObject ui_mwsl_xdtboss;
        [UIFieldInit("BoxIcon")]
        public CImage BoxIcon;
        [UIFieldInit("MonsterImage")]
        public CImage MonsterImage;
        [UIFieldInit("effect")]
        public UnityEngine.GameObject effect;
        [UIFieldInit("clickNode")]
        public SimpleRaycast clickNode;
        [UIFieldInit("Content")]
        public UnityEngine.GameObject Content;


        public enum ParentType
        {
            RuleUI_Minimap,
            MinimapView,
        }

        private GPCommon.Timer _checkStateTimer;
        private MistUnit _mistUnit;
        private MistScheduleConfig _scheduleConfig;
        private Coroutine _coroutine;
        UIEffectObject _uiEffectObject;

        private UIEffectObject _guideEffect;
        private ParentType _parentType;

        protected override void OnAwake()
        {
            clickNode.AddListener(UnityEngine.EventSystems.EventTriggerType.PointerClick, (eventData) =>
            {
                var scheduleId = 0;
                if (_mistUnit != null)
                {
                    scheduleId = _mistUnit.ScheduleType;
                }
                else if (_scheduleConfig != null)
                {
                    scheduleId = _scheduleConfig.id;
                }

                if (scheduleId > 0)
                {
                    MistEventFloatTipView.Pop(Input.mousePosition, TextAnchor.UpperCenter, Vector2.zero, scheduleId);
                }
            });
        }

        protected override void OnShow()
        {
            EventManager.Regist(HotfixEventId.MistShowPosEliteEffect, ShowEliteEffect);
            RefreshView();
        }

        protected override void OnHide()
        {
            EventManager.UnRegist(HotfixEventId.MistShowPosEliteEffect, ShowEliteEffect);
            _checkStateTimer.TryKill();
            _checkStateTimer = null;
            DestroyGuideEffect();
            DestoryEffect();
        }

        protected override void OnDispose()
        {
            _mistUnit = null;
            _scheduleConfig = null;
            _checkStateTimer.TryKill();
            _checkStateTimer = null;
            DestroyGuideEffect();
            DestoryEffect();
        }

        private void RefreshView()
        {
            if (_mistUnit != null)
            {
                SetUnitData(_parentType, _mistUnit);
            }
            else if (_scheduleConfig != null)
            {
                SetScheduleData(_parentType, _scheduleConfig);
            }
        }

        public async void SetUnitData(ParentType type, MistUnit mistUnit)
        {
            _parentType = type;
            _mistUnit = mistUnit;
            _scheduleConfig = null;
            _checkStateTimer.TryKill();
            Content.SetActive(true);
            bool isActivityBoss = mistUnit.IsAcitivityBoss;
            MonsterNode.gameObject.SetActive(
                mistUnit.UnitType == ETModel.Proto.MistUnitTypeEnum.MutEliteMonster ||
                mistUnit is PosUnit posUnit0 && posUnit0.OwnerType == MistUnitTypeEnum.MutEliteMonster ||
                isActivityBoss);
            ui_mwsl_xdtboss.gameObject.SetActive(isActivityBoss);
            if (isActivityBoss)
            {
                commonNode.SetActive(false);
                MonsterImage.SetSprite(UISpriteLoader.MistForestBattleUI._mwsl_icon_boss_kulou);
            }
            else if (mistUnit.UnitType == ETModel.Proto.MistUnitTypeEnum.MutEliteMonster ||
                mistUnit is PosUnit posUnit && posUnit.OwnerType == MistUnitTypeEnum.MutEliteMonster)
            {
                commonNode.SetActive(false);
                await Awaiters.Until(() => MistBattleEnvironment.Instance.EliteMonsterUnit != null);
                var config = GameDocument.Instance.ExcelLoader.GetExcelData<Excel.MistEliteMonsterConfig>()["id"][MistBattleEnvironment.Instance.EliteMonsterUnit.ConfigId];
                MonsterImage.SetSprite(config != null ? config.miniicon : string.Empty);
            }
            else
            {
                commonNode.SetActive(true);
                if (mistUnit is TreasureBoxUnit treasureBoxUnit)
                {
                    var config = GameDocument.Instance.ExcelLoader.GetExcelData<Excel.MistBox>()["rewardid"][treasureBoxUnit.BoxRewardId];
                    BoxIcon.SetSprite(config != null ? config.miniicon : string.Empty);
                }
                else if (mistUnit is CommonBoxUnit commonBoxUnit)
                {
                    var config = commonBoxUnit.BoxConfig;
                    BoxIcon.SetSprite(config != null ? config.miniicon : string.Empty);
                }
                else
                {
                    BoxIcon.SetSprite(UISpriteLoader.MistForestBattleUI._mwsl_icon_gantanhao);
                }
                var isPick = mistUnit is SelfChooseBoxUnit chooseBox && chooseBox.IsGettedAll;
                PickupGo.gameObject.SetActive(isPick);
            }


            LifeStateEnum preState = mistUnit.LifeState;
            MistUnit TmepmistUnit = mistUnit;
            if (mistUnit is PosUnit posUnit2 && posUnit2.OwnerType == MistUnitTypeEnum.MutEliteMonster)
            {
                preState = MistBattleEnvironment.Instance.EliteMonsterUnit.LifeState;
                TmepmistUnit = MistBattleEnvironment.Instance.EliteMonsterUnit;
            }
            Action updateAction = () =>
            {
                time_Text.gameObject.SetActive(TmepmistUnit.LifeState == ETModel.Proto.LifeStateEnum.LseDead);
                if (TmepmistUnit.LifeState == ETModel.Proto.LifeStateEnum.LseDead)
                {
                    BoxIcon.SetUIGray();
                    MonsterImage.SetUIGray();
                    int alreadyDeadSec = (int)(0.001f * (CommonTools.CurrentTimestamp - TmepmistUnit.DeadTimeStamp));
                    int rebornSec = TmepmistUnit.RebornTime;
                    int remainSec = rebornSec - alreadyDeadSec;
                    time_Text.text = TimeUtils.ToAutoHourMinuteSecondString(TimeSpan.FromSeconds(remainSec));
                }
                else
                {
                    time_Text.gameObject.SetActive(false);
                    if (preState == LifeStateEnum.LseDead)
                    {
                        ShowEffect();
                    }
                    BoxIcon.Recovery();
                    MonsterImage.Recovery();
                }
                preState = TmepmistUnit.LifeState;
            };
            updateAction.Invoke();

            _checkStateTimer = GPCommon.Timer.EndlessRepeat(1, updateAction);

            if (Define.IsEditorMode)
            {
                gameObject.name = $"MinimapUnit_{mistUnit.UnitType}_{mistUnit.UnitId}";
            }
        }

        public void SetScheduleData(ParentType type, MistScheduleConfig scheduleConfig)
        {
            _parentType = type;
            _mistUnit = null;
            _scheduleConfig = scheduleConfig;
            _checkStateTimer.TryKill();

            MonsterNode.gameObject.SetActive(false);
            commonNode.gameObject.SetActive(true);
            PickupGo.gameObject.SetActive(false);
            BoxIcon.SetSprite(UISpriteLoader.MistForestBattleUI._mwsl_icon_gantanhao);
            BoxIcon.SetUIGray();

            Action updateAction = () =>
            {
                MistScheduleData data = GameDocument.Instance.MistBattleManager.RuleLoader.CommonRule.GetScheduleData(scheduleConfig.id);
                bool isShow = data != null && !data.IsOpen;
                Content.SetActive(isShow);
                if (isShow)
                {
                    BoxIcon.SetUIGray();
                    int remainSec = (int)(0.001f * (data.NextUpdateTime - CommonTools.CurrentTimestamp));
                    time_Text.text = TimeUtils.ToAutoHourMinuteSecondString(TimeSpan.FromSeconds(remainSec));
                }
            };
            updateAction.Invoke();
            _checkStateTimer = GPCommon.Timer.EndlessRepeat(1, updateAction);

            if (Define.IsEditorMode)
            {
                gameObject.name = $"MinimapSchedule_{scheduleConfig.id}";
            }
        }


        private void ShowEliteEffect()
        {
            if (_mistUnit == null)
                return;
            if (_mistUnit is PosUnit posUnit && posUnit.OwnerType == ETModel.Proto.MistUnitTypeEnum.MutEliteMonster ||
               _mistUnit.UnitType == ETModel.Proto.MistUnitTypeEnum.MutEliteMonster)
            {
                ShowEffect();
            }
        }

        private void ShowEffect()
        {
            if (_coroutine != null)
            {
                StopCoroutine(_coroutine);
                _coroutine = null;
                ReleaseUIEffect(_uiEffectObject);
                _uiEffectObject = null;
            }
            _coroutine = StartCoroutine(CreateEffect());
        }


        public IEnumerator CreateEffect()
        {
            _uiEffectObject = CreateUIEffect(UIEffectloader.ui_mwsl_xdtboss, effect.transform);
            yield return new WaitForSeconds(1f);
            ReleaseUIEffect(_uiEffectObject);
            _uiEffectObject = null;
        }


        private void DestoryEffect()
        {
            if (_coroutine != null)
            {
                StopCoroutine(_coroutine);
                _coroutine = null;
                ReleaseUIEffect(_uiEffectObject);
                _uiEffectObject = null;
            }
        }

        public void ShowGuideEffect()
        {
            if (_guideEffect == null)
            {
                _guideEffect = CreateUIEffect(UIEffectloader.ui_mwsl_xdtboss, effect.transform);
            }
        }

        private void DestroyGuideEffect()
        {
            if (_guideEffect != null)
            {
                ReleaseUIEffect(_guideEffect);
                _guideEffect = null;
            }
        }

        public HashSet<EnumHeedCallTypeFlag> CanHeedtype => new HashSet<EnumHeedCallTypeFlag>() { EnumHeedCallTypeFlag.MistGuardMonsterEvent };

        public IPointerClickHandler InterableUI => null;

        public bool CanHeedCall(EnumHeedCallTypeFlag heedCallType)
        {
            if (heedCallType == EnumHeedCallTypeFlag.MistGuardMonsterEvent)
            {
                return _parentType == ParentType.MinimapView && _mistUnit.ScheduleType == 1;
            }
            return false;
        }
    }
}
