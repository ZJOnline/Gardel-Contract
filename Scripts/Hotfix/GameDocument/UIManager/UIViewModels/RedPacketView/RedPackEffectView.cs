using UnityEngine;
using UnityEngine.UI;
using ETModel;
using ETHotfix.GameManager;
using ETHotfix.Proto;
using GameClass;
using System;
using System.Collections.Generic;

namespace ETHotfix
{
    [UIViewModel("RedPackEffectView", EnumUIType.Window)]
    public partial class RedPackEffectView : UIViewModelBase
    {
        public override bool Topmonst => true;
        UIPoolItem poolItem;
        private List<RedPacketItem> allItemList = new List<RedPacketItem>();
        protected override void OnAwake()
        {
            base.OnAwake();
            Mask.Alpha = 0;
            Mask.Visible = false;
            poolItem = CreateChildController<UIPoolItem>(UIControllerBase.AssetList.UIPoolItem, VisualRoot.transform);
            poolItem.GetPrfabNameFunc = OnGetName;
            poolItem.gameObject.transform.localScale = Vector3.zero;
        }

        protected override void OnShow()
        {
        }
        protected override void OnWillShow()
        {
            
        }

        protected override async ETTask OnWillHide()
        {
           
        }


        public static void Invok(Vector3 start,Vector3 end,Action action=null)
        {
            GameDocument.Instance.UIManager.ShowUI<RedPackEffectView>().StartAnimation(start,end, action);
        }

        private string OnGetName(Type arg, object parameter)
        {
            if (arg == typeof(RedPacketItem))
                return UIControllerBase.AssetList.RedPacketItem;
            return string.Empty;

            //  poolItem.ReleaseItem(newFlyMessage, this);
        }

        public void StartAnimation(Vector3 start, Vector3 end, Action action)
        {
            AudioManager.PlaySound(8);
            var newFly = poolItem.CreateItem<RedPacketItem>(this, Node.transform);
            allItemList.Add(newFly);
            newFly.OnKill(false);
            newFly.gameObject.transform.position = start;
            newFly.SetFly(end,() =>
            {
                allItemList.Remove(newFly);
                poolItem.ReleaseItem(newFly, poolItem);
                action?.Invoke();
                if (allItemList.Count == 0)
                {
                    Hide();
                }
            });
        }
    }
}
