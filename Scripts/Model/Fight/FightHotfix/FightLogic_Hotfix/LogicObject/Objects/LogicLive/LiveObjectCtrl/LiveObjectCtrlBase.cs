using FightLogic_Model.Scripts.Core.Math.FixedPoint;

namespace FightLogic_Hotfix.Scripts.LogicObject.LogicCtrl
{
    public abstract class LiveObjectCtrlBase
    {
        public LiveObjectCtrlBase(LogicLiveObject logicObject)
        {
            LogicLiveObject = logicObject;
        }

        internal void Dispose()
        {
            OnDispose();
        }

        internal void Update(Fix64 deltaTime)
        {
            OnUpdate(deltaTime);
        }

        internal virtual void OnReset() { }
        protected abstract void OnDispose();
        protected virtual void OnUpdate(Fix64 deltaTime) { }


        internal LogicLiveObject LogicLiveObject { get; private set; }
    }
}
