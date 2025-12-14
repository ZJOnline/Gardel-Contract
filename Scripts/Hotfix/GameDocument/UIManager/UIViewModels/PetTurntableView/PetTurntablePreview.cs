using UnityEngine;
using UnityEngine.UI;
using ETModel;
using ETHotfix.GameManager;
using ETHotfix.Proto;
using GameClass;
using System.Collections.Generic;

namespace ETHotfix
{
    [UIViewModel("PetTurntablePreview", EnumUIType.Window)]
    public partial class PetTurntablePreview : UIViewModelBase
    {
        protected override void OnAwake()
        {

        }

        protected override void OnShow()
        {
        }

        public void SetData(List<PreviewInfo> previewInfos)
        {
            Content_UIControlPool.UpdateList<PreviewInfo, PetTurntablePreviewInfoItem>(previewInfos);
        }
    }
}
