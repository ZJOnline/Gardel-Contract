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
    [UIViewModel("MapExpGetView", EnumUIType.Window)]
    public partial class MapExpGetView : UIViewModelBase
    {
        CollectionType m_collectionType;
        float sum;
        protected override void OnAwake()
        {
            Btn_Yellow_ButtonEx.onClick.Add(OnOk);
        }

        private void OnOk()
        {
            GameDocument.Instance.PetMapManager.ReqCollectPetCollectionExp(m_collectionType);
            Hide();
        }

        public void SetView(CollectionType collectionType)
        {
            m_collectionType = collectionType;
            petScrollView_LoopListView.gameObject.SetActive(m_collectionType == CollectionType.CtPet);
            artifactScrollView_LoopListView.gameObject.SetActive(m_collectionType == CollectionType.CtArtifact);
            linkScrollView_LoopListView.gameObject.SetActive(m_collectionType == CollectionType.CtLink);
            switch (m_collectionType)
            {
                case CollectionType.CtNull:
                    break;
                case CollectionType.CtPet:
                    var toList = GameDocument.Instance.PetMapManager.CollectionPetExps.OrderByDescending(s => s.PetRarity * 1000000 + s.PetBookId).ToList();
                    if (petScrollView_LoopListView.IsInited)
                    {
                        petScrollView_LoopListView.MovePanelToItemIndex(0, 0);
                    }
                    petScrollView_LoopListView.UpdateList<CollectionPetExp, PetMapExpItem>(this, toList);
                    sum = 0;
                    foreach (var item in toList)
                    {
                        sum += item.Exp;
                    }
                    break;
                case CollectionType.CtArtifact:
                    var artifactList = GameDocument.Instance.PetMapManager.ArtifactExps.OrderByDescending(s => s.CfgId).ToList();
                    if (artifactScrollView_LoopListView.IsInited)
                    {
                        artifactScrollView_LoopListView.MovePanelToItemIndex(0, 0);
                    }
                    artifactScrollView_LoopListView.UpdateList<ArtifactExp, ArtifactExpItem>(this, artifactList);
                    sum = 0;
                    foreach (var item in artifactList)
                    {
                        sum += item.Exp;
                    }
                    break;
                case CollectionType.CtLink:
                    var linkExps = GameDocument.Instance.PetMapManager.LinkExps.OrderByDescending(s => s.CfgId).ToList();
                    if (linkScrollView_LoopListView.IsInited)
                    {
                        linkScrollView_LoopListView.MovePanelToItemIndex(0, 0);
                    }
                    linkScrollView_LoopListView.UpdateList<LinkExp, LinkExpItem>(this, linkExps);
                    sum = 0;
                    foreach (var item in linkExps)
                    {
                        sum += item.Exp;
                    }
                    break;
                default:
                    break;
            }

            Number.text = sum.ToKMString();
        }

        protected override void OnShow()
        {
        }
        protected override void OnClickMask()
        {
        }
    }
}