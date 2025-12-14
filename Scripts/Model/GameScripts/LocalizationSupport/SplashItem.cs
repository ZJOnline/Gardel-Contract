using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using DG.Tweening;
using UnityEngine.Video;
using UnityEngine.Events;
using ETModel;
using UnityEngine.UI;

public class SplashItem : MonoBehaviour
{
    public VideoPlayer movie;
    public Image image;
    public CanvasGroup canvasGroup;
    public bool PlayFinished { get; private set; }

    double playRemain = 0;
    public async ETTask BeginPlay()
    {
        if (movie != null)
        {
            movie.Play();
            playRemain = movie.length;
        }
        else if (image == null || image != null && image.sprite==null||
            image != null && image.sprite != null&& string.IsNullOrEmpty(image.sprite.name)||
            canvasGroup==null)
        {
            SetFinish();
        }
        else
        {
            var s = DOTween.Sequence();
            if (canvasGroup!=null)
            {
                s.Append(canvasGroup.DOFade(1, 1.5f).SetEase(Ease.Linear));
                s.Append(canvasGroup.DOFade(1, 1f).SetEase(Ease.Linear));
                s.Append(canvasGroup.DOFade(0, 1.5f).SetEase(Ease.Linear));
            }
            else
            {
                s.Append(canvasGroup.DOFade(1, 1.5f).SetEase(Ease.Linear));
                s.Append(canvasGroup.DOFade(1, 1f).SetEase(Ease.Linear));
                s.Append(canvasGroup.DOFade(0, 1.5f).SetEase(Ease.Linear));
            }
            s.onComplete = SetFinish;
        }


        while (!PlayFinished) await Awaiters.NextFrame;
    }

    public void SetFinish()
    {
        PlayFinished = true;
        gameObject.SetActive(false);
    }

    private void Update()
    {
        playRemain -= Time.deltaTime;
        if (movie != null && playRemain <= 0)
        {
            SetFinish();
        }
    }
}
