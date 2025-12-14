using Coffee.UIExtensions;
using GameClass.Effect;
using Spine.Unity;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace ETHotfix
{
    public class UIEffectObject : UIControllerBase
    {
        public void Play()
        {
            foreach (var com in EffectCom)
                Play(com);
        }

        public void Play(string Name)
        {
            foreach (var com in EffectCom)
                Play(com, Name);
        }

        public void Play(string animationName, string sgAnimationName)
        {
            foreach (var com in EffectCom)
            {
                Play(com, animationName, sgAnimationName);
            }
        }

        public void Pause()
        {
            foreach (var com in EffectCom)
                Pause(com);
        }

        public void StopAnimationInLast()
        {
            foreach (var com in EffectCom)
                StopAnimationInLast(com);
        }

        public void Resume()
        {
            foreach (var com in EffectCom)
                Resume(com);
        }
        public void Stop()
        {
            foreach (var com in EffectCom)
                Stop(com);
        }

        public void Reverse()
        {
            foreach (var com in EffectCom)
                Reverse(com);
        }

        public void SetSpeed(float speed)
        {
            foreach (var com in EffectCom)
            {
                SetSpeed(com, speed);
            }
        }

        private List<UnityEngine.Component> EffectCom;

        private bool inited = false;

        public void Init()
        {
            if (inited) return;
            EffectCom = new List<UnityEngine.Component>();
            foreach (var comp in gameObject.GetComponentsInChildren<UnityEngine.Component>())
            {
                switch (comp)
                {
                    case ParticleSystem ps:
                        if (comp.gameObject.GetComponent<UIParticle>() == null)
                        {
                            var up = comp.gameObject.AddComponent<UIParticle>();
                        }
                        EffectCom.Add(comp);
                        var main = ps.main;
                        main.simulationSpeed = 1;
                        break;
                    case Animator at:
                        at.speed = 1;
                        break;
                    case Animation an:
                        foreach (AnimationState state in an)
                            state.speed = 1;
                        EffectCom.Add(comp);
                        break;
                    case SkeletonGraphic sg:
                        // sg.AnimationState.SetAnimation(0,"idle",true);
                        EffectCom.Add(comp);
                        break;
                }
            }
        }

        void Reverse(UnityEngine.Component comp)
        {
            switch (comp)
            {
                case ParticleSystem ps:
                    ps.time = 0;
                    ps.Play();
                    break;
                case Animator at:
                    at.speed = -1;
                    at.enabled = true;
                    at.Play(EffectAssetUtil.EffectAnimatorStateName);
                    //at.Update(0f);
                    break;
                case Animation an:
                    an.enabled = true;
                    foreach (AnimationState state in an)
                    {
                        state.speed = -1;
                        if (!an.isPlaying)
                        {
                            state.normalizedTime = 1;
                        }
                    }
                    an.Play();
                    break;
            }
        }

        void Play(UnityEngine.Component comp)
        {
            switch (comp)
            {
                case ParticleSystem ps:
                    ps.time = 0;
                    var main = ps.main;
                    main.simulationSpeed = 1;
                    ps.Play(true);
                    break;
                case Animator at:
                    at.speed = 1;
                    at.enabled = true;
                    at.Play(EffectAssetUtil.EffectAnimatorStateName, 0, 0f);
                    at.Update(0f);
                    break;
                case Animation an:
                    an.enabled = true;
                    foreach (AnimationState state in an)
                        state.speed = 1;
                    an.Play();
                    break;
            }
        }

        void Play(UnityEngine.Component comp, string name)
        {
            switch (comp)
            {
                case ParticleSystem ps:
                    ps.time = 0;
                    var main = ps.main;
                    main.simulationSpeed = 1;
                    ps.Play(true);
                    break;
                case Animator at:
                    at.speed = 1;
                    at.enabled = true;
                    at.Play(EffectAssetUtil.EffectAnimatorStateName, 0, 0f);
                    at.Update(0f);
                    break;
                case Animation an:
                    an.enabled = true;
                    foreach (AnimationState state in an)
                        state.speed = 1;
                    an.Play(name);
                    break;
                case SkeletonGraphic sg:
                    sg.AnimationState.SetAnimation(0, name, false);
                    break;
            }
        }

        void Play(UnityEngine.Component comp, string animationName, string sgAnimationName)
        {
            switch (comp)
            {
                case ParticleSystem ps:
                    ps.time = 0;
                    var main = ps.main;
                    main.simulationSpeed = 1;
                    ps.Play(true);
                    break;
                case Animator at:
                    at.speed = 1;
                    at.enabled = true;
                    at.Play(EffectAssetUtil.EffectAnimatorStateName, 0, 0f);
                    at.Update(0f);
                    break;
                case Animation an:
                    an.enabled = true;
                    foreach (AnimationState state in an)
                        state.speed = 1;
                    if (!string.IsNullOrEmpty(animationName))
                    {
                        an.Play(animationName);
                    }
                    break;
                case SkeletonGraphic sg:
                    sg.AnimationState.SetAnimation(0, sgAnimationName, false);
                    break;
            }
        }

        void Pause(UnityEngine.Component comp)
        {
            switch (comp)
            {
                case ParticleSystem ps:
                    ps.Pause(true);
                    break;
                case Animator at:
                    at.speed = 0;
                    break;
                case Animation an:
                    foreach (AnimationState state in an)
                        state.speed = 0;
                    break;
            }
        }

        void StopAnimationInLast(UnityEngine.Component comp, string name = null)
        {
            switch (comp)
            {
                case ParticleSystem ps:
                    break;
                case Animator at:
                    break;
                case Animation an:
                    if (string.IsNullOrEmpty(name))
                    {
                        name = an.clip.name;
                    }
                    AnimationState state = an[name];
                    an.Play(name);
                    state.time = state.length;
                    an.Sample();
                    state.enabled = false;
                    break;
            }
        }


        void Resume(UnityEngine.Component comp)
        {
            switch (comp)
            {
                case ParticleSystem ps:
                    ps.Play(true);
                    break;
                case Animator at:
                    at.speed = 1;
                    break;
                case Animation an:
                    foreach (AnimationState state in an)
                        state.speed = 1;
                    break;
            }
        }

        void Stop(UnityEngine.Component comp)
        {
            switch (comp)
            {
                case ParticleSystem ps:
                    ps.Stop(true);
                    ps.Clear();
                    break;
                case Animator at:
                    at.enabled = false;
                    break;
                case Animation an:
                    an.enabled = false;
                    break;
            }
        }

        void SetSpeed(UnityEngine.Component comp, float speed)
        {
            switch (comp)
            {
                case ParticleSystem ps:
                    var main = ps.main;
                    main.simulationSpeed = speed;
                    break;
                case Animator at:
                    at.speed = speed;
                    break;
                case Animation an:
                    foreach (AnimationState state in an)
                        state.speed = speed;
                    break;
                case SkeletonGraphic sg:
                    sg.AnimationState.GetCurrent(0).TimeScale = speed;
                    break;
            }
        }
    }
}
