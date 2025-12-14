using GameClass;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using ETModel;
using UnityEngine.UI;

namespace ETHotfix
{
    [UIViewModel("SelectOnePetView", EnumUIType.Window)]
    public partial class SelectOnePetView : UIViewModelBase
    {
        private int SelectIndex =-1;
        protected override void OnAwake()
        {
            Btn_Yellow_ButtonEx.onClick.Add(() =>
            {
                if (SelectIndex!=-1&& SelectIndex< GameDocument.Instance.GameConfig.newbeechoicepet.Count)
                {
                    MessageBox.Invoke(GameDocument.Instance.StrLib[333], GameDocument.Instance.StrLib[48], MessageBox.MessageBoxStyleFlag.BTN_CANCEL | MessageBox.MessageBoxStyleFlag.BTN_OK, (style) =>
                    {
                        if (style == MessageBox.MessageBoxStyleFlag.BTN_OK)
                        {
                            GameDocument.Instance.PlayerManager.ThreePetToOnePet(GameDocument.Instance.GameConfig.newbeechoicepet[SelectIndex], Hide);
                        }
                    });
                }
            });
            foreach (var item in item_Toggle)
            {
                item.onValueChanged.Add(isOn =>
                {
                    if (isOn)
                    {
                        OnToggleValueChanged(item);
                    }
                });
            }
        }

        protected override void OnShow()
        {
            SelectIndex = -1;
            var colors = GameDocument.Instance.GameConfig.newbeechoicepetcolor.Split('|');
            for (int i = 0; i < item_SelectOnePetViewItem.Count; i++)
            {
                if (i < GameDocument.Instance.GameConfig.newbeechoicepet.Count)
                {
                    var config = GameDocument.Instance.PetViewManager.FindPetCfgByBookId(GameDocument.Instance.GameConfig.newbeechoicepet[i]);
                    if (config != null)
                    {
                        var color = i < colors.Length ? colors[i] : "#ffffff";
                        item_SelectOnePetViewItem[i].SetPet(config, color);
                    }
                }
            }
            Btn_Yellow_ButtonEx.gameObject.SetActive(SelectIndex !=-1);
        }
        private void OnToggleValueChanged(Toggle toggle)
        {
            for (int i = 0; i < item_Toggle.Count; i++)
            {
                if (item_Toggle[i] == toggle)
                {
                    SelectIndex = i;
                    item_Toggle[i].transform.localScale = Vector3.one;
                }
                else
                {
                    item_Toggle[i].transform.localScale = new Vector3(0.98f, 0.98f, 0.98f);
                }
            }
            Btn_Yellow_ButtonEx.gameObject.SetActive(SelectIndex != -1);
        }

        protected override void OnClickMask()
        {
        }

    }
}

