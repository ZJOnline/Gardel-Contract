//HOtfix层的结构体定义作为Dictionary的Value报错，已移动到Model层
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ETModel
{
    /// <summary> 神器属性数据结构 </summary>
    public struct ArtifactProperty
    {
        public int PropertyType;
        public int PropertyValue;
        public int PropertyName => PropertyUtil.GetPropertyConfig((int)PropertyType).name;

        public ArtifactProperty(int type, int value)
        {
            PropertyType = type;
            PropertyValue = value;
        }

        public ArtifactProperty(List<int> rawData)
            : this(rawData[0], rawData[1])
        {
        }

        public ArtifactProperty Add(ArtifactProperty property)
        {
            PropertyType = property.PropertyType;
            PropertyValue += property.PropertyValue;

            return this;
        }
    }
}
