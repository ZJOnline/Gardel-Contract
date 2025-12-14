using ETHotfix;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using ETModel;
using ETHotfix.GameManager;
using DG.Tweening;
using DG.Tweening.Plugins.Options;
using DG.Tweening.Core;
using GameClass;
using Excel;
using System.Linq;
using ETHotfix.UI;
using UnityEngine.EventSystems;

namespace ETHotfix
{
    public class MainLineTask : UIControllerBase, IHeedCallUI
    {
        [UIFieldInit("MainLineTask")]
        public UnityEngine.UI.Image MainLineTask_Image;
        [UIFieldInit("MainLineTask")]
        public ButtonEx MainLineTask_ButtonEx;
        [UIFieldInit("MainLineTaskSuo")]
        public UnityEngine.UI.Image MainLineTaskSuo_Image;
        [UIFieldInit("MainLineTaskSuo")]
        public ButtonEx MainLineTaskSuo_ButtonEx;
        [UIFieldInit("MainLineTaskArrow")]
        public UnityEngine.UI.Image MainLineTaskArrow;
        [UIFieldInit("title")]
        public UnityEngine.UI.Text title;
        [UIFieldInit("descTitle")]
        public UnityEngine.UI.Text descTitle;
        private Tweener MainLinedoMove;
        private TweenerCore<float, float, FloatOptions> doMoveBtn;
        private TweenerCore<Vector3, Vector3, VectorOptions> doMainTaskRotatoin;

        protected override void OnAwake()
        {
            MainLineTaskSuo_ButtonEx.onClick.Add(() =>
            {
                var rect = MainLineTask_ButtonEx.transform as RectTransform;
                if (PlayerManager.isMainLineShow)
                {
                    doMoveBtn?.Kill();
                    doMoveBtn = ILDotween.To(
                     () => rect.anchoredPosition.x,
                     (value) =>
                     {
                         rect.anchoredPosition = new Vector3(value, rect.anchoredPosition.y, 0);
                     },
                     -(rect).rect.width,
                     0.2f
                     );
                    doMoveBtn.OnCompleteEx(() =>
                    {
                        PlayerManager.MainLinePosX = -(rect).rect.width;
                        PlayerManager.isMainLineShow = false;
                        PlayerManager.EndRotatoin = new Vector3(0, 0, 180);
                    });
                    doMainTaskRotatoin?.Kill();
                    doMainTaskRotatoin = ILDotween.To(
                    () => Vector3.zero,
                    (value) =>
                    {
                        vector = value;
                        MainLineTaskArrow.transform.SetRotatoin(value.x, value.y, value.z);
                    },
                    new Vector3(0, 0, 180),
                    0.2f
                    );

                }
                else
                {
                    doMoveBtn?.Kill();
                    doMoveBtn = ILDotween.To(
                     () => rect.anchoredPosition.x,
                     (value) =>
                     {
                         rect.anchoredPosition = new Vector3(value, rect.anchoredPosition.y, 0);
                     },
                     0,
                     0.2f
                     );
                    doMoveBtn.OnCompleteEx(() =>
                    {
                        PlayerManager.MainLinePosX = 0;
                        PlayerManager.isMainLineShow = true;
                        PlayerManager.EndRotatoin = Vector3.zero;
                    });
                    doMainTaskRotatoin?.Kill();
                    doMainTaskRotatoin = ILDotween.To(
                   () => new Vector3(0, 0, 180),
                    (value) =>
                    {
                        vector = value;
                        MainLineTaskArrow.transform.SetRotatoin(value.x, value.y, value.z);
                    },
                    Vector3.zero,
                    0.2f
                    );
                }

            });
            MainLineTask_ButtonEx.onClick.Add(() =>
            {
                GameDocument.Instance.UIManager.ShowUI<MainLinePlotTaskView>().SetData
             (GameDocument.Instance.MainLineManager.CurChapterId, GameDocument.Instance.MainLineManager.CurKeyNodeId);
            });
        }
        Vector3 vector = new Vector3(0, 0, -180);

        public IPointerClickHandler InterableUI => MainLineTask_ButtonEx;

        public HashSet<EnumHeedCallTypeFlag> CanHeedtype =>new HashSet<EnumHeedCallTypeFlag>() { EnumHeedCallTypeFlag.MainLineKeyNodeMissionView };

        protected override void OnShow()
        {
            GameDocument.Instance.MainLineManager.KeyNodeMissonUpdate += MainLineManager_OnKeyNodeMissonUpdate;
            var btnRect = MainLineTask_ButtonEx.transform as RectTransform;
            btnRect.anchoredPosition = new Vector2(PlayerManager.MainLinePosX, btnRect.anchoredPosition.y);
            MainLineTaskArrow.transform.SetRotatoin(PlayerManager.EndRotatoin.x, PlayerManager.EndRotatoin.y, PlayerManager.EndRotatoin.z);
            MainLineManager_OnKeyNodeMissonUpdate();
        }

        private void MainLineManager_OnKeyNodeMissonUpdate()
        {
            KeyNodeConfig CurKeyNodeConfig = GameDocument.Instance.MainLineManager.GetKeyNodeConfigById(GameDocument.Instance.MainLineManager.CurKeyNodeId);
            if (CurKeyNodeConfig != null)
            {
                var configMission = GameDocument.Instance.MainLineManager.GetConfigByMainLineMissionId(CurKeyNodeConfig.mainlinemissionid);
                var nodeConfig = GameDocument.Instance.MainLineManager.GetConfigByNodePointId(CurKeyNodeConfig.mainlinenodeid);
                var nodeTile = $"{(configMission != null ? GameDocument.Instance.StrLib[configMission.title] : string.Empty)}  {(nodeConfig != null ? GameDocument.Instance.StrLib[nodeConfig.showname] : string.Empty).SetColorByForamt("#FFE5D5")}";
                title.text = nodeTile;
            }
            var missionInfos = GameDocument.Instance.MainLineManager.GetKeyNodeMissionInfoByKeyNodeId(GameDocument.Instance.MainLineManager.CurKeyNodeId);

            bool isComplete = true;
            for (int i = 0; i < missionInfos.Count; i++)
            {
                if (missionInfos[i].MissionStatus == Proto.MissionStatusEnum.MseUnFinished)
                {
                    var str= string.Format(GameDocument.Instance.StrLib[missionInfos[i].Describ], missionInfos[i].MaxStep);
                    descTitle.text = $"{str} {missionInfos[i].Step.ColoredByUse(ByUseColor.Insufficient)}/{missionInfos[i].MaxStep}";
                    isComplete = false;
                    break;
                }
            }
            if (isComplete)
            {
                if (missionInfos.Count>0)
                {
                    var str = string.Format(GameDocument.Instance.StrLib[missionInfos[missionInfos.Count - 1].Describ], missionInfos[missionInfos.Count - 1].MaxStep);
                    descTitle.text = $"{str} {missionInfos[missionInfos.Count - 1].Step.ColoredByUse(ByUseColor.Sufficient)}/{missionInfos[missionInfos.Count - 1].MaxStep}";

                }
                else
                {
                    descTitle.text = string.Empty;
                }
            }
        }
        protected override void OnHide()
        {
            GameDocument.Instance.MainLineManager.KeyNodeMissonUpdate -= MainLineManager_OnKeyNodeMissonUpdate;

        }

        public bool CanHeedCall(EnumHeedCallTypeFlag heedCallType)
        {
            return CanHeedtype.Contains(heedCallType);
        }
    }

}

