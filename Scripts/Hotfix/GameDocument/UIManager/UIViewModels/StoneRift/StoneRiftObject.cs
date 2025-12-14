using UnityEngine;
using UnityEngine.UI;
using ETModel;
using ETHotfix.GameManager;
using ETHotfix.Proto;
using GameClass;
using Excel;
using System.Collections.Generic;
using ETHotfix.UI;
using UnityEngine.EventSystems;

namespace ETHotfix
{
    public class StoneRiftObject : UIControllerBase, IUIUpdator,IHeedCallUI
    {
        [UIFieldInit("TextName")]
        public UnityEngine.UI.Text TextName_Text;
        [UIFieldInit("TextName")]
        public UnityEngine.UI.Outline TextName_Outline;
        [UIFieldInit("StateNode")]
        public UnityEngine.GameObject StateNode;
        [UIFieldInit("ProgressBar")]
        public UnityEngine.UI.Slider ProgressBar_Slider;
        [UIFieldInit("ProgressBar")]
        public UnityEngine.UI.RectMask2D ProgressBar_RectMask2D;
        [UIFieldInit("HPBar")]
        public UnityEngine.UI.Slider HPBar;
        [UIFieldInit("ResIcon")]
        public CImage ResIcon;
        [UIFieldInit("ButtonSteal")]
        public CImage ButtonSteal_Image;
        [UIFieldInit("ButtonSteal")]
        public ButtonEx ButtonSteal_ButtonEx;
        [UIFieldInit("StealIcon")]
        public CImage StealIcon;
        [UIFieldInit("ResNode")]
        public CImage ResNode_Image;
        [UIFieldInit("ResNode")]
        public ButtonEx ResNode_ButtonEx;
        [UIFieldInit("ImageResIcon")]
        public CImage ImageResIcon;
        [UIFieldInit("StoneRiftObject")]
        public CImage StoneRiftObject_Image;
        [UIFieldInit("StoneRiftObject")]
        public ButtonEx StoneRiftObject_ButtonEx;
        [UIFieldInit("ButtonLook")]
        public CImage ButtonLook_Image;
        [UIFieldInit("ButtonLook")]
        public ButtonEx ButtonLook_ButtonEx;
        [UIFieldInit("Effect")]
        public UnityEngine.GameObject Effect;
        [UIFieldInit("CountDownTxt")]
        public UnityEngine.UI.Text CountDownTxt_Text;
        [UIFieldInit("CountDownTxt")]
        public UnityEngine.UI.Outline CountDownTxt_Outline;
        [UIFieldInit("CountDownTxt")]
        public UnityEngine.UI.ContentSizeFitter CountDownTxt_ContentSizeFitter;
        [UIFieldInit("Fill")]
        public CImage Fill;
        [UIFieldInit("Handle")]
        public CImage Handle;

        public StoneRiftObjInfo info { get; private set; }

        public HashSet<EnumHeedCallTypeFlag> CanHeedtype => new HashSet<EnumHeedCallTypeFlag>() { EnumHeedCallTypeFlag.StoneRiftViewStoneRiftObject };

        public IPointerClickHandler InterableUI => StoneRiftObject_ButtonEx;

        private int popupFrame;
        private UIEffectObject effectobj;

        protected override void OnAwake()
        {
            StoneRiftObject_ButtonEx.onClick.Add(OnClick_Stone);
            ButtonLook_ButtonEx.onClick.Add(OnClick_Look);
            ButtonSteal_ButtonEx.onClick.Add(OnClick_Steal);
            ResNode_ButtonEx.onClick.Add(OnClick_GetRes);
        }

        protected override void OnShow()
        {
        }

        public void SetData(StoneRiftObjInfo _info)
        {
            info = _info;
            if (info == null)
            {
                //Debug.LogError("错误的矿数据 为空了");
                gameObject.SetActive(false);
                return;
            }
            StoneRiftObject_Image.SetSprite(info.Icon);
            RewardView rv = new RewardView(info.config.output[0]);
            ResIcon.SetSprite(rv.Icon);
            ShowResNode(false);
            ShowEffect();
            switch (info.Type)
            {
                case StoneRiftObjInfo.InfoType.ONESELF:
                    {
                        TextName_Text.text = info.Name;
                        StateNode.SetActive(info.Unlock);
                        if (info.Unlock)
                        {
                            ProgressBar_Slider.value = (float)info.FactoryData.CurStore / info.FactoryData.MaxStore;
                            CountDownTxt_Text.text = ((float)info.FactoryData.CurStore / info.FactoryData.MaxStore).ToPercentStr();
                            float durable = (float)info.FactoryData.CurDurable / info.FactoryData.MaxDurable;
                            HPBar.value = durable;
                            Fill.SetSprite(GameDocument.Instance.StoneRiftManager.SliderSprite_Fill(durable));
                            Handle.SetSprite(GameDocument.Instance.StoneRiftManager.SliderSprite_Handle(durable));
                        }
                        ButtonSteal_ButtonEx.gameObject.SetActive(false);
                    }
                    break;
                case StoneRiftObjInfo.InfoType.OTHER:
                    TextName_Text.text = info.Name;
                    StateNode.SetActive(false);
                    ButtonSteal_ButtonEx.gameObject.SetActive(info.WorldFactoryData != null && info.WorldFactoryData.CanSteal);
                    break;
                case StoneRiftObjInfo.InfoType.WORLD:
                    TextName_Text.text = info.WorldPlayerData?.PlayerName;
                    StateNode.SetActive(false);
                    ButtonSteal_ButtonEx.gameObject.SetActive(info.WorldPlayerData != null && info.WorldPlayerData.CanSteal);
                    break;
            }
            gameObject.SetActive(true);
        }

        private void OnClick_Stone()
        {
            switch (info.Type)
            {
                case StoneRiftObjInfo.InfoType.ONESELF:
                    GameDocument.Instance.UIManager.ShowUI<StoneRiftDetailView>().InitUI(info);
                    //if (info.Unlock)
                    //{
                    //    GameDocument.Instance.UIManager.ShowUI<StoneRiftDetailView>().InitUI(info);
                    //}
                    //else if(info.config.type == 2)
                    //{
                    //    RewardView rv = new RewardView(info.config.unlockconsume);
                    //    //询问是否购买解锁
                    //    MessageBox.Invoke(GameDocument.Instance.StrLib[1001850]/*"矿石解锁"*/, string.Format(GameDocument.Instance.StrLib[1001851]/*"是否花费{0}{1}解锁该矿石"*/, rv.Num, rv.Name), MessageBox.MessageBoxStyleFlag.BTN_OK | MessageBox.MessageBoxStyleFlag.BTN_CANCEL,
                    //        async (flag) =>
                    //        {
                    //            if(flag == MessageBox.MessageBoxStyleFlag.BTN_OK)
                    //            {
                    //                long selfnum = ResUtil.GetCurResNumber(rv);
                    //                if(selfnum < rv.Num)
                    //                {
                    //                    TipsView.ShowTipsView(string.Format(GameDocument.Instance.StrLib[4118], rv.Name));
                    //                    return;
                    //                }
                    //                var b = await GameDocument.Instance.StoneRiftManager.Send_CS_UnlockStoneFactory(info.Id);
                    //                if (b)
                    //                {
                    //                    TipsView.ShowTipsView(GameDocument.Instance.StrLib[1001852]/*"已成功解锁"*/ + info.Name);
                    //                }
                    //            }
                    //        });
                    //}
                    //else
                    //{
                    //    //判断是否可以解锁，然后弹出解锁界面
                    //    TipsView.ShowTipsView(GameDocument.Instance.StrLib[info.config.unlockdesc]);
                    //}
                    break;
                case StoneRiftObjInfo.InfoType.OTHER:
                    break;
                case StoneRiftObjInfo.InfoType.WORLD:
                    if (info.Unlock)
                    {
                        popupFrame = Time.frameCount;
                        ButtonLook_ButtonEx.gameObject.SetActive(true);
                    }
                    break;
            }
        }

        private void OnClick_Look()
        {
            if (info.Type == StoneRiftObjInfo.InfoType.ONESELF)
            {
                //GameDocument.Instance.UIManager.ShowUI<StoneRiftDetailView>().InitUI(info);
            }
            else if (info.Type == StoneRiftObjInfo.InfoType.WORLD)
            {
                //查看玩家详情
                GameDocument.Instance.StoneRiftManager.EnterWorldPlayerView(info.WorldPlayerData.PlayerIdx);
            }
            else
            {
                Debug.Log("当前这种情况查看按钮不应该出现");
            }
        }

        private async void OnClick_Steal()
        {
            if (info.Type == StoneRiftObjInfo.InfoType.WORLD)
            {
                var b = await GameDocument.Instance.StoneRiftManager.Send_CS_StealStoneResource(info.WorldPlayerData.PlayerIdx, 0);
                if (b)
                {
                    //客户端处理偷取状态
                    info.WorldPlayerData.CanSteal = false;
                    ButtonSteal_ButtonEx.gameObject.SetActive(info.WorldPlayerData != null && info.WorldPlayerData.CanSteal);
                }
            }
            else if (info.Type == StoneRiftObjInfo.InfoType.OTHER)
            {
                var b = await GameDocument.Instance.StoneRiftManager.Send_CS_StealStoneResource(GameDocument.Instance.StoneRiftManager.WorldPlayerInfo.PlayerIdx, info.Id);
                if (b)
                {
                    info.WorldFactoryData.CanSteal = false;
                    ButtonSteal_ButtonEx.gameObject.SetActive(info.WorldFactoryData != null && info.WorldFactoryData.CanSteal);
                }
            }
            else
            {
                Debug.LogError("当前情况不能偷取");
            }
        }

        private void OnClick_GetRes()
        {
            if(info.Type == StoneRiftObjInfo.InfoType.ONESELF)
            {
                GameDocument.Instance.StoneRiftManager.Send_CS_ClaimOneStone(info.Id);
            }
        }

        public void OnUpdate()
        {
            if (popupFrame != Time.frameCount)
            {
                if (Input.GetMouseButtonUp(0) && ButtonLook_ButtonEx.gameObject.activeInHierarchy)
                {
                    ButtonLook_ButtonEx.gameObject.SetActive(false);
                }
            }
            if (info.Unlock && info.Type == StoneRiftObjInfo.InfoType.ONESELF && info.FactoryData.NextCanClaimTime <= CommonTools.CurrentTimestamp)
            {
                ShowResNode(true);
            }
        }

        private void ShowResNode(bool show)
        {
            if (show)
            {
                if (ResNode_ButtonEx.gameObject.activeInHierarchy)
                {
                    return;
                }
                if(info.config.output.Count > 0 && info.config.output[0].Count >= 3)
                {
                    RewardView rv = new RewardView(info.config.output[0]);
                    ImageResIcon.SetSprite(rv.Icon);
                    ResNode_ButtonEx.gameObject.SetActive(true);
                }
                else
                {
                    ResNode_ButtonEx.gameObject.SetActive(false);
                }
            }
            else
            {
                ResNode_ButtonEx.gameObject.SetActive(false);
            }
        }

        private void ShowEffect()
        {
            if (effectobj != null)
            {
                ReleaseUIEffect(effectobj);
                effectobj = null;
            }
            if (!info.Unlock)
            {
                return;
            }
            List<StoneRiftEffect> configlist = GameDocument.Instance.ExcelLoader.GetExcelData<StoneRiftEffect>().ToList();
            StoneRiftEffect config = configlist.Find(s => { return s.id == info.Id && (info.config.type == 2 ? s.level == 1 : s.level == info.Level); });
            if (config != null)
            {
                effectobj = CreateUIEffect(config.res, Effect.transform);
                if (effectobj != null)
                {
                    effectobj.gameObject.transform.localPosition = new Vector3(config.pos[0] / 100f, config.pos[1] / 100f, 0);
                }
            }
        }

        public bool CanHeedCall(EnumHeedCallTypeFlag heedCallType)
        {
            if (heedCallType == EnumHeedCallTypeFlag.StoneRiftViewStoneRiftObject)
            {
                return info.Type == StoneRiftObjInfo.InfoType.ONESELF && info.Unlock;
            }
            return false;
        }
    }
}
