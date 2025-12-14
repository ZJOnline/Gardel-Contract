using GameCore.Layer;
using GameCore.Utils;
using Spine.Unity;
using System.Collections.Generic;
using UnityEngine;

namespace GameClass
{
    /// <summary>
    /// 迷雾森林单位通用表现类
    /// </summary>
    public class MistCommonViewer : UnitViewer
    {
        private SpriteRenderer _image;
        private GameObject _effect;
        private UnitViewerSkinModel _spineModel;

        public override void Init(MistUnit dataContext)
        {
            base.Init(dataContext);
            var unitImageConfig = dataContext.UnitImageConfig;
#if UNITY_EDITOR
            if (unitImageConfig == null)
            {
                SetBodySpine("6_10003");
                Debug.LogError($"策划大哥, 迷雾森林单位未配置MistUnitImageConfig, UnitType:{dataContext.UnitType}, ImageId:{dataContext.ImageId}");
                return;
            }
#endif
            SetBodySpine(unitImageConfig.spinename);
            SetBodyImage(unitImageConfig.imagename);
            SetBodyEffect(unitImageConfig.effectname, unitImageConfig.effectoffset);
        }

        protected override void OnDispose()
        {
            DisposeImage();
            DisposeEffect();
            DisposeSpine();
        }

        protected override void OnDestroy()
        {
            base.OnDestroy();
            DestroyImage();
            DestroySpine();
        }

        protected override void OnUpdate()
        {
            _spineModel?.Update();
        }

        private void SetBodyImage(string imageName)
        {
            if (string.IsNullOrEmpty(imageName))
            {
                DisposeImage();
                return;
            }

            if (_image == null)
            {
                var go = GameObjectUtil.AddChild(VisualRoot.gameObject);
                _image = go.AddComponent<SpriteRenderer>();
            }
            else
            {
                _image.enabled = true;
            }
            MistBattleEnvironment.SetSpriteRender(_image, imageName);
        }

        private void DisposeImage()
        {
            if (_image != null)
            {
                _image.enabled = false;
            }
        }

        private void DestroyImage()
        {
            _image = null;
        }

        private void SetBodyEffect(string effectName, List<float> offset)
        {
            if (string.IsNullOrEmpty(effectName))
            {
                DisposeEffect();
                return;
            }
            _effect = CreateEffect(effectName);
            if (offset.Count > 1)
            {
                _effect.transform.localPosition = new Vector2(offset[0], offset[1]);
            }
            if (_effect != null && _spineModel != null && _spineModel.SM != null)
            {
                var followers = _effect.GetComponentsInChildren<BoneFollower>(true);
                foreach (var follower in followers)
                {
                    follower.SkeletonRenderer = _spineModel.SM;
                    GameLayer.SetLayer(follower.gameObject, VisualRoot.gameObject.layer, true);
                }
            }
        }

        private void DisposeEffect()
        {
            if (_effect != null)
            {
                ReleaseEffect(_effect);
                _effect = null;
            }
        }

        private void SetBodySpine(string spineName)
        {
            if (string.IsNullOrEmpty(spineName))
            {
                DisposeSpine();
                return;
            }
            if (_spineModel == null)
            {
                _spineModel = new UnitViewerSkinModel(VisualRoot);
            }
            _spineModel.SetMistUnit(DataContext, spineName);
        }

        private void DisposeSpine()
        {
            _spineModel?.Dispose();
        }

        private void DestroySpine()
        {
            _spineModel = null;
        }


        protected override void PlayAnimation(string animationName)
        {
            _spineModel?.AnimationPlay(animationName);
        }
    }
}
