using ETHotfix.Proto;
using ETModel;
using Excel;
using ExcelModelBase;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
namespace ETHotfix.GameManager
{
    public class Mail
    {
        public string mailIdx { get; private set; }
        public int mailBodyId { get; private set; }
        public string mailBodyStr { get; private set; }
        public List<Reward> rewards { get; set; }
        public MailStatusEnum mailStatus { get; set; }
        public DateTime CreateTime { get; private set; }
        public DateTime ExpireTime { get; private set; }

        public string Content { get; private set; }
        public string Title { get; private set; }
        public string Sender { get; private set; }


        public Mail(MailInfo info)
        {
            //if (info.MailTemple != 0)   //邮件正文是否为模板，是模板读mailBodyId，不是读mailBodyStr
            //{
            //    //Content = GameDocument.Instance.StrLib[mailTemplates.body_tipsid];
            //    ////mailBodyId = info.MailBodyId;
            //    //Sender = mailTemplates.sender;
            //    //Title = GameDocument.Instance.StrLib[mailTemplates.title_tipids];
            //}
            //else
            {
                Content = info.MailBodyStr;
                Sender = info.Sender;
                Title = info.MailTitleStr;
            }
            mailIdx = info.MailIdx;
            mailStatus = info.MailStatus;
            CreateTime = CommonTools.TimestampToServerZoneDateTime(info.CreateTime);
            ExpireTime = CommonTools.TimestampToServerZoneDateTime(info.ExpireTime);
            rewards = info.Rewards.ToList();
        }
    }
    
    public class MailManager : GameDocManagerBase
    {

        public delegate void OnMailUpdateHandle(List<Mail> list);
        public event OnMailUpdateHandle OnMailUpdate;
        public event Action<Mail> MailItemUpdate;

        public List<Mail> mails;
        public MultiKeyDictionary<MailTemplateConfig> mailTemplateConfigs;
        protected override void OnInit()
        {
            mails = new List<Mail>();
            mailTemplateConfigs = GameDoc.ExcelLoader.GetExcelData<MailTemplateConfig>();
        }

        public override void Reset()
        {
            mails.Clear();
        }

        /// <summary>
        /// 请求邮件
        /// </summary>
        public async ETTask OpenMailView()
        {
            var response = await MessageSendHelper.CsClaimmailboxinfo(new CS_ClaimMailBoxInfo());
            if (response.RetCode.RetCode_ == RetCodeEnum.RceSuccess)
            {
                if (null != response)
                {
                    foreach (var item in response.Mails)
                    {
                        var mail = mails.FirstOrDefault(s => s.mailIdx == item.MailIdx);
                        if (mail == null)
                        {
                            mail = new Mail(item);
                            mails.Add(mail);
                        }
                        MailItemUpdate?.Invoke(mail);
                    }
                }
                OnMailUpdate?.Invoke(mails);
            }
            else
            {
                TipsView.ShowTipsView(response.RetCode.RetCode_, response.RetCode.Params);
            }
        }

        /// <summary>
        /// 读邮件
        /// </summary>
        /// <param name="smailIdx"></param>
        public async void ReadMail(Mail mail)
        {
            var response = await MessageSendHelper.CsReadmail(new CS_ReadMail() { MailIdx = mail.mailIdx });
            if (response.RetCode.RetCode_ == RetCodeEnum.RceSuccess)
            {
                foreach (var item in mails)
                {
                    if (item.mailIdx == mail.mailIdx)
                    {
                        item.mailStatus = response.NewStatus;
                        break;
                    }
                }
                OnMailUpdate?.Invoke(mails);
                MailItemUpdate?.Invoke(mail);
            }
            else
            {
                TipsView.ShowTipsView(response.RetCode.RetCode_, response.RetCode.Params);
            }
        }

        /// <summary>
        /// 领取一个附件
        /// </summary>
        /// <param name="mailIdx"></param>
        public async void AttachmentMail(Mail mail)
        {
            var response = await MessageSendHelper.CsClaimattachment(new CS_ClaimAttachment() { MailIdx = mail.mailIdx });
            if (response.RetCode.RetCode_ == RetCodeEnum.RceSuccess)
            {
                foreach (var item in mails)
                {
                    if (item.mailIdx == mail.mailIdx)
                    {
                        item.mailStatus = response.ChangeState.MailStatus;
                        if (response.ChangeState.RemainReward != null)
                        {
                            item.rewards = response.ChangeState.RemainReward.ToList();
                        }
                        break;
                    }
                }
                OnMailUpdate?.Invoke(mails);
                MailItemUpdate?.Invoke(mail);
            }
            else
            {
                TipsView.ShowTipsView(response.RetCode.RetCode_, response.RetCode.Params);
            }
        }

        /// <summary>
        /// 领取所有附件
        /// </summary>
        public async void AllAttachmentMail()
        {
            var response = await MessageSendHelper.CsClaimallattachmentmail(new CS_ClaimAllAttachmentMail());
            if (response.RetCode.RetCode_ == RetCodeEnum.RceSuccess)
            {
                foreach (var changeone in response.ChangeStatus)
                {
                    foreach (var item in mails)
                    {
                        if (item.mailIdx == changeone.MailIdx)
                        {
                            item.mailStatus = changeone.MailStatus;
                            item.rewards = changeone.RemainReward.ToList();
                            MailItemUpdate?.Invoke(item);
                            break;
                        }
                    }
                }

                OnMailUpdate?.Invoke(mails);

            }
            else
            {
                TipsView.ShowTipsView(response.RetCode.RetCode_, response.RetCode.Params);
            }
        }

        public async void DeleteMail(Mail mail)
        {
            var response = await MessageSendHelper.CsDeletemail(new CS_DeleteMail() { MailIdx = mail.mailIdx });
            if (response.RetCode.RetCode_ == RetCodeEnum.RceSuccess)
            {
                List<Mail> deletMail = new List<Mail>();
                foreach (var itemMail in mails)
                {
                    if (itemMail.mailIdx.Equals(mail.mailIdx))
                    {
                        deletMail.Add(itemMail);
                    }
                }
                foreach (var item in deletMail)
                {
                    mails.Remove(item);
                    MailItemUpdate?.Invoke(item);
                }
                OnMailUpdate?.Invoke(mails);

            }
            else
            {
                TipsView.ShowTipsView(response.RetCode.RetCode_, response.RetCode.Params);
            }
        }

        public async void DeleteReadMail()
        {
            var response = await MessageSendHelper.CsDeleteallreadmail(new CS_DeleteAllReadMail() { });
            if (response.RetCode.RetCode_ == RetCodeEnum.RceSuccess)
            {
                List<Mail> deletMail = new List<Mail>();
                foreach (var item in response.SuccessDelete)
                {
                    foreach (var itemMail in mails)
                    {
                        if (itemMail.mailIdx.Equals(item))
                        {
                            deletMail.Add(itemMail);
                            break;
                        }
                    }
                }
                foreach (var item in deletMail)
                {
                    mails.Remove(item);
                }
                OnMailUpdate?.Invoke(mails);
            }
            else
            {
                TipsView.ShowTipsView(response.RetCode.RetCode_, response.RetCode.Params);
            }
        }

        [MessageHandler(MessageId.SC_AddNewMail)]
        private void AddMail(SC_AddNewMail response)
        {
            if (null != response)
            {
                foreach (var item in response.Mailinfo)
                {
                    var mail = mails.FirstOrDefault(s => s.mailIdx == item.MailIdx);
                    if (mail == null)
                    {
                        mail = new Mail(item);
                        mails.Add(mail);
                        MailItemUpdate?.Invoke(mail);
                    }
                }
            }

            OnMailUpdate?.Invoke(mails);
        }


        [MessageHandler(MessageId.SC_MailRemove)]
        private void MailRemove(SC_MailRemove response)
        {
            if (null != response)
            {
                var mail = mails.FirstOrDefault(s => s.mailIdx == response.MailId);
                if (mail != null)
                {
                    mails.Remove(mail);
                }
            }
            OnMailUpdate?.Invoke(mails);
        }
    }
}

