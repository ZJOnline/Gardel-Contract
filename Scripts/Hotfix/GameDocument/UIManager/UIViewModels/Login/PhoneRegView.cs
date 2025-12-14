using UnityEngine;
using UnityEngine.UI;
using ETModel;
using ETHotfix.GameManager;
using ETHotfix.Proto;
using GameClass;
using GPPlatform;
using System;
using GPCommon;

namespace ETHotfix
{
    [UIViewModel("PhoneRegView", EnumUIType.Window)]
    public partial class PhoneRegView : UIViewModelBase
    {
        private string code;
        private GPCommon.Timer timer;
        private DateTime getTime = DateTime.MinValue;
        private readonly int MaxSecond = 60;
        protected override void OnAwake()
        {

            GetCode_ButtonEx.onClick.Add(async () =>
            {
                var phone = Phone_InputField.text;
                if (CommonTools.CheckPhoneValid(phone))
                {
                    var verCode = await PlatformInterface.GetVercode(phone, GetVercode.EnumVercodeType.BindTelephone);
                    if (PlatformInterface.IsSuccess(verCode))
                    {
                        getTime = DateTime.Now;
                        GetCode_ButtonEx.interactable = false;
                        timer.TryKill();
                        TimerAction();
                        timer = GPCommon.Timer.Repeat(MaxSecond, 1, TimerAction,
                            TimerComp);
                    }
                    else
                    {
                        MessageBox.Invoke(verCode.RetDesc);
                    }
                }
                else
                {
                    MessageBox.Invoke(GameDocument.Instance.StrLib[5001001]);
                }
            });
            Btn_Reg_ButtonEx.onClick.Add(async () =>
            {
                var phone = Phone_InputField.text;

                if (CommonTools.CheckPhoneValid(phone))
                {
                    if (string.IsNullOrEmpty(Code_InputField.text))
                    {
                        MessageBox.Invoke(GameDocument.Instance.StrLib[5001008]);
                        return;
                    }
                    string Code = Code_InputField.text.Trim();
                    if (Code.Length <= 0)
                    {
                        MessageBox.Invoke(GameDocument.Instance.StrLib[5001008]);
                        Code_InputField.text = string.Empty;
                        return;
                    }
                    if (Pass1_InputField.text.Equals(Pass2_InputField.text))
                    {
                        var code = CommonTools.CheckPasswordValid(Pass1_InputField.text);
                        switch (code)
                        {
                            case 1:
                                {
                                    var verCode = await PlatformInterface.Register(phone, Pass1_InputField.text, Code, SDKManager.SourceId, SystemInfo.deviceName, SystemInfo.deviceUniqueIdentifier);
                                    if (PlatformInterface.IsSuccess(verCode))
                                    {
                                        if (!VersionManager.BuildConfig.AdType.IsNullOrEmpty())
                                            PlatformInterface.ReportRegister(VersionManager.BuildConfig.AdType, string.Empty);
                                        MessageBox.Invoke(GameDocument.Instance.StrLib[5002020], () =>
                                         {
                                             Hide();
                                         });
                                    }
                                    else
                                    {
                                        MessageBox.Invoke(verCode.RetDesc);
                                    }
                                }
                                break;
                            case 2: MessageBox.Invoke(GameDocument.Instance.StrLib[406]); break; //长度错误
                            case 3: MessageBox.Invoke(GameDocument.Instance.StrLib[407]); break; //包含特殊字符
                        }
                    }
                    else
                    {
                        MessageBox.Invoke(GameDocument.Instance.StrLib[5001014]);
                    }
                }
                else
                {
                    MessageBox.Invoke(GameDocument.Instance.StrLib[5001001]);
                }
            });

            Btn_Close.onClick.Add(Hide);
        }

        protected override void OnShow()
        {
            timer.TryKill();
            TimerComp();
            var remaining = (DateTime.Now - getTime).TotalSeconds;
            GetCode_ButtonEx.interactable = remaining >= 60;
            if (remaining < 60)
            {
                TimerAction();
                timer = GPCommon.Timer.Repeat((int)(MaxSecond - remaining), 1, TimerAction,
                 TimerComp);
            }
            Phone_InputField.text = string.Empty;
            Code_InputField.text = string.Empty;
            Pass1_InputField.text = string.Empty;
            Pass2_InputField.text = string.Empty;
        }

        private void TimerAction()
        {
            CdText.text = $"{(int)(MaxSecond - (DateTime.Now - getTime).TotalSeconds)}S";
            CdText.gameObject.SetActive(true);
            Text.gameObject.SetActive(false);
        }
        private void TimerComp()
        {
            GetCode_ButtonEx.interactable = true;
            Text.gameObject.SetActive(true);
            CdText.gameObject.SetActive(false);
        }

        protected override void OnHide()
        {
            timer.TryKill();
        }

    }
}
