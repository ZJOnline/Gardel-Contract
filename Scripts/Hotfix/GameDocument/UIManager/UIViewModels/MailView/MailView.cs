using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using ETModel;
using GameClass;
using ETHotfix.GameManager;
using SuperScrollView;
using System;
using ETHotfix.Proto;
using System.Linq;

namespace ETHotfix
{
    [UIViewModel("MailView", EnumUIType.Window)]

    public partial class MailView : UIViewModelBase
    {
        private List<Mail> mails;
        private MailManager manager;

        private Mail _selectedMail;
        private MailItem _preSelectMailItemView;

        private List<CommItem> commItems;
        private Mail SelectedMail
        {
            set
            {
                _selectedMail = value;
                SelectMail(_selectedMail);
            }
            get { return _selectedMail; }
        }
        protected override void OnAwake()
        {
            mails = new List<Mail>();
            commItems = new List<CommItem>();
            Close.onClick.Add(() => Hide());

            //ScrollView_LoopListView.InitListView(0, OnGetItemByIndex);

            DeleReadAll_ButtonEx.onClick.Add(() => GameDocument.Instance.MailManager.DeleteReadMail());
            OneReviceAll.onClick.Add(() => GameDocument.Instance.MailManager.AllAttachmentMail());


            DeleOne_ButtonEx.onClick.Add(() =>
            {
                if (SelectedMail != null)
                {
                    GameDocument.Instance.MailManager.DeleteMail(SelectedMail);
                }
            });
            ReviceOne.onClick.Add(() =>
            {
                if (SelectedMail != null)
                {
                    GameDocument.Instance.MailManager.AttachmentMail(SelectedMail);
                }
            });
        }

        public void SelectMail(Mail mail)
        {
            Right.gameObject.SetActive(true);
            NoSelectedItemTip.gameObject.SetActive(false);
            if (SelectedMail != null && SelectedMail.mailStatus == Proto.MailStatusEnum.MseAttachmentUnRead ||
                SelectedMail != null && SelectedMail.mailStatus == Proto.MailStatusEnum.MseNoAttachmentUnread)
            {
                GameDocument.Instance.MailManager.ReadMail(SelectedMail);
            }
            foreach (var item in commItems)
            {
                item.Dispose();
            }
            commItems.Clear();
            if (mail != null)
            {
                MailTitle.text = mail.Title;
                MailTime.text = mail.CreateTime.ToString();
                MailContent_Text.text = mail.Content;
                //MailSend.text = mail.Sender;
            }
            else
            {
                MailTitle.text = string.Empty;
                MailTime.text = string.Empty;
                MailContent_Text.text = string.Empty;
                // MailSend.text = string.Empty;
            }
            if (SelectedMail != null)
            {
                attachment.gameObject.SetActive(SelectedMail.rewards.Count > 0);
                List<RewardView> rewardViews = new List<RewardView>();
                foreach (var item in SelectedMail.rewards)
                {
                    rewardViews.Add(new RewardView(item));
                }
                attachmentScrollView_LoopListView.UpdateList<RewardView, RewardViewItem>(this, rewardViews, (item) =>
                {
                    if (SelectedMail.mailStatus == Proto.MailStatusEnum.MseAttachmentReadClaimed)
                    {
                        item.Itembg.SetUIGray();
                    }
                });
                ReviceOne.gameObject.SetActive(SelectedMail.mailStatus == Proto.MailStatusEnum.MseAttachmentReadUnclaimed);
                DeleOne_ButtonEx.gameObject.SetActive(SelectedMail.mailStatus == Proto.MailStatusEnum.MseAttachmentReadClaimed ||
                   SelectedMail.mailStatus == Proto.MailStatusEnum.MseNoAttachmentRead);
            }
        }

        protected override async void OnShow()
        {
            GameDocument.Instance.MailManager.OnMailUpdate += Manager_OnMailUpdate;
            mails = GameDocument.Instance.MailManager.mails;
            NoMail_NoItemTip.gameObject.SetActive(mails.Count == 0);
            Left.gameObject.SetActive(mails.Count != 0);
            Right.gameObject.SetActive(mails.Count != 0);
            NoSelectedItemTip.gameObject.SetActive(false);
            //Right.gameObject.SetActive(mails.Count != 0);

            Manager_OnMailUpdate(mails);
        }
        protected override void OnHide()
        {
            GameDocument.Instance.MailManager.OnMailUpdate -= Manager_OnMailUpdate;
        }
        private void Manager_OnMailUpdate(List<Mail> list)
        {
            mails = list.OrderByDescending(s => s.CreateTime).ToList();
            Left.gameObject.SetActive(mails.Count != 0);
            Right.gameObject.SetActive(mails.Count != 0);
            NoMail_NoItemTip.gameObject.SetActive(mails.Count == 0);
            if (SelectedMail == null)
            {
                // SelectedMail = mails.Count > 0 ? mails[0] : null;
                Right.gameObject.SetActive(false);
                NoSelectedItemTip.gameObject.SetActive(GameDocument.Instance.MailManager.mails.Count > 0);

            }
            else
            {

                if (!mails.Contains(SelectedMail))
                {
                    // SelectedMail = mails.Count > 0 ? mails[0] : null;
                    Right.gameObject.SetActive(false);
                    NoSelectedItemTip.gameObject.SetActive(GameDocument.Instance.MailManager.mails.Count > 0);
                }
                else
                {
                    Right.gameObject.SetActive(true);
                    NoSelectedItemTip.gameObject.SetActive(false);
                    SelectMail(SelectedMail);
                }
            }
            ScrollView_LoopListView.UpdateList<Mail, MailItem>(this, mails, (item) =>
             {
                 item.OnClickItem = OnClickItemMail;
                 item.Select(_selectedMail);
             });
            Tips_LocalizationText.text = string.Format(GameDocument.Instance.StrLib[203], mails.Count, GameDocument.Instance.GameConfig.maxmailboxcapacity);
            // SelectMail(SelectedMail);
            var count = mails.Where(s => s.mailStatus == MailStatusEnum.MseAttachmentReadUnclaimed || s.mailStatus == MailStatusEnum.MseAttachmentUnRead);
            OneReviceAll.gameObject.SetActive(count.Count() > 0);
        }

        private LoopListViewItem OnGetItemByIndex(LoopListView listView, int index)
        {
            if (index < 0 || index >= mails.Count)
            {
                return null;
            }
            LoopListViewItem item = listView.NewListViewItem("Item");
            MailItem itemScript = item.gameObject.GetController<MailItem>(this);
            if (item.IsInitHandlerCalled == false)
            {
                item.IsInitHandlerCalled = true;

            }
            itemScript.SetItemData(mails[index], index);
            itemScript.OnClickItem = OnClickItemMail;
            itemScript.Select(_selectedMail);
            return item;
        }

        private void OnClickItemMail(MailItem item)
        {
            if (SelectedMail == null)
            {
                SelectedMail = item.mail;
                item.Select(SelectedMail);
            }
            if (_preSelectMailItemView != null && SelectedMail != item.mail)
            {
                SelectedMail = item.mail;
                _preSelectMailItemView.Select(SelectedMail);
                item.Select(SelectedMail);
            }
            _preSelectMailItemView = item;
        }
    }
}
