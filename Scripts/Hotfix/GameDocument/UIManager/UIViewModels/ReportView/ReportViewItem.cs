using UnityEngine;
using UnityEngine.UI;
using ETModel;
using ETHotfix.GameManager;
using ETHotfix.Proto;
using GameClass;

namespace ETHotfix
{
    public class ReportViewItem : UIControllerBase
    {
        [UIFieldInit("Toggle")]
        public UnityEngine.UI.Toggle Toggle_Toggle;
        [UIFieldInit("Toggle")]
        public ETHotfix.ReportViewItem Toggle_ReportViewItem;
        [UIFieldInit("Label")]
        public GameClass.UI.LocalizationText Label;

        [UISerializable]
        public EnumReportType enumReportType;


        protected override void OnAwake()
        {
            switch (enumReportType)
            {
                case EnumReportType.ErtAdvertising:
                    Label.text = GameDocument.Instance.StrLib[634];
                    break;
                case EnumReportType.ErtIllegalSpeech:
                    Label.text = GameDocument.Instance.StrLib[636];
                    break;
                case EnumReportType.ErtPersonalAttacks:
                    Label.text = GameDocument.Instance.StrLib[635];
                    break;
                case EnumReportType.ErtOthers:
                    Label.text = GameDocument.Instance.StrLib[637];
                    break;
            }
        }
    }
}
