using System;
using System.Collections.Generic;
using ETHotfix.GameManager;
using Excel;
using FightLogic_Hotfix.Scripts.Core.Config;
using GPCommon;
using SuperScrollView;
using UnityEngine;

namespace ETHotfix
{
    public class ContestArenaViewLevelItem : UIControllerBase, ILoopListItem<int>
    {
        [UIFieldInit("Image")]
        public CImage Image_Image;
        [UIFieldInit("Image")]
        public ButtonEx Image_ButtonEx;
        [UIFieldInit("RootObj")]
        public UnityEngine.GameObject RootObj;
        [UIFieldInit("LevelText")]
        public UnityEngine.UI.Text LevelText;
        [UIFieldInit("LockLocalText")]
        public GameClass.UI.LocalizationText LockLocalText;

        public Action<int,int> OnClickItem;
        private int sceneLevel;
        private int itemIndex;
        private CrossArenaScene cfg;
        private ContestArenaManager mgr;
        protected override void OnAwake()
        {
            Image_ButtonEx.onClick.AddListener(OnClickBg);

            mgr = GameDocument.Instance.ContestArenaManager;
        }

        private void OnClickBg()
        {
            OnClickItem?.Invoke(itemIndex, sceneLevel);
        }

        public void SetData(int data)
        {
            sceneLevel = data;
            cfg = LogicConfigManager.Instance.CrossArenaScene_id[data];
            if (cfg == null)
            {
                return;
            }

            LevelText.text = GameDocument.Instance.StrLib[cfg.name];
            Image_Image.SetSprite(cfg.resimg);

            //LockLocalText.gameObject.SetActiveEx(sceneLevel >  mgr.SceneLevel);
            bool needShowStateText = sceneLevel != mgr.SceneLevel;
            LockLocalText.gameObject.SetActiveEx(needShowStateText);
            if (needShowStateText)
            {
                if (sceneLevel < mgr.SceneLevel)
                    LockLocalText.text = GameDocument.Instance.StrLib[1800053];
                else
                    LockLocalText.text = GameDocument.Instance.StrLib[3003];
            }
        }

        public void SetItemIndex(int index)
        {
            itemIndex = index;
        }

        public void SetRootScale(float x, float y)
        {
            RootObj.transform.localScale = new Vector3(x, y, 1);
        }
    }
}