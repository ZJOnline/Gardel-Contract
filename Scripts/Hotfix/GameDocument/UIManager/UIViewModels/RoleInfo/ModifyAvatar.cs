using GameClass;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using ETModel;
using ETHotfix.GameManager;
using System.Linq;
using System;

namespace ETHotfix
{
    public enum MofifyAvatarType
    {
        Avatar,
        Border,
        Title
    }
    [UIViewModel("ModifyAvatar", EnumUIType.Window)]
    public partial class ModifyAvatar : UIViewModelBase
    {
        protected override void OnAwake()
        {
            Ok_ButtonEx.onClick.Add(() => Hide());
            Close.onClick.Add(() => Hide());
        }

        protected override void OnShow()
        {
            var player = GameDocument.Instance.PlayerManager;
            AvatarToggle_Toggle.isOn = true;
            _updatePageState();
            AvatarToggle_Toggle.onValueChanged.Add(OnAvatarToggle);
            BorderToggle_Toggle.onValueChanged.Add(OnBorderToggle);
            TitleToggle_Toggle.onValueChanged.Add(OnTitleToggle);

            player.OnAvatarUpdate += Player_OnAvatarUpdate;
            player.OnBorderUpdate += Player_OnBorderUpdate;
            player.OnRemoveAvatarBorder += Player_OnBorderUpdate;
            GameDocument.Instance.RedNoticeManager.SetNodeStateFalse(RedTreeNodeName.AVATARRED_LEAF);
            GameDocument.Instance.RedNoticeManager.SetNodeStateFalse(RedTreeNodeName.BORDERRED_LEAF);
        }

        private void OnTitleToggle(bool state)
        {
            if (state)
                _updatePageState();
        }

        private void OnAvatarToggle(bool state)
        {
            if (state)
                _updatePageState();
        }

        private void OnBorderToggle(bool state)
        {
            if (state)
                _updatePageState();
        }

        private void _updatePageState()
        {
            TitleSettingNode.gameObject.SetActive(TitleToggle_Toggle.isOn);
            HeadNode.gameObject.SetActive(!TitleToggle_Toggle.isOn);

            ScrollViewAvatar_LoopListView.gameObject.SetActive(AvatarToggle_Toggle.isOn);
            ScrollViewBorder_LoopListView.gameObject.SetActive(BorderToggle_Toggle.isOn);

            if (TitleToggle_Toggle.isOn)
            {
                title_LocalizationText.text = GameDocument.Instance.StrLib[9001];
            }
            else
            {
                title_LocalizationText.text = GameDocument.Instance.StrLib[AvatarToggle_Toggle.isOn ? 335 : 2853];
            }

            avatarToggleLabel.SetSprite(AvatarToggle_Toggle.isOn ? UISpriteLoader.RoleInfo._grxx_mz_touxiang2 : UISpriteLoader.RoleInfo._grxx_mz_touxiang);
            borderToggleLabel.SetSprite(BorderToggle_Toggle.isOn ? UISpriteLoader.RoleInfo._grxx_mz_touxiangkuang : UISpriteLoader.RoleInfo._grxx_mz_touxiangkuang2);
            titleToggleLabel.SetSprite(TitleToggle_Toggle.isOn ? UISpriteLoader.RoleInfo._grxx_mz_chenghao : UISpriteLoader.RoleInfo._grxx_mz_chenghao2);


            Player_OnAvatarUpdate();
            Player_OnBorderUpdate();
        }

        private void Player_OnAvatarUpdate()
        {
            if (ScrollViewAvatar_LoopListView.gameObject.activeSelf)
            {
                var player = GameDocument.Instance.PlayerManager;
                var avatarList = player.OwnAvatarList.Select(avatarId => new AvatarController.AvatarData(0, avatarId, 0)).ToList();

                int needEmptyCount = avatarList.Count < 6 * 3 ? 6 * 3 - avatarList.Count : 0;
                for (int i = 0; i < needEmptyCount; i++)
                    avatarList.Add(default);

                ScrollViewAvatar_LoopListView.UpdateList<AvatarController.AvatarData, ModifyAvatarItem>(this, avatarList, (item) =>
                {
                    item.Select.gameObject.SetActive(player.AvatarId == item.AvatarId);
                    item.action = AvatarItemClick;
                });
            }
        }
        private void Player_OnBorderUpdate()
        {
            if (ScrollViewBorder_LoopListView.gameObject.activeSelf)
            {
                var player = GameDocument.Instance.PlayerManager;
                var borderList = player.AllBorderList
                    .OrderByDescending(id => player.IsSelfOwnedBorder(id) != null)
                    .Select(borderId => new AvatarController.AvatarData(borderId, 0, 0))
                    .ToList();

                int needEmptyCount = borderList.Count < 6 * 3 ? 6 * 3 - borderList.Count : 0;
                for (int i = 0; i < needEmptyCount; i++)
                    borderList.Add(default);

                ScrollViewBorder_LoopListView.UpdateList<AvatarController.AvatarData, ModifyAvatarItem>(this, borderList, (item) =>
                {
                    item.Select.gameObject.SetActive(player.AvatarBorderId == item.BorderId);
                    item.action = BorderItemClick;
                });
            }
        }

        protected override void OnHide()
        {
            GameDocument.Instance.PlayerManager.OnAvatarUpdate -= Player_OnAvatarUpdate;
            GameDocument.Instance.PlayerManager.OnBorderUpdate -= Player_OnBorderUpdate;
            GameDocument.Instance.PlayerManager.OnRemoveAvatarBorder -= Player_OnBorderUpdate;
            AvatarToggle_Toggle.onValueChanged.RemoveAllListeners();
            BorderToggle_Toggle.onValueChanged.RemoveAllListeners();
        }
        private void AvatarItemClick(ModifyAvatarItem item)
        {
            var player = GameDocument.Instance.PlayerManager;
            if (player != null && player.AvatarId != item.AvatarId)
            {
                player.ChangeAvatar(item.AvatarId);
            }
        }

        private void BorderItemClick(ModifyAvatarItem item)
        {
            var player = GameDocument.Instance.PlayerManager;
            if (player != null && player.AvatarBorderId != item.BorderId)
            {
                player.ChangeBorder(item.BorderId);
            }
        }

        public void SetType(MofifyAvatarType type)
        {
            switch (type)
            {
                case MofifyAvatarType.Avatar:
                    AvatarToggle_Toggle.isOn = true;
                    BorderToggle_Toggle.isOn = false;
                    TitleToggle_Toggle.isOn = false;
                    break;
                case MofifyAvatarType.Border:
                    AvatarToggle_Toggle.isOn = false;
                    BorderToggle_Toggle.isOn = true;
                    TitleToggle_Toggle.isOn = false;
                    break;
                case MofifyAvatarType.Title:
                    AvatarToggle_Toggle.isOn = false;
                    BorderToggle_Toggle.isOn = false;
                    TitleToggle_Toggle.isOn = true;
                    break;
            }
        }
    }

}

