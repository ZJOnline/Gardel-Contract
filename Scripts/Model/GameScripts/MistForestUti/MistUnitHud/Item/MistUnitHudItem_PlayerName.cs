using ETModel;
using GameClass;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class MistUnitHudItem_PlayerName : MistUnitHudItem
{
    public Image StateIcon;
    public Text LevelText;
    public Text NameText;
    public Outline NameTextOutline;

    private static readonly Color SelfColor = MonoCommonTools.Hex2Color(0xFFFFFFFF);
    private static readonly Color TeammateColor = MonoCommonTools.Hex2Color(0x07e311ff);
    private static readonly Color PeaceColor = MonoCommonTools.Hex2Color(0x1eadffff);
    private static readonly Color PlunderColor = MonoCommonTools.Hex2Color(0xff8919ff);
    private static readonly Color AttackColor = MonoCommonTools.Hex2Color(0xFF0000FF);

    private static readonly Color OUTLINE_SelfColor = MonoCommonTools.Hex2Color(0x00000FF);
    private static readonly Color OUTLINE_TeammateColor = MonoCommonTools.Hex2Color(0x00000FF);
    private static readonly Color OUTLINE_PeaceColor = MonoCommonTools.Hex2Color(0x00000FF);
    private static readonly Color OUTLINE_PlunderColor = MonoCommonTools.Hex2Color(0x00000FF);
    private static readonly Color OUTLINE_AttackColor = MonoCommonTools.Hex2Color(0x00000FF);

    private PlayerUnit _playerUnit;

    protected override void OnReactive()
    {
        _playerUnit = _unit as PlayerUnit;
        _playerUnit.OnPropertyChangedEvent += DataContext_OnPropertyChangedEvent;
        EventManager.Regist(EventId.OnMistLocalPlayerTeamInfoChanged, OnLocalPlayerTeamInfoChanged);
    }

    protected override void OnDispose()
    {
        _playerUnit.OnPropertyChangedEvent -= DataContext_OnPropertyChangedEvent;
        EventManager.UnRegist(EventId.OnMistLocalPlayerTeamInfoChanged, OnLocalPlayerTeamInfoChanged);
        _playerUnit = null;
    }

    public void SetData(BattlePlayerInfo playerInfo)
    {
        LevelText.text = MistBattleEnvironment.GetLevelString(playerInfo.Level);
        NameText.text = playerInfo.PlayerName;
        UpdateStateIcon();
        UpdateNameColor();
    }

    private void DataContext_OnPropertyChangedEvent(ETModel.Proto.MistUnitPropTypeEnum propType, long oldValue, long newValue)
    {
        if (propType == ETModel.Proto.MistUnitPropTypeEnum.MuptPlayerAttackMode)
        {
            UpdateStateIcon();
            UpdateNameColor();
        }
    }

    private void OnLocalPlayerTeamInfoChanged()
    {
        UpdateNameColor();
    }

    private void UpdateStateIcon()
    {
        string spriteName = null;
        switch (_playerUnit.AttackMode)
        {
            case ETModel.Proto.MistAttackModeEnum.EameAttack:
                spriteName = "mwsl_icon_duijue1";
                break;
            case ETModel.Proto.MistAttackModeEnum.EamePeace:
                spriteName = "mwsl_icon_heping1";
                break;
            case ETModel.Proto.MistAttackModeEnum.EamePlunder:
                spriteName = "mwsl_icon_lueduo1";
                break;
        }
        MistBattleEnvironment.SetSprite(StateIcon, spriteName, false);
    }

    private void UpdateNameColor()
    {
        if (_playerUnit.IsLocalPlayer)
        {
            NameText.color = SelfColor;
            NameTextOutline.effectColor = OUTLINE_SelfColor;
        }
        else if (MistBattleEnvironment.Instance.TeamSystem.IsTeamMate(_playerUnit.PlayerId))
        {
            NameText.color = TeammateColor;
            NameTextOutline.effectColor = OUTLINE_TeammateColor;
        }
        else
        {
            switch (_playerUnit.AttackMode)
            {
                case ETModel.Proto.MistAttackModeEnum.EamePeace:
                    NameText.color = PeaceColor;
                    NameTextOutline.effectColor = OUTLINE_PeaceColor;
                    break;
                case ETModel.Proto.MistAttackModeEnum.EamePlunder:
                    NameText.color = PlunderColor;
                    NameTextOutline.effectColor = OUTLINE_PlunderColor;
                    break;
                case ETModel.Proto.MistAttackModeEnum.EameAttack:
                    NameText.color = AttackColor;
                    NameTextOutline.effectColor = OUTLINE_AttackColor;
                    break;
            }
        }
    }
}
