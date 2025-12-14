using GameClass;
using UnityEngine;
using UnityEngine.UI;
using DG.Tweening;
using System.Collections;

namespace ETModel
{
    public class MistFloatText : MonoBehaviour
    {
        public Text UI_FloatText;
        public Transform root;
        private Coroutine aniCoroutine;

        public bool IsVisible => gameObject.activeSelf;

        IEnumerator FloatContentAnimation(string text)
        {
            UI_FloatText.text = text;
            root.localScale = Vector3.zero;

            ILDotween.To(
                () => root.localScale,
                (x) => root.localScale = x,
                Vector3.one
                , 0.2f).SetEase(Ease.InOutBack);

            yield return new WaitForSeconds(3f);

            ILDotween.To(
                () => root.localScale,
                (x) => root.localScale = x,
                Vector3.zero
                , 0.2f).SetEase(Ease.InOutBack);

            yield return new WaitForSeconds(0.2f);

            if (gameObject != null)
                gameObject.SetActive(false);
        }

        private void OnDisable()
        {
            if (aniCoroutine != null)
            {
                StopCoroutine(aniCoroutine);
                aniCoroutine = null;
            }
        }

        public void SetFloatContent(string text)
        {
            if (aniCoroutine != null)
                StopCoroutine(aniCoroutine);

            gameObject.SetActive(true);
            if (gameObject.activeInHierarchy)
                aniCoroutine = StartCoroutine(FloatContentAnimation(text));
        }
    }
}
