using UnityEngine;
using UnityEngine.UI;
using ETModel;
using ETHotfix.GameManager;
using ETHotfix.Proto;
using GameClass;
using System.Collections.Generic;
using System.Collections;
using DG.Tweening;

namespace ETHotfix
{
    public class TrainingReportPowerAnim : UIControllerBase
    {
        [UIFieldInit("TextPowerNum")]
        public GameClass.UI.LocalizationTextEx TextPowerNum;
        [UIFieldInit("Image_Power")]
        public CImage Image_Power;
        [UIFieldInit("Image_icon")]
        public List<CImage> Image_icon;

        [UISerializable]
        private bool isDefault;

        Tweener tweener_Power;
        Tweener tweener_Img;

        protected override void OnAwake()
        {

        }

        protected override void OnHide()
        {
            base.OnHide();
            if (tweener_Power != null)
            {
                tweener_Power.Kill();
                tweener_Power = null;
            }
            if (tweener_Img != null)
            {
                tweener_Img.Kill();
                tweener_Img = null;
            }
        }

        public void ShowAnim(long power, int reportcard, float duration = 1)
        {
            if (tweener_Power == null)
            {
                tweener_Power = DOTween.To(() => 0, (num) => { TextPowerNum.text = num.ToKMString(); }, power, duration);
            }
            else
            {
                tweener_Power.Complete();
                tweener_Power.ChangeStartValue(0);
                tweener_Power.ChangeEndValue(power);
                tweener_Power.Restart();
            }
            float endPorgress;
            if (isDefault)
            {
                ShowImg(0);
                endPorgress = 0.2f;
            }
            else
            {
                switch (reportcard)
                {
                    case 1:
                        ShowImg(2);
                        endPorgress = 0.9f;
                        break;
                    case 2:
                        ShowImg(1);
                        endPorgress = 0.7f;
                        break;
                    case 3:
                        ShowImg(0);
                        endPorgress = 0.5f;
                        break;
                    default:
                        ShowImg(0);
                        endPorgress = 0.3f;
                        break;
                }
            }
            if (tweener_Img == null)
            {
                tweener_Img = DOTween.To(() => 0, (num) => { Image_Power.fillAmount = num; }, endPorgress, duration);
            }
            else
            {
                tweener_Img.Complete();
                tweener_Img.ChangeStartValue(0);
                tweener_Img.ChangeEndValue(power);
                tweener_Img.Restart();
            }
        }

        private void ShowImg(int index)
        {
            for (int i = 0; i < Image_icon.Count; i++)
            {
                Image_icon[i].gameObject.SetActive(i == index);
            }
        }
    }
}
