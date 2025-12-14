using ETModel.Proto;
using Excel;
using UnityEngine;

namespace GameClass
{
    public class GoblinUnit : MovableUnit
    {
        public bool IsNewbee => MistBattleEnvironment.Instance.ConnectVirtualServer;

        public MistGoblinConfig GoblinConfig { private set; get; }

        private GoblinAIBase _ai;

        public GoblinUnit(NetPropertyMeta meta) : base(meta)
        {
        }

        public override void Reactive(NetPropertyMeta meta)
        {
            base.Reactive(meta);
            GoblinConfig = MistBattleEnvironment.ExcelGetter.GetExcelData<MistGoblinConfig>()["id"][ConfigId];
            if (IsNewbee)
            {
                _ai = new GoblinAINewbee(this);
            }
            else
            {
                _ai = new GoblinAINormal(this);
            }
        }

        public override void Dismiss()
        {
            _ai.Dispose();
            _ai = null;
            base.Dismiss();
        }

        protected override void OnUpdate()
        {
            base.OnUpdate();
            _ai.OnUpdate();
            SyncPos();
        }

        protected override void OnPropertyChanged(MistUnitPropTypeEnum changeProperty, long oldValue, long newValue)
        {
            base.OnPropertyChanged(changeProperty, oldValue, newValue);
            if (changeProperty == ETModel.Proto.MistUnitPropTypeEnum.MuptUnitRemainHp)
            {
                if (newValue > 0)
                {
                    _ai.DoQuickEscape();
                }
                else
                {
                    _ai.DoDead();
                }
            }
        }

        private void SyncPos()
        {
            if (IsNewbee)
                return;
            if (IsMoving)
            {
                if (Time.frameCount % 20 == 0)
                {
                    SendSnapShot();
                }
            }
        }

        private void SendSnapShot()
        {
            MistBattleEnvironment.Instance.EventInvoker.SendSnapShot(GetSnapShot());
        }

        protected override void RefreshCurMoveMode()
        {
            SelectMoveMode<MistUnitMoveMode_AStar>();
        }

        protected override bool OnCanBeTouched(MovableUnit toucher)
        {
            return base.OnCanBeTouched(toucher)
                && !_ai.CheckCurState<GoblinAIState_QuickEscape>()
                && RemainHp > 0;
        }
    }
}
