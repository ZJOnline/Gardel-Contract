using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using GameClass.UI;
using UnityEngine.UI;
using DG.Tweening;
using ETHotfix.Proto;
using ETHotfix.GameManager;
using ETHotfix.PetUtils;
using System;

namespace ETHotfix
{
    public struct PropertyData
    {
        public int type;
        public long number;
        public string prefix;
    }
    public class PropertyItem : UIControllerBase, IUIPool<PropertyData>, IUIPool<RunePropertieyEntity>, IUIPool<PetPropertyData>, IUIPool<List<int>>, IUIPool<Vector2Int>
    {
        [UIFieldInit("name")]
        public UnityEngine.UI.Text name;
        [UIFieldInit("number")]
        public Text numberText;
        [UISerializable]
        private string m_prefix;
        public void SetInfo(int type, long number, string prefix = null)
        {
            name.text = PetTools.GetPropertyNameByType(type);

            string str = PetTools.LoadPropertyStr(type, number);
            if (prefix != null)
            {
                numberText.text = prefix + str;
            }
            else
            {
                if (string.IsNullOrEmpty(m_prefix))
                {
                    numberText.text = str;
                }
                else
                {
                    numberText.text = m_prefix + str;
                }
            }
        }

        public void PoolSetData(PropertyData data)
        {
            SetInfo(data.type, data.number, data.prefix);
        }

        public void PoolSetData(RunePropertieyEntity data)
        {
            SetInfo(data.PropertyType, data.PropertyValue, ColorStringUtil.JiaHao);
        }

        public void PoolSetData(PetPropertyData data)
        {
            SetInfo((int)data.PropertyType, (long)data.Number, string.Empty);
        }

        public void PoolSetData(List<int> data)
        {
            SetInfo(data[0], data[1], string.Empty);
        }

        public void PoolSetData(Vector2Int data)
        {
            SetInfo(data.x, data.y, string.Empty);
        }

    }
}