using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using ETHotfix.GameManager;
using ETModel;
using System.Linq;
using ETHotfix.Proto;
using Excel;
using UnityEngine.UI;
using System;
using GameClass;
using static ETHotfix.UIControllerBase;
using FightLogic_Hotfix.Scripts.Skill;

namespace ETHotfix
{
    [UIViewModel("FightNumberChangeView", EnumUIType.Window)]
    public partial class FightNumberChangeView : UIViewModelBase
    {
        public override bool Topmonst => true;
        List<FightNumberChangeItem> allEffects = new List<FightNumberChangeItem>();
        List<FightNumberChangeItem> freeEffects = new List<FightNumberChangeItem>();
        const int maxFreeCount = 10;
        protected override void OnAwake()
        {
            Mask.Visible = false;
        }
        public void PlayEffect(long numberChange, int type, long lastNumber)
        {
            FightNumberChangeItem numberChangeItem = null;
            if (freeEffects.Count == 0)
            {
                numberChangeItem = CreateChildController<FightNumberChangeItem>(AssetList.FightNumberChangeItem);
                allEffects.Add(numberChangeItem);
                numberChangeItem.PlayeEndAction = OnItemMoveEnd;
            }
            else
            {
                numberChangeItem = freeEffects[0];
                freeEffects.RemoveAt(0);
                numberChangeItem.Show();
            }
            numberChangeItem.PlayEffect(numberChange, GetTypeImageName(type), lastNumber);
        }

        private string GetTypeImageName(int type)
        {
            switch (type)
            {
                case -1: return UISpriteLoader.PetView._common_zhanshiml;//远征，每个战士魔灵图片
                case -2: return UISpriteLoader.PetView._common_tankeml;// 远征，每个坦克魔灵图片 
                case -3: return UISpriteLoader.PetView._common_fuzhuml;// 远征，每个辅助魔灵图片 
                case -4: return UISpriteLoader.PetView._common_yuanchengml;// 远征，每个射手魔灵图片 
                case 1: return UISpriteLoader.PetView._common_meigeml;//神器
                case 2: return UISpriteLoader.PetView._common_meigeml;//称号
                default: return UISpriteLoader.PetView._common_mz_zl; //其他
            }
        }

        public static int ConvertType(PetClass techRaceType)
        {
            switch (techRaceType)
            {
                case PetClass.Shooter: return -4;
                case PetClass.Support: return -3;
                case PetClass.Tank: return -2;
                case PetClass.Warrior: return -1;
                default: return 0;
            }
        }

        private void OnItemMoveEnd(FightNumberChangeItem item)
        {
            if (freeEffects.Count >= maxFreeCount)
            {
                item.Dispose();
            }
            else
            {
                freeEffects.Add(item);
                item.Hide();
            }
        }

        public static void Invoke(long numberChange, long lastnumber = -1, int type = 0)
        {
            if (type == 2 && numberChange <= 0)
            {//称号战力减少不需要显示
                return;
            }
            var view = GameDocument.Instance.UIManager.GetUIViewModel<FightNumberChangeView>();
            if (view == null)
            {
                view = GameDocument.Instance.UIManager.ShowUI<FightNumberChangeView>();
            }
            if (view.UIState == EnumViewState.Hidden)
            {
                view.Show();
            }
            if (type == 0 && lastnumber > 0)
            { //不会加神器战力即额外战力
                lastnumber += GameDocument.Instance.PlayerManager.ExtraBonusFight;
            }
            view.PlayEffect(numberChange, type, lastnumber);
        }


    }
}