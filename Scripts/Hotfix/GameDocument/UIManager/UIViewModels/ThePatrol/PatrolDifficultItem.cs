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
using UnityEngine.EventSystems;
using ETHotfix.UI;

namespace ETHotfix
{
    [Obsolete("取消掉了巡逻队难度")]
    public partial class PatrolDifficultItem : UIControllerBase, IHeedCallUI
    {
        [UIFieldInit("Lock")]
        GameObject Lock;
        [UIFieldInit("LockText")]
        Text LockText;
        [UIFieldInit("FightNumber")]
        Text FightNumber;
        [UIFieldInit("Name")]
        Text Name;
        [UIFieldInit("Name")]
        Coffee.UIExtensions.UIGradient Name_UIGradient;
        [UIFieldInit("consumeBar")]
        ConsumeBar consumeBar;

        PatrolManager manager;
        int difficulty;
        Button button;

        List<string> bottomColor = new List<string> { "#7ee75e", "#ca32ff", "#ffaf36", "#ff2823" };
        List<string> topColor = new List<string> { "#d8ffcc", "#f2cdff", "#ffd89e", "#ffd7c6" };


        protected override void OnAwake()
        {
            base.OnAwake();
            button = gameObject.GetComponent<Button>();
            manager = GameDocument.Instance.PatrolManager;
            button.onClick.Add(OnChoesDiffculty);
        }
        protected override void OnShow()
        {
            base.OnShow();
        }
        public void SetItem(int difficulty)
        {
            //this.difficulty = difficulty;
            //consumeBar.SetItemInfo((int)ItemIDEnum.MiJingJuan, 1);
            //var cfg = manager.GetPatrolLvlCfg(difficulty);
            //bool isLock = manager.DifficultyProgress + 1 < difficulty;
            //consumeBar.gameObject.SetActive(!isLock);
            //Lock.gameObject.SetActive(isLock);
            //if (isLock)
            //{
            //    if (difficulty == 2)
            //    {
            //        LockText.text = GameDocument.Instance.StrLib[939];
            //    }
            //    else if (difficulty == 3)
            //    {
            //        LockText.text = GameDocument.Instance.StrLib[940];
            //    }
            //    else if (difficulty == 4)
            //    {
            //        LockText.text = GameDocument.Instance.StrLib[941];
            //    }
            //}
            //switch (difficulty)
            //{
            //    case 1:
            //        button.image.SetSprite(UISpriteLoader.CourageTrial._yqsl_di_putong);
            //        break;
            //    case 2:
            //        button.image.SetSprite(UISpriteLoader.CourageTrial._yqsl_di_zhongji);
            //        break;
            //    case 3:
            //        button.image.SetSprite(UISpriteLoader.CourageTrial._yqsl_di_gaoji);
            //        break;
            //    case 4:
            //        button.image.SetSprite(UISpriteLoader.CourageTrial._yqsl_di_lianyu);
            //        break;
            //}
            //button.interactable = !isLock;
            //FightNumber.text = cfg.power.ToString();
            //Name.text = GameDocument.Instance.StrLib[cfg.name];
            //Name_UIGradient.color1 = topColor[difficulty - 1].ToColor();
            //Name_UIGradient.color2 = bottomColor[difficulty - 1].ToColor();
        }

        private void OnChoesDiffculty()
        {
            //GameDocument.Instance.UIManager.ShowUI<ThePatrolView>().SetDifficult(difficulty);
        }

        public HashSet<EnumHeedCallTypeFlag> CanHeedtype => new HashSet<EnumHeedCallTypeFlag>() { EnumHeedCallTypeFlag.PatrolDifficultLowItem };

        public IPointerClickHandler InterableUI => button;
        public bool CanHeedCall(EnumHeedCallTypeFlag heedCallType)
        {
            if (heedCallType == EnumHeedCallTypeFlag.PatrolDifficultLowItem)
            {
                return difficulty == 1;
            }

            return false;
        }
    }
}