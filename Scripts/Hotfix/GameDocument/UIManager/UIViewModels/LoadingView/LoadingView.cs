using DG.Tweening;
using ETHotfix;
using ETHotfix.UI;
using ETModel;
using GameClass;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace ETHotfix
{
    [UIViewModel("loadingview", EnumUIType.Window)]
    public partial class LoadingView : UIViewModelBase
    {
        private Dictionary<ViewStyle, ILoadingStyle> LoadingControllerDict = new Dictionary<ViewStyle, ILoadingStyle>();

        public enum ViewStyle
        {
            Normal, Door, Cloud, MistForest, PetFight, Arena, Function
        }

        public enum ViewSubStyle
        {
            None, TheWar , CGLoading
        }

        public override bool Topmonst => true;

        protected override void OnAwake()
        {
            Mask.Alpha = 0;
        }

        protected override void OnWillShow() { }

        protected override void OnClickMask() { }

        ILoadingStyle m_currentStyle;

        public async ETTask<LoadingView> SetStyle(ViewStyle style, ViewSubStyle subStyle)
        {
            if (m_currentStyle != null)
            {
                m_currentStyle.gameObject.SetActive(false);
            }

            if (!LoadingControllerDict.ContainsKey(style))
            {
                switch (style)
                {
                    case ViewStyle.Normal:
                        m_currentStyle = CreateChildController<LoadingView_Normal>(LoadingView_Normal.AssetList.LoadingView_Normal, gameObject.transform);
                        break;
                    case ViewStyle.Door:
                        m_currentStyle = CreateChildController<LoadingView_Door>(LoadingView_Door.AssetList.LoadingView_Door, gameObject.transform);
                        break;
                    case ViewStyle.Cloud:
                        m_currentStyle = CreateChildController<LoadingView_Cloud>(LoadingView_Cloud.AssetList.LoadingView_Cloud, gameObject.transform);
                        break;
                    case ViewStyle.MistForest:
                        m_currentStyle = CreateChildController<LoadingView_MistForest>(LoadingView_Cloud.AssetList.LoadingView_MistForest, gameObject.transform);
                        break;
                    case ViewStyle.PetFight:
                        m_currentStyle = CreateChildController<LoadingView_PetFight>(LoadingView_PetFight.AssetList.LoadingView_PetFight, gameObject.transform);
                        break;
                    case ViewStyle.Arena:
                        m_currentStyle = CreateChildController<LoadingView_Arena>(LoadingView_Arena.AssetList.LoadingView_Arena, gameObject.transform);
                        break;
                    case ViewStyle.Function:
                        m_currentStyle = CreateChildController<LoadingView_Function>(LoadingView_Arena.AssetList.LoadingView_Function, gameObject.transform);
                        break;
                }

                LoadingControllerDict.Add(style, m_currentStyle);
            }
            else
            {
                m_currentStyle = LoadingControllerDict[style];
            }

            m_currentStyle.gameObject.SetActive(true);
            StartCoroutine(m_currentStyle.StartAnimation(subStyle));
            await Awaiters.Until(() => m_currentStyle.StyleState != EnumStyleState.Starting);

            return this;
        }

        protected override async ETTask OnWillHide()
        {
            var currentStyle = m_currentStyle;
            StartCoroutine(currentStyle.EndAnimation());
            await Awaiters.Until(() =>
                UIState != EnumViewState.Hidding ||
                currentStyle.StyleState != EnumStyleState.Ending);

            if (currentStyle.StyleState == EnumStyleState.End)
                currentStyle.gameObject.SetActive(false);
        }

        public interface ILoadingStyle
        {
            IEnumerator StartAnimation(ViewSubStyle subStyle);

            IEnumerator EndAnimation();

            GameObject gameObject { get; }

            EnumStyleState StyleState { get; }

        }
        public enum EnumStyleState { Starting, Idle, Ending, End }

    }
}

