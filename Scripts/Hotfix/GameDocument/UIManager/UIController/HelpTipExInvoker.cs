using UnityEngine;
using UnityEngine.UI;
using ETModel;
using ETHotfix.GameManager;
using ETHotfix.Proto;
using GameClass;

namespace ETHotfix
{
    public class HelpTipExInvoker : UIControllerBase
    {
        private QueryObjectEx queryObjectEx;
        protected override void OnAwake()
        {
            gameObject.GetComponent<Button>().onClick.Add(this.OnClickQuery);
        }

        private void OnClickQuery()
        {
            this.queryObjectEx = gameObject.GetComponent<QueryObjectEx>();
            if(this.queryObjectEx == null)
            {
                Debug.LogError("未找到QueryObjectEx组件");
            }
            var contents = this.queryObjectEx.contents;

            if (contents.Count == 1)
            {
                GameDocument.Instance.UIManager.ShowUI<HelpTipViewExSingle>().SetData(contents[0]);
            }
            else if (contents.Count > 1)
            {
                GameDocument.Instance.UIManager.ShowUI<HelpTipViewExMultiple>().SetData(contents);
            }
            else
            {
                Debug.LogError($"HelpTipPageConfig表contents列为空，id为{this.queryObjectEx.id}，页数{contents.Count}页");
            }
        }
    }
}
