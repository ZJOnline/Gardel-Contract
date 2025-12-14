using UnityEngine;
using UnityEngine.UI;
using ETModel;
using ETHotfix.GameManager;
using ETHotfix.Proto;
using GameClass;
using ETHotfix.UI;
using System.Collections.Generic;
using System;

namespace ETHotfix
{
    [UIViewModel("NewbeeConsole", EnumUIType.Window)]
    public partial class NewbeeConsole : UIViewModelBase, IUIUpdator
    {
        public override bool Topmonst => true;

        private List<NewbeeConsole_NodeItem> m_runtimeItem = new List<NewbeeConsole_NodeItem>();

        protected override void OnAwake()
        {
            NewbeeNodeItem_NewbeeConsole_NodeItem.Hide();
            Button_Button.onClick.Add(OnClickCreateBtn);

            Mask.Visible = false;
        }

        protected override void OnWillShow() { }

        protected override void OnClickMask()
        {
            return;
        }

        private void OnClickCreateBtn()
        {
            var newbeeId = int.Parse(InputField_InputField.text);
            if (newbeeId > 0)
            {
                GameDocument.Instance.NewbeeGuideManager.CreateNewbeeInstance(newbeeId);
            }
            else if (newbeeId < 0)
            {
                GameDocument.Instance.NewbeeGuideManager.RemoveNewbeeInstance(-newbeeId);
            }
            else if (newbeeId == 0)
            {
                GameDocument.Instance.NewbeeGuideManager.StartNewbeeInstance();
            }
            InputField_InputField.text = string.Empty;
        }

        protected override void OnShow()
        {
            SetListView();
            GameDocument.Instance.NewbeeGuideManager.OnNewbeeGuideChanged += SetListView;
        }

        protected override void OnHide()
        {
            GameDocument.Instance.NewbeeGuideManager.OnNewbeeGuideChanged -= SetListView;
        }

        public void OnUpdate()
        {
            Button_Button.interactable = !string.IsNullOrEmpty(InputField_InputField.text);
            DisableInfo_Text.gameObject.SetActive(GameDocument.Instance.NewbeeGuideManager.DisableServerStep);
        }

        private void SetListView()
        {
            foreach (var itemUI in m_runtimeItem)
            {
                itemUI.Dispose();
            }
            m_runtimeItem.Clear();

            var temp = GameDocument.Instance.NewbeeGuideManager.CurrentNewbeeInstance;
            foreach (var newbeeInstance in temp)
            {
                var go = GameObject.Instantiate(NewbeeNodeItem_NewbeeConsole_NodeItem.gameObject, this.ScrolRect.content);
                var itemUI = AddMissingController<NewbeeConsole_NodeItem>(go);
                m_runtimeItem.Add(itemUI);
                itemUI.gameObject.SetActive(true);
                itemUI.SetData(newbeeInstance);
            }
        }
    }
}
