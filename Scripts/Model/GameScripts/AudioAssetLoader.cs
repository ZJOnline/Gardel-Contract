using ETModel;
using GPCommon;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using UnityEngine;

namespace GameClass
{
    public class AudioAssetLoader : IAudioLoader
    {
        private ResourcesComponent m_resCom;

        private readonly BGMAssetLoader bgmLoader = new BGMAssetLoader();
        private readonly VoiceAssetLoader voiceAssetLoader = new VoiceAssetLoader();
        private readonly CommonSFXLoader commonSFXLoader = new CommonSFXLoader();
        private readonly SFXGroupAssetLoader sfxGroupAssetLoader = new SFXGroupAssetLoader();

        public static Func<string, AudioAssetType> GetAssetType;
        public static Func<string, string> GetGroupSFXBundleName;

        public AudioAssetLoader(ResourcesComponent resCom)
        {
            m_resCom = resCom;
        }

        public async ETTask Init()
        {
            await commonSFXLoader.LoadCommonSFXBundleAsync(m_resCom);
        }

        public AudioClip LoadAudioClip(string assetName)
        {
            if (string.IsNullOrEmpty(assetName)) return default;

            var type = GetAssetType?.Invoke(assetName);

            switch (type)
            {
                case AudioAssetType.BGM: return bgmLoader.LoadAudioClip(assetName, m_resCom);
                case AudioAssetType.CommonSFX: return commonSFXLoader.LoadAudioClip(assetName, m_resCom);
                case AudioAssetType.SFXGroup: return sfxGroupAssetLoader.LoadAudioClip(assetName, m_resCom);
                case AudioAssetType.Voice: return voiceAssetLoader.LoadAudioClip(assetName, m_resCom);
                default:
                    throw new Exception("不可能出现的bug");
            }
        }

        public void DisposeGroupSFXBundles()
        {
            sfxGroupAssetLoader.DisposeLoadedGroup(m_resCom);
        }

        public void DisposeVoiceBundles()
        {
            voiceAssetLoader.ClearAllCachAssets(m_resCom);
        }

        public enum AudioAssetType
        {
            /// <summary> 背景音乐资源,同时只保留一个Bundle在内存中 </summary>
            BGM,
            /// <summary> 宠物战斗语音 </summary>
            Voice,
            /// <summary> 音效组,在Loading时会卸载Bundle </summary>
            SFXGroup,
            /// <summary> 常驻音效,常驻内存 </summary>
            CommonSFX
        }

        class SFXGroupAssetLoader
        {
            HashSet<string> loadedBundles = new HashSet<string>();

            public AudioClip LoadAudioClip(string assetName, ResourcesComponent resCom)
            {
                var bundleName = GetGroupBundleName(assetName);
                if (bundleName == null) return null;

                if (!loadedBundles.Contains(bundleName))
                {
                    resCom.LoadBundle(bundleName);
                    loadedBundles.Add(bundleName);
                }

                return resCom.GetAsset(bundleName, assetName) as AudioClip;
            }

            public void DisposeLoadedGroup(ResourcesComponent resCom)
            {
                foreach (var loadedBundle in loadedBundles)
                {
                    resCom.UnloadBundle(loadedBundle);
                }
                loadedBundles.Clear();
                return;
            }

            string GetGroupBundleName(string assetName)
            {
                return AudioAssetLoader.GetGroupSFXBundleName?.Invoke(assetName);
            }
        }

        class CommonSFXLoader
        {
            public async ETTask LoadCommonSFXBundleAsync(ResourcesComponent resCom)
            {
                await resCom.LoadBundleAsync(ProjectStringConfig.BUNDLE_NAME_COMMONSFX);
            }

            public AudioClip LoadAudioClip(string assetName, ResourcesComponent resCom)
            {
                if (string.IsNullOrEmpty(assetName)) return default;               

                return resCom.GetAsset(ProjectStringConfig.BUNDLE_NAME_COMMONSFX, assetName) as AudioClip;
            }
        }

        class BGMAssetLoader
        {
            private string m_lastBgmBundleName;

            public AudioClip LoadAudioClip(string assetName, ResourcesComponent resCom)
            {
                if (string.IsNullOrEmpty(assetName)) return default;

                if (m_lastBgmBundleName != null)
                {
                    resCom.UnloadBundle(m_lastBgmBundleName);
                    m_lastBgmBundleName = null;
                }

                var bundle = assetName + ProjectStringConfig.SUFFIX_BGM;
                resCom.LoadBundle(bundle);

                m_lastBgmBundleName = bundle;

                return resCom.GetAsset(bundle, assetName) as AudioClip;
            }
        }

        class VoiceAssetLoader
        {
            private List<string> _assetList = new List<string>();
            private const int MAX_CACH_COUNT = 8;

            public AudioClip LoadAudioClip(string assetName, ResourcesComponent resCom)
            {
                if (string.IsNullOrEmpty(assetName)) return default;

                var bundle = GetBundleName(assetName);
                if (!_assetList.Contains(assetName))
                {
                    resCom.LoadBundle(bundle);
                    _assetList.Add(assetName);
                    if (_assetList.Count > MAX_CACH_COUNT)
                    {
                        UnloadVoice(_assetList[0], resCom);
                    }
                }

                return resCom.GetAsset(bundle, assetName) as AudioClip;
            }

            private void UnloadVoice(string assetName, ResourcesComponent resCom)
            {
                if (string.IsNullOrEmpty(assetName)) return;
                if (_assetList.Contains(assetName))
                {
                    var bundle = GetBundleName(assetName);
                    resCom.UnloadBundle(bundle);
                    _assetList.Remove(assetName);
                }
            }

            public void ClearAllCachAssets(ResourcesComponent resCom)
            {
                foreach (var assetName in _assetList)
                {
                    var bundle = GetBundleName(assetName);
                    resCom.UnloadBundle(bundle);
                }
                _assetList.Clear();
            }

            private string GetBundleName(string assetName)
            {
                return ProjectStringConfig.PRE_SUFFIX_VOICE + assetName;
            }
        }
    }


}
