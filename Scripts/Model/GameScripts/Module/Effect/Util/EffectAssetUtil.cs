using FightLogic_Hotfix.Scripts.LogicObject;
using Spine.Unity;
using System.ComponentModel;
using UnityEngine;
using Component = UnityEngine.Component;

namespace GameClass.Effect
{
    public enum EffectDepthType
    {
        [Description("自动调节")]
        Normal = 0,
        [Description("底层")]
        Bottom = 1,
        [Description("顶层")]
        Top = 2,
    }

    public enum EffectScaleType
    {
        [Description("不缩放")]
        None = 0,
        [Description("根据模型比例缩放")]
        ModelScale = 1,
        [Description("根据模型尺寸缩放")]
        ModelSize = 2,
    }

    public enum EffectType
    {
        ParticleSystem,
        Spine,
    }

    public static class EffectAssetUtil
    {
        public static readonly string EffectLevelName = "_Level";
        public static readonly int EffectAssetLevelCount = 4;
        public static readonly string EffectAnimatorStateName = "_fx";//特效animator状态机播放状态统一命名

        public static void Play(this EffectLevelPropsProxy proxy)
        {
            if (proxy != null && proxy.Components != null && proxy.Components.Length > 0)
            {
                for (int i = 0; i < proxy.Components.Length; ++i)
                {
                    Component component = proxy.Components[i];
                    if (component != null)
                    {
                        if (component is Animator animator)
                        {
                            animator.speed = 1;
                            animator.enabled = true;
                            animator.Play(EffectAnimatorStateName, 0, 0f);
                            animator.Update(0f);
                        }
                        else if (component is Animation animation)
                        {
                            animation.enabled = true;
                            foreach (AnimationState state in animation)
                            {
                                state.speed = 1;
                            }
                            animation.Play();
                        }
                        else if (component is ParticleSystem ps)
                        {
                            ps.time = 0;
                            var main = ps.main;
                            main.simulationSpeed = 1;
                            ps.Play(true);
                        }
                        else if (component is TrailRenderer tr)
                        {
                            tr.enabled = true;
                        }
                        else if (component is Renderer renderer)
                        {
                            renderer.enabled = true;
                        }
                        else if(component is SkeletonAnimation sa)
                        {
                            sa.AnimationState.SetAnimation(0, AnimationName.Idle, false);
                        }
                    }
                }
            }
        }

        public static void Pause(this EffectLevelPropsProxy proxy)
        {
            if (proxy != null && proxy.Components != null && proxy.Components.Length > 0)
            {
                for (int i = 0; i < proxy.Components.Length; ++i)
                {
                    Component component = proxy.Components[i];
                    if (component != null)
                    {
                        if (component is Animator)
                        {
                            (component as Animator).speed = 0;
                        }
                        else if(component is Animation)
                        {
                            Animation animation = component as Animation;
                            foreach (AnimationState state in animation)
                            {
                                state.speed = 0;
                            }
                        }
                        else if (component is ParticleSystem)
                        {
                            (component as ParticleSystem).Pause(true);
                        }

                    }
                }
            }
        }

        public static void Resume(this EffectLevelPropsProxy proxy)
        {
            if (proxy != null && proxy.Components != null && proxy.Components.Length > 0)
            {
                for (int i = 0; i < proxy.Components.Length; ++i)
                {
                    Component component = proxy.Components[i];
                    if (component != null)
                    {
                        if (component is Animator animator)
                        {
                            animator.speed = 1;
                        }
                        else if (component is Animation animation)
                        {
                            foreach (AnimationState state in animation)
                            {
                                state.speed = 1;
                            }
                        }
                        else if (component is ParticleSystem ps)
                        {
                            ps.Play(true);
                        }
                    }
                }
            }
        }

        public static void Stop(this EffectLevelPropsProxy proxy)
        {
            if (proxy != null && proxy.Components != null && proxy.Components.Length > 0)
            {
                for (int i = 0; i < proxy.Components.Length; ++i)
                {
                    Component component = proxy.Components[i];
                    if (component != null)
                    {
                        if (component is Animator animator)
                        {
                            animator.enabled = false;
                        }
                        else if(component is Animation animation)
                        {
                            animation.enabled = false;
                        }
                        else if (component is ParticleSystem ps)
                        {
                            ps.Stop(true);
                            ps.Clear();
                        }
                        else if (component is TrailRenderer tr)
                        {
                            tr.Clear();
                            tr.enabled = false;
                        }
                        else if (component is Renderer renderer)
                        {
                            renderer.enabled = false;
                        }
                    }
                }
            }
        }

        public static void SetTransformScale(this EffectLevelPropsProxy proxy, float factor)
        {
            if (proxy != null && proxy.Components != null && proxy.Components.Length > 0)
            {
                for (int i = 0; i < proxy.Components.Length; ++i)
                {
                    Component component = proxy.Components[i];
                    if (component != null)
                    {
                        if (component is ParticleSystem)
                        {
                            ParticleSystem ps = component as ParticleSystem;
                            var main = ps.main;
                            main.startSpeedMultiplier *= factor;
                            main.startSizeMultiplier *= factor;
                            main.gravityModifierMultiplier *= factor;
                        }
                        else if (component is TrailRenderer)
                        {
                            (component as TrailRenderer).startWidth *= factor;
                            (component as TrailRenderer).endWidth *= factor;
                        }
                        else
                        {
                            component.transform.localScale *= factor;
                        }
                    }
                }
            }
        }

        public static void SetTransformLocalScale(GameObject gameObject, Vector3 scale)
        {
            if (gameObject != null)
            {
                gameObject.transform.localScale = scale;
            }
        }

        public static void SetEffectSpeed(this EffectLevelPropsProxy proxy, float factor)
        {
            if (proxy != null && proxy.Components != null && proxy.Components.Length > 0)
            {
                for (int i = 0; i < proxy.Components.Length; ++i)
                {
                    Component component = proxy.Components[i];
                    if (component != null)
                    {
                        if (component is Animator animator)
                        {
                            animator.speed = factor;
                        }
                        else if(component is Animation animation)
                        {
                            foreach (AnimationState state in animation)
                            {
                                state.speed = factor;
                            }
                        }
                        else if (component is ParticleSystem ps)
                        {
                            var main = ps.main;
                            main.simulationSpeed = factor;
                        }
                        else if (component is SkeletonAnimation sa)
                        {
                            sa.AnimationState.GetCurrent(0).TimeScale = factor;
                        }
                    }
                }
            }
        }
    }
}