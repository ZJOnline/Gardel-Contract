using ETHotfix.GameManager;
using ETHotfix.Proto;
using FightLogic_Hotfix.Scripts.Core.Config;
using GPCommon;
using UnityEngine;

namespace ETHotfix
{
    public class ContestArenaViewPlayer : UIControllerBase
    {
        [UIFieldInit("AvatarController")]
        public ETHotfix.AvatarController AvatarController;
        [UIFieldInit("NameText")]
        public UnityEngine.UI.Text NameText_Text;
        [UIFieldInit("NameText")]
        public Coffee.UIExtensions.UIShadow NameText_UIShadow;
        [UIFieldInit("TitleText")]
        public UnityEngine.UI.Text TitleText_Text;
        [UIFieldInit("TitleText")]
        public Coffee.UIExtensions.UIShadow TitleText_UIShadow;
        [UIFieldInit("TitleFrame")]
        public CImage TitleFrame;


        ChatBubbleItem chatItem = null;

        public CrossArenaPlyInfoBase data { get; private set; }
        protected override void OnAwake()
        {
            AvatarController.OnClick += OnClickAvatar;
        }

        protected override void OnHide()
        {
            chatItem?.Dispose();
            chatItem = null;
        }

        private void OnClickAvatar()
        {
            GameDocument.Instance.UIManager.ShowUI<ContestArenaOtherInfo>().SetData(data);
        }
        
        public void SetData(CrossArenaPlyInfoBase playerInfo)
        {
            data = playerInfo;
            
            NameText_Text.text = playerInfo.Name;
            AvatarController.SetData(0,playerInfo.Head,0);

            var titleStr = ContestArenaUtil.GetTitleNameByLv(playerInfo.TitleId);
            if (!string.IsNullOrEmpty(titleStr))
            {
                var lvCfg = LogicConfigManager.Instance.CrossArenaLvCfg_lv[playerInfo.TitleId];
                TitleFrame.SetSprite(lvCfg.bgframeres);
                TitleText_Text.transform.parent.gameObject.SetActiveEx(true);
                TitleText_Text.text = titleStr;
            }
            else
            {
                TitleText_Text.transform.parent.gameObject.SetActiveEx(false);
            }
        }

        /// <summary>
        /// œ‘ æ¡ƒÃÏ∆¯≈›
        /// </summary>
        public void ShowChatBubble(GameObject obj, string content, int duration = 3)
        {
            if (chatItem == null)
            {
                chatItem = CreateChildController<ChatBubbleItem>(AssetList.ChatBubbleItem);
            }
            else
            {
                chatItem.gameObject.transform.SetParent(gameObject.transform);
            }

            chatItem.ShowChatBubble(gameObject.transform as RectTransform, content, duration);
            if(obj != null)
            {
                chatItem.gameObject.transform.SetParent(obj.transform);
                chatItem.gameObject.transform.localPosition = chatItem.CurAnchorPos;
            }
        }

        public void ShowChatBubble(GameObject obj, ContestArenaRobotChat robotChat)
        {
            ShowChatBubble(obj, GameDocument.Instance.StrLib[robotChat.StrId],robotChat.Duration);
        }
        
    }
}