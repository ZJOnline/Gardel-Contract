using ETHotfix.GameManager;
using ETHotfix.Proto;
using ETModel;
using Excel;
using GameClass;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.UI;

namespace ETHotfix
{
    public partial class ArtifactExpItem : UIControllerBase, ILoopListItem<ArtifactExp>
    {
        [UIFieldInit("Number")]
        public UnityEngine.UI.Text Number;
        [UIFieldInit("ArtifactItem")]
        public ETHotfix.ArtifactItem ArtifactItem;






        protected override void OnAwake()
        {
        }
        protected override void OnShow()
        {
        }
        protected override void OnHide()
        {
        }

        public void SetData(ArtifactExp data)
        {
            Number.text = data.Exp.ToKMString();
            var startLvl = GameDocument.Instance.ArtifactManager.GetArtifact(data.CfgId).StarLevel;
            ArtifactItem.SetInfo(data.CfgId, startLvl);
        }
    }
}