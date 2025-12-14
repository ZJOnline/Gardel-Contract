using Coffee.UIExtensions;
using DG.Tweening;
using GameClass;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace ETHotfix
{
    public class CloudEffectMiss : UIControllerBase
    {
        [UIFieldInit("Cloud")]
        public CanvasGroup clouds;
        [UISerializable]
        public int CheckPoint;

        public IEnumerator MissEffect()
        {
            if (gameObject.activeSelf)
            {   //云消失的时候移动到云的位置
                //var view = GameDocument.Instance.UIManager.GetUIViewModel<MainLineView>();
                //if (view != null)
                //{
                //    var target = view.Map.MapImage.ParentMoveByChildScreenCenter(gameObject.transform);

                //    Debug.Log($"MoveMapPos after:{target}");
                //    view.Map.MapImage.DOLocalMove(target, 0.5f);

                //    yield return new WaitForSeconds(1f);
                //}

                ILDotween.To(
                    () => clouds.alpha,
                    (value) =>
                    {
                        clouds.alpha = value;
                    },
                    0,
                    1f
                    );
                yield return new WaitForSeconds(1f);
                gameObject.SetActive(false);
              
            }
            yield return MianlineAnim.EndFlag;
        }

    }
}
