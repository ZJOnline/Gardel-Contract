using UnityEngine;
using UnityEngine.UI;
using ETModel;
using ETHotfix.GameManager;
using ETHotfix.Proto;
using GameClass;
using System;
using System.Collections.Generic;
using Spine.Unity;

namespace ETHotfix
{
    public class MainLineAnimControl : UIControllerBase
    {
        [UIFieldInit("donghua")]
        public UnityEngine.Animation donghua_Animation;
        [UIFieldInit("donghua")]
        public UnityEngine.CanvasGroup donghua_CanvasGroup;

        private bool isAnimOver;

        public Action ActionOver;

        private bool isJump;

        private MainLineAnim mainLineAnimStep;

        private List<Animation> _animations = new List<Animation>();
        private List<SkeletonGraphic> _skeletonGraphics = new List<SkeletonGraphic>();
        private List<ParticleSystem> _particleSystems = new List<ParticleSystem>();
        private List<AudioSource> _AudioList = new List<AudioSource>();
        int localspeed;
        protected override void OnAwake()
        {
            donghua_Animation.AddClipPlayEnd(donghua_Animation.clip, OnAnimationEnd);
            var config = gameObject.GetComponent<MainLineAnimConfig>();
            if (config != null)
            {
                mainLineAnimStep = MainLineAnim.Parse(config);
                foreach (var item in mainLineAnimStep.AnimSetDataConfig)
                {
                    donghua_Animation.AddClipByTimeEvent(donghua_Animation.clip, item.time, item.AudioId.ToString(), OnByTimeAudio);
                }
                foreach (var item in config.ControllComponents)
                {
                    if (item is Animation animation)
                    {
                        _animations.Add(animation);
                    }
                    else if (item is SkeletonGraphic skeleton)
                    {
                        _skeletonGraphics.Add(skeleton);
                    }
                    else if (item is ParticleSystem particle)
                    {
                        _particleSystems.Add(particle);
                    }
                }
                OnBgAudio(mainLineAnimStep.BackgroudAudioId);
            }
        }

        private void OnByTimeAudio(string clipName, string arg2)
        {
            var audioId = 0;
            int.TryParse(arg2, out audioId);
            if (audioId > 0)
            {
                AudioSource audio = AudioManager.PlaySound(audioId);
                if (audio == null)
                    return;
                audio.pitch = localspeed;
                _AudioList.Add(audio);
            }
        }

        private void OnBgAudio(int audioId)
        {
            if (audioId > 0)
            {
                AudioManager.PlayBGM(audioId);
            }
        }


        protected override void OnShow()
        {
            //isAnimOver = false;
            localspeed = 1;
        }

        private void OnAnimationEnd(string obj)
        {
            //foreach (AnimationState state in donghua_Animation)
            //    state.speed = 1;
            //isAnimOver = true;

            ActionOver?.Invoke();
        }

        public void SetJump(int speed)
        {
            localspeed = speed;
            SetSpeed(localspeed);
        }

        private void SetSpeed(int localspeed)
        {
            for (int i = 0; i < _animations.Count; i++)
            {
                Animation item = _animations[i];
                foreach (AnimationState state in item)
                    state.speed = localspeed;
            }
            foreach (var item in _particleSystems)
            {
                var main = item.main;
                main.simulationSpeed = localspeed;
            }
            foreach (var item in _skeletonGraphics)
            {
                item.timeScale = localspeed;
            }
            foreach (var audio in _AudioList)
            {
                if (audio != null)
                {
                    audio.pitch = localspeed;
                }
            }
            AudioManager.BgAudio.pitch = localspeed;
        }

        protected override void OnHide()
        {
            //SetSpeed(1);
            AudioManager.BgAudio.pitch = 1;
            _animations.Clear();
            _skeletonGraphics.Clear();
            _particleSystems.Clear();
            _AudioList.Clear();
        }
    }
}
