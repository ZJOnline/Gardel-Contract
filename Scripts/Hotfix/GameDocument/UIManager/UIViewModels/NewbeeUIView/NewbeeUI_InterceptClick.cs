using UnityEngine;
using UnityEngine.UI;
using ETModel;
using ETHotfix.GameManager;
using ETHotfix.Proto;
using GameClass;
using UnityEngine.EventSystems;
using System;

namespace ETHotfix
{
    public class NewbeeUI_InterceptClick : UIControllerBase, IUIUpdator
    {
        [UIFieldInit("intercepter")]
        public Button Intercepter;

        RectTransform Target = null;
        public Func<ETTask<GameObject>> TargetFinder { get; private set; }

        public async ETTask InterceptClick(Func<ETTask<GameObject>> targetFinder)
        {
            TargetFinder = targetFinder;
            await GetTarget();

            bool isClick = false;
            Intercepter.onClick.AddOnce(() => isClick = true);
            await new WaitUntil(() => isClick);
        }

        async ETTask GetTarget()
        {
            var go = await TargetFinder.Invoke();
            Target = go.transform as RectTransform;
        }

        public async void OnUpdate()
        {
            if (Target == null)
            {
                Hide();
                await GetTarget();
                Show();
            }
            else
            {
                var cepterRect = Intercepter.transform as RectTransform;
                cepterRect.sizeDelta = Target.sizeDelta;
                cepterRect.offsetMin = Target.offsetMin;
                cepterRect.offsetMax = Target.offsetMax;
                cepterRect.anchorMax = Target.anchorMax;
                cepterRect.anchorMin = Target.anchorMin;
                cepterRect.pivot = Target.pivot;
                cepterRect.position = Target.position;
            }

            //UpdateAutoShow();
        }

        public string ViewModelName { get; set; }
        private void UpdateAutoShow()
        {
            if (gameObject == null) return;

            if (string.IsNullOrEmpty(ViewModelName)) return;

            if (GameDocument.Instance.UIManager.GetTopUIViewModelNameInWindowRoot() == ViewModelName)
            {
                gameObject.transform.localScale = Vector3.one;
            }
            else
            {
                gameObject.transform.localScale = Vector3.zero;
            }
        }
    }
}
