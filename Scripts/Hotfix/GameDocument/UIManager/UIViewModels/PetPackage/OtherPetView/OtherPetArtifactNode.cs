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
    public partial class OtherPetArtifactNode : UIControllerBase
    {
        [UIFieldInit("property")]
        public UnityEngine.UI.HorizontalLayoutGroup property_HorizontalLayoutGroup;
        [UIFieldInit("property")]
        public ETHotfix.UIControlPool property_UIControlPool;
        [UIFieldInit("artifacts")]
        public UnityEngine.UI.GridLayoutGroup artifacts_GridLayoutGroup;
        [UIFieldInit("artifacts")]
        public ETHotfix.UIControlPool artifacts_UIControlPool;

        protected override void OnAwake()
        {
        }
        protected override void OnShow()
        {

        }
        protected override void OnHide()
        {
        }
        public void SetInfo(List<SimpleArtifact> simpleArtifacts, List<Vector2Int> artifactsAdditions)
        {
            artifacts_UIControlPool.UpdateList<SimpleArtifact, ArtifactInfoItem>(simpleArtifacts);
            property_UIControlPool.UpdateList<Vector2Int, PropertyItem>(artifactsAdditions);
        }
    }
}