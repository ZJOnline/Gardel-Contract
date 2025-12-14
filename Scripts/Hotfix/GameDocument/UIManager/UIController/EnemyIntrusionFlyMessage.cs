using DG.Tweening;
using DG.Tweening.Core;
using DG.Tweening.Plugins.Options;
using ETHotfix;
using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using ETModel;
public class EnemyIntrusionFlyMessage : UIControllerBase
{
    [UIFieldInit("messageLabel")]
    public Text messageLabel;
    [UIFieldInit("Image")]
    public Image Imagebg;
    private TweenerCore<Vector3, Vector3, VectorOptions> doMove;

    private Action Oncomplete;
    public void SetGiftMessage(string content, Action complete, int flyIndex)
    {
        messageLabel.text = content;
        //强制刷新算图片宽度
        Canvas.ForceUpdateCanvases();
        float startX = Screen.width / 2 + Imagebg.rectTransform.rect.width / 2;
        int startY = 245 - flyIndex * 40;

        float endX = -(Screen.width / 2 + Imagebg.rectTransform.rect.width / 2);
        Imagebg.transform.localPosition = new Vector3(startX, startY);

        //设置弹幕效果(从屏幕右边飞到左边)         
        doMove = DOTween.To(
            () => Imagebg.transform.localPosition,
            (value) => Imagebg.transform.localPosition = value
        , new Vector3(endX, startY, 0), 10);
        doMove.SetEase(Ease.Linear);
        doMove.OnCompleteEx(complete);
        Oncomplete = complete;
    }

    protected override void OnHide()
    {
        doMove.Kill(true);
        doMove = null;
        var view = GameDocument.Instance.UIManager.GetUIViewModel<EnemyIntrusionView>();
        if (view != null && view.UIState == EnumViewState.Shown)
        {
            view.KillinfoShowCount--;
            view.ShowkillInfo();
        }
    }



}
