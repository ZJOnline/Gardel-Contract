using ETHotfix.GameManager;
using ETHotfix.Proto;
using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace ETHotfix
{
    public class MistForestEntryUnLockItem : UIControllerBase, ILoopListResizableItem<iMissInfoItem>
    {

        [UIFieldInit("MissionItem")]
        public RectTransform MissionItemRect;
        [UIFieldInit("Text")]
        public UnityEngine.UI.Text Text;
        [UIFieldInit("BG")]
        public UnityEngine.UI.HorizontalLayoutGroup BG_HorizontalLayoutGroup;
        [UIFieldInit("BG")]
        public UnityEngine.UI.ContentSizeFitter BG_ContentSizeFitter;
        [UIFieldInit("BG")]
        public CImage BG_Image;
 
        public event Action OnSizeChanged;

        public void SetData(iMissInfoItem data)
        {
            var color = data.MissionStatus == Proto.MissionStatusEnum.MseFinished ? ByUseColor.Sufficient : ByUseColor.Insufficient;
            Text.text = string.Format(GameDocument.Instance.StrLib[data.Describ], data.MaxStep).ColoredByUse(color);
            Canvas.ForceUpdateCanvases();
            MissionItemRect.SetSizeWithCurrentAnchors(RectTransform.Axis.Vertical, BG_Image.rectTransform.rect.height + 5);
            OnSizeChanged?.Invoke();
        }

        protected override void OnAwake()
        {

        }
    }

    public interface iMissInfoItem
    {
        int Id { get; }
        int Setp { get; }
        int Describ { get; }
        int MaxStep { get; }
        MissionStatusEnum MissionStatus { get; }

        TargetTypeEnum MissionTargetType { get; set; }

        List<RewardView> rewards { get; set; }
}
    public class MissInfoItem : iMissInfoItem
    {
        public int Describ { get; set; }
        public int MaxStep { get; set; }

        public MissionStatusEnum MissionStatus { get; set; }

        public TargetTypeEnum MissionTargetType { get; set; }

        public int Setp { get; set; }
        public List<RewardView> rewards { get; set; }

        public int Id { get; set; }
    }
}
