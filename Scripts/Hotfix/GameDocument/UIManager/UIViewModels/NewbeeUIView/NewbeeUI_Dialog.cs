using UnityEngine;
using UnityEngine.UI;
using ETModel;
using ETHotfix.GameManager;
using ETHotfix.Proto;
using GameClass;
using System;
using ETHotfix.UI;
using DG.Tweening;

namespace ETHotfix
{
    public partial class NewbeeUI_Dialog : UIControllerBase
    {
        [UIFieldInit("LeftGo")]
        public GameObject LeftGo;
        [UIFieldInit("RightGo")]
        public GameObject RightGo;
        [UIFieldInit("dialogueText")]
        public Text dialogueText;
        [UIFieldInit("LeftName")]
        public Text LeftName;
        [UIFieldInit("LeftRes")]
        public Image LeftRes;
        [UIFieldInit("RightName")]
        public Text RightName;
        [UIFieldInit("RightRes")]
        public Image RightRes;
        [UIFieldInit("Bg")]
        public Button Bg_Button;
        [UIFieldInit("Bg")]
        public Image Bg;
        [UIFieldInit("PopAnimation")]
        public DOTweenAnimation dotweenAnim;
        [UIFieldInit("LeftNameImage")]
        public CImage LeftNameImage;
        [UIFieldInit("RightNameImage")]
        public CImage RightNameImage_Image;
        [UIFieldInit("RightNameImage")]
        public Coffee.UIExtensions.UIFlip RightNameImage_UIFlip;
        [UIFieldInit("Skip")]
        public ButtonEx Skip_ButtonEx;
        [UIFieldInit("Skip")]
        public CImage Skip_Image;
        [UIFieldInit("Skip")]
        public UnityEngine.UI.HorizontalLayoutGroup Skip_HorizontalLayoutGroup;
        [UIFieldInit("ClosetPlotControll")]
        public ETHotfix.ClosetPlotControll ClosetPlotControll;

        private bool _isClick;

        public void PopUp()
        {
            dotweenAnim.DOPlay();
        }

        public async ETTask PopClose()
        {
            dotweenAnim.DOPlayBackwards();

            await 0.2f;
        }

        protected override void OnAwake()
        {
            Skip_ButtonEx.onClick.Add(() => { isSkip = true; _isClick = true; });

            ClosetPlotControll.ClickAction = () => 
            {
                isSkip = true; _isClick = true;
            };

        }

        protected override void OnShow()
        {
            GameDocument.Instance.NewbeeGuideManager.SetDialogShowStats(true);
        }

        protected override void OnHide()
        {
            GameDocument.Instance.NewbeeGuideManager.SetDialogShowStats(false);
        }

        protected override void OnDispose()
        {
            GameDocument.Instance.NewbeeGuideManager.SetDialogShowStats(false);
        }

        private AudioSource m_currentAS;
        bool isSkip;
        public async ETTask<bool> SetupDialog(string dialogContent, int audioId, bool left, string headRes, string name, float alpha)
        {
            isSkip = false;
            LeftGo.SetActive(left);
            RightGo.SetActive(!left);
            if (audioId != 0)
            {
                m_currentAS = AudioManager.PlaySound(audioId);
            }
            Bg.color = new Color(Bg.color.r, Bg.color.g, Bg.color.b, alpha);
            dialogueText.text = dialogContent;

            LeftRes.gameObject.SetActive(false);
            RightRes.gameObject.SetActive(false);
            if (left)
            {
                LeftName.text = name;
                if (!string.IsNullOrEmpty(headRes))
                {
                    var halfImage = headRes;
                    if (halfImage.Contains("zhujue"))
                    {
                        halfImage = GameDocument.Instance.PlayerManager.GetStringMasterRes(halfImage);
                        LeftName.text = GameDocument.Instance.PlayerManager.PlayerName;
                    }
                    LeftRes.SetSprite(halfImage, true);
                    LeftRes.SyncSpritePivot();
                    LeftRes.gameObject.SetActive(true);
                }
                else
                {
                    LeftRes.gameObject.SetActive(false);
                }
            }
            else
            {
                RightName.text = name;
                if (!string.IsNullOrEmpty(headRes))
                {
                    var halfImage = headRes;
                    if (halfImage.Contains("zhujue"))
                    {
                        halfImage = GameDocument.Instance.PlayerManager.GetStringMasterRes(halfImage);
                        RightName.text = GameDocument.Instance.PlayerManager.PlayerName;
                    }
                    RightRes.SetSprite(halfImage, true);
                    RightRes.SyncSpritePivot();
                    RightRes.gameObject.SetActive(true);
                }
                else
                {
                    RightRes.gameObject.SetActive(false);
                }
            }
            LeftNameImage.gameObject.SetActive(LeftRes.gameObject.activeSelf);
            RightNameImage_Image.gameObject.SetActive(RightRes.gameObject.activeSelf);
            _isClick = false;
            Bg_Button.onClick.AddOnce(() =>
            {
                _isClick = true;
            });
            await new WaitUntil(() => _isClick);

            if (m_currentAS != null && m_currentAS.isPlaying)
            {
                m_currentAS.Stop();
                m_currentAS = null;
            }
            return isSkip;
        }
    }
}
