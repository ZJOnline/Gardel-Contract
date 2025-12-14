using System;
using UnityEngine;

namespace GPCommon
{
    public class GameObjectBundleRef : MonoBehaviour
    {
        public string containerName;
        public string targetBundleName;
        public string keyInfo;
        public GameObject instance;

        private bool _hasAwake;
        private bool _hasSet;

        public BundleAssetContainer Container
        {
            get
            {
                var container = AssetContainer.GetContainerByName(containerName);
                if (!(container is BundleAssetContainer))
                {
                    throw new Exception(
                        $"GameObjectBundleRef::containerName {containerName} is not BundleAssetContainer in {gameObject.name}");
                }

                return container as BundleAssetContainer;
            }
        }

        public void Set(string pTargetBundleName, string pContainerName, string pKeyInfo)
        {
            _hasSet = true;

            containerName = pContainerName;
            targetBundleName = pTargetBundleName;
            keyInfo = pKeyInfo;

            if (_hasAwake)
            {
                Container.RetainAssetBundle(targetBundleName, keyInfo);
            }
        }

        private void Awake()
        {
            _hasAwake = true;

            instance = gameObject;

            if (_hasSet)
            {
                Container.RetainAssetBundle(targetBundleName, keyInfo);
            }
        }

        async void OnDestroy()
        {
#if UNITY_EDITOR
            if (!Application.isPlaying)
                return;
#endif

            while (instance != null) // wait complete
            {
                await Awaiters.NextFrame;
            }

            Container.ReleaseAssetBundle(targetBundleName, keyInfo);
        }
    }
}