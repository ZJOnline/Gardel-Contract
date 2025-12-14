using UnityEngine;
using UnityEngine.UI;
using ETModel;
using ETHotfix.GameManager;
using ETHotfix.Proto;
using GameClass;
using System;

namespace ETHotfix
{
    public class LevelUpShowFunctionViewItem : UIControllerBase, ILoopListItem<ShowFunctionInfo>
    {

        [UIFieldInit("Name")]
        public UnityEngine.UI.Text Name;
        [UIFieldInit("Receive")]
        public GameObject Receive;
        [UIFieldInit("FunctionOpenItem")]
        public UnityEngine.CanvasGroup FunctionOpenItem;
        [UIFieldInit("Desc")]
        public TextEx Desc;
        [UIFieldInit("Image")]
        public UnityEngine.UI.Image Image;
        [UIFieldInit("tips")]
        public GameClass.UI.LocalizationText tips;



        public event Action OnSizeChanged;

        public void SetData(ShowFunctionInfo data)
        {
            Name.text = GameDocument.Instance.StrLib[data.Name];
            Desc.text = data.Desc;
            Receive.gameObject.SetActive(GameDocument.Instance.PlayerManager.PlayerLv >= data.Level);

            tips.gameObject.SetActive(GameDocument.Instance.PlayerManager.PlayerLv < data.Level);
            if (GameDocument.Instance.PlayerManager.PlayerLv < data.Level)
            {
                tips.text = string.Format(GameDocument.Instance.StrLib[8205], data.Level);
            }
            Image.SetSprite(data.Icon);
        }

        protected override void OnAwake()
        {

        }

    }
}
