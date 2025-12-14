using GPCommon;
using System.Collections;
using System.Collections.Generic;
using System.Threading.Tasks;
using UnityEngine;
using UnityEngine.UI;
using GameClass;
using System;
using ETModel;

public class VersionCheckView : MonoBehaviour, IVersionFlowView
{
    public Button MsgBtn_OK;
    public Button MsgBtn_Cancel;
    public Text MsgText;
    public GameObject MsgBox;

    public GameObject ProgressNode;
    public Slider TotalProgress;
    public Text ProgressText;
    public Text ProgressTextRight;

    public Init InitObj;

    public Text BtnOK_Txt;
    public Text MsgTitle_Txt;
    public Text BtnCancel_Txt;

    public List<VersionFlowEnum_GameLanguage> keys;
    public List<string> values;

    private void Awake()
    {
        try
        {
            VersionTranslator.Stringtable = new Dictionary<VersionFlowEnum_GameLanguage, string>();
            for (int i = 0; i < keys.Count; i++)
            {
                VersionTranslator.Stringtable.Add(keys[i], values[i]);
            }

            VersionTranslator.GameLanguageSetting = InitObj.Config.Language;
        }
        catch (Exception ex)
        {
            Debug.LogError(ex);
        }

        MsgBox.SetActive(false);
        ProgressNode.SetActive(false);

        var lang = VersionTranslator.GetCurrentLanguage(VersionTranslator.GameLanguageSetting);
        switch (lang)
        {
            case EnumGameLanguage.English:
                BtnCancel_Txt.text = "Cancel";
                BtnOK_Txt.text = "OK";
                MsgTitle_Txt.text = "Update";
                break;
            case EnumGameLanguage.SChinese:
                BtnCancel_Txt.text = "取消";
                BtnOK_Txt.text = "确定";
                MsgTitle_Txt.text = "更新提示";
                break;
            case EnumGameLanguage.TChinese:
                BtnCancel_Txt.text = "取消";
                BtnOK_Txt.text = "確認";
                MsgTitle_Txt.text = "更新提醒";
                break;
        }
    }

    public async Task<bool> OnShowDialog(string info, bool showCancel)
    {
        MsgBox.SetActive(true);
        MsgBtn_Cancel.gameObject.SetActive(showCancel);
        MsgText.text = info;

        bool handled = false;
        bool confirm = false;
        MsgBtn_OK.onClick.AddListener(() =>
        {
            confirm = true;
            handled = true;
        });

        MsgBtn_Cancel.onClick.AddListener(() =>
        {
            handled = true;
        });

        while (!handled)
            await new WaitForEndOfFrame();

        MsgBtn_OK.onClick.RemoveAllListeners();
        MsgBtn_Cancel.onClick.RemoveAllListeners();
        MsgBox.gameObject.SetActive(false);

        return confirm;
    }

    public void SetProgress(float p)
    {
    }

    public void SetTextInfo(string info)
    {
        ProgressNode.SetActive(true);
        ProgressText.text = info;
    }

    public void SetTotalProgress(float p)
    {
        ProgressNode.SetActive(true);
        TotalProgress.value = p;
    }
}
