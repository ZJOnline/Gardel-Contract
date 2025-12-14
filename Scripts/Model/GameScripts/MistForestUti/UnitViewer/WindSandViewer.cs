using UnityEngine;

namespace GameClass
{
    public class WindSandViewer : MistCommonViewer
    {
        public float WindSpeed = 0.05f;
        public float WindEffectSize = 3f;

        private Transform _rotateScaleNode;
        private bool _isEnter = false;
        private Vector2 _windDir;

        public override void Init(MistUnit dataContext)
        {
            base.Init(dataContext);
            WindSandUnit windSandUnit = dataContext as WindSandUnit;

            if (_rotateScaleNode == null)
            {
                _rotateScaleNode = new GameObject("RotateScaleNode").transform;
                _rotateScaleNode.SetParent(Root);
                _rotateScaleNode.localPosition = Vector3.zero;
                LayerRoot.SetParent(_rotateScaleNode);
                LayerRoot.localPosition = Vector3.zero;
            }

            _rotateScaleNode.localScale = new Vector3(dataContext.Width / WindEffectSize, dataContext.Height / WindEffectSize, 1);
            _rotateScaleNode.localEulerAngles = new Vector3(0, 0, windSandUnit.EulerAngles);
            float angle = windSandUnit.EulerAngles;
            _windDir = new Vector2(Mathf.Cos(angle * Mathf.Deg2Rad), Mathf.Cos(angle * Mathf.Deg2Rad));
            _isEnter = false;
        }

        protected override void OnDispose()
        {
            base.OnDispose();
            _isEnter = false;
        }

        protected override void OnUpdate()
        {
            base.OnUpdate();
            UpdateWind();
        }

        private void OnTriggerEnter2D(UnityEngine.Collider2D collision)
        {
            _isEnter = true;
        }

        private void OnTriggerExit2D(UnityEngine.Collider2D collision)
        {
            _isEnter = false;
        }

        private void UpdateWind()
        {
            if (_isEnter)
            {
                var player = MistBattleEnvironment.Instance.LocalPlayer;
                if (player != null)
                {
                    player.MoveStep(_windDir, WindSpeed, true);
                }
            }
        }
    }
}