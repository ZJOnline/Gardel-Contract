using Spine.Unity;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

[RequireComponent(typeof(SkeletonGraphic))]
public class SpineAutoPlay : MonoBehaviour
{
    public SkeletonGraphic SpineScript;

    private void OnEnable()
    {
        SpineScript.AnimationState.SetAnimation(0, SpineScript.startingAnimation, SpineScript.startingLoop);
    }
}
