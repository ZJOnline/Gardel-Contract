using DG.Tweening;
using ETModel;
using GameClass;
using GameClass.UI;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

namespace ETHotfix
{
    public class PetFight_GameStartCountDown : UIControllerBase
    {
        [UIFieldInit("Condition")]
        Text UI_ConditionText;
        [UIFieldInit("CountdownImg")]
        LocalizationImage UI_CountDownImg;
        [UIFieldInit("CountdownRoot")]
        GameObject UI_ConditionRoot;

        protected override void OnAwake()
        {
            UI_ConditionRoot.gameObject.SetActive(false);
            UI_CountDownImg.gameObject.SetActive(false);
        }

        public async ETTask StartAnimation(string conditionContent, RectTransform targetRect)
        {
            //var pre = GameDocument.Instance.StrLib[2021];
            if (UI_ConditionRoot != null)
                UI_ConditionRoot.gameObject.SetActive(true);
            if (UI_ConditionRoot != null)
                UI_ConditionText.text = conditionContent;
            if (UI_CountDownImg != null)
            {
                UI_CountDownImg.gameObject.SetActive(true);
                UI_CountDownImg.NeedLocaliztion = false;
            }

            string bundleName = null;
            if (UI_CountDownImg != null)
            {
                PlayCountImageAni();
                UI_CountDownImg.SetSprite(UISpriteLoader.PetFightView._zhandou_mz_3, true);
            }
            await 1f;
            if (UI_CountDownImg != null)
            {
                PlayCountImageAni();
                UI_CountDownImg.SetSprite(UISpriteLoader.PetFightView._zhandou_mz_2, true);
            }
            await 1f;
            if (UI_CountDownImg != null)
            {
                PlayCountImageAni();
                UI_CountDownImg.SetSprite(UISpriteLoader.PetFightView._zhandou_mz_1, true);
            }
            await 1f;
            if (UI_CountDownImg != null)
            {
                PlayCountImageAni();
                UI_CountDownImg.SetSprite(UISpriteLoader.PetFightView._zhandou_mz_kaishi, true);
            }
            await 1f;

            if (UI_CountDownImg != null)
                UI_CountDownImg.gameObject.SetActive(false);
            if (UI_ConditionRoot != null)
                UI_ConditionRoot.gameObject.SetActive(false);
            if (UI_ConditionText != null)
            {
                var temp = GameObject.Instantiate(UI_ConditionRoot.gameObject, gameObject.transform);
                temp.gameObject.SetActive(true);
                temp.transform.position = UI_ConditionRoot.transform.position;
                var rect = temp.transform as RectTransform;
                ILDotween.To(
                    () => temp.transform.position,
                    (value) => rect.position = value,
                    targetRect.position,
                    0.3f
                    ).SetEase(Ease.OutQuint);

                await 0.3f;

                GameObject.Destroy(temp.gameObject);
            }
        }

        void PlayCountImageAni()
        {
            UI_CountDownImg.transform.localScale = Vector3.one * 5;
            UI_CountDownImg.color = new Color(1, 1, 1, 0);
            ILDotween.To(
                () => UI_CountDownImg.transform.localScale,
                (value) =>
                {
                    UI_CountDownImg.transform.localScale = value;
                    UI_CountDownImg.color = new Color(1, 1, 1, 1 / value.x);
                },
                Vector3.one,
                0.3f
                ).SetEase(Ease.OutElastic);
        }
    }
}
