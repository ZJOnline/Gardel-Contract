using DG.Tweening;
using GameClass;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using ETModel;
using ETHotfix.Proto;
using Google.Protobuf.Collections;
using ETModel.Proto;
using System.Linq;
using GPCommon;
using System;

namespace ETHotfix
{
    [UIViewModel("TipsView", EnumUIType.Window)]
    public partial class TipsView : UIViewModelBase
    {
        public override bool Topmonst => true;

        private List<TipsViewItem> tipsViewItems = new List<TipsViewItem>();
        protected override void OnAwake()
        {
            Mask.Visible = false;
        }
        public async void InitParam(string text, float duration)
        {
            var existItem = tipsViewItems.FirstOrDefault(item => item.Value.text == text);
            if (existItem != null)
            {
                existItem.Refresh(duration);
            }
            else
            {
                var item = CreateChildController<TipsViewItem>(TipsViewItem.AssetList.TipsViewItem, TipsNode.transform);
                item.Value.text = CommonTools.ParsingNetworkIssu(text);
                tipsViewItems.Add(item);
                _updateItemPosition();
                await item.InitParam(item.Value.text, duration);
                OnComplete(item);
                _updateItemPosition();
            }
        }



        protected override void OnHide()
        {
            foreach (var item in tipsViewItems)
            {
                item.completeAnimation = true;
            }
        }

        private void _updateItemPosition()
        {
            for (int i = 0; i < tipsViewItems.Count; i++)
            {
                var deIndex = tipsViewItems.Count - 1 - i;
                tipsViewItems[i].moveAnima(deIndex * 37);
            }
        }

        public static bool ShowTipsView(string _txt, float duration = 0.8f)
        {

            if (_txt.Trim().Length == 0) return false;
            var tp = GameDocument.Instance.UIManager.ShowUI<TipsView>();
            if (tp != null)
            {
                tp.InitParam(_txt, duration);
            }

            return true;
        }

        public static bool ShowTipsView(RetCodeEnum strID, params object[] pa)
        {
            if (GameDocument.Instance.StrLib.isCost((int)strID + CommonTools.RetCodeBase))
            {
                var text = GameDocument.Instance.StrLib[(int)strID + CommonTools.RetCodeBase];
                if (pa.Length > 0)
                {
                    text = string.Format(text, pa);
                }
                if (DebugConsole.HasSetup)
                    text += "(server)";

                return ShowTipsView(text);
            }
            else
            {
                var text = strID.ToString();

                if (DebugConsole.HasSetup)
                    text += "(server)";
                return ShowTipsView(text);
            }
        }

        public static void ShowTipsView(RetCode retCode)
        {
            ShowTipsView(retCode.RetCode_, retCode.Params);
        }

        public static bool ShowTipsView(MistRetCode strId)
        {
            if (GameDocument.Instance.StrLib.isCost((int)strId + CommonTools.MistCodeBase))
            {
                var text = GameDocument.Instance.StrLib[(int)strId + CommonTools.MistCodeBase];

                if (DebugConsole.HasSetup)
                    text += "(server)";

                return ShowTipsView(text);
            }
            else
            {
                var text = strId.ToString();
                if (DebugConsole.HasSetup)
                    text += "(server)";
                return ShowTipsView(strId.ToString());
            }
        }

        public static bool ShowTipsView(TheWarRetCode retCode)
        {
            if (GameDocument.Instance.StrLib.isCost((int)retCode + CommonTools.TheWarCodeBase))
            {
                var text = GameDocument.Instance.StrLib[(int)retCode + CommonTools.TheWarCodeBase];

                if (DebugConsole.HasSetup)
                    text += "(server)";

                return ShowTipsView(text);
            }
            else
            {
                var text = retCode.ToString();
                if (DebugConsole.HasSetup)
                    text += "(server)";
                return ShowTipsView(retCode.ToString());
            }
        }
        /// <summary>
        /// 使用文本id显示字符串
        /// </summary>
        /// <param name="key">id of StringRes</param>
        /// <param name="args"></param>
        /// <returns></returns>
        public static bool ShowTipsView(int key, params object[] args)
        {
            var text = GameDocument.Instance.StrLib[key];
            if (args.Length > 0)
            {
                text = string.Format(text, args);
            }
            return ShowTipsView(text);
        }
        protected override void OnWillShow()
        {

        }

        protected override ETTask OnWillHide()
        {
            return default;
        }
        public void OnComplete(TipsViewItem obj)
        {
            tipsViewItems.Remove(obj);
            obj.Dispose();
        }
    }
}