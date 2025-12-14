using UnityEngine;
using UnityEngine.UI;
using ETModel;
using ETHotfix.GameManager;
using ETHotfix.Proto;
using GameClass;
using Excel;
using System.Collections.Generic;

namespace ETHotfix
{
    public class CrossArenaTaskItem : UIControllerBase, ILoopListItem<TargetMission>
    {
        [UIFieldInit("CommItems")]
        public List<ETHotfix.CommItem> CommItems;
        [UIFieldInit("TextDesc")]
        public GameClass.UI.LocalizationTextEx TextDesc;
        [UIFieldInit("ImageProgress")]
        public CImage ImageProgress;
        [UIFieldInit("ButtonGo")]
        public CImage ButtonGo_Image;
        [UIFieldInit("ButtonGo")]
        public ButtonEx ButtonGo_ButtonEx;
        [UIFieldInit("ButtonGet")]
        public CImage ButtonGet_Image;
        [UIFieldInit("ButtonGet")]
        public ButtonEx ButtonGet_ButtonEx;
        [UIFieldInit("TextAlreadyGet")]
        public GameClass.UI.LocalizationTextEx TextAlreadyGet;

        public TargetMission data { get; private set; }
        Mission config;

        private float progressMax = 0;

        protected override void OnAwake()
        {
            progressMax = ImageProgress.rectTransform.rect.width;
            ButtonGo_ButtonEx.onClick.Add(() =>
            {
                GameDocument.Instance.MissionManager.MissionGo((TargetTypeEnum)config?.missiontype, ()=>
                {
                    var view = GameDocument.Instance.UIManager.GetUIViewModel<CrossArenaTaskView>();
                    if (view != null)
                    {
                        view.Hide();
                    }
                });
            });
            ButtonGet_ButtonEx.onClick.Add(async () =>
            {
                _ = await GameDocument.Instance.CrossArenaTaskManager.Send_CS_CrossArenaMissionReward(data.CfgId);
            });
        }

        protected override void OnShow()
        {

        }

        public void SetData(TargetMission _data)
        {
            data = _data;
            config = GameDocument.Instance.ExcelLoader.GetExcelData<Mission>()["id"][data.CfgId];
            List<RewardView> rvlist = GameDocument.Instance.CrossArenaTaskManager.GetAwards(data.CfgId, GameDocument.Instance.ContestArenaManager.CrossArenaInfo.SceneId);
            var sceneconfig = GameDocument.Instance.ExcelLoader.GetExcelData<CrossArenaScene>()["id"][GameDocument.Instance.ContestArenaManager.CrossArenaInfo.SceneId];
            if(sceneconfig != null)
            {
                var scenerv = new RewardView(sceneconfig.awardgrade);
                foreach (var rv in rvlist)
                {
                    if (scenerv != null && rv.Id == scenerv.Id)
                    {
                        rv.Num = rv.Num * sceneconfig.taskgraderate / 10000;
                    }
                }
            }
            for (int i = 0; i < CommItems.Count; i++)
            {
                if (i < rvlist.Count)
                {
                    CommItems[i].gameObject.SetActive(true);
                    CommItems[i].SetData(rvlist[i]);
                }
                else
                {
                    CommItems[i].gameObject.SetActive(false);
                }
            }
            TextDesc.text = GameDocument.Instance.StrLib[config.missiondesc];
            ImageProgress.rectTransform.sizeDelta = new Vector2(progressMax * data.Progress / config.targetcount, ImageProgress.rectTransform.rect.height);
            ButtonGo_ButtonEx.gameObject.SetActive(data.Status == MissionStatusEnum.MseUnFinished);
            ButtonGet_ButtonEx.gameObject.SetActive(data.Status == MissionStatusEnum.MseFinished);
            TextAlreadyGet.gameObject.SetActive(data.Status == MissionStatusEnum.MseFinishedAndClaim);
        }
    }
}
