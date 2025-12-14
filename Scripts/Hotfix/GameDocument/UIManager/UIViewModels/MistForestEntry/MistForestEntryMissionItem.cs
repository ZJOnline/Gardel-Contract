using UnityEngine;
using UnityEngine.UI;
using ETModel;
using ETHotfix.GameManager;
using ETHotfix.Proto;
using GameClass;
using System;

namespace ETHotfix
{
    public class MistForestEntryMissionItem : UIControllerBase, ILoopListResizableItem<InfoMission>
    {
        [UIFieldInit("MissionItem")]
        public RectTransform MissionItemRect;
        [UIFieldInit("Name")]
        public UnityEngine.UI.Text Name;
        [UIFieldInit("Num")]
        public UnityEngine.UI.Text Num;
        [UIFieldInit("Bg")]
        public UnityEngine.UI.ContentSizeFitter Bg_ContentSizeFitter;
        [UIFieldInit("Bg")]
        public UnityEngine.UI.HorizontalLayoutGroup Bg_HorizontalLayoutGroup;
        [UIFieldInit("Bg")]
        public GameObject Bg_Image;



        public event Action OnSizeChanged;

        public void SetData(InfoMission data)
        {
            Name.text = string.Format(GameDocument.Instance.StrLib[data.Describ], data.MaxStep);
            Num.text = $"{data.Step.ColorByCon(data.Step >= data.MaxStep)}/{data.MaxStep}";
            Canvas.ForceUpdateCanvases();
            MissionItemRect.SetSizeWithCurrentAnchors(RectTransform.Axis.Vertical, (Bg_Image.transform as RectTransform).rect.height + 5);
            OnSizeChanged?.Invoke();
        }

        protected override void OnAwake()
        {
        }
    }
}
