using UnityEngine;
using System.Collections.Generic;

namespace GPCommon
{
    public interface IAudioLoader
    {
        AudioClip LoadAudioClip(string assetName);
    }

    public class AudioChannel
    {
        public enum Type
        {
            Single,
            Multiply
        }

        private float _volume = 1f;
        private readonly List<AudioSource> _sources = new List<AudioSource>();

        private readonly GameObject _parent;
        private readonly IAudioLoader _loader;
        private readonly Type _type;

        public float Volume
        {
            get { return _volume; }
            set
            {
                _volume = Mathf.Clamp01(value);
                _sources.ForEach(x => x.volume = _volume);
            }
        }

        public AudioChannel(GameObject parent, IAudioLoader loader, Type type)
        {
            _parent = parent;
            _loader = loader;
            _type = type;
        }

        public AudioSource Play(string clipName, bool loop = false)
        {
#if DEBUG_AUDIO
            Debug.Log("AudioChannel::PlayOnce -> " + clipName);
#endif

            var clip = _loader.LoadAudioClip(clipName);
            if (clip == null) return null;

            var pickedSource = PickAudioSource();

            pickedSource.loop = loop;
            pickedSource.clip = clip;
            pickedSource.volume = Volume;

            if (loop)
            {
                pickedSource.Play();
            }
            else
            {
                pickedSource.PlayOneShot(clip);
            }

            return pickedSource;
        }

        public void Pause()
        {
            _sources.ForEach(x => x.Pause());
        }

        public void Resume()
        {
            _sources.ForEach(x => x.Play());
        }

        public void Stop()
        {
            _sources.ForEach(x => x.Stop());
        }

        public void Mute()
        {
            Volume = 0f;
        }

        private AudioSource PickAudioSource()
        {
            if (_type == Type.Single)
            {
                if (_sources.Count == 0)
                    _sources.Add(_parent.AddComponent<AudioSource>());

                return _sources[0];
            }
            else
            {
                var t =
                    _sources.Find(x => !x.isPlaying);

                if (t == null)
                {
                    t = _parent.AddComponent<AudioSource>();
                    _sources.Add(t);
                }
                else
                {
                    t.pitch = 1;
                }

                return t;
            }
        }
    }


    public static class AudioManager
    {
        private static GameObject _instance;
        private static AudioListener _listener;
        private static AudioChannel _bgm;
        private static AudioChannel _sfx;

        public static void Init(IAudioLoader audioLoader)
        {
            if (_instance != null) return;

            _instance = new GameObject("[AudioManager]");
            _listener = _instance.AddComponent<AudioListener>();

            Object.DontDestroyOnLoad(_instance);

            _bgm = new AudioChannel(_instance, audioLoader, AudioChannel.Type.Single);
            _sfx = new AudioChannel(_instance, audioLoader, AudioChannel.Type.Multiply);
        }

        public static AudioListener GetAudioListener()
        {
            return _listener;
        }

        public static AudioSource PlaySound(this string assetName, bool loop = false)
        {
            return _sfx.Play(assetName, loop);
        }

        public static AudioSource PlayBgm(this string assetName)
        {
            return _bgm.Play(assetName, true);
        }

        public static void PauseBgm()
        {
            _bgm.Pause();
        }

        public static void SetBgmVolume(float v)
        {
            _bgm.Volume = v;
        }

        public static void SetSfxVolume(float v)
        {
            _sfx.Volume = v;
        }
    }
}