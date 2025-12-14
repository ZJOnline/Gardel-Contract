using ETHotfix.GameManager;
using ETHotfix.Proto;
using ETModel;
using GameClass;
using Google.Protobuf.Collections;
using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

namespace ETHotfix
{
    [UIViewModel("OneKeyRuneMakeView", EnumUIType.Window)]
    public partial class OneKeyRuneMakeView : UIViewModelBase
    {
        RuneManager runeManager;
        RepeatedField<string> m_runeIds;

        List<Rune> runes = new List<Rune>();
        protected override void OnAwake()
        {
            runeManager = GameDocument.Instance.RuneManager;
            Btn_Close.onClick.Add(Hide);
            makeBtm_ButtonEx.onClick.Add(OnMake);
        }

        private void OnMake()
        {
            runeManager.ReqMakeRune(m_runeIds,(isSucess)=> Hide());
        }
        public void SetData(RepeatedField<string> runeIds, List<List<int>> consume)
        {
            m_runeIds = runeIds;
            runes.Clear();
            foreach (var id in runeIds)
            {
                runes.Add(runeManager.GetPetRuneByIdx(id).rune);
            }
            layout_UIControlPool.UpdateList<Rune, MakeRuneToTargetItem>(runes);
            consumes_UIControlPool.UpdateList<List<int>, ConsumeBar>(consume);

            lackTip.text = string.Format(GameDocument.Instance.StrLib[4524], runeManager.GameConfig.maxmakerunenumber);
        }
    }
}
