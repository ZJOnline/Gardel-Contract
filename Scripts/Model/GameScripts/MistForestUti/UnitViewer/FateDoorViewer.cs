using UnityEngine;
using static GameClass.FateDoorUnit;

namespace GameClass
{
    public class FateDoorViewer : MistCommonViewer
    {
        private Animator _animator;
        private FateDoorUnit _doorUnit;
        public override void Init(MistUnit dataContext)
        {
            base.Init(dataContext);
            _doorUnit = dataContext as FateDoorUnit;
            _animator = GetComponentInChildren<Animator>();
            _doorUnit.OnDoorStateChange += OnDoorStateChange;

            _doorUnit.IsHide = _doorUnit.DoorState == FateDoorState.Opened;
        }

        protected override void OnDispose()
        {
            _doorUnit.OnDoorStateChange -= OnDoorStateChange;
            base.OnDispose();
        }

        private async void OnDoorStateChange()
        {
            if(_doorUnit.DoorState == FateDoorState.Opened)
            {
                var deadPerformConfig = DataContext.DeadPerformConfig;
                if (deadPerformConfig == null)
                {
                    DataContext.IsHide = true;
                }
                else
                {
                    PlayDeadAnimation(deadPerformConfig);
                    PlayDeadEffect(deadPerformConfig);
                    if (deadPerformConfig.hidetime >= 0)
                    {
                        await deadPerformConfig.hidetime;
                        if (DataContext != null)
                        {
                            DataContext.IsHide = true;
                        }
                    }
                }
            }
            else
            {
                DataContext.IsHide = false;
            }
        }

        protected override void PlayAnimation(string animationName)
        {
            _animator.Play(animationName);
        }
    }
}