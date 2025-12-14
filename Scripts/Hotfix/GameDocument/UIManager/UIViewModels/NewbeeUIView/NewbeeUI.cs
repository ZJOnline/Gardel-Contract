using ETHotfix.UI;
using ETModel;
using GameClass;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ETHotfix
{
    [UIViewModel("NewbeeUI", EnumUIType.Window)]
    public partial class NewbeeUI : UIViewModelBase
    {
        public override bool Topmonst => true;

        protected override void OnWillShow() { }
        protected override async ETTask OnWillHide() { return; }
        protected override void OnClickMask() { }

        public override string BasedPage { get => string.Empty; set => base.BasedPage = value; }

        protected override void OnAwake()
        {
            Mask.Visible = false;
        }

        protected override void OnHide()
        {
            base.OnHide();
        }

        public T CreateController<T>(string assetName) where T : UIControllerBase, new()
        {
            return CreateChildController<T>(assetName, gameObject.transform);
        }
    }
}
