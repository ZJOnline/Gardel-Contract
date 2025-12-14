using UnityEngine;

namespace GameClass
{
    public class DriftSandViewer : MistCommonViewer
    {
        private bool _isAttract;
        public float speed = 0.05f;

        public override void Init(MistUnit dataContext)
        {
            base.Init(dataContext);
            _isAttract = false;
        }

        protected override void OnDispose()
        {
            base.OnDispose();
            _isAttract = false;
        }

        protected override void OnUpdate()
        {
            base.OnUpdate();
            UpdateAttract();
        }

        private void OnTriggerEnter2D(UnityEngine.Collider2D collision)
        {
            _isAttract = true;
        }

        private void OnTriggerExit2D(UnityEngine.Collider2D collision)
        {
            _isAttract = false;
        }

        private void UpdateAttract()
        {
            if (_isAttract)
            {
                var player = MistBattleEnvironment.Instance.LocalPlayer;
                if (player != null)
                {
                    if (player.Position != DataContext.Position)
                    {
                        var distance = Vector2.Distance(DataContext.Position, player.Position);
                        if (distance <= speed)
                        {
                            player.Position = DataContext.Position;
                            MistBattleEnvironment.Instance.EventInvoker.SendTouchTarget(player.UnitId, DataContext.UnitId);
                        }
                        else
                        {
                            player.MoveStep((DataContext.Position - player.Position).normalized, speed, false);
                        }
                    }
                }
            }
        }
    }
}

