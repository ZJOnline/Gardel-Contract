using UnityEngine;
using UnityEngine.UI;
using ETModel;
using ETHotfix.GameManager;
using ETHotfix.Proto;
using GameClass;
using GPCommon;

namespace ETHotfix
{
    public class HookTipControll : UIControllerBase
    {
        [UIFieldInit("Image")]
        public CImage Image_Image;
        [UIFieldInit("Image")]
        public UnityEngine.UI.HorizontalLayoutGroup Image_HorizontalLayoutGroup;
        [UIFieldInit("Image")]
        public UnityEngine.UI.ContentSizeFitter Image_ContentSizeFitter;
        [UIFieldInit("Text")]
        public GameClass.UI.LocalizationText Text;
        [UIFieldInit("EffectNode")]
        public ButtonEx EffectNode_ButtonEx;
        [UIFieldInit("EffectNode")]
        public SimpleRaycast EffectNode_SimpleRaycast;
        [UIFieldInit("ui_guajibaoxiang")]
        public UnityEngine.Animation ui_guajibaoxiang;



        [UISerializable]
        public bool isMainView;

        private GPCommon.Timer timer;

        private string preEffectName = string.Empty;
        UIEffectObject preEffectgo;
        protected override void OnAwake()
        {
            EffectNode_ButtonEx.onClick.Add(()=> 
            {
                GameDocument.Instance.UIManager.ShowUI<MainLineHookDesc>();
            });
        }

        protected override void OnShow()
        {
            timer.TryKill();
            timer = GPCommon.Timer.EndlessRepeat(60f, ShowEffect);
            ShowEffect();
            GameDocument.Instance.MainLineManager.OnSettleOnHookRewardUpdate += MainLineManager_OnSettleOnHookRewardUpdate;    
        }

        private void MainLineManager_OnSettleOnHookRewardUpdate()
        {
            ShowEffect();
        }

        public void ShowEffect()
        {
            if (GameDocument.Instance.PlayerManager.FunctionLockStatus(Proto.EnumFunction.AutoOnHook))
            {
                Image_Image.gameObject.SetActive(false);
                EffectNode_ButtonEx.gameObject.SetActive(false);
                return;
            }
            if (isMainView)
            {
                Image_Image.gameObject.SetActive(isMainView);
                EffectNode_ButtonEx.gameObject.SetActive(!isMainView);
                var timeSpace = CommonTools.ServerTime - GameDocument.Instance.MainLineManager.StartOnHookTime;
                Image_Image.gameObject.SetActive(timeSpace.TotalHours >= GameDocument.Instance.GameConfig.mainshowhooktime);
            }
            else
            {
                Image_Image.gameObject.SetActive(isMainView);
                var timeSpace = CommonTools.ServerTime - GameDocument.Instance.MainLineManager.StartOnHookTime;
                EffectNode_ButtonEx.gameObject.SetActive(!isMainView&& timeSpace.TotalMinutes>=1);
                var index = GameDocument.Instance.GameConfig.mainlineshowhooktime.Count;
                for (int i = 0; i < GameDocument.Instance.GameConfig.mainlineshowhooktime.Count; i++)
                {
                    if (timeSpace.TotalHours < GameDocument.Instance.GameConfig.mainlineshowhooktime[i])
                    {
                        index = i;
                        break;
                    }
                }
                var effectName = index < GameDocument.Instance.GameConfig.mainlineshoweffects.Count - 1 ? GameDocument.Instance.GameConfig.mainlineshoweffects[index] : GameDocument.Instance.GameConfig.mainlineshoweffects[GameDocument.Instance.GameConfig.mainlineshoweffects.Count - 1];

                if (preEffectgo==null || !preEffectgo.gameObject.name.Contains(effectName))
                {
                    ReleaseUIEffect(preEffectgo);
                    preEffectgo = CreateUIEffect(effectName, EffectNode_SimpleRaycast.transform);
                }
            }

        }

        protected override void OnHide()
        {
            GameDocument.Instance.MainLineManager.OnSettleOnHookRewardUpdate -= MainLineManager_OnSettleOnHookRewardUpdate;
            timer.TryKill();
        }

        protected override void OnDispose()
        {
            timer.TryKill();
        }
    }
}
