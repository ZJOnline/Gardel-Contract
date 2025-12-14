using UnityEngine;
using System;

namespace GPCommon
{
    public class ProgressiveUpdater : MonoBehaviour
    {
        public float InitProgressValue = 0;

        public float Duration;

        [Header("Call Trigger when onEnable")]
        public bool TriggerOnEnable;

        [Header("Call InitProgress, when OnDisable")]
        public bool ResetOnDisable;

        public Action<float> OnProgressUpdate;
        public Action OnComplete;
        public Func<bool> IsPause;

        private float _progress = 0f;
        private float _targetProgress = 0f;

        public bool IsComplete => (_progress - _targetProgress).IsNearZero();

        public float TargetProgress
        {
            get { return _targetProgress; }
            set { _targetProgress = value; }
        }

        public float Progress
        {
            get { return _progress; }
            set
            {
                _progress = value;
                UpdateProgress();
            }
        }

        public void Toggle()
        {
            if (Progress == 0)
                Trigger();
            else
                ReverseTrigger();
        }

        public void InitProgress(float p)
        {
            TargetProgress = p;
            Progress = p;
        }

        [ContextMenu("Trigger")]
        public void Trigger()
        {
            TargetProgress = 1f;
            Progress = 0;
        }

        [ContextMenu("ReverseTrigger")]
        public void ReverseTrigger()
        {
            TargetProgress = 0f;
            Progress = 1;
        }

        void Awake()
        {
            if (InitProgressValue > 0)
            {
                InitProgress(InitProgressValue);
            }
        }

        void OnEnable()
        {
            if (TriggerOnEnable)
            {
                Trigger();
            }
        }

        void OnDisable()
        {
            if (ResetOnDisable)
            {
                InitProgress(InitProgressValue);
            }
        }

        void Start()
        {
            // After all components inited, update display
            UpdateProgress();
        }

        // Update is called once per frame
        void Update()
        {
            if (IsPause != null && IsPause())
                return;

            if (TargetProgress > _progress)
            {
                Progress = Mathf.Min(_progress + Time.deltaTime / Duration, TargetProgress);
            }
            else if (TargetProgress < _progress)
            {
                Progress = Mathf.Max(_progress - Time.deltaTime / Duration, TargetProgress);
            }
        }

        void OnDestroy()
        {
            IsPause = null;
            OnProgressUpdate = null;
            OnComplete = null;
        }

        private void UpdateProgress()
        {
            OnProgressUpdate?.Invoke(_progress);

            if (IsComplete)
            {
                if (OnComplete == null) return;

                var t = OnComplete;
                OnComplete = null;
                t();
            }
        }
    }
}