using ETModel;
using System;
using UnityEngine;
namespace GameClass
{
    public class FateDoorUnit : MistUnit
    {
        public enum FateDoorState
        {
            Close_CanOpen,
            Close_CantOpen,
            Opened,
        }

        public int FateDoorIndex => GetPropertyValueInt(ETModel.Proto.MistUnitPropTypeEnum.MuptFateDoorIndex);

        public FateDoorState DoorState { get; private set; }
        public event Action OnDoorStateChange;

        public FateDoorUnit(NetPropertyMeta meta) : base(meta)
        {
        }

        public override void Reactive(NetPropertyMeta meta)
        {
            base.Reactive(meta);
            EventManager.Regist(EventId.LocalPlayerFateDoorIndexChange, OnLocalPlayerFateDoorIndexChange);
            EventManager.Regist(EventId.OnMistLocalPlayerCreate, OnLocalPlayerFateDoorIndexChange);
            DoorState = GetDoorState();
        }

        public override void Dismiss()
        {
            EventManager.UnRegist(EventId.LocalPlayerFateDoorIndexChange, OnLocalPlayerFateDoorIndexChange);
            EventManager.UnRegist(EventId.OnMistLocalPlayerCreate, OnLocalPlayerFateDoorIndexChange);
            base.Dismiss();
        }

        private void OnLocalPlayerFateDoorIndexChange()
        {
            var newDoorState = GetDoorState();
            if (newDoorState != DoorState)
            {
                DoorState = newDoorState;
                OnDoorStateChange?.Invoke();
            }
        }

        private FateDoorState GetDoorState()
        {
            var localPlayer = MistBattleEnvironment.Instance.LocalPlayer;
            var doorIndex = FateDoorIndex;
            if (localPlayer == null)
            {
                return FateDoorState.Close_CantOpen;
            }
            else
            {
                var openedIndex = localPlayer.OpenedFateDoorIndex;
                if (openedIndex > 0)
                {
                    return openedIndex == FateDoorIndex ? FateDoorState.Opened : FateDoorState.Close_CantOpen;
                }
                else
                {
                    return FateDoorState.Close_CanOpen;
                }
            }
        }
    }
}