using UnityEngine;
using UnityEditor;
using ETModel;
using UnityEngine.U2D;
using UnityEngine.UI;
using System.Collections.Generic;
using GameClass.UI;
using GameClass;
using System;
using System.IO;
using UnityEngine.Networking;
using Google.Protobuf;
using System.Text;

namespace ETHotfix
{
    public static partial class UISpriteLoader
    {
        public abstract class UIAtlasSpriteObject { }

        public static readonly Action<string, int, UnityEngine.Component> UnLoadSpriteHandle = new Action<string, int, UnityEngine.Component>(UnloadSprite);


        private static Dictionary<string, string> s_atlasSprite;
        private static Dictionary<string, string> s_atlasBundleSprite = new Dictionary<string, string>();
        private static List<string> s_localizationSpriteName;

        //记录组件当前加载的图片名
        private static Dictionary<UnityEngine.Component, string> _componentDic = new Dictionary<UnityEngine.Component, string>();

        private static Sprite LoadUISprite(string spriteName, out string bundleName)
        {
            bundleName = null;
            if (string.IsNullOrWhiteSpace(spriteName))
            {
                Debug.LogWarning($"LoadUISprite请求传入了空的参数,将以默认资源代替");
                return LoadUISprite(Common._missing, out bundleName);
            }
            var resCom = ETModel.Game.Scene.GetComponent<ResourcesComponent>();
            if (resCom != null)
            {
                if (s_atlasSprite.TryGetValue(spriteName, out string atlasName))
                {
                    if (!s_atlasBundleSprite.TryGetValue(spriteName, out string atlasBundle))
                    {
                        atlasBundle = atlasName + ProjectStringConfig.SUFFIX_UISPRITEATLAS_BUNDLE;
                        s_atlasBundleSprite.Add(spriteName, atlasBundle);
                    }
                    resCom.LoadBundle(atlasBundle);
                    bundleName = atlasBundle;
                    if (resCom.GetAsset(atlasBundle, atlasName) is SpriteAtlas atlasObj)
                    {
                        return atlasObj.GetSprite(spriteName);
                    }
                }
                else
                {
                    if (spriteName != Common._missing)
                    {
                        Debug.LogWarning($"未找到指定图片资源[{spriteName}]");
                        return LoadUISprite(Common._missing, out bundleName);
                    }
                }
            }
            return null;
        }

        public static string ConvertLocalizationSprite(string spriteName)
        {
            return CommonTools.ConvertLocalizationName(spriteName);
        }

        public static void SyncSpritePivot(this Image img)
        {
            var temp = img.rectTransform.anchoredPosition;
            img.rectTransform.pivot = img.sprite.pivot / img.sprite.textureRect.size;
            img.rectTransform.anchoredPosition = temp;
        }



        public static void SetSprite(this Image img, string spriteName, bool setPerfect = false)
        {
            if (img == null) return;
            string originalSpriteName = spriteName;
            SetSprite(img, spriteName, originalSpriteName, setPerfect);
        }

        public static void SetSprite(this LocalizationImage img, string spriteName, bool setPerfect = false)
        {
            string originalSpriteName = spriteName;
            setPerfect = setPerfect || img.NeedSetNativeSize;
            if (img.NeedReplaceSex)
            {
                string ext = GameDocument.Instance.PlayerManager.Sex == 0 ? CommonTools.sexExt0 : CommonTools.sexExt1;
                spriteName = $"{spriteName}{ext}";
            }
            else
            {
                if (s_localizationSpriteName.Contains(spriteName))
                {
                    spriteName = ConvertLocalizationSprite(spriteName);
                }
            }
            SetSprite(img, spriteName, originalSpriteName, setPerfect);
            img.NeedLocaliztion = false;
        }

        private static void SetSprite(Image img, string spriteName, string originalSpriteName, bool setPerfect)
        {
            var imgSourceSpName = img.GetImageSpriteName();
            if (string.IsNullOrEmpty(imgSourceSpName) || imgSourceSpName != originalSpriteName)
            {
                var bundleRef = img.GetComponent<ImageBundleRef>();
                if (bundleRef == null)
                {
                    bundleRef = img.gameObject.AddComponent<ImageBundleRef>();
                }
                bundleRef.HostComponent = img;
                bundleRef.OnDestroyCallback = UnLoadSpriteHandle;

                img.sprite = LoadUISprite(spriteName, out string bundleName);
                bundleRef.BundleName = bundleName;
                img.SetImageDic(originalSpriteName);
            }

            if (setPerfect)
                img.SetNativeSize();
        }

        public static void SetSprite(this SpriteRenderer sp, string spriteName)
        {
            if (sp == null) return;
            string originalSpriteName = spriteName;
            if (s_localizationSpriteName.Contains(spriteName))
            {
                spriteName = ConvertLocalizationSprite(spriteName);
            }

            var imgSourceSpName = sp.GetImageSpriteName();
            if (string.IsNullOrEmpty(imgSourceSpName) || imgSourceSpName != originalSpriteName)
            {
                var bundleRef = sp.GetComponent<ImageBundleRef>();
                if (bundleRef == null)
                {
                    bundleRef = sp.gameObject.AddComponent<ImageBundleRef>();
                }
                bundleRef.HostComponent = sp;
                bundleRef.OnDestroyCallback = UnLoadSpriteHandle;

                sp.sprite = LoadUISprite(spriteName, out string bundleName);
                bundleRef.BundleName = bundleName;

                sp.SetImageDic(originalSpriteName);
            }
        }

        private static void UnloadSprite(string bundleName, int refCount, UnityEngine.Component imageController)
        {
            if (Game.Scene == null)
                return;
            var resCom = ETModel.Game.Scene.GetComponent<ResourcesComponent>();
            if (resCom != null)
            {
                resCom.UnloadBundle(bundleName, refCount);
            }
            if (_componentDic.ContainsKey(imageController))
                _componentDic.Remove(imageController);
        }

        public static async void SetSpriteNameWithURL(this Image imgController, string ImageName, System.Action onfinsh = null, System.Func<string, bool> checkFunc = null)
        {
            if (imgController != null)
            {
                imgController.sprite = null;
                var bundleName = ProjectStringConfig.SPRITE_DOWNLOAD_FLOWER;
                var prefabName = "SpriteDownloadFlower";
                GameDocument.Instance.ResourcesManager.LoadBundle(bundleName);
                var loadingPrefab = GameDocument.Instance.ResourcesManager.GetAsset(bundleName, prefabName) as GameObject;
                loadingPrefab = GameObject.Instantiate(loadingPrefab, imgController.transform);
                loadingPrefab.transform.localPosition = Vector3.zero;
                UIManager.SetRectTransParentWithStretchRootCanvas(loadingPrefab.transform as RectTransform, imgController.transform);
                string originalName = ImageName;
                int temp = ImageName.LastIndexOf('.');
                if (temp > 0)
                {
                    switch (GameDocument.Instance.GameLanguage)
                    {
                        case EnumGameLanguage.SChinese:
                            ImageName = ImageName.Insert(temp, "_CN");
                            break;
                        case EnumGameLanguage.English:
                            ImageName = ImageName.Insert(temp, "_EN");
                            break;
                        case EnumGameLanguage.TChinese:
                            ImageName = ImageName.Insert(temp, "_TW");
                            break;
                    }
                }

                var sprite = await DownloadSprite(ImageName);
                GameObject.Destroy(loadingPrefab);
                GameDocument.Instance.ResourcesManager.UnloadBundle(bundleName);
                if (checkFunc != null && (!checkFunc.Invoke(originalName)))
                    return;
                if (imgController != null)
                {
                    imgController.sprite = sprite;
                    onfinsh?.Invoke();
                }
            }
        }

        public static async ETTask<Sprite> DownloadSprite(string imgName)
        {
            if (string.IsNullOrEmpty(imgName))
                return UISpriteLoader.LoadUISprite(UISpriteLoader.Common._missing, out string value);

            bool needWriteToLocal = false;
            UnityWebRequest fileLoader = null;
            var targetFileLocalFullPath = Application.persistentDataPath + "/" + imgName;
            FileInfo fi = new FileInfo(targetFileLocalFullPath);
            //检查本地文件夹中是否包含图片
            if (File.Exists(targetFileLocalFullPath))
            {
                fileLoader = new UnityWebRequest("file://" + fi.FullName);
            }
            else
            {
                fileLoader = new UnityWebRequest(GameDocument.Instance.LaunchConfig.FileDownloadUrl + "/" + imgName);
                Debug.Log("url===>>>" + fileLoader.url);
                needWriteToLocal = true;
            }

            DownloadHandlerTexture texDl = new DownloadHandlerTexture(true);
            fileLoader.downloadHandler = texDl;
            await fileLoader.SendWebRequest();

            if (fileLoader.isNetworkError || fileLoader.isHttpError)
            {
                return UISpriteLoader.LoadUISprite(UISpriteLoader.Common._missing, out string bundleName);
            }
            else
            {
                var spriteSource = Sprite.Create(texDl.texture, new Rect(0, 0, texDl.texture.width, texDl.texture.height), new Vector2());

                if (needWriteToLocal)
                {
                    File.WriteAllBytes(targetFileLocalFullPath, texDl.data);
                }
                return spriteSource;
            }
        }

        /// <summary>
        /// 本地化Image上的sprite
        /// </summary>
        /// <param name="img"></param>
        public static void LocalziedSprite(this LocalizationImage img)
        {
            if (img.sprite == null) return;
            var spriteName = img.sprite.name;
            if (img.NeedReplaceSex)
            {
                spriteName = spriteName.Replace(CommonTools.sexExt0, string.Empty).Replace(CommonTools.sexExt1, string.Empty);
            }
            else
            {
                spriteName = spriteName
                .Replace(CommonTools.schineseExt, string.Empty)
                .Replace(CommonTools.tchineseExt, string.Empty)
                .Replace(CommonTools.englishExt, string.Empty);
            }
            img.SetSprite(spriteName);
        }

        /// <summary>
        /// 获取图片数据
        /// </summary>
        /// <param name="spriteName"></param>
        /// <returns></returns>
        public static byte[] GetSpriteBytes(string spriteName)
        {
            string bundleName = null;
            var sprite = LoadUISprite(spriteName, out bundleName);
            var data = ToPNG(sprite);
            var resCom = ETModel.Game.Scene.GetComponent<ResourcesComponent>();
            if (resCom != null)
            {
                resCom.UnloadBundle(bundleName);
            }
            return data;
        }

        private static void SetImageDic(this UnityEngine.Component img, string originalSpriteName)
        {
            if (!_componentDic.ContainsKey(img))
            {
                _componentDic.Add(img, originalSpriteName);
            }
            else
            {
                _componentDic[img] = originalSpriteName;
            }
        }
        private static string GetImageSpriteName(this UnityEngine.Component img)
        {
            if (_componentDic.ContainsKey(img))
            {
                return _componentDic[img];
            }
            return string.Empty;
        }


        private static byte[] ToPNG(Sprite sprite)
        {
            try
            {
                Texture2D pSource = sprite.texture;
                Rect r = sprite.textureRect;
                int left = (int)r.x, top = (int)r.y, width = (int)r.width, height = (int)r.height;
                if (left < 0)
                {
                    width += left;
                    left = 0;
                }
                if (top < 0)
                {
                    height += top;
                    top = 0;
                }
                if (left + width > pSource.width)
                {
                    width = pSource.width - left;
                }
                if (top + height > pSource.height)
                {
                    height = pSource.height - top;
                }

                if (width <= 0 || height <= 0)
                {
                    return null;
                }

                Color[] aSourceColor = pSource.GetPixels(0);

                Texture2D subtex = new Texture2D(width, height, TextureFormat.RGBA32, false);

                int xLength = width * height;
                Color[] aColor = new Color[xLength];

                int i = 0;
                for (int y = 0; y < height; y++)
                {
                    int sourceIndex = (y + top) * pSource.width + left;
                    for (int x = 0; x < width; x++)
                    {
                        aColor[i++] = aSourceColor[sourceIndex++];
                    }
                }

                subtex.SetPixels(aColor);
                subtex.Apply();
                byte[] bytes = subtex.EncodeToPNG();
                return bytes;
            }
            catch(Exception e)
            {
                Log.Error(e);
                return null;
            }
        }
    }
}
