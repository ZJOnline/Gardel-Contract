using UnityEngine;
using UnityEngine.UI;
using ETModel;
using ETHotfix.GameManager;
using ETHotfix.Proto;
using GameClass;
using DG.Tweening;
using DG.Tweening.Core;
using DG.Tweening.Plugins.Options;

namespace ETHotfix
{
    public class TheWarMissionController : UIControllerBase
    {
        [UIFieldInit("CommItem")]
        public SimpleUIBehaviour CommItem_SimpleUIBehaviour;
        [UIFieldInit("Desc")]
        public UnityEngine.UI.Text Desc;
        [UIFieldInit("Btn_Receive_Effect")]
        public UnityEngine.UI.Image Btn_Receive_Effect_Image;
        [UIFieldInit("Btn_Receive_Effect")]
        public ButtonEx Btn_Receive_Effect_ButtonEx;
        [UIFieldInit("TaskSuo")]
        public UnityEngine.UI.Image TaskSuo_Image;
        [UIFieldInit("TaskSuo")]
        public ButtonEx TaskSuo_ButtonEx;
        [UIFieldInit("TaskArrow")]
        public UnityEngine.UI.Image TaskArrow;
        [UIFieldInit("Bg")]
        public UnityEngine.UI.Image Bg;
        [UIFieldInit("Btn_BlueSmall")]
        public UnityEngine.UI.Image Btn_BlueSmall_Image;
        [UIFieldInit("Btn_BlueSmall")]
        public ButtonEx Btn_BlueSmall_ButtonEx;
        [UIFieldInit("TipsText")]
        public GameClass.UI.LocalizationText TipsText;

        [UIFieldInit("grid")]
        public ETHotfix.UIControlPool grid;


        private Tweener MainLinedoMove;
        private TweenerCore<float, float, FloatOptions> doMoveBtn;
        private TweenerCore<Vector3, Vector3, VectorOptions> doMainTaskRotatoin;

        public bool isMainLineShow = true;
        public float MainLinePosX = 0;
        public Vector3 EndRotatoin = Vector3.zero;
        protected override void OnAwake()
        {
            TaskSuo_ButtonEx.onClick.Add(() =>
            {
                var rect = Bg.rectTransform;
                if (isMainLineShow)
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
                        MainLinePosX = -(rect).rect.width;
                        isMainLineShow = false;
                        EndRotatoin = new Vector3(0, 0, 180);
                    });
                    doMainTaskRotatoin?.Kill();
                    doMainTaskRotatoin = ILDotween.To(
                    () => Vector3.zero,
                    (value) =>
                    {
                        vector = value;
                        TaskArrow.transform.SetRotatoin(value.x, value.y, value.z);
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
                        MainLinePosX = 0;
                        isMainLineShow = true;
                        EndRotatoin = Vector3.zero;
                    });
                    doMainTaskRotatoin?.Kill();
                    doMainTaskRotatoin = ILDotween.To(
                   () => new Vector3(0, 0, 180),
                    (value) =>
                    {
                        vector = value;
                        TaskArrow.transform.SetRotatoin(value.x, value.y, value.z);
                    },
                    Vector3.zero,
                    0.2f
                    );
                }

            });

            Btn_Receive_Effect_ButtonEx.onClick.Add(() =>
            {
                GameDocument.Instance.TheWarManager.TheWarMissionCtrl.ClaimTheWarMissionReward();
            });
        }
        Vector3 vector = new Vector3(0, 0, -180);
        protected override void OnShow()
        {
            if (GameDocument.Instance.TheWarManager.TheWarMissionCtrl == null) return;

            GameDocument.Instance.TheWarManager.TheWarMissionCtrl.OnTheWarMissionUpdate += TheWarMissionCtrl_OnTheWarMissionUpdate;
            TheWarMissionCtrl_OnTheWarMissionUpdate();
        }

        protected override void OnHide()
        {
            if (GameDocument.Instance.TheWarManager.TheWarMissionCtrl == null) return;
            GameDocument.Instance.TheWarManager.TheWarMissionCtrl.OnTheWarMissionUpdate -= TheWarMissionCtrl_OnTheWarMissionUpdate;
        }

        private void TheWarMissionCtrl_OnTheWarMissionUpdate()
        {
            gameObject.SetActive(GameDocument.Instance.TheWarManager.TheWarMissionCtrl.CurMissionDetails != null);

            if (GameDocument.Instance.TheWarManager.TheWarMissionCtrl.CurMissionDetails != null)
            {
                //只有最后一个任务完成后才是领取并完成
                Bg.gameObject.SetActive(GameDocument.Instance.TheWarManager.TheWarMissionCtrl.CurMissionDetails.Status != MissionStatusEnum.MseFinishedAndClaim);
                var missionDetails = GameDocument.Instance.TheWarManager.TheWarMissionCtrl.CurMissionDetails;
                var Numtips = $"{missionDetails.Progress.ColorByCon(missionDetails.Progress == missionDetails.MissionConfig.targetcount)}/{missionDetails.MissionConfig.targetcount}";
                Desc.text = string.Format(GameDocument.Instance.StrLib[missionDetails.MissionConfig.missiondesc], Numtips);
                grid.UpdateList<RewardView,CommItem>(missionDetails.RewardViews);
                Btn_Receive_Effect_ButtonEx.gameObject.SetActive(missionDetails.Status == MissionStatusEnum.MseFinished);


                Btn_BlueSmall_ButtonEx.gameObject.SetActive(missionDetails.Status == MissionStatusEnum.MseUnFinished ||
                    missionDetails.Status == MissionStatusEnum.MseFinishedAndClaim);
                TipsText.text = missionDetails.Status == MissionStatusEnum.MseUnFinished ? GameDocument.Instance.StrLib[1617] : GameDocument.Instance.StrLib[72];

            }
        }
    }
}
