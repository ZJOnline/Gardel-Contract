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
    public partial class ArtifactInfoItem : UIControllerBase, IUIPool<SimpleArtifact>
    {
        [UIFieldInit("StarLevel")]
        public TextEx StarLevel;
        [UIFieldInit("IntensifyLevel")]
        public TextEx IntensifyLevel;
        [UIFieldInit("QualityItem")]
        public ETHotfix.QualityItem QualityItem;



        protected override void OnAwake()
        {
        }
        protected override void OnShow()
        {
        }
        protected override void OnHide()
        {
        }
        public void PoolSetData(SimpleArtifact data)
        {
            var config = GameDocument.Instance.ArtifactManager.GetHotfix_ArtifactConfig(data.ArtifactId);
            if (config != null)
            {
                PetRarity petRarity = ArtifactManager.ArtifactRarity.GetRarityInfo();
                QualityItem.SetInfo(config.icon, petRarity);
            }
            StarLevel.text = data.StarLv.ToString();
            IntensifyLevel.text = data.EnhanceLv.ToString();
        }
    }
}