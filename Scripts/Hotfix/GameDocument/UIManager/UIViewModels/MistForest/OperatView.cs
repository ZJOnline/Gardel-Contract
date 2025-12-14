using UnityEngine;
using UnityEngine.UI;
using ETModel;
using ETHotfix.GameManager;
using ETHotfix.Proto;
using GameClass;
using System;

namespace ETHotfix
{
    [UIViewModel("OperatView", EnumUIType.Window)]
    public partial class OperatView : UIViewModelBase, IUIUpdator
    {
        //[UIFieldInit("Btn_Yellow")]
        //public UnityEngine.UI.Image Btn_Yellow_Image;
        //[UIFieldInit("Btn_Yellow")]
        //public ButtonEx Btn_Yellow_ButtonEx;
        //[UIFieldInit("Btn_Red")]
        //public UnityEngine.UI.Image Btn_Red_Image;
        //[UIFieldInit("Btn_Red")]
        //public ButtonEx Btn_Red_ButtonEx;
        //[UIFieldInit("Image")]
        //public UnityEngine.UI.Image Image_Image;
        //[UIFieldInit("Image")]
        //public UnityEngine.UI.VerticalLayoutGroup Image_VerticalLayoutGroup;
        //[UIFieldInit("Image")]
        //public UnityEngine.UI.ContentSizeFitter Image_ContentSizeFitter;

        public bool invite;
        public Action<bool> action;
        private int popupFrame;
        protected override async ETTask OnWillHide() { }
        protected override void OnWillShow() { }
        protected override void OnAwake()
        {
            Mask.EnableRaycast = false;
            Mask.Visible = false;
            Btn_Yellow_ButtonEx.onClick.Add(() =>
            {
                long idx = 0;
                long.TryParse(message.sender.PlayerIdx, out idx);
                if (invite)
                {
                
                    GameDocument.Instance.MistBattleManager.MistEnv.TeamSystem.SendInviteJoinTeam(new GameClass.BattlePlayerInfo() { PlayerId = idx });
                }
                else
                {
                   var flag= GameDocument.Instance.MistBattleManager.MistEnv.TeamSystem.SendApplicationTeam(idx);
                    if (flag==false)
                    {
                        TipsView.ShowTipsView(GameDocument.Instance.StrLib[766]);
                    }
                }
            });
            Btn_Red_ButtonEx.onClick.Add(() => { GameDocument.Instance.UIManager.ShowUI<ReportView>().SetData(message); });
        }

        protected override void OnShow()
        {
            popupFrame = Time.frameCount;

        }
        private Message message;
        public void SetData(Message message, Vector3 popPosition)
        {
            if (message.channelId.Equals(GameDocument.Instance.MistBattleManager.MistChatChannle))
            {
                invite = false;
                Image_Image.transform.position = popPosition;
                FloatTipView.ClampToScreenRect(VisualRoot, Image_Image.rectTransform);
                this.message = message;
                if (GameDocument.Instance.MistBattleManager.MistEnv.IsInTeam)
                {
                    Btn_Yellow_ButtonEx.gameObject.SetActive(GameDocument.Instance.MistBattleManager.MistEnv.IsSelfLeader);
                    invite = GameDocument.Instance.MistBattleManager.MistEnv.IsSelfLeader;
                    Btn_YellowText.text = GameDocument.Instance.StrLib[646];
                }
                else
                {
                    Btn_YellowText.text = GameDocument.Instance.StrLib[645];
                    Btn_Yellow_ButtonEx.gameObject.SetActive(true);
                    invite = false;
                }
            }
            else
            {
                Btn_Yellow_ButtonEx.gameObject.SetActive(false);
            }
        }

        public void OnUpdate()
        {
            if (popupFrame != Time.frameCount)//当前帧为弹出帧时,不响应关闭逻辑
                if (Input.GetMouseButtonUp(0))
                {
                    Hide();
                }
        }
    }
}
