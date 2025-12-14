using ETModel;
using GameClass;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace ETHotfix
{
    [UIViewModel("NetWaitingMask", EnumUIType.Window)]
    public partial class NetWaitingMask : UIViewModelBase
    {
        private Coroutine maskCor;

        public override bool Topmonst => true;

        protected override void OnAwake()
        {
            base.Mask.Alpha = 0f;
        }

        protected override void OnWillShow()
        {
        }

        protected async override ETTask OnWillHide()
        {
            return;
        }

        public void ShowMask()
        {
            if (maskCor != null)
                StopCoroutine(maskCor);
            TipsNode.gameObject.SetActive(false);
            maskCor = StartCoroutine(ShowMaskCor());
        }

        public void ShowMaskTips()
        {
            TipsNode.gameObject.SetActive(true);
        }

        IEnumerator ShowMaskCor()
        {
            if (Mask != null)
                Mask.gameObject.SetActive(false);

            yield return new WaitForSeconds(0.5f);

            if (Mask != null)
                Mask.gameObject.SetActive(true);
        }
    }
}
