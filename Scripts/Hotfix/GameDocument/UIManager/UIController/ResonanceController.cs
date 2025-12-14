using UnityEngine;
using UnityEngine.UI;
using ETModel;
using ETHotfix.GameManager;
using ETHotfix.Proto;
using GameClass;
using System.Collections.Generic;

namespace ETHotfix
{
    public class ResonanceController : UIControllerBase
    {
        [UIFieldInit("Btn")]
        public ButtonEx Btn_ButtonEx;
        [UIFieldInit("Btn")]
        public SimpleRaycast Btn_SimpleRaycast;
        [UIFieldInit("Image")]
        public UnityEngine.UI.Image Image;

        List<VibrationInfo> DisableInfos = new List<VibrationInfo>();
        List<VibrationInfo> EnableInfos = new List<VibrationInfo>();
        protected override void OnAwake()
        {
            Btn_ButtonEx.onClick.Add(() =>
            {
                //GameDocument.Instance.UIManager.ShowUI<ResonanceView>().SetData(ResonanceDic);
                GameDocument.Instance.UIManager.ShowUI<TeamVibrationSkillsView>().SetInfo(EnableInfos, DisableInfos);
            });
        }

        public void SetData(List<VibrationInfo> enableInfos, List<VibrationInfo> disableInfos)
        {
            DisableInfos = disableInfos;
            EnableInfos = enableInfos;
            var name = EnableInfos.Count > 0 ? UISpriteLoader.PetView._cw_gongming_liang : UISpriteLoader.PetView._cw_gongming_liang_an;
            Image.SetSprite(name);
        }
    }
}
