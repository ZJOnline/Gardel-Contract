using UnityEngine;
using UnityEngine.UI;
using ETModel;
using ETHotfix.GameManager;
using ETHotfix.Proto;
using GameClass;
using System;

namespace ETHotfix
{
    public class AvatarController : UIControllerBase
    {
        [UIFieldInit("ClickRegion")]
        public Button ClickRegion;
        [UIFieldInit("AvatarBorder")]
        public Image BorderImage;
        [UIFieldInit("AvatarIcon")]
        public Image AvatarIcon;
        [UIFieldInit("AvatarIcon")]
        public CircleImageSetter CircleSetter;
        [UIFieldInit("RankInfo")]
        public Text RankInfo;

        public event Action OnClick;

        protected override void OnAwake()
        {
            ClickRegion.onClick.Add(OnClickController);
        }

        private void OnClickController()
        {
            OnClick?.Invoke();
        }

        public void SetData(string borderRes, string avatarRes)
        {
            if (string.IsNullOrEmpty(borderRes))
                BorderImage.gameObject.SetActive(false);
            else
            {
                BorderImage.gameObject.SetActive(true);
                BorderImage.SetSprite(borderRes);
            }

            if (string.IsNullOrEmpty(avatarRes))
                AvatarIcon.gameObject.SetActive(false);
            else
            {
                AvatarIcon.gameObject.SetActive(true);
                AvatarIcon.SetSprite(avatarRes);
                CircleSetter.RefreshCircleShader();
            }
        }

        public void SetSelfData()
        {
            SetData(GameDocument.Instance.PlayerManager.AvatarBorderId, GameDocument.Instance.PlayerManager.AvatarId, GameDocument.Instance.ArenaManager.PlayerRanking);
        }

        public void SetData(int borderId, int avatarId, int arenaRank)
        {
            string borderRes = null;
            string avatarRes = null;
            RankInfo.gameObject.SetActive(false);

            if (borderId <= 0) borderId = GameDocument.Instance.PlayerManager.DefaultBorderId;

            if (borderId > 0)
            {
                var conf = GameDocument.Instance.ExcelLoader.GetExcelData<Excel.HeadBorder>()["id"][borderId];

                if (conf != null && !string.IsNullOrEmpty(conf.showarenarankres) && arenaRank > 0)
                {
                    RankInfo.gameObject.SetActive(true);
                    borderRes = conf.showarenarankres;
                    RankInfo.text = arenaRank.ToString();
                }
                else
                {
                    borderRes = conf != null ? conf.borderres : null;
                }
            }
            if (avatarId > 0)
            {
                var conf = GameDocument.Instance.ExcelLoader.GetExcelData<Excel.Head>()["id"][avatarId];
                avatarRes = conf != null ? conf.icon : null;
            }

            SetData(borderRes, avatarRes);
        }

        public struct AvatarData
        {
            public int BorderId;
            public int AvatarId;
            public int RankIndex;
            public bool validData;

            public AvatarData(int borderId, int avatarId, int rankIndex)
            {
                BorderId = borderId;
                AvatarId = avatarId;
                RankIndex = rankIndex;
                validData = true;
            }
        }

        protected override void OnDispose()
        {
            OnClick = null;
        }

        public void ResumeGray()
        {
            if (CircleSetter.CircleMate == null) return;

            CircleSetter.CircleMate.DisableKeyword("_GRAY_ON");
        }

        public void SetGray()
        {
            if (CircleSetter.CircleMate == null) return;

            CircleSetter.CircleMate.EnableKeyword("_GRAY_ON");
        }
    }
}
