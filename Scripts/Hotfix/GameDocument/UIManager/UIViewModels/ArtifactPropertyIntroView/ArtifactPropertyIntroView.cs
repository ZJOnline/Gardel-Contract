using UnityEngine;
using UnityEngine.UI;
using ETModel;
using ETHotfix.GameManager;
using ETHotfix.Proto;
using GameClass;
using System;
using GPCommon;
using System.Collections.Generic;

namespace ETHotfix
{
    [UIViewModel("ArtifactPropertyIntroView", EnumUIType.Window)]
    public partial class ArtifactPropertyIntroView : UIViewModelBase
    {
        Queue<GameObject> m_titlePool = new Queue<GameObject>();
        Queue<ArtifactView_PropertyItem> m_propertyItemPool = new Queue<ArtifactView_PropertyItem>();

        List<GameObject> m_titleGo = new List<GameObject>();
        List<ArtifactView_PropertyItem> m_propertyGo = new List<ArtifactView_PropertyItem>();

        protected override void OnAwake()
        {
            TitleItemTemplate_HorizontalLayoutGroup.gameObject.SetActiveEx(false);
            PropertyItemTemplate.gameObject.SetActiveEx(false);
        }


        public void ShowStarProperty()
        {
            ReleaseItem();

            CreateTitleText(GameDocument.Instance.StrLib[3542]);
            var propDict = new Dictionary<PetProperty, ArtifactProperty>();
            GameDocument.Instance.ArtifactManager.GetStarProperties(ref propDict);
            foreach (var property in propDict.Values)
            {
                CreatePropertyItem(property);
            }
        }

        public void ShowEnhanceProperty()
        {
            ReleaseItem();

            CreateTitleText(GameDocument.Instance.StrLib[3541]);
            var propDict = new Dictionary<PetProperty, ArtifactProperty>();
            GameDocument.Instance.ArtifactManager.GetEnhanceProperties(ref propDict);
            foreach (var property in propDict.Values)
            {
                CreatePropertyItem(property);
            }

            propDict.Clear();
            CreateTitleText(GameDocument.Instance.StrLib[3543]);
            GameDocument.Instance.ArtifactManager.GetTalentProperties(ref propDict);
            foreach (var property in propDict.Values)
            {
                CreatePropertyItem(property);
            }
        }

        private void CreateTitleText(string titleTxt)
        {
            if (m_titlePool.Count == 0)
            {
                var go = GameObject.Instantiate(TitleItemTemplate_HorizontalLayoutGroup.gameObject, TitleItemTemplate_HorizontalLayoutGroup.transform.parent);
                go.gameObject.SetActiveEx(true);
                m_titleGo.Add(go);

                go.GetComponentInChildren<Text>().text = titleTxt;

                go.transform.SetAsLastSibling();
            }
            else
            {
                var go = m_titlePool.Dequeue();
                go.gameObject.SetActiveEx(true);
                m_titleGo.Add(go);

                go.GetComponentInChildren<Text>().text = titleTxt;

                go.transform.SetAsLastSibling();
            }
        }

        private void CreatePropertyItem(ArtifactProperty property)
        {
            if (m_propertyItemPool.Count == 0)
            {
                var go = GameObject.Instantiate(PropertyItemTemplate.gameObject, PropertyItemTemplate.transform.parent);
                go.gameObject.SetActiveEx(true);
                var itemUI = AddMissingController<ArtifactView_PropertyItem>(go);
                m_propertyGo.Add(itemUI);

                itemUI.SetData(property);

                itemUI.gameObject.transform.SetAsLastSibling();
            }
            else
            {
                var itemUI = m_propertyItemPool.Dequeue();
                itemUI.gameObject.SetActiveEx(true);
                m_propertyGo.Add(itemUI);

                itemUI.SetData(property);

                itemUI.gameObject.transform.SetAsLastSibling();
            }
        }

        private void ReleaseItem()
        {
            foreach (var go in m_titleGo)
            {
                go.gameObject.SetActiveEx(false);
                m_titlePool.Enqueue(go);
            }
            m_titleGo.Clear();

            foreach (var go in m_propertyGo)
            {
                go.gameObject.SetActiveEx(false);
                m_propertyItemPool.Enqueue(go);
            }
            m_propertyGo.Clear();
        }
    }
}
