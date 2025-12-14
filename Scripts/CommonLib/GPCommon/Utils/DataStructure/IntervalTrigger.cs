using System;
using UnityEngine;

namespace GPCommon
{
    public class IntervalTrigger
    {
        private readonly Action _triggerAction;
        private readonly float _interval;
        private float _checkCd;

        public IntervalTrigger(Action triggerAction, float interval)
        {
            _triggerAction = triggerAction;
            _interval = interval;
        }

        public void Update(float deltaTime)
        {
            _checkCd += deltaTime;

            if (_checkCd > _interval)
            {
                _triggerAction();
                _checkCd = 0f;
            }
        }
    }
}