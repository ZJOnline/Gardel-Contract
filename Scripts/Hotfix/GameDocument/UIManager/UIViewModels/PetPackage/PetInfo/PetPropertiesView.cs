using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using GameClass.UI;
using UnityEngine.UI;
using ETHotfix.GameManager;
using System.Text;
using Excel;
using System.Linq;
using System;
using ETHotfix.PetUtils;
using ETHotfix.Proto;

namespace ETHotfix
{
    public class PetPropertyData
    {
        private PetProperty propertyType;
        public PetProperty PropertyType
        {
            get { return propertyType; }
            set
            {
                propertyType = value;

            }
        }
        private double number;
        public double Number
        {
            get { return number; }
            set
            {
                number = value;
            }
        }
        Property PropertyConfig => PropertyUtil.GetPropertyConfig((int)propertyType);
        public PetPropertyData(PetProperty propertyType, double number)
        {
            this.propertyType = propertyType;
            this.number = number;
        }
        public string Icon => PropertyConfig.icon;
        public string GetName()
        {
            return GameDocument.Instance.StrLib[PropertyConfig.name];
        }
        public string GetNumberString()
        {
            return PetTools.LoadPropertyStr((int)propertyType, (long)Number);
        }
    }
    public class PetPropertiesView : UIControllerBase
    {
        public Dictionary<PetProperty, PetPropertyData> propertyDatas = new Dictionary<PetProperty, PetPropertyData>();
        public Dictionary<PetProperty, PetPropertyItem> propertyItems = new Dictionary<PetProperty, PetPropertyItem>();
        public List<int> sortProperties;
        private List<PetProperty> showProperties = new List<PetProperty>();

        IPetWithProperty cachePetInfo;

        public IPetWithProperty PetInfo
        {
            get
            {
                return cachePetInfo;
            }
        }
        [UIFieldInit("prefab")]
        PetPropertyItem prefab;
        private int startSiblingIndex;

        protected override void OnAwake()
        {
            if (prefab == null)
            {
                if (ChildrenUIList.Count > 0)
                {
                    var uiobject = ChildrenUIList.First().Key;
                    if (uiobject is PetPropertyItem item)
                    {
                        prefab = item;
                    }
                }
            }
            if (prefab != null)
            {
                prefab.gameObject.SetActive(false);
                startSiblingIndex = prefab.gameObject.transform.GetSiblingIndex();
            }

            showProperties.Clear();
            sortProperties = GameDocument.Instance.GameConfig.showoderpropertys;
            foreach (var it in sortProperties)
            {
                showProperties.Add((PetProperty)it);
            }
            InitProperties();
        }
        public void SetShow(List<PetProperty> properties)
        {
            showProperties = properties;
            if (propertyItems.Count > 0)
                foreach (var it in propertyItems)
                {
                    it.Value.gameObject.SetActive(showProperties.Contains(it.Key));
                }
        }
        public void InitInfo(Dictionary<int, int> dic)
        {
            CleanData();
            foreach (var it in dic)
            {
                PetProperty type = (PetProperty)it.Key;
                if (propertyDatas.ContainsKey(type))
                {
                    if (propertyItems.ContainsKey(type))
                    {
                        propertyItems[type].InitInfo(it.Key, it.Value);
                    }
                }
            }
            RefreshView();
        }
        /// <summary>
        /// 属性发生变化
        /// </summary>
        public void ModifyView(Dictionary<int, int> dic)
        {
            foreach (var it in dic)
            {
                PetProperty type = (PetProperty)it.Key;
                if (propertyDatas.ContainsKey(type))
                {
                    if (propertyItems.ContainsKey(type))
                    {
                        propertyItems[type].ModifyProperty(it.Value);
                    }
                }
            }
        }
        public void InitInfo(IPetWithProperty petInfo)
        {
            CleanData();
            cachePetInfo = petInfo;


            Dictionary<int, long> petPropertty = petInfo.SumProperty;
            foreach (var it in showProperties)
            {
                int key = (int)it;
                if (petPropertty.ContainsKey(key))
                {
                    propertyDatas[it].Number = petPropertty[key];
                }
                else
                {
                    propertyDatas[it].Number = 0;
                }
            }

            //propertyDatas[PetProperty.Range].Number = cachePetInfo.PetConfig.shootrange;
            //propertyDatas[PetProperty.Target].Number = cachePetInfo.PetConfig.shoottarget;
            foreach (var item in propertyDatas)
            {
                PetProperty type = item.Key;
                propertyItems[type].InitInfo(item.Value, petInfo.InsId);
            }
            RefreshView();
        }
        /// <summary>
        /// 属性发生变化
        /// </summary>
        public void ModifyView(IPetWithProperty petInfo)
        {
            cachePetInfo = petInfo;
            Dictionary<int, long> petPropertty = petInfo.SumProperty;

            foreach (var it in showProperties)
            {
                int key = (int)it;
                if (petPropertty.ContainsKey(key))
                {
                    propertyItems[it].ModifyProperty(petPropertty[key]);
                }
                else
                {
                    propertyItems[it].ModifyProperty(0);
                }
            }
        }
        void RefreshView()
        {
            foreach (var item in propertyDatas)
            {
                PetProperty type = item.Key;
                propertyItems[type].RefreshView();
            }
        }
        public void InitProperties()
        {
            if (propertyItems.Count == 0)
            {
                foreach (var type in sortProperties)
                {
                    PetProperty petProperty = (PetProperty)type;
                    PetPropertyItem item = null;
                    if (propertyItems.ContainsKey(petProperty))
                    {
                        item = propertyItems[(PetProperty)type];
                    }
                    else
                    {
                        //if (type == PetProperty.Target)
                        //{
                        //    item = CreateChildController<PetPropertyItem>(prefabTargetName);
                        //}
                        //else {
                        if (prefab != null)
                        {
                            var ins = gameObject.transform.AddInsChild(prefab.gameObject);
                            item = AddMissingController<PetPropertyItem>(ins);                          
                        }
                        else
                        {
                            item = CreateChildController<PetPropertyItem>(AssetList.petPropertyItem);
                        }
                        //}
                    }
                    if (!propertyDatas.ContainsKey(petProperty))
                    {
                        PetPropertyData data = new PetPropertyData(petProperty, 0);
                        item.InitInfo(data);
                        propertyDatas.Add(petProperty, data);
                        propertyItems.Add(petProperty, item);
                    }
                    else
                    {
                        item.InitInfo(propertyDatas[petProperty]);
                        propertyItems.Add(petProperty, item);
                    }
                    item.gameObject.SetActive(showProperties.Contains(petProperty));
                }
            }
        }
        public void CleanData()
        {
            foreach (var type in sortProperties)
            {
                PetProperty petProperty = (PetProperty)type;
                if (propertyDatas.ContainsKey(petProperty))
                {
                    propertyDatas[petProperty].Number = 0;
                }
                else
                {
                    propertyDatas[petProperty] = new PetPropertyData(petProperty, 0);
                }
            }
        }
    }
}