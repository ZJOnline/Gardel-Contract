using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
/// <summary>
/// timeline 里的回调没有返回动画名字，需要自己获取，animator只获取了0层级的动画
/// </summary>
public class AnimationEventUtil : MonoBehaviour
{
    public System.Action<string> PlayeEnd;
    public System.Action<string, string> FuncAction;
    public Animator animator;
    public Animation animationObj;
    private void Awake()
    {
        animationObj = gameObject.GetComponent<Animation>();
        animator = gameObject.GetComponent<Animator>();
    }
    public void RegistPlayeEnd(Action<string> playeEnd)
    {
        UnRegistPlayeEnd(playeEnd);
        PlayeEnd += playeEnd;
    }
    public void UnRegistPlayeEnd(Action<string> playeEnd)
    {
        PlayeEnd -= playeEnd;
    }
    public void RegistFunc(Action<string, string> funcAction)
    {
        UnRegistFunc(funcAction);
        FuncAction += funcAction;
    }
    public void UnRegistFunc(Action<string, string> funcAction)
    {
        FuncAction -= funcAction;
    }
    public void PlayEnd()
    {
        if (animationObj != null)
        {
            foreach (AnimationState it in animationObj)
            {
                if (animationObj.IsPlaying(it.name))
                {
                    DelayPlayEnd(it.name);
                    return;
                }
            }
        }
        if (animator != null)
        {
            if (animator.GetCurrentAnimatorClipInfoCount(0) > 0)
            {
                DelayPlayEnd(animator.GetCurrentAnimatorClipInfo(0)[0].clip.name);
            }
            else
            {
                DelayPlayEnd("");
            }
        }
    }

    /// <summary>
    /// 等一帧，防止在Animation事件回调中销毁Animation，导致Crash！
    /// </summary>
    private async void DelayPlayEnd(string clipName)
    {
        await Awaiters.NextFrame;
        PlayeEnd?.Invoke(clipName);
    }

    public void Function(string obj)
    {
        //Debug.Log("Function=>" + obj);
        if (animationObj != null)
        {
            foreach (AnimationState it in animationObj)
            {
                if (animationObj.IsPlaying(it.name))
                {
                    FuncAction?.Invoke(it.name, obj);
                    return;
                }
            }
        }
        if (animator != null)
        {
            if (animator.GetCurrentAnimatorClipInfo(0).Length > 0)
            {
                FuncAction?.Invoke(animator.GetCurrentAnimatorClipInfo(0)[0].clip.name, obj);
            }
            else
            {
                FuncAction?.Invoke("", obj);
            }
        }
    }
}
public static class AniamtionExtension
{
    public static AnimationEventUtil AddAnimationEventUtil(this Animation animation)
    {
        if (animation == null)
            return null;
        AnimationEventUtil eventUtil = animation.gameObject.GetComponent<AnimationEventUtil>();
        if (eventUtil == null)
        {
            eventUtil = animation.gameObject.AddComponent<AnimationEventUtil>();
        }
        return eventUtil;
    }
    public static AnimationEventUtil AddAnimationEventUtil(this Animator animation)
    {
        if (animation == null)
            return null;
        AnimationEventUtil eventUtil = animation.gameObject.GetComponent<AnimationEventUtil>();
        if (eventUtil == null)
        {
            eventUtil = animation.gameObject.AddComponent<AnimationEventUtil>();
        }
        return eventUtil;
    }
    public static void AddClipPlayEnd(this Animation animation, AnimationClip clip, System.Action<string> onfinsh)
    {
        animation.AddAnimationEventUtil().PlayeEnd += onfinsh;
        clip.AddPlayEndEvent();
    }
    public static void AddClipPlayEnd(this Animation animation, System.Action<string> onfinsh, bool isNeedAll = false)
    {
        animation.AddAnimationEventUtil().PlayeEnd += onfinsh;
        if (!isNeedAll)
        {
            animation.clip.AddPlayEndEvent();
        }
        else
        {
            foreach (AnimationState item in animation)
            {
                animation.GetClip(item.name).AddPlayEndEvent();
            }
        }
    }
    const string playeEndStr = "PlayEnd";
    const string functionStr = "Function";
    public static void AddPlayEndEvent(this AnimationClip animationClip)
    {
        foreach (var clipEvent in animationClip.events)
        {
            if (clipEvent.functionName == playeEndStr)
            {
                return;
            }
        }

        AnimationEvent animationEvent = new AnimationEvent();
        animationEvent.functionName = playeEndStr;
        animationEvent.time = animationClip.length;
        animationClip.AddEvent(animationEvent);
    }
    public static void AddClipByTimeEvent(this Animation animation, AnimationClip clip, float time, string stringParameter, System.Action<string, string> onfinsh)
    {
        animation.AddAnimationEventUtil().RegistFunc(onfinsh);
        clip.AddEventByTimeEx(time, stringParameter);
    }
    public static void AddClipByFrameEvent(this Animation animation, AnimationClip clip, int frame, string stringParameter, System.Action<string, string> onfinsh)
    {
        animation.AddAnimationEventUtil().RegistFunc(onfinsh);
        clip.AddEventByFrameEx(frame, stringParameter);
    }
    /// <summary>
    /// 固定时间回调
    /// </summary>
    /// <param name="animationClip"></param>
    /// <param name="time"></param>
    /// <param name="stringParameter"></param>
    public static void AddEventByTimeEx(this AnimationClip animationClip, float time, string stringParameter)
    {
        foreach (var clipEvent in animationClip.events)
        {
            if (clipEvent.functionName == functionStr && clipEvent.time == time)
                return;
        }
        AnimationEvent animationEvent = new AnimationEvent();
        animationEvent.functionName = functionStr;
        animationEvent.time = time;
        animationEvent.stringParameter = stringParameter;
        animationClip.AddEvent(animationEvent);
    }
    /// <summary>
    /// 固定帧数回调
    /// </summary>
    /// <param name="animationClip"></param>
    /// <param name="frame"></param>
    /// <param name="stringParameter"></param>
    public static void AddEventByFrameEx(this AnimationClip animationClip, int frame, string stringParameter)
    {
        float time = (float)frame / animationClip.frameRate;
        animationClip.AddEventByTimeEx(time, stringParameter);
    }
    /// <summary>
    /// 将动画停止在某一时刻帧
    /// </summary>
    /// <param name="ani"></param>
    /// <param name="name"></param>
    public static void StopAnimationInTime(this Animation ani, float time, string name = null)
    {
        if (string.IsNullOrEmpty(name))
        {
            name = ani.clip.name;
        }
        AnimationState state = ani[name];
        ani.Play(name);
        state.time = time;
        ani.Sample();
        state.enabled = false;
    }
    /// <summary>
    /// 将动画停止在某一时刻帧
    /// </summary>
    /// <param name="ani"></param>
    /// <param name="name"></param>
    public static void StopAnimationInFrament(this Animation ani, int frame, string name = null)
    {

        if (string.IsNullOrEmpty(name))
        {
            name = ani.clip.name;
        }
        AnimationState state = ani[name];
        float time = (float)frame / state.clip.frameRate;
        ani.Play(name);
        state.time = time;
        ani.Sample();
        state.enabled = false;
    }
    /// <summary>
    /// 将动画停止在当前
    /// </summary>
    /// <param name="ani"></param>
    /// <param name="name"></param>
    public static void PausePlay(this Animation ani, string name = null)
    {
        if (string.IsNullOrEmpty(name))
        {
            name = ani.clip.name;
        }
        AnimationState state = ani[name];
        state.speed = 0;
    }
    public static void ContinuePlay(this Animation ani, string name = null)
    {
        if (string.IsNullOrEmpty(name))
        {
            name = ani.clip.name;
        }
        AnimationState state = ani[name];
        state.speed = 1;
    }
    /// <summary>
    /// 将动画停止在最后一帧
    /// </summary>
    /// <param name="ani"></param>
    /// <param name="name"></param>
    public static void StopAnimationInLast(this Animation ani, string name = null)
    {
        if (string.IsNullOrEmpty(name))
        {
            name = ani.clip.name;
        }
        AnimationState state = ani[name];
        ani.Play(name);
        state.time = state.length;
        ani.Sample();
        state.enabled = false;
    }
    /// <summary>
    /// 将动画停止在第一帧
    /// </summary>
    /// <param name="ani"></param>
    /// <param name="name"></param>
    public static void StopAnimationInFirst(this Animation ani, string name = null)
    {
        if (string.IsNullOrEmpty(name))
        {
            name = ani.clip.name;
        }
        AnimationState state = ani[name];
        ani.Play(name);
        state.time = 0;
        ani.Sample();
        state.enabled = false;
    }
}
