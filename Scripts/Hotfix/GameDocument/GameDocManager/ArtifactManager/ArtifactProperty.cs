//HOtfix层的结构体定义作为Dictionary的Value报错，已移动到Model层
//using ETHotfix.PetUtils;
//using ETHotfix.Proto;
//using FightLogic_Hotfix.Scripts.Data;
//using System;
//using System.Collections.Generic;
//using System.Linq;
//using System.Text;
//using System.Threading.Tasks;

//namespace ETHotfix.GameManager
//{
//    /// <summary> 神器属性数据结构 </summary>
//    public struct ArtifactProperty
//    {
//        public PetProperty PropertyType;
//        public int PropertyValue;
//        public int PropertyName => PropertyUtil.GetPropertyConfig((int)PropertyType).name;

//        public ArtifactProperty(PetProperty type, int value)
//        {
//            PropertyType = type;
//            PropertyValue = value;
//        }

//        public ArtifactProperty(List<int> rawData)
//            : this((PetProperty)rawData[0], rawData[1])
//        {
//        }

//        public ArtifactProperty Add(ArtifactProperty property)
//        {
//            PropertyType = property.PropertyType;
//            PropertyValue += property.PropertyValue;

//            return this;
//        }
//    }
//}
