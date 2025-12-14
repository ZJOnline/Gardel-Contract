using UnityEngine;
using UnityEngine.UI;
using ETModel;
using ETHotfix.GameManager;
using ETHotfix.Proto;
using GameClass;
using System;
using DG.Tweening;
using DG.Tweening.Core;
using DG.Tweening.Plugins.Options;

namespace ETHotfix
{
    public class RedPacketItem : UIControllerBase
    {
        [UIFieldInit("Item")]
        public UnityEngine.UI.Button Item_Button;
        [UIFieldInit("Item")]
        public SimpleRaycast Item_SimpleRaycast;

        private TweenerCore<Vector3, Vector3, VectorOptions> doMove;
        private TweenerCore<Vector2, Vector2, VectorOptions> doFlyMove;
        public Action<RedPacketItem> ClickAction;

        private UIEffectObject uIEffectObject;

        protected override void OnAwake()
        {
            Item_Button.onClick.Add(() =>
            {
                AudioManager.PlaySound(1);
                ClickAction?.Invoke(this);

            });
        }

        protected override void OnShow()
        {
        }

        public void SetData(float endPos, float duration, Action complete)
        {
            Item_Button.gameObject.SetActive(true);
            doMove = DOTween.To(
      () => gameObject.transform.localPosition,
      (value) => gameObject.transform.localPosition = value
  , new Vector3(gameObject.transform.localPosition.x, endPos, 0), duration);
            doMove.SetEase(Ease.Linear);
            doMove.OnCompleteEx(complete);
        }

        public void SetFly(Vector3 endPos, Action complete)
        {
            Item_Button.gameObject.SetActive(true);
            //var length = Vector3.Distance(gameObject.transform.position, endPos);
            //Debug.Log(length);
            doMove = DOTween.To(
      () => gameObject.transform.position,
      (value) =>
          gameObject.transform.position = value, endPos,0.3f);
            doMove.SetEase(Ease.Linear);
            doMove.OnCompleteEx(complete);
        }

        public void OnKill(bool flag = true)
        {
            doMove?.Kill(flag);
            doMove = null;
        }





        protected override void OnHide()
        {
            ReleaseUIEffect(uIEffectObject);
        }
    }
}
