
using ETHotfix.Proto;
using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using ETModel;
using ETHotfix.UI;
using UnityEngine.EventSystems;
using System.Linq;

namespace ETHotfix
{
    public class MainLinePlotTaskMissontem : UIControllerBase, ILoopListResizableItem<iMissInfoItem>, IHeedCallUI
    {

        [UIFieldInit("MissionItem")]
        public RectTransform MissionItemRect;
        [UIFieldInit("Text")]
        public UnityEngine.UI.Text Text;
        [UIFieldInit("BG")]
        public UnityEngine.UI.HorizontalLayoutGroup BG_HorizontalLayoutGroup;
        [UIFieldInit("BG")]
        public UnityEngine.UI.ContentSizeFitter BG_ContentSizeFitter;
        [UIFieldInit("Button")]
        public CImage Button_Image;
        [UIFieldInit("Button")]
        public ButtonEx Button_ButtonEx;
        [UIFieldInit("Number")]
        public UnityEngine.UI.Text Number;
        [UIFieldInit("TipText")]
        public GameClass.UI.LocalizationText TipText;


        public event Action OnSizeChanged;

        public iMissInfoItem iMissInfo;

        public HashSet<EnumHeedCallTypeFlag> CanHeedtype => new HashSet<EnumHeedCallTypeFlag>() { EnumHeedCallTypeFlag.MainLineKeyNodeMissionGo };

        public IPointerClickHandler InterableUI => Button_ButtonEx;

        private int index;
        public void SetData(iMissInfoItem data)
        {
            iMissInfo = data;
            Button_ButtonEx.interactable = data.MissionStatus != Proto.MissionStatusEnum.MseFinished;

            TipText.text = data.MissionStatus != Proto.MissionStatusEnum.MseFinished ? GameDocument.Instance.StrLib[171] : GameDocument.Instance.StrLib[534];

            var color = data.MissionStatus == Proto.MissionStatusEnum.MseFinished ? ByUseColor.Sufficient : ByUseColor.Insufficient;
            /// Text.text = string.Format(GameDocument.Instance.StrLib[data.Describ], data.MaxStep).ColoredByUse(color);
             Text.text = string.Format(GameDocument.Instance.StrLib[data.Describ], data.MaxStep);
            if (data.MissionStatus == Proto.MissionStatusEnum.MseFinished)
            {
                Number.text = $"{data.MaxStep}/{data.MaxStep}".ColoredByUse(ByUseColor.Sufficient);
            }
            else
            {
                ////当前keyNode之后的节点进度都为0，这里改为和当前keyNode的进度一致
                //var manager = GameDocument.Instance.MainLineManager;
                //var curKeyNodeStep = manager.GetKeyNodeMissionInfoByKeyNodeId(manager.CurKeyNodeId).FirstOrDefault((node) => { return !node.IsFinished && node.Step > 0; });
                //int step = 0;
                //if(curKeyNodeStep != null)
                //{
                //    step = curKeyNodeStep.Step > data.Setp ? curKeyNodeStep.Step : data.Setp;
                //}
                //else
                //{
                //    step = data.Setp;
                //}
                ////int step = curKeyNodeStep != null ? curKeyNodeStep.Step : data.Setp;
                //Number.text = $"{step.ColoredByUse(ByUseColor.Insufficient)}/{data.MaxStep}";
                //应该已服务器的内容为准
                Number.text = $"{data.Setp.ColoredByUse(ByUseColor.Insufficient)}/{data.MaxStep}";
               
            }
            Canvas.ForceUpdateCanvases();
            var bgrectTF = (BG_ContentSizeFitter.gameObject.transform as RectTransform);
            if (bgrectTF.rect.height<=30)
            {
                MissionItemRect.SetSizeWithCurrentAnchors(RectTransform.Axis.Vertical, 57);

            }
            else
            {
                MissionItemRect.SetSizeWithCurrentAnchors(RectTransform.Axis.Vertical, bgrectTF.rect.height + 15);
            }
            OnSizeChanged?.Invoke();
        }

        public void SetIndex(int iIndex)
        {
            index = iIndex;
        }

        protected override void OnAwake()
        {
            Button_ButtonEx.onClick.Add(() =>
            {
                if (iMissInfo.MissionTargetType == TargetTypeEnum.TtePassMianLineChapter||
                iMissInfo.MissionTargetType == TargetTypeEnum.TtePlayerLvReach||
                iMissInfo.MissionTargetType == TargetTypeEnum.TeeMainLineQuickOnHook)
                {
                    var view = GameDocument.Instance.UIManager.GetUIViewModel<MainLineView>();
                    if (view != null && view.UIState == EnumViewState.Shown)
                    {
                        var view2 = GameDocument.Instance.UIManager.GetUIViewModel<MainLinePlotTaskView>();
                        if (view2 != null && view2.UIState == EnumViewState.Shown)
                        {
                            view2.Hide();
                        }
                    }
                    else
                    {
                        GameDocument.Instance.MissionManager.MissionGo(iMissInfo.MissionTargetType, null);
                    }
                }
                else
                {

                    GameDocument.Instance.MissionManager.MissionGo(iMissInfo.MissionTargetType, null);
                }

            });
        }

        public bool CanHeedCall(EnumHeedCallTypeFlag heedCallType)
        {
            if (heedCallType == EnumHeedCallTypeFlag.MainLineKeyNodeMissionGo)
            {
                return index == 0;
            }
            return false;
        }
    }
}
