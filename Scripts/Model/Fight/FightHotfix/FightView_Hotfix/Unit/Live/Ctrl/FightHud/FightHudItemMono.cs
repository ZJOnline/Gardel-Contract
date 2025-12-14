using System;
using UnityEngine;
using UnityEngine.UI;

public class FightHudItemMono : MonoBehaviour
{
    public FightHudText text;
    public Animation anim;
    public RectTransform rectTrans;
    private bool _isPlaying;
    private Action _callBack;


    private void OnEnable()
    {
        text.enabled = true;
        anim.enabled = true;
        rectTrans.SetAsLastSibling();
        rectTrans.localScale = Vector3.one;
    }

    private void OnDisable()
    {
        _isPlaying = false;
        anim.Stop();
        text.enabled = false;
        anim.enabled = false;
        rectTrans.localScale = Vector3.zero;
    }

    private void OnDestroy()
    {
        _callBack = null;
    }

    // Update is called once per frame
    void Update()
    {
        if(_isPlaying)
        {
            if(!anim.isPlaying)
            {
                _isPlaying = false;
                _callBack?.Invoke();
            }
        }
    }

    public void SetCallBack(Action callBack)
    {
        _callBack = callBack;
    }

    public void PlayAnimation(string animationName)
    {
        _isPlaying = true;
        //anim.Rewind();
        anim.Play(animationName);
    }

    public void SetPos(Vector2 pos)
    {
        rectTrans.anchoredPosition = pos;
    }
}
