using UnityEngine;

namespace GPCommon
{
    public class WorldPosTracker : MonoBehaviour
    {
        private Camera _mainCamera;
        private Camera _uiCamera;

        private Transform _worldTarget;
        private Vector3 _worldPosOffset;

        void Awake()
        {
            _mainCamera = Camera.main;
            _uiCamera = GameObject.FindGameObjectWithTag("UICamera").GetComponent<Camera>();
        }

        public void Update()
        {
            if (_worldTarget != null)
                transform.position = CalculateUIPos(_worldTarget.transform.position);
        }

        public void SetWorldTarget(Transform worldTarget, Vector3 worldPosOffset)
        {
            _worldTarget = worldTarget;
            _worldPosOffset = worldPosOffset;
        }

        public void Clear()
        {
            _worldTarget = null;
        }

        private Vector3 CalculateUIPos(Vector3 worldPos)
        {
            var pos = _mainCamera.WorldToScreenPoint(worldPos + _worldPosOffset);
            pos = _uiCamera.ScreenToWorldPoint(pos);
            pos.z = 0;

            return pos;
        }
    }
}