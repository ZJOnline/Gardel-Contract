using System.Linq;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using ETModel;
using ETHotfix.GameManager;
using ETHotfix.Proto;
using GameClass;
using Excel;

namespace ETHotfix
{
    public class GodOfWarList_EntranceButton : UIControllerBase, ILoopListItem<GodOfWarViewConfig>
    {
        [UIFieldInit("EntranceButton")]
        private ButtonEx entranceButton;
        [UIFieldInit("EntranceButton")]
        private RectTransform rectTransform;
        [UIFieldInit("ListNameText")]
        private Text listNameText;
        [UIFieldInit("ButtonNodes")]
        private GameObject buttonNodes;
        [UIFieldInit("BtnBG")]
        private CImage btnBG;
        [UIFieldInit("TextBG")]
        private CImage textBG;
        private RectTransform[] listNode;
        private int id;

        protected override void OnAwake()
        {
            this.listNode = this.buttonNodes.GetComponentsInChildren<RectTransform>(true);
        }

        public void SetData(GodOfWarViewConfig _config)
        {
            this.id = _config.id;
            this.listNameText.text = GameDocument.Instance.StrLib[_config.listname];
            this.entranceButton.onClick.Add(() => { GameDocument.Instance.UIManager.GetUIViewModel<GodOfWarListView>().OnEnterList(_config); });

        }

        public void SetTransform()
        {
            // 设置按钮位置
            if (this.id <= this.listNode.Length + 1)//id从2开始（1为战神榜主界面）
            {
                Vector2 vector2 = new Vector2(0.5f, 0.5f);//LoopScrollView的坑
                this.rectTransform.anchorMin = vector2;//先设置锚点在中心，再更改入口按钮坐标来适应分辨率
                this.rectTransform.anchorMax = vector2;
                this.rectTransform.pivot = vector2;
                RectTransform nodeRect = this.listNode[this.id - 1];
                this.rectTransform.localPosition = nodeRect.localPosition;
                this.rectTransform.localRotation = nodeRect.localRotation;

                //this.btnBG.rectTransform.localRotation = nodeRect.localRotation;//进入图片反转
                //this.listNameText.rectTransform.localRotation = nodeRect.localRotation;//榜单Text不反转
            }

        }
    }
}
