using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using ETHotfix;
using UnityEngine.UI;
using System;
using ETHotfix.GameManager;
using ETModel;
using UnityEngine.EventSystems;
using GameClass.UI;

namespace ETHotfix
{
    public class MailItem : UIControllerBase, ILoopListItem<Mail>
    {
        private int nameWidth = 220;

        [UIFieldInit("fujianImage")]
        public Image fujianImage;

        [UIFieldInit("MailImage")]
        public Image MailImage;

        [UIFieldInit("TitleText")]
        public Text TitleText;
        [UIFieldInit("SendText")]
        public Text SendText;
        [UIFieldInit("Send")]
        public Text Send;

        [UIFieldInit("NoSelect")]
        public Image NoSelect;

        [UIFieldInit("Select")]
        public Image ItemSelect;

        [UIFieldInit("ItemBtn")]
        public Button Button;
        public Action<MailItem> OnClickItem;
        public Mail mail;

        [UIFieldInit("comRedPoint")]
        public RedPoint comRedPoint;

        static readonly string color = "#ffddb9";
        static readonly string color2 = "#6D573F";
        static readonly string color4 = "#956838";
        protected override void OnAwake()
        {
            Button.onClick.Add(() => OnClickItem?.Invoke(this));
        }
        public void Select(Mail item)
        {
            var shouldSelect = mail == item;

            ItemSelect.gameObject.SetActive(shouldSelect);
            NoSelect.gameObject.SetActive(!shouldSelect);

            if (shouldSelect)
            {
      
                TitleText.SetStripLength(mail.Title.SetColorByForamt(color), nameWidth);
                //TitleText.text = mail.Title.SetColorByForamt(color);
                //SendText.text = mail.Sender.SetColorByForamt(color);
                //Send.text = GameDocument.Instance.StrLib[208].SetColorByForamt(color);
                Send.text = mail.CreateTime.ToString().SetColorByForamt(color);
            }
            else
            {
                var colorstr = color2;
                if (mail.mailStatus == Proto.MailStatusEnum.MseNoAttachmentUnread ||
                    mail.mailStatus == Proto.MailStatusEnum.MseAttachmentUnRead)
                {
                    colorstr = color4;
                }
                //TitleText.text = mail.Title.SetColorByForamt(colorstr);
                TitleText.SetStripLength(mail.Title.SetColorByForamt(colorstr), nameWidth);
                //SendText.text =mail.Sender.SetColorByForamt(colorstr);
                //Send.text =  GameDocument.Instance.StrLib[208].SetColorByForamt(colorstr);
                Send.text = mail.CreateTime.ToString().SetColorByForamt(colorstr);
            }


            if (shouldSelect)
            {
                OnClickItem?.Invoke(this);
            }
        }
        public void SetItemData(Mail oMail, int index)
        {
            this.mail = oMail;
            var colorstr = color2;
            if (mail.mailStatus == Proto.MailStatusEnum.MseNoAttachmentUnread ||
                mail.mailStatus == Proto.MailStatusEnum.MseAttachmentUnRead)
            {
                colorstr = color4;
            }
            //TitleText.text = mail.Title.SetColorByForamt(colorstr);
            TitleText.SetStripLength(mail.Title.SetColorByForamt(colorstr), nameWidth);
            //SendText.text = mail.Sender.SetColorByForamt(colorstr);
            // Send.text = GameDocument.Instance.StrLib[208].SetColorByForamt(colorstr);
            Send.text = mail.CreateTime.ToString().SetColorByForamt(colorstr);
            SetStatus();
        }

        public void SetData(Mail data)
        {
            this.mail = data;
            comRedPoint.SetPoint(RedTreeNodeName.MAILLIST_LEAF, data.mailIdx);
            var colorstr = color2;
            if (mail.mailStatus == Proto.MailStatusEnum.MseNoAttachmentUnread ||
                mail.mailStatus == Proto.MailStatusEnum.MseAttachmentUnRead)
            {
                colorstr = color4;
            }
            //TitleText.text = mail.Title.SetColorByForamt(colorstr);
            TitleText.SetStripLength(mail.Title.SetColorByForamt(colorstr), nameWidth);
            //SendText.text = mail.Sender.SetColorByForamt(colorstr);
            //Send.text = GameDocument.Instance.StrLib[208].SetColorByForamt(colorstr);
            Send.text = mail.CreateTime.ToString().SetColorByForamt(colorstr);
            SetStatus();
        }
        private void SetStatus()
        {
            switch (mail.mailStatus)
            {
                case Proto.MailStatusEnum.MseNoAttachmentUnread:
                    {
                        fujianImage.gameObject.SetActive(false);
                        MailImage.SetSprite(UISpriteLoader.Mail._youjian_icon_youjian1,true);
                    }
                    break;
                case Proto.MailStatusEnum.MseNoAttachmentRead:
                    {
                        fujianImage.gameObject.SetActive(false);
                        MailImage.SetSprite(UISpriteLoader.Mail._youjian_icon_youjian2,true);
                    }
                    break;
                case Proto.MailStatusEnum.MseAttachmentUnRead:
                    {
                        fujianImage.gameObject.SetActive(false);
                        MailImage.SetSprite(UISpriteLoader.Mail._yj_icon_fujian, true);
                    }
                    break;
                case Proto.MailStatusEnum.MseAttachmentReadUnclaimed:
                    {
                        fujianImage.gameObject.SetActive(false);
                        MailImage.SetSprite(UISpriteLoader.Mail._yj_icon_fujian2, true);
                    }
                    break;
                case Proto.MailStatusEnum.MseAttachmentReadClaimed:
                    {
                        fujianImage.gameObject.SetActive(false);
                        MailImage.SetSprite(UISpriteLoader.Mail._youjian_icon_youjian2, true);
                    }
                    break;
            }
        }
    }

}

