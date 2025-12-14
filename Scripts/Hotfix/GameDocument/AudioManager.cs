using Excel;
using ExcelModelBase;
using GameClass;
using System.Collections;
using UnityEngine;

namespace ETHotfix
{
    public partial class AudioManager : GameDocManagerBase
    {
        private static readonly string AUDIO_RES_KEY = "id";
        private DictionGetter<AudioRes> m_audioRes;
        private AudioAssetLoader m_audioLoader;
        static AudioManager s_instance;
        static AudioSource m_bgAudio;
        private static bool m_musicOn;
        private static bool m_soundOn;
        private static float m_musicVolume;
        private static float m_soundVolume;

        private static int forwardBgmId;
        private static int curBgId;
        public static int CurBgId { get => curBgId; }
        public static AudioSource BgAudio { get => m_bgAudio;  }

        public static AudioSource PlaySound(int audioId, bool loop = false)
        {
            if (!m_soundOn || audioId == 0) return null;

            float volume = s_instance.GetAudioVolume(audioId);
            string clip = s_instance.GetAudioAssetPath(audioId);
            clip = GameDocument.Instance.PlayerManager.GetStringMasterRes(clip);
            AudioSource audioSource = GPCommon.AudioManager.PlaySound(clip, loop);
            if (audioSource == null)
            {
                Debug.LogError($"Audio Id {audioId} not find clipName \"{clip}\"");
                return null;
            }
            audioSource.volume = m_soundVolume * volume;
            return audioSource;
        }

        public static async void PlayBGM(int audioId)
        {
            while (s_instance == null) await Awaiters.NextFrame;
            curBgId = audioId;
            float volume = s_instance.GetAudioVolume(audioId);
            string clip = s_instance.GetAudioAssetPath(audioId);
            clip = GameDocument.Instance.PlayerManager.GetStringMasterRes(clip);
            //Debug.Log("     " + clip);
            if ((clip != null) && (!(m_bgAudio != null && m_bgAudio.isPlaying && m_bgAudio.clip.name == clip)))//正在播放通一个背景音乐则不重播
            {
                m_bgAudio = GPCommon.AudioManager.PlayBgm(clip);
                if (m_bgAudio == null)
                {
                    Debug.LogError($"Audio Id {audioId} not find clipName \"{clip}\"");
                    return;
                }

                m_bgAudio.volume = m_musicVolume * volume;
            }
        }

        public static async void PauseBGM()
        {
            while (s_instance == null) await Awaiters.NextFrame;
            GPCommon.AudioManager.PauseBgm();
        }
        static AudioSource preAudioSource;
        static Coroutine playProAudioCoroutine;

        public static void PlayProAudio(int proAudio, int bgAudio)
        {
            if (playProAudioCoroutine != null)
            {
                CoroutineManger.StopCoroutine(playProAudioCoroutine);
            }
            playProAudioCoroutine = CoroutineManger.StartCoroutine(PlayProAudioCor(proAudio, bgAudio));
        }
        static IEnumerator PlayProAudioCor(int proAudio, int bgAudio)
        {
            while (s_instance == null) yield return 1;
            Debug.Log($"proAudio:{proAudio}  bgAudio{bgAudio}");
            PauseBGM();
            if (preAudioSource != null)
            {
                if (preAudioSource.isPlaying)
                {
                    preAudioSource.Stop();
                }
                preAudioSource = null;
            }
            else
            {
                //Debug.Log("preAudioSource == null");
            }

            if (proAudio == 0)
            {
                PlayBGM(bgAudio);
                yield break;
            }
            if (bgAudio == 0)
            {
                yield break;
            }
            if (preAudioSource == null)
            {
                //Debug.Log("preAudioSource == null");
            }
            string clip = s_instance.GetAudioAssetPath(proAudio);
            float volume = s_instance.GetAudioVolume(proAudio);
            preAudioSource = GPCommon.AudioManager.PlaySound(clip, false);
            if (proAudio != 0 && preAudioSource == null)
            {
                Debug.LogError($"Audio Id {proAudio} not find clipName \"{clip}\"");
                yield break;
            }
            if (preAudioSource != null)
            {
                preAudioSource.volume = m_musicVolume * volume;
                //Debug.Log($"is playing proAudio {proAudio}");
                yield return new WaitForSeconds(preAudioSource.clip.length);
                //Debug.Log($"play End proAudio {proAudio}");
                preAudioSource = null;
                PlayBGM(bgAudio);
            }
        }

        public static void SetBGMOn(bool isOn)
        {
            m_musicOn = isOn;
            int value = isOn ? 1 : 0;
            SetBGMVolume(value);
            PlayerPrefsTool.MUSIC_ON.SetValue(value);
        }

        public static void SetSFXOn(bool isOn)
        {
            m_soundOn = isOn;
            int value = isOn ? 1 : 0;
            SetSFXVolume(value);
            PlayerPrefsTool.Sound_ON.SetValue(value);
        }

        private static void SetBGMVolume(float volume)
        {
            m_musicVolume = volume;
            GPCommon.AudioManager.SetBgmVolume(volume);
        }

        private static void SetSFXVolume(float volume)
        {
            m_soundVolume = volume;
            GPCommon.AudioManager.SetSfxVolume(volume);
        }

        private string GetAudioAssetPath(int audioId)
        {
            string audioAsset = null;
            var target = m_audioRes[audioId];
            if (target != null)
            {
                switch (GameDoc.GameLanguage)
                {
                    case EnumGameLanguage.English:
                        audioAsset = target.content_en; break;
                    case EnumGameLanguage.SChinese:
                        audioAsset = target.content_cn; break;
                    case EnumGameLanguage.TChinese:
                        audioAsset = target.content_tw; break;
                }
                if (string.IsNullOrWhiteSpace(audioAsset)) audioAsset = target.content_cn;
            }
            return audioAsset;
        }
        public float GetAudioVolume(int audioId)
        {
            var target = m_audioRes[audioId];
            float volume = 1;
            if (target != null)
            {
                volume = target.volume / 100f;
            }
            return volume;
        }
        protected override async void OnInit()
        {
            AudioAssetList.Init();
            m_audioLoader = new AudioAssetLoader(GameDoc.ResourcesManager);
            GPCommon.AudioManager.Init(m_audioLoader);
            m_audioRes = GameDoc.ExcelLoader.GetExcelData<AudioRes>()[AUDIO_RES_KEY];

            SetSFXOn(PlayerPrefsTool.Sound_ON.GetValue() == 1);
            SetBGMOn(PlayerPrefsTool.MUSIC_ON.GetValue() == 1);

            await m_audioLoader.Init();
            s_instance = this;
        }

        public override void Reset()
        {
        }

        public void ClearAssets()
        {
            m_audioLoader?.DisposeVoiceBundles();
        }

        public void DisposeSFXGroup()
        {
            m_audioLoader?.DisposeGroupSFXBundles();
        }

        internal AudioAssetLoader.AudioAssetType GetAudioAssetType(string assetName)
        {
            if (AudioAssetList.audioAssetInfo.TryGetValue(assetName, out AudioAssetLoader.AudioAssetType value))
            {
                return value;
            }

            return AudioAssetLoader.AudioAssetType.SFXGroup;
        }

        internal string GetGroupSFXBundleName(string assetName)
        {
            if (AudioAssetList.sfxGroupAssetInfo.TryGetValue(assetName, out string value))
            {
                return value;
            }

            return null;
        }
    }
}
