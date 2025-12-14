using UnityEngine;
using UnityEngine.UI;
using ETHotfix.GameManager;
using ETHotfix.Proto;
using GameClass;
using GPCommon;

namespace ETHotfix
{
    public class ShakeBubbleController : UIControllerBase
    {
        [UIFieldInit("bubbleGo")]
        private ShakeBehaviour shakeBehaviour;
        [UISerializable]
        public float timespanMin;
        [UISerializable]
        public float timespanMax;

        private Timer timer;

        protected override void OnShow()
        {
            SetNextShakeAction();
        }

        protected override void OnHide()
        {
            timer.TryKill();
            timer = null;
        }

        /// <summary>
        /// 设置下次抖动时间和计时器
        /// </summary>
        protected void SetNextShakeAction()
        {
            float nextTime = Random.Range(timespanMin, timespanMax);
            timer = Timer.DelayAction(nextTime, () =>
             {
                 shakeBehaviour.Shake(1f, 0.03f, 0f, 0f, 2f, -1f);
                 SetNextShakeAction();
             });
        }
    }
}
