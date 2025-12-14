using UnityEngine;
using UnityEngine.UI;
using ETModel;
using ETHotfix.GameManager;
using ETHotfix.Proto;
using GameClass;
using System.Collections;

namespace ETHotfix
{
    [UIViewModel("TapEffect", EnumUIType.Window)]
    public partial class TapEffect : UIViewModelBase
    {
        public override bool Topmonst => true;

        private Coroutine anim;

        protected override void OnAwake()
        {
            Mask.EnableRaycast = false;
            Mask.Visible = false;
        }

        public void SetEffect()
        {
            if (anim != null)
            {
                StopCoroutine(anim);
                anim = null;
            }

            anim = StartCoroutine(EffectShow(0.5f));
        }

        IEnumerator EffectShow(float duration)
        {
            yield return null;

            EffectNode.gameObject.SetActive(false);
            EffectNode.gameObject.SetActive(true);
            EffectNode.transform.position = GameDocument.Instance.UIManager.ScreenToWorldPos(Input.mousePosition);

            yield return new WaitForSeconds(duration);

            EffectNode.gameObject.SetActive(false);
        }
    }
}
