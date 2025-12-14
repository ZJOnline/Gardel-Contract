using Spine.Unity;
using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[RequireComponent(typeof(SkeletonGraphic))]
public class SpineSimpleAnimatorForUI : MonoBehaviour
{
    public List<PlayParam> PlayParamList = new List<PlayParam>();

    private SkeletonGraphic skeleton;

    private void Awake()
    {
        skeleton = GetComponent<SkeletonGraphic>();
    }

    private void OnEnable()
    {
        StartCoroutine(PlayLoop());
    }

    private IEnumerator PlayLoop()
    {
        while (true)
        {
            foreach (var p in PlayParamList)
            {
                Debug.Log("playing");
                skeleton.AnimationState.SetAnimation(0, p.AnimationName, true);
                yield return new WaitForSeconds(p.PlayTime);
            }
        }
    }

    [Serializable]
    public struct PlayParam
    {
        public string AnimationName;
        public float PlayTime;
    }
}
